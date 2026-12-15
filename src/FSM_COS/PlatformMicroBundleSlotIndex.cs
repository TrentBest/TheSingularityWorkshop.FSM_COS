using System.Collections.ObjectModel;

namespace TheSingularityWorkshop.FSM_COS;

/// <summary>
/// A platform-local runtime slot assigned to a portable MicroBundle ontology identity.
/// This value is not a Repository storage handle or a Domain MicroBundle ID.
/// </summary>
public readonly record struct PlatformMicroBundleSlot
{
    /// <summary>Creates a platform-local slot value.</summary>
    /// <param name="value">The non-zero slot number; zero is reserved.</param>
    public PlatformMicroBundleSlot(ulong value)
    {
        if (value == 0)
            throw new ArgumentOutOfRangeException(nameof(value), "Platform-local slot 0 is reserved.");

        Value = value;
    }

    /// <summary>Gets the non-zero platform-local slot number.</summary>
    public ulong Value { get; }
}

/// <summary>
/// Immutable, revisioned snapshot of one platform's ontology-to-slot assignments.
/// </summary>
public sealed class PlatformMicroBundleSlotSnapshot
{
    /// <summary>Creates an immutable snapshot after validating unique ontology and slot assignments.</summary>
    /// <param name="revision">The non-negative persisted revision.</param>
    /// <param name="assignments">The ontology-to-slot assignments to copy and validate.</param>
    public PlatformMicroBundleSlotSnapshot(
        long revision,
        IReadOnlyDictionary<string, PlatformMicroBundleSlot> assignments)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(revision);
        ArgumentNullException.ThrowIfNull(assignments);

        var copy = new Dictionary<string, PlatformMicroBundleSlot>(StringComparer.Ordinal);
        var usedSlots = new HashSet<ulong>();

        foreach (var (ontology, slot) in assignments)
        {
            PlatformMicroBundleSlotIndex.ValidateCanonicalOntology(ontology);
            if (slot.Value == 0)
                throw new ArgumentException("Platform-local slot 0 is reserved.", nameof(assignments));
            if (!copy.TryAdd(ontology, slot))
                throw new ArgumentException($"Duplicate ontology identity '{ontology}'.", nameof(assignments));
            if (!usedSlots.Add(slot.Value))
                throw new ArgumentException($"Platform-local slot {slot.Value} is assigned more than once.", nameof(assignments));
        }

        Revision = revision;
        Assignments = new ReadOnlyDictionary<string, PlatformMicroBundleSlot>(copy);
    }

    /// <summary>Gets the persisted snapshot revision.</summary>
    public long Revision { get; }
    /// <summary>Gets the immutable ontology-to-platform-slot assignments.</summary>
    public IReadOnlyDictionary<string, PlatformMicroBundleSlot> Assignments { get; }
}

/// <summary>
/// Durable compare-and-swap boundary for a platform's slot snapshot.
/// Implementations must make TryWrite atomic across all writers sharing the same platform store.
/// </summary>
public interface IPlatformMicroBundleSlotStore
{
    /// <summary>Reads the latest persisted snapshot, returning an empty revision-zero snapshot when none exists.</summary>
    PlatformMicroBundleSlotSnapshot Read();

    /// <summary>
    /// Atomically writes the replacement only when the persisted revision equals expectedRevision.
    /// On conflict, returns false and supplies the latest persisted snapshot in current.
    /// </summary>
    bool TryWrite(
        long expectedRevision,
        PlatformMicroBundleSlotSnapshot replacement,
        out PlatformMicroBundleSlotSnapshot current);
}

/// <summary>
/// Allocates stable, platform-local numeric slots for canonical portable ontology identities.
/// </summary>
/// <remarks>
/// Slot identity is independent of artifact version, digest, Repository storage address, and
/// Domain MicroBundle ID. The store is responsible for durable, cross-process atomic compare-and-swap.
/// </remarks>
public sealed class PlatformMicroBundleSlotIndex
{
    private const int MaximumWriteAttempts = 64;
    private readonly IPlatformMicroBundleSlotStore _store;

    /// <summary>Creates an index backed by the supplied durable compare-and-swap store.</summary>
    /// <param name="store">The platform-local slot snapshot store.</param>
    public PlatformMicroBundleSlotIndex(IPlatformMicroBundleSlotStore store) =>
        _store = store ?? throw new ArgumentNullException(nameof(store));

    /// <summary>Returns the stable platform-local slot for one canonical ontology, assigning it if absent.</summary>
    /// <param name="canonicalOntology">The canonical ontology identity to resolve.</param>
    public PlatformMicroBundleSlot ResolveOrAssign(string canonicalOntology) =>
        ResolveOrAssignMany([canonicalOntology])[canonicalOntology];

