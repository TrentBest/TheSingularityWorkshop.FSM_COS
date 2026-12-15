namespace TheSingularityWorkshop.FSM_COS;

/// <summary>
/// Immutable published identity and intended stage for one runtime capability.
/// </summary>
public sealed record RuntimeManifestEntry(
    MicroBundleReference Reference,
    ManifestLoadStage Stage = ManifestLoadStage.Resident)
{
    /// <summary>Gets whether the reference is valid and the requested load stage is defined.</summary>
    public bool IsValid => Reference.IsValid && Enum.IsDefined(Stage);
}
