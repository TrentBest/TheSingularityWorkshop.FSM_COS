<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Renderer/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# Portable Runtime Manifest

**Status:** additive, repository-source integration contract. The default published NuGet consumer still uses the numeric `RuntimeManifest` API.

## Purpose and ownership

An Experience authoring system owns the serialized Experience-manifest schema, revisioning, and publication. That portable manifest names roots by canonical ontology + exact version + SHA-256. It must not serialize a Repository storage address, Domain numeric ID, or FSM_COS platform slot.

FSM_COS now provides a source-integration runtime projection named `PortableRuntimeManifest`. It accepts portable roots directly and translates them through an explicit `PlatformMicroBundleDomainBindingSet` into the existing numeric composition kernel. The caller no longer has to construct numeric `MicroBundleManifestEntry` roots by hand.

This is an adapter into the existing composition contract, not a second composition engine and not a new serialized Experience-manifest format.

## Identity flow

```mermaid
flowchart TD
    A[Experience portable manifest] -->|ontology + exact version + SHA-256| B[Repository PreloadClosureAsync]
    B --> C[Verified immutable bytes + materialized closure]
    C --> D[PlatformMicroBundleDomainBindingSet]
    D --> E[PortableRuntimeManifest]
    E --> F[FsmCos.ExecutePortable]
    D --> F
    F --> G[Internal numeric RuntimeManifest projection]
    G --> H[Validate complete portable dependency projection]
    H --> I[Load dependency-first and arbitrate]
    I --> J[RuntimeAssembly]
```

The namespaces remain separate:

| Value | Owner | Portable? |
|---|---|---|
| Canonical ontology + exact version + SHA-256 | Experience / Domain / artifact contract | Yes |
| Repository-local storage address | MicroBundleRepository | No |
| Platform-local slot | Platform cache / FSM_COS | No |
| Domain runtime object ID | MicroBundleDomain compatibility contract | No |

## Source-backed contracts

- `PortableRuntimeManifest` carries the runtime ID, portable root references, optional host state context, and optional semantic intent.
- `FsmCos.ExecutePortable` maps each root ontology through the explicit binding set and constructs the existing numeric `RuntimeManifest` internally.
- `FsmCos.ExecutePortableWithConsumerScopedProviderResolver` performs the same mapping while preserving the host-derived requester identity and per-consumer provider-grant path.
- Both methods pass the full binding set to the existing composition path. FSM_COS validates portable identity, materializer-verified digest, exact dependency versions, Domain descriptor dependencies, runtime dependency IDs, and dependency configuration before any `Load` callback.
- Duplicate declarations of the same exact root are collapsed. Conflicting immutable revisions for one ontology fail closed.
- Digestless roots fail before composition. There is no inventory-order, timestamp, or implicit-`latest` selection.

## Usage

The host first asks the Repository adapter to retrieve, verify, materialize, and stage the complete closure. It then passes the portable root declarations and returned binding set to FSM_COS:

```csharp
var portableManifest = new PortableRuntimeManifest(
    runtimeId,
    [
        new PortableMicroBundleReference(
            "TheSingularityWorkshop.Renderer",
            "1.2.0",
            rendererSha256)
    ],
    experienceContext,
    intent);

var bindings = await repositoryCatalog.PreloadClosureAsync(
    portableManifest.Bundles,
    cancellationToken);

IPortableFsmCos cos = new FsmCos(repositoryCatalog);
RuntimeAssembly assembly = cos.ExecutePortable(
    portableManifest,
    bindings,
    configurationSource);
```

For consumer-scoped provider grants, use `ExecutePortableWithConsumerScopedProviderResolver` with the host's `IConsumerScopedMicroBundleProviderResolver`. FSM_COS derives the requester from the materialized bundle being prepared; a bundle cannot nominate its own requester, and the scoped path never falls back to the unscoped resolver.

## Failure and activation boundary

The portable root-to-runtime projection fails before composition when a root is invalid, digestless, ambiguous within the supplied root list, missing from the binding set, bound to a different exact version, missing a verified digest, or materialized as a different portable identity.

The existing binding-set validator then checks the complete transitive closure before loading. A failed projection cannot call `Load` or return a `RuntimeAssembly`.

A successful `RuntimeAssembly` is still a composition result, not an activated Experience, running process, or host lifecycle transaction. The caller owns the lifecycle and activation decision. Repository catalog generation publication and host activation are not yet one atomic transaction.

## Package boundary

These types are compiled only when `WorkshopUseRepositorySources=true`. The released MicroBundleDomain 1.0.1 package does not contain the additive portable contract, so the ordinary public-package consumer surface remains unchanged. Do not publish the current development package artifact under the already-published 1.0.1 version. A future public portable API requires a separately authorized Domain package version and coordinated FSM_COS package review.

## Proof

- Implementation: [`PortableRuntimeManifest.cs`](../src/FSM_COS/PortableRuntimeManifest.cs), [`FsmCos.Portable.cs`](../src/FSM_COS/FsmCos.Portable.cs), and [`FsmCos.cs`](../src/FSM_COS/FsmCos.cs).
- Tests: [`PortableRuntimeManifestTests.cs`](../tests/FSM_COS.Tests/PortableRuntimeManifestTests.cs), plus the complete portable binding suite in [`PortableMicroBundleBindingTests.cs`](../tests/FSM_COS.Tests/PortableMicroBundleBindingTests.cs).
- Repository materialization: [`RestPortableMicroBundleCatalog.cs`](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/blob/development/src/FSM_COS/TheSingularityWorkshop.MicroBundleRepository.FSM_COS/RestPortableMicroBundleCatalog.cs).

The focused test verifies portable roots are accepted without caller-authored numeric IDs, the root mapping is exact, and a transitive dependency is composed before its dependent. It also verifies digestless roots, version mismatch, and conflicting revisions fail before bundle loading.

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>
