using AwesomeAssertions;

using Bunit;

using DndMcpAICsharpFun.CompanionUI.Components;
using DndMcpAICsharpFun.CompanionUI.Live;

namespace DndMcpAICsharpFun.Tests.Components;

/// <summary>The line under a button that saves: nothing, an error read out at once, or a quiet status.</summary>
public sealed class ActionMessageTests : IDisposable
{
    private readonly BunitContext _ctx = new();
    private readonly UiAction _action = new();

    public void Dispose() => _ctx.Dispose();

    private Task RunAsync(string? refusal, string? done = null) =>
        _action.RunAsync(() => Task.FromResult(refusal), new UiActionOptions("Failed.", _ => { }) { Done = done });

    private IRenderedComponent<ActionMessage> Render(string? css = null) =>
        _ctx.Render<ActionMessage>(p => p.Add(c => c.Of, _action).Add(c => c.Class, css));

    [Fact]
    public void WithoutAMessage_DrawsNothing() => Render().Markup.Trim().Should().BeEmpty();

    [Fact]
    public async Task ARefusal_IsAnAlert()
    {
        await RunAsync("Name taken.");

        Render().MarkupMatches("""<p class="error" role="alert">Name taken.</p>""");
    }

    [Fact]
    public async Task ASave_IsAStatus()
    {
        await RunAsync(null, "Saved.");

        Render().MarkupMatches("""<p class="muted" role="status">Saved.</p>""");
    }

    [Fact]
    public async Task Class_IsAddedToTheList()
    {
        await RunAsync("Name taken.");

        Render("wide").MarkupMatches("""<p class="error wide" role="alert">Name taken.</p>""");
    }
}
