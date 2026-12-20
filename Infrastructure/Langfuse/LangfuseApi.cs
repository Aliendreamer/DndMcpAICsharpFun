using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace DndMcpAICsharpFun.Infrastructure.Langfuse;

/// <summary>
/// Our own small client for Langfuse's public REST API (Basic auth, public key and secret key).
/// Not the zborek SDK: it pins OpenTelemetry 1.15 and Microsoft.Extensions 10, and we need five calls.
/// </summary>
public sealed class LangfuseApi(HttpClient http) : ILangfuseApi
{
    public const string ClientName = "langfuse";
    private const int PageSize = 100;

    public Task ScoreAsync(string traceId, string name, double value, CancellationToken ct) =>
        PostAsync("/api/public/scores", new { traceId, name, value, dataType = "NUMERIC" }, ct);

    public Task ScoreAsync(string traceId, string name, string category, CancellationToken ct) =>
        PostAsync("/api/public/scores", new { traceId, name, value = category, dataType = "CATEGORICAL" }, ct);

    public async Task UpsertDatasetItemAsync(string dataset, string itemId, string input, string? expected, CancellationToken ct)
    {
        // Creating an existing dataset is an upsert on Langfuse's side.
        await PostAsync("/api/public/datasets", new { name = dataset }, ct);
        await PostAsync("/api/public/dataset-items", new { datasetName = dataset, id = itemId, input, expectedOutput = expected }, ct);
    }

    public Task LinkDatasetRunItemAsync(string dataset, string runName, string itemId, string traceId, CancellationToken ct) =>
        PostAsync("/api/public/dataset-run-items", new { runName, datasetItemId = itemId, traceId }, ct);

    public async Task<int> DeleteTracesOlderThanAsync(DateTimeOffset cutoff, CancellationToken ct)
    {
        var total = 0;
        var to = Uri.EscapeDataString(cutoff.UtcDateTime.ToString("O"));
        while (true)
        {
            // Always page 1: what we delete drops out of the list.
            using var response = await http.GetAsync($"/api/public/traces?toTimestamp={to}&limit={PageSize}&page=1&fields=core", ct);
            response.EnsureSuccessStatusCode();
            using var doc = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync(ct), cancellationToken: ct);
            var ids = doc.RootElement.GetProperty("data").EnumerateArray()
                .Select(t => t.GetProperty("id").GetString()!)
                .ToList();
            if (ids.Count == 0)
            {
                return total;
            }

            using var delete = new HttpRequestMessage(HttpMethod.Delete, "/api/public/traces")
            {
                Content = JsonContent.Create(new { traceIds = ids }),
            };
            using var deleted = await http.SendAsync(delete, ct);
            deleted.EnsureSuccessStatusCode();
            total += ids.Count;
        }
    }

    /// <summary>Sets the base address and Basic auth header on a client.</summary>
    public static void Configure(HttpClient client, LangfuseOptions options)
    {
        if (!string.IsNullOrWhiteSpace(options.ApiUrl))
        {
            client.BaseAddress = new Uri(options.ApiUrl);
        }

        var token = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{options.PublicKey}:{options.SecretKey}"));
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", token);
    }

    private async Task PostAsync<T>(string path, T body, CancellationToken ct)
    {
        using var response = await http.PostAsJsonAsync(path, body, ct);
        response.EnsureSuccessStatusCode();
    }
}
