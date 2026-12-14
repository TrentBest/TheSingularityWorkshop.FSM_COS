![The Singularity Workshop animated moniker](https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Renderer/development/docs/assets/moniker.svg)

# FsmCos

**Source:** [`src/FSM_COS/FsmCos.cs`](../../../../src/FSM_COS/FsmCos.cs)  
**Interface:** [`IFsmCos.cs`](../../../../src/FSM_COS/IFsmCos.cs)  
**Source baseline:** `3183aee9fc429bbed028f5f88b919c40c58d27be`  
**Source file blob:** `616244d351fa4133bb58eed85eb92613b78b36f7`  
**Authorship:** manually authored and checked against the current `development` source; not GUI.SVG-generated.

## Purpose

`FsmCos` is the composition engine. It takes a runtime manifest, resolves requested MicroBundles and their dependency closure through the domain-owned catalog, validates identity and dependency constraints, performs bounded arbitration, and returns a `RuntimeAssembly` when composition succeeds.

## UML class card

~~~mermaid
classDiagram
    class IFsmCos {
        <<interface>>
        +Execute(manifest, configurationSource) RuntimeAssembly
        +Execute(manifest, configurationSource, providerResolver) RuntimeAssembly
        +TryExecute(manifest, configurationSource, providerResolver) RuntimeCompositionResult
        +Execute(manifest, configurationSource, providerResolver, domainBindingSet) RuntimeAssembly
        +TryExecute(manifest, configurationSource, providerResolver, domainBindingSet) RuntimeCompositionResult
    }
    class FsmCos {
        +DefaultMaximumArbitrationRounds$
        +DefaultMaximumBundleCount$
        +DefaultMaximumDependencyRequestCount$
        +DefaultMaximumConfigurationBytes$
        +FsmCos(catalog, maximumArbitrationRounds)
        +FsmCos(catalog, maximumArbitrationRounds, maximumBundleCount, maximumDependencyRequestCount)
        +FsmCos(catalog, maximumArbitrationRounds, maximumBundleCount, maximumDependencyRequestCount, maximumConfigurationBytes)
        +Execute(manifest, configurationSource) RuntimeAssembly
        +ExecutePortable(manifest, bindings, configurationSource) RuntimeAssembly
        +ExecutePortableWithConsumerScopedProviderResolver(manifest, bindings, resolver, configurationSource) RuntimeAssembly
    }
    class IMicroBundleCatalog {
        <<interface>>
        +TryResolve(bundleId, version, bundle) bool
        +TryResolve(bundleId, bundle) bool
    }
    class IMicroBundleConfigurationSource {
        <<interface>>
        +TryGetConfiguration(runtimeId, bundleId, version, configuration) bool
    }
    class IMicroBundleProviderResolver {
        <<interface>>
        +TryResolve<TProvider>(reference, provider) bool
    }
    class IMicroBundlePreparable {
        <<interface>>
        +Prepare(context) void
    }
    class IMicroBundlePreparationContext {
        <<interface>>
        +RuntimeId
        +Providers
        +TryGetProvider<TProvider>(reference, provider) bool
    }
    class PlatformMicroBundleDomainBindingSet
    class IPortableFsmCos\n        <<interface>>
    class PortableRuntimeManifest
    class RuntimeManifest
    class RuntimeAssembly
    class IMicroBundle

    FsmCos ..|> IFsmCos\n    FsmCos ..|> IPortableFsmCos
    FsmCos --> IMicroBundleCatalog : required catalog
    FsmCos ..> IMicroBundleConfigurationSource : optional configuration
    FsmCos ..> IMicroBundleProviderResolver : optional source-integration resolver
    FsmCos ..> IMicroBundlePreparable : pre-load callbacks
    FsmCos ..> IMicroBundlePreparationContext : supplies to preparable bundles
    FsmCos ..> PlatformMicroBundleDomainBindingSet : validates portable closure before activation
    FsmCos ..> RuntimeManifest : consumes compatibility form\n    FsmCos ..> PortableRuntimeManifest : source-integration roots
    FsmCos ..> RuntimeAssembly : returns
    RuntimeAssembly o-- "0..*" IMicroBundle : assembled bundles
~~~

The diagram abbreviates parameter and nullable annotations for readability. For exact signatures, the linked C# source is authoritative.

See [FsmCos.Portable](FsmCos.Portable.md), [IPortableFsmCos](IPortableFsmCos.md), and [PortableRuntimeManifest](PortableRuntimeManifest.md) for the conditional portable-root entry point.\n\n## Important boundaries

- **Catalog vs. composition:** `IMicroBundleCatalog` resolves domain-owned bundles. `FsmCos` validates and composes them; it does not own the domain's MicroBundle implementation.
- **Configuration:** the optional `IMicroBundleConfigurationSource` provides per-runtime, per-bundle configuration. It is not a repository or artifact-localization API.
- **Portable dependency projection:** source integration requires an explicit `PlatformMicroBundleDomainBindingSet` whenever the resolved closure contains `IPortableMicroBundle`. FSM_COS checks each portable identity, exact version, optional materializer-verified digest, unique platform-slot/Domain-ID mapping, descriptor dependency set, runtime request set, and configuration bytes after resolution and before provider preparation or `Load`. The additive `IPortableFsmCos` contract accepts `PortableRuntimeManifest` roots and performs the numeric compatibility projection internally; it does not change the existing `IFsmCos` interface.
- **Provider preparation:** in the development-source integration build, the host may supply an exact typed provider resolver. FSM_COS validates declared owner/provider versions and invokes optional `IMicroBundlePreparable` callbacks in deterministic bundle-ID order before any `Load` callback. This source integration does not define GUI-specific types.
- **Arbitration:** the default maximum is 10 rounds. Bounded convergence is a resource/safety boundary, not proof that arbitrary bundle semantics are compatible.
- **Returned assembly:** `RuntimeAssembly` is a result model for the host. It is not a UI renderer, process scheduler, or rollback boundary.

## Use cases

1. A host requests a runtime by supplying a `RuntimeManifest`.
2. A host supplies optional configuration for a particular runtime and resolved bundle version.
3. A source-integration host supplies portable roots plus a materialized binding set through `IPortableFsmCos`, without constructing numeric root entries itself.\n4. A test injects a catalog and deliberately small resource limits to verify rejection of pathological inputs.



---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>
