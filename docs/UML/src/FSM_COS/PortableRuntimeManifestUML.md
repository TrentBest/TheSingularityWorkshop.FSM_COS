<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# PortableRuntimeManifest — UML neighborhood

**Target:** `TheSingularityWorkshop.FSM_COS.PortableRuntimeManifest`  
**Evidence class:** manually authored, source-checked structural view.  
**Source page:** [PortableRuntimeManifest.md](PortableRuntimeManifest.md)  
**Source declaration:** [PortableRuntimeManifest.cs](../../../../src/FSM_COS/PortableRuntimeManifest.cs)  
**Generation status:** not generated; no serialized-manifest or runtime trace is implied.

## Target type model

~~~mermaid
classDiagram
    class PortableRuntimeManifest {
        +RuntimeId: ulong
        +Bundles: IReadOnlyList~PortableMicroBundleReference~
        +ExperienceContext: IStateContext
        +Intent: SemanticIntent
    }
    class PortableMicroBundleReference
    class IStateContext
    class SemanticIntent
    PortableRuntimeManifest *-- "1..*" PortableMicroBundleReference : portable roots
    PortableRuntimeManifest ..> IStateContext : optional host context
    PortableRuntimeManifest ..> SemanticIntent : optional intent
~~~

## Consumers and boundary

- The host or Experience adapter creates this runtime projection from its authored portable manifest.
- `IPortableFsmCos` consumes it together with an explicit `PlatformMicroBundleDomainBindingSet`.
- FSM_COS maps portable roots internally to the existing numeric composition kernel.
- Repository artifact addresses and platform-local slots are deliberately absent from this type.

## Use cases

1. **Actor:** Experience host. **Goal:** request portable roots without inventing or copying Domain numeric IDs. **Trigger:** the host has selected an immutable Experience revision. **Success:** a portable runtime request is ready for binding-based composition. **Alternative:** invalid or digestless references are rejected before composition.
2. **Actor:** host integration. **Goal:** preserve optional arbitration context and semantic intent. **Trigger:** the host has context/intent available. **Success:** those host-owned values accompany the root declarations. **Alternative:** absent optional values remain absent; the type does not infer them.

## Coverage notes

- This is a runtime projection, not the serialized Experience-manifest schema.
- The portable contract is repository-source-only until the additive Domain package is separately released.
- The diagram is structural; artifact retrieval and dependency validation are evidenced by separate implementation and tests.

See [class neighborhood standard](../../Standard/CLASS_NEIGHBORHOODS.md), [traceability standard](../../Standard/TRACEABILITY.md), and the [coverage inventory](../../INVENTORY.md).

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>
