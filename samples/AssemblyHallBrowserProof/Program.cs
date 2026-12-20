using System.Numerics;
using System.Text.Json;
using TheSingularityWorkshop.Renderer;
using TheSingularityWorkshop.Renderer.VisualizeAdapter;
using TheSingularityWorkshop.Visualize;
using TheSingularityWorkshop.Visualize.GPU;

const string sourceId = "FSM_COS.AssemblyHall.SceneFixture";
const long sourceRevision = 1;
var storyBuilderManifestPath = Path.GetFullPath("docs/site/data/assembly-hall.storybuilder.v1.json");
using var storyBuilderDocument = JsonDocument.Parse(await File.ReadAllTextAsync(storyBuilderManifestPath));
var storyBuilderManifest = storyBuilderDocument.RootElement;
if (storyBuilderManifest.GetProperty("schema").GetString() != "storybuilder.authored-scene-beat.v1" ||
    storyBuilderManifest.GetProperty("status").GetString() != "readyForReview")
{
    throw new InvalidOperationException("The checked-in StoryBuilder Assembly Hall manifest is not the expected review-ready v1 scene.");
}
var storyBeats = storyBuilderManifest.GetProperty("beats");
if (storyBeats.GetArrayLength() != 9 ||
    storyBeats[0].GetProperty("status").GetString() != "proposed" ||
    storyBeats[1].GetProperty("status").GetString() != "proposed")
{
    throw new InvalidOperationException("The StoryBuilder Assembly Hall beat identities or review states changed unexpectedly.");
}
var sceneId = storyBuilderManifest.GetProperty("sceneId").GetString()
    ?? throw new InvalidOperationException("StoryBuilder sceneId is missing.");
var sceneRevisionId = storyBuilderManifest.GetProperty("sceneRevisionId").GetString()
    ?? throw new InvalidOperationException("StoryBuilder sceneRevisionId is missing.");
var thresholdBeatId = storyBeats[0].GetProperty("id").GetString()
    ?? throw new InvalidOperationException("StoryBuilder threshold beat ID is missing.");
var intakeBeatId = storyBeats[1].GetProperty("id").GetString()
    ?? throw new InvalidOperationException("StoryBuilder intake beat ID is missing.");

var outputPath = Path.GetFullPath(args.Length > 0 ? args[0] : "artifacts/assembly-hall.browser-submission.json");
var outputDirectory = Path.GetDirectoryName(outputPath) ?? throw new InvalidOperationException("The output path must have a parent directory.");
Directory.CreateDirectory(outputDirectory);

var observer = new Vector3(0f, 2.2f, 8f);
var target = new Vector3(0f, 1.55f, -2.4f);
var view = new RenderView(
    observer,
    Matrix4x4.CreateLookAt(observer, target, Vector3.UnitY),
    Matrix4x4.CreatePerspectiveFieldOfView(MathF.PI / 3f, 16f / 9f, 0.1f, 100f));

var horizons = new[]
{
    new EventHorizon("Interactive", 6d, 60d),
    new EventHorizon("Near", 12d, 30d),
    new EventHorizon("Distant", 100d, 10d),
    new EventHorizon("Semantic", 1_000d, 0.25d)
};
var geometryId = new RenderResourceId(1);
var bronzeMaterialId = new RenderResourceId(2);
var cyanMaterialId = new RenderResourceId(3);
var darkMaterialId = new RenderResourceId(4);
var geometry = CreateBoxGeometry();

