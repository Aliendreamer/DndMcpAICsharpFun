using System.Text.Json;

using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Eval;
using DndMcpAICsharpFun.Features.Eval.Runner;

namespace DndMcpAICsharpFun.Tests.Eval;

public class EvalDetailCapTests
{
    private static ToolTrace Trace(int size) => new("search", "{}", new string('x', size), size, null, false);

    [Fact]
    public void Small_list_round_trips_unchanged()
    {
        var d = new List<RunDetail> { new(["search"], "hello", true, [Trace(10)]) };

        var json = EvalDetailCap.Cap(d);

        json.Should().NotBeNull();
        var back = JsonSerializer.Deserialize<List<RunDetail>>(json!)!;
        back.Should().HaveCount(1);
        back[0].Text.Should().Be("hello");
        back[0].Tools.Should().HaveCount(1);
    }

    [Fact]
    public void Oversized_tool_traces_are_dropped()
    {
        var d = new List<RunDetail> { new(["search"], "hello", false, [Trace(EvalDetailCap.MaxChars + 1)]) };

        var json = EvalDetailCap.Cap(d);

        json.Should().NotBeNull();
        JsonSerializer.Deserialize<List<RunDetail>>(json!)![0].Tools.Should().BeNull();
    }

    [Fact]
    public void Still_oversized_returns_null()
    {
        var d = new List<RunDetail> { new(["search"], new string('y', EvalDetailCap.MaxChars + 1)) };

        EvalDetailCap.Cap(d).Should().BeNull();
    }
}