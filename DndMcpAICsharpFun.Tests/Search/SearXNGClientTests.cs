using System.Collections.Concurrent;
using System.Diagnostics;
using System.Net;
using System.Text;

using DndMcpAICsharpFun.Extensions;
using DndMcpAICsharpFun.Features.Search;

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace DndMcpAICsharpFun.Tests.Search;

internal sealed class FakeMessageHandler(string json, HttpStatusCode status = HttpStatusCode.OK)
    : HttpMessageHandler
{
    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        return Task.FromResult(new HttpResponseMessage(status)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        });
    }
}

public sealed class SearXNGClientTests
{
    private static SearXNGClient Build(string json, HttpStatusCode status = HttpStatusCode.OK,
        string[]? allowedDomains = null)
    {
        var handler = new FakeMessageHandler(json, status);
        var http = new HttpClient(handler) { BaseAddress = new Uri("http://searxng:8080") };
        var opts = Options.Create(new SearXNGOptions
        {
            Url = "http://searxng:8080",
            MaxResults = 5,
            AllowedDomains = allowedDomains ?? ["dndbeyond.com", "5etools.com"]
        });
        return new SearXNGClient(http, opts, NullLogger<SearXNGClient>.Instance);
    }

    private static string MakeJson(params (string title, string url, string content)[] results)
    {
        var items = string.Join(",", results.Select(r =>
            $$"""{"title":"{{r.title}}","url":"{{r.url}}","content":"{{r.content}}"}"""));
        return $$"""{"results":[{{items}}]}""";
    }

    [Fact]
    public async Task SearchAsync_ReturnsMatchingDomainResults()
    {
        var json = MakeJson(
            ("Fireball", "https://dndbeyond.com/spells/fireball", "8d6 fire damage"),
            ("Some Blog", "https://randomblog.com/fireball", "random post"),
            ("Evil Site", "https://evil.com?ref=dndbeyond.com", "phishing attempt"));
        var client = Build(json);

        var results = await client.SearchAsync("fireball", CancellationToken.None);

        Assert.Single(results);
        Assert.Equal("Fireball", results[0].Title);
        Assert.Equal("https://dndbeyond.com/spells/fireball", results[0].Url);
        Assert.Equal("8d6 fire damage", results[0].Snippet);
    }

    [Fact]
    public async Task The_Cosmere_search_keeps_to_its_own_sites()
    {
        var client = Build(MakeJson(
            ("A", "https://coppermind.net/a", ""),
            ("B", "https://dndbeyond.com/b", "")));

        var results = await client.SearchCosmereAsync("made up", CancellationToken.None);

        Assert.Equal("A", Assert.Single(results).Title);
    }

