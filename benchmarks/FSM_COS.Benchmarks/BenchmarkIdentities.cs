using System.Security.Cryptography;
using System.Text;

namespace FSM_COS.Benchmarks;

/// <summary>Creates deterministic, syntactically valid immutable hashes for isolated benchmark fixtures.</summary>
internal static class BenchmarkIdentities
{
    public static string ContentHashFor(ulong bundleId)
    {
        var bytes = Encoding.UTF8.GetBytes($"fsm-cos-benchmark:{bundleId}");
        return Convert.ToHexString(SHA256.HashData(bytes));
    }
}
