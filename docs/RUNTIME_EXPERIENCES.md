![The Singularity Workshop animated moniker](https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg)

# Runtime Experiences and the Experience Registry

FSM_COS does more than compose one requested set of MicroBundles. It also provides a small host-side coordinator and registry for retaining multiple successful composition results and selecting which runtime identity a host currently regards as active.

This is **composition-result retention and selection metadata**, not workflow execution, application activation, presentation, or resource unloading.

## Public surface

| Type | Responsibility |
|---|---|
| `RuntimeExperienceHost` | Calls `IFsmCos.Execute`, registers the returned `RuntimeAssembly`, and exposes explicit selection operations. |
| `RuntimeExperienceRegistry` | Retains assemblies by `RuntimeId`, exposes read-only membership snapshots, and tracks one active runtime ID. |
| `RuntimeAssembly` | The successful composition result retained by the registry. |

## Lifecycle

```text
RuntimeManifest
     │
     ▼
RuntimeExperienceHost.ComposeAndRegister
     │
     ▼
RuntimeExperienceRegistry.TryReserve(runtimeId)
     │
     ▼
IFsmCos.Execute → RuntimeAssembly
     │
     ▼
RuntimeExperienceRegistry.TryRegisterReserved
     │
     ├── TryActivate(runtimeId) → active selection metadata
     ├── ClearActive()          → no active selection
     └── TryRemove(runtimeId)   → forget registry entry
```

`ComposeAndRegister` reserves the manifest's `RuntimeId` before invoking the composer. A duplicate identity that is already registered or being composed is rejected before another bundle load can occur. The reservation is internal and is not exposed as a registered assembly. On composition failure or an identity mismatch, the reservation is released; on success, registration atomically consumes it. Direct `TryRegister` calls cannot claim an identity while a host composition holds its reservation.

`ComposeAndRegister` does not activate the new assembly. A host can compose and retain a replacement while the previous runtime remains selected, then explicitly call `TryActivate` when it is ready to change the selection.

## Exact behavior

- Multiple runtime assemblies can be retained at the same time, keyed by `RuntimeId`.
- `TryRegister` returns `false` for a duplicate or currently reserved `RuntimeId`. `RuntimeExperienceHost.ComposeAndRegister` reserves the manifest identity before composition and reports an existing/reserved identity with `InvalidOperationException`, before invoking the composer.
- A host reservation is released if composition throws or the returned assembly identity does not match the manifest. A successful reserved registration consumes the reservation atomically.
- Reservations coordinate identity ownership only; they do not make the catalog, composer, MicroBundles, or complete composition run globally thread-safe.
- `TryActivate` succeeds only for a registered runtime. A failed activation leaves the current selection unchanged.
- `ClearActive` clears only the active ID; it does not remove retained assemblies.
- Removing the active runtime clears the active selection. Removing an inactive runtime preserves the current selection.
- `Assemblies` returns a read-only snapshot of registry membership. It is not a live mutable view.
- Registry operations are protected by an internal lock.
- `TryRemove` forgets the registry entry only. It does not unload, dispose, stop, or roll back the MicroBundles held by the assembly.

## Minimal example

```csharp
var host = new RuntimeExperienceHost(new FsmCos(catalog));

// Compose and retain the first experience; nothing is activated automatically.
var first = host.ComposeAndRegister(firstManifest);
host.TryActivate(first.RuntimeId);

// Compose a replacement while the first selection remains active.
var replacement = host.ComposeAndRegister(replacementManifest);

// Switch the host's selected runtime identity explicitly.
host.TryActivate(replacement.RuntimeId);

// Clear selection or forget an entry without implying resource disposal.
host.ClearActive();
host.Registry.TryRemove(first.RuntimeId);
```

## What this does not do

The registry does not execute a workflow, schedule MicroBundles, switch a UI, replace a running process, cancel work, unload bundles, dispose resources, or guarantee cleanup. Those behaviors require explicit lifecycle contracts at the layer that owns execution and resource lifetime. In the Workshop, FSM_Execution owns workflow execution for its own contract, but its typed `RuntimeAssembly` adapter is not implemented yet.

Do not depict `TryActivate` as starting a game, launching an application, or executing a workflow. In an Assembly Hall scene, it is an explicit change to the selected-runtime marker in the registry gallery.

## Source and tests

- Implementation: `src/FSM_COS/RuntimeExperienceHost.cs` and `src/FSM_COS/RuntimeExperienceRegistry.cs`.
- Contract tests: `tests/FSM_COS.Tests/RuntimeExperienceRegistryTests.cs`.
- The tests cover retaining and switching between multiple assemblies, duplicate identity rejection before a second bundle load (including rejection of direct registry registration while a host reservation is held), reservation release after failed composition, failed activation preserving selection, removal semantics, immutable membership snapshots, and host composition-before-activation.
- See [Architecture](ARCHITECTURE.md), [Domain](DOMAIN.md), and [Runtime Boundary](RUNTIME_BOUNDARY.md) for the neighboring ownership boundaries.


---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>
