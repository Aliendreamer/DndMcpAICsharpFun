using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DndMcpAICsharpFun.Features.Maps.Generation;

/// <summary>A picture ComfyUI holds, as its history names it.</summary>
public sealed record ComfyImage(
    [property: JsonPropertyName("filename")] string Filename,
    [property: JsonPropertyName("subfolder")] string Subfolder,
    [property: JsonPropertyName("type")] string Type);

/// <summary>
/// The image server's API. Its answers can hold the description, so none of them is logged or put into an exception.
/// Every call is bounded by its token only.
/// </summary>
public sealed class ComfyUiClient(IHttpClientFactory clients, TimeProvider time)
{
    public const string ClientName = "comfyui";

    // The nodes of the workflow whose inputs a drawing sets.
    private const string TextNode = "27";
    private const string SamplerNode = "3";
    private const string SizeNode = "13";

    private const long MemoryMargin = 512L * 1024 * 1024;

    private static readonly TimeSpan HealthLimit = TimeSpan.FromSeconds(5);
    private static readonly TimeSpan MemoryLimit = TimeSpan.FromSeconds(10);
    private static readonly TimeSpan LookAgainAfter = TimeSpan.FromMilliseconds(500);

    private static readonly JsonElement Workflow = ReadWorkflow();

    public async Task<bool> IsUpAsync(CancellationToken ct)
    {
        using var limit = new CancellationTokenSource(HealthLimit, time);
        using var both = CancellationTokenSource.CreateLinkedTokenSource(ct, limit.Token);
        try
        {
            using var client = Client();
            using var response = await client.GetAsync("queue", both.Token);
            return response.IsSuccessStatusCode;
        }
        catch (Exception e) when (e is HttpRequestException or OperationCanceledException && !ct.IsCancellationRequested)
        {
            return false;
        }
    }

    /// <summary>Queues one drawing under <paramref name="promptId"/>, so that it can be taken back even unanswered.</summary>
    /// <returns>The id the server gave it.</returns>
    public async Task<string> QueueAsync(
        string promptId, string text, long seed, int width, int height, CancellationToken ct)
    {
        var workflow = JsonObject.Create(Workflow)!;
        workflow[TextNode]!["inputs"]!["text"] = text;
        workflow[SamplerNode]!["inputs"]!["seed"] = seed;
        workflow[SizeNode]!["inputs"]!["width"] = width;
        workflow[SizeNode]!["inputs"]!["height"] = height;

        using var client = Client();
        using var response = await client.PostAsJsonAsync(
            "prompt", new JsonObject { ["prompt"] = workflow, ["prompt_id"] = promptId }, ct);
        response.EnsureSuccessStatusCode();
        var queued = await response.Content.ReadFromJsonAsync<Queued>(ct);
        return queued?.PromptId ?? throw new InvalidOperationException("The image server gave no id.");
    }

    /// <summary>Waits until the drawing has ended.</summary>
    /// <returns>The picture, or null when the server says the drawing failed.</returns>
    public async Task<ComfyImage?> WaitAsync(string promptId, CancellationToken ct)
    {
        using var client = Client();
        while (true)
        {
            var history = await client.GetFromJsonAsync<Dictionary<string, Entry>>(
                $"history/{Uri.EscapeDataString(promptId)}", ct);
            if (history is not null && history.TryGetValue(promptId, out var entry))
            {
                return entry.Status?.Outcome == "success"
                    ? entry.Outputs?.Values.SelectMany(o => o.Images ?? []).FirstOrDefault()
                    : null;
            }

            await Task.Delay(LookAgainAfter, time, ct);
        }
    }

    /// <summary>The picture's bytes; more than an upload may have is refused.</summary>
    public async Task<byte[]> ReadAsync(ComfyImage image, CancellationToken ct)
    {
        using var client = Client();
        client.MaxResponseContentBufferSize = MapImages.MaxBytes;
        return await client.GetByteArrayAsync(
            $"view?filename={Uri.EscapeDataString(image.Filename)}&subfolder={Uri.EscapeDataString(image.Subfolder)}"
            + $"&type={Uri.EscapeDataString(image.Type)}", ct);
    }

    /// <summary>Takes a drawing back, whether it waits or runs.</summary>
    public async Task StopAsync(string promptId, CancellationToken ct)
    {
        await PostAsync("queue", new { delete = new[] { promptId } }, ct);
        await PostAsync("interrupt", new { prompt_id = promptId }, ct);
    }

    /// <summary>Removes the drawing, and with it the description, from the server's history.</summary>
    public Task ForgetAsync(string promptId, CancellationToken ct) =>
        PostAsync("history", new { delete = new[] { promptId } }, ct);

    public async Task<long> FreeMemoryAsync(CancellationToken ct)
    {
        using var client = Client();
        var stats = await client.GetFromJsonAsync<Stats>("system_stats", ct);
        return stats?.Devices is [var device, ..]
            ? device.VramFree
            : throw new InvalidOperationException("The image server names no graphics card.");
    }

    /// <summary>
    /// Tells the server to unload its models and waits, for 10 seconds at most, until the card has about as much free
    /// memory as <paramref name="freeBefore"/>. The server only notes the request and answers at once.
    /// </summary>
    /// <returns>False when the memory did not come back in time.</returns>
    public async Task<bool> FreeAsync(long freeBefore, CancellationToken ct)
    {
        await PostAsync("free", new { unload_models = true, free_memory = true }, ct);
        var asked = time.GetTimestamp();
        while (await FreeMemoryAsync(ct) < freeBefore - MemoryMargin)
        {
            if (time.GetElapsedTime(asked) >= MemoryLimit) return false;
            await Task.Delay(LookAgainAfter, time, ct);
        }

        return true;
    }

    private HttpClient Client() => clients.CreateClient(ClientName);

    private async Task PostAsync<T>(string path, T body, CancellationToken ct)
    {
        using var client = Client();
        using var response = await client.PostAsJsonAsync(path, body, ct);
        response.EnsureSuccessStatusCode();
    }

    private static JsonElement ReadWorkflow()
    {
        using var stream = typeof(ComfyUiClient).Assembly.GetManifestResourceStream("z-image-turbo.json")
            ?? throw new InvalidOperationException("The workflow is not in the assembly.");
        using var document = JsonDocument.Parse(stream);
        return document.RootElement.Clone();
    }

    private sealed record Queued([property: JsonPropertyName("prompt_id")] string? PromptId);

    private sealed record Entry(
        [property: JsonPropertyName("status")] Status? Status,
        [property: JsonPropertyName("outputs")] Dictionary<string, Output>? Outputs);

    private sealed record Status([property: JsonPropertyName("status_str")] string? Outcome);

    private sealed record Output([property: JsonPropertyName("images")] IReadOnlyList<ComfyImage>? Images);

    private sealed record Stats([property: JsonPropertyName("devices")] IReadOnlyList<Device>? Devices);

    private sealed record Device([property: JsonPropertyName("vram_free")] long VramFree);
}
