![The Singularity Workshop animated moniker](https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg)

# FSM_COS Repository Experience Brief

> **Status: bounded 3D presentation slice implemented; first-person walkabout remains in progress.** The Assembly Hall now has a source-built Renderer frame, Visualize WebGPU submission, and Playwright/SwiftShader browser-pixel proof for the threshold and Host Intake station. Exact-head Pack/build/source-integration/public-package checks passed in [run #50667923515](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/runs/50667923515), CodeQL passed in [run #50667923551](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/runs/50667923551), and the owner-authorized Pages deployment passed in [run #50667923718](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/runs/50667923718) at source `f7e1b45`. NuGet publication was skipped. This is a fixed observer view, not a navigable FPS world or live bundle execution. Independent public-route confirmation remains outstanding.

## Identity

- **Repository:** [TheSingularityWorkshop.FSM_COS](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS)
- **Accountable owner:** Repository owner
- **Purpose in one sentence:** Compose a host-declared request into a validated, dependency-ordered MicroBundle RuntimeAssembly, without becoming the application or its execution engine.
- **Intended visitor:** Technically fluent builders and game-literate players who can read a space through movement, interaction, and system feedback. This is not a beginner game tutorial or a controller lesson.
- **What the visitor should understand after the opening:** A manifest expresses what is wanted; a host-supplied catalog makes capabilities resolvable; FSM_COS validates and composes the dependency closure; the result is handed across a separate execution/host boundary.
- **StoryBuilder destination ID:** `assembly-hall` (reuse the existing canonical FSM_COS destination; the shipyard crane is a local exhibit within it, not a new shared destination).
- **Primary destination / Pages URL:** https://trentbest.github.io/TheSingularityWorkshop.FSM_COS/ (the owner-authorized GitHub Pages deployment completed successfully in [run #50206044338](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/runs/50206044338); independent browser confirmation of public-route reachability remains outstanding, so StoryBuilder's `canonicalRoute` stays null until observed).
- **Return path to the Workshop:** [StoryBuilder Repository Experience Roster](https://github.com/TrentBest/StoryBuilder/blob/development/docs/REPOSITORY_EXPERIENCE_ROSTER.md) and the local [Workshop Repository Guide](WORKSHOP_REPOSITORIES.md).
- **StoryBuilder-authored scene/beat handoff:** StoryBuilder has supplied a review-ready nine-beat `storybuilder.authored-scene-beat.v1` proposal in [the authoring brief](https://github.com/TrentBest/StoryBuilder/blob/development/docs/ASSEMBLY_HALL_AUTHORING_PROPOSAL.md) and [manifest](https://github.com/TrentBest/StoryBuilder/blob/development/docs/examples/assembly-hall.v1.json). All nine beats remain `proposed`, not accepted canon. FSM_COS checks in that manifest and its C# proof consumes the exact scene/revision identity plus the threshold and Host Intake beat IDs. The shared destination remains `partial` with `canonicalRoute: null` pending independent public-route observation.

## StoryBuilder authored-scene consumer contract

StoryBuilder defines the read-only `storybuilder.authored-scene-beat.v1` contract and JSON Schema. FSM_COS now checks in the nine-beat `assembly-hall` v1 export and the `AssemblyHallBrowserProof` C# sample reads it at build time. The proof validates the schema/review status and nine-beat roster, then derives the scene/revision IDs and first two beat IDs directly from the manifest; it does not create parallel narrative IDs.

- StoryBuilder owns the scene/beat IDs, revision and supersession chain, authored order and intent, actor/action/dialogue, event references, caption/transcript/accessibility alternatives, and exact visual-asset revision plus declared rights provenance.
- FSM_COS owns the local technical stations, composition semantics, deterministic demonstrations, source/test evidence, and the mapping from StoryBuilder beat IDs to those local stations. It will not create parallel scene IDs, persist a duplicate story schema, or promote a proposed beat into canon.
- The checked-in manifest remains a review proposal (`readyForReview`; all beats `proposed`). The current C# proof records its schema, scene/revision IDs, and the two beat IDs mapped into the threshold/Host Intake fixture. It does not currently assert a manifest SHA-256 or prove that all nine beats have been rendered or played.
- StoryBuilder timing is editorial presentation intent; it does not become MicroBundle scheduling or FSM_Execution policy. Renderer selects observer-relative representation; Visualize adapts and submits the frame through its provider-owned WebGPU backend; the Pages host owns device/canvas lifecycle. The current proof is a fixed exported observer view, not player locomotion, a repeated live frame stream, or a live composition session.

StoryBuilder's nine-beat roster, atmosphere direction, and return-to-Workshop editorial beat are now present as a review-ready proposal in [StoryBuilder #28](https://github.com/TrentBest/StoryBuilder/issues/28). The proposal remains unaccepted canon; the public destination route remains null until independently observed.

## Original architecture intent

The Assembly Hall is one part of a larger system vision, not the whole destination. The original owner-described sketch placed FSM_API at the heart, grouped memory, REST, serialization, and micro packages into FSM_Layer, connected that layer to AnyApp and MyVR, and treated ontology as a cross-cutting foundation for creating corresponding digiverses. The broader vision was named FSM_COS — Finite State Machine Compute Operating System.

The current repository implements the composition-kernel responsibility within that larger vision. It does not claim to implement all memory, REST, serialization, ontology authoring, host, or digiverse behavior itself. The [Architecture Origins](ARCHITECTURE_ORIGINS.md) record preserves the original intent and maps each need to its current responsibility boundary. The original drawing's exact visual layout remains subject to comparison with its photograph.

## Opening sequence

**Premise:** A host has a computation to assemble, but its capabilities were authored independently. The visitor enters the Assembly Hall to see how a declared request becomes a coherent composition.

**Target duration:** 20–45 seconds for an optional in-world arrival sequence. The player enters in first person; this is not a mandatory cutscene or tutorial. The current site does not yet implement this opening.

| Beat | Player sees / experiences | Purpose | Evidence classification |
|---|---|---|---|
| Threshold | A host faces a set of independent capability modules and dependency relationships | Establish the real composition problem | Illustrative / proposed |
| Reveal | A RuntimeManifest names requested roots and versions; a host-supplied catalog makes the bundles available | Show the actual inputs and ownership boundary | Source-grounded concept |
| Demonstration | A requested capability expands into its dependency closure; prerequisites load first; bounded arbitration converges | Demonstrate the core value without pretending the diagram is live telemetry | Source-grounded illustration; live execution is not connected to the planned 3D scene |
| Identity | “FSM_COS — The Assembly Hall” and its role as the Workshop composition boundary | Name the domain and why it exists | Factual statement |
| Invitation | Visitor chooses the minimal consumer, technical Gallery, exact contracts, theory path, or neighboring execution owner | Hand control to the visitor and support different learning paths | Existing links; future in-world handoff |

- **Skip:** The current static portal has a skip link to the main Assembly Hall content. The future 3D arrival sequence must expose an explicit skip control.
- **Replay:** No 3D arrival sequence exists to replay yet. Replay belongs to the optional opening sequence, never a forced tutorial.
- **Sound-off equivalent:** The current portal uses no audio; essential meaning is textual.
- **Captions / transcript:** No audio is used. Any future narration requires captions and an equivalent text transcript.
- **Reduced-motion behavior:** The static portal and source SVG diagrams include reduced-motion handling. The future 3D arrival and camera effects must provide a reduced-motion summary/transition. The current scenario and shipyard labs are deterministic, keyboard-operable native HTML and do not require motion.
- **Media sources and rights/provenance:** Current visuals are repository-authored SVG/HTML. No external music or narration is used.
- **Autoplay audio:** None. Any future sound must begin only after an intentional visitor action.

## Navigation model

- [x] FPS / first-person (target experience; not yet implemented)
- [ ] RPG / point-and-click
- [ ] Domain-specific guided/static composition observatory
- [x] Static / guided technical reference (current implementation only)

The portal retains its technical guide, captured .NET trace inspector, seven-outcome composition scenario lab, illustrative registry gallery, and nine-stage Shipyard Crane fixture. It now also includes a bounded 3D browser scene at `docs/site/assembly-hall/`: the threshold and Host Intake geometry are built from an FSM_COS-owned scene fixture, represented by a Renderer `RenderSceneSnapshot`/`RenderFrame`, adapted and exported by Visualize, and submitted through Visualize's WebGPU backend. The Pages Playwright/SwiftShader smoke consumes the exact generated submission and verifies browser pixels. This is a fixed exported observer view; it is not an FPS locomotion host, live repeated-frame stream, semantic station interaction loop, live .NET composition, or production RuntimeAssembly execution.

## 3D Assembly Hall — experience direction

**Design rule:** the visitor enters an operating composition facility. They are not asked to read a README, complete a beginner tutorial, or learn a game controller. The intended player already understands first-person movement and environmental interaction. The space itself communicates the package's purpose.

### Spatial grammar

1. **Arrival / Host Intake:** a manifest console presents the host's requested roots and versions. A host-supplied catalog is represented as independently authored capability modules arriving from distinct bays.
2. **Dependency Atrium:** the player can move among modules. Selecting a requested root reveals its dependency closure as physical links/conduits. Missing dependencies and cycles must appear as visibly blocked composition states, not silently disappear.
3. **Validation Gate:** a preflight chamber exposes identity, version, relationship, and resource-limit checks. Invalid composition cannot proceed to the assembly floor.
4. **Load Sequence:** capability modules move or illuminate in prerequisite-first order. The sequence must be derived from a real FSM_COS result or an exact captured output from the minimal consumer—not an invented animation order.
5. **Arbitration Core:** a bounded convergence instrument shows arbitration iterations and its configured limit. Convergence and exhaustion have distinct terminal presentations.
6. **Assembly Handoff:** successful composition forms the RuntimeAssembly at a transfer gantry. A separate, clearly marked boundary leads toward FSM_Execution / host consumption. Do not animate workflow execution as though the adapter exists.
7. **Experience Registry Gallery:** multiple retained RuntimeAssembly bays show that a host can compose and register a replacement before explicitly changing the selected runtime ID. The active marker changes; the registry does not launch, execute, unload, or dispose the bundles.
8. **Inspection Catwalk:** source, tests, API contracts, Gallery, theory, and evidence remain available as in-world inspection points without turning the whole experience into floating documentation panels.

### Player model and interaction

- Primary mode: first-person traversal with familiar mouse-look and WASD movement; gamepad support is optional, not a prerequisite.
- Interaction is contextual and deliberate: inspect, select, activate, compare, and observe. Avoid forced tutorial popups, quiz gates, arbitrary collectibles, XP, or unrelated combat.
- The visitor should be able to approach the machinery in any order, then activate a composed demonstration when ready.
- No artificial difficulty should obscure the domain. The challenge is understanding a real composition system through its behavior, not mastering a game mechanic.
- Preserve direct access to Skip, Replay, source/evidence inspection, and a fast route to the central demonstration.

### Technical implementation and evidence boundary

- **Scene authority:** FSM_COS owns the composition semantics and the trace/fixture that describes what the hall demonstrates.
- **3D representation:** a bounded native Renderer → Visualize path is now implemented for the threshold/Host Intake slice. The C# sample creates the source scene snapshot and observer frame, applies Renderer Event Horizon selection, uses Visualize's `RendererFrameAdapter` and browser-submission exporter, and the Pages host consumes that exact submission with Visualize's WebGPU backend. This proves a fixed observer view and browser pixel output under Playwright/SwiftShader, not physical-GPU performance, dynamic camera control, collision, or live repeated frames.
- **Verified proof ladder:** `docs/site/data/assembly-trace.json` is generated from the real .NET minimal consumer and regenerated/drift-checked by package workflow [#48254874139](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/runs/48254874139) at development checkpoint `efd7285492527f8f1329185c923b6e1386cb928a`. That exact-head workflow passed build/test, public-package compatibility, complete repository-source integration, candidate-package consumer, package-content verification, analyzers, sample execution, and trace regeneration/drift checks; it includes the concurrent runtime-identity reservation regression. The exact-head Pages artifact workflow [#48190611459](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/runs/48190611459) passed at the unchanged Pages source checkpoint `a9715ab404c42973fc5518e32bcf4c3066f3d809`, including browser module syntax checks and three Node test suites, and uploaded artifact [16230637757](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/runs/48190611459/artifacts/16230637757). The scenario lab evaluates seven deterministic fixtures: successful dependency-first composition, missing root, missing dependency, dependency cycle, version mismatch, invalid manifest, and arbitration exhaustion. It derives prerequisite-first order where valid and explicitly reports an illustrative browser simulation with no bundle execution or RuntimeAssembly creation. The shipyard operator console reuses those same seven fixture outcomes to project nine crane stages; its success state represents the fixture's composition result and host handoff boundary only, never live execution or a created production RuntimeAssembly. Its Node tests cover all seven outcomes, including distinct intake rejection, dependency blocking, and arbitration exhaustion. This is a 2D operator-console prototype; it does not satisfy the first-person 3D acceptance criteria. The C# `RuntimeExperienceHost` / `RuntimeExperienceRegistry` behavior remains source-backed by .NET tests and documentation; the browser registry projection is illustrative and not connected to the C# runtime. A further source-integration guard now rejects portable composition when a binding lacks a materializer-verified SHA-256, including digestless declarations whose trusted resolver must still supply a verified immutable digest; the regression test is in the latest pending package/source-integration run. Pages deployment and NuGet publication were skipped. Live browser execution remains unclaimed.
- **No false telemetry:** the exported .NET trace is captured real output; the browser inspector is an interactive projection of that captured artifact, not live telemetry or a simulated composer; authored lighting, particles, and ambient motion remain illustrative.
- **No engine substitution:** do not introduce a third-party engine or a parallel runtime without an architecture review. Use Workshop Renderer/Visualize contracts where their current implementation supports the required behavior.
- **Fallback:** a concise static composition summary and direct technical references remain available if WebGPU is unavailable. The 3D experience must not make the browser's graphics capability a gate to understanding or evidence.

### Experience acceptance

- The hall is genuinely navigable in 3D, not a 2D page with a perspective background.
- The Experience Registry Gallery demonstrates compose/register, explicit selection, clear selection, and registry removal without depicting execution or disposal.
- Every major space maps to a real FSM_COS responsibility or an explicitly labelled integration boundary.
- A dependency-first assembly sequence is traceable to a real test/sample result.
- Missing dependency, invalid graph, arbitration exhaustion, and successful assembly are distinguishable.
- The RuntimeAssembly handoff is visually separate from FSM_Execution execution, which remains unimplemented until its typed adapter is delivered.
- The player can skip, replay, inspect, and leave without forced onboarding.
- Browser interaction, keyboard focus, reduced motion, sound-off equivalence, and no-WebGPU fallback are tested.
- The exact source revision, scene artifact, and browser acceptance evidence are linked from the visitor-facing status panel.


## Technical truth and evidence

| Claim shown to visitor | Classification | Implementation location | Test / source evidence | Last verified SHA |
|---|---|---|---|---|
| FSM_COS resolves requested roots through a host-supplied catalog | Implemented / source-checked | `src/FSM_COS/FsmCos.cs` | `tests/FSM_COS.Tests/FsmCosTests.cs`; minimal consumer | `4358ab3ca36a6a43902cca359f6be527a66ff618` |
| FSM_COS validates reachable dependency closure before bundle loading | Implemented / source-checked | `src/FSM_COS/FsmCos.cs` | dependency, cycle, identity, and resource-limit tests | `4358ab3ca36a6a43902cca359f6be527a66ff618` |
| Dependencies load before dependents; arbitration is bounded; successful composition returns RuntimeAssembly | Implemented / source-checked | `src/FSM_COS/FsmCos.cs`, `src/FSM_COS/RuntimeAssembly.cs` | `tests/FSM_COS.Tests/FsmCosTests.cs`; [minimal consumer recipe](../samples/FSM_COS.MinimalConsumer/Program.md) | `4358ab3ca36a6a43902cca359f6be527a66ff618` |
| RuntimeExperienceHost composes/registers without activation; RuntimeExperienceRegistry retains multiple assemblies, reserves in-flight identities, and tracks selected runtime identity | Implemented / source-checked | `src/FSM_COS/RuntimeExperienceHost.cs`, `src/FSM_COS/RuntimeExperienceRegistry.cs` | `tests/FSM_COS.Tests/RuntimeExperienceRegistryTests.cs`; [Runtime Experiences](RUNTIME_EXPERIENCES.md) | Verified at source revision `7134e09a7db256871f8fd41d3e762ac3faeca841`; exact-head package workflow #48254874139 passed, including concurrent duplicate-composition rejection before a second bundle load |
| Animated dependency diagrams show actual live composition | Not claimed | `docs/assets/*.svg` | Diagrams are authored explanatory visuals, not runtime telemetry | `4358ab3ca36a6a43902cca359f6be527a66ff618` |
| FSM_Execution consumes RuntimeAssembly | Planned / not implemented | Cross-repository contract: [FSM_Execution #23](https://github.com/TrentBest/TheSingularityWorkshop.FSM_Execution/issues/23) | Current WorkflowDefinition/runner/coordinator contract is distinct; no adapter exists | Not applicable |
| Portable ontology/digest resolution is the public packaged API | Not claimed | Source-integration path is gated; see [FSM_COS #51](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/issues/51) | Public package compatibility remains the numeric ID/version path | Not applicable |

Keep these separate:

- **Live:** current implementation and source/test evidence support the behavior.
- **Simulated:** a simplified model, if one is added, is clearly labelled as such.
- **Illustrative:** current authored SVG and static diagrams explain the flow; they do not capture a running composition.
- **Implemented bounded presentation:** the threshold/Host Intake fixed observer view is rendered through Renderer → Visualize WebGPU and has exact-head browser-pixel evidence. **Still planned:** FPS locomotion/input/collision, a live repeated-frame host loop, semantic station interactions, a browser-connected RuntimeExperienceRegistry, live browser composition, and the FSM_COS-to-FSM_Execution adapter. The registry browser projection and scenario lab remain illustrative.

A successful RuntimeAssembly proves composition convergence under the documented contract. It does not prove artifact-byte verification, arbitrary semantic compatibility, execution, scheduling, presentation, or deployment.

## Visual and audio ownership

- **Visualization source / owner:** FSM_COS owns its authored composition diagrams and their source/provenance. GUI.SVG/Visualize integration must be claimed only where the generator and source revision are documented.
- **Rendering source / owner:** The current Pages portal is static HTML/CSS/SVG. The proposed 3D hall should consume Renderer/Visualize contracts only where exact source and test evidence support the integration.
- **Audio or score source / owner:** None currently.
- **Asset provenance and approval:** Repository-authored SVG/HTML; no external media.
- **Fallback when an optional provider is unavailable:** Text, static diagrams, and direct documentation/source links remain the complete fallback.
- **Unverified integrations that must not be implied:** RuntimeAssembly-to-FSM_Execution adapter, live execution trace, interactive .NET runtime in the browser, production Renderer/Visualize 3D scene integration, live GUI.SVG data binding, audio playback, and published Pages deployment.

## Status and visitor handoff

- **Build status source:** [FSM_COS GitHub Actions](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions).
- **Test status source:** The latest code checkpoint [8d2196d472e7a79a8536293f001f22b29eb43bc2](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/commit/8d2196d472e7a79a8536293f001f22b29eb43bc2) passed exact-head Pack/build/test/source-integration/public-package-compatibility [#50206044000](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/runs/50206044000), CodeQL [#50206044037](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/runs/50206044037), and Sith Policy [#50206044068](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/runs/50206044068). NuGet publication was skipped. Documentation-only follow-ups then refreshed the publication guide, README, documentation index, and this Experience Brief through [1b69b462d01b72401c3e7c4524b2b537e438d8f3](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/commit/1b69b462d01b72401c3e7c4524b2b537e438d8f3); they do not change runtime source, `docs/site`, or the Pages workflow. Follow-on Sith evidence automation produced [7a45246](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/commit/7a45246ffb3b53cb54c5f432b2f02c7b36604c7d) after successful branch-policy evaluation [#50036606651](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/runs/50036606651). Exact-head Pack/CodeQL results for the final documentation-only successor were not independently observed; the verified implementation baseline remains `8d2196d`. The branch inventory is exactly `development` + `master`; no branch deletion or PR mutation was performed.
- **Benchmark integrity:** The earlier run [#48233851065](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/runs/48233851065) enumerated 121 cases but 56 COS-LOAD/COS-SCH/COS-VAL cases failed fixture setup and emitted `NA`; it is not a valid baseline. Deterministic 64-hex fixture hashes and corrected benchmark parameterization fixed the fixture setup. Corrected full-suite run [#48254874063](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/runs/48254874063) validated 118 measured cases across 14 CSV reports, with no missing/NA/NaN/blank means; raw artifact [16261029947](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/runs/48254874063/artifacts/16261029947) is retained. Follow-up benchmark [#48259362025](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/runs/48259362025), at code checkpoint `a329d56beecccd83df7fb3c19f0f2e338696a7f5`, passed the stable-ID suite and complete-measurement integrity gate after the filesystem lock change. This establishes measurement coverage, not a stable performance baseline or performance improvement.
- **Pages artifact and deployment evidence:** exact development head [`f7e1b45`](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/commit/f7e1b45b2d2a4601b545b3fb50153e07b82cdff2) passed [Pack/build/source integration/public-package compatibility #50667923515](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/runs/50667923515), [CodeQL #50667923551](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/runs/50667923551), and owner-authorized [Pages artifact + deployment #50667923718](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/runs/50667923718). The Pages job checked out development Renderer and Visualize sources, built the Assembly Hall Renderer → Visualize submission, ran the browser-pixel smoke, stamped Jazz Hands and source revision, uploaded the artifact, and deployed it. NuGet publication was skipped. Independent public-route observation remains outstanding; StoryBuilder `canonicalRoute` remains null until verified.
- **Known limitations:** The Pages experience now includes a fixed 3D threshold/Host Intake view with exact Renderer → Visualize WebGPU browser-pixel evidence, alongside the captured .NET trace inspector, fixture-backed composition scenario lab, illustrative registry model, and Shipyard Crane. It is not yet a navigable FPS world: no player locomotion, live repeated-frame stream, collision, semantic station interaction, browser-connected registry, or live browser composition exists. The WebGPU pixel proof ran under Playwright/SwiftShader and is not physical-GPU evidence. The public FSM_COS package still exposes the numeric RuntimeManifest/catalog compatibility path. In repository-source integration, MicroBundleRepository's `RestPortableMicroBundleCatalog` resolves digest-pinned roots/transitive dependencies, verifies and materializes bytes, allocates platform-local slots, validates portable/Domain dependency projections, and publishes an in-memory catalog generation only after closure validation. FSM_COS now exposes `PortableRuntimeManifest` and `FsmCos.ExecutePortable`, so the caller supplies portable roots plus the explicit binding set rather than translating ontology roots to numeric Domain IDs itself; FSM_COS performs that compatibility projection internally and validates the full binding set before `Load`. The direct entry point remains source-integration-only; digestless exact-version resolution is not implemented. FSM_COS `PlatformMicroBundleSlotIndex.ResolveOrAssignMany` is now consumed by MicroBundleRepository after complete portable-closure validation. The Repository adapter reserves the complete ontology set in one compare-and-swap snapshot write; cancellation after that durable write but before catalog publication may leave the complete stable slot set reserved, but cannot leave a partially reserved prefix. This is stable identity reservation, not an atomic preload-plus-host-activation transaction. The portable projection API is not part of the ordinary package build. Domain/Repository canonical portable-version validation parity was reconciled on development on 2026-12-10 (see [MicroBundleDomain #28](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/issues/28)); trusted digestless exact-version resolution remains unimplemented. FSM_Execution does not yet consume RuntimeAssembly. The permanent branch inventory still includes the noncanonical `fix/markdown-footer-validation` branch, so Sith Policy remains fail-closed.
- **Next meaningful action for the visitor:** Run the [minimal consumer](../samples/FSM_COS.MinimalConsumer/Program.md), then explore [Architecture](ARCHITECTURE.md), [Theory](THEORY.md), [Runtime Boundary](RUNTIME_BOUNDARY.md), and [Gallery](GALLERY.md).
- **Related repository handoffs and why they matter:**
  - [MicroBundleDomain](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain) defines what a MicroBundle is.
  - [MicroBundleRepository](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository) owns immutable artifact storage and retrieval.
  - [FSM_API](https://github.com/TrentBest/FSM_API) supplies FSM and state/context primitives.
  - [FSM_Execution](https://github.com/TrentBest/TheSingularityWorkshop.FSM_Execution) owns workflow execution/lifecycle for its own contract; the typed RuntimeAssembly bridge is tracked in [issue #23](https://github.com/TrentBest/TheSingularityWorkshop.FSM_Execution/issues/23).
  - [StoryBuilder](https://github.com/TrentBest/StoryBuilder) coordinates the shared Workshop visitor journey; FSM_COS owns this domain's technical truth and evidence.
  - [Renderer #29](https://github.com/TrentBest/TheSingularityWorkshop.Renderer/issues/29), [Visualize #52](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/issues/52), and [Visualize #53](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/issues/53) remain open for broader observer lifecycle, host-controlled camera/input, and reusable repeated-frame handoff. The current Assembly Hall proof already consumes the Renderer → Visualize adapter and WebGPU backend for a fixed exported frame; it does not close those broader contracts or supply locomotion/collision.

## Acceptance record

- [x] Opening explains this repository's actual purpose through the current static portal.
- [ ] Future first-person 3D experience has Skip and Replay.
- [x] Essential meaning survives sound-off; no audio is required.
- [x] Reduced-motion handling exists for current static content and SVG diagrams.
- [x] Current static guide is clearly distinguished from the planned first-person 3D experience.
- [x] Status and source evidence are linked.
- [x] Live, illustrative, and planned claims are distinguished.
- [ ] Return-to-Workshop path has been owner-reviewed and browser-verified.
- [x] Latest exact-head package/build/source-integration checks passed at development HEAD `8c922c84a393888c56fa4ae589ab2dbdac2d8b88`, including public-package compatibility; CodeQL passed at the same HEAD. NuGet publication was skipped.
- [x] Corrected benchmark suite passed the stable-ID and complete-measurement integrity gate at code checkpoint `a329d56beecccd83df7fb3c19f0f2e338696a7f5`; this is coverage evidence, not a performance baseline.
- [ ] First-person 3D scene, interactions, and browser acceptance tests have been implemented.

**Reviewed by repository owner:** Pending  
**Review date (UTC):** 2026-12-10 working draft  
**Brief revision basis:** updated on FSM_COS development to preserve the original architecture intent; implementation evidence remains pinned per row above.  
**Outstanding decisions:** Advance the fixed observer scene into a host-controlled first-person walkabout using the existing Workshop input and Renderer/Visualize contracts; add semantic station interactions and repeated-frame publication; keep the typed FSM_COS → FSM_Execution adapter as a separately owned contract; obtain independent public-route browser confirmation before setting StoryBuilder `canonicalRoute`. The StoryBuilder scene proposal exists but remains `readyForReview` with all nine beats `proposed`.

---

## Shipyard crane — primary playable metaphor (proposed)

**Direction:** make the Assembly Hall a working orbital shipyard. The visitor begins in the operator's cab of a towering gantry crane, overlooking a dry dock, rail spur, heavy-haul road, fabrication bays, and a field of independently authored MicroBundle cargo modules. A manifest arrives as the build order. The player uses the crane to retrieve, inspect, stage, and place the requested modules into a ship, truck, or train assembly frame.

This is a domain metaphor, not a claim that the browser is already connected to the C# composer. The crane interaction should teach the actual composition contract, while the evidence panel identifies which events come from captured .NET output and which are authored presentation.

### The playable loop

1. **Take the crane:** enter the cab, look over the yard, and inspect the build order. Choose a target frame: ship, truck, or train. These are different visual shells for the same composition lesson, not different FSM_COS runtime types.
2. **Read the manifest:** the order names requested root MicroBundles and versions. The manifest remains the editable request; it is not the dependency graph and it is not an artifact download queue.
3. **Locate cargo:** the host-provided catalog is represented by labeled cargo bays. Resolve each requested root, then reveal its transitive dependency closure. Missing cargo, conflicting versions, invalid identities, and dependency cycles must block the build with an explicit reason.
4. **Stage the load:** the crane moves modules to a staging apron. The player can inspect dependencies and the prerequisite-first order. The authoritative order must come from the actual composition result or a captured minimal-consumer trace; the visual puzzle must not invent a legal order.
5. **Run inspection:** the preflight gantry checks the declared identity/version/dependency/resource constraints before load callbacks begin. A failed inspection leaves the assembly uncommissioned and shows the actual failure phase.
6. **Load and reconcile:** place modules in prerequisite-first order, then watch the bounded arbitration instrument report rounds and convergence. The player may observe the process; the player must not be asked to override or falsify the engine's result.
7. **Commission the assembly:** on success, the cargo resolves into a completed RuntimeAssembly and receives a clear COMPOSED state. On failure, the build remains incomplete and the failure/compensation result is shown honestly.
8. **Transfer at the handoff gantry:** the completed assembly is presented to the separate FSM_Execution / host boundary. The crane does not start the vehicle, run workflows, or pretend the typed RuntimeAssembly adapter exists. The visitor can inspect the receiving boundary and its current integration status.
9. **Build another:** the registry gallery can show multiple composed assemblies retained side-by-side. The operator explicitly selects which runtime identity the host wants; selection is metadata, not an engine start/stop action.

### Crane controls and interaction design

- Mouse-look and WASD move the visitor around the yard; interaction is deliberate and contextual.
- The crane has a simple operator interface: select cargo, raise/lower, traverse, rotate, attach/release. Keyboard and pointer alternatives must exist; no precision twitch gameplay.
- The load has visible attachment points and dependency links. A dependent module cannot be presented as ready before its prerequisites are satisfied.
- Inspection can be performed from the cab or at a safe ground-level console. Never require a long crane maneuver merely to read technical details.
- Keep a direct Run verified composition route for visitors who want to inspect the real trace without playing the crane loop. Skip/replay and reduced-motion options remain first-class.
- Ship, truck, and train are selectable visual assembly frames. Start with one polished vertical slice; expand the other frames only when the same interaction is reusable and tests cover it.

### Mapping the metaphor to domain truth

| Shipyard element | FSM_COS meaning | Evidence / boundary |
|---|---|---|
| Build order / manifest console | RuntimeManifest, root MicroBundle IDs and requested versions | Implemented C# contract |
| Cargo bays / inventory registry | Host-supplied IMicroBundleCatalog resolution | Implemented C# contract; catalog owns availability |
| Cargo labels and dependency tethers | Resolved dependency closure and identity/version relationships | Implemented and tested composition behavior |
| Inspection gantry | Request validation, graph validation, resource bounds, pre-load checks | Implemented C# phases; exact validation output should be trace-backed |
| Provider checkpoint | Optional typed provider preparation; per-bundle context; host-derived requester identity; consumer-scoped provider grants | Implemented opt-in .NET path with source-integration tests; not part of the default NuGet surface, and not exercised by the browser fixture; handle acquisition is not invocation-time authorization |
| Crane load sequence | Prerequisite-first MicroBundle loading and configuration delivery | Implemented C# behavior; order must be trace-derived |
| Reconciliation instrument | Bounded Arbitrate rounds and convergence | Implemented C# behavior |
| Commissioning certificate | Successful RuntimeAssembly result | Implemented C# result; not a running application |
| Multiple dry docks / completed frames | RuntimeExperienceHost and RuntimeExperienceRegistry | Registration and selection are implemented; no execution/unload/disposal claim |
| Handoff gantry / outbound rail | RuntimeAssembly → FSM_Execution / host integration | Separate boundary; typed adapter remains outstanding in FSM_Execution #23 |
| Crane animation, sparks, sound, vehicle shell | Visual/narrative presentation | Illustrative until backed by Renderer/Visualize integration and Pages browser evidence |

### Implementation sequence and acceptance gates

- **Slice 1 — yard observatory:** shipyard vista, cab, build-order panel, inspectable cargo modules, clear technical links, accessible static fallback.
- **Slice 2 — deterministic crane loop:** pick/place interactions driven by fixture data and explicit status labels. This is an illustrative training interaction, not live C# execution.
- **Slice 3 — verified composition trace:** replay the captured minimal-consumer trace through the same cargo/gantry vocabulary. Every displayed event links to the trace and exact source revision.
- **Slice 4 — live browser composition:** only if a supported host/API boundary is deliberately implemented and security-reviewed. Do not call a browser simulation live composition.
- **Slice 5 — expanded vehicles and registry:** ship, truck, train frames plus multiple registered assembly bays; tests prove the visual states correspond to actual registry semantics.

Acceptance requires that the crane cannot make an invalid composition appear successful; a failed build remains visibly failed; every stage maps to a real FSM_COS contract or is labeled illustrative; the assembly/execution boundary is unmistakable; keyboard, pointer, reduced-motion, skip, replay, and no-WebGPU fallback are tested; and the exact revision/evidence is visible. The first release should be a polished shipyard vertical slice, not three shallow demos.

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>
