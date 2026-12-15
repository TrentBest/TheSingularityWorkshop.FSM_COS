namespace TheSingularityWorkshop.FSM_COS;

/// <summary>
/// Coordinates composition and retention of multiple runtime experiences for a host.
/// </summary>
/// <remarks>
/// The host owns the registry reference, not the MicroBundles themselves. Composing an
/// experience does not activate it; activation is an explicit, separate operation so a
/// host can prepare a replacement before switching the selected experience.
/// </remarks>
public sealed class RuntimeExperienceHost
{
    private readonly IFsmCos _composer;

    /// <summary>Creates a host coordinator for composing and retaining runtime assemblies.</summary>
    /// <param name="composer">Composition engine used to produce runtime assemblies.</param>
    /// <param name="registry">Optional registry to use; a new registry is created when omitted.</param>
    /// <exception cref="ArgumentNullException"><paramref name="composer"/> is <see langword="null"/>.</exception>
    public RuntimeExperienceHost(IFsmCos composer, RuntimeExperienceRegistry? registry = null)
    {
        _composer = composer ?? throw new ArgumentNullException(nameof(composer));
        Registry = registry ?? new RuntimeExperienceRegistry();
    }

    /// <summary>Gets the registry containing composed experiences retained by this host.</summary>
    public RuntimeExperienceRegistry Registry { get; }

    /// <summary>
    /// Reserves the requested runtime identity, composes the experience, and retains its assembly
    /// without changing the currently selected experience.
    /// </summary>
    /// <exception cref="InvalidOperationException">
    /// Thrown when the runtime identity is already registered/reserved or the composer returns
    /// an assembly with an identity different from the manifest.
    /// </exception>
    public RuntimeAssembly ComposeAndRegister(
        RuntimeManifest manifest,
        IMicroBundleConfigurationSource? configurationSource = null)
    {
        ArgumentNullException.ThrowIfNull(manifest);

        var runtimeId = manifest.RuntimeId;
        if (!Registry.TryReserve(runtimeId))
            throw new InvalidOperationException(
                $"Runtime experience {runtimeId} is already registered or being composed.");

        try
        {
            var assembly = _composer.Execute(manifest, configurationSource);
            if (assembly.RuntimeId != runtimeId)
                throw new InvalidOperationException(
                    $"Composer returned runtime identity {assembly.RuntimeId} for manifest identity {runtimeId}.");

            if (!Registry.TryRegisterReserved(assembly))
                throw new InvalidOperationException(
                    $"Runtime experience {runtimeId} could not be registered from its reservation.");

            return assembly;
        }
        finally
        {
            Registry.ReleaseReservation(runtimeId);
        }
    }

    /// <summary>Selects a previously composed experience without discarding other experiences.</summary>
    public bool TryActivate(ulong runtimeId) => Registry.TryActivate(runtimeId);

    /// <summary>Clears the active selection while retaining all composed experiences.</summary>
    public void ClearActive() => Registry.ClearActive();
}
