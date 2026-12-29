using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Cosmere.Heroes;
using DndMcpAICsharpFun.Tests.Campaign;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.EntityFrameworkCore;

using Npgsql;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Cosmere.Heroes;

/// <summary>Cosmere heroes in the database: who reads and changes them, and that the two games never mix.</summary>
[Collection("postgres")]
public sealed class CosmereHeroRepositoryTests(PostgresFixture pg) : IAsyncLifetime
{
    private static readonly HeroValues Full = new(9, 5, 0, 12.4m);

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private readonly CosmereHeroRepository _repo = new(new TestDb(pg), TimeProvider.System);
    private readonly HeroRepository _dnd = new(new TestDb(pg), TimeProvider.System, pg.Gate);
    private readonly CampaignRepository _campaigns = new(new TestDb(pg), TimeProvider.System, pg.Gate);

    public async ValueTask InitializeAsync() => await pg.ResetAsync();
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private async Task<long> HeroAsync(long owner = PlayerId, CosmereWorld world = CosmereWorld.Mistborn, int? era = 1)
    {
        using var _ = pg.Session.RunAsUser(owner);
        return await _repo.CreateAsync(owner, "Tarn", world, era, MadeUpRulebook.Hero(), Full, Ct);
    }

    private async Task<long> CampaignAsync(CosmereWorld world = CosmereWorld.Mistborn, int? era = 1)
    {
        long id;
        using (pg.Session.RunAsUser(OwnerId))
            id = await _campaigns.CreateCosmereAsync(OwnerId, "Roads", "", new CosmereRules(world, era, []));
        await pg.MemberAsync(id, CoDmId, CampaignRole.CoDm);
        await pg.MemberAsync(id, PlayerId, CampaignRole.Player);
        await pg.MemberAsync(id, ViewerId, CampaignRole.Viewer);
        return id;
    }

    private async Task BringAsync(long hero, long campaign)
    {
        await using var db = pg.NewContext();
        await db.HeroesOfAnyGame.Where(h => h.Id == hero).ExecuteUpdateAsync(s => s.SetProperty(h => h.CampaignId, campaign), Ct);
    }

    [Fact]
    public async Task A_hero_keeps_its_choices_and_what_it_has_and_every_version()
    {
        var id = await HeroAsync();
        using var _ = pg.Session.RunAsUser(PlayerId);
        var first = (await _repo.GetAsync(id, Ct))!;

        var second = first.Version.Sheet with { Level = 2, Purpose = "See the sea" };
        (await _repo.SaveAsync(id, first.Version.Id, second, "Level 2", v => v with { Health = v.Health + 4 }, Ct)).Should().BeTrue();
        (await _repo.ChangeAsync(id, v => v with { Focus = 1, Money = v.Money - 0.4m }, Ct)).Should().Be(new HeroValues(13, 1, 0, 12m));

        using var scope = new AssertionScope();
        first.Version.Sheet.Should().BeEquivalentTo(MadeUpRulebook.Hero());
        (first.Hero.World, first.Hero.Era, first.CampaignName).Should().Be((CosmereWorld.Mistborn, 1, null));
        var now = (await _repo.MineAsync(PlayerId, Ct)).Should().ContainSingle().Which;
        now.Version.Sheet.Should().BeEquivalentTo(second);
        (now.State.Health, now.State.Focus, now.State.Money).Should().Be((13, 1, 12m));
        (await _repo.VersionsAsync(id, Ct)).Select(v => v.Label).Should().Equal("Level 2", CosmereHeroRepository.FirstLabel);

        // A page that still shows the first version doesn't save over the second.
        await FluentActions.Awaiting(() => _repo.SaveAsync(id, first.Version.Id, first.Version.Sheet, "Old", v => v, Ct))
            .Should().ThrowAsync<HeroChangedException>();
    }

    [Fact]
    public async Task A_broken_version_shows_as_empty_and_is_never_saved_over()
    {
        var id = await HeroAsync();
        await using (var db = pg.NewContext())
            await db.Database.ExecuteSqlAsync($"""UPDATE "CosmereSheets" SET "Sheet" = jsonb_build_object('Level', 'two')""", Ct);
        using var _ = pg.Session.RunAsUser(PlayerId);

        var hero = (await _repo.MineAsync(PlayerId, Ct)).Single();

        hero.Version.Sheet.Unreadable.Should().BeTrue();
        await FluentActions.Awaiting(() => _repo.SaveAsync(id, hero.Version.Id, new CosmereSheet(), "Lost", v => v, Ct))
            .Should().ThrowAsync<UnreadableSheetException>();
    }

