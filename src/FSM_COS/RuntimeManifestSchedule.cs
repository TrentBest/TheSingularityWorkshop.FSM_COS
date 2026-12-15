namespace TheSingularityWorkshop.FSM_COS;

/// <summary>
/// Publish-time dependency analysis for a runtime manifest.
/// </summary>
/// <remarks>
/// This is a dependency plan, not an execution scheduler: it expresses
/// composition/load prerequisites only. FSM_Execution owns workflow execution
/// and scheduling where integrated; FSM_API supplies state/context primitives.
/// Repository/cache implementations own artifact localization.
/// </remarks>
public sealed class RuntimeManifestSchedule
{
    /// <summary>Default maximum number of manifest entries accepted by a schedule.</summary>
    public const int DefaultMaximumEntryCount = 10_000;
    /// <summary>Default maximum number of dependency edges accepted by a schedule.</summary>
    public const int DefaultMaximumDependencyCount = 100_000;

    private readonly HashSet<ulong> _entryIds;
    private readonly Dictionary<ulong, IReadOnlyList<RuntimeManifestDependency>> _dependenciesByBundle;

    /// <summary>Creates a validated, immutable snapshot of manifest entries and dependency edges.</summary>
    /// <param name="entries">Published manifest entries; identities must be valid and unique.</param>
    /// <param name="dependencies">Dependency edges whose endpoints must both occur in <paramref name="entries"/>.</param>
    /// <exception cref="ArgumentNullException">An input collection is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">An input exceeds its bound or contains invalid, duplicate, missing, or cyclic graph data.</exception>
    public RuntimeManifestSchedule(
        IReadOnlyList<RuntimeManifestEntry> entries,
        IReadOnlyList<RuntimeManifestDependency> dependencies)
    {
        ArgumentNullException.ThrowIfNull(entries);
        ArgumentNullException.ThrowIfNull(dependencies);

        // Bound enumeration before allocating snapshots; IReadOnlyList implementations
        // can lie about Count or expose a pathological enumerator.
        entries = SnapshotBounded(entries, DefaultMaximumEntryCount, nameof(entries));
        dependencies = SnapshotBounded(dependencies, DefaultMaximumDependencyCount, nameof(dependencies));

        for (var index = 0; index < entries.Count; index++)
        {
            var entry = entries[index];
            if (entry is null || !entry.IsValid)
            {
                var identity = entry is null ? "null entry" : $"MicroBundle {entry.Reference.BundleId}";
                throw new ArgumentException(
                    $"Manifest entry at index {index} must have a valid published identity ({identity}).",
                    nameof(entries));
            }
        }

        for (var index = 0; index < dependencies.Count; index++)
        {
            var dependency = dependencies[index];
            if (!dependency.IsValid)
            {
                throw new ArgumentException(
                    $"Dependency edge at index {index} (MicroBundle {dependency.BundleId} -> {dependency.DependencyId}) must be valid.",
                    nameof(dependencies));
            }
        }

        var ids = entries.Select(entry => entry.Reference.BundleId).ToHashSet();
        if (ids.Count != entries.Count)
        {
            var duplicateId = entries
                .GroupBy(entry => entry.Reference.BundleId)
                .First(group => group.Count() > 1)
                .Key;
            throw new ArgumentException(
                $"Manifest entries contain duplicate MicroBundle ID {duplicateId}.",
                nameof(entries));
        }

        var missingEntryEdge = dependencies.FirstOrDefault(edge =>
            !ids.Contains(edge.BundleId) || !ids.Contains(edge.DependencyId));
        if (dependencies.Any(edge => !ids.Contains(edge.BundleId) || !ids.Contains(edge.DependencyId)))
        {
            throw new ArgumentException(
                $"Dependency edge MicroBundle {missingEntryEdge.BundleId} -> {missingEntryEdge.DependencyId} references an ID absent from the manifest entries.",
                nameof(dependencies));
        }

        if (dependencies.Distinct().Count() != dependencies.Count)
        {
            var duplicate = dependencies
                .GroupBy(edge => edge)
                .First(group => group.Count() > 1)
                .Key;
            throw new ArgumentException(
                $"Duplicate dependency edge MicroBundle {duplicate.BundleId} -> {duplicate.DependencyId} is not allowed.",
                nameof(dependencies));
        }

        Entries = Array.AsReadOnly(entries.ToArray());
        Dependencies = Array.AsReadOnly(dependencies.ToArray());

        _entryIds = ids;
        _dependenciesByBundle = Dependencies
            .GroupBy(edge => edge.BundleId)
            .ToDictionary(
                group => group.Key,
                group => (IReadOnlyList<RuntimeManifestDependency>)Array.AsReadOnly(group.ToArray()));

        var entriesWithPrerequisites = dependencies.Select(edge => edge.BundleId).ToHashSet();
        IndependentEntries = Array.AsReadOnly(Entries.Where(entry => !entriesWithPrerequisites.Contains(entry.Reference.BundleId)).ToArray());
        DependencyEntries = Array.AsReadOnly(Entries.Where(entry => entriesWithPrerequisites.Contains(entry.Reference.BundleId)).ToArray());

        ValidateAcyclic(ids, nameof(dependencies));
    }

