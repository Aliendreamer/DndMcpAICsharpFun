using AwesomeAssertions;

using DndMcpAICsharpFun.CompanionUI.Live;

namespace DndMcpAICsharpFun.Tests.Live;

public sealed class LiveReloadGateTests
{
    [Fact]
    public void A_request_while_free_reloads_now()
    {
        var gate = new LiveReloadGate();
        gate.Request(blocked: false).Should().BeTrue();
        gate.Pending.Should().BeFalse();
    }

    [Fact]
    public void A_request_while_blocked_waits_and_runs_once_when_free()
    {
        var gate = new LiveReloadGate();
        gate.Request(blocked: true).Should().BeFalse();
        gate.Request(blocked: true).Should().BeFalse();
        gate.Pending.Should().BeTrue();

        gate.TakePending(blocked: true).Should().BeFalse();
        gate.TakePending(blocked: false).Should().BeTrue();
        gate.TakePending(blocked: false).Should().BeFalse();
    }

    [Fact]
    public void A_reload_made_meanwhile_clears_what_waited()
    {
        var gate = new LiveReloadGate();
        gate.Request(blocked: true);
        gate.Clear();
        gate.TakePending(blocked: false).Should().BeFalse();
    }
}
