# FSM_COS Repository Experience Brief

> **Status: draft for repository-owner review.** This brief records the current truth and a proposed visitor journey. It is not evidence that a cinematic, interactive runtime, or Pages deployment exists.

## Identity

- **Repository:** [TheSingularityWorkshop.FSM_COS](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS)
- **Accountable owner:** Repository owner
- **Purpose in one sentence:** Compose a host-declared request into a validated, dependency-ordered MicroBundle RuntimeAssembly, without becoming the application or its execution engine.
- **Intended visitor:** Software architects, runtime/integration engineers, Workshop domain builders, and curious developers learning how independently authored capabilities can be composed.
- **What the visitor should understand after the opening:** A manifest expresses what is wanted; a host-supplied catalog makes capabilities resolvable; FSM_COS validates and composes the dependency closure; the result is handed across a separate execution/host boundary.
- **Primary destination / Pages URL:** https://trentbest.github.io/TheSingularityWorkshop.FSM_COS/
- **Return path to the Workshop:** [StoryBuilder Repository Experience Roster](https://github.com/TrentBest/StoryBuilder/blob/development/docs/REPOSITORY_EXPERIENCE_ROSTER.md) and the local [Workshop Repository Guide](WORKSHOP_REPOSITORIES.md).

## Opening cinematic

**Premise:** A host has a computation to assemble, but its capabilities were authored independently. The visitor enters the Assembly Hall to see how a declared request becomes a coherent composition.

**Target duration:** 20–45 seconds for a future cinematic. The current site does not yet implement this opening.

| Beat | Visitor sees / hears | Purpose | Evidence classification |
|---|---|---|---|
| Threshold | A host faces a set of independent capability modules and dependency relationships | Establish the real composition problem | Illustrative / proposed |
| Reveal | A RuntimeManifest names requested roots and versions; a host-supplied catalog makes the bundles available | Show the actual inputs and ownership boundary | Source-grounded concept |
| Demonstration | A requested capability expands into its dependency closure; prerequisites load first; bounded arbitration converges | Demonstrate the core value without pretending the diagram is live telemetry | Source-grounded illustration; live execution not yet connected to the cinematic |
| Identity | “FSM_COS — The Assembly Hall” and its role as the Workshop composition boundary | Name the domain and why it exists | Factual statement |
| Invitation | Visitor chooses the minimal consumer, technical Gallery, exact contracts, theory path, or neighboring execution owner | Hand control to the visitor and support different learning paths | Existing links; future cinematic handoff |

- **Skip:** The current static portal has a skip link to the main Assembly Hall content. A future cinematic must expose an explicit skip control.
- **Replay:** No cinematic exists to replay yet. Add Replay only with the future opening.
- **Sound-off equivalent:** The current portal uses no audio; essential meaning is textual.
- **Captions / transcript:** No audio is used. Any future narration requires captions and an equivalent text transcript.
- **Reduced-motion behavior:** The static portal and source SVG diagrams include reduced-motion handling. A future cinematic must provide a reduced-motion summary/transition.
- **Media sources and rights/provenance:** Current visuals are repository-authored SVG/HTML. No external music or narration is used.
- **Autoplay audio:** None. Any future sound must begin only after an intentional visitor action.

## Navigation model

- [ ] FPS / first-person
- [ ] RPG / point-and-click
- [x] Domain-specific guided/static composition observatory
- [ ] Static / guided authoring journey (the current portal is a static technical guide; a more immersive guided experience remains proposed)

The current portal is a responsive static guide with section navigation, a skip link, and direct routes to source, contracts, and evidence. It is not a live .NET runtime, interactive composition editor, or application host.

## Technical truth and evidence

| Claim shown to visitor | Classification | Implementation location | Test / source evidence | Last verified SHA |
|---|---|---|---|---|
| FSM_COS resolves requested roots through a host-supplied catalog | Implemented / source-checked | `src/FSM_COS/FsmCos.cs` | `tests/FSM_COS.Tests/FsmCosTests.cs`; minimal consumer | `4358ab3ca36a6a43902cca359f6be527a66ff618` |
| FSM_COS validates reachable dependency closure before bundle loading | Implemented / source-checked | `src/FSM_COS/FsmCos.cs` | dependency, cycle, identity, and resource-limit tests | `4358ab3ca36a6a43902cca359f6be527a66ff618` |
| Dependencies load before dependents; arbitration is bounded; successful composition returns RuntimeAssembly | Implemented / source-checked | `src/FSM_COS/FsmCos.cs`, `src/FSM_COS/RuntimeAssembly.cs` | `tests/FSM_COS.Tests/FsmCosTests.cs`; [minimal consumer recipe](../samples/FSM_COS.MinimalConsumer/Program.md) | `4358ab3ca36a6a43902cca359f6be527a66ff618` |
| Animated dependency diagrams show actual live composition | Not claimed | `docs/assets/*.svg` | Diagrams are authored explanatory visuals, not runtime telemetry | `4358ab3ca36a6a43902cca359f6be527a66ff618` |
| FSM_Execution consumes RuntimeAssembly | Planned / not implemented | Cross-repository contract: [FSM_Execution #23](https://github.com/TrentBest/TheSingularityWorkshop.FSM_Execution/issues/23) | Current WorkflowDefinition/runner/coordinator contract is distinct; no adapter exists | Not applicable |
| Portable ontology/digest resolution is the public packaged API | Not claimed | Source-integration path is gated; see [FSM_COS #51](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/issues/51) | Public package compatibility remains the numeric ID/version path | Not applicable |

Keep these separate:

- **Live:** current implementation and source/test evidence support the behavior.
- **Simulated:** a simplified model, if one is added, is clearly labelled as such.
- **Illustrative:** current authored SVG and static diagrams explain the flow; they do not capture a running composition.
- **Planned:** a cinematic opening, interactive composition explorer, and the FSM_COS-to-FSM_Execution adapter are not yet implemented.

A successful RuntimeAssembly proves composition convergence under the documented contract. It does not prove artifact-byte verification, arbitrary semantic compatibility, execution, scheduling, presentation, or deployment.

## Visual and audio ownership

- **Visualization source / owner:** FSM_COS owns its authored composition diagrams and their source/provenance. GUI.SVG/Visualize integration must be claimed only where the generator and source revision are documented.
- **Rendering source / owner:** The current Pages portal is static HTML/CSS/SVG. It does not claim Renderer runtime integration.
- **Audio or score source / owner:** None currently.
- **Asset provenance and approval:** Repository-authored SVG/HTML; no external media.
- **Fallback when an optional provider is unavailable:** Text, static diagrams, and direct documentation/source links remain the complete fallback.
- **Unverified integrations that must not be implied:** RuntimeAssembly-to-FSM_Execution adapter, live execution trace, interactive .NET runtime in the browser, Renderer-owned scene, live GUI.SVG data binding, audio playback, and published Pages deployment.

## Status and visitor handoff

- **Build status source:** [FSM_COS GitHub Actions](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions).
- **Test status source:** Exact-head workflow evidence; latest documentation checkpoint was queued/pending when this brief was drafted.
- **Pages artifact / workflow evidence:** [Pages workflow](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/workflows/pages.yml). The workflow verifies the static artifact and stamps the Workshop Jazz Hands signature. Deployment requires an explicit manual dispatch on development with deploy=true; no deployment is authorized or claimed.
- **Known limitations:** Current Pages experience is a static composition guide; cinematic and interactive runtime portrayal remain unverified; FSM_Execution does not yet consume RuntimeAssembly; the permanent branch inventory still includes the noncanonical fix/markdown-footer-validation branch.
- **Next meaningful action for the visitor:** Run the [minimal consumer](../samples/FSM_COS.MinimalConsumer/Program.md), then explore [Architecture](ARCHITECTURE.md), [Theory](THEORY.md), [Runtime Boundary](RUNTIME_BOUNDARY.md), and [Gallery](GALLERY.md).
- **Related repository handoffs and why they matter:**
  - [MicroBundleDomain](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain) defines what a MicroBundle is.
  - [MicroBundleRepository](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository) owns immutable artifact storage and retrieval.
  - [FSM_API](https://github.com/TrentBest/FSM_API) supplies FSM and state/context primitives.
  - [FSM_Execution](https://github.com/TrentBest/TheSingularityWorkshop.FSM_Execution) owns workflow execution/lifecycle for its own contract; the typed RuntimeAssembly bridge is tracked in [issue #23](https://github.com/TrentBest/TheSingularityWorkshop.FSM_Execution/issues/23).
  - [StoryBuilder](https://github.com/TrentBest/StoryBuilder) coordinates the shared Workshop visitor journey; FSM_COS owns this domain's technical truth and evidence.

## Acceptance record

- [x] Opening explains this repository's actual purpose through the current static portal.
- [ ] Future cinematic has Skip and Replay.
- [x] Essential meaning survives sound-off; no audio is required.
- [x] Reduced-motion handling exists for current static content and SVG diagrams.
- [x] Current guided/static navigation is clearly distinguished from FPS/RPG.
- [x] Status and source evidence are linked.
- [x] Live, illustrative, and planned claims are distinguished.
- [ ] Return-to-Workshop path has been owner-reviewed and browser-verified.
- [ ] Latest exact-head build/test and Pages artifact checks have passed for the revision presented.
- [ ] Future cinematic/interactive experience has been implemented and tested.

**Reviewed by repository owner:** Pending  
**Review date (UTC):** 2026-12-06 draft  
**Source revision:** `4358ab3ca36a6a43902cca359f6be527a66ff618`  
**Outstanding decisions:** Owner review of the opening premise and visitor journey; whether a live composition explorer is a suitable first interactive exhibit; exact contract and acceptance tests for FSM_Execution integration.
