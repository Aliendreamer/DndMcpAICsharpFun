using System.Security.Cryptography;
using System.Text;

namespace DndMcpAICsharpFun.Tests.Infrastructure;

/// <summary>
/// Postgres and Keycloak keep running after a test run, so the next one does not wait for them (22 and 60 seconds). A
/// container is found again by its fingerprint: other settings or files make a new one. Never dispose a kept container, that
/// stops it. To start over: <c>docker rm -f $(docker ps -aq --filter label=dnd-tests)</c>.
/// </summary>
internal static class KeptContainers
{
    public const string Label = "dnd-tests";

    /// <summary>One short name for everything that makes a container or a database what it is.</summary>
    public static string Fingerprint(string settings, IEnumerable<string> files)
    {
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        hash.AppendData(Encoding.UTF8.GetBytes(settings));
        foreach (var file in files.Order(StringComparer.Ordinal))
        {
            hash.AppendData(Encoding.UTF8.GetBytes(Path.GetFileName(file)));
            hash.AppendData(File.ReadAllBytes(file));
        }

        return Convert.ToHexStringLower(hash.GetHashAndReset())[..16];
    }
}