    /// <summary>Gets all scheduled entries in their declared order.</summary>
    public IReadOnlyList<RuntimeManifestEntry> Entries { get; }
    /// <summary>Gets the dependency edges in their declared order.</summary>
    public IReadOnlyList<RuntimeManifestDependency> Dependencies { get; }
    /// <summary>Gets entries that have no prerequisite edges.</summary>
    public IReadOnlyList<RuntimeManifestEntry> IndependentEntries { get; }
    /// <summary>Gets entries that declare one or more prerequisites.</summary>
    public IReadOnlyList<RuntimeManifestEntry> DependencyEntries { get; }

    /// <summary>Gets the prerequisites for a bundle in original edge order.</summary>
    /// <remarks>The returned collection is cached and read-only; an unknown ID has no prerequisites.</remarks>
    public IReadOnlyList<RuntimeManifestDependency> DependenciesOf(ulong bundleId) =>
        _dependenciesByBundle.TryGetValue(bundleId, out var dependencies)
            ? dependencies
            : Array.Empty<RuntimeManifestDependency>();

    /// <summary>Determines whether every prerequisite of a scheduled bundle is loaded.</summary>
    /// <param name="bundleId">The scheduled bundle identity.</param>
    /// <param name="isLoaded">Callback that reports whether a dependency identity is loaded.</param>
    /// <returns><see langword="true"/> when all prerequisites are loaded.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="isLoaded"/> is <see langword="null"/>.</exception>
    /// <exception cref="KeyNotFoundException">The bundle identity is not in the schedule.</exception>
    public bool IsDependencyReady(ulong bundleId, Func<ulong, bool> isLoaded)
    {
        ArgumentNullException.ThrowIfNull(isLoaded);
        if (!_entryIds.Contains(bundleId))
            throw new KeyNotFoundException($"MicroBundle {bundleId} is not present in the schedule.");

        if (!_dependenciesByBundle.TryGetValue(bundleId, out var dependencies))
            return true;

        foreach (var dependency in dependencies)
        {
            if (!isLoaded(dependency.DependencyId))
                return false;
        }

        return true;
    }

    private static T[] SnapshotBounded<T>(
        IEnumerable<T> source,
        int maximumCount,
        string parameterName)
    {
        var snapshot = new List<T>(Math.Min(maximumCount, 256));
        foreach (var item in source)
        {
            if (snapshot.Count >= maximumCount)
                throw new ArgumentException(
                    $"Schedule input exceeds the maximum of {maximumCount} entries.",
                    parameterName);
            snapshot.Add(item);
        }

        return snapshot.ToArray();
    }

    private void ValidateAcyclic(HashSet<ulong> ids, string parameterName)
    {
        // Use adjacency lists and an explicit stack so untrusted/deep plans cannot exhaust the process stack.
        var outgoing = Dependencies
            .GroupBy(edge => edge.BundleId)
            .ToDictionary(group => group.Key, group => group.Select(edge => edge.DependencyId).ToArray());
        var states = new Dictionary<ulong, byte>();

        foreach (var rootId in ids)
        {
            if (states.ContainsKey(rootId))
                continue;

            states[rootId] = 1;
            var stack = new List<(ulong BundleId, int NextDependencyIndex)> { (rootId, 0) };

            while (stack.Count > 0)
            {
                var (bundleId, nextDependencyIndex) = stack[^1];
                var dependencies = outgoing.TryGetValue(bundleId, out var found)
                    ? found
                    : Array.Empty<ulong>();

                if (nextDependencyIndex < dependencies.Length)
                {
                    stack[^1] = (bundleId, nextDependencyIndex + 1);
                    var dependencyId = dependencies[nextDependencyIndex];

                    if (states.TryGetValue(dependencyId, out var state))
                    {
                        if (state == 1)
                            throw new ArgumentException(
                                $"Manifest dependency cycle detected at MicroBundle {dependencyId}.",
                                parameterName);
                        continue;
                    }

                    states[dependencyId] = 1;
                    stack.Add((dependencyId, 0));
                    continue;
                }

                stack.RemoveAt(stack.Count - 1);
                states[bundleId] = 2;
            }
        }
    }
}