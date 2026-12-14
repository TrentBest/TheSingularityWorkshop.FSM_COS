#if WORKSHOP_USE_REPOSITORY_SOURCES || WORKSHOP_ENABLE_TYPED_PROVIDER_PREPARATION
using TheSingularityWorkshop.FSM_COS;
using TheSingularityWorkshop.MicroBundleDomain;
using Xunit;

namespace FSM_COS.Tests;

public sealed class ConsumerScopedProviderPreparationTests
{
    [Fact]
    public void Preparation_context_binds_each_request_to_its_actual_consumer_and_host_grants_are_independent()
    {
        var events = new List<string>();
        var capability = new DemoCapability();
        var provider = new TestBundle(
            2,
            events,
            new MicroBundleProvider("tooling", "2.1.0"));
        var providerReference = new MicroBundleProviderReference(2, "1.0.0", "tooling", "2.1.0");
        var allowedConsumer = new ConsumerBundle(1, events, providerReference);
        var deniedConsumer = new ConsumerBundle(3, events, providerReference);
        var mismatchedContractConsumer = new ConsumerBundle(
            4,
            events,
            new MicroBundleProviderReference(2, "1.0.0", "tooling", "9.9.9"));
        var missingProviderConsumer = new ConsumerBundle(
            5,
            events,
            new MicroBundleProviderReference(99, "1.0.0", "tooling", "2.1.0"));
        var mismatchedOwnerVersionConsumer = new ConsumerBundle(
            6,
            events,
            new MicroBundleProviderReference(2, "9.9.9", "tooling", "2.1.0"));
        var resolver = new ConsumerScopedResolver(capability);
        var catalog = new TestCatalog(
            allowedConsumer,
            deniedConsumer,
            provider,
            mismatchedContractConsumer,
            missingProviderConsumer,
            mismatchedOwnerVersionConsumer);

        var assembly = new FsmCos(catalog).ExecuteWithConsumerScopedProviderResolver(
            new RuntimeManifest(
                42,
                [
                    new MicroBundleManifestEntry(6, "1.0.0"),
                    new MicroBundleManifestEntry(5, "1.0.0"),
                    new MicroBundleManifestEntry(4, "1.0.0"),
                    new MicroBundleManifestEntry(3, "1.0.0"),
                    new MicroBundleManifestEntry(2, "1.0.0"),
                    new MicroBundleManifestEntry(1, "1.0.0")
                ]),
            configurationSource: null,
            consumerScopedProviderResolver: resolver);

        Assert.Equal(new MicroBundleRequesterReference(1, "1.0.0"), allowedConsumer.Requester);
        Assert.Equal(new MicroBundleRequesterReference(3, "1.0.0"), deniedConsumer.Requester);
        Assert.Equal(new MicroBundleRequesterReference(4, "1.0.0"), mismatchedContractConsumer.Requester);
        Assert.Equal(new MicroBundleRequesterReference(5, "1.0.0"), missingProviderConsumer.Requester);
        Assert.Equal(new MicroBundleRequesterReference(6, "1.0.0"), mismatchedOwnerVersionConsumer.Requester);
        Assert.NotSame(allowedConsumer.Context, deniedConsumer.Context);
        Assert.NotSame(deniedConsumer.Context, mismatchedContractConsumer.Context);
        Assert.NotSame(mismatchedContractConsumer.Context, missingProviderConsumer.Context);
        Assert.NotSame(missingProviderConsumer.Context, mismatchedOwnerVersionConsumer.Context);
        Assert.Same(allowedConsumer.Context!.Providers, deniedConsumer.Context!.Providers);
        Assert.Same(deniedConsumer.Context!.Providers, mismatchedContractConsumer.Context!.Providers);
        Assert.Same(mismatchedContractConsumer.Context!.Providers, missingProviderConsumer.Context!.Providers);
        Assert.Same(missingProviderConsumer.Context!.Providers, mismatchedOwnerVersionConsumer.Context!.Providers);
        Assert.False(typeof(IConsumerScopedMicroBundlePreparationContext)
            .GetProperty(nameof(IConsumerScopedMicroBundlePreparationContext.Requester))!.CanWrite);

        Assert.True(allowedConsumer.ProviderResolved);
        Assert.Same(capability, allowedConsumer.ResolvedProvider);
        Assert.False(deniedConsumer.ProviderResolved);
        Assert.Null(deniedConsumer.ResolvedProvider);
        Assert.False(mismatchedContractConsumer.ProviderResolved);
        Assert.Null(mismatchedContractConsumer.ResolvedProvider);
        Assert.False(missingProviderConsumer.ProviderResolved);
        Assert.Null(missingProviderConsumer.ResolvedProvider);
        Assert.False(mismatchedOwnerVersionConsumer.ProviderResolved);
        Assert.Null(mismatchedOwnerVersionConsumer.ResolvedProvider);

        Assert.Equal(
            new[]
            {
                new MicroBundleRequesterReference(1, "1.0.0"),
                new MicroBundleRequesterReference(3, "1.0.0")
            },
            resolver.Requesters);
        Assert.Equal(
            new[]
            {
                "prepare:1", "prepare:3", "prepare:4", "prepare:5", "prepare:6",
                "load:6", "load:5", "load:4", "load:3", "load:2", "load:1"
            },
            events);
        Assert.Equal(6, assembly.Bundles.Count);
    }

