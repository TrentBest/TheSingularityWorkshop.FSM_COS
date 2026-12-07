<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop — animated workshop moniker" width="720" /></a></p>

# FSM_COS Gallery

## 01 — What does this gallery show?

**Describe the capability. Resolve its prerequisites. Assemble the runtime. Hand it back to the host.**

FSM_COS turns a declared request into a dependency-ordered composition. These exhibits show the journey from requested capability to `RuntimeAssembly`, with each visual linked to a guide for using the corresponding contract. Animated elements explain the flow; they are not live runtime telemetry.

### Start here — from request to runtime

![FSM_COS runtime composition overview](assets/fsm-cos-overview.svg)

A manifest names the capabilities the host wants. Dependencies add the prerequisites those capabilities need. FSM_COS validates and loads the complete composition, then returns a `RuntimeAssembly` to the host.

**Build this flow into your application:** [Consuming MicroBundles](CONSUMING_MICROBUNDLES.md) · [Run the minimal consumer](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/blob/development/samples/FSM_COS.MinimalConsumer/Program.md).

## 02 — Why is it organized as exhibits?

Each exhibit isolates one composition concept and routes you to the guide that owns its details. The goal is to connect a visual explanation to a real contract or recipe—not to make an animated picture stand in for implementation evidence.

## 03 — How should I use the gallery?

Start with the overview, then choose the exhibit closest to the question you have. Follow its deep-dive link for the contract and recipe. Treat animated diagrams as explanations, not runtime telemetry, unless a specific exhibit says it captures actual execution.

## 04 — See it in a minute

### 01 — Runtime composition at a glance

**See:** how a manifest request becomes a dependency-closed runtime assembly.

**Deep dive:** [What FSM_COS is](WHAT_IS_FSM_COS.md) · [Architecture](ARCHITECTURE.md).

### 02 — Dependency resolution

![Dependency resolution](assets/dependency-resolution.svg)

**See:** why the requested capability set may require additional MicroBundles before it can be assembled.

**Deep dive:** [Domain and composition model](DOMAIN.md) · [Consuming MicroBundles](CONSUMING_MICROBUNDLES.md).

### 03 — Preflight validation and failure boundaries

![FSM_COS preflight](assets/fsm-cos-preflight.svg)

**See:** checks that must happen before the host receives an assembly.

**Deep dive:** [Runtime manifest](RUNTIME_MANIFEST.md) · [Runtime boundary](RUNTIME_BOUNDARY.md).

### 04 — Arbitration and convergence

![Arbitration convergence](assets/arbitration-convergence.svg)

**See:** the bounded reconciliation stage in which loaded MicroBundles can reconcile composition state before handoff.

**Deep dive:** [Arbitration](ARBITRATION.md).

### 05 — RuntimeAssembly handoff

![Runtime assembly handoff](assets/runtime-assembly-handoff.svg)

**See:** the composition kernel's output boundary. RuntimeAssembly is a handoff to a host, not an application, game loop, or execution engine.

**Deep dive:** [Runtime assembly](RUNTIME_ASSEMBLY.md) · [WebPage integration](WEBPAGE_INTEGRATION.md).

### 06 — MicroBundle as a composable unit

![MicroBundle cartridge](assets/microbundle-cartridge.svg)

**See:** the conceptual unit of reusable capability that the composition kernel resolves and loads.

**Deep dive:** [Consuming MicroBundles](CONSUMING_MICROBUNDLES.md) · [Theory](THEORY.md).

### 07 — Runtime Experience Registry

**See:** multiple successfully composed assemblies retained side by side, with an explicit selected-runtime marker. The selection changes registry metadata only; it does not start or stop an application or workflow, and removal does not unload bundles.

**Deep dive:** [Runtime Experiences](RUNTIME_EXPERIENCES.md) · [Runtime Boundary](RUNTIME_BOUNDARY.md).

### 08 — The crane metaphor

![FSM_COS crane illustration](assets/fsm-cos-crane.svg)

**See:** the assembly-crane metaphor: FSM_COS composes the requested capability set and hands it to the host. The animated variant is a visual metaphor, not an executing runtime trace.

**Deep dive:** [Architecture](ARCHITECTURE.md) · [Runtime Boundary](RUNTIME_BOUNDARY.md).

## 05 — Choose your next step

- **Understand the problem and model:** [What Is FSM_COS?](WHAT_IS_FSM_COS.md).
- **Use the composition API:** [Consuming MicroBundles](CONSUMING_MICROBUNDLES.md).
- **Inspect runtime boundaries:** [RuntimeAssembly](RUNTIME_ASSEMBLY.md) and [Runtime Boundary](RUNTIME_BOUNDARY.md).
- **Explore related projects:** [The Singularity Workshop repository guide](WORKSHOP_REPOSITORIES.md).

---

[Documentation index](../DOCUMENTATION_INDEX.md)

---

### 🔗 Resources & Support

- **Project:** [FSM_COS](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS)
- **Workshop projects:** [FSM_API](https://github.com/TrentBest/FSM_API) · [FSM_Serialization](https://github.com/TrentBest/TheSingularityWorkshop.FSM_Serialization) · [WebPage](https://github.com/TrentBest/WebPage)
- **Connect:** [GitHub](https://github.com/TrentBest) · [Coder Legion profile](https://coderlegion.com/user/The%2BSingularity%2BWorkshop) · [Coder Legion community](https://coderlegion.com/)
- **Support:** [Patreon](https://www.patreon.com/c/TheSingularityWorkshop) · [PayPal](https://www.paypal.com/donate/?hosted_button_id=3Z7263LCQMV9J)

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>
