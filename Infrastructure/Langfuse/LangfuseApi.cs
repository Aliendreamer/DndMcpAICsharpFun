using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

using zborek.Langfuse.Client;
using zborek.Langfuse.Models.Dataset;
using zborek.Langfuse.Models.Score;
using zborek.Langfuse.Models.Trace;

namespace DndMcpAICsharpFun.Infrastructure.Langfuse;

/// <summary>
/// Langfuse API calls. Scores, datasets, dataset items and trace delete go through the zborek SDK client;
/// the SDK has no trace list and no dataset-run-item call, so those two use our own <see cref="HttpClient"/>
/// against the public REST API (Basic auth, public key and secret key).
/// </summary>
public sealed class LangfuseApi(ILangfuseClient sdk, HttpClient http) : ILangfuseApi
{
    public const string ClientName = "langfuse-rest";
    private const int PageSize = 100;
    private const int MaxIterations = 100;

    public Task ScoreAsync(string traceId, string name, double value, CancellationToken ct) =>
        sdk.CreateScoreAsync(new ScoreCreateRequest { TraceId = traceId, Name = name, Value = value, DataType = ScoreDataType.Numeric }, ct);

    public Task ScoreAsync(string traceId, string name, string category, CancellationToken ct) =>
        sdk.CreateScoreAsync(new ScoreCreateRequest { TraceId = traceId, Name = name, Value = category, DataType = ScoreDataType.Categorical }, ct);

    public async Task UpsertDatasetItemAsync(string dataset, string itemId, string input, string? expected, CancellationToken ct)
    {
        // Creating a dataset that already exists is an upsert on Langfuse's side.
        await sdk.CreateDatasetAsync(new CreateDatasetRequest { Name = dataset }, ct);
        await sdk.CreateDatasetItemAsync(new CreateDatasetItemRequest { DatasetName = dataset, Id = itemId, Input = input, ExpectedOutput = expected }, ct);
    }

    public async Task LinkDatasetRunItemAsync(string dataset, string runName, string itemId, string traceId, CancellationToken ct)
    {
        // Langfuse resolves the dataset from the item id, so the dataset name is not sent.
        using var response = await http.PostAsJsonAsync("/api/public/dataset-run-items", new { runName, datasetItemId = itemId, traceId }, ct);
        response.EnsureSuccessStatusCode();
    }

    public async Task<int> DeleteTracesOlderThanAsync(DateTimeOffset cutoff, CancellationToken ct)
    {
        // Langfuse deletes asynchronously, so page 1 can repeat ids already sent: skip them and stop when a page has
        // nothing new; whatever is still left is picked up by the next daily run.
        var sent = new HashSet<string>();
        var to = Uri.EscapeDataString(cutoff.UtcDateTime.ToString("O"));
        for (var i = 0; i < MaxIterations; i++)
        {
            using var response = await http.GetAsync($"/api/public/traces?toTimestamp={to}&limit={PageSize}&page=1&fields=core", ct);
            response.EnsureSuccessStatusCode();
            using var doc = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync(ct), cancellationToken: ct);
            var fresh = doc.RootElement.GetProperty("data").EnumerateArray()
                .Select(t => t.GetProperty("id").GetString()!)
                .Where(sent.Add)
                .ToArray();
            if (fresh.Length == 0)
            {
                break;
            }

            await sdk.DeleteTraceManyAsync(new DeleteTraceManyRequest { TraceIds = fresh }, ct);
        }

        return sent.Count;
    }

    /// <summary>Sets the base address and Basic auth header on the REST client.</summary>
    public static void Configure(HttpClient client, LangfuseOptions options)
    {
        if (!string.IsNullOrWhiteSpace(options.ApiUrl))
        {
            client.BaseAddress = new Uri(options.ApiUrl);
        }

        var token = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{options.PublicKey}:{options.SecretKey}"));
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", token);
    }
}
