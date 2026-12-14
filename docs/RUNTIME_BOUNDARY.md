<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# FSM_COS Runtime Boundary

**FSM_COS composes a runtime; FSM_Execution owns workflow execution where integrated; the host supplies capabilities and manifestation.** This page is the explicit boundary checklist. For the domain model, see [Domain](DOMAIN.md); for the execution path, see [Architecture](ARCHITECTURE.md).

![FSM_COS runtime boundary: the composition kernel returns RuntimeAssembly across a boundary to execution orchestration and host-owned platform integration.](assets/runtime-boundary.svg)

## 01 — What is the runtime handoff?

### The handoff

```text
RuntimeManifest + host-supplied catalog + optional configuration
                              │
                              ▼
                           FSM_COS
             resolve → validate → load → arbitrate
                              │
                              ▼
                       RuntimeAssembly
                              │
                              ▼
         optional RuntimeExperienceHost / Registry
          retain assemblies + select runtime ID only
                              │
                              ▼
                FSM_Execution / host / Experience
```

## 02 — Why is this boundary important?

### Important non-promises

- A catalog is a resolution boundary, not necessarily a downloader.
- A content-hash field is metadata; this package does not fetch and verify artifact bytes from it.
- A successful load does not prove arbitrary bundles are semantically compatible.
- Bounded arbitration provides a defined convergence step, not a sandbox or transactional rollback. On failed loading or arbitration, FSM_COS can invoke the optional `IMicroBundleRollback` compensation contract in reverse attempt order; bundles without it and irreversible external effects cannot be undone.
- A `RuntimeAssembly` is a successful composition handoff, not a running application or live-update manager.
- Planning metadata for staged loading does not activate deferred loading in the current composition path.

For threat assumptions, resource limits, and in-process trust boundaries, read [Security](../SECURITY.md). For exact staged metadata behavior, read [Staged Manifest Loading](STAGED_MANIFEST_LOADING.md).

## 03 — How are responsibilities divided?

### Inside FSM_COS

The current composition path:

1. Resolves requested MicroBundles by identity and version through the supplied catalog.
2. Discovers and validates the reachable dependency closure before bundle loading.
3. Obtains optional configuration through the supplied configuration-source contract.
4. Loads prerequisites before dependent bundles.
5. Runs bounded arbitration and returns `RuntimeAssembly` only after convergence.

The collection views on the alpha.7 result and plan types are read-only snapshots of collection structure. They do not make the domain-owned MicroBundle instances immutable.

FSM_COS also provides optional `RuntimeExperienceHost` and `RuntimeExperienceRegistry` helpers. They retain multiple successfully composed `RuntimeAssembly` instances and track one explicitly selected runtime ID. `ComposeAndRegister` does not activate a new assembly automatically; selection changes only registry metadata. This does not execute a workflow, switch an application process, unload a bundle, or dispose resources. See [Runtime Experiences](RUNTIME_EXPERIENCES.md).

### Outside FSM_COS

| Responsibility | Owner |
|---|---|
| Finding and delivering artifacts | Host/repository/catalog integration |
| Interpreting configuration bytes | The relevant MicroBundle |
| Serializing manifests or configuration | Serialization layer, such as [FSM_Serialization](https://github.com/TrentBest/TheSingularityWorkshop.FSM_Serialization) |
| Workflow execution and retained workflow lifecycle | [FSM_Execution](https://github.com/TrentBest/TheSingularityWorkshop.FSM_Execution), for its own workflow contract; direct RuntimeAssembly integration is not implemented |
| Selected runtime identity metadata among retained composition results | `RuntimeExperienceRegistry` (optional FSM_COS helper) |
| Platform capabilities, application-specific lifecycle, UI, and presentation | Host and its adapters |
| Rendering GUI, browser pages, desktop windows, or Unity scenes | Host-specific presentation/integration layer |
| User interaction policy, permissions, credentials, networking, and storage | Host and its chosen infrastructure |
| Executing a selected assembly, switching a running application/process, activating deferred bundles, refreshing a live assembly, unloading/disposal, and retirement | Not implemented by the current FSM_COS package |

FSM_COS consumes FSM_API state/context primitives; it does not own application execution. It consumes the MicroBundleDomain contract; that does not make it the owner of the MicroBundle domain. FSM_Execution owns the Workshop workflow execution and scheduling boundary where integrated, but its current workflow contract is not yet connected to `RuntimeAssembly`.

## 04 — See it in a minute

Run the [minimal consumer recipe](../samples/FSM_COS.MinimalConsumer/Program.md) to observe a real dependency-first composition and its expected output. This proves the composition path, not application execution or presentation.

## 05 — Choose your next step

### The invariant

**Compose the request. Return the assembled result. Leave workflow execution to FSM_Execution where integrated, and platform manifestation to the host.**

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>
