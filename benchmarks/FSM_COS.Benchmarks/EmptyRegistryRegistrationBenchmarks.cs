using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Jobs;
using TheSingularityWorkshop.FSM_COS;

namespace FSM_COS.Benchmarks;

/// <summary>Measures registration of one precomposed assembly into a newly created empty registry.</summary>
[MemoryDiagnoser]
[ShortRunJob]
public class EmptyRegistryRegistrationBenchmarks
{
    private RuntimeAssembly _target = null!;

    [GlobalSetup]
    public void Setup()
    {
        var composer = new FsmCos(new BenchmarkCatalog(Array.Empty<BenchmarkBundle>()));
        _target = composer.Execute(RuntimeManifest.Empty(1));
    }

    [Benchmark(Description = "COS-REG-001 Register one experience in empty registry")]
    public bool COS_REG_001_RegisterOneExperienceInEmptyRegistry()
    {
        var registry = new RuntimeExperienceRegistry();
        return registry.TryRegister(_target);
    }
}
