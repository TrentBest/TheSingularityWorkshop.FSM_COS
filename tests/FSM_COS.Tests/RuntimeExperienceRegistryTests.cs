using TheSingularityWorkshop.FSM_COS;
using TheSingularityWorkshop.MicroBundleDomain;
using Xunit;

namespace FSM_COS.Tests;

public sealed class RuntimeExperienceRegistryTests
{
    private static RuntimeAssembly ComposeEmpty(ulong runtimeId) =>
        new FsmCos(new EmptyCatalog()).Execute(RuntimeManifest.Empty(runtimeId));

    private sealed class EmptyCatalog : IMicroBundleCatalog
    {
        public bool TryResolve(ulong bundleId, out IMicroBundle? bundle)
        {
            bundle = null;
            return false;
        }

        public bool TryResolve(ulong bundleId, string version, out IMicroBundle? bundle)
        {
            bundle = null;
            return false;
        }
    }


    private sealed class CountingBundle : IMicroBundle
    {
        public CountingBundle(ulong id)
        {
            Id = id;
            Descriptor = new MicroBundleDescriptor(id, "0.1.0-test");
        }

        public ulong Id { get; }
        public MicroBundleDescriptor Descriptor { get; }
        public IReadOnlyList<MicroBundleDependencyRequest> Dependencies =>
            Array.Empty<MicroBundleDependencyRequest>();
        public int LoadCalls { get; private set; }

        public void Load(IMicroBundleLoadContext context) => LoadCalls++;
        public bool Arbitrate(IMicroBundleArbitrationContext context, int roundIndex) => false;
    }

    private sealed class CountingCatalog : IMicroBundleCatalog
    {
        private readonly IMicroBundle _bundle;

        public CountingCatalog(IMicroBundle bundle) => _bundle = bundle;

        public bool TryResolve(ulong bundleId, out IMicroBundle? bundle)
        {
            bundle = bundleId == _bundle.Id ? _bundle : null;
            return bundle is not null;
        }

        public bool TryResolve(ulong bundleId, string version, out IMicroBundle? bundle)
        {
            var matches = bundleId == _bundle.Id &&
                string.Equals(version, _bundle.Descriptor.Version, StringComparison.Ordinal);
            bundle = matches ? _bundle : null;
            return matches;
        }
    }

    [Fact]
    public void Registry_retains_multiple_experiences_and_switches_without_removing_either()
    {
        var first = ComposeEmpty(101);
        var second = ComposeEmpty(202);
        var registry = new RuntimeExperienceRegistry();

        Assert.True(registry.TryRegister(first));
        Assert.True(registry.TryRegister(second));
        Assert.True(registry.TryActivate(101));
        Assert.Equal((ulong)101, registry.ActiveRuntimeId);
        Assert.True(registry.TryActivate(202));
        Assert.Equal((ulong)202, registry.ActiveRuntimeId);
        Assert.True(registry.TryGet(101, out var retainedFirst));
        Assert.Same(first, retainedFirst);
        Assert.True(registry.TryGet(202, out var retainedSecond));
        Assert.Same(second, retainedSecond);
        Assert.Equal(2, registry.Assemblies.Count);
    }

    [Fact]
    public void Registry_rejects_duplicate_identity_and_failed_activation_preserves_selection()
    {
        var first = ComposeEmpty(101);
        var differentObjectWithSameIdentity = ComposeEmpty(101);
        var registry = new RuntimeExperienceRegistry();

        Assert.True(registry.TryRegister(first));
        Assert.False(registry.TryRegister(differentObjectWithSameIdentity));
        Assert.True(registry.TryActivate(101));

        Assert.False(registry.TryActivate(999));
        Assert.Equal((ulong)101, registry.ActiveRuntimeId);
        Assert.Same(first, registry.Assemblies[101]);
    }

