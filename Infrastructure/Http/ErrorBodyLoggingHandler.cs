using Microsoft.Extensions.Logging;

namespace DndMcpAICsharpFun.Infrastructure.Http;

/// <summary>
/// Logs the body of a failed response before the client throws without it: Ollama names the cause there
/// ({"error":"tool 'search_entities' not found"}) and the exception only says "500 (Internal Server Error)".
/// The body is put back, so the caller reads the same response.
/// </summary>
public sealed class ErrorBodyLoggingHandler(ILogger logger, HttpMessageHandler? inner = null)
    : DelegatingHandler(inner ?? new HttpClientHandler())
{
    /// <summary>At most this much of a failed body is logged.</summary>
    internal const int MaxLoggedChars = 1000;

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var response = await base.SendAsync(request, cancellationToken);
        if (response.IsSuccessStatusCode) return response;

        var body = await response.Content.ReadAsStringAsync(cancellationToken);
        logger.LogWarning("{Method} {Path} failed with {Status}: {Body}", request.Method, request.RequestUri?.AbsolutePath,
            (int)response.StatusCode, body.Length > MaxLoggedChars ? body[..MaxLoggedChars] : body);
        var headers = response.Content.Headers.ToList();
        response.Content = new StringContent(body);
        response.Content.Headers.Clear();
        foreach (var h in headers) response.Content.Headers.TryAddWithoutValidation(h.Key, h.Value);
        return response;
    }
}
