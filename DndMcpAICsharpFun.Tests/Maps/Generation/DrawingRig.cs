using System.Collections.Concurrent;
using System.Net;
using System.Text;
using System.Text.Json.Nodes;

using DndMcpAICsharpFun.Extensions;
using DndMcpAICsharpFun.Features.Maps;
using DndMcpAICsharpFun.Features.Maps.Generation;
using DndMcpAICsharpFun.Infrastructure.Ollama;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

using SkiaSharp;

namespace DndMcpAICsharpFun.Tests.Maps.Generation;

/// <summary>The fake Ollama and ComfyUI servers. Every request is recorded, in order, in one list.</summary>
internal sealed class FakeServers : HttpMessageHandler
{
    public const string Ollama = "ollama.test";
    public const string Comfy = "comfy.test";

    private const long Mebibyte = 1024 * 1024;

    private readonly ConcurrentQueue<string> _calls = new();
    private bool _loaded = true;

    /// <summary>
    /// For a test with a clock of its own: unloading a model waits on that clock, so there must be none to unload.
    /// </summary>
    public bool NothingLoaded { set => _loaded = !value; }
    private int _ids;

    public IReadOnlyList<string> Calls => [.. _calls];

    public IEnumerable<string> ComfyCalls => Calls.Where(c => c.StartsWith("comfy ", StringComparison.Ordinal));

    /// <summary>The workflows that were queued.</summary>
    public ConcurrentQueue<JsonNode> Workflows { get; } = new();

    /// <summary>Completes at the first look into the history.</summary>
    public TaskCompletionSource Drawing { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);

    public bool Down { get; set; }

    /// <summary>Set: every request to ComfyUI from now on finds no server.</summary>
    public bool Died { get; set; }

    public string? QueueRefusal { get; set; }

    /// <summary>What <c>GET /view</c> answers; null: a picture of the asked size.</summary>
    public byte[]? View { get; set; }

    /// <summary>What <c>GET /history/{id}</c> answers; null: finished well.</summary>
    public Func<string, string>? HistoryAnswer { get; set; }

    /// <summary>The free memory the next looks find, in MiB; the last one stays.</summary>
    public Queue<long> FreeMiB { get; } = new([7000]);

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
    {
        var uri = request.RequestUri!;
        var path = uri.AbsolutePath;
        var body = request.Content is null ? "" : await request.Content.ReadAsStringAsync(ct);
        var who = uri.Host == Ollama ? "ollama" : "comfy";
        _calls.Enqueue($"{who} {request.Method} {path}");
        ct.ThrowIfCancellationRequested();
        if (uri.Host == Ollama) return OllamaAnswer(path);
        if (Down || Died) throw new HttpRequestException("connection refused");

        if (path == "/queue") return Json("{}");
        if (path == "/interrupt" || path == "/free") return Json("{}");
        if (path == "/system_stats")
        {
            var free = FreeMiB.Count > 1 ? FreeMiB.Dequeue() : FreeMiB.Peek();
            return Json($$"""{"devices":[{"vram_free":{{free * Mebibyte}}}]}""");
        }
        if (path == "/prompt")
        {
            if (QueueRefusal is { } refusal) return Json(refusal, HttpStatusCode.BadRequest);
            var sent = JsonNode.Parse(body)!;
            Workflows.Enqueue(sent["prompt"]!);
            var id = sent["prompt_id"]?.GetValue<string>() ?? $"job{Interlocked.Increment(ref _ids)}";
            return Json($$"""{"prompt_id":"{{id}}"}""");
        }
        if (path == "/history") return Json("{}");
        if (path.StartsWith("/history/", StringComparison.Ordinal))
        {
            var id = path["/history/".Length..];
            Drawing.TrySetResult();
            return Json(HistoryAnswer?.Invoke(id) ?? Done(id));
        }
        if (path == "/view") return new HttpResponseMessage { Content = new ByteArrayContent(View ?? Picture()) };
        return new HttpResponseMessage(HttpStatusCode.NotFound);
    }

    public static string Done(string id) =>
        History(id, """{"status_str":"success"}""",
            """{"9":{"images":[{"filename":"a b.png","subfolder":"","type":"temp"}]}}""");

    public static string Failed(string id, string message = "boom") =>
        History(id, $$"""{"status_str":"error","messages":["{{message}}"]}""", "{}");

    private static string History(string id, string status, string outputs) =>
        "{\"" + id + "\":{\"status\":" + status + ",\"outputs\":" + outputs + "}}";

    private HttpResponseMessage OllamaAnswer(string path)
    {
        if (path == "/api/ps") return Json(_loaded ? """{"models":[{"name":"qwen"}]}""" : """{"models":[]}""");
        _loaded = false;
        return Json("{}");
    }

