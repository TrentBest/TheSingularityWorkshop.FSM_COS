<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# ResolvedRuntimeTests

**Source:** [`tests/FSM_COS.Tests/ResolvedRuntimeTests.cs`](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/blob/development/tests/FSM_COS.Tests/ResolvedRuntimeTests.cs)  
**Build surface:** `WORKSHOP_USE_REPOSITORY_SOURCES` only.  
**Purpose:** Verify the source-integration pre-resolved composition path and the conditional `RuntimeAssembly` resolved-configuration projection.

## Behavior coverage

| Test | Contract exercised |
|---|---|
| `Pre_resolved_manifest_skips_arbitration_and_exposes_restorable_configuration` | A manifest marked arbitration-resolved skips arbitration and returns the exported configuration through `TryGetResolvedConfiguration`. |
| `Resolved_configuration_export_is_snapshotted_before_the_bundle_can_mutate_it` | The assembly retains the bytes captured at composition time even if the bundle later mutates its exported backing buffer. |
| `Pre_resolved_manifest_keeps_dependencies_out_of_roots_but_loads_the_full_closure` | The published flat load plan can contain dependencies without promoting them to authored roots; the full closure still loads in dependency order. |
| `Pre_resolved_manifest_rejects_bundle_without_resolved_configuration_contract` | A pre-resolved manifest fails closed when a loaded bundle cannot export the resolved-configuration contract. |

## Scope and limits

These tests are conditional source-integration tests, not evidence that the default published NuGet package exposes `ResolvedConfigurations` or `TryGetResolvedConfiguration`. The API is intentionally compiled only when `WORKSHOP_USE_REPOSITORY_SOURCES` is enabled.

The tests cover the source-side composition and result projection. They do not prove a complete repository publication workflow, external artifact persistence, cross-process configuration storage, or host execution lifecycle.
<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>
