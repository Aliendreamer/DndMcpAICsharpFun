namespace DndMcpAICsharpFun.Infrastructure.Ollama;

/// <summary>
/// Name of the HTTP client (and key of the <c>OllamaApiClient</c>) used only by ingestion and extraction. It has its
/// own circuit breaker, so a bulk-ingest failure storm cannot cut off the player-facing "ollama" client.
/// </summary>
public static class OllamaClientKeys
{
    public const string Ingest = "ollama-ingest";
}
