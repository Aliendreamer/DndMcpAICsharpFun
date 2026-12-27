using System.Net;
using System.Text;
using System.Text.Json;

using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Extensions;
using DndMcpAICsharpFun.Infrastructure.Chat;

using Microsoft.Extensions.AI;

namespace DndMcpAICsharpFun.Tests.Chat;

public sealed class OpenAiChatClientTests
{
    private sealed class FakeServer(string reply) : HttpMessageHandler
    {
        public HttpRequestMessage? Request { get; private set; }
        public string Body { get; private set; } = "";

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            Request = request;
            Body = await request.Content!.ReadAsStringAsync(ct);
            return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(reply, Encoding.UTF8, "application/json") };
        }
    }

    private const string ToolCallReply = """
        {"id":"c1","object":"chat.completion","created":1,"model":"qwen4","choices":[{"index":0,"finish_reason":"tool_calls",
        "message":{"role":"assistant","content":null,"tool_calls":[{"id":"call_1","type":"function",
        "function":{"name":"search_dnd","arguments":"{\"query\":\"fireball\"}"}}]}}],"usage":{"prompt_tokens":5,"completion_tokens":3,"total_tokens":8}}
        """;

    private const string TextReply = """
        {"id":"c1","object":"chat.completion","created":1,"model":"qwen4","choices":[{"index":0,"finish_reason":"stop",
        "message":{"role":"assistant","content":"hi"}}],"usage":{"prompt_tokens":5,"completion_tokens":1,"total_tokens":6}}
        """;

    [Fact]
    public async Task Sends_a_chat_completions_request_with_tools_model_sampling_and_bearer_key_and_parses_the_tool_call()
    {
        using var _ = new AssertionScope();
        foreach (var baseUrl in new[] { "http://strata:8080", "http://strata:8080/", "http://strata:8080/v1" })
            await SendsAChatCompletionsRequest(baseUrl);
    }

    private static async Task SendsAChatCompletionsRequest(string baseUrl)
    {
        var server = new FakeServer(ToolCallReply);
        using var http = new HttpClient(server);
        var client = ChatExtensions.BuildOpenAiClient(http, "qwen4", "secret-key", baseUrl);
        var tool = AIFunctionFactory.CreateDeclaration(
            "search_dnd", "Search the books",
            JsonDocument.Parse("""{"type":"object","properties":{"query":{"type":"string"}},"required":["query"]}""").RootElement,
            null);

        var response = await client.GetResponseAsync([new ChatMessage(ChatRole.User, "fireball?")],
            new ChatOptions { Temperature = 0.2f, TopP = 0.9f, Seed = 7, MaxOutputTokens = 100, Tools = [tool] },
            TestContext.Current.CancellationToken);

        server.Request!.RequestUri!.ToString().Should().Be("http://strata:8080/v1/chat/completions");
        server.Request.Headers.Authorization!.ToString().Should().Be("Bearer secret-key");
        using var doc = JsonDocument.Parse(server.Body);
        var root = doc.RootElement;
        root.GetProperty("model").GetString().Should().Be("qwen4");
        root.GetProperty("temperature").GetSingle().Should().BeApproximately(0.2f, 0.001f);
        root.GetProperty("top_p").GetSingle().Should().BeApproximately(0.9f, 0.001f);
        root.GetProperty("seed").GetInt64().Should().Be(7);
        root.GetProperty("tools")[0].GetProperty("function").GetProperty("name").GetString().Should().Be("search_dnd");

        var call = response.Messages.SelectMany(m => m.Contents).OfType<FunctionCallContent>().Should().ContainSingle().Subject;
        call.Name.Should().Be("search_dnd");
        call.CallId.Should().Be("call_1");
        call.Arguments!["query"]!.ToString().Should().Be("fireball");
    }

    [Fact]
    public async Task Without_a_key_a_placeholder_bearer_is_sent()
    {
        var server = new FakeServer(TextReply);
        using var http = new HttpClient(server);
        var client = ChatExtensions.BuildOpenAiClient(http, "qwen4", null, "http://strata:8080");

        await client.GetResponseAsync([new ChatMessage(ChatRole.User, "hi")], null, TestContext.Current.CancellationToken);

        server.Request!.Headers.Authorization!.ToString().Should().Be("Bearer none");
    }

    [Fact]
    public async Task The_full_chat_stack_on_OpenAI_sends_sampling_but_no_Ollama_only_options()
    {
        var server = new FakeServer(TextReply);
        using var http = new HttpClient(server);
        var client = ChatExtensions.BuildChatClient(http, "qwen4", 8192, provider: ChatProvider.OpenAI, apiKey: "k", baseUrl: "http://strata:8080");

        var response = await client.GetResponseAsync([new ChatMessage(ChatRole.User, "hi")], new ChatOptions(), TestContext.Current.CancellationToken);

        response.Text.Should().Be("hi");
        server.Request!.RequestUri!.AbsolutePath.Should().Be("/v1/chat/completions");
        using var doc = JsonDocument.Parse(server.Body);
        var root = doc.RootElement;
        root.GetProperty("temperature").GetSingle().Should().BeApproximately(0.6f, 0.001f);
        root.GetProperty("seed").GetInt64().Should().Be(42);
        root.TryGetProperty("options", out _).Should().BeFalse();
        root.TryGetProperty("num_ctx", out _).Should().BeFalse();
        root.TryGetProperty("repeat_penalty", out _).Should().BeFalse();
    }

    [Fact]
    public async Task The_chat_and_the_notes_writer_send_reasoning_effort_only_when_set()
    {
        using var _ = new AssertionScope();
        foreach (var (effort, sent) in new[] { ("none", true), ("", false) })
        {
            var server = new FakeServer(TextReply);
            using var http = new HttpClient(server);
            var client = ChatExtensions.BuildChatClient(http, "qwen4", 8192, provider: ChatProvider.OpenAI, baseUrl: "http://strata:8080", reasoningEffort: effort);

            await client.GetResponseAsync([new ChatMessage(ChatRole.User, "hi")], new ChatOptions(), TestContext.Current.CancellationToken);

            using (var doc = JsonDocument.Parse(server.Body))
            {
                doc.RootElement.TryGetProperty("reasoning_effort", out var value).Should().Be(sent, $"chat, effort '{effort}'");
                if (sent) value.GetString().Should().Be("none", "chat");
            }

            var writer = new DndMcpAICsharpFun.Features.Chat.ConversationNotesWriter(
                Microsoft.Extensions.Options.Options.Create(new ChatModelOptions { Provider = ChatProvider.OpenAI }));

            await writer.WriteAsync(new FakeChatSystem(DndMcpAICsharpFun.Domain.GameSystem.Dnd, client), null, [new ChatMessage(ChatRole.User, "I am a dwarf cleric")], TestContext.Current.CancellationToken);

            using var notes = JsonDocument.Parse(server.Body);
            notes.RootElement.TryGetProperty("reasoning_effort", out var noted).Should().Be(sent, $"notes, effort '{effort}'");
            if (sent) noted.GetString().Should().Be("none", "notes");
        }
    }
}
