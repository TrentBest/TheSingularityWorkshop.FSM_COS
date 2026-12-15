using TheSingularityWorkshop.FSM_API;

namespace TheSingularityWorkshop.FSM_COS;

/// <summary>
/// Tracks localization/composition availability for published manifest entries.
/// </summary>
/// <remarks>
/// This state tracker is separate from the composition engine. A host or
/// repository adapter must perform localization and actual loading, then report
/// successful transitions here; constructing this plan does not load anything.
/// </remarks>
public sealed class RuntimeManifestLoadPlan
{
    private readonly Dictionary<ulong, MicroBundleRuntimeState> _states;
    private readonly RuntimeManifestSchedule? _schedule;

    /// <summary>Creates a host-reported load-state tracker for a validated set of published entries.</summary>
    /// <param name="entries">Published entries to track; identities must be valid and unique.</param>
    /// <param name="schedule">Optional dependency schedule used to enforce prerequisite-first loaded-state transitions.</param>
    /// <exception cref="ArgumentNullException"><paramref name="entries"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">Entries exceed the supported bound, contain invalid or duplicate identities, or disagree with the supplied schedule.</exception>
    public RuntimeManifestLoadPlan(
        IReadOnlyList<RuntimeManifestEntry> entries,
        RuntimeManifestSchedule? schedule = null)
    {
        ArgumentNullException.ThrowIfNull(entries);

        // Bound enumeration before allocating a snapshot; caller-supplied list
        // implementations can misreport Count or enumerate pathologically.
        entries = SnapshotBounded(entries, RuntimeManifestSchedule.DefaultMaximumEntryCount);

        for (var index = 0; index < entries.Count; index++)
        {
            var entry = entries[index];
            if (entry is null || !entry.IsValid)
            {
                var identity = entry is null ? "null entry" : $"MicroBundle {entry.Reference.BundleId}";
                throw new ArgumentException(
                    $"Load-plan entry at index {index} must have a valid published identity ({identity}).",
                    nameof(entries));
            }
        }

        var duplicateId = entries
            .GroupBy(entry => entry.Reference.BundleId)
            .FirstOrDefault(group => group.Count() > 1)?.Key;
        if (duplicateId.HasValue)
            throw new ArgumentException(
                $"Load-plan entries contain duplicate MicroBundle ID {duplicateId.Value}.",
                nameof(entries));

        Entries = Array.AsReadOnly(entries.ToArray());
        _schedule = schedule;
        if (_schedule is not null)
        {
            var scheduled = _schedule.Entries.ToDictionary(entry => entry.Reference.BundleId);
            var mismatch = Entries.FirstOrDefault(entry =>
                !scheduled.TryGetValue(entry.Reference.BundleId, out var scheduledEntry) ||
                scheduledEntry.Reference != entry.Reference ||
                scheduledEntry.Stage != entry.Stage);
            if (mismatch is not null)
            {
                throw new ArgumentException(
                    $"The load plan and dependency schedule disagree for MicroBundle {mismatch.Reference.BundleId} identity or stage.",
                    nameof(schedule));
            }

            if (scheduled.Count != Entries.Count)
            {
                var planIds = Entries.Select(entry => entry.Reference.BundleId).ToHashSet();
                var unexpected = scheduled.Keys.Except(planIds).OrderBy(id => id);
                throw new ArgumentException(
                    $"The dependency schedule contains MicroBundle IDs absent from the load plan: [{string.Join(", ", unexpected)}].",
                    nameof(schedule));
            }
        }

        _states = Entries.ToDictionary(
            entry => entry.Reference.BundleId,
            _ => MicroBundleRuntimeState.Published);
    }

    /// <summary>Gets the immutable entries that define this staged load plan.</summary>
    public IReadOnlyList<RuntimeManifestEntry> Entries { get; }

    /// <summary>Gets the current localization/load state for a planned bundle.</summary>
    /// <param name="bundleId">The planned bundle identity.</param>
    /// <returns>The current state.</returns>
    /// <exception cref="KeyNotFoundException">The identity is not in this plan.</exception>
    public MicroBundleRuntimeState GetState(ulong bundleId) =>
        _states.TryGetValue(bundleId, out var state)
            ? state
            : throw new KeyNotFoundException($"MicroBundle {bundleId} is not present in the load plan.");

    /// <summary>Marks a known planned bundle as localized and ready for loading.</summary>
    /// <param name="bundleId">The planned bundle identity.</param>
    /// <exception cref="KeyNotFoundException">The identity is not in this plan.</exception>
    public void MarkLocalized(ulong bundleId)
    {
        EnsureKnown(bundleId);
        if (GetState(bundleId) == MicroBundleRuntimeState.Loaded) return;
        _states[bundleId] = MicroBundleRuntimeState.Localized;
    }