    [Fact]
    public async Task The_games_never_mix()
    {
        var cosmere = await HeroAsync();
        var campaign = await CampaignAsync();
        var otherEra = await CampaignAsync(era: 2);
        var dndCampaign = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        long dnd;
        using (pg.Session.RunAsUser(PlayerId))
            dnd = await _dnd.CreatePracticeAsync(PlayerId, "Bram", DndVersion.Edition2014, new CharacterSheet());

        using var scope = new AssertionScope();
        using (pg.Session.RunAsUser(PlayerId))
        {
            (await _dnd.GetAllByUserAsync(PlayerId)).Select(h => h.Hero.Id).Should().Equal(dnd);
            (await _dnd.GetByIdAsync(cosmere)).Should().BeNull();
            (await _repo.MineAsync(PlayerId, Ct)).Select(h => h.Hero.Id).Should().Equal(cosmere);
            (await _repo.GetAsync(dnd, Ct)).Should().BeNull();
        }

        async Task RefusedAsync(string sql, string why)
        {
            await using var db = pg.NewContext();
            (await FluentActions.Awaiting(() => db.Database.ExecuteSqlRawAsync(sql, Ct)).Should().ThrowAsync<PostgresException>(why))
                .Which.ConstraintName.Should().Be("Hero_game", why);
        }

        await RefusedAsync($"""UPDATE "Heroes" SET "CampaignId" = {dndCampaign} WHERE "Id" = {cosmere}""", "a D&D campaign");
        await RefusedAsync($"""UPDATE "Heroes" SET "CampaignId" = {otherEra} WHERE "Id" = {cosmere}""", "another era");
        await RefusedAsync($"""UPDATE "Heroes" SET "CampaignId" = {campaign} WHERE "Id" = {dnd}""", "a Cosmere campaign");
        await RefusedAsync($"""UPDATE "Heroes" SET "Era" = 2 WHERE "Id" = {cosmere}""", "the era stays");
        await RefusedAsync($"""INSERT INTO "HeroSnapshots" ("HeroId","SessionNumber","SessionLabel","Level","CreatedAt","CharacterJson") VALUES ({cosmere},0,'',1,now(),'null')""", "a D&D sheet");
        await RefusedAsync($"""INSERT INTO "CosmereSheets" ("HeroId","Label","Level","CreatedAt","Sheet") VALUES ({dnd},'',1,now(),'null')""", "a Cosmere sheet");

        await BringAsync(cosmere, campaign);
        using (pg.Session.RunAsUser(OwnerId))
        {
            (await _campaigns.GetMineWithRoleAsync(OwnerId, GameSystem.Cosmere)).Single(c => c.Campaign.Id == campaign).Campaign.HeroCount
                .Should().Be(1, "the campaign's card counts it");
            (await _campaigns.TrySetCosmereAsync(campaign, OwnerId, CosmereWorld.Mistborn, 2, [], [], Ct))
                .Should().Be(OwnerEditResult.BlockedByHeroes, "its heroes are of era 1");
        }
    }

    [Fact]
    public async Task Members_read_the_owner_saves_and_the_DMs_change_what_it_has()
    {
        var campaign = await CampaignAsync();
        var id = await HeroAsync();
        await BringAsync(id, campaign);

        using var scope = new AssertionScope();
        foreach (var who in Enum.GetValues<AccessViewer>())
        {
            var user = UserOf(who);
            using var _ = pg.Session.RunAsUser(user, isAdmin: who == AccessViewer.Admin);
            var seen = await _repo.GetAsync(id, Ct);
            (seen is not null).Should().Be(who != AccessViewer.NonMember, "{0} reads", who);
            var version = seen?.Version.Id ?? (await VersionAsync(id));

            (await _repo.SaveAsync(id, version, MadeUpRulebook.Hero(2), "x", v => v, Ct)).Should().Be(who == AccessViewer.Player, "{0} saves", who);
            (await _repo.ChangeAsync(id, v => v with { Health = 3 }, Ct) is not null)
                .Should().Be(who is AccessViewer.Player or AccessViewer.Owner or AccessViewer.CoDm, "{0} changes health", who);
            if (who != AccessViewer.Player) (await _repo.DeleteAsync(id, Ct)).Should().BeFalse("{0} deletes", who);
        }

        using (pg.Session.RunAsUser(PlayerId)) (await _repo.DeleteAsync(id, Ct)).Should().BeTrue();
        await using var db = pg.NewContext();
        (await db.CosmereSheets.CountAsync(Ct) + await db.CosmereHeroStates.CountAsync(Ct)).Should().Be(0, "they go with the hero");
    }

    private async Task<long> VersionAsync(long hero)
    {
        using var _ = pg.Session.EnterSystemMode("test");
        await using var db = pg.NewContext();
        return await db.CosmereSheets.Where(s => s.HeroId == hero).MaxAsync(s => s.Id, Ct);
    }
}