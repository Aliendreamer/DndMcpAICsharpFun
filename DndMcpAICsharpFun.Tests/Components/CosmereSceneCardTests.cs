using AwesomeAssertions;

using Bunit;

using DndMcpAICsharpFun.CompanionUI.Pages.Cosmere;
using DndMcpAICsharpFun.Features.Cosmere.Scenes;

namespace DndMcpAICsharpFun.Tests.Components;

public sealed class CosmereSceneCardTests : IDisposable
{
    private readonly BunitContext _ctx = new();

    public void Dispose() => _ctx.Dispose();

    // A press is ignored while a save runs, so a number typed then would look saved and not be.
    [Fact]
    public void The_needed_numbers_cant_be_typed_while_a_save_runs()
    {
        var scene = new CosmereScene { Name = "The climb", State = new SceneState(SceneKind.Endeavor, 1, [], 0, 0, 3, 3) };
        var cut = _ctx.Render<CosmereSceneCard>(p => p.Add(c => c.Scene, scene).Add(c => c.Busy, true));

        cut.FindAll("input[type=number]").Should().HaveCount(2).And.OnlyContain(i => i.HasAttribute("disabled"));
    }
}