    private static HttpResponseMessage Json(string body, HttpStatusCode status = HttpStatusCode.OK) =>
        new(status) { Content = new StringContent(body, Encoding.UTF8, "application/json") };

    private byte[] Picture()
    {
        var size = Workflows.Last()["13"]!["inputs"]!;
        using var bitmap = new SKBitmap(size["width"]!.GetValue<int>(), size["height"]!.GetValue<int>());
        bitmap.Erase(SKColors.Olive);
        using var png = bitmap.Encode(SKEncodedImageFormat.Png, 100);
        return png.ToArray();
    }
}

internal sealed class AllLogs : ILoggerProvider
{
    private readonly ConcurrentQueue<(string Category, string Line)> _lines = new();

    public IReadOnlyList<(string Category, string Line)> Lines => [.. _lines];

    public ILogger CreateLogger(string categoryName) => new Sink(this, categoryName);

    public void Dispose() { }

    private sealed class Sink(AllLogs owner, string category) : ILogger
    {
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull
        {
            owner._lines.Enqueue((category, state.ToString() ?? ""));
            return null;
        }

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception,
            Func<TState, Exception?, string> formatter) =>
            owner._lines.Enqueue((category, $"{formatter(state, exception)} {exception}"));
    }
}

internal sealed class FakeMapService : IMapService
{
    public string? Refusal { get; set; }

    public bool StorageConfigured => true;

    public Task<string?> WhyNotAddAsync(long userId, CancellationToken ct) => Task.FromResult(Refusal);

    public Task<string?> UploadAsync(long userId, string name, byte[] file, CancellationToken ct) =>
        throw new NotSupportedException();

    public Task<string?> KeepAsync(long userId, string name, MapPicture picture, CancellationToken ct) =>
        throw new NotSupportedException();

    public Task<bool> DeleteAsync(long userId, long mapId, CancellationToken ct) => throw new NotSupportedException();
}

/// <summary>The registrations of the app for drawing, over fake servers, with a real turn.</summary>
internal sealed class DrawingRig : IDisposable
{
    /// <summary>The real clock, except that the half second between two looks at the image server takes 5 ms. Limits stay.</summary>
    private sealed class ShortPollClock : TimeProvider
    {
        public override ITimer CreateTimer(TimerCallback callback, object? state, TimeSpan dueTime, TimeSpan period) =>
            base.CreateTimer(callback, state, dueTime == TimeSpan.FromMilliseconds(500) ? TimeSpan.FromMilliseconds(5) : dueTime, period);
    }

    private readonly ServiceProvider _services;

    public DrawingRig(TimeProvider? clock = null, int? timeoutSeconds = null, string? baseUrl = "http://comfy.test")
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["MapGeneration:BaseUrl"] = baseUrl,
                ["MapGeneration:TimeoutSeconds"] = timeoutSeconds?.ToString(),
            })
            .Build();
        var services = new ServiceCollection();
        services.AddLogging(b => b.SetMinimumLevel(LogLevel.Trace).AddProvider(Logs));
        services.AddSingleton(clock ?? new ShortPollClock());
        services.AddDndMaps(config);
        // The last registration wins: no database for the map service.
        services.AddSingleton<IMapService>(Maps);
        services.AddSingleton(Turn);
        services.AddSingleton<IOllamaModels, OllamaModels>();
        services.AddHttpClient(OllamaModels.ClientName, c => c.BaseAddress = new Uri($"http://{FakeServers.Ollama}/"));
        services.ConfigureAll<HttpClientFactoryOptions>(o =>
            o.HttpMessageHandlerBuilderActions.Add(b => b.PrimaryHandler = Servers));
        _services = services.BuildServiceProvider();
    }

    public FakeServers Servers { get; } = new();

    public AllLogs Logs { get; } = new();

    public GpuTurn Turn { get; } = new();

    public FakeMapService Maps { get; } = new();

    public bool EvalRunning { get; set; }

    public IServiceProvider Services => _services;

    public MapGenerator Generator(IMapService? maps = null) => new(
        maps ?? Maps,
        _services.GetRequiredService<ComfyUiClient>(),
        Turn,
        new OllamaModels(_services.GetRequiredService<IHttpClientFactory>(), _services.GetRequiredService<TimeProvider>()),
        _services.GetRequiredService<MapImages>(),
        () => EvalRunning,
        _services.GetRequiredService<IOptions<MapOptions>>(),
        _services.GetRequiredService<TimeProvider>(),
        _services.GetRequiredService<ILogger<MapGenerator>>());

    public void Dispose() => _services.Dispose();
}
