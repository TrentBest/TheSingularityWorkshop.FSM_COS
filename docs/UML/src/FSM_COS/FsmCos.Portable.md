<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# FsmCos.Portable

**Source:** [`src/FSM_COS/FsmCos.Portable.cs`](../../../../src/FSM_COS/FsmCos.Portable.cs)  
**Source baseline:** `3183aee9fc429bbed028f5f88b919c40c58d27be`  
**Source file blob:** `cbcbfe215a20499cd423be25455694d227946941`  
**Authorship:** manually authored and checked against the current development source.

## Purpose

This partial source file adds the portable composition implementation to the existing `FsmCos` class. It is not a separate runtime or composition engine. The code is compiled only in repository-source integration mode.

## Added members

| Member | Responsibility |
|---|---|
| `ExecutePortable(...)` | Maps portable roots through explicit bindings, constructs the internal numeric compatibility manifest, and calls the existing composition path with the full binding set. |
| `ExecutePortableWithConsumerScopedProviderResolver(...)` | Performs the same mapping and delegates to the existing consumer-scoped provider path. |
| `CreateNumericCompatibilityManifest(...)` | Rejects empty/oversized/invalid/digestless roots, collapses duplicate identical roots, rejects conflicting revisions, validates each root binding and materialized portable identity, and creates numeric root entries internally. |

## Invariants and limits

- The host must preload the complete artifact closure and pass the binding set produced for the same materialized catalog.
- Each root must be canonical, exact-version, and SHA-256 pinned.
- A root binding must match the exact ontology, version, materialized portable object, Domain ID, and verified digest.
- The existing `ExecuteCore` validates the full transitive portable dependency projection before any `Load` callback.
- The portable overload does not retrieve bytes, allocate platform slots, publish catalog generations, or activate the host.
- Digestless exact-version resolution and an atomic preload-plus-host-activation transaction remain unimplemented.

## Evidence

- Source: [FsmCos.Portable.cs](../../../../src/FSM_COS/FsmCos.Portable.cs)
- Type contract: [IPortableFsmCos](IPortableFsmCos.md)
- Runtime request: [PortableRuntimeManifest](PortableRuntimeManifest.md)
- Tests: [PortableRuntimeManifestTests](../../tests/FSM_COS.Tests/PortableRuntimeManifestTests.md) and [PortableMicroBundleBindingTests](../../tests/FSM_COS.Tests/PortableMicroBundleBindingTests.md)
- Usage: [Portable Runtime Manifest](../../../PORTABLE_RUNTIME_MANIFEST.md)

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>
