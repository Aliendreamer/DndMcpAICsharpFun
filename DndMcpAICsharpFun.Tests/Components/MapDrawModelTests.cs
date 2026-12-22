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
    public async Task A_drawing_goes_from_idle_over_drawing_to_drawn()
    {
        _model.State.Should().Be(MapDrawState.Idle);

        var work = _model.CreateAsync(Draw);
        _model.State.Should().Be(MapDrawState.Drawing);
        _generator.Drawings[0].Result.SetResult(Drawn());

        (await work).Should().BeNull();
        _model.State.Should().Be(MapDrawState.Drawn);
        _model.PictureUrl.Should().Be("data:image/webp;base64,AQID");
        _model.Name.Should().Be("Ship deck plan", "the name is the kind's, never the description's words");
    }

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

    [Fact]
    public async Task Forgetting_is_idle_at_once_and_drops_a_late_answer()
    {
        var work = _model.CreateAsync(Draw);

        _model.Forget();

        _model.State.Should().Be(MapDrawState.Idle);
        _generator.Drawings[0].Token.IsCancellationRequested.Should().BeTrue();
        _generator.Drawings[0].Result.SetResult(new MapNotDrawn(MapGenerator.Failed));
        (await work).Should().BeNull();
        _model.State.Should().Be(MapDrawState.Idle);
    }

    [Fact]
    public async Task A_kept_picture_is_gone_and_a_refused_one_stays()
    {
        var work = _model.CreateAsync(Draw);
        _generator.Drawings[0].Result.SetResult(Drawn());
        await work;
        var reloads = 0;
        Task Reload()
        {
            reloads++;
            return Task.CompletedTask;
        }

        (await _model.KeepAsync((_, _) => Task.FromResult<string?>("no"), Reload)).Should().Be("no");
        (_model.State, reloads).Should().Be((MapDrawState.Drawn, 0));

        (await _model.KeepAsync((_, _) => Task.FromResult<string?>(null), Reload)).Should().BeNull();
        (_model.State, reloads).Should().Be((MapDrawState.Idle, 1));
        _model.Description.Should().Be("a crypt");
    }

    [Fact]
    public async Task Try_again_without_a_picture_draws_nothing()
    {
        (await _model.TryAgainAsync(Draw)).Should().BeNull();

        _generator.Drawings.Should().BeEmpty();
    }
}
