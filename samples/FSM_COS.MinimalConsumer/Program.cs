using System.Text.Json;
using TheSingularityWorkshop.FSM_COS;
using TheSingularityWorkshop.MicroBundleDomain;

var traceEvents = new List<CompositionTraceEvent>();

// This prerequisite has no dependencies of its own.
var dataBundle = new DemoBundle(
    id: 2,
    version: "1.0.0",
    name: "Data source",
    traceEvents);

// The requested report depends on the data source.
var reportBundle = new DemoBundle(
    id: 1,
    version: "1.0.0",
    name: "Report",
    traceEvents,
    dependencyIds: [dataBundle.Id]);

// The catalog is deliberately in memory; a host can supply another implementation.
var catalog = new DemoCatalog(dataBundle, reportBundle);
// Request only the report. FSM_COS discovers its prerequisite from the catalog.
var manifest = new RuntimeManifest(
    RuntimeId: 1001,
    Bundles: [new MicroBundleManifestEntry(reportBundle.Id, "1.0.0")]);

var assembly = new FsmCos(catalog).Execute(manifest);

Console.WriteLine();
Console.WriteLine($"Assembly order: {string.Join(" -> ", assembly.Bundles.Select(bundle => bundle.Id))}");

// Optional CI/Pages input: serialize facts observed from this real .NET composition.
// The browser may visualize this captured trace, but it must not present it as live execution.
if (args.Length == 2 && string.Equals(args[0], "--write-trace", StringComparison.Ordinal))
{
    var outputPath = Path.GetFullPath(args[1]);
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);
    var trace = new
    {
        SchemaVersion = 1,
        CaptureKind = "captured-from-real-dotnet-minimal-consumer",
        SourceSample = "samples/FSM_COS.MinimalConsumer/Program.cs",
        RuntimeId = assembly.RuntimeId,
        Request = new
        {
            Roots = new[]
            {
                new { BundleId = reportBundle.Id, Version = reportBundle.Descriptor.Version, Name = "Report" }
            }
        },
        Catalog = new[]
        {
            new { BundleId = dataBundle.Id, Name = "Data source", Version = dataBundle.Descriptor.Version, Dependencies = Array.Empty<ulong>() },
            new { BundleId = reportBundle.Id, Name = "Report", Version = reportBundle.Descriptor.Version, Dependencies = new[] { dataBundle.Id } }
        },
        Events = traceEvents,
        Arbitration = new
        {
            ConvergedRoundIndex = assembly.ArbitrationRounds,
            RoundsExecuted = assembly.ArbitrationRounds + 1,
            MaximumRounds = FsmCos.DefaultMaximumArbitrationRounds
        },
        Result = new
        {
            Outcome = "succeeded",
            RuntimeAssembly = nameof(RuntimeAssembly),
            BundleIds = assembly.Bundles.Select(bundle => bundle.Id).ToArray()
        },
        Execution = new
        {
            Performed = false,
            Boundary = "FSM_Execution",
            Reason = "The RuntimeAssembly adapter is not implemented; no workflow execution was performed."
        }
    };
    var json = JsonSerializer.Serialize(trace, new JsonSerializerOptions { WriteIndented = true, PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
    File.WriteAllText(outputPath, json + Environment.NewLine);
    Console.WriteLine($"Assembly Hall trace written: {args[1]}");
}

// This example implements the resolution contract used by FsmCos.
sealed class DemoCatalog : IMicroBundleCatalog
{
    private readonly IReadOnlyDictionary<ulong, IMicroBundle> _bundles;

    public DemoCatalog(params IMicroBundle[] bundles) =>
        _bundles = bundles.ToDictionary(bundle => bundle.Id);

    public bool TryResolve(ulong bundleId, string version, out IMicroBundle? bundle)
    {
        if (_bundles.TryGetValue(bundleId, out var found) &&
            string.Equals(found.Descriptor.Version, version, StringComparison.Ordinal))
        {
            bundle = found;
            return true;
        }

        bundle = null;
        return false;
    }

    public bool TryResolve(ulong bundleId, out IMicroBundle? bundle) =>
        _bundles.TryGetValue(bundleId, out bundle);
}

// A tiny example bundle: loading is visible and arbitration is stable.
sealed class DemoBundle : IMicroBundle
{
    private readonly string _name;
    private readonly List<CompositionTraceEvent> _traceEvents;

    public DemoBundle(
        ulong id,
        string version,
        string name,
        List<CompositionTraceEvent> traceEvents,
        IEnumerable<ulong>? dependencyIds = null)
    {
        _name = name;
        _traceEvents = traceEvents;
        var ids = (dependencyIds ?? []).ToArray();
        Descriptor = new MicroBundleDescriptor(
            id,
            version,
            dependencies: ids.Select(dependencyId => new MicroBundleDependency(dependencyId)));
        Dependencies = ids
            .Select(MicroBundleDependencyRequest.Unconfigured)
            .ToArray();
    }

    public MicroBundleDescriptor Descriptor { get; }
    public ulong Id => Descriptor.Id;
    public IReadOnlyList<MicroBundleDependencyRequest> Dependencies { get; }

    public void Load(IMicroBundleLoadContext context)
    {
        _traceEvents.Add(new CompositionTraceEvent("loading", "bundle-loaded", Id, null));
        Console.WriteLine($"Loading {_name} (bundle {Id}) for runtime {context.RuntimeId}");
    }

    public bool Arbitrate(IMicroBundleArbitrationContext context, int roundIndex)
    {
        _traceEvents.Add(new CompositionTraceEvent("arbitration", "bundle-arbitrated", Id, roundIndex));
        return false;
    }
}

sealed record CompositionTraceEvent(string Phase, string Action, ulong BundleId, int? RoundIndex);