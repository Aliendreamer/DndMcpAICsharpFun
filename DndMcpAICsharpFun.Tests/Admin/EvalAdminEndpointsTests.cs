using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Admin;
using DndMcpAICsharpFun.Features.Chat;
using DndMcpAICsharpFun.Infrastructure.Chat;

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace DndMcpAICsharpFun.Tests.Admin;

public sealed class EvalAdminEndpointsTests
{
    private const string ValidKey = "test-admin-key";

    private sealed class FakeRunner(Func<long, ChatTurnResult> onRun) : IEvalTurnRunner
    {
        public long? SeenUserId;
        public EvalTraceTag? SeenTag;
        public IReadOnlyDictionary<string, object?>? SeenArguments;
        public IReadOnlyList<EvalMessage>? SeenHistory;
        public Task<ChatTurnResult> RunAsync(
            string prompt, long userId, bool allowWebSearch, CancellationToken ct,
            IReadOnlyList<EvalMessage>? history = null, EvalTraceTag? tag = null)
        {
            SeenTag = tag;
            SeenUserId = userId;
            SeenHistory = history;
            return Task.FromResult(onRun(userId));
        }

        public Task<ToolCallTrace?> RunToolAsync(
            string name, IReadOnlyDictionary<string, object?> arguments, long userId, CancellationToken ct)
        {
            SeenUserId = userId;
            SeenArguments = arguments;
            if (name == "boom") throw new InvalidOperationException("boom");
            return Task.FromResult(name == "lookup"
                ? new ToolCallTrace("lookup", "{}", "full result", null)
                : null);
        }
    }

    private sealed class FakeUsers(long? id) : IEvalUserResolver
    {
        public Task<long?> ResolveTestUserAsync(CancellationToken ct) => Task.FromResult(id);
    }

    private static ChatTurnResult Sample() => new("hello", ["lookup"],
        [new ToolCallTrace("lookup", "{}", "r", null)], 12);

