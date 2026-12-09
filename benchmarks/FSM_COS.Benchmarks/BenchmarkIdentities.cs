using System.Security.Cryptography;
using System.Text;
using TheSingularityWorkshop.FSM_COS;

namespace FSM_COS.Benchmarks;

/// <summary>Creates deterministic, syntactically valid immutable identities for isolated benchmark fixtures.</summary>
internal static class BenchmarkIdentities
{
    public static string ContentHashFor(ulong bundleId)
    {
        var bytes = Encoding.UTF8.GetBytes($"fsm-cos-benchmark:{bundleId}");
        return Convert.ToHexString(SHA256.HashData(bytes));
    }

    public static MicroBundleReference ReferenceFor(
        ulong bundleId,
        string version = "1.0.0-benchmark") =>
        new(bundleId, version, ContentHashFor(bundleId));
}
