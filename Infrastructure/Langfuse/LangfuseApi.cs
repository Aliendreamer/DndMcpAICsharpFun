using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

using zborek.Langfuse.Client;
using zborek.Langfuse.Models.Core;
using zborek.Langfuse.Models.Dataset;
using zborek.Langfuse.Models.Score;
using zborek.Langfuse.Models.Trace;

namespace DndMcpAICsharpFun.Infrastructure.Langfuse;

/// <summary>
/// Langfuse API calls. Scores, datasets, dataset items and trace delete go through the zborek SDK client;
/// the SDK has no observation list and no dataset-run-item call, so those two use our own <see cref="HttpClient"/>
/// against the public REST API (Basic auth, public key and secret key).
/// </summary>
public sealed class LangfuseApi(ILangfuseClient sdk, HttpClient http) : ILangfuseApi
{
    public const string ClientName = "langfuse-rest";
    private const int PageSize = 1000;
    private const int MaxIterations = 100;

    public Task ScoreAsync(string traceId, string name, double value, CancellationToken ct, string? observationId = null) =>
        sdk.CreateScoreAsync(new ScoreCreateRequest { TraceId = traceId, ObservationId = observationId, Name = name, Value = value, DataType = ScoreDataType.Numeric }, ct);

    public Task ScoreAsync(string traceId, string name, string category, CancellationToken ct, string? observationId = null) =>
        sdk.CreateScoreAsync(new ScoreCreateRequest { TraceId = traceId, ObservationId = observationId, Name = name, Value = category, DataType = ScoreDataType.Categorical }, ct);

    public async Task UpsertDatasetItemAsync(string dataset, string itemId, string input, string? expected, CancellationToken ct)
    {
        // Creating a dataset that already exists is an upsert on Langfuse's side.
        await sdk.CreateDatasetAsync(new CreateDatasetRequest { Name = dataset }, ct);
        await sdk.CreateDatasetItemAsync(new CreateDatasetItemRequest { DatasetName = dataset, Id = itemId, Input = input, ExpectedOutput = expected }, ct);
    }

    public async Task<string?> GetDatasetIdAsync(string name, CancellationToken ct)
    {
        try
        {
            return (await sdk.GetDatasetAsync(name, ct)).Id;
        }
        catch (LangfuseApiException ex) when (ex.StatusCode == (int)HttpStatusCode.NotFound)
        {
            return null;
        }
    }

    public async Task<int> DeleteTracesOlderThanAsync(DateTimeOffset cutoff, CancellationToken ct)
    {
        // Langfuse v4 (events_only) has no trace list, so old traces are found through the v2 observations list
        // (cursor paging, newest first; many observations share a trace, so ids are de-duplicated). All ids are
        // collected first, then deleted in batches: Langfuse deletes asynchronously, so deleting while paging could
        // shift what the list returns. Whatever is left past the page cap is picked up by the next daily run.
        var ids = new List<string>();
        var seen = new HashSet<string>();
        var to = Uri.EscapeDataString(cutoff.UtcDateTime.ToString("O"));
        string? cursor = null;
        for (var i = 0; i < MaxIterations; i++)
        {
            var url = $"/api/public/v2/observations?toStartTime={to}&limit={PageSize}&fields=core";
            if (cursor is not null)
            {
                url += $"&cursor={Uri.EscapeDataString(cursor)}";
            }

            using var response = await http.GetAsync(url, ct);
            response.EnsureSuccessStatusCode();
            using var doc = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync(ct), cancellationToken: ct);
            foreach (var o in doc.RootElement.GetProperty("data").EnumerateArray())
            {
                if (o.TryGetProperty("traceId", out var t) && t.GetString() is { Length: > 0 } id && seen.Add(id))
                {
                    ids.Add(id);
                }
            }

            cursor = doc.RootElement.TryGetProperty("meta", out var meta) && meta.ValueKind == JsonValueKind.Object
                && meta.TryGetProperty("cursor", out var c) && c.ValueKind == JsonValueKind.String
                ? c.GetString()
                : null;
            if (string.IsNullOrEmpty(cursor))
            {
                break;
            }
        }

        foreach (var batch in ids.Chunk(PageSize))
        {
            await sdk.DeleteTraceManyAsync(new DeleteTraceManyRequest { TraceIds = batch }, ct);
        }

        return ids.Count;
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
