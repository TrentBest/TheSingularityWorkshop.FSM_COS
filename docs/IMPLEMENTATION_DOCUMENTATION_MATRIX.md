![The Singularity Workshop animated moniker](https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg)

## Current implementation / documentation / Pages checkpoint — 2026-12-18 UTC

- **Implementation/Pages checkpoint:** [`a560ffc6e3ed3905fd700a35d731390b29cb89c1`](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/commit/a560ffc6e3ed3905fd700a35d731390b29cb89c1). The subsequent evidence-matrix-only refreshes, including the latest matrix wording correction, do not change runtime source or the published Pages site. The Pages guide branding/package-safe link corrections remain in the checkpoint's ancestry.
- **Exact-head validation:** [Pack/build/test, source integration, public-package compatibility #50229774522](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/runs/50229774522) **passed**. [CodeQL #50229774569](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/runs/50229774569) **passed**. [Sith Policy #50229774781](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/runs/50229774781) **passed**. Live branch inventory is exactly `development` + `master`. NuGet publication was skipped.
- **Pages deployment:** the latest owner-authorized public deployment remains [run #50206044338](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/runs/50206044338), from site source [`8d2196d472e7a79a8536293f001f22b29eb43bc2`](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/commit/8d2196d472e7a79a8536293f001f22b29eb43bc2). It completed the .NET 10 build/tests, static entry-point checks, trace/registry/scenario/crane module checks, Jazz Hands and source-revision stamps, artifact upload, and reusable deployment job. No new Pages deployment was triggered for the latest docs-only commits because neither `docs/site/**` nor the Pages workflow changed. Independent browser confirmation of public-route reachability remains outstanding; StoryBuilder's `canonicalRoute` stays null until observed. See [Pages Publication and Evidence](PAGES_PUBLICATION.md).
- **Experience truth:** the deployed destination is the existing static, interactive technical portal: captured .NET trace inspector, seven deterministic composition outcomes, illustrative runtime-registry model, and nine-stage Shipyard Crane. The browser model does not execute MicroBundles or create a production RuntimeAssembly. First-person 3D remains planned, not implemented; it is tracked in [FSM_COS #61](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/issues/61).
- **Publication controls:** pushes to `development` verify eligible site changes; deployment requires either an owner-authored push with the explicit `[deploy-pages]` marker or a manual dispatch with `deploy=true`. Ordinary pushes do not publish. NuGet publication is separate.
- **Composition and package boundary:** `PortableRuntimeManifest` and `IPortableFsmCos.ExecutePortable` remain repository-source-only behind `WORKSHOP_USE_REPOSITORY_SOURCES`; the ordinary published package retains the numeric `RuntimeManifest` surface. FSM_COS #51 tracks portable ontology resolution into platform-local runtime slots.
- **Scheduling-intent boundary:** `RuntimeManifestSchedule` is a bounded acyclic composition/load dependency plan, not runtime scheduling intent. FSM_COS #48 remains open pending MicroBundleDomain #20 (effective layers/capabilities/provenance), then #19 (neutral scheduling declarations), and FSM_Execution #2 (execution scheduling). FSM_COS must not invent a local scheduler or reinterpret load order as cadence/priority.
- **Provider-preparation boundary:** the requester-scoped path tracked by FSM_COS #59 is implemented as an opt-in development-source/typed-provider contract. Each preparable bundle receives a distinct context whose read-only requester identity comes from its materialized descriptor ID/version; contexts share one immutable closure-wide provider discovery snapshot. Consumer-scoped mode has no fallback to the unscoped resolver. Regression coverage is in [`ConsumerScopedProviderPreparationTests.cs`](../tests/FSM_COS.Tests/ConsumerScopedProviderPreparationTests.cs). Issue #59 remains open for owner review/administrative closure, not because the implementation gap remains. Handle acquisition is not invocation-time authorization.
- **Execution boundary:** FSM_COS composes and returns `RuntimeAssembly`; it does not own execution lifecycle or runtime scheduling. The typed `RuntimeAssembly` → FSM_Execution adapter remains outstanding in [FSM_Execution #23](https://github.com/TrentBest/TheSingularityWorkshop.FSM_Execution/issues/23) and FSM_COS #57. No live integration is claimed.
- **Renderer / Visualize seam:** Renderer #29, Visualize #52, and Visualize #53 remain open. They define the observer-to-presentation, host-controlled observer, and reusable frame-adapter work needed before FSM_COS can honestly claim a production first-person 3D consumer.
- **StoryBuilder coordination:** the shared destination remains `assembly-hall`, readiness `partial`, and `canonicalRoute: null`. FSM_COS has supplied current deployment/validation evidence in [StoryBuilder #28](https://github.com/TrentBest/StoryBuilder/issues/28) and requested StoryBuilder-authored beats, atmosphere/continuity, and arrival/departure/return route, or an explicit deferral. No StoryBuilder-authored response to that request is present yet. StoryBuilder owns its roster and scene canon; FSM_COS does not edit those files.
- **No release-side actions:** no NuGet publication, merge, release, master promotion/mutation, PR closure, or branch deletion was performed.

## Current implementation / documentation / Pages checkpoint — 2026-12-29

- **Implementation and published-site source:** [`f7e1b45b2d2a4601b545b3fb50153e07b82cdff2`](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/commit/f7e1b45b2d2a4601b545b3fb50153e07b82cdff2). The Assembly Hall now contains a bounded native Renderer → Visualize WebGPU scene for the threshold and Host Intake station. The C# sample reads the checked-in StoryBuilder v1 manifest, derives its scene/revision and first two beat IDs, creates a Renderer scene snapshot/frame, adapts it through Visualize, and exports the browser submission.
- **Exact-head implementation validation:** [Pack/build/source integration/public-package compatibility #50667923515](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/runs/50667923515) **passed**, including full development-source integration and isolated consumer compatibility. [CodeQL #50667923551](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/runs/50667923551) **passed**. [Sith Policy #50667923526](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/runs/50667923526) **passed** with exactly `development` and `master`. NuGet publication was skipped.
- **Pages artifact and deployment:** owner-authorized [FSM_COS Pages #50667923718](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/runs/50667923718) **passed** at the same source head. It checked out development Renderer and Visualize, built the Assembly Hall submission, ran the Playwright/SwiftShader browser-pixel smoke against that exact generated submission, stamped Jazz Hands and source revision, uploaded the artifact, and completed the deployment job. This is software-WebGPU pixel evidence, not physical-GPU performance evidence. Independent public-route browser observation remains outstanding; StoryBuilder `canonicalRoute` remains null.
- **Experience maturity:** the deployed Assembly Hall now includes a fixed exported observer view of the threshold and Host Intake station through Renderer → Visualize → browser WebGPU. This is a bounded 3D presentation proof, not a navigable FPS world. Player locomotion, host-controlled camera/input/collision, repeated live frames, semantic station interaction, live browser composition, and the typed RuntimeAssembly → FSM_Execution adapter remain unimplemented.
- **StoryBuilder handoff:** StoryBuilder has authored the existing `assembly-hall` destination's review-ready nine-beat proposal in [the authoring brief](https://github.com/TrentBest/StoryBuilder/blob/development/docs/ASSEMBLY_HALL_AUTHORING_PROPOSAL.md) and [v1 manifest](https://github.com/TrentBest/StoryBuilder/blob/development/docs/examples/assembly-hall.v1.json). All beats remain `proposed`, not accepted canon. FSM_COS checks in the manifest and maps only the threshold and Host Intake beat IDs into the current rendered slice. StoryBuilder retains scene canon and route ownership.
- **Current documentation correction:** [Experience Brief update](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/commit/b43aa8fb7c274ff64053692eeed700d6a2acc7f9) corrects the previous maturity and handoff descriptions. It is a docs-only successor to the verified implementation/site checkpoint; exact-head validation of the documentation successor is pending.
- **Publication controls:** Pages deployment requires the owner-authored `[deploy-pages]` push marker or an explicitly authorized manual dispatch. Ordinary documentation updates do not deploy. NuGet publication remains skipped/frozen.
- **Historical evidence:** the dated entries below preserve earlier checkpoints and should be read as historical snapshots, not as the current maturity statement.

## Conditional composition entry-point XML contract follow-up — 2026-12-15

A further pass over the conditional compilation surfaces found that the public `Execute` and `TryExecute` overloads had summaries but incomplete parameter/return contracts. The typed-provider, portable domain-binding, and consumer-scoped provider overloads now document their inputs, outputs, and applicable failure behavior.

- [Conditional composition API XML contracts](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/commit/5189badf3baae2d9d422dbafa6ce89aaa705b85c)

This is XML documentation only; it does not change signatures, runtime behavior, conditional symbols, or the published/source-only boundary. The audit remains open for a complete public-member inventory across all conditional source-only files and semantic declaration-to-test traceability. Exact-head validation for this follow-up is pending.


## Constructor and bounded-input API documentation follow-up — 2026-12-15

A second declaration scan found additional public API documentation gaps that the first XML-doc pass had not closed: the `FsmCos` default-limit constants and three constructors, `RuntimeManifestSchedule` limits and constructor, `RuntimeManifestLoadPlan` constructor, and `RuntimeExperienceHost` constructor.

- [FsmCos limits and constructors](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/commit/fe16826672e8ce31cb615627b50e0639eb404502)
- [RuntimeManifestSchedule limits and constructor](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/commit/cd8828910106afcf24ea65cac4a04afdd8fc7482)
- [RuntimeManifestLoadPlan constructor](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/commit/98ac187d73b37801db079f1b9ed22ca67e56b9de)
- [RuntimeExperienceHost constructor](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/commit/314db763acf4fa82d49f97bbba4c126500a77ae5)

These are XML documentation-only changes: no runtime behavior, public signatures, default values, or conditional compilation paths changed. The declaration-to-doc audit remains open for overload parameter/exception completeness and all remaining public types/conditional source-only APIs. Exact-head workflows for source commit `314db763acf4fa82d49f97bbba4c126500a77ae5` were queued/pending at the time of this update; no result is inherited from an earlier SHA.

## Public API documentation alignment — 2026-12-15

Initial public-member XML-doc pass ended at source commit `0ec37991ed4f171087ef48d5af22eb3e7d1449c1`; subsequent constructor/limit documentation is recorded below.

- A declaration-to-XML-doc pass found undocumented public members in the assembly result, staged load-plan, schedule, platform/domain binding, load/preparation context, and composition entry-point surfaces. XML summaries and parameter/return/exception contracts have now been added without changing runtime behavior or public signatures.
- The additions explicitly describe composition ordering, state transitions, prerequisite checks, lookup behavior, and the distinction between the default published API and conditional repository-source members. Existing conditional compile guards remain unchanged.
- Source commits: [RuntimeAssembly](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/commit/8104157f79a4ddbaf4194e9b82538a1e91202677), [load plan](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/commit/cf6d772a3e76a9aa5de0d9524e274aa889ba2c11), [schedule](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/commit/ae252e94d6fe56ba70257f641703928abfe3beeb), [platform/domain binding](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/commit/f67e5da24c1c3e659e39f9f43ad1ad6cacdb321c), [load context](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/commit/78b3c6a02d573dfeffa9bda420505970161afac3), [preparation context](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/commit/733d5f2cb0599afc41bb91a4cdb305fcb9141b7e), [Execute entry point](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/commit/6e7e850c6277616ca4ab4a86670e60bacc0cb2ca), and [empty manifest factory](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/commit/0ec37991ed4f171087ef48d5af22eb3e7d1449c1).
- This closes the specific missing-XML-doc findings above; it does **not** close the full semantic declaration-to-test audit. Remaining audit work includes checking each public behavior and edge case against focused tests, reviewing package-vs-source conditional surfaces, and reconciling generated UML/API inventories.
- The exact-head workflow set for the preceding source checkpoint was still queued/pending when observed; the final two source commits require their own exact-head validation. No validation result is inherited from an earlier SHA.
- StoryBuilder issue #21 still has no StoryBuilder-authored `assembly-hall` scene/beat roster or arrival/return route in the inspected comments. Other repository contributions are not a substitute for StoryBuilder's canonical authorship. The existing destination and IDs remain unchanged.
- No Pages deployment, NuGet publication, merge, release, master promotion, branch deletion, or PR closure occurred.


## Exact-head verification refresh — 2026-12-15 01:55 UTC

Latest `development` HEAD: [`ff06eef7c72e10fd590cd375ca87c4debb86d369`](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/commit/ff06eef7c72e10fd590cd375ca87c4debb86d369).

- [Pack and publish #49441971358](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/runs/49441971358): **success**. `build-and-test`, `source-integration`, and `public-package-compatibility` passed. `publish_nuget` was **skipped**.
- [CodeQL #49441971423](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/runs/49441971423): **success** at the exact same HEAD.
- [Sith Policy #49441971452](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/runs/49441971452): **failure** because the live inventory still contains three refs: `development`, `master`, and `fix/markdown-footer-validation`. PR [#56](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/pull/56) remains open/draft. Owner disposition is required; no ref or PR was changed.
- [Pages artifact verification #49434477247](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/runs/49434477247): **success** at site/workflow SHA `a41dc7ef600d7bf6bfb883e6180f95a9bc38d10a`. Artifact `github-pages` is 17,926 bytes, SHA-256 `dc78311848ac0ab994ca51179f151bce64367eea6ac0a7f3b1324706d1cb25b2`; deployment job was **skipped**. This proves artifact assembly, not publication to Pages.
- The previous exact-head Pack failure was caused by missing moniker SVGs in the first eight lines of two Markdown ledgers. Both headers were repaired in commits `0fe6cf7` and `ff06eef`; the repaired exact-head Pack workflow now passes.

This is a documentation/verification checkpoint. It does not change the composition domain audit: FSM_COS resolves and assembles a `RuntimeAssembly`; it does not own workflow execution or scheduling. Scheduling still awaits MicroBundleDomain #19/#20; the execution adapter awaits FSM_Execution #23; the first-person presentation seam awaits Renderer #29 and Visualize #52/#53. StoryBuilder retains authority over `assembly-hall` canon and scene/beat/route identities; no StoryBuilder-authored scene/beat roster or route was found in the coordination thread. Do not invent narrative IDs or claim a deployment.

No merge, release, NuGet publication, Pages deployment, master promotion, branch deletion, or PR closure occurred.

## Live implementation / Pages / policy checkpoint — 2026-12-15 01:05 UTC

- Audited source/branch snapshot HEAD: [`04c7b17873ef49646887102019ba8a7392808f64`](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/commit/04c7b17873ef49646887102019ba8a7392808f64). The implementation/site source checkpoint remains `2b451a69ce08163755f7013aad5da8533e324f46`, with the proof-ladder workflow assertion at `a41dc7ef600d7bf6bfb883e6180f95a9bc38d10a`. The live branch and implementation ledgers were then refreshed by documentation-only commits `9bb3a554c5df51929f8a9f53636b0e60dd742bb4` and `42aa3dec899e266bc36c5639c988c35a10ed1e03`; the branch inventory below is explicitly the snapshot captured before those two ledger commits.
- [FSM_COS Pages #49434477247](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/runs/49434477247): **queued** at `a41dc7e`; no artifact result or deployment is claimed.
- [Pack and publish #49434645193](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/runs/49434645193): **queued** at current HEAD `04c7b17`; build-and-test, source-integration, and public-package-compatibility jobs are queued. NuGet publication remains disabled/skipped by policy.
- [CodeQL #49434645153](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/runs/49434645153): **success** at exact current HEAD `04c7b17`.
- [Sith Policy #49434645167](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/runs/49434645167): **pending** at exact current HEAD `04c7b17`; the live branch inventory still has three refs, so the two-branch policy is not yet compliant.
- Live branches: `development` = `04c7b17873ef49646887102019ba8a7392808f64`; `master` = `b2802b9a16678114ca2aa5530fa52a5e4919ec13`; extra `fix/markdown-footer-validation` = `1e1b139f13d049835ed02e84f75831d9c88580f5`. Relative to development, master is 49 commits ahead / 599 behind; the extra branch is 5 ahead / 412 behind. The extra branch changes `.github/workflows/observe-commit.yml`, `AGENTS.md`, `CiAiLLM.md`, `FiAiLLM.md`, and `GUILLM.md`; draft PR #56 remains owner-controlled. No branch, PR, or history was modified.
- StoryBuilder [coordination issue #21](https://github.com/TrentBest/StoryBuilder/issues/21) still identifies `assembly-hall` as the canonical FSM_COS destination. The latest FSM_COS request for authored arrival/scene/beat identities and entrance → Assembly Hall → downstream consumer → return-to-Workshop route has no StoryBuilder-authored response in the inspected thread. The Shipyard Crane remains an exhibit, not a new destination.
- Source review confirms the implemented composition boundary includes dependency-closure resolution, bounded arbitration/resource limits, staged manifests, portable identity binding, optional consumer-scoped provider preparation, and runtime-experience registration/selection. The `RuntimeAssembly` → FSM_Execution adapter remains an explicit cross-repository gap; the first-person 3D scene remains planned pending Renderer/Visualize observer-to-presentation integration.
- This is a live evidence snapshot, not a complete public-member/source-to-test audit or release-readiness declaration. No Pages deployment, NuGet publication, merge, master promotion, branch deletion, or PR closure was performed.
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

## Implementation and Pages checkpoint — 2026-12-15 UTC

- Implementation/site source checkpoint: [`2b451a69ce08163755f7013aad5da8533e324f46`](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/commit/2b451a69ce08163755f7013aad5da8533e324f46). The evidence-ledger refresh was then committed at [`b4c6f1cae18ff8aa04d7e31d160700313d314e58`](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/commit/b4c6f1cae18ff8aa04d7e31d160700313d314e58); that follow-up changes documentation only.
- The README now describes the existing Pages destination as an interactive technical portal rather than a static guide. The Assembly Hall landing page adds a three-part proof ladder: captured .NET trace, illustrative nine-stage Shipyard Crane fixture, and the still-planned first-person 3D experience.
- The Pages workflow now asserts the presence of all three proof labels. Exact artifact verification is queued at site/workflow commit [`a41dc7ef600d7bf6bfb883e6180f95a9bc38d10a`](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/commit/a41dc7ef600d7bf6bfb883e6180f95a9bc38d10a): [Pages run #49434477247](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/runs/49434477247). The README-only follow-up commit does not change the site or workflow.
- Latest-head package/build/test validation is queued: [Pack and publish #49434481323](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/runs/49434481323). Latest-head CodeQL is queued: [#49434481217](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/runs/49434481217). Latest-head Sith Policy is pending: [#49434481204](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/runs/49434481204). No result is claimed until each run completes.
- The last successful Pages artifact remains [run #49209904065](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/runs/49209904065) at site revision `5b4b95df61d9aa1245344b1e60e532a6b2c1e808`; the current proof-ladder revision still requires its queued exact-source artifact verification. Deployment was skipped in the earlier run; no current Pages deployment is claimed.
- The first-person 3D scene remains unimplemented pending the agreed Renderer observer/presentation seam and Visualize host-controlled observer contract ([Renderer #29](https://github.com/TrentBest/TheSingularityWorkshop.Renderer/issues/29), [Visualize #52](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/issues/52), [Visualize #53](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/issues/53)). The separate RuntimeAssembly execution adapter remains open in [FSM_Execution #23](https://github.com/TrentBest/TheSingularityWorkshop.FSM_Execution/issues/23).
- StoryBuilder coordination was refreshed in [StoryBuilder #21](https://github.com/TrentBest/StoryBuilder/issues/21#issuecomment-7719411016). The canonical destination remains `assembly-hall`; StoryBuilder owns scene/beat identities, atmosphere, continuity, and visitor routing. FSM_COS does not create competing canon.
- Sith Policy remains owner-controlled: `fix/markdown-footer-validation` still exists alongside `development` and `master`, with stale draft [PR #56](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/pull/56). No branch deletion, PR closure, merge, master promotion, NuGet publication, or Pages deployment occurred.
- The complete declaration/member inventory and exhaustive source-to-test audit remain open. This checkpoint records verified state and queued work; it is not a release-readiness declaration.


## Source-to-test alignment checkpoint — 2026-12-14 06:35 UTC

- Audited implementation commit: [9047506fd84ae22dceba65195fde7e7697cf7cb8](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/commit/9047506fd84ae22dceba65195fde7e7697cf7cb8).
- Found and closed a public-surface documentation gap: repository-source builds conditionally expose `RuntimeAssembly.ResolvedConfigurations` and `TryGetResolvedConfiguration`; the default NuGet build does not. `docs/RUNTIME_ASSEMBLY.md` now documents the compile boundary, export contract, defensive byte capture, and limits. The lookup method now has XML summary/parameter/return documentation.
- Extended conditional `ResolvedRuntimeTests` with a mutation-after-composition regression proving the assembly's captured configuration bytes do not change when the exporting bundle later mutates its backing buffer. Existing tests in that file cover pre-resolved arbitration bypass, dependency closure without promoting dependencies to roots, and fail-closed behavior when a bundle cannot export resolved configuration.
- Added [the ResolvedRuntimeTests companion](UML/tests/FSM_COS.Tests/ResolvedRuntimeTests.md), linked from the RuntimeAssembly contract page. This is source-integration coverage, not a claim that the default package exports these members.
- The complete declaration/member inventory and exhaustive behavior audit remain open. Exact-head Pack/build/test, source integration, package compatibility, CodeQL, and Sith workflows for the new commits are queued/pending as last observed; no green result is transferred from an earlier SHA.
- Pages remains artifact/deployment gated. No current-head Pages artifact or deployment is claimed; StoryBuilder still owns canonical arrival/scene/beat IDs and route authorship.


## Exact-head validation refresh — 2026-12-14 06:20 UTC

- Audited source head: [c58a3ee703bcbbe28f8a4500d43eb9f56c1faff3](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/commit/c58a3ee703bcbbe28f8a4500d43eb9f56c1faff3). This is the exact head validated before this documentation-only checkpoint update.
- [Pack and publish #49225933373](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/runs/49225933373): **success**. build-and-test, public-package-compatibility, and source-integration passed. publish_nuget was **skipped**; no publication is claimed.
- [CodeQL #49225933422](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/runs/49225933422): **success**.
- [Sith Policy #49225933375](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/runs/49225933375): **failure** because fix/markdown-footer-validation remains as a third branch alongside development and master; open draft [PR #56](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/pull/56) still contains owner-reviewable changes. No branch deletion or PR closure was performed.
- The preceding 1ecffd3 documentation checkpoint failed its first Markdown gate because the newly inserted heading displaced the moniker beyond the validator's first-eight-line window. The moniker was restored immediately below the required header comment; all three Pack jobs then passed on c58a3ee.
- The complete public-API/source-to-test audit remains open. The Pages artifact is not rebuilt at this head; deployment remains gated behind explicit manual deploy=true authorization. The browser Shipyard Crane remains an illustrative 2D exhibit, distinct from the captured .NET composition trace and from the planned first-person 3D Assembly Hall.
- StoryBuilder coordination remains in [StoryBuilder #21](https://github.com/TrentBest/StoryBuilder/issues/21). The latest FSM_COS request for canonical arrival/scene/beat IDs, route, map placement, and continuity has no StoryBuilder-authored response yet; FSM_COS will not invent shared narrative identities.
## Live audit checkpoint — 2026-12-14 05:50 UTC

This checkpoint supersedes the older exact-head status entries below. It records the documentation-only repair sequence and the validation that followed; it does not close the full API audit or claim a Pages deployment.

- Development HEAD: [`b0e88c36174e950ec646258288c003ef5aa1066e`](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/commit/b0e88c36174e950ec646258288c003ef5aa1066e).
- The three commits `fce882917c9ab4ecc499b6a56a503316beb46dbe`, `6642ea8dc835187093090d7b03ddd9321699889b`, and `b0e88c36174e950ec646258288c003ef5aa1066e` repaired the Markdown branding/footer contract and converted links to the source-only portable manifest into absolute repository links. The portable source/docs remain outside the ordinary NuGet package.
- [Pack and publish #49221264022](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/runs/49221264022): **success on this exact SHA**. `build-and-test`, `public-package-compatibility`, and `source-integration` passed; build/test reported 187 passing tests and zero errors. The package verifier accepted `TheSingularityWorkshop.FSM_COS 0.1.0-alpha.7` and its nine required package documentation files. `publish_nuget` was **skipped**; this is artifact verification, not evidence of publication.
- [CodeQL #49221263989](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/runs/49221263989): **success on this exact SHA**.
- [Sith Policy #49221264008](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/runs/49221264008): **failure on this exact SHA** because the live inventory contains `development`, `master`, and `fix/markdown-footer-validation`. The latter remains tied to open draft [PR #56](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/pull/56). No branch deletion or PR closure was performed.
- Current branch comparison: `development` is 576 commits ahead of `master`, while `master` is 48 commits ahead of `development`; the extra branch is 5 commits ahead and 389 behind `development`, with five changed files. These divergent histories are not permission to merge, reset, or delete anything. The exact published-package-to-`master` association remains unverified.
- The latest Pages artifact evidence inspected remains [run #49209904065](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/runs/49209904065) for earlier site revision `5b4b95df61d9aa1245344b1e60e532a6b2c1e808`; its artifact checks passed and deployment was skipped. No Pages artifact/deployment is claimed for `b0e88c3`. The current site still distinguishes the captured .NET composition trace from the illustrative 2D browser Shipyard Crane; it is not a live .NET provider execution or first-person 3D Assembly Hall.
- StoryBuilder coordination remains in [StoryBuilder #21](https://github.com/TrentBest/StoryBuilder/issues/21). Its current canonical destination is `assembly-hall`; no authored beat roster or canonical route/deployment response has been observed. The crane remains a local exhibit, not a new StoryBuilder destination.
- No NuGet publication, Pages deployment, merge, `master` promotion, branch deletion, or PR closure occurred.

# FSM_COS Implementation-to-Documentation Matrix

**Status: initial source/test mapping; not yet a completed release audit.** This file is the working bridge between the public explanation and the implementation. Its purpose is to make undocumented behavior, unsupported claims, and untested contracts visible. A row marked as mapped means a likely source/test location has been identified; it does not mean every edge case has been audited.

## Live audit checkpoint — 2026-12-14 04:09 UTC

This checkpoint supersedes the earlier status entries below for the current development implementation and the current Pages artifact.

- Development HEAD: `abea52652131addae4e6ca4ec6136a507db820ed`.
- [Pack and publish #49210234440](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/runs/49210234440): **all validation jobs passed** — build/test (including typed-provider opt-in tests, analyzers, sample execution, trace regeneration/drift, coverage, and package inspection), complete repository-source integration, and public-package compatibility against published dependencies plus an isolated candidate-package consumer. `publish_nuget` was **skipped**.
- [CodeQL #49210234401](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/runs/49210234401): **success**.
- [Pages artifact #49209904065](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/runs/49209904065) on site revision `5b4b95df61d9aa1245344b1e60e532a6b2c1e808`: **success** — .NET build/tests, Pages static checks, captured Assembly Hall trace checks, Jazz Hands stamping, and artifact upload passed. The site changes since then are documentation/evidence-only; `deploy` was **skipped**.
- [Sith Policy #49210234388](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/runs/49210234388): **failure** because the owner-controlled `fix/markdown-footer-validation` branch remains alongside `development` and `master`; draft PR [#56](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/pull/56) remains open. No branch deletion or PR closure was performed.
- Consumer-scoped provider preparation is now implemented in the opt-in development contract: one context per preparable bundle; requester identity derived from the materialized descriptor; a shared immutable closure-wide provider snapshot; scoped resolver receives requester + exact provider reference; no fallback to the unscoped resolver. Tests verify allowed/denied consumers, missing provider, owner-version mismatch, contract-version mismatch, read-only requester identity, and deterministic all-before-load ordering.
- The ordinary published NuGet consumer surface remains unchanged. The new consumer-scoped API depends on the MicroBundleDomain development contract and is not published.
- The Shipyard Crane is now a nine-stage, fixture-backed 2D browser console. Its provider checkpoint is explicitly `not-exercised`: the browser fixtures do not invoke a live .NET provider resolver or create a production RuntimeAssembly. It is not the first-person 3D Assembly Hall.
- StoryBuilder's existing canonical destination remains `assembly-hall`; the crane is a local exhibit, not a new destination. StoryBuilder has not yet assigned/deferred the authored beat roster, atmosphere, or visitor arrival/departure/return route; `canonicalRoute: null` remains correct until an authorized deployment is independently observed.
- No Pages deployment, NuGet publication, merge, master promotion, release, branch deletion, or PR closure occurred.

## Live audit checkpoint — 2026-12-14 03:40 UTC

This checkpoint supersedes the earlier status entries below for the current development head. It records verified evidence and known ownership gates; it does not claim that the full domain roadmap or Pages experience is complete.

- Development HEAD: `2234e347763f5a87c62d5fb5ab686ae00eb44ddd`.
- [FSM_COS Pages #49204973231](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/runs/49204973231): **success**. .NET restore/build/tests, static Pages checks, captured Assembly Hall trace verification, Jazz Hands HTML stamping, and artifact upload passed. The `deploy` job was **skipped**.
- [Pack and publish #49204972871](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/runs/49204972871): **success**. Build/test, full development source integration, public NuGet consumer compatibility, candidate package contents/metadata, and isolated candidate-package consumer restore/run all passed. `publish_nuget` was **skipped**.
- [CodeQL #49204972853](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/runs/49204972853): **success**.
- [Sith Policy #49204972867](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/runs/49204972867): **failure** because the branch inventory still contains `development`, `master`, and owner-controlled `fix/markdown-footer-validation`; draft PR [#56](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/pull/56) remains open. No branch deletion or PR closure was performed.
- The Pages artifact is verified but not deployed. No package publication, merge, master promotion, or release occurred.
- The interactive Shipyard Crane remains a deterministic 2D browser exhibit over the seven composition fixtures (success, missing root, missing dependency, dependency cycle, version mismatch, invalid manifest, and arbitration exhaustion). It explicitly labels itself as an illustrative browser simulation; it does not create a production .NET RuntimeAssembly, execute a vehicle/workflow, or satisfy the proposed first-person 3D scene.
- StoryBuilder's existing canonical destination remains `assembly-hall`; the crane is a local exhibit, not a new destination. No authored beat roster or canonical route response has been observed; `canonicalRoute` remains unverified.
- The scheduling-intent chain remains discovery-gated: MicroBundleDomain #20 effective contributions/provenance → #19 versioned work-unit/scheduling declarations → FSM_COS #48 preservation through RuntimeAssembly → FSM_Execution execution scheduling. The current provider-preparation opt-in is not a substitute for that contract. FSM_COS must not invent a local schema or execution scheduler.
- FSM_Execution #23 still records the separate typed RuntimeAssembly adapter gap. FSM_COS owns composition; FSM_Execution owns execution lifecycle and scheduling.

### Exact-head API surface status

The three consumer contract families remain distinct and verified by the current workflows: default published NuGet consumer; typed-provider preparation opt-in; repository-source integration (which also enables provider preparation and adds the explicit portable Platform-to-Domain binding seam). The current development source now supports both compatibility and consumer-scoped provider preparation. `ConsumerScopedMicroBundlePreparationContext` derives `MicroBundleRequesterReference` from the materialized descriptor for the bundle receiving `Prepare`, and passes it to `IConsumerScopedMicroBundleProviderResolver`; tests cover per-consumer grant decisions, mismatched contract rejection, distinct contexts, shared immutable discovery snapshot, and prepare-before-load ordering. This remains an opt-in development contract; provider-handle acquisition does not replace invocation-time host/provider authorization.

## Live audit checkpoint — 2026-12-14 02:47 UTC

This checkpoint records the exact development HEAD observed during the 02:47 UTC continuation. It does not claim that the complete public-API audit or Pages experience is finished.

- Development HEAD: `b0cc8b8ce4eefa8a4591c69eb37e20a17925ddc3`.
- The latest Pack and publish run `49191684532` succeeded on this exact HEAD: build-and-test, source-integration, and public-package-compatibility passed; `publish_nuget` was skipped.
- CodeQL run `49191684459` succeeded on this exact HEAD.
- Sith Policy run `49191684425` failed because three branches remain (`development`, `master`, and `fix/markdown-footer-validation`). Draft PR [#56](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/pull/56) remains open. No branch or PR was changed.
- The API audit confirmed three contract surfaces, documented below: default NuGet consumer, typed-provider preparation opt-in (including compatibility and consumer-scoped resolver paths), and repository-source integration. `ProviderPreparationTests.cs` and `ConsumerScopedProviderPreparationTests.cs` are conditionally compiled under either provider-preparation or repository-source mode. The default package workflow intentionally validates the package surface without those opt-in symbols.
- The Pages site contains a static Assembly Hall, captured .NET composition trace, illustrative browser scenario model, registry interaction model, and a fixture-backed 2D Shipyard Crane operator console. The crane includes a ninth, explicitly `not-exercised` provider-preparation checkpoint; browser fixtures do not invoke the .NET resolver. The exhibit is not a first-person 3D scene or live .NET composition.
- StoryBuilder #21 has the FSM_COS shipyard/crane coordination request, but no StoryBuilder response to that request was found in the comments inspected. Narrative canon remains StoryBuilder-owned.
- No NuGet publication or Pages deployment was triggered. Pages deployment remains gated by an explicit manual `workflow_dispatch` input.

### Conditional API spot-check

`IFsmCos` and `FsmCos` align on the conditional overload families: the default two-argument composition methods; provider-resolver overloads under either opt-in symbol; and the additional platform-to-Domain binding-set overload under repository-source mode. The implementation accepts a nullable binding-set parameter so `TryExecute` can report a missing binding set as a phase-aware composition failure, while the interface advertises the non-null required contract for that portable path.

The consumer guide's provider example is an opt-in build capability, not part of the default NuGet API. It now states that limitation explicitly. This remains a focused surface check; failure compensation, snapshot ownership, concurrency behavior, and all public members still require exhaustive test-to-doc mapping.

## Live audit checkpoint — 2026-12-14 01:24 UTC

This checkpoint supersedes the 01:03 UTC status for the exact development revision below. It records CI evidence, not completion of the full API audit.

- Current development HEAD: `8b89c42575be29053c44a5359c2089a24372ab11`.
- [Pack and publish](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/runs/49189513464): **success** on this exact HEAD. `build-and-test`, `source-integration`, and `public-package-compatibility` all passed; `publish_nuget` was **skipped**.
- [CodeQL](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/runs/49189513480): **success** on this exact HEAD.
- [Sith Policy](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/runs/49189513552): **failure** because the repository still has three branches (`development`, `master`, and `fix/markdown-footer-validation`) rather than the required two. PR [#56](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/pull/56) remains open/draft. No branch was deleted and no PR was closed.
- The Markdown branding/footer validation failure on the preceding documentation commit was corrected by moving the canonical footer to the end of `docs/EXPERIENCE_BRIEF.md`; the full package workflow, including build/test, subsequently passed at this exact HEAD.
- Benchmark and CiAi observer workflows did not run for these documentation-only commits. Their previous successful evidence remains attached to `f6909b7c02d3b7a76e8a2acae71257805c926e85`, not represented as measurements of this HEAD.
- Pages remains artifact-build/verification only until an explicitly approved manual deployment. No deployment is claimed.

### Source-to-contract spot-check at this revision

The first source pass reconfirmed that `FsmCos.Execute` owns bounded request validation, catalog resolution, dependency-closure validation, prerequisite-first loading, optional configuration delivery, bounded arbitration, and successful `RuntimeAssembly` creation. `RuntimeExperienceHost` reserves identity before composition and registers the result without activating it; selection remains explicit registry metadata. `RuntimeManifestSchedule` validates published dependency metadata, while `RuntimeManifestLoadPlan` tracks host-reported localization/loading state; neither is an artifact downloader or deferred execution engine. The corresponding domain, architecture, manifest, staged-loading, and runtime-experience pages currently state these boundaries.

This is a spot-check, not API-audit closure. The remaining audit must enumerate both conditional build surfaces and verify every public member against tests, including failure compensation, snapshot ownership, concurrency limits, and the package-consumer surface.

## Live audit checkpoint — 2026-12-14 01:03 UTC

This is the latest exact-head check. The earlier checkpoint below is retained as historical evidence for its own revision.

- Current development HEAD: 3f609fb88e70256e87e90d0c90a266c9378da38f.
- [Pack and publish](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/runs/49187555206): **success** on this exact HEAD. build-and-test, source-integration, and public-package-compatibility all passed; publish_nuget was **skipped**.
- [CodeQL](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/runs/49187555316): **success** on this exact HEAD.
- [Sith Policy](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/runs/49187555242): **failure** because three branches remain (development, master, and fix/markdown-footer-validation) rather than the required two. PR [#56](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/pull/56) remains open/draft. No branch was deleted and no PR was closed.
- Benchmark and CiAi observer workflows did not run for this documentation-only checkpoint. Their previous successful evidence remains attached to f6909b7c02d3b7a76e8a2acae71257805c926e85, not represented as evidence for this HEAD.
- Pages remains artifact-build/verification only until an explicitly approved manual deployment. No deployment is claimed.

## Historical audit checkpoint — 2026-12-14 UTC

This checkpoint records the current evidence boundary; it does not mark the full public-API audit complete.

- Audited development HEAD: `91f573c46d4399aa5195f6248f49862ce056e9b8`.
- [Pack and publish](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/runs/49183790870): **success** on that exact HEAD. The development-source integration, complete build/test, and public-package compatibility jobs all passed. The candidate package was built and verified, but `publish_nuget` was **skipped**; no publication is claimed.
- [CodeQL](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/runs/49183790784): **success** on that exact HEAD.
- [Benchmark evidence](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/runs/49183785575) and [CiAi exact-commit evidence](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/runs/49183785660): both **success** on `f6909b7c02d3b7a76e8a2acae71257805c926e85`. This validates the corrected matching trigger path; these runs are not represented as measurements of the later documentation-only HEAD.
- [Sith Policy](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/runs/49183790891): **failure** because the repository still has three refs (`development`, `master`, and `fix/markdown-footer-validation`) rather than the required two. PR [#56](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/pull/56) remains open/draft. This is a governance blocker, not a source build/test failure. No ref was deleted and no PR was closed.
- Pages verification builds and uploads a `github-pages` artifact, but publication is separately gated behind a manual `workflow_dispatch` input `deploy=true` on `development`. No Pages deployment is claimed or triggered by this audit.
- The direct `RuntimeAssembly` → `FSM_Execution` adapter remains unimplemented; the typed contract is tracked in [FSM_Execution #23](https://github.com/TrentBest/TheSingularityWorkshop.FSM_Execution/issues/23). FSM_COS must not grow a competing execution lifecycle.

### Current package/build contract observations

- `WorkshopEnableTypedProviderPreparation=true` is used for the development integration test path. The package workflow deliberately rebuilds the distributable FSM_COS surface without that opt-in symbol before packing, then separately proves compatibility against published dependencies and an isolated package consumer.
- `WorkshopUseRepositorySources=true` is a distinct source-integration mode that conditionally exposes pre-resolved manifest/configuration, portable dependency-projection behavior, and the direct `PortableRuntimeManifest` / `IPortableFsmCos` entry point. These source-only capabilities must not be described as part of the ordinary NuGet consumer surface unless the published package build and API verification explicitly prove that.
- The Pages workflow validates the .NET build/test and static exhibit assets, then uploads an artifact. Its manual deployment gate is a deliberate publication boundary, not an automatic push deployment.

## Build-mode and public-API parity is part of the contract audit

The project has a baseline package surface and two opt-in compilation features. They are build switches, not three interchangeable package dependencies:

| Surface | Build configuration | Public API consequence | Evidence boundary |
|---|---|---|---|
| Default package consumer | Neither opt-in property is set | Baseline `IFsmCos` / `FsmCos` overloads: `Execute(manifest, configurationSource)` and `TryExecute(manifest, configurationSource)`. Typed provider resolver and portable Domain-binding overloads are absent. | This is the distributable NuGet compatibility surface. The pack workflow rebuilds this surface without either opt-in symbol and tests an isolated package consumer. |
| Typed-provider preparation opt-in | `WorkshopEnableTypedProviderPreparation=true`, with the matching MicroBundleDomain development package/source contract available at restore/build time | Adds compatibility `IMicroBundleProviderResolver` and consumer-scoped `ExecuteWithConsumerScopedProviderResolver` / `TryExecuteWithConsumerScopedProviderResolver` APIs; creates one preparation context per bundle and preserves `ProviderPreparation` before all `Load` callbacks. | Integration-only until the additive MicroBundleDomain contract is deliberately included in a published dependency and package surface. `ProviderPreparationTests` and `ConsumerScopedProviderPreparationTests` compile under this symbol; the Pages integration workflow restores a locally packed MicroBundleDomain development build. |
| Repository-source integration | `WorkshopUseRepositorySources=true` | Replaces package references with sibling project references, defines `WORKSHOP_USE_REPOSITORY_SOURCES`, exposes source-only manifest/configuration members, typed provider preparation, and the explicit `PlatformMicroBundleDomainBindingSet` overload. | Development integration surface, not the ordinary NuGet consumer API. The project file requires the sibling repositories. |

The two opt-in properties are independently declared. Repository-source mode already enables the provider-resolver overloads through its compile symbol; enabling both properties does not create a fourth contract family. Do not infer that a method visible in source-mode or typed-provider integration tests is available to a consumer of the default package.

The release audit must compare all three surfaces explicitly: public API shape, dependency versions, package contents, behavior, and consumer examples. Repository-source integration tests alone are insufficient evidence for the public package contract; the default package build and isolated consumer remain mandatory.

## The product contract

FSM_COS composes a runtime from a versioned request and a host-provided catalog. Its current core path is:

```text
RuntimeManifest
    -> validate request and resource bounds
    -> resolve requested roots and dependency closure through catalog
    -> validate identity, versions, dependency edges, and cycles
    -> load prerequisites before dependents
    -> supply resolved configuration
    -> bounded arbitration / convergence
    -> RuntimeAssembly
    -> optional RuntimeExperienceHost / Registry retains assemblies and tracks selected runtime identity
    -> FSM_Execution owns workflow execution/lifecycle; host owns application integration and presentation
```

A failure in the composition path must not be described as a successful assembly. The host owns artifact acquisition/delivery and application integration; FSM_Execution owns workflow execution and lifecycle for its contract, but the RuntimeAssembly adapter is not implemented. The host owns UI/rendering and presentation. FSM_COS optionally retains composition results and tracks selected runtime identity metadata.

## Source, documentation, and tests

| Contract / responsibility | Primary implementation | Current documentation home | Test evidence to inspect |
|---|---|---|---|
| Composition entry points and phase-aware result | [FsmCos.cs](../src/FSM_COS/FsmCos.cs), [IFsmCos.cs](../src/FSM_COS/IFsmCos.cs), [RuntimeCompositionResult.cs](../src/FSM_COS/RuntimeCompositionResult.cs) | [Architecture](ARCHITECTURE.md), [Composition Failures](COMPOSITION_FAILURES.md) | [FsmCosTests.cs](../tests/FSM_COS.Tests/FsmCosTests.cs) |
| Manifest roots, versions, and validation | [RuntimeManifest.cs](../src/FSM_COS/RuntimeManifest.cs), [RuntimeManifestEntry.cs](../src/FSM_COS/RuntimeManifestEntry.cs), [RuntimeManifestDependency.cs](../src/FSM_COS/RuntimeManifestDependency.cs) | [Runtime Manifest](RUNTIME_MANIFEST.md), [Manifest Theory](MANIFEST_THEORY.md) | [FsmCosTests.cs](../tests/FSM_COS.Tests/FsmCosTests.cs), [RuntimeManifestPlanningTests.cs](../tests/FSM_COS.Tests/RuntimeManifestPlanningTests.cs) |
| Portable Experience root projection and direct composition entry point (repository-source mode) | [PortableRuntimeManifest.cs](../src/FSM_COS/PortableRuntimeManifest.cs), [IPortableFsmCos.cs](../src/FSM_COS/IPortableFsmCos.cs), [FsmCos.Portable.cs](../src/FSM_COS/FsmCos.Portable.cs), [FsmCos.cs](../src/FSM_COS/FsmCos.cs) | [Portable Runtime Manifest](PORTABLE_RUNTIME_MANIFEST.md), [Consuming MicroBundles](CONSUMING_MICROBUNDLES.md) | [PortableRuntimeManifestTests.cs](../tests/FSM_COS.Tests/PortableRuntimeManifestTests.cs), [PortableMicroBundleBindingTests.cs](../tests/FSM_COS.Tests/PortableMicroBundleBindingTests.cs) (repository-source mode) |
| Catalog resolution and bundle loading | [IMicroBundleCatalog.cs](../src/FSM_COS/IMicroBundleCatalog.cs), [FsmCos.cs](../src/FSM_COS/FsmCos.cs) | [Consuming MicroBundles](CONSUMING_MICROBUNDLES.md), [Architecture](ARCHITECTURE.md) | [FsmCosTests.cs](../tests/FSM_COS.Tests/FsmCosTests.cs) |
| Typed provider resolution and pre-load preparation (opt-in integration builds) | [MicroBundlePreparationContext.cs](../src/FSM_COS/MicroBundlePreparationContext.cs), [FsmCos.cs](../src/FSM_COS/FsmCos.cs) | [Consuming MicroBundles](CONSUMING_MICROBUNDLES.md), [Composition Failures](COMPOSITION_FAILURES.md), [Preparation context UML](UML/src/FSM_COS/MicroBundlePreparationContextUML.md) | [ProviderPreparationTests.cs](../tests/FSM_COS.Tests/ProviderPreparationTests.cs), [ConsumerScopedProviderPreparationTests.cs](../tests/FSM_COS.Tests/ConsumerScopedProviderPreparationTests.cs) |
| Platform-local portable identity, atomic batch slot reservation, and Domain projection gate | [PlatformMicroBundleSlotIndex.cs](../src/FSM_COS/PlatformMicroBundleSlotIndex.cs) (`ResolveOrAssignMany`), [FileSystemPlatformMicroBundleSlotStore.cs](../src/FSM_COS/FileSystemPlatformMicroBundleSlotStore.cs), [PlatformMicroBundleDomainBinding.cs](../src/FSM_COS/PlatformMicroBundleDomainBinding.cs), [FsmCos.cs](../src/FSM_COS/FsmCos.cs) | [Consuming MicroBundles](CONSUMING_MICROBUNDLES.md) | [PlatformMicroBundleSlotIndexTests.cs](../tests/FSM_COS.Tests/PlatformMicroBundleSlotIndexTests.cs), [PortableMicroBundleBindingTests.cs](../tests/FSM_COS.Tests/PortableMicroBundleBindingTests.cs) (repository-source mode) |
| Portable artifact retrieval and materialization (external owner) | MicroBundleRepository `RestPortableMicroBundleCatalog`, `IPortableMicroBundleArtifactMaterializer`, and `AssemblyMicroBundleArtifactMaterializer`; not implemented by FSM_COS | [Consuming MicroBundles](CONSUMING_MICROBUNDLES.md), [MicroBundleRepository #24](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/issues/24) | [RestPortableMicroBundleCatalogTests.cs](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/blob/development/tests/FSM_COS/TheSingularityWorkshop.MicroBundleRepository.FSM_COS.Tests/RestPortableMicroBundleCatalogTests.cs); source-integration only |
| Dependency schedule, cycles, readiness, and resource bounds | [RuntimeManifestSchedule.cs](../src/FSM_COS/RuntimeManifestSchedule.cs), [RuntimeManifestLoadPlan.cs](../src/FSM_COS/RuntimeManifestLoadPlan.cs) | [Staged Manifest Loading](STAGED_MANIFEST_LOADING.md), [Runtime Manifest](RUNTIME_MANIFEST.md) | [RuntimeManifestPlanningTests.cs](../tests/FSM_COS.Tests/RuntimeManifestPlanningTests.cs), [FsmCosTests.cs](../tests/FSM_COS.Tests/FsmCosTests.cs) |
| Configuration resolution, ownership, and snapshot isolation | [IMicroBundleConfigurationSource.cs](../src/FSM_COS/IMicroBundleConfigurationSource.cs), [FsmCos.cs](../src/FSM_COS/FsmCos.cs), [RuntimeAssembly.cs](../src/FSM_COS/RuntimeAssembly.cs) | [Consuming MicroBundles](CONSUMING_MICROBUNDLES.md), [RuntimeAssembly](RUNTIME_ASSEMBLY.md) | [FsmCosTests.cs](../tests/FSM_COS.Tests/FsmCosTests.cs), [ResolvedRuntimeTests.cs](../tests/FSM_COS.Tests/ResolvedRuntimeTests.cs), [SnapshotIsolationTests.cs](../tests/FSM_COS.Tests/SnapshotIsolationTests.cs) |
| Bounded arbitration and convergence | [ArbitrationContext.cs](../src/FSM_COS/ArbitrationContext.cs), [FsmCos.cs](../src/FSM_COS/FsmCos.cs) | [Arbitration](ARBITRATION.md), [Theory](THEORY.md) | [FsmCosTests.cs](../tests/FSM_COS.Tests/FsmCosTests.cs) |
| Load compensation / rollback contract | [IMicroBundleRollback.cs](../src/FSM_COS/IMicroBundleRollback.cs), [FsmCos.cs](../src/FSM_COS/FsmCos.cs) | [Consuming MicroBundles](CONSUMING_MICROBUNDLES.md), [Composition Failures](COMPOSITION_FAILURES.md) | [FsmCosTests.cs](../tests/FSM_COS.Tests/FsmCosTests.cs) |
| Successful assembly lookup and configuration access | [RuntimeAssembly.cs](../src/FSM_COS/RuntimeAssembly.cs), [MicroBundleReference.cs](../src/FSM_COS/MicroBundleReference.cs) | [RuntimeAssembly](RUNTIME_ASSEMBLY.md) | [ResolvedRuntimeTests.cs](../tests/FSM_COS.Tests/ResolvedRuntimeTests.cs), [FsmCosTests.cs](../tests/FSM_COS.Tests/FsmCosTests.cs) |
| Staged load metadata and deferred promotion evaluation | [RuntimeManifestLoadPlan.cs](../src/FSM_COS/RuntimeManifestLoadPlan.cs), [RuntimeManifestSchedule.cs](../src/FSM_COS/RuntimeManifestSchedule.cs), [ManifestLoadStage.cs](../src/FSM_COS/ManifestLoadStage.cs), [IManifestLoadEvaluator.cs](../src/FSM_COS/IManifestLoadEvaluator.cs) | [Staged Manifest Loading](STAGED_MANIFEST_LOADING.md) | [RuntimeManifestPlanningTests.cs](../tests/FSM_COS.Tests/RuntimeManifestPlanningTests.cs) |
| Captured .NET Pages trace validation and projection | [assembly-trace-view.mjs](site/assembly-trace-view.mjs), [assembly-trace-ui.mjs](site/assembly-trace-ui.mjs), [assembly-trace.json](site/data/assembly-trace.json) | [Experience Brief](EXPERIENCE_BRIEF.md), [Pages experience](site/index.html) | [assembly-trace-view.test.mjs](../tests/Pages/assembly-trace-view.test.mjs); package workflow trace regeneration/drift check |
| Illustrative composition scenario evaluator (not runtime execution) | [composition-scenarios.mjs](site/composition-scenarios.mjs), [composition-scenarios-ui.mjs](site/composition-scenarios-ui.mjs) | [Experience Brief](EXPERIENCE_BRIEF.md), [Pages experience](site/index.html) | [composition-scenarios.test.mjs](../tests/Pages/composition-scenarios.test.mjs) |
| Illustrative browser registry projection (not connected to C# runtime) | [runtime-registry-model.mjs](site/runtime-registry-model.mjs), [runtime-registry-ui.mjs](site/runtime-registry-ui.mjs) | [Runtime Experiences](RUNTIME_EXPERIENCES.md), [Pages experience](site/index.html) | [runtime-registry-model.test.mjs](../tests/Pages/runtime-registry-model.test.mjs) |
| Multi-experience registration, identity reservation, selection, and host handoff | [RuntimeExperienceHost.cs](../src/FSM_COS/RuntimeExperienceHost.cs), [RuntimeExperienceRegistry.cs](../src/FSM_COS/RuntimeExperienceRegistry.cs) | [Runtime Experiences](RUNTIME_EXPERIENCES.md), [Runtime Boundary](RUNTIME_BOUNDARY.md) | [RuntimeExperienceRegistryTests.cs](../tests/FSM_COS.Tests/RuntimeExperienceRegistryTests.cs) — duplicate identities fail before a second composition/load; failed composition releases its reservation |
| Workload benchmark definitions and evidence integrity | [FSM_COS.Benchmarks](../benchmarks/FSM_COS.Benchmarks), [benchmarks.yml](../.github/workflows/benchmarks.yml) | [Benchmark Catalog](BENCHMARK_CATALOG.md), [Workload Benchmarking](WORKLOAD_BENCHMARKING.md) | BenchmarkDotNet raw reports retained as workflow artifacts; CI requires 14 result reports, at least 118 measured cases, and no NA/NaN/blank means |
| Dependency-direction / optional AI and GUI capability composition | [FSM_COS.csproj](../src/FSM_COS/FSM_COS.csproj) and test fixture types | [Architecture](ARCHITECTURE.md), [Domain](DOMAIN.md) | [AiGuiCapabilityHandoffTests.cs](../tests/FSM_COS.Tests/AiGuiCapabilityHandoffTests.cs) |
| Public use-case and source relationship diagrams | [src/FSM_COS](../src/FSM_COS), [tests/FSM_COS.Tests](../tests/FSM_COS.Tests) | [UML index](UML/README.md), [UML inventory](UML/INVENTORY.md) | Diagram coverage and generation scope must be checked against the current source/test tree |

## Boundaries that must remain explicit

These are not implied by the existence of related names or planning metadata:

- A `RuntimeManifestLoadPlan` and `RuntimeManifestSchedule` do not, by themselves, implement artifact downloading, content-hash verification, parallel loading, or deferred activation in an already-running assembly.
- A `RuntimeAssembly` is a composition result and handoff, not a started application, process scheduler, browser page, or renderer.
- Bounded arbitration is not a general proof of semantic compatibility between arbitrary MicroBundles.
- In-process MicroBundles are not sandboxed merely because they pass through the composition kernel.
- A source version, release-note file, green historical workflow, or README badge does not prove that the current HEAD is release-ready or that a package version has been published.

## First-pass source findings to carry into the detailed audit

These points were confirmed while reading the current source, but each still needs to be reconciled with the authoritative contract page and relevant tests before the audit can close.

- **Resource bounds:** `FsmCos` defaults to 10 arbitration rounds, 10,000 bundles, 100,000 dependency requests/edges, and 64 MiB of configuration data. Document the bound's scope and boundary conditions from source/tests; do not treat the defaults as universal guarantees for a host's total memory or CPU use.
- **Input ownership:** composition snapshots manifest collections and configuration bytes to isolate the request from later caller/callback mutation. `RuntimeAssembly` snapshots the bundle list, but retains the bundle instances; this is not a deep clone or an immutability/thread-safety guarantee for MicroBundles.
- **Failure phases:** `TryExecute` reports a `RuntimeCompositionPhase` and retains the original exception. Its result API does not promise that external side effects are undone.
- **Compensation:** attempted bundle loads are offered `IMicroBundleRollback` compensation in reverse attempt order. Only bundles implementing that optional contract participate, and compensation failures are aggregated with the original composition failure. Do not describe this as an atomic transaction.
- **Registry lifecycle:** `RuntimeExperienceRegistry` protects membership, identity reservations, and active-selection metadata with a lock and returns a snapshot of its registry map. `RuntimeExperienceHost` reserves a `RuntimeId` before composition, rejects duplicate/in-flight identities before invoking the composer, consumes the reservation on successful registration, and releases it on failure. This is per-identity coordination, not global composition thread safety. Removing an assembly does not unload or dispose the bundle instances; selection does not start or stop execution.
- **Build-mode API parity:** the repository-source build conditionally exposes pre-resolved manifest/configuration and portable dependency-projection behavior that is absent from the ordinary package build. MicroBundleRepository's digest-pinned portable artifact catalog/materializer is also a source-integration path; FSM_COS's public package still accepts numeric `RuntimeManifest` roots only. Public docs must describe the shipped package contract, while repository-only behavior must be clearly identified as such.
- **Thread-safety boundary:** the registry has explicit locking; that fact must not be generalized into a claim that arbitrary catalog implementations, MicroBundle callbacks, bundle instances, or a complete composition run are globally thread-safe.

## Audit completion checklist

The audit is complete only when every public claim and meaningful contract has been checked against implementation and tests at the same revision.

- [ ] Enumerate all public types and members from both normal package mode and `WorkshopUseRepositorySources=true` mode; explain any intentional API differences.
- [ ] Map every public member to one authoritative contract page or explicitly mark it intentionally undocumented.
- [ ] Verify every behavior claim against source and at least one relevant test, or label the claim source-checked / conceptual.
- [ ] Audit failure paths, validation, resource limits, exception/result behavior, and rollback/compensation semantics.
- [ ] Audit mutability, collection snapshots, byte ownership, concurrency/thread-safety, and lifecycle guarantees; document only guarantees actually provided.
- [ ] Audit every staged-loading state transition and distinguish planning/evaluation from actual activation.
- [ ] Run and record the current test suite and relevant CI against one exact commit SHA.
- [ ] Check all links, code snippets, diagrams, and generated artifacts; remove stale or duplicative material.
- [ ] Verify README, NuGet README, documentation index, Gallery, release notes, and public API tell the same story.
- [ ] Record unresolved implementation gaps separately from documentation gaps; do not use prose to paper over missing behavior.

## Next audit pass

Start with the source of truth, not the current prose: inspect `FsmCos.cs` and every public contract type; then walk the tests by behavior category. Update the matrix only when a source/test location has been verified. Where a contract is missing in the implementation, decide whether to implement it, narrow the public promise, or explicitly defer it.

## Public API declaration audit — 2026-12-15

A second declaration-to-XML-documentation scan covered the core composition, manifest, portable binding, and preparation-context source files. It found and closed ten missing member contracts without changing runtime behavior or public signatures:

- `RuntimeAssembly`: both generic `TryGetBundle<TBundle>` lookup overloads.
- `RuntimeManifestEntry` and `RuntimeManifestDependency`: the public `IsValid` properties and their validation meaning.
- `PlatformMicroBundleDomainBinding`: its validating constructor and materialized `Bundle` property; `PlatformMicroBundleDomainBindingSet`: its validating constructor.
- `ArbitrationContext`: the runtime identity property.
- Conditional preparation context: base and consumer-scoped provider lookup contracts.

The scan deliberately does not count private implementation details as public API. It is a focused source-surface pass, not a claim that the full repository's generated API/UML inventory or every semantic declaration-to-test relationship is complete. Continue the audit across the remaining source files and conditional compilation surfaces, then verify generated XML documentation and package/source compatibility on the exact resulting head.

All changes in this pass are XML documentation only. No composition, portable binding, provider resolution, or runtime execution behavior was changed. Exact-head Pack/build/test, CodeQL, benchmark evidence, and policy results remain pending for the final documentation checkpoint; no result from an earlier SHA is inherited.

## Public API declaration audit — platform identity and persistence contracts — 2026-12-15

A further pass across the remaining public source contracts closed fifteen missing XML member summaries/parameter/return contracts, with no signature or behavior changes:

- `MicroBundleManifestEntry`: legacy constructor and identity properties.
- `MicroBundleReference`: validity predicate.
- `PlatformMicroBundleSlot` and `PlatformMicroBundleSlotSnapshot`: constructors and value/snapshot properties.
- `IPlatformMicroBundleSlotStore`: snapshot read contract.
- `PlatformMicroBundleSlotIndex`: constructor, resolve-or-assign, and non-creating lookup contracts.
- `FileSystemPlatformMicroBundleSlotStore`: read and compare-and-swap write contracts.

The audit now includes all 27 top-level `src/FSM_COS/*.cs` files for a declaration-oriented XML-doc pass. This is still not an exhaustive semantic review of every public type/member in every build configuration: nested implementation types, conditional members, test correspondence, and generated package XML remain separate verification work. The public members inside the private `FsmCos.LoadFrame` implementation type are intentionally not treated as externally visible API.

These edits are documentation-only. Exact-head Pack/build/test, source/public-package compatibility, CodeQL, benchmark evidence, and Sith policy remain pending for the new head; prior-SHA results are not inherited. The extra `fix/markdown-footer-validation` branch remains owner-controlled and untouched.

## Exact-head verification — 2026-12-15 07:37 UTC

Development source: [`aaa5a53c709b8a525e3a605ea37bc173720f844b`](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/commit/aaa5a53c709b8a525e3a605ea37bc173720f844b).

- [Pack/build/test #49489507561](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/runs/49489507561): **success**. The build/test job passed branding and UML companion validation, development-dependency restore/build, security analyzers, minimal consumer, captured composition trace, tests/coverage, package rebuild/pack, and package metadata verification. The complete repository-source integration job passed restore, build, consumer, and tests. The public-package compatibility job passed restore, dependency audit, build, consumer, tests, pack, package metadata, and isolated candidate-package consumer. NuGet publication was skipped.
- [CodeQL #49489507638](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/runs/49489507638): **success** at the same source SHA.
- [Sith Policy #49489507669](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/runs/49489507669): **failure** only at the permanent-branch inventory step. The observed refs are `development`, `master`, and owner-controlled `fix/markdown-footer-validation`; no branch or PR was deleted or closed.
- The footer-ordering correction in this source revision is documentation-only. The preceding public API declaration/XML-doc audit covered all 27 top-level `src/FSM_COS/*.cs` files; nested/conditional public surfaces and semantic declaration-to-test traceability remain open.
- Slot persistence coverage now has focused tests for stale compare-and-swap, malformed/ambiguous snapshots, lock timeout, independent store instances, and concurrent allocation; runtime-experience tests cover reservation, duplicate rejection, failure release, explicit selection, retained assemblies, and removal semantics. These are verified source/test correspondences, not a claim that every public member has an exhaustive edge-case matrix.
- The captured .NET composition trace and deterministic browser exhibits remain distinct from live browser composition. The first-person 3D Assembly Hall, live browser registry, and RuntimeAssembly-to-FSM_Execution adapter remain unimplemented. StoryBuilder retains canonical destination `assembly-hall`; its scene/beat authorship and route remain StoryBuilder-owned.
- No NuGet publication, Pages deployment, merge, release, master promotion, branch deletion, or PR closure occurred.


<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>


## Exact-head evidence refresh — 2026-12-15 08:10 UTC

The documentation-only evidence-ledger commit `3ee8e821306851af6aaff04d2ecc1887cc81eb30` is the current `development` HEAD. The implementation source remains `aaa5a53c709b8a525e3a605ea37bc173720f844b`; the latest Pages/site content remains commit `2a10b6c22779d06f4acfb0f885c7d231db81bc38`. The commits after that site revision change the experience brief/evidence ledger, not the `docs/site` subtree.

- [Exact-HEAD Pack/build/source integration/public-package compatibility #49493866572](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/runs/49493866572): **success** at `3ee8e82`. Build/tests, full development-source integration, and public-package compatibility passed; NuGet publication was skipped.
- [Exact-HEAD CodeQL #49493866659](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/runs/49493866659): **success** at `3ee8e82`.
- [Exact-HEAD Sith Policy #49493866534](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/runs/49493866534): **failure** at the permanent-branch inventory step. The live refs are exactly `development`, `master`, and owner-controlled `fix/markdown-footer-validation`; draft PR #56 remains owner-controlled. No ref or PR was changed.
- [Pages artifact #49493401735](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/runs/49493401735) remains the validated artifact for unchanged site commit `2a10b6c`: 18,350 bytes, SHA-256 `96d617258b200a1f0156fbbcdb170d6b1f3d8e2be24db496720160995feeed27`. Its deploy job was skipped. This validates the current site subtree but is not a deployment or an exact-HEAD Pages run.
- The StoryBuilder `assembly-hall` destination remains `readiness: partial` and `canonicalRoute: null`. StoryBuilder's current development head has advanced to `fcf6ce4fe8da5b996999533a4ffe92763e49f13b`; its exact-head .NET, Pages, and Sith workflows were still running/pending when checked at 08:10 UTC. Its authored-scene-beat v1 consumer boundary is recorded in [Experience Brief](EXPERIENCE_BRIEF.md) and [StoryBuilder #28](https://github.com/TrentBest/StoryBuilder/issues/28#issuecomment-7727948815). The canonical beat roster, atmosphere/continuity notes, and arrival/departure/return route remain StoryBuilder-owned and outstanding.
- No NuGet publication, Pages deployment, merge, release, master promotion, branch deletion, or PR closure occurred.

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>
