using System.Net;
using System.Text;
using System.Text.Json;

using AwesomeAssertions;

using DndMcpAICsharpFun.Extensions;

using Microsoft.Extensions.AI;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Chat;

public sealed class ChatContextSizeTests
{
    private sealed class CapturingHandler : HttpMessageHandler
    {
        public string Body { get; private set; } = "";

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            Body = await request.Content!.ReadAsStringAsync(ct);
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(
                    """{"model":"m","created_at":"2026-01-01T00:00:00Z","message":{"role":"assistant","content":"hi"},"done":true}""" + "\n",
                    Encoding.UTF8, "application/x-ndjson"),
            };
        }
    }

    [Fact]
    public async Task Json_schema_response_format_reaches_ollama_as_format()
    {
        // LLM extraction relies on this: ChatResponseFormat.ForJsonSchema must arrive as Ollama's `format`
        // (constrained decoding). Guards the OllamaSharp <-> MEAI mapping across package upgrades.
        var handler = new CapturingHandler();
        using var http = new HttpClient(handler) { BaseAddress = new Uri("http://ollama.test") };
        IChatClient client = new OllamaSharp.OllamaApiClient(http, "m");
        using var schema = JsonDocument.Parse(
            """{"type":"object","properties":{"name":{"type":"string"}},"required":["name"]}""");

        await client.GetResponseAsync([new ChatMessage(ChatRole.User, "hello")],
            new ChatOptions { ResponseFormat = ChatResponseFormat.ForJsonSchema(schema.RootElement) }, TestContext.Current.CancellationToken);

        using var doc = JsonDocument.Parse(handler.Body);
        var format = doc.RootElement.GetProperty("format");
        format.ValueKind.Should().Be(JsonValueKind.Object);
        format.GetProperty("required")[0].GetString().Should().Be("name");
        format.GetProperty("properties").GetProperty("name").GetProperty("type").GetString().Should().Be("string");
    }

    [Fact]
    public async Task Every_chat_request_carries_num_ctx_and_leaves_reasoning_alone()
    {
        var handler = new CapturingHandler();
        using var http = new HttpClient(handler) { BaseAddress = new Uri("http://ollama.test") };
        var client = ChatExtensions.BuildChatClient(http, "m", 8192);

        await client.GetResponseAsync([new ChatMessage(ChatRole.User, "hello")], new ChatOptions(), TestContext.Current.CancellationToken);

        using var doc = JsonDocument.Parse(handler.Body);
        doc.RootElement.GetProperty("options").GetProperty("num_ctx").GetInt32().Should().Be(8192);
        if (doc.RootElement.TryGetProperty("think", out var think)) think.ValueKind.Should().Be(JsonValueKind.Null);
    }


    [Fact]
    public async Task Every_chat_request_carries_qwen3_thinking_sampling_a_seed_and_a_length_cap()
    {
        var handler = new CapturingHandler();
        using var http = new HttpClient(handler) { BaseAddress = new Uri("http://ollama.test") };
        var client = ChatExtensions.BuildChatClient(http, "m", 8192);

        await client.GetResponseAsync([new ChatMessage(ChatRole.User, "hello")], new ChatOptions(), TestContext.Current.CancellationToken);

        using var doc = JsonDocument.Parse(handler.Body);
        var options = doc.RootElement.GetProperty("options");
        options.GetProperty("temperature").GetSingle().Should().Be(0.6f);
        options.GetProperty("top_p").GetSingle().Should().Be(0.95f);
        options.GetProperty("top_k").GetInt32().Should().Be(20);
        options.GetProperty("min_p").GetSingle().Should().Be(0);
        options.GetProperty("seed").GetInt32().Should().Be(42);
        options.GetProperty("num_predict").GetInt32().Should().Be(4096);
        // Ollama 0.32.10+ no longer applies 1.1 by default; without it qwen3 answers took about twice as long.
        options.GetProperty("repeat_penalty").GetSingle().Should().Be(1.1f);
    }


    private sealed class AlwaysCallsAToolHandler : HttpMessageHandler
    {
        public int Requests { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            Requests++;
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(
                    """{"model":"m","created_at":"2026-01-01T00:00:00Z","message":{"role":"assistant","content":"","tool_calls":[{"function":{"name":"missing_tool","arguments":{}}}]},"done":true}""" + "\n",
                    Encoding.UTF8, "application/x-ndjson"),
            });
        }
    }

    [Fact]
    public async Task A_model_that_keeps_calling_tools_is_stopped_after_a_few_rounds()
    {
        var handler = new AlwaysCallsAToolHandler();
        using var http = new HttpClient(handler) { BaseAddress = new Uri("http://ollama.test") };
        var client = ChatExtensions.BuildChatClient(http, "m", 8192);

        await client.GetResponseAsync(
            [new ChatMessage(ChatRole.User, "hello")],
            new ChatOptions { Tools = [AIFunctionFactory.Create(() => "ok", "real_tool")] }, TestContext.Current.CancellationToken);

        handler.Requests.Should().BeLessThanOrEqualTo(ChatExtensions.MaxToolRounds + 1);
    }

    private sealed class ToolThenAnswerHandler : HttpMessageHandler
    {
        public List<string> Bodies { get; } = [];

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            Bodies.Add(await request.Content!.ReadAsStringAsync(ct));
            var json = Bodies.Count == 1
                ? """{"model":"m","created_at":"2026-01-01T00:00:00Z","message":{"role":"assistant","content":"","tool_calls":[{"function":{"name":"search_entities","arguments":{}}}]},"done":true}"""
                : """{"model":"m","created_at":"2026-01-01T00:00:00Z","message":{"role":"assistant","content":"done"},"done":true}""";
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(json + "\n", Encoding.UTF8, "application/x-ndjson"),
            };
        }
    }

    [Fact]
    public async Task A_tool_round_missing_the_named_entry_reaches_the_model_with_it_and_the_closing_message_last()
    {
        const string id = "mm14.monster.intellect-devourer";
        var handler = new ToolThenAnswerHandler();
        using var http = new HttpClient(handler) { BaseAddress = new Uri("http://ollama.test") };
        var client = ChatExtensions.BuildChatClient(
            http, "m", 8192, namedEntityId: (_, _) => Task.FromResult<IReadOnlyList<DndMcpAICsharpFun.Features.Retrieval.Entities.NamedMatch>>([new(id, 1, null)]));

        await client.GetResponseAsync(
            [new ChatMessage(ChatRole.User, "What does an intellect devourer do?")],
            new ChatOptions
            {
                Tools =
                [
                    AIFunctionFactory.Create(() => "some other text", "search_entities"),
                    AIFunctionFactory.Create(
                        (string id) => "{\"id\":\"mm14.monster.intellect-devourer\",\"name\":\"Intellect Devourer\"}", "get_entity"),
                ],
            }, TestContext.Current.CancellationToken);

        handler.Bodies.Should().HaveCountGreaterThan(1);
        var second = handler.Bodies[1];
        second.Should().Contain(id);
        using var doc = JsonDocument.Parse(second);
        var messages = doc.RootElement.GetProperty("messages");
        messages[messages.GetArrayLength() - 1].GetProperty("content").GetString()
            .Should().StartWith("Using only the tool results above");
    }

    [Fact]
    public async Task The_collector_in_the_options_receives_the_backstop_pair_through_the_pipeline()
    {
        const string id = "mm14.monster.intellect-devourer";
        var handler = new ToolThenAnswerHandler();
        using var http = new HttpClient(handler) { BaseAddress = new Uri("http://ollama.test") };
        var client = ChatExtensions.BuildChatClient(
            http, "m", 8192, namedEntityId: (_, _) => Task.FromResult<IReadOnlyList<DndMcpAICsharpFun.Features.Retrieval.Entities.NamedMatch>>([new(id, 1, null)]));
        var added = new List<ChatMessage>();

        await client.GetResponseAsync(
            [new ChatMessage(ChatRole.User, "What does an intellect devourer do?")],
            new ChatOptions
            {
                AdditionalProperties = new AdditionalPropertiesDictionary { [DndMcpAICsharpFun.Features.Chat.NamedEntityBackstopChatClient.AddedKey] = added },
                Tools =
                [
                    AIFunctionFactory.Create(() => "some other text", "search_entities"),
                    AIFunctionFactory.Create(
                        (string id) => "{\"id\":\"mm14.monster.intellect-devourer\",\"name\":\"Intellect Devourer\"}", "get_entity"),
                ],
            }, TestContext.Current.CancellationToken);

        added.Should().HaveCount(2);
        added[0].Contents.OfType<FunctionCallContent>().Single().CallId.Should().Be(DndMcpAICsharpFun.Features.Chat.NamedEntityBackstopChatClient.CallId);
    }
}