    /// <summary>Marks a localized bundle as loaded after its scheduled prerequisites are loaded.</summary>
    /// <param name="bundleId">The planned bundle identity.</param>
    /// <exception cref="KeyNotFoundException">The identity is not in this plan.</exception>
    /// <exception cref="InvalidOperationException">The bundle is not localized or its prerequisites are not loaded.</exception>
    public void MarkLoaded(ulong bundleId)
    {
        EnsureKnown(bundleId);
        if (GetState(bundleId) != MicroBundleRuntimeState.Localized)
            throw new InvalidOperationException($"MicroBundle {bundleId} must be localized before it can be loaded.");

        if (_schedule is not null &&
            !_schedule.IsDependencyReady(bundleId,
                dependencyId => GetState(dependencyId) == MicroBundleRuntimeState.Loaded))
        {
            throw new InvalidOperationException(
                $"MicroBundle {bundleId} cannot be loaded until its dependencies are loaded.");
        }

        _states[bundleId] = MicroBundleRuntimeState.Loaded;
    }

    /// <summary>Evaluates which staged entries may be promoted under the supplied load evaluator.</summary>
    /// <param name="evaluator">The host/domain evaluator used to assess promotion.</param>
    /// <param name="experienceContext">The optional experience context supplied to the evaluator.</param>
    /// <param name="schedule">An optional dependency schedule; defaults to the plan's schedule.</param>
    /// <returns>The entries eligible for promotion in deterministic plan order.</returns>
    public IEnumerable<RuntimeManifestEntry> EvaluatePromotions(
        IManifestLoadEvaluator evaluator,
        IStateContext? experienceContext,
        RuntimeManifestSchedule? schedule = null)
    {
        ArgumentNullException.ThrowIfNull(evaluator);
        schedule ??= _schedule;
        if (schedule is not null)
        {
            var scheduled = schedule.Entries.ToDictionary(entry => entry.Reference.BundleId);
            var mismatch = Entries.FirstOrDefault(entry =>
                !scheduled.TryGetValue(entry.Reference.BundleId, out var scheduledEntry) ||
                scheduledEntry.Reference != entry.Reference ||
                scheduledEntry.Stage != entry.Stage);
            if (mismatch is not null)
            {
                throw new ArgumentException(
                    $"The promotion schedule disagrees with load-plan MicroBundle {mismatch.Reference.BundleId} identity or stage.",
                    nameof(schedule));
            }

            if (scheduled.Count != Entries.Count)
            {
                var planIds = Entries.Select(entry => entry.Reference.BundleId).ToHashSet();
                var unexpected = scheduled.Keys.Except(planIds).OrderBy(id => id);
                throw new ArgumentException(
                    $"The promotion schedule contains MicroBundle IDs absent from the load plan: [{string.Join(", ", unexpected)}].",
                    nameof(schedule));
            }

            if (_schedule is not null &&
                !_schedule.Dependencies.ToHashSet().SetEquals(schedule.Dependencies))
            {
                throw new ArgumentException(
                    "The promotion schedule must preserve the dependency edges validated for this load plan.",
                    nameof(schedule));
            }
        }

        foreach (var entry in Entries.OrderBy(entry => entry.Stage))
        {
            if (GetState(entry.Reference.BundleId) != MicroBundleRuntimeState.Localized)
                continue;

            var prerequisitesReady = schedule is null ||
                schedule.IsDependencyReady(entry.Reference.BundleId,
                    dependencyId => GetState(dependencyId) == MicroBundleRuntimeState.Loaded);
            if (!prerequisitesReady)
                continue;

            if (entry.Stage != ManifestLoadStage.Deferred ||
                evaluator.ShouldLoad(entry, experienceContext))
                yield return entry;
        }
    }

    private static T[] SnapshotBounded<T>(IEnumerable<T> source, int maximumCount)
    {
        var snapshot = new List<T>(Math.Min(maximumCount, 256));
        foreach (var item in source)
        {
            if (snapshot.Count >= maximumCount)
                throw new ArgumentException(
                    $"Load-plan entries exceed the maximum of {maximumCount} entries.",
                    nameof(source));
            snapshot.Add(item);
        }

        return snapshot.ToArray();
    }

    private void EnsureKnown(ulong bundleId)
    {
        if (!_states.ContainsKey(bundleId))
            throw new KeyNotFoundException($"MicroBundle {bundleId} is not present in the load plan.");
    }
}

/// <summary>Availability state for one published MicroBundle.</summary>
public enum MicroBundleRuntimeState
{
    Published = 0,
    Localized = 1,
    Loaded = 2
}
