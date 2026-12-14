#if WORKSHOP_USE_REPOSITORY_SOURCES
using TheSingularityWorkshop.FSM_COS;
using TheSingularityWorkshop.MicroBundleDomain;
using Xunit;

namespace FSM_COS.Tests;

public sealed class PortableRuntimeManifestTests
{
    [Fact]
    public void ExecutePortable_maps_ontology_roots_through_explicit_bindings_and_composes_the_full_closure()
    {
        var configuration = new byte[] { 7, 11, 13 };
        var dependencyReference = new PortableMicroBundleReference(
            "workshop:capability/mesh",
            "2.0.0",
            new string('b', 64));
        var rootReference = new PortableMicroBundleReference(
            "workshop:capability/geometry",
            "1.0.0",
            new string('a', 64));

        var dependency = new TestPortableBundle(2, dependencyReference);
        var root = new TestPortableBundle(
            1,
            rootReference,
            [
                new PortableMicroBundleDependency(dependencyReference, configuration)
            ],
            [2],
            configuration);

        var catalog = new TestCatalog(root, dependency);
        var bindings = new PlatformMicroBundleDomainBindingSet(
        [
            Binding(dependency, 20, dependencyReference.Sha256!),
            Binding(root, 10, rootReference.Sha256!)
        ]);

        var assembly = new FsmCos(catalog).ExecutePortable(
            new PortableRuntimeManifest(42, [rootReference]),
            bindings);

        Assert.Equal(new ulong[] { 2, 1 }, assembly.Bundles.Select(bundle => bundle.Id));
        Assert.Equal(1, dependency.LoadCalls);
        Assert.Equal(1, root.LoadCalls);
        Assert.Equal(0, catalog.NumericManifestTranslationCalls);
    }

    [Fact]
    public void ExecutePortable_rejects_digestless_roots_before_any_bundle_is_loaded()
    {
        var reference = new PortableMicroBundleReference("workshop:capability/root", "1.0.0");
        var root = new TestPortableBundle(1, reference);
        var catalog = new TestCatalog(root);
        var bindings = new PlatformMicroBundleDomainBindingSet(
        [
            Binding(root, 10, new string('a', 64))
        ]);

        var exception = Assert.Throws<InvalidOperationException>(() =>
            new FsmCos(catalog).ExecutePortable(
                new PortableRuntimeManifest(42, [reference]),
                bindings));

        Assert.Contains("no SHA-256 pin", exception.Message);
        Assert.Equal(0, root.LoadCalls);
    }

    [Fact]
    public void ExecutePortable_rejects_root_version_mismatch_before_loading()
    {
        var materializedReference = new PortableMicroBundleReference(
            "workshop:capability/root",
            "1.0.0",
            new string('a', 64));
        var requestedReference = new PortableMicroBundleReference(
            "workshop:capability/root",
            "2.0.0",
            new string('b', 64));
        var root = new TestPortableBundle(1, materializedReference);
        var catalog = new TestCatalog(root);
        var bindings = new PlatformMicroBundleDomainBindingSet(
        [
            Binding(root, 10, materializedReference.Sha256!)
        ]);

        var exception = Assert.Throws<InvalidOperationException>(() =>
            new FsmCos(catalog).ExecutePortable(
                new PortableRuntimeManifest(42, [requestedReference]),
                bindings));

        Assert.Contains("materialized binding is version", exception.Message);
        Assert.Equal(0, root.LoadCalls);
    }

    [Fact]
    public void ExecutePortable_rejects_conflicting_revisions_for_one_root_ontology()
    {
        var first = new PortableMicroBundleReference(
            "workshop:capability/root",
            "1.0.0",
            new string('a', 64));
        var second = new PortableMicroBundleReference(
            "workshop:capability/root",
            "1.0.0",
            new string('b', 64));
        var root = new TestPortableBundle(1, first);
        var catalog = new TestCatalog(root);
        var bindings = new PlatformMicroBundleDomainBindingSet(
        [
            Binding(root, 10, first.Sha256!)
        ]);

        var exception = Assert.Throws<InvalidOperationException>(() =>
            new FsmCos(catalog).ExecutePortable(
                new PortableRuntimeManifest(42, [first, second]),
                bindings));

        Assert.Contains("conflicting immutable revisions", exception.Message);
        Assert.Equal(0, root.LoadCalls);
    }

    private static PlatformMicroBundleDomainBinding Binding(
        TestPortableBundle bundle,
        ulong slot,
        string verifiedSha256) =>
        new(
            bundle.PortableIdentity.Ontology,
            new PlatformMicroBundleSlot(slot),
            bundle.Id,
            bundle,
            bundle.Descriptor.Version,
            verifiedSha256);

    private sealed class TestPortableBundle : IPortableMicroBundle
    {
        private readonly IReadOnlyList<MicroBundleDependencyRequest> _dependencies;

        public TestPortableBundle(
            ulong id,
            PortableMicroBundleReference identity,
            IReadOnlyList<PortableMicroBundleDependency>? portableDependencies = null,
            IReadOnlyList<ulong>? domainDependencyIds = null,
            byte[]? configuration = null)
        {
            Id = id;
            PortableIdentity = identity;
            PortableDependencies = Array.AsReadOnly((portableDependencies ?? []).ToArray());

            var dependencyIds = domainDependencyIds ?? [];
            if (dependencyIds.Count != PortableDependencies.Count)
                throw new ArgumentException("The test Domain dependency IDs must match the portable dependency declarations.");

            Descriptor = new MicroBundleDescriptor(
                id,
                identity.Version,
                PortableDependencies.Select((dependency, index) =>
                    MicroBundleDependency.Pinned(dependencyIds[index], dependency.Reference.Version)).ToArray());

            _dependencies = Array.AsReadOnly(PortableDependencies.Select((dependency, index) =>
                MicroBundleDependencyRequest.Pinned(
                    dependencyIds[index],
                    dependency.Reference.Version,
                    configuration is null ? dependency.Configuration : configuration)).ToArray());
        }

        public ulong Id { get; }
        public MicroBundleDescriptor Descriptor { get; }
        public PortableMicroBundleReference PortableIdentity { get; }
        public IReadOnlyList<PortableMicroBundleDependency> PortableDependencies { get; }
        public IReadOnlyList<MicroBundleDependencyRequest> Dependencies => _dependencies;
        public int LoadCalls { get; private set; }

        public void Load(IMicroBundleLoadContext context) => LoadCalls++;
        public bool Arbitrate(IMicroBundleArbitrationContext context, int roundIndex) => false;
    }

    private sealed class TestCatalog(params IMicroBundle[] bundles) : IMicroBundleCatalog
    {
        private readonly IReadOnlyDictionary<ulong, IMicroBundle> _bundles =
            bundles.ToDictionary(bundle => bundle.Id);

        public int NumericManifestTranslationCalls { get; private set; }

        public bool TryResolve(ulong bundleId, string version, out IMicroBundle? bundle)
        {
            NumericManifestTranslationCalls++;
            if (_bundles.TryGetValue(bundleId, out bundle) &&
                string.Equals(bundle.Descriptor.Version, version, StringComparison.Ordinal))
                return true;

            bundle = null;
            return false;
        }

        public bool TryResolve(ulong bundleId, out IMicroBundle? bundle) =>
            _bundles.TryGetValue(bundleId, out bundle);
    }
}
#endif
