using System.Text.Json.Nodes;

using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Gifts;
using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Features.Equipment;
using DndMcpAICsharpFun.Infrastructure.Persistence;
using DndMcpAICsharpFun.Tests.Persistence;
using DndMcpAICsharpFun.Tests.TestDoubles;

using Microsoft.EntityFrameworkCore;

using NSubstitute;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Campaign;

/// <summary>A magic item from the DM: who may give it, and what it changes.</summary>
[Collection("postgres")]
public sealed class HeroGiftRepositoryTests(PostgresFixture pg) : IAsyncLifetime
{
    private const string Cloak = "Cloak of Protection";

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    public async ValueTask InitializeAsync() => await pg.ResetAsync();

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private HeroGiftRepository Gifts(IDbContextFactory<AppDbContext>? db = null)
    {
        var catalog = Substitute.For<IEquipmentCatalog>();
        catalog.GetAsync(Arg.Any<DndVersion>(), Arg.Any<CancellationToken>()).Returns(
        [
            new CatalogItem(Cloak, "Wondrous Item", "Uncommon", "DMG", Magic: true),
            new CatalogItem("Torch", "Adventuring Gear", "Mundane", "PHB"),
        ]);
        return new HeroGiftRepository(db ?? new TestDb(pg), catalog, TimeProvider.System);
    }

    private async Task<long> HeroAsync(long campaignId, HeroStanding standing = HeroStanding.Active)
    {
        await using var db = pg.NewContext();
        var hero = new Hero(0, campaignId, "Aria", DateTime.UtcNow) { UserId = PlayerId, Standing = standing };
        db.Heroes.Add(hero);
        await db.SaveChangesAsync(Ct);
        db.HeroSnapshots.Add(new HeroSnapshot(0, hero.Id, 3, "Before", 5, DateTime.UtcNow, new CharacterSheet
        {
            MaxHitPoints = 38,
            Strength = 17,
            Equipment = [new EquipmentLine("Rope", 2, false, 5m)],
        }));
        await db.SaveChangesAsync(Ct);
        return hero.Id;
    }

    private async Task<GiftResult> GiveAsync(long userId, long heroId, string item = Cloak)
    {
        using var _ = pg.Session.RunAsUser(userId);
        return await Gifts().GiveAsync(heroId, item, secret: false, Ct);
    }

    private async Task<List<HeroSnapshot>> VersionsAsync(long heroId)
    {
        await using var db = pg.NewContext();
        return await db.HeroSnapshots.AsNoTracking().Where(s => s.HeroId == heroId).OrderBy(s => s.CreatedAt).ToListAsync(Ct);
    }

    [Fact]
    public async Task A_gift_adds_one_item_as_a_new_version_and_a_line_in_the_log()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        var hero = await HeroAsync(c);
        await using var db = pg.NewContext();
        var stamp = (await db.HeroStates.AsNoTracking().SingleAsync(s => s.HeroId == hero, Ct)).UpdatedAt;

        (await GiveAsync(CoDmId, hero)).Should().Be(GiftResult.Given);