    private static async Task<HttpClient> BuildAsync(IEvalTurnRunner runner, long? testUser, bool key = true)
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Services.AddSingleton(runner);
        builder.Services.AddSingleton<IEvalUserResolver>(new FakeUsers(testUser));
        builder.Services.AddSingleton(TimeProvider.System);
        builder.Services.Configure<AdminOptions>(o => o.ApiKey = ValidKey);
        builder.Services.Configure<ChatModelOptions>(o => o.Model = "qwen-test");
        var app = builder.Build();
        app.UseWhen(
            static ctx => ctx.Request.Path.StartsWithSegments("/admin"),
            static branch => branch.UseMiddleware<AdminApiKeyMiddleware>());
        app.MapGroup("/admin").MapEvalAdmin();
        await app.StartAsync();
        var client = app.GetTestClient();
        if (key) client.DefaultRequestHeaders.Add("X-Admin-Api-Key", ValidKey);
        return client;
    }

    [Fact]
    public async Task NoAdminKey_Returns401()
    {
        var client = await BuildAsync(new FakeRunner(_ => Sample()), 42, key: false);
        var r = await client.PostAsJsonAsync("/admin/eval/turn", new { prompt = "hi" }, TestContext.Current.CancellationToken);
        r.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task ValidRequest_ReturnsTraceJson()
    {
        var client = await BuildAsync(new FakeRunner(_ => Sample()), 42);
        var r = await client.PostAsJsonAsync("/admin/eval/turn", new { prompt = "hi" }, TestContext.Current.CancellationToken);
        r.StatusCode.Should().Be(HttpStatusCode.OK);
        using var doc = JsonDocument.Parse(await r.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
        doc.RootElement.GetProperty("model").GetString().Should().Be("qwen-test");
        doc.RootElement.GetProperty("text").GetString().Should().Be("hello");
        doc.RootElement.GetProperty("offeredTools")[0].GetString().Should().Be("lookup");
        doc.RootElement.GetProperty("latencyMs").GetInt64().Should().Be(12);
        doc.RootElement.GetProperty("toolCalls")[0].GetProperty("name").GetString().Should().Be("lookup");
    }

    private const string TraceHex = "0123456789abcdef0123456789abcdef";

    [Fact]
    public async Task Eval_turn_returns_trace_id()
    {
        var runner = new FakeRunner(_ => Sample() with { TraceId = TraceHex });
        var client = await BuildAsync(runner, 42);
        var r = await client.PostAsJsonAsync("/admin/eval/turn",
            new { prompt = "hi", session = "eval-7", caseId = "c1", set = "Reference" }, TestContext.Current.CancellationToken);
        using var doc = JsonDocument.Parse(await r.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
        doc.RootElement.GetProperty("traceId").GetString().Should().MatchRegex("^[0-9a-f]{32}$");
        runner.SeenTag.Should().Be(new EvalTraceTag("eval-7", "c1", "reference"));
    }

    [Fact]
    public async Task Eval_turn_without_tag_still_traced()
    {
        var runner = new FakeRunner(_ => Sample() with { TraceId = TraceHex });
        var client = await BuildAsync(runner, 42);
        var r = await client.PostAsJsonAsync("/admin/eval/turn", new { prompt = "hi" }, TestContext.Current.CancellationToken);
        using var doc = JsonDocument.Parse(await r.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
        doc.RootElement.GetProperty("traceId").GetString().Should().Be(TraceHex);
        runner.SeenTag.Should().BeNull();
    }

    [Fact]
    public async Task Turn_passes_prior_messages_to_the_runner()
    {
        var runner = new FakeRunner(_ => Sample());
        var client = await BuildAsync(runner, 42);
        var r = await client.PostAsJsonAsync("/admin/eval/turn", new
        {
            prompt = "the 2014 one",
            messages = new[]
            {
                new { role = "user", text = "Tell me about Fireball" },
                new { role = "Assistant", text = "Which one?" },
            },
        }, TestContext.Current.CancellationToken);
        r.StatusCode.Should().Be(HttpStatusCode.OK);
        runner.SeenHistory.Should().BeEquivalentTo(
            [new EvalMessage("user", "Tell me about Fireball"), new EvalMessage("Assistant", "Which one?")],
            o => o.WithStrictOrdering());
    }

    [Fact]
    public async Task Turn_with_unknown_message_role_returns400()
    {
        var client = await BuildAsync(new FakeRunner(_ => Sample()), 42);
        var r = await client.PostAsJsonAsync("/admin/eval/turn", new
        {
            prompt = "hi",
            messages = new[] { new { role = "system", text = "x" } },
        }, TestContext.Current.CancellationToken);
        r.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Turn_returns_asked_books()
    {
        var turn = new ChatTurnResult("Fireball is in PHB and XGE, and the versions differ. Which one do you want?",
            [], [], 5, [new AskedBook("phb", "Player's Handbook", "phb:spell:fireball")]);
        var client = await BuildAsync(new FakeRunner(_ => turn), 42);
        var r = await client.PostAsJsonAsync("/admin/eval/turn", new { prompt = "Fireball" }, TestContext.Current.CancellationToken);
        using var doc = JsonDocument.Parse(await r.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
        var ask = doc.RootElement.GetProperty("askedBooks")[0];
        ask.GetProperty("key").GetString().Should().Be("phb");
        ask.GetProperty("title").GetString().Should().Be("Player's Handbook");
        ask.GetProperty("entityId").GetString().Should().Be("phb:spell:fireball");
    }

    [Fact]
    public async Task NoUserId_ResolvesTestUser()
    {
        var runner = new FakeRunner(_ => Sample());
        var client = await BuildAsync(runner, 42);
        await client.PostAsJsonAsync("/admin/eval/turn", new { prompt = "hi" }, TestContext.Current.CancellationToken);
        runner.SeenUserId.Should().Be(42);
    }

    [Fact]
    public async Task ExplicitUserId_IsUsed()
    {
        var runner = new FakeRunner(_ => Sample());
        var client = await BuildAsync(runner, 42);
        await client.PostAsJsonAsync("/admin/eval/turn", new { prompt = "hi", userId = 7 }, TestContext.Current.CancellationToken);
        runner.SeenUserId.Should().Be(7);
    }

    [Fact]
    public async Task NoUserId_TestUserMissing_Returns400()
    {
        var client = await BuildAsync(new FakeRunner(_ => Sample()), null);
        var r = await client.PostAsJsonAsync("/admin/eval/turn", new { prompt = "hi" }, TestContext.Current.CancellationToken);
        r.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task EmptyPrompt_Returns400()
    {
        var client = await BuildAsync(new FakeRunner(_ => Sample()), 42);
        var r = await client.PostAsJsonAsync("/admin/eval/turn", new { prompt = "  " }, TestContext.Current.CancellationToken);
        r.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task RunnerThrows_Returns502()
    {
        var client = await BuildAsync(new FakeRunner(_ => throw new InvalidOperationException("boom")), 42);
        var r = await client.PostAsJsonAsync("/admin/eval/turn", new { prompt = "hi" }, TestContext.Current.CancellationToken);
        r.StatusCode.Should().Be(HttpStatusCode.BadGateway);
    }

    [Fact]
    public async Task RunnerTimesOut_Returns502()
    {
        // An HttpClient timeout surfaces as TaskCanceledException (an OperationCanceledException)
        // while the request token is NOT cancelled — must be a 502, not an unhandled 500.
        var client = await BuildAsync(new FakeRunner(_ => throw new TaskCanceledException("HttpClient.Timeout of 100 seconds elapsing")), 42);
        var r = await client.PostAsJsonAsync("/admin/eval/turn", new { prompt = "hi" }, TestContext.Current.CancellationToken);
        r.StatusCode.Should().Be(HttpStatusCode.BadGateway);
    }

    [Fact]
    public async Task Tool_RunsOneChatToolAndReturnsItsTrace()
    {
        var runner = new FakeRunner(_ => Sample());
        var client = await BuildAsync(runner, 42);
        var r = await client.PostAsJsonAsync("/admin/eval/tool", new { name = "lookup", arguments = new { query = "x" } }, TestContext.Current.CancellationToken);
        r.StatusCode.Should().Be(HttpStatusCode.OK);
        using var doc = JsonDocument.Parse(await r.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
        doc.RootElement.GetProperty("result").GetString().Should().Be("full result");
        runner.SeenUserId.Should().Be(42);
        runner.SeenArguments!.Should().ContainKey("query");
    }

    [Fact]
    public async Task Tool_UnknownName_Returns404()
    {
        var client = await BuildAsync(new FakeRunner(_ => Sample()), 42);
        var r = await client.PostAsJsonAsync("/admin/eval/tool", new { name = "nope" }, TestContext.Current.CancellationToken);
        r.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Tool_NoName_Returns400()
    {
        var client = await BuildAsync(new FakeRunner(_ => Sample()), 42);
        var r = await client.PostAsJsonAsync("/admin/eval/tool", new { name = " " }, TestContext.Current.CancellationToken);
        r.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Tool_Throws_Returns502()
    {
        var client = await BuildAsync(new FakeRunner(_ => Sample()), 42);
        var r = await client.PostAsJsonAsync("/admin/eval/tool", new { name = "boom" }, TestContext.Current.CancellationToken);
        r.StatusCode.Should().Be(HttpStatusCode.BadGateway);
    }

    [Fact]
    public async Task Tool_NoAdminKey_Returns401()
    {
        var client = await BuildAsync(new FakeRunner(_ => Sample()), 42, key: false);
        var r = await client.PostAsJsonAsync("/admin/eval/tool", new { name = "lookup" }, TestContext.Current.CancellationToken);
        r.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}