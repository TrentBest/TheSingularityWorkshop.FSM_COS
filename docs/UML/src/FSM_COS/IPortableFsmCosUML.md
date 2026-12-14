<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# IPortableFsmCos — UML neighborhood

**Target:** `TheSingularityWorkshop.FSM_COS.IPortableFsmCos`  
**Evidence class:** manually authored, source-checked structural view.  
**Source page:** [IPortableFsmCos.md](IPortableFsmCos.md)  
**Source declaration:** [IPortableFsmCos.cs](../../../../src/FSM_COS/IPortableFsmCos.cs)  
**Generation status:** not generated.

## Target type model

~~~mermaid
classDiagram
    class IPortableFsmCos {
        <<interface>>
        +ExecutePortable(manifest, bindings, configurationSource) RuntimeAssembly
        +ExecutePortableWithConsumerScopedProviderResolver(manifest, bindings, resolver, configurationSource) RuntimeAssembly
    }
    class FsmCos
    class PortableRuntimeManifest
    class PlatformMicroBundleDomainBindingSet
    class IConsumerScopedMicroBundleProviderResolver
    class RuntimeAssembly
    FsmCos ..|> IPortableFsmCos : repository-source build
    IPortableFsmCos ..> PortableRuntimeManifest : consumes
    IPortableFsmCos ..> PlatformMicroBundleDomainBindingSet : requires
    IPortableFsmCos ..> IConsumerScopedMicroBundleProviderResolver : optional scoped grants
    IPortableFsmCos ..> RuntimeAssembly : returns
~~~

## Consumers and boundary

The host obtains a complete materialized closure and binding set from its portable Repository adapter. The portable interface accepts portable roots plus that binding set. It does not replace `IFsmCos` or alter the default package consumer surface.

## Use cases

1. **Actor:** repository-source host. **Goal:** compose portable roots without manually translating ontology to Domain IDs. **Precondition:** artifact closure is already materialized and represented by a binding set. **Success:** FSM_COS composes and returns a RuntimeAssembly. **Alternative:** missing/mismatched bindings fail before loading.
2. **Actor:** host with per-consumer capability grants. **Goal:** compose portable roots while preserving requester-scoped provider authorization. **Success:** the consumer-scoped resolver receives FSM_COS-derived requester identity. **Alternative:** denied or mismatched provider requests fail closed; no unscoped fallback occurs.

## Coverage notes

- The interface is conditionally compiled for repository-source integration only.
- The ordinary `IFsmCos` numeric API remains unchanged.
- The interface does not imply artifact safety, host activation, or workflow execution.

See [class neighborhood standard](../../Standard/CLASS_NEIGHBORHOODS.md), [traceability standard](../../Standard/TRACEABILITY.md), and the [coverage inventory](../../INVENTORY.md).

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>