    /// <summary>
    /// Resolves or atomically reserves a set of ontology identities in one durable snapshot write.
    /// Existing assignments are preserved; new slots are allocated in ordinal ontology order.
    /// </summary>
    /// <remarks>
    /// This prevents a failed multi-bundle staging attempt from persisting only a prefix of its
    /// newly requested slot assignments. It does not activate a catalog generation or runtime.
    /// </remarks>
    public IReadOnlyDictionary<string, PlatformMicroBundleSlot> ResolveOrAssignMany(
        IEnumerable<string> canonicalOntologies)
    {
        ArgumentNullException.ThrowIfNull(canonicalOntologies);

        var requested = new HashSet<string>(StringComparer.Ordinal);
        foreach (var ontology in canonicalOntologies)
        {
            ValidateCanonicalOntology(ontology);
            if (!requested.Add(ontology))
                throw new ArgumentException(
                    $"The requested ontology set contains duplicate identity '{ontology}'.",
                    nameof(canonicalOntologies));
        }

        if (requested.Count == 0)
            return new ReadOnlyDictionary<string, PlatformMicroBundleSlot>(
                new Dictionary<string, PlatformMicroBundleSlot>(StringComparer.Ordinal));

        for (var attempt = 0; attempt < MaximumWriteAttempts; attempt++)
        {
            var current = _store.Read()
                ?? throw new InvalidOperationException("The platform slot store returned no snapshot.");
            ValidateSnapshot(current);

            var missing = requested
                .Where(ontology => !current.Assignments.ContainsKey(ontology))
                .OrderBy(ontology => ontology, StringComparer.Ordinal)
                .ToArray();

            if (missing.Length == 0)
                return CreateRequestedSnapshot(requested, current.Assignments);

            var assignments = new Dictionary<string, PlatformMicroBundleSlot>(
                current.Assignments,
                StringComparer.Ordinal);
            var nextValue = current.Assignments.Count == 0
                ? 0UL
                : current.Assignments.Values.Max(slot => slot.Value);

            foreach (var ontology in missing)
            {
                nextValue = checked(nextValue + 1UL);
                assignments.Add(ontology, new PlatformMicroBundleSlot(nextValue));
            }

            var replacement = new PlatformMicroBundleSlotSnapshot(
                checked(current.Revision + 1),
                assignments);

            if (_store.TryWrite(current.Revision, replacement, out var persisted))
            {
                ValidateSnapshot(persisted);
                if (persisted.Revision != replacement.Revision ||
                    persisted.Assignments.Count != replacement.Assignments.Count ||
                    replacement.Assignments.Any(pair =>
                        !persisted.Assignments.TryGetValue(pair.Key, out var actual) ||
                        actual != pair.Value))
                {
                    throw new InvalidOperationException(
                        "The platform slot store acknowledged a batch write without persisting the complete requested snapshot.");
                }

                return CreateRequestedSnapshot(requested, persisted.Assignments);
            }

            ValidateSnapshot(persisted);
        }

        throw new InvalidOperationException(
            $"Could not reserve {requested.Count} platform-local ontology slots after {MaximumWriteAttempts} compare-and-swap conflicts.");
    }

    private static IReadOnlyDictionary<string, PlatformMicroBundleSlot> CreateRequestedSnapshot(
        IEnumerable<string> requested,
        IReadOnlyDictionary<string, PlatformMicroBundleSlot> assignments)
    {
        var result = requested
            .OrderBy(ontology => ontology, StringComparer.Ordinal)
            .ToDictionary(
                ontology => ontology,
                ontology => assignments[ontology],
                StringComparer.Ordinal);
        return new ReadOnlyDictionary<string, PlatformMicroBundleSlot>(result);
    }

    /// <summary>Attempts to resolve an existing platform-local slot without creating a new assignment.</summary>
    /// <param name="canonicalOntology">The canonical ontology identity to resolve.</param>
    /// <param name="slot">Receives the existing slot when found.</param>
    /// <returns><see langword="true"/> when an assignment exists; otherwise, <see langword="false"/>.</returns>
    public bool TryResolve(string canonicalOntology, out PlatformMicroBundleSlot slot)
    {
        ValidateCanonicalOntology(canonicalOntology);
        var snapshot = _store.Read()
            ?? throw new InvalidOperationException("The platform slot store returned no snapshot.");
        ValidateSnapshot(snapshot);
        return snapshot.Assignments.TryGetValue(canonicalOntology, out slot);
    }

    internal static void ValidateCanonicalOntology(string ontology)
    {
        if (string.IsNullOrWhiteSpace(ontology) ||
            !string.Equals(ontology, ontology.Trim(), StringComparison.Ordinal) ||
            !string.Equals(
                ontology,
                ontology.Normalize(System.Text.NormalizationForm.FormC),
                StringComparison.Ordinal))
        {
            throw new ArgumentException(
                "A canonical ontology identity must be non-empty, trimmed, and Unicode Form C normalized.",
                nameof(ontology));
        }

        if (ontology.Any(character =>
                char.IsWhiteSpace(character) ||
                char.IsControl(character) ||
                character == '?' ||
                character == '#' ||
                character == '%' ||
                character == '\\'))
        {
            throw new ArgumentException(
                "A canonical ontology identity cannot contain whitespace, control characters, or URI delimiters.",
                nameof(ontology));
        }

        if (ontology.Split('/').Any(segment =>
                segment.Length == 0 ||
                segment is "." or ".."))
        {
            throw new ArgumentException(
                "A canonical ontology identity must use non-empty, non-relative hierarchy segments.",
                nameof(ontology));
        }
    }

    private static void ValidateSnapshot(PlatformMicroBundleSlotSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        // Reconstructing validates the complete snapshot, including duplicate slot values
        // supplied by a faulty or corrupted persistence implementation.
        _ = new PlatformMicroBundleSlotSnapshot(snapshot.Revision, snapshot.Assignments);
    }
}