        using var _ = new AssertionScope();
        var versions = await VersionsAsync(hero);
        versions.Should().HaveCount(2);
        versions[1].Level.Should().Be(5);
        versions[1].Sheet.Equipment.Should().Equal(new EquipmentLine("Rope", 2, false, 5m), new EquipmentLine(Cloak));
        var sheets = versions.Select(v => JsonNode.Parse(System.Text.Json.JsonSerializer.Serialize(v.Sheet))!.AsObject()).ToList();
        foreach (var sheet in sheets) sheet.Remove(nameof(CharacterSheet.Equipment));
        JsonNode.DeepEquals(sheets[0], sheets[1]).Should().BeTrue("nothing else of the sheet changes");
        (await db.HeroStates.AsNoTracking().SingleAsync(s => s.HeroId == hero, Ct)).UpdatedAt
            .Should().BeAfter(stamp, "a long rest shown before the gift must not go through");
        var entry = await db.CampaignLogEntries.AsNoTracking().SingleAsync(e => e.CampaignId == c, Ct);
        (entry.UserId, CampaignLogTexts.Read(entry)!.Line).Should().Be((CoDmId, $"Magic item · {Cloak} for Aria"));
    }

    [Fact]
    public async Task Nobody_else_gives_and_only_to_an_active_hero_of_a_live_campaign()
    {
        var c = await SeedCampaignAsync(pg, isPublic: true, archived: false);
        var hero = await HeroAsync(c);
        var former = await HeroAsync(c, HeroStanding.Former);
        var archived = await HeroAsync(await SeedCampaignAsync(pg, isPublic: false, archived: true));

        using (new AssertionScope())
        {
            foreach (var user in new[] { PlayerId, ViewerId, StrangerId, AdminId })
                (await GiveAsync(user, hero)).Should().Be(GiftResult.NotAllowed, $"user {user}");
            (await GiveAsync(OwnerId, former)).Should().Be(GiftResult.NotAllowed, "a former hero");
            (await GiveAsync(OwnerId, archived)).Should().Be(GiftResult.NotAllowed, "an archived campaign");
            (await GiveAsync(OwnerId, hero, "Torch")).Should().Be(GiftResult.NotAnItem);
        }

        foreach (var id in new[] { hero, former, archived }) (await VersionsAsync(id)).Should().ContainSingle();
        await using var db = pg.NewContext();
        (await db.CampaignLogEntries.CountAsync(Ct)).Should().Be(0);
    }

    [Fact]
    public async Task A_player_can_not_call_the_database_function_past_the_page()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        var hero = await HeroAsync(c);
        var seen = (await VersionsAsync(hero)).Single().Id;

        using (pg.Session.RunAsUser(PlayerId))
        {
            await using var db = new TestDb(pg).CreateDbContext();
            (await db.Database.SqlQuery<string>($"SELECT app_hero_give({hero}, {seen}, {Cloak}, false) AS \"Value\"").SingleAsync(Ct))
                .Should().Be(nameof(GiftResult.NotAllowed));
        }
        (await VersionsAsync(hero)).Should().ContainSingle();
    }

    [Fact]
    public async Task A_hero_in_a_fight_gets_nothing_until_it_is_over()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        var hero = await HeroAsync(c);
        await using var db = pg.NewContext();
        var combat = new global::DndMcpAICsharpFun.Features.Combat.Combat { CampaignId = c, Name = "Ambush", Status = CombatStatus.Active, Edition = DndVersion.Edition2014, CreatedAt = DateTime.UtcNow };
        db.Combats.Add(combat);
        await db.SaveChangesAsync(Ct);
        db.Combatants.Add(new Combatant { CombatId = combat.Id, HeroId = hero, Name = "Aria", MaxHp = 38, CurrentHp = 38 });
        await db.SaveChangesAsync(Ct);

        (await GiveAsync(OwnerId, hero)).Should().Be(GiftResult.InFight);
        (await VersionsAsync(hero)).Should().ContainSingle();

        await db.Combats.ExecuteUpdateAsync(s => s.SetProperty(x => x.Status, CombatStatus.Ended), Ct);
        (await GiveAsync(OwnerId, hero)).Should().Be(GiftResult.Given);
    }

    [Fact]
    public async Task A_gift_whose_commit_answer_was_lost_is_not_made_again()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        var hero = await HeroAsync(c);

        GiftResult result;
        using (pg.Session.RunAsUser(OwnerId))
            result = await Gifts(new LostCommitDb(pg)).GiveAsync(hero, Cloak, secret: false, Ct);

        using var _ = new AssertionScope();
        result.Should().Be(GiftResult.Given);
        var versions = await VersionsAsync(hero);
        versions.Should().HaveCount(2);
        versions[^1].Sheet.Equipment.Should().Equal(new EquipmentLine("Rope", 2, false, 5m), new EquipmentLine(Cloak));
        await using var db = pg.NewContext();
        (await db.CampaignLogEntries.CountAsync(Ct)).Should().Be(1);
    }

    [Fact]
    public async Task A_sheet_that_can_not_be_read_gets_nothing()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        var hero = await HeroAsync(c);
        await using var db = pg.NewContext();
        await db.Database.ExecuteSqlAsync($$"""UPDATE "HeroSnapshots" SET "CharacterJson" = '{"Strength":"a lot"}' WHERE "HeroId" = {{hero}}""", Ct);

        (await GiveAsync(OwnerId, hero)).Should().Be(GiftResult.Unreadable);
        (await VersionsAsync(hero)).Should().ContainSingle();
    }
}