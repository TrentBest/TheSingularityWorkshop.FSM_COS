#if WORKSHOP_USE_REPOSITORY_SOURCES
using TheSingularityWorkshop.FSM_API;
using TheSingularityWorkshop.FSM_UserIO;
using TheSingularityWorkshop.MicroBundleDomain;

namespace TheSingularityWorkshop.FSM_COS;

/// <summary>
/// Runtime-facing projection of portable Experience roots for the source-integrated
/// MicroBundleRepository → FSM_COS path.
/// </summary>
/// <remarks>
/// The serialized Experience manifest remains owned by its authoring/publishing layer.
/// This type carries only portable root declarations into FSM_COS; it contains no
/// Repository storage address, Domain numeric ID, or platform-local runtime slot.
/// </remarks>
/// <param name="RuntimeId">Host-assigned identity for the composition being requested.</param>
/// <param name="Bundles">Portable ontology/version/digest references for the requested roots.</param>
/// <param name="ExperienceContext">Optional host state context shared with composition arbitration.</param>
/// <param name="Intent">Optional semantic intent supplied by the host.</param>
public sealed record PortableRuntimeManifest(
    ulong RuntimeId,
    IReadOnlyList<PortableMicroBundleReference> Bundles,
    IStateContext? ExperienceContext = null,
    SemanticIntent? Intent = null);
#endif