var specs = new[]
{
    new EntitySpec(1001, 1, "threshold-left-pillar", new Vector3(-2.5f, 1.5f, 3f), new Vector3(0.55f, 3f, 0.65f), bronzeMaterialId, thresholdBeatId),
    new EntitySpec(1002, 1, "threshold-right-pillar", new Vector3(2.5f, 1.5f, 3f), new Vector3(0.55f, 3f, 0.65f), bronzeMaterialId, thresholdBeatId),
    new EntitySpec(1003, 1, "threshold-lintel", new Vector3(0f, 3.05f, 3f), new Vector3(5.55f, 0.62f, 0.65f), bronzeMaterialId, thresholdBeatId),
    new EntitySpec(2001, 1, "host-intake-dais", new Vector3(0f, 0.35f, -1.5f), new Vector3(2.8f, 0.7f, 1.6f), darkMaterialId, intakeBeatId),
    new EntitySpec(2002, 1, "host-intake-console", new Vector3(0f, 1.25f, -2.05f), new Vector3(1.85f, 1.1f, 0.28f), cyanMaterialId, intakeBeatId),
    new EntitySpec(2003, 1, "host-intake-core", new Vector3(0f, 1.02f, -1.25f), new Vector3(0.62f, 1.05f, 0.62f), bronzeMaterialId, intakeBeatId),
    new EntitySpec(3001, 1, "assembly-hall-floor", new Vector3(0f, -0.18f, -2f), new Vector3(12f, 0.25f, 16f), darkMaterialId, thresholdBeatId)
};

var entities = new List<RenderSceneEntity>(specs.Length);
var selectedRepresentations = new Dictionary<string, string>(StringComparer.Ordinal);
foreach (var spec in specs)
{
    var distance = Vector3.Distance(observer, spec.Position);
    var horizon = ObserverDistance.Select(distance, horizons);
    var representation = horizon.Name switch
    {
        "Interactive" => RendererRepresentation.Interactive,
        "Near" => RendererRepresentation.Near,
        "Distant" => RendererRepresentation.Distant,
        "Semantic" => RendererRepresentation.Semantic,
        _ => throw new InvalidOperationException($"Unknown Renderer Event Horizon '{horizon.Name}'.")
    };

    entities.Add(new RenderSceneEntity(
        new RenderEntityId(spec.EntityId),
        spec.SemanticRole,
        Matrix4x4.CreateScale(spec.Scale) * Matrix4x4.CreateTranslation(spec.Position),
        geometryId,
        spec.Material,
        geometry.Indices.Count,
        firstIndex: 0,
        baseVertex: 0,
        representation,
        partId: new RenderEntityPartId(spec.PartId)));
    selectedRepresentations.Add(spec.SemanticRole, representation.ToString());
}

var scene = new RenderSceneSnapshot(
    sourceId,
    sourceRevision,
    "right-handed world; +Y up; observer looks along -Z",
    "illustrative metres",
    entities,
    [
        new RenderSceneResource(geometryId, RenderSceneResourceKind.Geometry, sourceRevision),
        new RenderSceneResource(bronzeMaterialId, RenderSceneResourceKind.Material, sourceRevision),
        new RenderSceneResource(cyanMaterialId, RenderSceneResourceKind.Material, sourceRevision),
        new RenderSceneResource(darkMaterialId, RenderSceneResourceKind.Material, sourceRevision)
    ],
    sourceRevisionId: sceneRevisionId);

var rendererFrame = scene.CreateFrame(view, "AssemblyHall.Pages.Observer", observerRevision: 1);
var resources = new VisualizerResourceCatalog();
resources.SetGeometry(new VisualizerResourceId(geometryId.Value), geometry);
resources.SetMaterial(new VisualizerResourceId(bronzeMaterialId.Value), new VisualizerMaterial(1, new Vector4(0.72f, 0.48f, 0.23f, 1f), isDoubleSided: true));
resources.SetMaterial(new VisualizerResourceId(cyanMaterialId.Value), new VisualizerMaterial(1, new Vector4(0.20f, 0.76f, 0.84f, 1f), isDoubleSided: true));
resources.SetMaterial(new VisualizerResourceId(darkMaterialId.Value), new VisualizerMaterial(1, new Vector4(0.12f, 0.19f, 0.27f, 1f), isDoubleSided: true));

