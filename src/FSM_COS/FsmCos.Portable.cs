#if WORKSHOP_USE_REPOSITORY_SOURCES
using TheSingularityWorkshop.MicroBundleDomain;

namespace TheSingularityWorkshop.FSM_COS;

/// <summary>Additive portable-root entry points for the repository-source integration build.</summary>
public sealed partial class FsmCos : IPortableFsmCos
{
    /// <summary>
    /// Composes a portable runtime after the host has preloaded its immutable artifact closure
    /// and supplied the resulting platform-to-Domain binding set.
    /// </summary>
    /// <remarks>
    /// The caller supplies ontology-based roots, not numeric runtime IDs. FSM_COS maps each root
    /// through the explicit binding set, then validates the complete portable dependency
    /// projection before the first Load callback. The binding set must come from the same
    /// preloaded catalog instance passed to this FsmCos constructor.
    /// </remarks>
    public RuntimeAssembly ExecutePortable(
        PortableRuntimeManifest manifest,
        PlatformMicroBundleDomainBindingSet domainBindingSet,
        IMicroBundleConfigurationSource? configurationSource = null)
    {
        var numericManifest = CreateNumericCompatibilityManifest(manifest, domainBindingSet);
        return Execute(
            numericManifest,
            configurationSource,
            providerResolver: null,
            domainBindingSet: domainBindingSet);
    }

    /// <summary>
    /// Composes a portable runtime while applying host-enforced consumer-scoped provider grants.
    /// Requester identity is still derived from each materialized bundle by FSM_COS.
    /// </summary>
    public RuntimeAssembly ExecutePortableWithConsumerScopedProviderResolver(
        PortableRuntimeManifest manifest,
        PlatformMicroBundleDomainBindingSet domainBindingSet,
        IConsumerScopedMicroBundleProviderResolver consumerScopedProviderResolver,
        IMicroBundleConfigurationSource? configurationSource = null)
    {
        ArgumentNullException.ThrowIfNull(consumerScopedProviderResolver);
        var numericManifest = CreateNumericCompatibilityManifest(manifest, domainBindingSet);
        return ExecuteWithConsumerScopedProviderResolver(
            numericManifest,
            configurationSource,
            consumerScopedProviderResolver,
            domainBindingSet);
    }

    private RuntimeManifest CreateNumericCompatibilityManifest(
        PortableRuntimeManifest manifest,
        PlatformMicroBundleDomainBindingSet domainBindingSet)
    {
        ArgumentNullException.ThrowIfNull(manifest);
        ArgumentNullException.ThrowIfNull(manifest.Bundles);
        ArgumentNullException.ThrowIfNull(domainBindingSet);

        if (manifest.Bundles.Count == 0)
            throw new ArgumentException("A portable runtime manifest must request at least one root MicroBundle.", nameof(manifest));
        if (manifest.Bundles.Count > _maximumBundleCount)
            throw new InvalidOperationException(
                $"Portable runtime manifest requests {manifest.Bundles.Count} root bundles; the configured maximum is {_maximumBundleCount}.");

        var rootsByOntology = new Dictionary<string, PortableMicroBundleReference>(StringComparer.Ordinal);
        foreach (var reference in manifest.Bundles)
        {
            if (!reference.IsValid)
                throw new InvalidOperationException("Portable runtime manifest contains an invalid root reference.");
            if (reference.Sha256 is null)
                throw new InvalidOperationException(
                    $"Portable root '{reference.Ontology}' version '{reference.Version}' has no SHA-256 pin. " +
                    "Digestless exact-version resolution is not implemented; no arbitrary revision will be selected.");

            if (rootsByOntology.TryGetValue(reference.Ontology, out var previous))
            {
                if (previous != reference)
                    throw new InvalidOperationException(
                        $"Portable runtime manifest requests conflicting immutable revisions for ontology '{reference.Ontology}'.");
                continue;
            }

            rootsByOntology.Add(reference.Ontology, reference);
        }

        var numericRoots = new List<MicroBundleManifestEntry>(rootsByOntology.Count);
        foreach (var reference in rootsByOntology.Values)
        {
            if (!domainBindingSet.TryGetByOntology(reference.Ontology, out var binding) || binding is null)
                throw new InvalidOperationException(
                    $"Portable root '{reference.Ontology}' has no explicit platform-to-Domain binding.");

            if (!string.Equals(binding.Version, reference.Version, StringComparison.Ordinal))
                throw new InvalidOperationException(
                    $"Portable root '{reference.Ontology}' requests version '{reference.Version}', " +
                    $"but its materialized binding is version '{binding.Version}'.");

            if (string.IsNullOrWhiteSpace(binding.VerifiedSha256) ||
                !string.Equals(binding.VerifiedSha256, reference.Sha256, StringComparison.Ordinal))
                throw new InvalidOperationException(
                    $"Portable root '{reference.Ontology}' does not match a materializer-verified SHA-256 binding.");

            if (binding.Bundle is not IPortableMicroBundle portable ||
                portable.Id != binding.DomainBundleId ||
                portable.Descriptor.Id != binding.DomainBundleId ||
                !string.Equals(portable.PortableIdentity.Ontology, reference.Ontology, StringComparison.Ordinal) ||
                !string.Equals(portable.PortableIdentity.Version, reference.Version, StringComparison.Ordinal) ||
                (portable.PortableIdentity.Sha256 is not null &&
                 !string.Equals(portable.PortableIdentity.Sha256, reference.Sha256, StringComparison.Ordinal)))
                throw new InvalidOperationException(
                    $"The materialized bundle bound to portable root '{reference.Ontology}' does not match its declared identity.");

            numericRoots.Add(new MicroBundleManifestEntry(binding.DomainBundleId, reference.Version));
        }

        return new RuntimeManifest(
            manifest.RuntimeId,
            Array.AsReadOnly(numericRoots.ToArray()),
            manifest.ExperienceContext,
            Intent: manifest.Intent);
    }
}
#endif
