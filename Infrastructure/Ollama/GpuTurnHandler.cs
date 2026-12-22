namespace DndMcpAICsharpFun.Infrastructure.Ollama;

/// <summary>
/// Makes a request that loads a model wait for its turn on the graphics card. Register it before the resilience
/// handler, so the wait is outside the retry, the breaker and the per-try timeout.
/// </summary>
public sealed class GpuTurnHandler(GpuTurn turn) : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        if (!LoadsAModel(request.RequestUri))
            return await base.SendAsync(request, cancellationToken);

        // Held until the response headers, not for the body: Ollama unloads a model only when its running answers
        // have ended, and OllamaModels waits until /api/ps lists none, so a streamed answer is safe without a lease.
        using var lease = await turn.EnterAsync(cancellationToken);
        return await base.SendAsync(request, cancellationToken);
    }

    // The end of the path, so a base address with a path prefix matches too. Only /health's and /api/ps's kind pass.
    private static bool LoadsAModel(Uri? uri)
    {
        if (uri is not { IsAbsoluteUri: true })
            return false;
        var path = uri.AbsolutePath.TrimEnd('/');
        return path.EndsWith("/api/chat", StringComparison.OrdinalIgnoreCase)
            || path.EndsWith("/api/generate", StringComparison.OrdinalIgnoreCase)
            || path.EndsWith("/api/embed", StringComparison.OrdinalIgnoreCase)
            || path.EndsWith("/api/embeddings", StringComparison.OrdinalIgnoreCase)
            || path.Contains("/v1/", StringComparison.OrdinalIgnoreCase);
    }
}
