using System.Net.Http.Json;
using System.Text.Json.Serialization;

using Microsoft.Extensions.Options;

using Polly.Timeout;

namespace DndMcpAICsharpFun.Features.Search;

public sealed class SearXNGClient(
    HttpClient httpClient,
    IOptions<SearXNGOptions> options,
    ILogger<SearXNGClient> logger)
{
    private readonly SearXNGOptions _opts = options.Value;

    private const int MaxConcurrentSites = 4;

    private readonly Lazy<string[]> _domains = new(() => NormaliseDomains(options.Value.AllowedDomains, logger));

    public Task<IReadOnlyList<SearXNGResult>> SearchAsync(
        string query, CancellationToken ct, string? engines = null) =>
        SearchSitesAsync(_domains.Value, query, ct, engines);

    /// <summary>The same search over the Cosmere tab's own sites.</summary>
    public Task<IReadOnlyList<SearXNGResult>> SearchCosmereAsync(string query, CancellationToken ct) =>
        SearchSitesAsync(
            NormaliseDomains(_opts.CosmereDomains ?? [.. SearXNGOptions.DefaultCosmereDomains], logger),
            query, ct, engines: null);

    private async Task<IReadOnlyList<SearXNGResult>> SearchSitesAsync(
        string[] domains, string query, CancellationToken ct, string? engines)
    {
        if (domains.Length == 0)
            return await SearchUnscopedAsync(query, ct, engines);

        var perSite = new List<SearXNGResult>[domains.Length];
        await Parallel.ForEachAsync(
            Enumerable.Range(0, domains.Length),
            new ParallelOptions { MaxDegreeOfParallelism = MaxConcurrentSites, CancellationToken = ct },
            async (i, token) =>
            {
                try
                {
                    var raw = await FetchAsync($"{query} site:{domains[i]}", token, engines);
                    perSite[i] = raw
                        .Where(r => HostAllowed(r.Url, [domains[i]]))
                        .Select(r => new SearXNGResult(r.Title ?? "", r.Url ?? "", r.Content ?? ""))
                        .ToList();
                }
                catch (Exception ex) when (ex is not OperationCanceledException || !token.IsCancellationRequested)
                {
                    // One site failing (transport, timeout, bad JSON) only loses its own results.
                    logger.LogWarning(ex, "SearXNG search failed for one configured site; skipping it.");
                    perSite[i] = [];
                }
            });

        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var merged = new List<SearXNGResult>();
        var depth = perSite.Max(l => l.Count);
        for (var rank = 0; rank < depth && merged.Count < _opts.MaxResults; rank++)
            foreach (var list in perSite)
            {
                if (rank >= list.Count || merged.Count >= _opts.MaxResults) continue;
                if (seen.Add(list[rank].Url)) merged.Add(list[rank]);
            }
        return merged;
    }

    private async Task<IReadOnlyList<SearXNGResult>> SearchUnscopedAsync(
        string query, CancellationToken ct, string? engines)
    {
        try
        {
            var raw = await FetchAsync(query, ct, engines);
            return raw
                .Take(_opts.MaxResults)
                .Select(r => new SearXNGResult(r.Title ?? "", r.Url ?? "", r.Content ?? ""))
                .ToList();
        }
        catch (Exception ex) when (ex is OperationCanceledException or TimeoutRejectedException)
        {
            throw;
        }
        catch (Exception ex)
        {
            // Log the full exception (transport/deserialization failure) so a genuine error is
            // distinguishable from a legitimate empty result set (NET-11).
            logger.LogWarning(ex, "SearXNG search failed; returning no results for this query.");
            return [];
        }
    }

    private async Task<List<SearXNGRaw>> FetchAsync(string query, CancellationToken ct, string? engines)
    {
        var url = $"/search?q={Uri.EscapeDataString(query)}&format=json&language=en";
        // Optional per-call engine restriction (e.g. the referee pins to a low-noise engine).
        // Omitted by default so existing callers query SearXNG's full default engine set.
        if (!string.IsNullOrWhiteSpace(engines))
            url += $"&engines={Uri.EscapeDataString(engines)}";
        var response = await httpClient.GetFromJsonAsync<SearXNGResponse>(url, ct);
        return response?.Results ?? [];
    }

    private static bool HostAllowed(string? url, string[] domains) =>
        Uri.TryCreate(url, UriKind.Absolute, out var uri) &&
        domains.Any(d =>
            uri.Host.Equals(d, StringComparison.OrdinalIgnoreCase) ||
            uri.Host.EndsWith("." + d, StringComparison.OrdinalIgnoreCase));

    internal static string[] NormaliseDomains(IEnumerable<string>? entries, ILogger logger)
    {
        var result = new List<string>();
        foreach (var entry in entries ?? [])
        {
            var d = (entry ?? "").Trim();
            var scheme = d.IndexOf("://", StringComparison.Ordinal);
            if (scheme >= 0) d = d[(scheme + 3)..];
            var cut = d.IndexOfAny(['/', '?', '#']);
            if (cut >= 0) d = d[..cut];
            d = d.ToLowerInvariant();
            if (d.StartsWith("www.", StringComparison.Ordinal)) d = d[4..];
            if (d.Length == 0 || Uri.CheckHostName(d) != UriHostNameType.Dns || !d.Contains('.'))
            {
                logger.LogWarning("Ignoring invalid SearXNG:AllowedDomains entry (length {Length}).", (entry ?? "").Length);
                continue;
            }
            if (!result.Contains(d)) result.Add(d);
        }
        return [.. result];
    }

    private sealed record SearXNGResponse(
        [property: JsonPropertyName("results")] List<SearXNGRaw>? Results);

    private sealed record SearXNGRaw(
        [property: JsonPropertyName("title")] string? Title,
        [property: JsonPropertyName("url")] string? Url,
        [property: JsonPropertyName("content")] string? Content);
}