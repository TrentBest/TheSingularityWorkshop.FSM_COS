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

## Explicit maturity boundary

This first slice is a fixed exported observer view of the threshold and one nearby station. It is not yet an FPS locomotion host, live repeated-frame stream, semantic station interaction loop, or typed `RuntimeAssembly` → FSM_Execution adapter. It does not claim that a MicroBundle executes in the browser. Keep those capabilities in their owning host/provider integration work.