    private sealed class Lines : ILoggerProvider, ILogger
    {
        public ConcurrentQueue<string> All { get; } = new();
        public ILogger CreateLogger(string categoryName) => this;
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
        public bool IsEnabled(LogLevel logLevel) => true;
        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception,
            Func<TState, Exception?, string> formatter) => All.Enqueue($"{formatter(state, exception)} {exception}");
        public void Dispose() { }
    }

    // What the model asks can quote a book, so the Cosmere tab's web search writes it nowhere. A real server, since
    // the HTTP client's own span exists only with a real handler.
    [Fact]
    public async Task The_Cosmere_web_query_is_in_no_log_and_no_span()
    {
        var builder = WebApplication.CreateSlimBuilder();
        builder.Logging.ClearProviders();
        builder.WebHost.UseUrls("http://127.0.0.1:0");
        await using var server = builder.Build();
        var calls = 0;
        server.MapGet("/search", () => Interlocked.Increment(ref calls) == 1
            ? Results.StatusCode(500)
            : Results.Text("""{"results":[]}""", "application/json"));
        await server.StartAsync(TestContext.Current.CancellationToken);

        var lines = new Lines();
        var spans = new ConcurrentQueue<string>();
        using var listener = new ActivityListener
        {
            ShouldListenTo = source => source.Name == "System.Net.Http",
            Sample = (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllDataAndRecorded,
            ActivityStopped = a => spans.Enqueue(
                a.DisplayName + " " + string.Join(' ', a.TagObjects.Select(t => $"{t.Key}={t.Value}"))),
        };
        ActivitySource.AddActivityListener(listener);
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["SearXNG:Url"] = server.Urls.First() })
            .Build();
        var services = new ServiceCollection();
        services.AddSingleton<IConfiguration>(configuration);
        services.AddLogging(b => b.SetMinimumLevel(LogLevel.Trace).AddProvider(lines));
        services.AddWebSearch(configuration);
        await using var provider = services.BuildServiceProvider();

        await provider.GetRequiredService<SearXNGClient>()
            .SearchCosmereAsync("zanzibar", TestContext.Current.CancellationToken);

        Assert.NotEmpty(lines.All);
        Assert.NotEmpty(spans);
        Assert.DoesNotContain(lines.All, l => l.Contains("zanzibar"));
        Assert.DoesNotContain(spans, s => s.Contains("zanzibar"));
    }

    [Fact]
    public async Task SearchAsync_ReturnsEmpty_OnHttpFailure()
    {
        var client = Build("{}", HttpStatusCode.ServiceUnavailable);

        var results = await client.SearchAsync("fireball", CancellationToken.None);

        Assert.Empty(results);
    }

    private sealed class Throwing(Exception ex) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct) =>
            throw ex;
    }

    [Fact]
    public async Task SearchAsync_TimeoutRejected_IsHandledLikeAnHttpClientTimeout()
    {
        var http = new HttpClient(new Throwing(new Polly.Timeout.TimeoutRejectedException("per-try timeout")))
        { BaseAddress = new Uri("http://searxng:8080") };
        var client = new SearXNGClient(http, Options.Create(new SearXNGOptions { Url = "http://searxng:8080" }),
            NullLogger<SearXNGClient>.Instance);
        var timeoutClient = new SearXNGClient(
            new HttpClient(new Throwing(new TaskCanceledException("timeout"))) { BaseAddress = new Uri("http://searxng:8080") },
            Options.Create(new SearXNGOptions { Url = "http://searxng:8080" }), NullLogger<SearXNGClient>.Instance);

        // Today an HttpClient timeout (TaskCanceledException) propagates; the Polly timeout must do the same.
        await Assert.ThrowsAsync<TaskCanceledException>(() => timeoutClient.SearchAsync("x", CancellationToken.None));
        await Assert.ThrowsAsync<Polly.Timeout.TimeoutRejectedException>(() => client.SearchAsync("x", CancellationToken.None));
    }

    // ---- per-site search ----

    private sealed class Recording(Func<string, string> bodyFor) : HttpMessageHandler
    {
        public List<string> Queries { get; } = [];
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            ct.ThrowIfCancellationRequested();
            var q = Uri.UnescapeDataString(
                request.RequestUri!.Query.TrimStart('?').Split('&')
                    .First(p => p.StartsWith("q=")).Substring(2));
            lock (Queries) Queries.Add(q);
            var body = bodyFor(q);
            if (body == "FAIL") throw new HttpRequestException("boom");
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(body, Encoding.UTF8, "application/json")
            });
        }
    }

    private static (SearXNGClient Client, Recording Handler) BuildRecording(
        Func<string, string> bodyFor, string[] domains, int max = 5)
    {
        var handler = new Recording(bodyFor);
        var http = new HttpClient(handler) { BaseAddress = new Uri("http://searxng:8080") };
        var opts = Options.Create(new SearXNGOptions { MaxResults = max, AllowedDomains = domains });
        return (new SearXNGClient(http, opts, NullLogger<SearXNGClient>.Instance), handler);
    }

    private static string SiteBody(string q) => q.Contains("site:a.com")
        ? MakeJson(("A1", "https://a.com/1", "x"), ("A2", "https://a.com/2", "x"))
        : q.Contains("site:b.com")
            ? MakeJson(("B1", "https://www.b.com/1", "x"), ("B2", "https://b.com/2", "x"))
            : MakeJson();

    [Fact]
    public async Task SearchAsync_QueriesEachSiteAndInterleavesByRank()
    {
        var (client, handler) = BuildRecording(SiteBody, ["a.com", "b.com"]);

        var results = await client.SearchAsync("fireball", CancellationToken.None);

        Assert.Equal(["fireball site:a.com", "fireball site:b.com"], handler.Queries.Order().ToArray());
        Assert.Equal(["A1", "B1", "A2", "B2"], results.Select(r => r.Title).ToArray());

        var (capped, _) = BuildRecording(SiteBody, ["a.com", "b.com"], max: 3);
        results = await capped.SearchAsync("q", CancellationToken.None);
        Assert.Equal(["A1", "B1", "A2"], results.Select(r => r.Title).ToArray());
    }

    [Fact]
    public async Task SearchAsync_DropsDuplicateUrlsAndForeignHosts()
    {
        var (client, _) = BuildRecording(q => MakeJson(
            ("Same", "https://a.com/1", "x"),
            ("Foreign", "https://other.com/1", "x")), ["a.com", "b.com"]);

        var results = await client.SearchAsync("q", CancellationToken.None);

        Assert.Equal(["Same"], results.Select(r => r.Title).ToArray());
    }

    [Fact]
    public async Task SearchAsync_FailingSite_DoesNotSinkTheOthers()
    {
        var (client, _) = BuildRecording(
            q => q.Contains("site:a.com") ? "FAIL" : SiteBody(q), ["a.com", "b.com"]);

        var results = await client.SearchAsync("q", CancellationToken.None);

        Assert.Equal(["B1", "B2"], results.Select(r => r.Title).ToArray());
    }

    [Fact]
    public async Task SearchAsync_EmptyList_RunsOneUnscopedQuery()
    {
        var (client, handler) = BuildRecording(
            _ => MakeJson(("T", "https://anywhere.org/x", "c")), []);

        var results = await client.SearchAsync("fireball", CancellationToken.None);

        Assert.Equal(["fireball"], handler.Queries.ToArray());
        Assert.Single(results);
    }

    [Fact]
    public async Task SearchAsync_NormalisesDomainEntries()
    {
        var (client, handler) = BuildRecording(_ => MakeJson(),
            ["https://www.RPGBot.net/2024-dnd/", "  ", "not a domain!", "rpgbot.net"]);

        await client.SearchAsync("q", CancellationToken.None);

        Assert.Equal(["q site:rpgbot.net"], handler.Queries.ToArray());
    }

    [Fact]
    public async Task SearchAsync_PerSite_KeepsEnginesParameter()
    {
        string? seen = null;
        var handler = new Recording(_ => MakeJson());
        var http = new HttpClient(new Spy(handler, u => seen = u)) { BaseAddress = new Uri("http://searxng:8080") };
        var client = new SearXNGClient(http,
            Options.Create(new SearXNGOptions { AllowedDomains = ["a.com"] }), NullLogger<SearXNGClient>.Instance);

        await client.SearchAsync("q", CancellationToken.None, engines: "duckduckgo");

        Assert.Contains("engines=duckduckgo", seen);
    }

    private sealed class Spy(HttpMessageHandler inner, Action<string> onUrl) : DelegatingHandler(inner)
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            onUrl(request.RequestUri!.ToString());
            return base.SendAsync(request, ct);
        }
    }
}
