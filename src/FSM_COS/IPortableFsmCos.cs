#if WORKSHOP_USE_REPOSITORY_SOURCES
using TheSingularityWorkshop.MicroBundleDomain;

namespace TheSingularityWorkshop.FSM_COS;

/// <summary>
/// Optional source-integration contract for composing from portable ontology-based roots.
/// The existing <see cref="IFsmCos"/> numeric compatibility interface remains unchanged.
/// </summary>
public interface IPortableFsmCos
{
    /// <summary>Composes portable roots after the host preloads their artifact closure and supplies its explicit bindings.</summary>
    RuntimeAssembly ExecutePortable(
        PortableRuntimeManifest manifest,
        PlatformMicroBundleDomainBindingSet domainBindingSet,
        IMicroBundleConfigurationSource? configurationSource = null);

    /// <summary>Composes portable roots while enforcing consumer-scoped provider grants.</summary>
    RuntimeAssembly ExecutePortableWithConsumerScopedProviderResolver(
        PortableRuntimeManifest manifest,
        PlatformMicroBundleDomainBindingSet domainBindingSet,
        IConsumerScopedMicroBundleProviderResolver consumerScopedProviderResolver,
        IMicroBundleConfigurationSource? configurationSource = null);
}
#endif
