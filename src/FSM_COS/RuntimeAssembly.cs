using System.Collections.ObjectModel;
using TheSingularityWorkshop.FSM_UserIO;
using TheSingularityWorkshop.MicroBundleDomain;

namespace TheSingularityWorkshop.FSM_COS;

/// <summary>
/// The stable result of runtime composition.
/// </summary>
/// <remarks>
/// FSM_COS exposes the domain-owned MicroBundle contract without redefining it.
/// Hosts retrieve composed capabilities without requiring GUI, AI, browser,
/// desktop, Unity, or provider assemblies in the composition kernel.
/// </remarks>
public sealed class RuntimeAssembly
{
    internal RuntimeAssembly(
        ulong runtimeId,
        IReadOnlyList<IMicroBundle> bundles,
        int arbitrationRounds,
        SemanticIntent? intent
#if WORKSHOP_USE_REPOSITORY_SOURCES
        , IReadOnlyDictionary<ulong, ReadOnlyMemory<byte>>? resolvedConfigurations = null
#endif
        )
    {
        RuntimeId = runtimeId;
        Bundles = Array.AsReadOnly(bundles.ToArray());
        ArbitrationRounds = arbitrationRounds;
        Intent = intent;
#if WORKSHOP_USE_REPOSITORY_SOURCES
        ResolvedConfigurations = new ReadOnlyDictionary<ulong, ReadOnlyMemory<byte>>(
            (resolvedConfigurations ?? new Dictionary<ulong, ReadOnlyMemory<byte>>())
                .ToDictionary(pair => pair.Key, pair => (ReadOnlyMemory<byte>)pair.Value.ToArray()));
#endif
    }

    /// <summary>Gets the identity of the runtime represented by this assembly.</summary>
    public ulong RuntimeId { get; }
    /// <summary>Gets the loaded bundles in dependency-safe composition order.</summary>
    public IReadOnlyList<IMicroBundle> Bundles { get; }
    /// <summary>Gets the loaded bundles; equivalent to <see cref="Bundles"/>.</summary>
    public IReadOnlyList<IMicroBundle> LoadedBundles => Bundles;
    /// <summary>Gets the number of arbitration rounds performed during composition.</summary>
    public int ArbitrationRounds { get; }

    /// <summary>Gets the semantic interaction intent carried by the runtime request, when one was supplied.</summary>
    public SemanticIntent? Intent { get; }

#if WORKSHOP_USE_REPOSITORY_SOURCES
    /// <summary>
    /// Gets the deterministic effective configuration exported by bundles that support
    /// publish-resolved execution. The value can be persisted as a separate per-bundle
    /// configuration artifact and supplied on a later load.
    /// </summary>
    public IReadOnlyDictionary<ulong, ReadOnlyMemory<byte>> ResolvedConfigurations { get; }

    /// <summary>Attempts to retrieve the captured effective configuration exported by a loaded MicroBundle.</summary>
    /// <param name="bundleId">The identity of the loaded MicroBundle.</param>
    /// <param name="configuration">Receives the captured configuration bytes when found; otherwise receives the default value.</param>
    /// <returns><see langword="true"/> when the assembly contains an exported configuration for the requested bundle.</returns>
    public bool TryGetResolvedConfiguration(ulong bundleId, out ReadOnlyMemory<byte> configuration) =>
        ResolvedConfigurations.TryGetValue(bundleId, out configuration);

#endif
    /// <summary>Attempts to retrieve a loaded bundle by its runtime identity.</summary>
    /// <param name="bundleId">The identity of the bundle to find.</param>
    /// <param name="bundle">Receives the bundle when found; otherwise <see langword="null"/>.</param>
    /// <returns><see langword="true"/> when a loaded bundle with the requested identity exists.</returns>
    public bool TryGetBundle(ulong bundleId, out IMicroBundle? bundle)
    {
        bundle = Bundles.FirstOrDefault(candidate => candidate.Id == bundleId);
        return bundle is not null;
    }

    /// <summary>Attempts to retrieve a loaded bundle of the requested type by runtime identity.</summary>
    /// <typeparam name="TBundle">The MicroBundle implementation type to locate.</typeparam>
    /// <param name="bundleId">The identity of the bundle to find.</param>
    /// <param name="bundle">Receives the matching bundle when found; otherwise <see langword="null"/>.</param>
    /// <returns><see langword="true"/> when a loaded bundle of the requested type and identity exists.</returns>
    public bool TryGetBundle<TBundle>(ulong bundleId, out TBundle? bundle)
        where TBundle : class, IMicroBundle
    {
        bundle = Bundles.OfType<TBundle>().FirstOrDefault(candidate => candidate.Id == bundleId);
        return bundle is not null;
    }

    /// <summary>Attempts to retrieve the first loaded bundle of the requested type.</summary>
    /// <typeparam name="TBundle">The MicroBundle implementation type to locate.</typeparam>
    /// <param name="bundle">Receives the first matching loaded bundle when found; otherwise <see langword="null"/>.</param>
    /// <returns><see langword="true"/> when at least one loaded bundle of the requested type exists.</returns>
    public bool TryGetBundle<TBundle>(out TBundle? bundle)
        where TBundle : class, IMicroBundle
    {
        bundle = Bundles.OfType<TBundle>().FirstOrDefault();
        return bundle is not null;
    }
}