    [Fact]
    public void Removing_active_experience_clears_selection_but_keeps_other_experiences()
    {
        var first = ComposeEmpty(101);
        var second = ComposeEmpty(202);
        var registry = new RuntimeExperienceRegistry();
        registry.TryRegister(first);
        registry.TryRegister(second);
        registry.TryActivate(101);

        Assert.True(registry.TryRemove(101));
        Assert.Null(registry.ActiveRuntimeId);
        Assert.False(registry.TryGet(101, out _));
        Assert.True(registry.TryGet(202, out var retained));
        Assert.Same(second, retained);
        Assert.False(registry.TryRemove(101));
    }

    [Fact]
    public void Assembly_snapshot_cannot_mutate_registry_membership()
    {
        var registry = new RuntimeExperienceRegistry();
        registry.TryRegister(ComposeEmpty(101));

        var snapshot = registry.Assemblies;

        Assert.Throws<NotSupportedException>(() =>
            ((IDictionary<ulong, RuntimeAssembly>)snapshot).Add(202, ComposeEmpty(202)));
        Assert.Single(registry.Assemblies);
    }

    [Fact]
    public void Host_composes_replacement_before_activation_and_retains_both_experiences()
    {
        var host = new RuntimeExperienceHost(new FsmCos(new EmptyCatalog()));

        var first = host.ComposeAndRegister(RuntimeManifest.Empty(101));
        Assert.True(host.TryActivate(101));

        var replacement = host.ComposeAndRegister(RuntimeManifest.Empty(202));

        Assert.Equal((ulong)101, host.Registry.ActiveRuntimeId);
        Assert.Same(first, host.Registry.Assemblies[101]);
        Assert.Same(replacement, host.Registry.Assemblies[202]);

        Assert.True(host.TryActivate(202));
        Assert.Equal((ulong)202, host.Registry.ActiveRuntimeId);
        Assert.Equal(2, host.Registry.Assemblies.Count);
    }


    [Fact]
    public void Host_rejects_duplicate_runtime_identity_before_composing_or_loading_again()
    {
        var bundle = new CountingBundle(1);
        var host = new RuntimeExperienceHost(new FsmCos(new CountingCatalog(bundle)));
        var manifest = new RuntimeManifest(101, new[] { new MicroBundleManifestEntry(1, "0.1.0-test") });

        host.ComposeAndRegister(manifest);
        Assert.Equal(1, bundle.LoadCalls);

        Assert.Throws<InvalidOperationException>(() => host.ComposeAndRegister(manifest));

        Assert.Equal(1, bundle.LoadCalls);
        Assert.Single(host.Registry.Assemblies);
    }

    [Fact]
    public void Host_releases_runtime_identity_reservation_after_composition_failure()
    {
        var host = new RuntimeExperienceHost(new FsmCos(new EmptyCatalog()));
        var failingManifest = new RuntimeManifest(303, new[] { new MicroBundleManifestEntry(404, "1.0.0") });

        Assert.Throws<InvalidOperationException>(() => host.ComposeAndRegister(failingManifest));

        var retry = host.ComposeAndRegister(RuntimeManifest.Empty(303));

        Assert.Equal((ulong)303, retry.RuntimeId);
        Assert.Single(host.Registry.Assemblies);
    }

    [Fact]
    public void Host_rejects_duplicate_runtime_identity_without_replacing_existing_assembly()
    {
        var host = new RuntimeExperienceHost(new FsmCos(new EmptyCatalog()));
        var original = host.ComposeAndRegister(RuntimeManifest.Empty(101));

        Assert.Throws<InvalidOperationException>(() =>
            host.ComposeAndRegister(RuntimeManifest.Empty(101)));

        Assert.Same(original, host.Registry.Assemblies[101]);
        Assert.Single(host.Registry.Assemblies);
    }


