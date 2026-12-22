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
        _store, new MapImages(), new MapLibraryRepository(new TestDb(pg), TimeProvider.System), pg.Session,
        NullLogger<MapService>.Instance);

    private async Task<string> DrawAsync(DrawingRig rig, long who, long asUser)
    {
        using var _ = pg.Session.RunAsUser(who);
        return await rig.Generator(Service()).DrawAsync(asUser, Request, Ct) switch
        {
            MapNotDrawn not => not.Reason,
            MapPicture => "a picture",
        };
    }

    [Theory]
    [InlineData(PlayerId, OwnerId, MapService.NotAllowed)]
    [InlineData(OwnerId, OwnerId, MapLibraryRepository.TooMany)]
    public async Task Another_users_library_and_a_full_one_are_refused_before_anything_is_unloaded(
        long who, long asUser, string sentence)
    {
        await MapWorld.LibraryAsync(pg, OwnerId, 200);
        using var rig = new DrawingRig();

        (await DrawAsync(rig, who, asUser)).Should().Be(sentence);

        rig.Servers.Calls.Should().BeEmpty();
    }

    [Theory]
    [InlineData(OwnerId)]
    [InlineData(StrangerId)]
    public async Task Any_user_may_draw_into_their_own_library_and_nothing_is_saved(long who)
    {
        using var rig = new DrawingRig();

        (await DrawAsync(rig, who, who)).Should().Be("a picture");

        (await MapWorld.LibraryRowsAsync(pg, who)).Should().BeEmpty();
        _store.Calls.Should().BeEmpty();
    }

    [Fact]
    public async Task A_look_only_view_throws()
    {
        using var rig = new DrawingRig();
        using var _ = pg.Session.RunAsUser(OwnerId, readOnly: true);

        var draw = () => rig.Generator(Service()).DrawAsync(OwnerId, Request, Ct);

        await draw.Should().ThrowExactlyAsync<LookOnlyException>();
        rig.Servers.Calls.Should().BeEmpty();
    }
}
