using System.Text.Json;

namespace TheSingularityWorkshop.FSM_COS;

/// <summary>
/// Filesystem-backed, cross-process compare-and-swap store for platform-local MicroBundle slots.
/// </summary>
/// <remarks>
/// The snapshot is replaced atomically on the same filesystem. Writers serialize through an
/// exclusive lock file, then re-read the persisted revision while holding that lock. This store
/// is for runtime identity metadata; it does not store MicroBundle artifact bytes.
/// </remarks>
public sealed class FileSystemPlatformMicroBundleSlotStore : IPlatformMicroBundleSlotStore
{
    private const string SnapshotFileName = "platform-microbundle-slots.json";
    private const string LockFileName = "platform-microbundle-slots.lock";
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    private readonly string _snapshotPath;
    private readonly string _lockPath;
    private readonly TimeSpan _writeLockTimeout;

    /// <summary>Creates a filesystem slot store with a ten-second cross-process writer-lock timeout.</summary>
    public FileSystemPlatformMicroBundleSlotStore(string root)
        : this(root, TimeSpan.FromSeconds(10))
    {
    }

    /// <summary>Creates a filesystem slot store with an explicit cross-process writer-lock timeout.</summary>
    public FileSystemPlatformMicroBundleSlotStore(string root, TimeSpan writeLockTimeout)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(root);
        if (writeLockTimeout <= TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(nameof(writeLockTimeout), "The writer-lock timeout must be positive.");
        _writeLockTimeout = writeLockTimeout;
        var fullRoot = Path.GetFullPath(root);
        Directory.CreateDirectory(fullRoot);
        _snapshotPath = Path.Combine(fullRoot, SnapshotFileName);
        _lockPath = Path.Combine(fullRoot, LockFileName);
    }

    /// <summary>Reads and validates the persisted snapshot, or returns an empty snapshot when no file exists.</summary>
    /// <returns>The latest validated platform slot snapshot.</returns>
    public PlatformMicroBundleSlotSnapshot Read()
    {
        if (!File.Exists(_snapshotPath))
            return EmptySnapshot();

        try
        {
            using var stream = new FileStream(
                _snapshotPath, FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete,
                bufferSize: 4096, options: FileOptions.SequentialScan);
            using var document = JsonDocument.Parse(stream);
            var root = document.RootElement;
            if (root.ValueKind != JsonValueKind.Object)
                throw new InvalidDataException("The platform slot snapshot must be a JSON object.");

            long? revision = null;
            JsonElement assignmentsElement = default;
            var seenRootProperties = new HashSet<string>(StringComparer.Ordinal);
            foreach (var property in root.EnumerateObject())
            {
                if (!seenRootProperties.Add(property.Name))
                    throw new InvalidDataException($"The platform slot snapshot contains duplicate property '{property.Name}'.");

                switch (property.Name)
                {
                    case "Revision":
                        if (property.Value.ValueKind != JsonValueKind.Number ||
                            !property.Value.TryGetInt64(out var parsedRevision) ||
                            parsedRevision < 0)
                            throw new InvalidDataException("The platform slot snapshot revision must be a non-negative integer.");
                        revision = parsedRevision;
                        break;
                    case "Assignments":
                        assignmentsElement = property.Value;
                        break;
                    default:
                        throw new InvalidDataException($"The platform slot snapshot contains unknown property '{property.Name}'.");
                }
            }

            if (revision is null)
                throw new InvalidDataException("The platform slot snapshot is missing its required revision.");
            if (assignmentsElement.ValueKind != JsonValueKind.Object)
                throw new InvalidDataException("The platform slot snapshot is missing its assignments object.");

            var assignments = new Dictionary<string, PlatformMicroBundleSlot>(StringComparer.Ordinal);
            foreach (var property in assignmentsElement.EnumerateObject())
            {
                if (property.Value.ValueKind != JsonValueKind.Number ||
                    !property.Value.TryGetUInt64(out var slotValue))
                    throw new InvalidDataException($"The platform slot assignment '{property.Name}' must be an unsigned integer.");

                if (!assignments.TryAdd(property.Name, new PlatformMicroBundleSlot(slotValue)))
                    throw new InvalidDataException($"The platform slot snapshot contains duplicate ontology '{property.Name}'.");
            }

            return new PlatformMicroBundleSlotSnapshot(revision.Value, assignments);
        }
        catch (Exception exception) when (
            exception is JsonException or ArgumentException or OverflowException)
        {
            throw new InvalidDataException("The persisted platform MicroBundle slot snapshot is invalid.", exception);
        }
    }

    /// <summary>Atomically persists a replacement snapshot when the current revision matches the expected revision.</summary>
    /// <param name="expectedRevision">The revision the caller expects to replace.</param>
    /// <param name="replacement">The complete next snapshot; its revision must advance by exactly one.</param>
    /// <param name="current">Receives the latest snapshot, whether the write succeeds or conflicts.</param>
    /// <returns><see langword="true"/> when the replacement is persisted; otherwise, <see langword="false"/> on revision conflict.</returns>
    public bool TryWrite(
        long expectedRevision,
        PlatformMicroBundleSlotSnapshot replacement,
        out PlatformMicroBundleSlotSnapshot current)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(expectedRevision);
        ArgumentNullException.ThrowIfNull(replacement);

        using var writeLock = AcquireWriteLock();
        current = Read();

        if (current.Revision != expectedRevision)
            return false;

        if (replacement.Revision != checked(expectedRevision + 1))
            throw new ArgumentException(
                "A replacement snapshot must advance the current revision by exactly one.",
                nameof(replacement));

        // Reconstruct to validate the full immutable snapshot before it reaches disk.
        var validated = new PlatformMicroBundleSlotSnapshot(replacement.Revision, replacement.Assignments);
        var persisted = new PersistedSnapshot(
            validated.Revision,
            validated.Assignments.ToDictionary(
                static pair => pair.Key,
                static pair => pair.Value.Value,
                StringComparer.Ordinal));

        WriteAtomically(persisted);
        current = validated;
        return true;
    }

    private FileStream AcquireWriteLock()
    {
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();
        while (true)
        {
            try
            {
                return new FileStream(
                    _lockPath, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None,
                    bufferSize: 1, options: FileOptions.WriteThrough);
            }
            catch (IOException exception)
            {
                if (stopwatch.Elapsed >= _writeLockTimeout)
                {
                    throw new IOException(
                        $"Timed out acquiring the platform MicroBundle slot-store write lock after {_writeLockTimeout}.",
                        exception);
                }

                Thread.Sleep(25);
            }
        }
    }

    private void WriteAtomically(PersistedSnapshot snapshot)
    {
        var temporaryPath = _snapshotPath + ".tmp-" + Guid.NewGuid().ToString("N");
        try
        {
            using (var stream = new FileStream(
                temporaryPath, FileMode.CreateNew, FileAccess.Write, FileShare.None,
                bufferSize: 4096, options: FileOptions.WriteThrough))
            {
                JsonSerializer.Serialize(stream, snapshot, JsonOptions);
                stream.Flush(flushToDisk: true);
            }

            File.Move(temporaryPath, _snapshotPath, overwrite: true);
        }
        finally
        {
            if (File.Exists(temporaryPath))
                File.Delete(temporaryPath);
        }
    }

    private static PlatformMicroBundleSlotSnapshot EmptySnapshot() =>
        new(0, new Dictionary<string, PlatformMicroBundleSlot>(StringComparer.Ordinal));

    private sealed record PersistedSnapshot(
        long Revision,
        Dictionary<string, ulong>? Assignments);
}