    [Fact]
    public void ClearActive_clears_selection_without_removing_registered_experiences()
    {
        var first = ComposeEmpty(101);
        var second = ComposeEmpty(202);
        var registry = new RuntimeExperienceRegistry();
        Assert.True(registry.TryRegister(first));
        Assert.True(registry.TryRegister(second));
        Assert.True(registry.TryActivate(101));

        registry.ClearActive();

        Assert.Null(registry.ActiveRuntimeId);
        Assert.Equal(2, registry.Assemblies.Count);
        Assert.Same(first, registry.Assemblies[101]);
        Assert.Same(second, registry.Assemblies[202]);
    }

    [Fact]
    public void Removing_inactive_experience_preserves_active_selection()
    {
        var registry = new RuntimeExperienceRegistry();
        Assert.True(registry.TryRegister(ComposeEmpty(101)));
        Assert.True(registry.TryRegister(ComposeEmpty(202)));
        Assert.True(registry.TryActivate(101));

        Assert.True(registry.TryRemove(202));

        Assert.Equal((ulong)101, registry.ActiveRuntimeId);
        Assert.Single(registry.Assemblies);
        Assert.True(registry.Assemblies.ContainsKey(101));
    }

    [Fact]
    public void Host_rejects_null_composer()
    {
        Assert.Throws<ArgumentNullException>(() => new RuntimeExperienceHost(null!));
    }

    [Fact]
    public void Host_rejects_null_manifest_before_composition()
    {
        var host = new RuntimeExperienceHost(new FsmCos(new EmptyCatalog()));

        Assert.Throws<ArgumentNullException>(() => host.ComposeAndRegister(null!));
        Assert.Empty(host.Registry.Assemblies);
    }


    private sealed class BlockingBundle : IMicroBundle
    {
        private readonly ManualResetEventSlim _loadEntered = new();
        private readonly ManualResetEventSlim _allowLoadToFinish = new();
        private int _loadCalls;

        public BlockingBundle(ulong id)
        {
            Id = id;
            Descriptor = new MicroBundleDescriptor(id, "0.1.0-test");
        }

        public ulong Id { get; }
        public MicroBundleDescriptor Descriptor { get; }
        public IReadOnlyList<MicroBundleDependencyRequest> Dependencies =>
            Array.Empty<MicroBundleDependencyRequest>();
        public int LoadCalls => Volatile.Read(ref _loadCalls);

        public bool WaitUntilLoadEntered(TimeSpan timeout) => _loadEntered.Wait(timeout);
        public void ContinueLoading() => _allowLoadToFinish.Set();

        public void Load(IMicroBundleLoadContext context)
        {
            Interlocked.Increment(ref _loadCalls);
            _loadEntered.Set();
            if (!_allowLoadToFinish.Wait(TimeSpan.FromSeconds(10)))
                throw new TimeoutException("The test did not release the blocked MicroBundle load.");
        }

        public bool Arbitrate(IMicroBundleArbitrationContext context, int roundIndex) => false;
    }

    [Fact]
    public async Task Host_rejects_concurrent_duplicate_runtime_identity_while_first_composition_is_reserved()
    {
        var bundle = new BlockingBundle(1);
        var host = new RuntimeExperienceHost(new FsmCos(new CountingCatalog(bundle)));
        var manifest = new RuntimeManifest(505, new[] { new MicroBundleManifestEntry(1, "0.1.0-test") });

        var firstComposition = Task.Run(() => host.ComposeAndRegister(manifest));

        try
        {
            Assert.True(bundle.WaitUntilLoadEntered(TimeSpan.FromSeconds(5)));
            Assert.Throws<InvalidOperationException>(() => host.ComposeAndRegister(manifest));
            Assert.False(host.Registry.TryRegister(ComposeEmpty(505)));
            Assert.Equal(1, bundle.LoadCalls);
        }
        finally
        {
            bundle.ContinueLoading();
        }

        var assembly = await firstComposition.WaitAsync(TimeSpan.FromSeconds(5));

        Assert.Equal((ulong)505, assembly.RuntimeId);
        Assert.Single(host.Registry.Assemblies);
        Assert.Same(assembly, host.Registry.Assemblies[505]);
        Assert.Equal(1, bundle.LoadCalls);
    }

}
