<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop — animated workshop moniker" width="720" /></a></p>

# Consuming MicroBundles

> **Purpose:** build a consumer that composes MicroBundles with FSM_COS. The MicroBundle contract itself belongs to [MicroBundleDomain](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain); this guide covers the inputs your host supplies and the composition behavior FSM_COS provides.

## 01 — What does a consumer supply?

### The boundary

![Dependency closure: root A depends on B and D, B depends on C, and depth-first composition loads C, B, D, then A](assets/dependency-resolution.svg)

*The picture shows the rule: FSM_COS checks the reachable dependency graph before loading, then loads each prerequisite before the bundle that needs it. The catalog finds the bundles; FSM_COS determines the dependency traversal and load order. The A → B,D → C graph is an example, not a fixed runtime.*


```text
your MicroBundle source
        │
        │ IMicroBundle
        ▼
 IMicroBundleCatalog
        │
        ▼
     FSM_COS
        │
        ├── resolve manifest roots
        ├── discover dependency closure
        ├── obtain optional configuration
        ├── load bundles
        ├── arbitrate to convergence
        ▼
 RuntimeAssembly
        │
        ▼
      your host
```

The source can be an in-memory catalog, a repository adapter, local artifacts, generated resources, remote delivery, or another implementation you control.

FSM_COS does not require a particular storage or delivery mechanism.

## Retaining multiple runtime experiences

A host that needs to keep more than one composed result can use the optional `RuntimeExperienceHost` / `RuntimeExperienceRegistry` helpers. `ComposeAndRegister` composes and retains a new `RuntimeAssembly` but does not change the current active selection. The host calls `TryActivate(runtimeId)` explicitly when it wants to change the selected identity. `ClearActive` clears the selection; `TryRemove` forgets a registry entry only and does not unload or dispose its MicroBundles.

This is useful when a host prepares a replacement before switching which runtime identity it presents. It is **not** a running-process swap, workflow execution, deferred activation, or resource-lifetime manager. See [Runtime Experiences](RUNTIME_EXPERIENCES.md) for the complete behavior and tests.

### Portable Experience identity and the current runtime boundary

The portable Experience manifest is defined by canonical ontology identity + exact version, with SHA-256 where the immutable artifact contract supplies or requires it. It must not contain either a Repository storage handle or a platform-local runtime slot.

The loading boundary has three distinct identities:

| Identity | Owner | Purpose |
|---|---|---|
| Portable artifact identity: ontology + exact version + digest | Experience authoring / Domain contract | Names the capability and selects immutable bytes across repositories and machines |
| Repository storage address | MicroBundleRepository | Locates bytes inside one repository; never a runtime ID |
| Platform-local runtime slot | Platform cache / FSM_COS | Resolves ontology identities to fast local numeric array/index access; may differ across machines |

The existing Domain runtime object also exposes a numeric `MicroBundleDescriptor.Id` / `IMicroBundle.Id`. That is a compatibility contract, not the Repository address and not automatically the FSM_COS slot. The materialization adapter must explicitly reconcile the assigned local slot with the Domain object's numeric identity. It must not assume equality, silently rewrite the descriptor, or copy a Repository handle into either value.

**Implementation status:** the current `RuntimeManifest` and `IMicroBundleCatalog` entry points remain the public numeric in-process compatibility path. The source-integration build now also provides `PortableRuntimeManifest` and `FsmCos.ExecutePortable`, which accept portable ontology/version/digest roots and map them internally through an explicit binding set. The serialized Experience-manifest schema remains owned by the Experience authoring layer; this FSM_COS type is its runtime projection. See [Portable Runtime Manifest](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/blob/development/docs/PORTABLE_RUNTIME_MANIFEST.md). The cross-repository vertical slice remains source-integration-only:

