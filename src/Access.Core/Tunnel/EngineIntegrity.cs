using System.Security.Cryptography;

namespace Access.Core.Tunnel;

/// <summary>Only the reviewed official win-x64 engine may run elevated.</summary>
public static class EngineIntegrity
{
    const string EngineHash = "8f30682ee198855440d2a7fe070d5d3653793b2d01bb8c85eea88f93bbe7c8b9";
    const string CronetHash = "3217c6260fbca5f16072e0b79735742f40109a63bb0ff88fd6b96dd6b54a2928";

    public static void Verify(string enginePath)
    {
        Check(enginePath, EngineHash);
        Check(Path.Combine(Path.GetDirectoryName(enginePath)!, "libcronet.dll"), CronetHash);
    }

    static void Check(string path, string expected)
    {
        if (!File.Exists(path)) throw new InvalidOperationException("Required engine file is missing: " + Path.GetFileName(path));
        using var stream = File.OpenRead(path);
        if (!Convert.ToHexString(SHA256.HashData(stream)).Equals(expected, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Engine integrity verification failed: " + Path.GetFileName(path));
    }
}
