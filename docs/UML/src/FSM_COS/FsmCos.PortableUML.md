<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# FsmCos.Portable — UML neighborhood

**Target:** `TheSingularityWorkshop.FSM_COS.FsmCos` portable partial implementation  
**Evidence class:** manually authored, source-checked structural view.  
**Source page:** [FsmCos.Portable.md](FsmCos.Portable.md)  
**Source declaration:** [FsmCos.Portable.cs](../../../../src/FSM_COS/FsmCos.Portable.cs)  
**Generation status:** not generated.

## Target implementation model

~~~mermaid
classDiagram
    class FsmCos {
        +ExecutePortable(manifest, bindings, configurationSource) RuntimeAssembly
        +ExecutePortableWithConsumerScopedProviderResolver(manifest, bindings, resolver, configurationSource) RuntimeAssembly
        -CreateNumericCompatibilityManifest(manifest, bindings) RuntimeManifest
    }
    class PortableRuntimeManifest
    class PlatformMicroBundleDomainBindingSet
    class RuntimeManifest
    class IPortableFsmCos
    class IConsumerScopedMicroBundleProviderResolver
    FsmCos ..|> IPortableFsmCos
    FsmCos ..> PortableRuntimeManifest : validates roots
    FsmCos ..> PlatformMicroBundleDomainBindingSet : resolves portable roots
    FsmCos ..> RuntimeManifest : internal compatibility projection
    FsmCos ..> IConsumerScopedMicroBundleProviderResolver : optional scoped preparation
~~~

## Control-flow boundary

1. Validate the portable request and root count.
2. Require a valid, digest-pinned reference for each root.
3. Collapse identical duplicate references and reject conflicting revisions for one ontology.
4. Resolve each root through the explicit binding set and verify exact version, materialized identity, Domain ID, and verified digest.
5. Construct the numeric compatibility manifest internally.
6. Invoke the existing composition path with the complete binding set; the core validates the full dependency projection before loading.

## Use cases

1. **Actor:** host. **Goal:** compose a portable Experience root. **Precondition:** the host has a preloaded artifact closure and its binding set. **Success:** the existing kernel returns a RuntimeAssembly. **Alternative:** invalid identity, digestless root, conflicting revision, missing binding, or version/digest mismatch fails before Load.
2. **Actor:** host requiring per-consumer capability grants. **Goal:** preserve consumer-scoped provider authorization while composing portable roots. **Success:** the portable request uses the existing scoped preparation path. **Alternative:** denied/mismatched provider access returns false or composition fails in the existing provider-preparation phase.

## Coverage notes

- This source file extends the existing class; it does not add a second composition algorithm.
- The methods are repository-source-only and are not in the default published package.
- The page is a manually authored structural/control-flow view, not a generated trace.

See [class neighborhood standard](../../Standard/CLASS_NEIGHBORHOODS.md), [traceability standard](../../Standard/TRACEABILITY.md), and the [coverage inventory](../../INVENTORY.md).

<!-- The Singularity Workshop footer -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>
