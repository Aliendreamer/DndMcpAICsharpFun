using AwesomeAssertions;

using DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;
using DndMcpAICsharpFun.Features.Maps;
using DndMcpAICsharpFun.Features.Maps.Generation;
using DndMcpAICsharpFun.Tests.TestDoubles;

namespace DndMcpAICsharpFun.Tests.Components;

/// <summary>The rules of a drawing on the map library page, without markup.</summary>
public sealed class MapDrawModelTests
{
    private readonly FakeMapGenerator _generator = new();
    private readonly MapDrawModel _model = new() { Description = "a crypt", Kind = MapKind.Ship };

    private static MapPicture Drawn() => new([1, 2, 3], [4], 8, 6);

    private Task<MapDrawing> Draw(MapRequest request, CancellationToken ct) => _generator.DrawAsync(1, request, ct);

    [Fact]
    public async Task A_stopped_drawing_is_no_refusal_even_if_a_picture_still_arrives()
    {
        var work = _model.CreateAsync(Draw);

        _model.Stop();
        _model.Stopping.Should().BeTrue();
        _model.State.Should().Be(MapDrawState.Drawing, "the card stays until the drawing has ended");
        _generator.Drawings[0].Result.SetResult(Drawn());

        (await work).Should().BeNull();
        _model.State.Should().Be(MapDrawState.Idle);
        _model.PictureUrl.Should().BeNull();
    }
}
