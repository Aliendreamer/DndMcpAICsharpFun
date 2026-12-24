using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Chat;
using DndMcpAICsharpFun.Features.Langfuse;
using DndMcpAICsharpFun.Infrastructure.Langfuse;

using Microsoft.Extensions.AI;

namespace DndMcpAICsharpFun.Tests.Langfuse;

public class TraceLinksTests
{
    private static readonly LangfuseOptions WithUrl = new() { PublicUrl = "http://langfuse.pcc.localhost" };

    [Fact]
    public void A_link_is_given_only_with_a_public_url_and_a_trace_id()
    {
        Eval_case_with_trace_gives_the_trace_url();
        Eval_case_without_trace_shows_no_link();
        No_link_when_public_url_empty();
        Chat_message_with_trace_id_gives_a_link_and_without_gives_none();
    }

    private static void Eval_case_with_trace_gives_the_trace_url() =>
        TraceLinks.For(WithUrl, "abc").Should().Be("http://langfuse.pcc.localhost/project/devinfra/traces/abc");

    private static void Eval_case_without_trace_shows_no_link()
    {
        TraceLinks.For(WithUrl, null).Should().BeNull();
        TraceLinks.For(WithUrl, "").Should().BeNull();
    }

    private static void No_link_when_public_url_empty()
    {
        TraceLinks.For(new LangfuseOptions(), "abc").Should().BeNull();
        var msg = new ChatMessage(ChatRole.Assistant, "a") { AdditionalProperties = new() { [ChatTraceLink.Key] = "abc" } };
        TraceLinks.ForMessage(new LangfuseOptions(), msg).Should().BeNull();
    }

    private static void Chat_message_with_trace_id_gives_a_link_and_without_gives_none()
    {
        var msg = new ChatMessage(ChatRole.Assistant, "a") { AdditionalProperties = new() { [ChatTraceLink.Key] = "abc" } };
        TraceLinks.ForMessage(WithUrl, msg).Should().EndWith("/traces/abc");
        TraceLinks.ForMessage(WithUrl, new ChatMessage(ChatRole.Assistant, "a")).Should().BeNull();
    }
}
