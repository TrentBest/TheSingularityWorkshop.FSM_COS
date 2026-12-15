<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop — animated workshop moniker" width="720" /></a></p>

# RuntimeAssembly

> RuntimeAssembly is where FSM_COS stops owning the journey. The deeper rationale is in [FSM_COS Theory](THEORY.md#9-runtimeassembly-is-the-handoff-object).

**RuntimeAssembly is the handoff object produced by FSM_COS.**

![RuntimeAssembly handoff: a manifest request enters FSM_COS, which returns a stable RuntimeAssembly to a host responsible for GUI, browser, Unity, and Experience behavior.](assets/runtime-assembly-handoff.svg)

*The graphic shows the implemented boundary, not an execution pipeline: `FsmCos.Execute` validates the manifest, resolves and loads the requested dependency closure, arbitrates to convergence, and returns `RuntimeAssembly`. The host-specific examples on the right are responsibilities outside this package.*

It is the point where composition ends and host-specific execution can begin.

## 01 — What is RuntimeAssembly?

### UML class diagram: assembly handoff

This is a simplified, source-derived overview of the handoff relationships, not a complete per-type API inventory. Method signatures are abbreviated for legibility; consult the source and contract sections below for exact generic overloads, parameter types, and nullability.

~~~mermaid
classDiagram
    class FsmCos {
        +Execute(manifest, configurationSource) RuntimeAssembly
    }
    class RuntimeManifest {
        +RuntimeId: ulong
        +Bundles: IReadOnlyList
        +Intent: SemanticIntent
    }
    class RuntimeAssembly {
        +RuntimeId: ulong
        +Bundles: IReadOnlyList~IMicroBundle~
        +LoadedBundles: IReadOnlyList~IMicroBundle~
        +ArbitrationRounds: int
        +Intent: SemanticIntent
        +TryGetBundle(bundleId, bundle) bool
        +TryGetBundle~TBundle~(bundleId, bundle) bool
        +TryGetBundle~TBundle~(bundle) bool
    }
    class IMicroBundle {
        <<MicroBundleDomain contract>>
        +Id: ulong
        +Descriptor
        +Load(context)
        +Arbitrate(context, roundIndex) bool
    }
    class Host {
        <<outside FSM_COS>>
    }

    FsmCos ..> RuntimeManifest : consumes
    FsmCos ..> RuntimeAssembly : returns after convergence
    RuntimeAssembly o-- "0..*" IMicroBundle : exposes loaded capabilities
    Host --> RuntimeAssembly : receives handoff
~~~

RuntimeAssembly is a snapshot of the loaded MicroBundle references and the converged round index. It does not start an Experience, tick FSM_API process groups, render UI, or roll back side effects from failed bundle code.

It is the point where composition ends and host-specific execution can begin.

### The alpha contract

The current implementation exposes:

```csharp
public sealed class RuntimeAssembly
{
    public ulong RuntimeId { get; }
    public IReadOnlyList<IMicroBundle> Bundles { get; }
    public IReadOnlyList<IMicroBundle> LoadedBundles { get; }
    public int ArbitrationRounds { get; }
    public SemanticIntent? Intent { get; }

#if WORKSHOP_USE_REPOSITORY_SOURCES
    public IReadOnlyDictionary<ulong, ReadOnlyMemory<byte>> ResolvedConfigurations { get; }
    public bool TryGetResolvedConfiguration(ulong bundleId, out ReadOnlyMemory<byte> configuration);
#endif

    public bool TryGetBundle(ulong bundleId, out IMicroBundle? bundle);
    public bool TryGetBundle<TBundle>(ulong bundleId, out TBundle? bundle)
        where TBundle : class, IMicroBundle;
    public bool TryGetBundle<TBundle>(out TBundle? bundle)
        where TBundle : class, IMicroBundle;
}
```

The assembly exposes both `Bundles` and the compatibility alias `LoadedBundles`; both return the same read-only snapshot. The `TryGetBundle` overloads locate an already loaded bundle by ID, by ID plus expected CLR type, or by expected CLR type alone. They do not load bundles or resolve provider declarations.

### Repository-source resolved-configuration projection

The repository-source integration build adds two members that are intentionally absent from the default published NuGet API:

- `ResolvedConfigurations` is a read-only map from loaded MicroBundle ID to its exported effective configuration bytes.
- `TryGetResolvedConfiguration(bundleId, out configuration)` retrieves one exported value without requiring callers to scan the map.

In repository-source mode, FSM_COS asks each loaded bundle that implements the MicroBundleDomain `IMicroBundleResolvedConfiguration` contract to export its effective configuration. Bundles that do not implement the contract are omitted during ordinary composition. When the manifest declares `ArbitrationResolved`, every loaded bundle must implement the contract and its exported bytes must exactly match the configuration supplied for that bundle; otherwise composition fails rather than claiming a verified pre-resolved assembly. FSM_COS copies exported bytes when capturing the result, and `RuntimeAssembly` copies them again into its result snapshot. The map itself is read-only; the byte payload is exposed as `ReadOnlyMemory<byte>`.

The projection is not a general-purpose configuration store, does not make the default published NuGet API export configuration, and does not replace the host's responsibility to persist and later supply published configuration artifacts. The conditional test companion [ResolvedRuntimeTests.md](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/blob/development/docs/UML/tests/FSM_COS.Tests/ResolvedRuntimeTests.md) covers the pre-resolved path and verifies that later mutation of a bundle's exported buffer does not change the assembly's captured bytes. The companion is repository documentation outside the packaged documentation set.

The assembly records:

- the runtime identity;
- the loaded MicroBundles;
- `ArbitrationRounds`: the zero-based index of the round that reported convergence (`0` means the first round converged), not the total number of `Arbitrate` calls;
- the optional application-owned semantic intent carried by the manifest, when supplied.

It does not become a host, renderer, scheduler, or Experience. FSM_COS separately provides optional `RuntimeExperienceHost` and `RuntimeExperienceRegistry` helpers that retain multiple assembly results and track a selected runtime ID. This does not change the assembly into an executor or lifecycle manager; see [Runtime Experiences](RUNTIME_EXPERIENCES.md).

### The handoff

The flow is intentionally simple:

```text
RuntimeManifest
      │
      ▼
   FSM_COS
      │
      ▼
RuntimeAssembly
      │
      ├── WebForge → GUI → browser
      ├── Desktop Forge → native host
      ├── Unity bridge → Unity
      └── another host → its own manifestation
```

The assembly is therefore a **semantic handoff**, not a platform-specific object.

## 02 — Why is the handoff deliberately narrow?

### Why this boundary matters

If FSM_COS returned a host-specific runtime object, the composition kernel would quickly accumulate platform dependencies.

Instead:

```text
composition semantics
        ↓
RuntimeAssembly
        ↓
host semantics
        ↓
observable experience
```

That separation is what allows a single composition request to be consumed by different manifestations.

## 03 — How should a host use the result?

### What the host can do

Once it receives the assembly, the host can:

- inspect the installed bundles;
- connect them to host-specific services;
- construct GUI or presentation layers;
- start an Experience;
- schedule execution;
- allocate resources;
- communicate with platform APIs.

Those actions are deliberately outside FSM_COS.

### Provider declarations are not provider invocation

A loaded bundle's `MicroBundleDescriptor.Providers` advertises provider IDs. The descriptor does not contain the provider instances, their CLR contract types, semantic contract versions, or an invocation mechanism. `RuntimeAssembly.TryGetBundle(...)` locates a loaded MicroBundle; it does not resolve a provider ID declared by that bundle.

Therefore the host or a separately authored integration MicroBundle must explicitly resolve and invoke providers. It should validate the expected semantic contract and compatibility before invocation; matching strings alone are not proof of compatibility. Keep domain-specific policy—such as Physics contact evidence to a Gestures recovery recommendation—outside this composition kernel.

The provider descriptor and provider-resolution semantics belong to [MicroBundleDomain](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain); FSM_COS does not define or invoke a provider merely because its ID appears in a descriptor.

### What the assembly does not promise

A RuntimeAssembly does not promise:

- that an Experience has started;
- that a GUI exists;
- that a browser is open;
- that a Unity scene exists;
- that Warehouse resources have been allocated;
- that networking has begun.

It says:

> **The requested composition was assembled and reached a stable arbitration result.**

The assembly is a stable handoff snapshot, not a live update manager. The current API does not provide in-place replacement, unload/dispose, generation reference tracking, or automatic retirement. The host owns those lifecycle decisions; they are outside the current FSM_COS contract.

## 04 — See it in a minute

Run the [minimal consumer recipe](../samples/FSM_COS.MinimalConsumer/Program.md) to observe the returned assembly and dependency-first order.

## 05 — Choose your next step

### Related concepts

- [Runtime Manifest](RUNTIME_MANIFEST.md)
- [Consuming MicroBundles](CONSUMING_MICROBUNDLES.md)
- [Runtime Boundary](RUNTIME_BOUNDARY.md)



---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>
