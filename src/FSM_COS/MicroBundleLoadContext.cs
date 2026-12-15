using TheSingularityWorkshop.MicroBundleDomain;

namespace TheSingularityWorkshop.FSM_COS;

/// <summary>FSM_COS implementation of the domain-owned load context.</summary>
public sealed class MicroBundleLoadContext : IMicroBundleLoadContext
{
    private readonly Dictionary<ulong, ReadOnlyMemory<byte>> _configuration = new();

    internal MicroBundleLoadContext(ulong runtimeId) => RuntimeId = runtimeId;

    /// <summary>Gets the runtime identity for which this load context was created.</summary>
    public ulong RuntimeId { get; }
    /// <summary>Gets the configuration payloads made available to bundle load callbacks, keyed by bundle identity.</summary>
    public IReadOnlyDictionary<ulong, ReadOnlyMemory<byte>> Configuration => _configuration;

    internal void SetConfiguration(ulong bundleId, ReadOnlyMemory<byte> configuration) =>
        _configuration[bundleId] = configuration;

    /// <summary>Attempts to retrieve configuration for a bundle in this load context.</summary>
    /// <param name="bundleId">The bundle identity.</param>
    /// <param name="configuration">Receives the configuration bytes when found; otherwise the default value.</param>
    /// <returns><see langword="true"/> when configuration exists for the requested bundle.</returns>
    public bool TryGetConfiguration(ulong bundleId, out ReadOnlyMemory<byte> configuration) =>
        _configuration.TryGetValue(bundleId, out configuration);
}
