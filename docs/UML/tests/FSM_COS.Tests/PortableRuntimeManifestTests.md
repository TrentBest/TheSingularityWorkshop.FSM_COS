<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# PortableRuntimeManifestTests

**Source:** [`tests/FSM_COS.Tests/PortableRuntimeManifestTests.cs`](../../../../../../tests/FSM_COS.Tests/PortableRuntimeManifestTests.cs)  
**Test scope:** repository-source integration only (`WORKSHOP_USE_REPOSITORY_SOURCES`).

## Scenarios

| Scenario | Expected proof |
|---|---|
| Portable root with transitive dependency | FSM_COS maps ontology roots through explicit bindings and composes the dependency-first closure without caller-authored numeric root IDs. |
| Digestless root | Rejected before any bundle is loaded. |
| Materialized version differs from requested root | Rejected before loading. |
| Conflicting immutable revisions for one ontology | Rejected before loading. |

## Evidence boundary

These tests exercise the source-integration API and test fixture catalog. They do not prove Repository network transport, artifact publisher trust, public-package availability, host activation, or deployment. The Repository integration suite separately exercises the real `RestPortableMicroBundleCatalog` → `IPortableFsmCos` hand-off.

- Source: [PortableRuntimeManifestTests.cs](../../../../../../tests/FSM_COS.Tests/PortableRuntimeManifestTests.cs)
- Implementation: [FsmCos.Portable.cs](../../../../src/FSM_COS/FsmCos.Portable.cs)
- Real adapter integration: [RestPortableMicroBundleCatalogTests.cs](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/blob/development/tests/FSM_COS/TheSingularityWorkshop.MicroBundleRepository.FSM_COS.Tests/RestPortableMicroBundleCatalogTests.cs)

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>
