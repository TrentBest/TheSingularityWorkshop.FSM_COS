<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# FSM_COS Pages publication and evidence

## Publication boundary

The Pages workflow is deliberately split into artifact verification and publication.

- Pushes to `development` that touch `docs/site/**` or `.github/workflows/pages.yml` run verification.
- Pull requests run verification only.
- A push publishes only when all of the following are true: the ref is `development`, the actor is the repository owner account `TrentBest`, and the commit message contains the explicit `[deploy-pages]` marker.
- A manual `workflow_dispatch` publishes only when its required `deploy` input is explicitly set to `true`.
- Ordinary development pushes verify and upload the artifact but do not publish. NuGet publication is a separate workflow and authorization boundary.

The deploy job calls the pinned reusable deployment workflow in CiAi. The workflow file is [.github/workflows/pages.yml](../.github/workflows/pages.yml).

## What verification proves

The Pages verification job checks the .NET 10 source build and FSM_COS tests against the checked-out MicroBundleDomain development dependency. It then checks the static entry point, syntax and Node tests for the captured Assembly Hall trace, runtime registry projection, deterministic composition scenarios, and Shipyard Crane model.

Before upload, it stamps every published HTML page with:

- the Workshop Jazz Hands link/signature, respecting reduced-motion preferences; and
- a visible source-provenance marker containing the source branch and short commit SHA, with the full SHA available in the marker's title and accessible label.

These checks prove the generated artifact and its stated source revision. They do not prove that the site is a first-person 3D environment, that the browser executes MicroBundles, that a production RuntimeAssembly is created in the browser, or that FSM_Execution consumes it.

## Latest verified publication

- Source: [`8d2196d472e7a79a8536293f001f22b29eb43bc2`](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/commit/8d2196d472e7a79a8536293f001f22b29eb43bc2)
- Workflow: [FSM_COS Pages run #43](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/actions/runs/50206044338)
- Artifact verification: **success** — .NET build/test, static-site checks, browser-module tests, Jazz Hands stamp, source-revision stamp, and artifact upload all passed.
- Deployment job: **success** — the authorized reusable Pages deployment completed.
- Canonical destination: [FSM_COS Assembly Hall](https://trentbest.github.io/TheSingularityWorkshop.FSM_COS/), StoryBuilder destination ID `assembly-hall`.

This is a confirmed successful GitHub Pages deployment job. Independent browser verification of the public route remains a separate acceptance check; keep StoryBuilder's canonical route/readiness metadata conservative until that check and StoryBuilder's authored scene/beat handoff are complete.

## Current governance snapshot

At the verified source checkpoint, the branch inventory is exactly `development` and `master`. Exact-head CodeQL and Sith Policy checks also passed. The NuGet workflow completed with publication skipped. No package publication, merge, release, or mutation of `master` is implied by the Pages deployment.

## Experience status

The published destination is the existing static, interactive technical portal: a captured .NET trace inspector, seven deterministic composition/failure fixtures, an illustrative runtime-registry model, and a nine-stage Shipyard Crane operator console. The browser scenario model does not execute MicroBundles or create a production RuntimeAssembly.

The first-person 3D Assembly Hall remains planned work tracked in [FSM_COS #61](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/issues/61). StoryBuilder coordinates the shared visitor journey and authored scene beats for the existing `assembly-hall` destination; FSM_COS retains ownership of composition semantics, implementation, and technical evidence. See [StoryBuilder #28](https://github.com/TrentBest/StoryBuilder/issues/28) and the [Experience Brief](EXPERIENCE_BRIEF.md).

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>
