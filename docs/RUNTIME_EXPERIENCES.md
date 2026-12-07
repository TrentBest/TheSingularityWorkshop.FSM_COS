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
IFsmCos.Execute → RuntimeAssembly
     │
     ▼
RuntimeExperienceRegistry.TryRegister
     │
     ├── TryActivate(runtimeId) → active selection metadata
     ├── ClearActive()          → no active selection
     └── TryRemove(runtimeId)   → forget registry entry
```

`ComposeAndRegister` does not activate the new assembly. A host can compose and retain a replacement while the previous runtime remains selected, then explicitly call `TryActivate` when it is ready to change the selection.

## Exact behavior

- Multiple runtime assemblies can be retained at the same time, keyed by `RuntimeId`.
- Registering a duplicate `RuntimeId` returns `false`; `RuntimeExperienceHost.ComposeAndRegister` reports the duplicate with `InvalidOperationException`.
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
- The tests cover retaining and switching between multiple assemblies, duplicate identity rejection, failed activation preserving selection, removal semantics, immutable membership snapshots, and host composition-before-activation.
- See [Architecture](ARCHITECTURE.md), [Domain](DOMAIN.md), and [Runtime Boundary](RUNTIME_BOUNDARY.md) for the neighboring ownership boundaries.


---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>
