![The Singularity Workshop animated moniker](https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Renderer/development/docs/assets/moniker.svg)

# FSM_COS — The Compute Operating System for Composable Runtime Systems

![Operational Mine — active worksite; motion is illustrative, not live telemetry](https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.GUI/development/docs/assets/operational-mine.svg)

> Active-worksite identity marker. Build, test, package, and deployment health are reported by the evidence links below, not by this illustration. See the [Operational Mine visual contract](https://github.com/TrentBest/TheSingularityWorkshop.GUI/blob/development/docs/OPERATIONAL_REPOSITORY_MARKER.md).

[![FSM_COS Pages](https://img.shields.io/website?url=https%3A%2F%2Ftrentbest.github.io%2FTheSingularityWorkshop.FSM_COS%2F&label=Pages&style=flat-square)](https://trentbest.github.io/TheSingularityWorkshop.FSM_COS/)
[![Pages workflow](https://img.shields.io/github/actions/workflow/status/TrentBest/TheSingularityWorkshop.FSM_COS/pages.yml?branch=development&style=flat-square&label=Pages%20build)](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/workflows/pages.yml)

**Explore the [FSM_COS Assembly Hall](https://trentbest.github.io/TheSingularityWorkshop.FSM_COS/)** — an interactive technical portal with a captured .NET trace inspector, deterministic composition/failure fixtures, a runtime registry model, and a nine-stage shipyard operator console. The crane is an illustrative browser model; the first-person 3D Assembly Hall remains planned.

[![Build Status](https://img.shields.io/github/actions/workflow/status/TrentBest/TheSingularityWorkshop.FSM_COS/package.yml?branch=development&style=flat-square&logo=github)](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/workflows/package.yml)
[![NuGet version](https://img.shields.io/nuget/v/TheSingularityWorkshop.FSM_COS?style=flat-square&logo=nuget&logoColor=white)](https://www.nuget.org/packages/TheSingularityWorkshop.FSM_COS)
[![NuGet downloads](https://img.shields.io/nuget/dt/TheSingularityWorkshop.FSM_COS?logo=nuget&style=flat-square)](https://www.nuget.org/packages/TheSingularityWorkshop.FSM_COS)
[![Code Coverage](https://codecov.io/gh/TrentBest/TheSingularityWorkshop.FSM_COS/graph/badge.svg)](https://codecov.io/gh/TrentBest/TheSingularityWorkshop.FSM_COS)
[![Last commit](https://img.shields.io/github/last-commit/TrentBest/TheSingularityWorkshop.FSM_COS/development?style=flat-square&logo=github)](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/commits/development/)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE.txt)

[![Sith Policy](https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.FSM_COS/master/assets/sith-policy.svg)](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/workflows/sith-policy.yml)
<p align="center">
  <img src="docs/assets/fsm-cos-overview.svg" alt="A runtime manifest requests capabilities; FSM_COS resolves dependencies and assembles MicroBundles into a RuntimeAssembly for a host." width="1000">
</p>

**When every host must hard-code how capabilities fit together, reuse becomes another source of complexity. FSM_COS gives the host one composition boundary for resolving dependencies and assembling the requested runtime.**

FSM_COS **directly depends on [FSM_API](https://github.com/TrentBest/FSM_API)** for finite-state-machine and state/context primitives used by the Workshop runtime model. The COS layer has a different job: **composition**. FSM_COS does not schedule every process, run the application loop, render the GUI, or become the finished application.

**[Run the minimal consumer](#-04-see-it-in-a-minute)** · **[Why use FSM_COS?](#-02-why-use-a-compute-operating-system)** · **[Browse the living Gallery](docs/GALLERY.md)** · **[Runtime experiences](docs/RUNTIME_EXPERIENCES.md)** · **[Read the consumer guide](docs/CONSUMING_MICROBUNDLES.md)** · **[Architecture origins](docs/ARCHITECTURE_ORIGINS.md)**

## 🟦 01 — What does FSM_COS do?

A runtime manifest says which capabilities and versions a host wants. A host-supplied catalog makes those MicroBundles available for resolution. FSM_COS works out the required dependency closure, validates the composition, loads prerequisites before dependents, and runs bounded arbitration. If composition succeeds, the host receives a `RuntimeAssembly`. When the application needs workflow execution, [FSM_Execution](https://github.com/TrentBest/TheSingularityWorkshop.FSM_Execution) is the Workshop execution/lifecycle owner. A direct FSM_COS-to-FSM_Execution adapter is not implemented yet.

```text
Host / authoring system
        │
        │ RuntimeManifest + catalog (+ optional configuration)
        ▼
     FSM_COS
        ├─ resolve requested MicroBundles
        ├─ discover and validate dependencies
        ├─ load prerequisites before dependents
        ├─ arbitrate within a configured bound
        ▼
  RuntimeAssembly
        │
        ▼
FSM_Execution / host consumes the result when an integration is supplied
```

A MicroBundle is a domain-defined unit of capability or behavior. The MicroBundle contract belongs to [MicroBundleDomain](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain); FSM_COS consumes that contract and defines how the requested pieces are composed. A `RuntimeAssembly` is the result of composition—not a promise that every bundle is compatible, an application is running, or a user interface has appeared. `RuntimeExperienceHost` and `RuntimeExperienceRegistry` can retain multiple assemblies and track an explicitly selected runtime ID; they do not execute, activate, unload, or dispose those bundles. See [Runtime Experiences](docs/RUNTIME_EXPERIENCES.md).

**Portable roots (development-source integration):** the additive `IPortableFsmCos` / `PortableRuntimeManifest` path accepts ontology + exact-version + SHA-256 roots with an explicit `PlatformMicroBundleDomainBindingSet`. [MicroBundleRepository](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository) resolves and verifies the immutable closure; FSM_COS maps roots internally to the existing numeric composition kernel and validates the complete portable dependency projection before `Load`. Callers no longer translate portable roots into numeric manifest entries. This API is compiled only in repository-source integration mode; the published FSM_COS package remains on the numeric compatibility surface until the Domain contract is separately released and the package dependency is intentionally advanced. See [Portable Runtime Manifest](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/blob/development/docs/PORTABLE_RUNTIME_MANIFEST.md).

## 🟣 02 — Why use a Compute Operating System?

That cost grows as applications add combinations, versions, and prerequisites. Each host otherwise has to duplicate dependency knowledge or invent its own rules for ordering and validation.

**FSM_COS moves that composition problem into a reusable runtime boundary.** A host declares the capabilities it wants; FSM_COS resolves the required MicroBundles, checks the composition, loads prerequisites before dependents, and returns a `RuntimeAssembly` for the execution layer or host to consume.

<p align="center">
  <img src="docs/assets/dependency-resolution.svg" alt="A requested MicroBundle expands into its dependencies, which are resolved before the requested capability is assembled." width="100%">
</p>

That separation gives an application a few important advantages:

- **Compose from intent.** Describe the requested capabilities and versions instead of embedding every combination in host-specific code.
- **Resolve dependencies once.** Share one dependency-resolution and load-order contract across websites, desktop applications, services, simulations, and headless hosts.
- **Fail before handoff.** Missing dependencies, invalid relationships, cycles, or failed bounded arbitration prevent a successful assembly.
- **Keep execution where it belongs.** FSM_COS assembles the runtime. FSM_Execution owns its workflow execution and lifecycle contracts; the host owns application-specific capability registration, platform integration, UI, and presentation. A RuntimeAssembly adapter is not yet implemented.
- **Choose the boundary deliberately.** FSM_COS is useful when runtime composition is a real problem—not an extra requirement for every small application.

The key distinction is simple: **the manifest says what is wanted, FSM_COS assembles what must exist together, FSM_Execution owns workflow execution when connected, and the host owns the application and its manifestation.**

**Explore the Workshop:** [Find The Singularity Workshop packages on NuGet](https://www.nuget.org/packages?q=TheSingularityWorkshop) · [Browse the Workshop repository guide](docs/WORKSHOP_REPOSITORIES.md)

## 🩵 03 — How does FSM_COS fit together?

| Component | Responsibility |
|---|---|
| [FSM_API](https://github.com/TrentBest/FSM_API) | Finite-state-machine and state/context primitives used by the Workshop ecosystem. |
| [MicroBundleDomain](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain) | Defines the MicroBundle domain contract consumed by FSM_COS. |
| **FSM_COS** | Resolves, validates, loads, and arbitrates a requested MicroBundle composition; returns `RuntimeAssembly`; optionally retains multiple assemblies and tracks selected runtime identity. |
| [FSM_Execution](https://github.com/TrentBest/TheSingularityWorkshop.FSM_Execution) | Owns workflow execution and lifecycle for its workflow contract; direct `RuntimeAssembly` integration is not implemented yet. |
| Host / application | Supplies the catalog and optional configuration source; registers permitted capabilities and owns platform integration, UI, and presentation. |
| [FSM_Serialization](https://github.com/TrentBest/TheSingularityWorkshop.FSM_Serialization) | Handles representation/serialization concerns; it is not the composition kernel. |

FSM_COS does not download artifacts, verify artifact content hashes, activate deferred bundles in a running assembly, schedule the application, or render an experience. Artifact delivery belongs to the artifact provider; workflow execution/lifecycle belongs to FSM_Execution where that contract applies; application-specific integration and presentation belong to the host. The RuntimeAssembly-to-FSM_Execution adapter remains future work. See [Architecture](docs/ARCHITECTURE.md), [Runtime Boundary](docs/RUNTIME_BOUNDARY.md), and [Staged Manifest Loading](docs/STAGED_MANIFEST_LOADING.md) for the exact implementation boundaries.

## 🟢 04 — See it in a minute

You need Git and the **.NET 10 SDK**. Run the repository's minimal consumer:

```bash
git clone https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS.git
cd TheSingularityWorkshop.FSM_COS
dotnet run --project samples/FSM_COS.MinimalConsumer/FSM_COS.MinimalConsumer.csproj
```

The sample requests a report MicroBundle that depends on a data-source MicroBundle. Its in-memory catalog supplies both. FSM_COS discovers the prerequisite and composes it first.

Expected final line:

```text
Assembly order: 2 -> 1
```

That output is a small, concrete proof of the central behavior: the manifest requests the report, but the assembled runtime includes its prerequisite first. The sample defines its own catalog and example MicroBundles; they are not built-in types supplied by FSM_COS. For a line-by-line explanation, see the [minimal consumer recipe](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/blob/development/samples/FSM_COS.MinimalConsumer/Program.md).

The project currently targets **.NET 10** and declares version **0.1.0-alpha.7**. A project version is not proof that the same version is available on the public feed; the [NuGet package page](https://www.nuget.org/packages/TheSingularityWorkshop.FSM_COS) is authoritative for published versions. To understand the package contract, continue with [Consuming MicroBundles](docs/CONSUMING_MICROBUNDLES.md).

## 🟪 05 — Choose your next step

You do not need to read the whole documentation set before building.

- **Make it work:** [Run and adapt the minimal consumer](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/blob/development/samples/FSM_COS.MinimalConsumer/Program.md).
- **Build your own composition:** [Consuming MicroBundles](docs/CONSUMING_MICROBUNDLES.md).
- **See what the kernel does:** [Living Gallery](docs/GALLERY.md).
- **Check a specific contract or boundary:** use the [documentation index](DOCUMENTATION_INDEX.md) to open the relevant reference when you need it.
- **Follow the shared publication, theory, and graphics rules:** [Workshop Documentation Standard](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/blob/development/DOCUMENTATION_STANDARD.md).
- **Check Pages publication controls and evidence:** [Pages publication guide](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/blob/development/docs/PAGES_PUBLICATION.md).
- **Check release and trust limits:** [Alpha.7 candidate notes](docs/releases/0.1.0-alpha.7.md) · [Security](SECURITY.md).

---

## 🔗 Resources & Support

### Project & code
- **FSM_COS:** [Source code](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS) · [NuGet](https://www.nuget.org/packages/TheSingularityWorkshop.FSM_COS)
- **FSM_API:** [Source code](https://github.com/TrentBest/FSM_API)
- **MicroBundleDomain:** [Source code](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain)
- **FSM_Serialization:** [Source code](https://github.com/TrentBest/TheSingularityWorkshop.FSM_Serialization)
- **WebPage:** [Source code](https://github.com/TrentBest/WebPage)
- **The Singularity Workshop:** [Repository guide](docs/WORKSHOP_REPOSITORIES.md) · [GitHub profile](https://github.com/TrentBest) · [Coder Legion profile](https://coderlegion.com/user/The%2BSingularity%2BWorkshop)

### Support The Singularity Workshop
- [Patreon](https://www.patreon.com/c/TheSingularityWorkshop)
- [PayPal](https://www.paypal.com/donate/?hosted_button_id=3Z7263LCQMV9J)
- [Coder Legion community](https://coderlegion.com/)

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>
