<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop — animated workshop moniker" width="720" /></a></p>

# Assembly Hall browser frame proof

This sample builds the first bounded Assembly Hall scene slice: the StoryBuilder-authored threshold and Host Intake station. At build time, the C# proof reads the checked-in StoryBuilder JSON and takes its scene/revision/beat identities from that file; it does not maintain a parallel set of narrative IDs.

## Ownership and data path

1. The checked-in StoryBuilder v1 manifest supplies the exact scene, revision, and proposed beat identities. Its status remains `readyForReview`; its beats remain `proposed`.
2. FSM_COS owns this consumer's scene fixture and stable semantic entity/part identities.
3. Renderer owns the source snapshot/frame contracts, observer view, and Event Horizon selection used to choose the representation for each entity.
4. Visualize owns the Renderer adapter, browser-submission exporter, decoder, WebGPU backend, and GPU resource execution.
5. The Pages host owns its WebGPU device, canvas sizing, resize observer, device-loss response, and page lifecycle.

The sample emits `visualize.browser-submission.v1` plus a proof manifest. It does not embed a renderer or copy Visualize's browser backend into FSM_COS. The Pages workflow stages the provider-owned browser modules from the Visualize `development` checkout.

## Build

The Workshop sibling repositories must be checked out side-by-side at the workspace root:

- `TheSingularityWorkshop.Renderer`
- `TheSingularityWorkshop.Visualize`
- `FSM_API`
- `TheSingularityWorkshop.ProtocolAi`
- `TheSingularityWorkshop.MicroBundleDomain`

Then run:

```sh
dotnet build samples/AssemblyHallBrowserProof/AssemblyHallBrowserProof.csproj --configuration Release -p:BuildInParallel=false
dotnet run --no-build --project samples/AssemblyHallBrowserProof/AssemblyHallBrowserProof.csproj --configuration Release -- artifacts/assembly-hall.browser-submission.json
```

The output is a CPU-side, validated frame envelope. Browser pixels are proven separately by the Pages Playwright/SwiftShader smoke, which consumes the exact generated envelope through Visualize's WebGPU backend.

## Host and observer follow-on

The strongest existing first-person observer reference is Visualize's [Starbase 01 WebGPU runner](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/tree/development/samples/Starbase01/WebGpuRunner). It accepts a host-supplied pose, projection, and viewport and demonstrates a bounded camera walkabout. Its own documentation explicitly excludes Physics locomotion/collision and a live Renderer-selected frame; it is a provider sample, not a reusable cross-host controller.

FSM_UserIO's [first-person consumer issue #15](https://github.com/TrentBest/FSM_UserIO/issues/15) now records a host-owned input-lease lifecycle fixture for key-up, touch cancellation, focus loss, stale-lease rejection, and no movement after source release. Browser/device acquisition, camera/player state, and collision remain host responsibilities. [Bunnies #8](https://github.com/TrentBest/SingularityBunnies/issues/8) tracks the native Renderer + Visualize migration and explicitly rejects its legacy Three.js exhibit as production architecture.

## Explicit maturity boundary

This first slice is a fixed exported observer view of the threshold and one nearby station. It is not yet an FPS locomotion host, live repeated-frame stream, semantic station interaction loop, or typed `RuntimeAssembly` → FSM_Execution adapter. It does not claim that a MicroBundle executes in the browser. The next Assembly Hall increment depends on the reusable host-controlled observer/input lifecycle and Visualize's provider-owned repeated-frame handoff; FSM_COS will consume those contracts rather than fork camera control or a browser renderer.

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>