var adapted = new RendererFrameAdapter().AdaptWithProvenance(rendererFrame);
var submission = VisualizerFrameSubmissionExporter.Export(
    adapted.Frame,
    resources,
    new VisualizerFrameProvenance(adapted.SourceId, adapted.SourceRevision, adapted.SourceRevisionId));
await File.WriteAllTextAsync(outputPath, submission);

var proofPath = Path.ChangeExtension(outputPath, ".proof.json");
var proof = new
{
    schema = "fsm-cos.assembly-hall.browser-proof.v1",
    source = new { id = sourceId, revision = sourceRevision, revisionId = sceneRevisionId },
    storyBuilder = new
    {
        schema = "storybuilder.authored-scene-beat.v1",
        sceneId,
        sceneRevisionId,
        status = storyBuilderManifest.GetProperty("status").GetString(),
        beatStatus = storyBeats[0].GetProperty("status").GetString(),
        thresholdBeatId,
        intakeBeatId
    },
    renderer = new
    {
        snapshotType = nameof(RenderSceneSnapshot),
        frameType = nameof(RenderFrame),
        observerId = rendererFrame.ObserverId,
        observerRevision = rendererFrame.ObserverRevision,
        commandCount = rendererFrame.Commands.Count,
        selectedRepresentations,
        entityBeatAssignments = specs.Select(spec => new { entityId = spec.EntityId, semanticRole = spec.SemanticRole, storyBeatId = spec.StoryBeatId }).ToArray()
    },
    visualize = new
    {
        exporter = nameof(VisualizerFrameSubmissionExporter),
        schema = VisualizerFrameSubmissionExporter.Schema,
        logicalResources = new[] { geometryId.Value, bronzeMaterialId.Value, cyanMaterialId.Value, darkMaterialId.Value },
        output = Path.GetFileName(outputPath)
    },
    scope = "Build-time threshold and host-intake geometry proof. The browser uses a fixed exported observer view; this is not yet an FPS locomotion host or live frame stream. No FSM_Execution adapter or live bundle execution is implied."
};
await File.WriteAllTextAsync(proofPath, JsonSerializer.Serialize(proof, new JsonSerializerOptions { WriteIndented = true }) + Environment.NewLine);

Console.WriteLine($"ASSEMBLY_HALL_RENDERER_ENTITIES={rendererFrame.Commands.Count}");
Console.WriteLine($"ASSEMBLY_HALL_VISUALIZE_SUBMISSION={outputPath}");
Console.WriteLine($"ASSEMBLY_HALL_PROOF_MANIFEST={proofPath}");
Console.WriteLine($"ASSEMBLY_HALL_RENDERER_TO_VISUALIZE={VisualizerFrameSubmissionExporter.Schema}:PASS");

static VisualizerGeometry CreateBoxGeometry()
{
    Vector3[] positions =
    [
        new(-0.5f, -0.5f, -0.5f), new(0.5f, -0.5f, -0.5f),
        new(0.5f, 0.5f, -0.5f), new(-0.5f, 0.5f, -0.5f),
        new(-0.5f, -0.5f, 0.5f), new(0.5f, -0.5f, 0.5f),
        new(0.5f, 0.5f, 0.5f), new(-0.5f, 0.5f, 0.5f)
    ];
    var vertices = positions.Select(position => new VisualizerVertex(position, Vector3.UnitY, Vector2.Zero, Vector4.One)).ToArray();
    uint[] indices =
    [
        0, 2, 1, 0, 3, 2,
        4, 5, 6, 4, 6, 7,
        0, 1, 5, 0, 5, 4,
        3, 7, 6, 3, 6, 2,
        0, 4, 7, 0, 7, 3,
        1, 2, 6, 1, 6, 5
    ];
    return new VisualizerGeometry(1, vertices, indices);
}

sealed record EntitySpec(
    ulong EntityId,
    ulong PartId,
    string SemanticRole,
    Vector3 Position,
    Vector3 Scale,
    RenderResourceId Material,
    string StoryBeatId);
