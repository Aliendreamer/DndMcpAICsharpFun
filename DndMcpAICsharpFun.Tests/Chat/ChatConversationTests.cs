using System.Collections.Concurrent;
using System.Diagnostics;
using System.Net;
using System.Text;

using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Extensions;
using DndMcpAICsharpFun.Features.Chat;
using DndMcpAICsharpFun.Infrastructure;
using DndMcpAICsharpFun.Tests.Persistence;
using DndMcpAICsharpFun.Tests.TestDoubles;

using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace DndMcpAICsharpFun.Tests.Chat;

/// <summary>One conversation per game, over one service.</summary>
[Collection("postgres")]
public sealed class ChatConversationTests(PostgresFixture pg) : IAsyncLifetime
{
    private readonly ChatRepository _repo = new(new TestDb(pg), TimeProvider.System);
    private readonly DndChatServiceTests _factory = new();

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    public async ValueTask InitializeAsync() => await pg.ResetAsync();

    public ValueTask DisposeAsync()
    {
        _factory.Dispose();
        return ValueTask.CompletedTask;
    }

    [Fact]
    public async Task A_games_conversation_is_neither_shown_sent_nor_cleared_with_anothers()
    {
        using var _ = pg.Session.RunAsUser(1);
        var dnd = new FakeChatClient { Reply = "d-answer" };
        var cosmere = new DndChatServiceTests.GatedChatClient("c-answer");
        var svc = _factory.CreateService(
            dnd, httpContextAccessor: DndChatServiceTests.AuthenticatedAs(1), chatRepository: _repo,
            otherSystems: [new FakeChatSystem(GameSystem.Cosmere, cosmere)]);
        await _repo.AddAsync(new ChatTurn { UserId = 1, GameSystem = GameSystem.Dnd, Role = "user", Content = "d-before" });
        await _repo.SaveNotesAsync(1, GameSystem.Dnd, "d-notes", 0);

        var answering = svc.SendAsync(GameSystem.Cosmere, "c-question", false, Ct);
        await svc.LoadHistoryAsync(GameSystem.Dnd);
        cosmere.Open();
        (await answering).Should().BeTrue();

        svc.HistoryOf(GameSystem.Cosmere).Select(m => m.Text).Should().Equal("c-question", "c-answer");
        svc.HistoryOf(GameSystem.Dnd).Select(m => m.Text).Should().Equal("d-before");
        cosmere.LastMessages!.Where(m => m.Role != ChatRole.System).Select(m => m.Text).Should().Equal("c-question");
        (await _repo.LastGameAsync(1)).Should().Be(GameSystem.Cosmere);
        (await svc.OpeningGameAsync()).Should().Be(GameSystem.Cosmere);

        await svc.SendAsync(GameSystem.Dnd, "d-question", false, Ct);
        dnd.LastMessages!.Select(m => m.Text).Should().NotContain(["c-question", "c-answer"]);

        await svc.ClearAsync(GameSystem.Cosmere);

        svc.HistoryOf(GameSystem.Cosmere).Should().BeEmpty();
        svc.HistoryOf(GameSystem.Dnd).Should().HaveCount(3);
        (await _repo.GetHistoryAsync(1, GameSystem.Cosmere)).Should().BeEmpty();
        (await _repo.GetHistoryAsync(1, GameSystem.Dnd)).Select(t => t.Content)
            .Should().Equal("d-before", "d-question", "d-answer");
        (await _repo.GetNotesAsync(1, GameSystem.Dnd))!.Notes.Should().Be("d-notes");
    }

