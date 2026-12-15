namespace TheSingularityWorkshop.FSM_COS;

/// <summary>
/// A published dependency edge: BundleId requires DependencyId.
/// </summary>
public readonly record struct RuntimeManifestDependency(
    ulong BundleId,
    ulong DependencyId)
{
    /// <summary>Gets whether both endpoint identities are nonzero and the edge is not a self-dependency.</summary>
    public bool IsValid =>
        BundleId != 0 &&
        DependencyId != 0 &&
        BundleId != DependencyId;
}
