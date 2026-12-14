namespace TheSingularityWorkshop.FSM_COS;

/// <summary>Composes a runtime from a manifest and optional external configuration.</summary>
public interface IFsmCos
{
    RuntimeAssembly Execute(
        RuntimeManifest manifest,
        IMicroBundleConfigurationSource? configurationSource = null);

#if WORKSHOP_USE_REPOSITORY_SOURCES || WORKSHOP_ENABLE_TYPED_PROVIDER_PREPARATION
    /// <summary>Composes with an optional host-supplied typed provider resolver.</summary>
    RuntimeAssembly Execute(
        RuntimeManifest manifest,
        IMicroBundleConfigurationSource? configurationSource,
        TheSingularityWorkshop.MicroBundleDomain.IMicroBundleProviderResolver? providerResolver);

    /// <summary>Composes using a host resolver that applies grants to the actual requesting MicroBundle.</summary>
    RuntimeAssembly ExecuteWithConsumerScopedProviderResolver(
        RuntimeManifest manifest,
        IMicroBundleConfigurationSource? configurationSource,
        TheSingularityWorkshop.MicroBundleDomain.IConsumerScopedMicroBundleProviderResolver consumerScopedProviderResolver);

#if WORKSHOP_USE_REPOSITORY_SOURCES
    /// <summary>Composes portable MicroBundles with consumer-scoped provider grants and explicit Domain bindings.</summary>
    RuntimeAssembly ExecuteWithConsumerScopedProviderResolver(
        RuntimeManifest manifest,
        IMicroBundleConfigurationSource? configurationSource,
        TheSingularityWorkshop.MicroBundleDomain.IConsumerScopedMicroBundleProviderResolver consumerScopedProviderResolver,
        PlatformMicroBundleDomainBindingSet domainBindingSet);
#endif

#if WORKSHOP_USE_REPOSITORY_SOURCES
    /// <summary>Composes portable MicroBundles only after validating their platform-to-Domain dependency projection.</summary>
    RuntimeAssembly Execute(
        RuntimeManifest manifest,
        IMicroBundleConfigurationSource? configurationSource,
        TheSingularityWorkshop.MicroBundleDomain.IMicroBundleProviderResolver? providerResolver,
        PlatformMicroBundleDomainBindingSet? domainBindingSet);
#endif
#endif

    /// <summary>Attempts composition and returns phase-aware diagnostics instead of throwing.</summary>
    RuntimeCompositionResult TryExecute(
        RuntimeManifest manifest,
        IMicroBundleConfigurationSource? configurationSource = null);

#if WORKSHOP_USE_REPOSITORY_SOURCES || WORKSHOP_ENABLE_TYPED_PROVIDER_PREPARATION
    /// <summary>Attempts composition with an optional host-supplied typed provider resolver.</summary>
    RuntimeCompositionResult TryExecute(
        RuntimeManifest manifest,
        IMicroBundleConfigurationSource? configurationSource,
        TheSingularityWorkshop.MicroBundleDomain.IMicroBundleProviderResolver? providerResolver);

    /// <summary>Attempts composition using host-enforced consumer-scoped provider grants.</summary>
    RuntimeCompositionResult TryExecuteWithConsumerScopedProviderResolver(
        RuntimeManifest manifest,
        IMicroBundleConfigurationSource? configurationSource,
        TheSingularityWorkshop.MicroBundleDomain.IConsumerScopedMicroBundleProviderResolver consumerScopedProviderResolver);

#if WORKSHOP_USE_REPOSITORY_SOURCES
    /// <summary>Attempts portable composition with consumer-scoped provider grants and explicit Domain bindings.</summary>
    RuntimeCompositionResult TryExecuteWithConsumerScopedProviderResolver(
        RuntimeManifest manifest,
        IMicroBundleConfigurationSource? configurationSource,
        TheSingularityWorkshop.MicroBundleDomain.IConsumerScopedMicroBundleProviderResolver consumerScopedProviderResolver,
        PlatformMicroBundleDomainBindingSet? domainBindingSet);
#endif

#if WORKSHOP_USE_REPOSITORY_SOURCES
    /// <summary>Attempts portable composition with an explicit platform-to-Domain binding set.</summary>
    RuntimeCompositionResult TryExecute(
        RuntimeManifest manifest,
        IMicroBundleConfigurationSource? configurationSource,
        TheSingularityWorkshop.MicroBundleDomain.IMicroBundleProviderResolver? providerResolver,
        PlatformMicroBundleDomainBindingSet? domainBindingSet);
#endif
#endif
}
