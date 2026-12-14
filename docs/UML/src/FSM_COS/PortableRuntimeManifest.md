<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# PortableRuntimeManifest

**Source:** [`src/FSM_COS/PortableRuntimeManifest.cs`](../../../../src/FSM_COS/PortableRuntimeManifest.cs)  
**Source baseline:** `3183aee9fc429bbed028f5f88b919c40c58d27be`  
**Source file blob:** `1de9ad6cf1706e9a47b9a5f9a34d550488f6a499`  
**Authorship:** manually authored and checked against the repository-source integration declaration.

## Purpose

Carries portable Experience root declarations into the FSM_COS composition boundary. Each root is identified by canonical ontology, exact version, and SHA-256. The type also carries the host runtime ID and optional host-owned state context and semantic intent.

This is a runtime projection, not the serialized Experience-manifest schema. Experience authoring and publication retain ownership of that schema.

## Contract card

| Member | Meaning |
|---|---|
| `RuntimeId` | Host-assigned identity for this composition request. |
| `Bundles` | Portable ontology/version/digest root references. |
| `ExperienceContext` | Optional host-owned state context for composition arbitration. |
| `Intent` | Optional host-supplied semantic intent. |

The type is compiled only with `WORKSHOP_USE_REPOSITORY_SOURCES`; it is not part of the ordinary public-package consumer surface.

## Invariants and boundaries

- Root declarations contain no Repository storage address, Domain numeric ID, or platform-local slot.
- Digestless roots are rejected by the portable FSM_COS entry point; no inventory-order or implicit-latest fallback exists.
- Repeated identical root references are collapsed; conflicting revisions for one ontology fail closed.
- A binding set is required to reconcile each portable root with its materialized Domain object.
- The complete dependency projection is validated before the first `Load` callback.
- The host still owns artifact preload, Experience-manifest serialization, activation, and lifecycle.

## Example

```csharp
var manifest = new PortableRuntimeManifest(
    runtimeId,
    [new PortableMicroBundleReference(ontology, exactVersion, sha256)],
    experienceContext,
    intent);

RuntimeAssembly assembly = portableCos.ExecutePortable(manifest, bindings);
```

## Evidence

- Source: [PortableRuntimeManifest.cs](../../../../src/FSM_COS/PortableRuntimeManifest.cs)
- Consumer API: [IPortableFsmCos](IPortableFsmCos.md)
- Implementation: [FsmCos.Portable](FsmCos.Portable.md)
- Tests: [PortableRuntimeManifestTests](../../tests/FSM_COS.Tests/PortableRuntimeManifestTests.md)
- Full usage and failure boundary: [Portable Runtime Manifest](../../../PORTABLE_RUNTIME_MANIFEST.md)

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>
