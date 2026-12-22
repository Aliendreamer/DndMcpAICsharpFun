using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Maps;
using DndMcpAICsharpFun.Features.Maps.Generation;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;
using DndMcpAICsharpFun.Tests.Persistence;
using DndMcpAICsharpFun.Tests.TestDoubles;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Maps.Generation;

/// <summary>Who may draw, with the real map service over row-level security.</summary>
[Collection("postgres")]
public sealed class MapGeneratorAccessTests(PostgresFixture pg) : IAsyncLifetime
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static readonly MapRequest Request =
        new("A crypt", MapKind.Dungeon, MapPlace.Underground, MapLight.Torchlight, MapShape.Square);

    private readonly FakeMapImageStore _store = new();

    public async ValueTask InitializeAsync() => await MapWorld.ResetAsync(pg);

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private MapService Service() => new(
        _store, new MapImages(), new MapRepository(new TestDb(pg), TimeProvider.System, new RecordingAnnouncer()), pg.Gate,
        pg.Session, NullLogger<MapService>.Instance);

    private async Task<string> DrawAsync(DrawingRig rig, long who, long campaign)
    {
        using var _ = pg.Session.RunAsUser(who);
        return await rig.Generator(Service()).DrawAsync(who, campaign, Request, Ct) switch
        {
            MapNotDrawn not => not.Reason,
            MapPicture => "a picture",
        };
    }

    [Theory]
    [InlineData(PlayerId, false, MapService.NotAllowed)]
    [InlineData(ViewerId, false, MapService.NotAllowed)]
    [InlineData(StrangerId, false, MapService.NotAllowed)]
    [InlineData(OwnerId, true, MapService.NotAllowed)]
    [InlineData(OwnerId, false, MapRepository.TooMany)]
    public async Task A_player_a_viewer_an_archived_campaign_and_a_full_one_are_refused_before_anything_is_unloaded(
        long who, bool archived, string sentence)
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived);
        await MapWorld.SeedAsync(pg, c, 100);
        using var rig = new DrawingRig();

        (await DrawAsync(rig, who, c)).Should().Be(sentence);

        rig.Servers.Calls.Should().BeEmpty();
    }

    [Theory]
    [InlineData(OwnerId)]
    [InlineData(CoDmId)]
    public async Task Those_who_run_the_campaign_may_draw_and_nothing_is_saved(long who)
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        using var rig = new DrawingRig();

        (await DrawAsync(rig, who, c)).Should().Be("a picture");

        (await MapWorld.RowsAsync(pg, c)).Should().BeEmpty();
        _store.Calls.Should().BeEmpty();
    }

    [Fact]
    public async Task A_look_only_view_throws()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        using var rig = new DrawingRig();
        using var _ = pg.Session.RunAsUser(OwnerId, readOnly: true);

        var draw = () => rig.Generator(Service()).DrawAsync(OwnerId, c, Request, Ct);

        await draw.Should().ThrowExactlyAsync<LookOnlyException>();
        rig.Servers.Calls.Should().BeEmpty();
    }
}
