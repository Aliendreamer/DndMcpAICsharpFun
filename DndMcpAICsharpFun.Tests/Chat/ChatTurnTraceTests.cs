using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Features.Chat;

using Microsoft.Extensions.AI;

namespace DndMcpAICsharpFun.Tests.Chat;

public sealed class ChatTurnTraceTests
{
    private static ChatResponse Response(params ChatMessage[] messages) => new(messages.ToList());

    private static ChatMessage Call(string callId, string name, IDictionary<string, object?>? args = null) =>
        new(ChatRole.Assistant, [new FunctionCallContent(callId, name, args)]);

    private static ChatMessage Result(string callId, object? result, Exception? ex = null) =>
        new(ChatRole.Tool, [new FunctionResultContent(callId, result) { Exception = ex }]);

    [Fact]
    public void Build_pairs_each_call_with_its_result_by_call_id_in_order()
    {
        var response = Response(
            Call("c1", "get_entity", new Dictionary<string, object?> { ["id"] = "phb14.spell.fireball" }),
            Result("c1", "Fireball text"),
            Call("b", "second"), Result("b", "2"),
            Call("c", "third"));

        var traces = ChatTurnTraceBuilder.Build(response);

        traces.Select(t => t.Name).Should().Equal("get_entity", "second", "third");
        traces[0].ArgumentsJson.Should().Contain("phb14.spell.fireball");
        traces[0].Result.Should().Be("Fireball text");
        traces[0].Error.Should().BeNull();
        traces[2].Result.Should().BeNull();
    }

    [Fact]
    public void Build_reads_every_form_of_a_failed_call_as_an_error()
    {
        var isError = System.Text.Json.JsonDocument.Parse(
            "{\"content\":[{\"type\":\"text\",\"text\":\"bad rarity\"}],\"isError\":true}").RootElement.Clone();
        var emptyError = System.Text.Json.JsonDocument.Parse("{\"content\":[],\"isError\":true}").RootElement.Clone();

        var traces = ChatTurnTraceBuilder.Build(Response(
            Call("a", "calculate_crafting"),
            Result("a", null, new InvalidOperationException("missing required parameter")),
            Call("b", "calculate_crafting"), Result("b", new { error = "Unknown rarity" }),
            Call("c", "get_entity"), Result("c", "Error: boom"),
            Call("d", "t"), Result("d", isError),
            Call("e", "t"), Result("e", emptyError),
            Call("f", "t"), Result("f", new { error = " " })));

        using var _ = new AssertionScope();
        traces[0].Error.Should().Contain("missing required parameter");
        traces[1].Error.Should().Contain("Unknown rarity");
        traces[2].Error.Should().Contain("boom");
        traces[3].Error.Should().Be("bad rarity");
        traces[4].Error.Should().Be("MCP tool error");
        traces[5].Error.Should().Be("error");
    }

    [Fact]
    public void Build_unwraps_the_text_of_every_form_of_result()
    {
        var mcp = System.Text.Json.JsonDocument.Parse(
            "{\"content\":[{\"type\":\"text\",\"text\":\"{\\\"hd\\\":{\\\"faces\\\":6}}\"}],\"isError\":false}").RootElement.Clone();
        var text = System.Text.Json.JsonDocument.Parse("\"plain text\"").RootElement.Clone();

        var traces = ChatTurnTraceBuilder.Build(Response(
            Call("a", "t"), Result("a", mcp),
            Call("b", "t"), Result("b", text),
            Call("c", "get_entity"), Result("c", new TextContent("{\"fields\":{\"level\":3}}")),
            Call("d", "t"), Result("d", new List<AIContent> { new TextContent("first"), new TextContent("second") }),
            Call("e", "calculate_crafting"), Result("e", new { materialsGp = 750 })));

        using var _ = new AssertionScope();
        traces.Should().OnlyContain(t => t.Error == null);
        traces[0].Result.Should().Contain("\"faces\":6");
        traces[1].Result.Should().Be("plain text");
        traces[2].Result.Should().Contain("\"level\":3").And.NotContain("$type");
        traces[3].Result.Should().Be("first\nsecond");
        traces[4].Result.Should().Contain("\"materialsGp\":750");
    }
}
