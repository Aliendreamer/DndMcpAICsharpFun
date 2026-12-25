using Microsoft.Extensions.Configuration;

namespace DndMcpAICsharpFun.BrowserTests;

/// <summary>
/// Refuses a configuration that could reach anything this run did not start: an address or host that is neither loopback
/// nor one of the run's containers, or the port of the owner's app.
/// </summary>
public static class SettingsGuard
{
    private const string OwnerPort = "5101";

    /// <summary>Model downloads: never used, the reranker is off.</summary>
    private static readonly string[] Exempt = ["Reranker:ModelUrl", "Reranker:VocabUrl"];

    public static void Check(IConfiguration configuration, IReadOnlyCollection<string> ownHosts)
    {
        var allowed = new HashSet<string>(ownHosts, StringComparer.OrdinalIgnoreCase) { "localhost", "127.0.0.1", "[::1]" };
        // Only keys of a section: the flat ones are the shell's own variables (proxies and the like).
        var refused = configuration.AsEnumerable()
            .Where(s => s.Key.Contains(':') && !string.IsNullOrEmpty(s.Value) && !Exempt.Contains(s.Key) && Refused(s.Key, s.Value!, allowed))
            .Select(s => s.Key)
            .Order(StringComparer.Ordinal)
            .ToList();
        // Names only: a value can be a secret.
        if (refused.Count > 0)
            throw new InvalidOperationException($"Settings that point outside this test run: {string.Join(", ", refused)}");
    }

    private static bool Refused(string key, string value, HashSet<string> allowed)
    {
        if (value.Contains(":" + OwnerPort, StringComparison.Ordinal) || (key.EndsWith("Port", StringComparison.Ordinal) && value == OwnerPort))
            return true;
        if (value.Contains("://", StringComparison.Ordinal))
            return !Uri.TryCreate(value, UriKind.Absolute, out var uri) || !allowed.Contains(uri.Host);
        return key.EndsWith("Host", StringComparison.Ordinal) && !allowed.Contains(value);
    }
}