    [Fact]
    public void Consumer_scoped_entry_point_rejects_a_missing_host_resolver()
    {
        var bundle = new ConsumerBundle(
            1,
            [],
            new MicroBundleProviderReference(2, "1.0.0", "tooling", "2.1.0"));

        Assert.Throws<ArgumentNullException>(() =>
            new FsmCos(new TestCatalog(bundle)).ExecuteWithConsumerScopedProviderResolver(
                new RuntimeManifest(42, [new MicroBundleManifestEntry(1, "1.0.0")]),
                configurationSource: null,
                consumerScopedProviderResolver: null!));
    }

    private sealed class DemoCapability { }

    private sealed class ConsumerBundle(
        ulong id,
        List<string> events,
        MicroBundleProviderReference providerReference) : IMicroBundle, IMicroBundlePreparable
    {
        public MicroBundleDescriptor Descriptor { get; } = new(id, "1.0.0");
        public IReadOnlyList<MicroBundleDependencyRequest> Dependencies { get; } = [];
        public IMicroBundlePreparationContext? Context { get; private set; }
        public MicroBundleRequesterReference Requester { get; private set; }
        public bool ProviderResolved { get; private set; }
        public object? ResolvedProvider { get; private set; }

        public void Prepare(IMicroBundlePreparationContext context)
        {
            Context = context;
            Requester = Assert.IsAssignableFrom<IConsumerScopedMicroBundlePreparationContext>(context).Requester;
            ProviderResolved = context.TryGetProvider<DemoCapability>(providerReference, out var provider);
            ResolvedProvider = provider;
            events.Add($"prepare:{id}");
        }

        public void Load(IMicroBundleLoadContext context) => events.Add($"load:{id}");

        public bool Arbitrate(IMicroBundleArbitrationContext context, int roundIndex) => false;
    }

    private sealed class TestBundle(
        ulong id,
        List<string> events,
        params MicroBundleProvider[] providers) : IMicroBundle
    {
        public MicroBundleDescriptor Descriptor { get; } = new(id, "1.0.0", providers: providers);
        public IReadOnlyList<MicroBundleDependencyRequest> Dependencies { get; } = [];
        public void Load(IMicroBundleLoadContext context) => events.Add($"load:{id}");
        public bool Arbitrate(IMicroBundleArbitrationContext context, int roundIndex) => false;
    }

    private sealed class ConsumerScopedResolver(DemoCapability allowedCapability) :
        IConsumerScopedMicroBundleProviderResolver
    {
        public List<MicroBundleRequesterReference> Requesters { get; } = [];

        public bool TryResolve<TProvider>(
            MicroBundleRequesterReference requester,
            MicroBundleProviderReference providerReference,
            out TProvider? provider)
            where TProvider : class
        {
            Requesters.Add(requester);
            provider = requester.BundleId == 1 ? allowedCapability as TProvider : null;
            return provider is not null;
        }
    }

    private sealed class TestCatalog(params IMicroBundle[] bundles) : IMicroBundleCatalog
    {
        private readonly IReadOnlyDictionary<ulong, IMicroBundle> _bundles =
            bundles.ToDictionary(bundle => bundle.Id);

        public bool TryResolve(ulong bundleId, string version, out IMicroBundle? bundle)
        {
            if (_bundles.TryGetValue(bundleId, out var candidate) &&
                string.Equals(candidate.Descriptor.Version, version, StringComparison.Ordinal))
            {
                bundle = candidate;
                return true;
            }

            bundle = null;
            return false;
        }

        public bool TryResolve(ulong bundleId, out IMicroBundle? bundle) =>
            _bundles.TryGetValue(bundleId, out bundle);
    }
}
#endif
