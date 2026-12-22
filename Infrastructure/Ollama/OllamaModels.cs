using System.Net.Http.Json;
using System.Text.Json.Serialization;

namespace DndMcpAICsharpFun.Infrastructure.Ollama;

/// <summary>The models Ollama holds on the graphics card.</summary>
public interface IOllamaModels
{
    /// <summary>Returns when Ollama has no model loaded. <paramref name="ct"/> bounds the wait.</summary>
    Task UnloadAllAsync(CancellationToken ct);
}

public sealed class OllamaModels(IHttpClientFactory clients, TimeProvider time) : IOllamaModels
{
    /// <summary>The HTTP client for this class only; it does not wait for the turn.</summary>
    public const string ClientName = "gpu-turn";

    private static readonly TimeSpan AskAgainAfter = TimeSpan.FromMilliseconds(500);

    public async Task UnloadAllAsync(CancellationToken ct)
    {
        using var client = clients.CreateClient(ClientName);
        while (true)
        {
            var loaded = await client.GetFromJsonAsync<Running>("api/ps", ct);
            if (loaded?.Models is not { Count: > 0 } models)
                return;

            foreach (var model in models)
            {
                using var response = await client.PostAsJsonAsync("api/generate", new Unload(model.Name, 0), ct);
                response.EnsureSuccessStatusCode();
            }

            // A model that is still answering stays listed until its answer ends.
            await Task.Delay(AskAgainAfter, time, ct);
        }
    }

    private sealed record Running([property: JsonPropertyName("models")] IReadOnlyList<Model>? Models);

    private sealed record Model([property: JsonPropertyName("name")] string Name);

    private sealed record Unload(
        [property: JsonPropertyName("model")] string Model,
        [property: JsonPropertyName("keep_alive")] int KeepAlive);
}
