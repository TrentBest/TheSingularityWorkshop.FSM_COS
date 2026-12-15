#if WORKSHOP_USE_REPOSITORY_SOURCES || WORKSHOP_ENABLE_TYPED_PROVIDER_PREPARATION
using TheSingularityWorkshop.MicroBundleDomain;

namespace TheSingularityWorkshop.FSM_COS;

/// <summary>FSM_COS implementation of the compatibility preparation context.</summary>
internal class MicroBundlePreparationContext : IMicroBundlePreparationContext
{
    private readonly IReadOnlyDictionary<ulong, IMicroBundle> _bundles;
    private readonly IMicroBundleProviderResolver? _providerResolver;
    private readonly IReadOnlyList<MicroBundleProviderReference> _providers;

    internal MicroBundlePreparationContext(
        ulong runtimeId,
        IReadOnlyDictionary<ulong, IMicroBundle> bundles,
        IMicroBundleProviderResolver? providerResolver,
        IReadOnlyList<MicroBundleProviderReference> providers)
    {
        RuntimeId = runtimeId;
        _bundles = bundles;
        _providerResolver = providerResolver;
        _providers = providers;
    }

    internal static IReadOnlyList<MicroBundleProviderReference> CreateProviderSnapshot(
        IReadOnlyDictionary<ulong, IMicroBundle> bundles) =>
        Array.AsReadOnly(bundles.Values
            .OrderBy(bundle => bundle.Id)
            .SelectMany(bundle => bundle.Descriptor.Providers
                .Where(provider => !string.IsNullOrWhiteSpace(provider.ContractVersion))
                .OrderBy(provider => provider.Id, StringComparer.Ordinal)
                .Select(provider => new MicroBundleProviderReference(
                    bundle.Id,
                    bundle.Descriptor.Version,
                    provider.Id,
                    provider.ContractVersion!)))
            .ToArray());

    /// <summary>Gets the runtime identity associated with this preparation pass.</summary>
    public ulong RuntimeId { get; }
    /// <summary>Gets the immutable provider declarations discovered across the resolved dependency closure.</summary>
    public IReadOnlyList<MicroBundleProviderReference> Providers => _providers;

    /// <summary>Attempts to resolve a provider only when its exact declaration belongs to the resolved closure.</summary>
    /// <typeparam name="TProvider">The provider contract type requested by the preparing bundle.</typeparam>
    /// <param name="reference">The provider declaration, including its owner and exact versions.</param>
    /// <param name="provider">Receives the resolved provider when successful; otherwise <see langword="null"/>.</param>
    /// <returns><see langword="true"/> when the declaration is valid and the configured resolver supplies a provider.</returns>
    public virtual bool TryGetProvider<TProvider>(
        MicroBundleProviderReference reference,
        out TProvider? provider)
        where TProvider : class
    {
        provider = null;
        if (!IsDeclaredProvider(reference) || _providerResolver is null)
            return false;

        if (!_providerResolver.TryResolve(reference, out provider) || provider is null)
        {
            provider = null;
            return false;
        }

        return true;
    }

    /// <summary>Checks the exact provider owner, bundle version, and declaration against the resolved closure.</summary>
    protected bool IsDeclaredProvider(MicroBundleProviderReference reference)
    {
        if (!reference.IsValid ||
            !_bundles.TryGetValue(reference.BundleId, out var bundle) ||
            !string.Equals(bundle.Descriptor.Version, reference.BundleVersion, StringComparison.Ordinal))
            return false;

        return bundle.Descriptor.Providers.Any(candidate =>
            string.Equals(candidate.Id, reference.ProviderId, StringComparison.Ordinal) &&
            string.Equals(candidate.ContractVersion, reference.ContractVersion, StringComparison.Ordinal));
    }
}

/// <summary>
/// Preparation context whose requester identity is derived from the exact bundle
/// whose Prepare callback FSM_COS is currently invoking.
/// </summary>
internal sealed class ConsumerScopedMicroBundlePreparationContext :
    MicroBundlePreparationContext,
    IConsumerScopedMicroBundlePreparationContext
{
    private readonly IConsumerScopedMicroBundleProviderResolver _consumerScopedProviderResolver;

    internal ConsumerScopedMicroBundlePreparationContext(
        ulong runtimeId,
        IMicroBundle requesterBundle,
        IReadOnlyDictionary<ulong, IMicroBundle> bundles,
        IConsumerScopedMicroBundleProviderResolver consumerScopedProviderResolver,
        IReadOnlyList<MicroBundleProviderReference> providers)
        : base(runtimeId, bundles, null, providers)
    {
        ArgumentNullException.ThrowIfNull(requesterBundle);
        _consumerScopedProviderResolver = consumerScopedProviderResolver
            ?? throw new ArgumentNullException(nameof(consumerScopedProviderResolver));

        if (requesterBundle.Id != requesterBundle.Descriptor.Id)
            throw new InvalidOperationException(
                "The preparing MicroBundle runtime ID must match its materialized descriptor ID.");

        Requester = new MicroBundleRequesterReference(
            requesterBundle.Descriptor.Id,
            requesterBundle.Descriptor.Version);
        if (!Requester.IsValid)
            throw new InvalidOperationException("The preparing MicroBundle has an invalid requester identity.");
    }

    /// <summary>Gets the exact bundle identity whose preparation callback is currently executing.</summary>
    public MicroBundleRequesterReference Requester { get; }

    /// <summary>Attempts to resolve a provider using the exact identity of the currently preparing consumer.</summary>
    /// <typeparam name="TProvider">The provider contract type requested by the preparing bundle.</typeparam>
    /// <param name="reference">The provider declaration, including its owner and exact versions.</param>
    /// <param name="provider">Receives the resolved provider when successful; otherwise <see langword="null"/>.</param>
    /// <returns><see langword="true"/> when the consumer-scoped resolver supplies the declared provider.</returns>
    public override bool TryGetProvider<TProvider>(
        MicroBundleProviderReference reference,
        out TProvider? provider)
        where TProvider : class
    {
        provider = null;
        if (!IsDeclaredProvider(reference) ||
            !_consumerScopedProviderResolver.TryResolve(Requester, reference, out provider) ||
            provider is null)
        {
            provider = null;
            return false;
        }

        return true;
    }
}

#endif