- `PlatformMicroBundleSlotIndex` assigns stable platform-local slots by canonical ontology identity through an `IPlatformMicroBundleSlotStore` compare-and-swap contract. `ResolveOrAssignMany` now reserves a complete ontology set in one snapshot compare-and-swap, allocates new slots in ordinal ontology order, preserves existing assignments, and leaves the snapshot unchanged for an empty or already-resolved set. The filesystem store serializes writers through an exclusive lock file, atomically replaces the snapshot, and uses a configurable lock-acquisition timeout (10 seconds by default); lock contention or persistent I/O failure cannot cause an unbounded retry. Other store implementations must honor the same cross-process compare-and-swap contract.
- `PlatformMicroBundleDomainBinding` and `PlatformMicroBundleDomainBindingSet` record explicit ontology → platform slot → Domain ID → materialized bundle relationships. Construction validates exact Domain identity and version and rejects duplicate ontology, slot, or Domain-ID assignments.
- MicroBundleRepository's source-integration adapter, `RestPortableMicroBundleCatalog`, resolves digest-pinned portable roots and transitive dependencies, retrieves and verifies immutable artifact bytes, materializes `IPortableMicroBundle` instances, allocates platform-local slots, and validates the portable/Domain dependency projection before publishing its in-memory catalog generation. It rejects digestless references; no inventory ordering or implicit latest revision is used. See [MicroBundleRepository #24](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/issues/24).
- In `WorkshopUseRepositorySources=true` builds, FSM_COS requires an explicit binding set for portable bundles. Before any `Load` callback, it validates the complete resolved closure: portable identities, mandatory materializer-verified SHA-256 values, dependency ontology/version declarations, Domain descriptor dependencies, runtime dependency IDs/versions, and dependency configuration bytes.
- `FsmCos.ExecutePortable` and `ExecutePortableWithConsumerScopedProviderResolver` now accept portable roots directly. The host preloads the complete closure through `RestPortableMicroBundleCatalog`, passes the returned `PlatformMicroBundleDomainBindingSet`, and no longer constructs numeric root entries itself. FSM_COS projects those roots internally to the existing numeric kernel and validates the complete portable dependency projection before loading. This is source-integration-only; the ordinary public-package build still exposes the released numeric compatibility surface.
- Repository validates the complete closure before durable slot mutation, then asks FSM_COS PlatformMicroBundleSlotIndex to reserve every ontology in one ResolveOrAssignMany compare-and-swap snapshot write. A failed validation or cancellation before that write leaves the slot snapshot unchanged. If cancellation occurs after the durable batch write but before in-memory catalog publication, the complete stable slot set may remain reserved but no partial catalog generation is published. This closes the per-slot partial-reservation gap; it does not provide an atomic cross-repository preload-plus-host-activation transaction.
- Domain and Repository reconciled their canonical portable-version/storage-segment validation rules on development on 2026-12-10. The shared rule rejects dot segments, whitespace/control characters, path traversal, query/fragment delimiters, and reserved path characters; the Repository adapter remains fail-closed. This resolves the validation-parity observation in [MicroBundleDomain #28](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/issues/28), but does not implement trusted digestless exact-version resolution.

The remaining cross-repository gates are public-package availability of the portable projection contract, trusted digestless exact-version resolution, a serialized Experience-manifest authoring/consumer round trip, and a catalog-generation/host activation lifecycle. They are tracked by [FSM_COS #51](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/issues/51), [MicroBundleDomain #28](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/issues/28), and [MicroBundleRepository #24](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/issues/24). Do not treat a Repository storage address as a platform slot or Domain runtime ID.

For the portable path, exact version and declared digest must be verified before materialization or composition; every root and transitive dependency must resolve through the same platform-local mapping. Missing, unknown, ambiguous, stale, colliding, or mismatched entries fail closed. Creator updates remain opt-in and require a newly published Experience-manifest version.


### What FSM_COS consumes

FSM_COS consumes three intentionally small inputs.

### 1. Numeric RuntimeManifest (current compatibility API)

The current FSM_COS RuntimeManifest identifies the runtime and requests root MicroBundles by numeric Domain/runtime ID. This is the existing in-process compatibility contract, not the portable Experience-manifest format.

Each root carries:

```csharp
new MicroBundleManifestEntry(
    BundleId: 10,
    Version: "1.2.0");
```

The manifest does **not** contain configuration bytes.

See [Runtime Manifest](RUNTIME_MANIFEST.md).

### 2. MicroBundle catalog

The catalog is your resolution boundary.

For manifest roots, FSM_COS asks:

```csharp
bool TryResolve(
    ulong bundleId,
    string version,
    out IMicroBundle? bundle);
```

For dependencies declared by the current numeric Domain API, FSM_COS asks:

```csharp
bool TryResolve(
    ulong bundleId,
    out IMicroBundle? bundle);
```

This lets you decide how resolution works for the current numeric compatibility API. In repository-source mode, the portable entry point accepts ontology + exact version + digest, then uses the explicit binding set to select the materialized Domain runtime objects; it never forwards Repository storage addresses or platform slots as bundle IDs.

You can resolve from:

- a dictionary;
- a package cache;
- a MicroBundle repository;
- Azure-backed delivery;
- generated code;
- a remote service;
- a test fixture.

FSM_COS only needs the catalog contract.

### 3. Optional configuration source

Configuration is supplied separately:

```csharp
bool TryGetConfiguration(
    ulong runtimeId,
    ulong bundleId,
    string version,
    out ReadOnlyMemory<byte> configuration);
```

The implementation decides where those bytes come from.

It might be a file, blob, repository artifact, generated resource, or another application-owned source.

FSM_COS does not read the file or interpret its format.

If no configuration exists, the bundle receives no external configuration and uses its own defaults.

### Opt-in typed provider resolution and preparation

This is an **opt-in build capability**, not part of the default NuGet consumer API. A host that builds FSM_COS with `WorkshopEnableTypedProviderPreparation=true` (or uses the repository-source integration build) can expose typed capabilities during composition by implementing the domain-owned `IMicroBundleProviderResolver` and passing it as the third argument:

```csharp
RuntimeAssembly assembly = cos.Execute(manifest, configurationSource, providerResolver);
```

A consumer using the ordinary published package without that opt-in symbol cannot call this overload; use the baseline `Execute(manifest, configurationSource)` contract instead. The package compatibility build deliberately verifies that narrower surface.

A provider declaration must include an exact contract version (`new MicroBundleProvider("tooling", "2.1.0")`). The preparation context exposes a deterministic `Providers` snapshot of version-pinned declarations across the resolved dependency closure, so bundles can discover candidates without knowing their host implementation. A reference pins its owning bundle ID and version as well as the provider ID and contract version. FSM_COS validates the exact declaration before asking the host resolver for the requested CLR type.

Opt-in bundles implement `IMicroBundlePreparable`. FSM_COS invokes each preparable bundle once, in deterministic bundle-ID order, after the complete dependency closure is validated and before any `Load` callback. Each callback receives its own preparation-context instance. Bundles without the optional interface are unchanged. For `TryGetProvider`, a missing compatibility resolver or non-matching declaration returns `false`; the consumer-scoped entry point itself requires a non-null host resolver, while a denied grant returns `false`. Resolver exceptions fail composition in the `ProviderPreparation` phase.

The compatibility `IMicroBundleProviderResolver` overload cannot express consumer-specific grants. When provider access must be authorized per requesting bundle, use the consumer-scoped entry point:

```csharp
RuntimeAssembly assembly = cos.ExecuteWithConsumerScopedProviderResolver(
    manifest,
    configurationSource,
    consumerScopedProviderResolver);
```

For portable roots in repository-source mode, use the matching portable entry point and the binding set returned by the Repository catalog's completed preload:

```csharp
RuntimeAssembly assembly = cos.ExecutePortableWithConsumerScopedProviderResolver(
    portableManifest,
    bindings,
    consumerScopedProviderResolver,
    configurationSource);
```

The portable overload maps ontology roots internally; callers do not translate them into numeric `MicroBundleManifestEntry` values. See [Portable Runtime Manifest](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/blob/development/docs/PORTABLE_RUNTIME_MANIFEST.md).

The `IConsumerScopedMicroBundleProviderResolver` receives both the exact provider reference and a `MicroBundleRequesterReference`. FSM_COS derives that requester from the materialized bundle whose `Prepare` callback it is currently invoking; bundle code cannot supply or substitute the requester identity. The `IConsumerScopedMicroBundlePreparationContext` exposes the same host-derived identity to the preparable bundle. The `Providers` property remains a deterministic, closure-wide discovery snapshot, but each lookup is checked against the exact owner bundle/version/provider contract and then passed to the consumer-aware host resolver. A denied grant returns `false`; an owner/version/contract mismatch is rejected before the host resolver is called. Consumer-scoped mode never falls back to the unscoped resolver. Provider-handle acquisition is not perpetual invocation authorization; hosts/providers retain responsibility for invocation-time revocation, expiry, quotas, and operation policy.

This contract is enabled for integration tests with `WorkshopEnableTypedProviderPreparation=true` against the matching MicroBundleDomain development contract; sibling-source builds use `WorkshopUseRepositorySources=true`. The public-package compatibility build deliberately leaves the feature disabled and continues to target the currently published MicroBundleDomain 1.0.1 surface until the additive domain contract is released and the package dependency is intentionally advanced. No package is published by this work.

> For a fair comparison between direct workload execution and FSM_COS, see [Workload Benchmarking](WORKLOAD_BENCHMARKING.md): composition, activation, warm-up, and steady-state timing are separate measurements.

## 02 — Why use one composition algorithm?

### One composition algorithm, different catalogs

The same FSM_COS package can support very different environments.

```text
Developer A
    manifest
      ↓
in-memory catalog
      ↓
FSM_COS
      ↓
desktop host

Developer B
    manifest
      ↓
repository catalog
      ↓
FSM_COS
      ↓
WebPage / Blazor

Developer C
    manifest
      ↓
remote catalog
      ↓
FSM_COS
      ↓
distributed host
```

The composition algorithm does not need to change because the delivery mechanism changed.

That is the point of the boundary.

## 03 — How do I build a composition?

### Adding configuration

Configuration is optional and separate from the manifest. To supply it, implement the public `IMicroBundleConfigurationSource` contract and pass that implementation as the second argument to `FsmCos.Execute`.

```csharp
RuntimeAssembly assembly = cos.Execute(manifest, configurationSource);
```

Here, `cos`, `manifest`, and `configurationSource` refer to objects your application has already created; `configurationSource` must implement `IMicroBundleConfigurationSource`. FSM_COS does not ship a built-in file, Azure, or repository-backed configuration reader. Those are application or adapter responsibilities.

The source can obtain configuration from local files, Azure Blob, a repository artifact, generated resources, or another application-owned location. FSM_COS receives the bytes through the contract and does not interpret their format. If no configuration exists, the MicroBundle uses its own defaults.

### Using a repository

A repository adapter can implement `IMicroBundleCatalog` and provide the artifacts requested by the manifest.

```text
RuntimeManifest
      │
      ▼
repository-backed catalog
      │
      ├── locate root @ requested version
      ├── locate dependency
      └── materialize IMicroBundle
      │
      ▼
    FSM_COS
```

This is where **TheSingularityWorkshop.MicroBundleRepository** can participate.

FSM_COS does not need to know whether the catalog came from that repository, another repository, or an application's own implementation.

### Supplying your own MicroBundle

FSM_COS does not prescribe the internal implementation of a MicroBundle. For the complete domain definition, use MicroBundleDomain documentation. Here we only show the portion an FSM_COS developer must provide to the composition boundary.

It consumes the domain-owned contract:

```csharp
public interface IMicroBundle
{
    MicroBundleDescriptor Descriptor { get; }
    ulong Id { get; }
    IReadOnlyList<MicroBundleDependencyRequest> Dependencies { get; }

    void Load(IMicroBundleLoadContext context);

    bool Arbitrate(
        IMicroBundleArbitrationContext context,
        int roundIndex);
}
```

The implementation remains yours.

FSM_COS gives that implementation a composition lifecycle:

```text
resolve
   ↓
dependencies
   ↓
load
   ↓
arbitration rounds
   ↓
stable assembly
```

For the complete domain contract, use the MicroBundleDomain package documentation rather than duplicating it here.

### MicroBundle dependency graph

A root MicroBundle can declare dependencies through the domain contract.

For example:

```text
Experience
├── GUI
│   └── Input
└── Physics
```

The manifest needs only the requested root.

FSM_COS walks the reachable dependency graph and loads dependencies before their dependents.

The resulting order is an implementation detail of composition traversal; the important guarantee is that a dependency is loaded before the bundle that requires it.

Repeated identities are deduplicated.

Missing identities fail composition.

Cycles fail composition.

FSM_COS does not silently invent a substitute.

### Version selection

Version is a manifest concern for root requests.

```text
Manifest
    │
    └── GUI @ 1.2.0
             │
             ▼
       catalog / resolver
             │
             ▼
       resolved artifact
             │
             ▼
          FSM_COS
```

FSM_COS verifies that the resolved root reports the requested version.

This prevents a catalog from silently returning a different version than the published composition request named.

Dependency version policy remains a concern of the domain/repository contract that supplies those dependency relationships. FSM_COS does not invent a second versioning system inside the composition kernel.

### Arbitration

After loading, FSM_COS gives every loaded MicroBundle an opportunity to participate in reconciliation.

```csharp
bool changed = bundle.Arbitrate(
    arbitrationContext,
    roundIndex);
```

A `true` result means the composition may have changed.

FSM_COS runs another round.

A complete round with no changes is stable.

The default maximum is **10 rounds**.

If the composition still reports changes after the maximum, FSM_COS fails rather than returning an assembly it knows is unstable.

See [Arbitration and Convergence](ARBITRATION.md).

### Failure behavior and cleanup

A failed `Execute` propagates the failure and does not return a `RuntimeAssembly`. FSM_COS completes all reachable bundle loads before it begins arbitration, so a load failure prevents arbitration from starting.

This is not transactional loading: if a dependency's `Load` succeeds and a later dependent bundle's `Load` throws, FSM_COS cannot undo the dependency's arbitrary in-memory or external side effects. Exceptions during arbitration likewise do not produce an assembly, but FSM_COS cannot roll back mutations made by bundle code. Put cleanup and lifecycle recovery at the layer that owns those effects; do not assume a failed composition attempt automatically restores every bundle to its previous state. See [Architecture — Failure and partial side effects](ARCHITECTURE.md#failure-and-partial-side-effects).

### Troubleshooting

| Symptom | What to check |
|---|---|
| A requested numeric root cannot be resolved | Confirm the compatibility catalog contains the requested Domain/runtime ID **and exact manifest version**. Root resolution uses both values. A portable ontology declaration requires the separate platform-local resolver path described above. |
| A numeric dependency cannot be resolved | Confirm the catalog can resolve every numeric dependency ID declared by the current Domain contract. Portable ontology dependencies require the separate local-slot resolution and materialization adapter path described above. |
| The catalog returns the wrong bundle or version | Check the catalog's identity mapping. FSM_COS validates root identity and version rather than silently accepting a substitute. |
| Composition reports a dependency cycle | Trace the dependency chain and remove the cycle or redesign the participating contracts. FSM_COS cannot choose a meaningful substitute for a cycle. |
| Arbitration does not converge | Review each bundle's `Arbitrate` implementation. A bundle should return `true` only when it actually changes composition-relevant state; repeated changes must eventually stop. The default limit is ten rounds. |
| A bundle receives no configuration | Configuration is optional. Check whether your `IMicroBundleConfigurationSource` returns configuration for the runtime ID, bundle ID, and resolved version. If none is available, the bundle should use its own defaults. |
| The sample does not start | Run it from a clone of the source repository with the .NET 10 SDK installed. The sample references the local FSM_COS project; it is not included in the NuGet package. |
| Source CI passes but a package consumer cannot restore | Check the exact package versions and the public-feed compatibility job. A local development feed and the public NuGet feed are different dependency environments. |

These checks help locate the failing boundary. Avoid fixing a catalog or host problem by adding storage, UI, or transport responsibilities to FSM_COS itself.

### RuntimeAssembly

Successful composition produces:

```csharp
RuntimeAssembly assembly = cos.Execute(manifest);
```

The assembly exposes:

- the runtime identity;
- the loaded MicroBundles;
- the zero-based index of the converging arbitration round (`0` means the first round converged; it is not the total number of `Arbitrate` calls).

A host can retrieve a bundle by identity:

```csharp
if (assembly.TryGetBundle(bundleId, out var bundle))
{
    // host-specific use
}
```

Or by a host-known type:

```csharp
if (assembly.TryGetBundle<MyBundle>(bundleId, out var bundle))
{
    // host-specific use
}
```

FSM_COS stops at the assembly boundary.

[FSM_Execution](https://github.com/TrentBest/TheSingularityWorkshop.FSM_Execution) owns the Workshop workflow execution/lifecycle contract. Its current `WorkflowDefinition`/runner/coordinator model is distinct from FSM_COS `RuntimeAssembly`; a direct adapter is not implemented yet. Until that seam is source-backed and tested, a host may inspect or use the assembly through its own integration code. That interim host boundary does not transfer FSM_Execution's intended scheduling/lifecycle ownership to the host and must not be mistaken for a typed RuntimeAssembly execution adapter.

### Direct package dependencies

FSM_COS currently has three direct package dependencies, each with a distinct responsibility. The host can choose its UI, repository, serialization format, configuration storage, and rendering engine without making those systems part of the composition kernel. FSM_Execution is a separate workflow-execution owner; it is not currently a direct FSM_COS dependency.

| Package | FSM_COS consumes | FSM_COS does not define |
|---|---|---|
| **FSM_API** | state/context primitives, including optional runtime experience context | state-machine semantics beyond what composition requires |
| **MicroBundleDomain** | MicroBundle identity, version metadata, dependencies, load context, arbitration context, and runtime contract | the meaning, ontology, authoring model, or storage of MicroBundles |
| **FSM_UserIO** | the optional `SemanticIntent` value carried from `RuntimeManifest` to `RuntimeAssembly` | input-device handling, UI presentation, or execution authority |
| **FSM_Execution** (separate integration) | no current direct package contract; intended owner of workflow execution/lifecycle | a currently implemented RuntimeAssembly adapter or an execution dependency inside FSM_COS |

## 04 — See it in a minute

### Minimal composition

Start by running the complete, source-controlled example:

```bash
dotnet run --project samples/FSM_COS.MinimalConsumer/FSM_COS.MinimalConsumer.csproj
```

The [Minimal Consumer sample in the source repository](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/blob/development/samples/FSM_COS.MinimalConsumer/Program.cs) is intentionally small and includes the pieces a real composition needs: a catalog, two MicroBundles, a versioned manifest, and the call to `FsmCos.Execute`. Its output demonstrates that a requested bundle's dependency is loaded first.

The sample references the local FSM_COS project so it can be built and checked before a candidate version is published. It is not a package-installation test. Once using a published package, reference the available version from NuGet and use the same public contracts.

The sample uses an in-memory catalog. No repository is required. No configuration source is required. No GUI framework is required. No serialization framework is required.

The composition kernel is useful with only the contracts it actually consumes.

## 05 — Choose your next step

### Related documents

- [Architecture](ARCHITECTURE.md)
- [Runtime Manifest](RUNTIME_MANIFEST.md)
- [RuntimeAssembly](RUNTIME_ASSEMBLY.md)
- [Arbitration and Convergence](ARBITRATION.md)
- [Runtime Boundary](RUNTIME_BOUNDARY.md)

---

<p align="center"><em>The Singularity Workshop — Tools for the curious, the bold, and the systemically inclined.</em><br><strong>Because state shouldn't be a mess.</strong><br><em>And because static boundaries are invitations to cause trouble.</em></p>

---

### 🔗 Resources & Support

- **Project:** [FSM_COS](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS)
- **Workshop projects:** [FSM_API](https://github.com/TrentBest/FSM_API) · [FSM_Serialization](https://github.com/TrentBest/TheSingularityWorkshop.FSM_Serialization) · [WebPage](https://github.com/TrentBest/WebPage)
- **Connect:** [GitHub](https://github.com/TrentBest) · [Coder Legion profile](https://coderlegion.com/user/The%2BSingularity%2BWorkshop) · [Coder Legion community](https://coderlegion.com/)
- **Support:** [Patreon](https://www.patreon.com/c/TheSingularityWorkshop) · [PayPal](https://www.paypal.com/donate/?hosted_button_id=3Z7263LCQMV9J)

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>