    /// <summary>An Ollama that first asks for a tool and then answers.</summary>
    private sealed class ToolThenAnswerHandler : HttpMessageHandler
    {
        private int _calls;

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            var body = _calls++ == 0
                ? """{"model":"m","created_at":"2026-01-01T00:00:00Z","message":{"role":"assistant","content":"","tool_calls":[{"function":{"name":"quiet_lookup_tool","arguments":{}}}]},"done":true}"""
                : """{"model":"m","created_at":"2026-01-01T00:00:00Z","message":{"role":"assistant","content":"quiet-answer-text"},"done":true}""";
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(body + "\n", Encoding.UTF8, "application/x-ndjson"),
            });
        }
    }

    /// <summary>An Ollama that gives the answers it was handed, in order.</summary>
    private sealed class ScriptedHandler(params (HttpStatusCode Status, string Body)[] answers) : HttpMessageHandler
    {
        private readonly Queue<(HttpStatusCode Status, string Body)> _answers = new(answers);

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            var (status, body) = _answers.Dequeue();
            return Task.FromResult(new HttpResponseMessage(status)
            {
                Content = new StringContent(body + "\n", Encoding.UTF8, "application/x-ndjson"),
            });
        }
    }

    /// <summary>Every log line with its exception, as a sink that writes both would have it.</summary>
    private sealed class AllLogs : ILoggerProvider, ILogger
    {
        public ConcurrentQueue<string> Lines { get; } = new();

        public ILogger CreateLogger(string categoryName) => this;

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(
            LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter) =>
            Lines.Enqueue($"{formatter(state, exception)} {exception}");

        public void Dispose()
        {
        }
    }

    [Fact]
    public async Task No_error_text_of_a_quiet_game_is_in_a_trace_or_a_log()
    {
        const string marker = "quiet-marker";
        var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Ollama:BaseUrl"] = "http://ollama.test",
            ["Ollama:ChatModel"] = "m",
            ["OpenTelemetry:AiSensitiveData"] = "true",
        }).Build();
        var logs = new AllLogs();
        var services = new ServiceCollection();
        services.AddLogging(b => b.AddProvider(logs).SetMinimumLevel(LogLevel.Trace));
        services.AddSingleton<IConfiguration>(config);
        services.AddDndChat(config);
        const string answer = """{"model":"m","created_at":"2026-01-01T00:00:00Z","message":{"role":"assistant","content":"fine"},"done":true}""";
        const string toolCall = """{"model":"m","created_at":"2026-01-01T00:00:00Z","message":{"role":"assistant","content":"","tool_calls":[{"function":{"name":"quiet_lookup_tool","arguments":{}}}]},"done":true}""";
        var ollama = new ScriptedHandler(
            (HttpStatusCode.BadRequest, $$"""{"error":"{{marker}} in the request"}"""),
            (HttpStatusCode.OK, toolCall), (HttpStatusCode.OK, answer),
            (HttpStatusCode.OK, answer));
        services.AddHttpClient(ChatExtensions.QuietChatHttpClientName).ConfigurePrimaryHttpMessageHandler(() => ollama);
        await using var provider = services.BuildServiceProvider();
        var tool = AIFunctionFactory.Create(string () => throw new InvalidOperationException(marker), "quiet_lookup_tool");

        var spans = new List<Activity>();
        using var listener = new ActivityListener
        {
            ShouldListenTo = _ => true,
            Sample = (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllDataAndRecorded,
            ActivityStopped = a => { lock (spans) spans.Add(a); },
        };
        ActivitySource.AddActivityListener(listener);
        var svc = _factory.CreateService(
            new FakeChatClient(), configuration: config, logger: provider.GetRequiredService<ILogger<DndChatService>>(),
            otherSystems:
            [
                new FakeChatSystem(
                    GameSystem.Cosmere, provider.GetRequiredKeyedService<IChatClient>(ChatExtensions.QuietChatKey),
                    [tool], textMayBeTraced: false, lookupTool: "quiet_lookup_tool"),
            ]);

        (await svc.SendAsync(GameSystem.Cosmere, "the model fails", false, Ct)).Should().BeFalse();
        (await svc.SendAsync(GameSystem.Cosmere, "the model's tool fails", false, Ct)).Should().BeTrue();
        (await svc.SendAsync(GameSystem.Cosmere, "does the app's lookup fail?", false, Ct)).Should().BeTrue();

        string traced;
        lock (spans)
        {
            traced = string.Join("|", spans.SelectMany(a =>
                new[] { a.DisplayName, a.StatusDescription }
                    .Concat(a.TagObjects.Select(t => $"{t.Key}={t.Value}"))
                    .Concat(a.Events.SelectMany(e => e.Tags.Select(t => $"{t.Key}={t.Value}")))));
        }

        var logged = string.Join("|", logs.Lines);
        using var scope = new AssertionScope();
        traced.Should().Contain("quiet_lookup_tool");
        logged.Should().Contain("A chat turn failed").And.Contain("Lookup quiet_lookup_tool failed");
        traced.Should().NotContain(marker);
        logged.Should().NotContain(marker);
    }

    [Fact]
    public async Task Nothing_said_or_looked_up_in_a_quiet_game_is_in_a_trace_even_with_sensitive_data_on()
    {
        var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Ollama:BaseUrl"] = "http://ollama.test",
            ["Ollama:ChatModel"] = "m",
            ["OpenTelemetry:AiSensitiveData"] = "true",
        }).Build();
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton<IConfiguration>(config);
        services.AddDndChat(config);
        services.AddHttpClient(ChatExtensions.QuietChatHttpClientName)
            .ConfigurePrimaryHttpMessageHandler(() => new ToolThenAnswerHandler());
        await using var provider = services.BuildServiceProvider();
        var quiet = provider.GetRequiredKeyedService<IChatClient>(ChatExtensions.QuietChatKey);
        var tool = AIFunctionFactory.Create(() => "quiet-result-text", "quiet_lookup_tool");

        var spans = new List<Activity>();
        using var listener = new ActivityListener
        {
            ShouldListenTo = s => s.Name == AiTelemetry.SourceName,
            Sample = (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllDataAndRecorded,
            ActivityStopped = a => { lock (spans) spans.Add(a); },
        };
        ActivitySource.AddActivityListener(listener);
        var svc = _factory.CreateService(
            new FakeChatClient(), configuration: config,
            otherSystems: [new FakeChatSystem(GameSystem.Cosmere, quiet, [tool], textMayBeTraced: false)]);

        (await svc.SendAsync(GameSystem.Cosmere, "quiet-question-text", false, Ct)).Should().BeTrue();

        string written;
        lock (spans)
        {
            written = string.Join("|", spans.SelectMany(a =>
                new[] { a.DisplayName }
                    .Concat(a.TagObjects.Select(t => $"{t.Key}={t.Value}"))
                    .Concat(a.Events.SelectMany(e => e.Tags.Select(t => $"{t.Key}={t.Value}")))));
        }

        written.Should().Contain("quiet_lookup_tool");
        written.Should().NotContain("quiet-question-text").And.NotContain("quiet-result-text")
            .And.NotContain("quiet-answer-text");
    }
}