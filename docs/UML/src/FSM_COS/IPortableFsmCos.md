<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# IPortableFsmCos

**Source:** [`src/FSM_COS/IPortableFsmCos.cs`](../../../../src/FSM_COS/IPortableFsmCos.cs)  
**Source baseline:** `3183aee9fc429bbed028f5f88b919c40c58d27be`  
**Source file blob:** `393fc1ee4c99672810c0f8d1f9d1a45ea8ed1fc8`  
**Authorship:** manually authored and checked against the repository-source integration declaration.

## Purpose

Defines the optional source-integration interface for composing portable ontology-based roots. It is separate from `IFsmCos`, preserving the existing numeric compatibility interface for current package consumers and any external implementers.

## Contract card

| Member | Meaning |
|---|---|
| `ExecutePortable(manifest, domainBindingSet, configurationSource)` | Composes portable roots after the host has preloaded the immutable artifact closure and supplied explicit platform-to-Domain bindings. |
| `ExecutePortableWithConsumerScopedProviderResolver(...)` | Performs the same portable mapping while applying host-enforced per-requester provider grants. |

The interface and its methods exist only when `WORKSHOP_USE_REPOSITORY_SOURCES` is defined. It is not part of the ordinary published FSM_COS package.

## Responsibilities and non-goals

- Accept portable root declarations without requiring caller-authored numeric manifest entries.
- Require an explicit binding set; it does not retrieve artifacts or allocate slots.
- Preserve the existing FSM_COS composition kernel and dependency projection checks.
- Preserve consumer-scoped provider authorization when that optional path is selected.
- It does not define the serialized Experience-manifest schema, trust publishers, sandbox bundle code, activate an Experience, or execute workflows.

## Example

```csharp
IPortableFsmCos portableCos = new FsmCos(repositoryCatalog);
RuntimeAssembly assembly = portableCos.ExecutePortable(portableManifest, bindings);
```

## Evidence

- Source: [IPortableFsmCos.cs](../../../../src/FSM_COS/IPortableFsmCos.cs)
- Implementation: [FsmCos.Portable](FsmCos.Portable.md)
- Existing compatibility contract: [IFsmCos](IFsmCos.md)
- Tests: [PortableRuntimeManifestTests](../../tests/FSM_COS.Tests/PortableRuntimeManifestTests.md)
- Usage guide: [Portable Runtime Manifest](../../../PORTABLE_RUNTIME_MANIFEST.md)

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>
