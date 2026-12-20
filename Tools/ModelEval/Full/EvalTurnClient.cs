using System.Net.Http.Json;
using System.Text.Json;

using DndMcpAICsharpFun.Features.Eval.Runner;

namespace DndMcpAICsharpFun.Tools.ModelEval.Full;

/// <summary>HTTP client for the host's POST /admin/eval/turn endpoint.</summary>
internal sealed class EvalTurnClient : IEvalTurnClient
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);
    private readonly HttpClient _http;
    private readonly string _adminKey;

    public EvalTurnClient(HttpClient http, string adminKey)
    {
        _http = http;
        _adminKey = adminKey;
        // A turn can take two model calls, and a long think near 180 seconds.
        _http.Timeout = TimeSpan.FromSeconds(300);
    }

    public async Task<TurnDto> RunAsync(string prompt, CancellationToken ct, IReadOnlyList<(string Role, string Text)>? history = null, EvalTurnTag? tag = null)
    {
        var messages = history?.Select(m => new { role = m.Role, text = m.Text }).ToList();
        using var req = new HttpRequestMessage(HttpMethod.Post, "/admin/eval/turn")
        {
            Content = JsonContent.Create(new { prompt, messages, userId = (long?)null, allowWebSearch = false, session = tag?.Session, caseId = tag?.CaseId, set = tag?.Set }, options: Json),
        };
        req.Headers.Add("X-Admin-Api-Key", _adminKey);

        using var resp = await _http.SendAsync(req, ct);
        if (!resp.IsSuccessStatusCode)
        {
            var body = await resp.Content.ReadAsStringAsync(ct);
            throw new HttpRequestException(
                $"HTTP {(int)resp.StatusCode} {resp.ReasonPhrase}: {Truncate(body)}", null, resp.StatusCode);
        }

        var dto = await resp.Content.ReadFromJsonAsync<TurnDto>(Json, ct);
        return dto ?? throw new JsonException("Empty eval turn response body.");
    }

    private static string Truncate(string s) => s.Length <= 300 ? s : s[..300];
}