using AwesomeAssertions;
using AwesomeAssertions.Execution;

using Bunit;

using DndMcpAICsharpFun.CompanionUI.Components;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Features.Dice;
using DndMcpAICsharpFun.Features.Encounters;
using DndMcpAICsharpFun.Features.Encounters.Treasure;
using DndMcpAICsharpFun.Tests.Encounters;
using DndMcpAICsharpFun.Tests.Persistence;
using DndMcpAICsharpFun.Tests.TestDoubles;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Components;

/// <summary>The reward card in the Fight area and on the Encounters tab, over the real repositories.</summary>
[Collection("postgres")]
public sealed class RewardCardTests(PostgresFixture pg) : IAsyncLifetime
{
    private const string Cloak = "Cloak of Protection";
    private static readonly TimeSpan Wait = TimeSpan.FromSeconds(10);
    private static CancellationToken Ct => Xunit.TestContext.Current.CancellationToken;

    private readonly BunitContext _ctx = new();

    public async ValueTask InitializeAsync() => await pg.ResetAsync();

    public ValueTask DisposeAsync()
    {
        _ctx.Dispose();
        return ValueTask.CompletedTask;
    }

    private void Services()
    {
        var treasure = new FakeTreasure();
        var items = FakeTreasure.Catalog();
        var db = new TestDb(pg);
        _ctx.JSInterop.Mode = JSRuntimeMode.Loose;
        _ctx.Services.AddLogging();
        _ctx.Services.AddSingleton(pg.Gate);
        _ctx.Services.AddSingleton(pg.Session);
        _ctx.Services.AddSingleton<ITreasureSource>(treasure);
        _ctx.Services.AddSingleton(items);
        _ctx.Services.AddSingleton<IRandomSource>(new CryptoRandomSource());
        _ctx.Services.AddSingleton(new EncounterLibraryRepository(db, TimeProvider.System));
        _ctx.Services.AddSingleton(new RewardGiftRepository(db, items, treasure, TimeProvider.System));
    }

    private sealed record World(long Campaign, long Encounter, long Aria, long Bran);

    /// <param name="stillActive">False: the only hero who fought is a former one now.</param>
    private async Task<World> SeedAsync(EncounterReward? reward, bool defeated = true, bool stillActive = true)
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        var aria = await ComponentWorld.HeroAsync(pg, c, PlayerId, "Aria", ComponentWorld.PlainSheet());
        var bran = await ComponentWorld.HeroAsync(pg, c, CoDmId, "Bran", ComponentWorld.PlainSheet());
        var encounter = await pg.EncounterAsync(c, "Bridge ambush");
        await StoreAsync(encounter, reward);
        var fight = await pg.FightOfAsync(c, encounter, defeated: defeated);
        await using var db = pg.NewContext();
        List<long> fought = [aria, bran];
        if (!stillActive)
        {
            var former = new Hero(0, c, "Dora", DateTime.UtcNow) { UserId = PlayerId, Standing = HeroStanding.Former };
            db.Heroes.Add(former);
            await db.SaveChangesAsync(Ct);
            fought = [former.Id];
        }

        foreach (var hero in fought)
            db.Combatants.Add(new Combatant { CombatId = fight, HeroId = hero, Name = "x", MaxHp = 10, CurrentHp = 10 });
        await db.SaveChangesAsync(Ct);
        return new World(c, encounter, aria, bran);
    }

    private async Task StoreAsync(long encounter, EncounterReward? reward)
    {
        await using var db = pg.NewContext();
        (await db.CampaignEncounters.SingleAsync(e => e.Id == encounter, Ct)).Reward = reward;
        await db.SaveChangesAsync(Ct);
    }

    private static EncounterReward Reward() => new(
        RewardKind.Hoard, new Coins(Gold: 101), [new("Quartz", 50, 2)], [new(Cloak, true), new("+1 Weapon", false)], null);

    private async Task<EncounterReward?> StoredAsync(long encounter)
    {
        await using var db = pg.NewContext();
        return (await db.CampaignEncounters.AsNoTracking().SingleAsync(e => e.Id == encounter, Ct)).Reward;
    }

    private async Task<(int Gold, IReadOnlyList<string> Items)> OwnsAsync(long hero)
    {
        await using var db = pg.NewContext();
        var gold = (await db.HeroStates.AsNoTracking().SingleAsync(s => s.HeroId == hero, Ct)).Coins.Gold;
        var newest = await db.HeroSnapshots.AsNoTracking().Where(s => s.HeroId == hero)
            .OrderByDescending(s => s.CreatedAt).FirstAsync(Ct);
        return (gold, newest.Sheet.Unreadable ? [] : [.. newest.Sheet.EquipmentNames]);
    }

    private IRenderedComponent<PendingRewards> RenderPending(long campaign)
    {
        Services();
        var cut = _ctx.Render<PendingRewards>(p => p.Add(c => c.CampaignId, campaign));
        cut.WaitForAssertion(() => cut.Find(".reward-card"), Wait);
        return cut;
    }

    private IRenderedComponent<CampaignEncountersPanel> RenderTab(long campaign)
    {
        Services();
        var cut = _ctx.Render<CampaignEncountersPanel>(p => p.Add(c => c.CampaignId, campaign).Add(c => c.UserId, OwnerId));
        cut.WaitForAssertion(() => cut.Find("li.camp-enc-row"), Wait);
        return cut;
    }

    private static string Gold<T>(IRenderedComponent<T> cut, string hero) where T : Microsoft.AspNetCore.Components.IComponent =>
        cut.Find($"input[aria-label='Gold for {hero}']").GetAttribute("value")!;

    [Fact]
    public async Task The_DM_picks_the_exact_item_hands_out_and_gives_after_one_confirmation()
    {
        var w = await SeedAsync(Reward());
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = RenderPending(w.Campaign);
        cut.FindAll("select[aria-label='Who gets +1 Weapon']").Should().BeEmpty("the exact item comes first");

        cut.Do(() => cut.Find("button.reward-pick").Click());
        cut.WaitForAssertion(() => cut.Find(".reward-picker button.pick-row"), Wait);
        cut.Do(() => cut.Find(".reward-picker button.pick-row").Click());
        cut.Do(() => cut.Find("button.reward-take").Click());
        cut.WaitForAssertion(() => cut.Find("select[aria-label='Who gets Longsword +1']"), Wait);
        (await StoredAsync(w.Encounter))!.Items[1].Name.Should().Be("Longsword +1", "shown and stored are the same");

        cut.Do(() => cut.Find($"select[aria-label='Who gets {Cloak}']").Change(w.Aria.ToString()));
        cut.Do(() => cut.Find("button.reward-give").Click());
        cut.Find(".reward-confirm").TextContent.Should().Contain("Longsword +1");
        (await OwnsAsync(w.Aria)).Gold.Should().Be(0);
        cut.Do(() => cut.Find("button.reward-confirm-give").Click());

        cut.WaitForAssertion(() => cut.FindAll(".reward-card").Should().BeEmpty(), Wait);
        using var _ = new AssertionScope();
        var aria = await OwnsAsync(w.Aria);
        aria.Gold.Should().Be(51);
        aria.Items.Should().Equal(Cloak);
        (await OwnsAsync(w.Bran)).Gold.Should().Be(50);
    }

    [Fact]
    public async Task A_refused_give_names_the_hero_and_keeps_what_was_typed()
    {
        var w = await SeedAsync(Reward() with { Items = [] });
        await using (var db = pg.NewContext())
            await db.Database.ExecuteSqlAsync(
                $$"""UPDATE "HeroSnapshots" SET "CharacterJson" = '{"Strength":"a lot"}' WHERE "HeroId" = {{w.Bran}}""", Ct);
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = RenderPending(w.Campaign);
        cut.Do(() => cut.Find("input[aria-label='Gold for Aria']").Change("7"));

        cut.Do(() => cut.Find("button.reward-give").Click());
        cut.Do(() => cut.Find("button.reward-confirm-give").Click());

        cut.WaitForAssertion(() => cut.Find(".reward-card p.error").TextContent.Should().Contain("Bran"), Wait);
        Gold(cut, "Aria").Should().Be("7");
        (await OwnsAsync(w.Aria)).Gold.Should().Be(0);
    }

    [Fact]
    public async Task An_unreadable_reward_offers_only_to_roll_it_again()
    {
        var w = await SeedAsync(Reward());
        await using (var db = pg.NewContext())
            await db.Database.ExecuteSqlAsync(
                $"""UPDATE "CampaignEncounters" SET "Reward" = 'false'::jsonb WHERE "Id" = {w.Encounter}""", Ct);
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = RenderPending(w.Campaign);
        cut.FindAll(".reward-card button").Should().ContainSingle();

        cut.Do(() => cut.Find("button.reward-reroll").Click());

        cut.WaitForAssertion(() => cut.Find("button.reward-give"), Wait);
        (await StoredAsync(w.Encounter))!.IsUnreadable.Should().BeFalse();
    }

    [Fact]
    public async Task On_the_tab_an_old_copy_gets_a_reward_rolled_saved_and_given()
    {
        var w = await SeedAsync(reward: null, defeated: false);
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = RenderTab(w.Campaign);

        cut.Do(() => cut.Find("button.camp-enc-reward").Click());
        cut.WaitForAssertion(() => cut.Find("button.reward-roll"), Wait);
        cut.Do(() => cut.Find("button.reward-roll").Click());
        cut.WaitForAssertion(() => cut.Find("button.reward-save"), Wait);
        cut.FindAll("button.reward-give").Should().BeEmpty("what is shown is not stored yet");
        cut.Do(() => cut.Find("button.reward-save").Click());

        cut.WaitForAssertion(() => cut.Find("button.reward-give"), Wait);
        (await StoredAsync(w.Encounter))!.Coins.Gold.Should().Be(25);
        cut.Do(() => cut.Find("button.reward-give").Click());

        cut.WaitForAssertion(() => cut.Find(".camp-enc-given"), Wait);
        cut.FindAll(".camp-enc-reward, .reward button, .reward-card").Should().BeEmpty();
        (await OwnsAsync(w.Aria)).Gold.Should().Be(13);
    }

    [Fact]
    public async Task On_the_tab_nothing_can_be_pressed_on_a_reward_while_its_fight_runs_or_in_an_archived_campaign()
    {
        var w = await SeedAsync(Reward());
        var fight = await pg.FightOfAsync(w.Campaign, w.Encounter, CombatStatus.Active);
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = RenderTab(w.Campaign);

        cut.Do(() => cut.Find("button.camp-enc-reward").Click());

        cut.WaitForAssertion(() => cut.Find(".camp-enc-fighting"), Wait);
        cut.FindAll(".camp-enc-open button, .camp-enc-open select, .camp-enc-open input").Should()
            .BeEmpty("its fight runs");

        await using (var db = pg.NewContext())
        {
            await db.Database.ExecuteSqlAsync($"""DELETE FROM "Combats" WHERE "Id" = {fight}""", Ct);
            await db.Database.ExecuteSqlAsync($"""UPDATE "Campaigns" SET "ArchivedAt" = now() WHERE "Id" = {w.Campaign}""", Ct);
        }

        var archived = _ctx.Render<CampaignEncountersPanel>(p => p.Add(c => c.CampaignId, w.Campaign).Add(c => c.UserId, OwnerId));
        archived.WaitForAssertion(() => archived.Find("li.camp-enc-row"), Wait);

        archived.FindAll("button.camp-enc-reward").Should().BeEmpty("an archived campaign");
    }

    [Fact]
    public async Task On_the_tab_what_was_typed_to_give_is_still_there_after_the_reward_is_changed()
    {
        var w = await SeedAsync(Reward());
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = RenderTab(w.Campaign);
        cut.Do(() => cut.Find("button.camp-enc-reward").Click());
        cut.WaitForAssertion(() => cut.Find("button.reward-give"), Wait);
        cut.Do(() => cut.Find("input[aria-label='Gold for Aria']").Change("7"));
        cut.Do(() => cut.Find($"select[aria-label='Who gets {Cloak}']").Change(w.Bran.ToString()));

        cut.Do(() => cut.Find("button[aria-label='Remove Quartz from the reward']").Click());
        cut.FindAll("button.reward-give").Should().BeEmpty("what is shown is not stored yet");
        cut.Do(() => cut.Find("button.reward-save").Click());

        cut.WaitForAssertion(() => cut.FindAll(".reward-valuables, button.reward-save").Should().BeEmpty(), Wait);
        cut.WaitForAssertion(() => cut.Find("button.reward-give"), Wait);
        using var _ = new AssertionScope();
        Gold(cut, "Aria").Should().Be("7");
        cut.Find($"select[aria-label='Who gets {Cloak}']").GetAttribute("value").Should().Be(w.Bran.ToString());
    }

    [Fact]
    public async Task With_no_hero_of_the_fight_active_any_more_the_card_is_closed_and_nobody_gets_anything()
    {
        var w = await SeedAsync(Reward(), stillActive: false);
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = RenderPending(w.Campaign);
        cut.FindAll(".reward-card select, .reward-card input").Should().BeEmpty();
        cut.Find("button.reward-give").HasAttribute("disabled").Should().BeFalse("the card has to be closable");

        cut.Do(() => cut.Find("button.reward-give").Click());
        cut.Find(".reward-confirm").TextContent.Should().Contain("Nothing is given");
        cut.Do(() => cut.Find("button.reward-confirm-give").Click());

        cut.WaitForAssertion(() => cut.FindAll(".reward-card").Should().BeEmpty(), Wait);
        using var _ = new AssertionScope();
        foreach (var hero in new[] { w.Aria, w.Bran })
        {
            var (gold, items) = await OwnsAsync(hero);
            gold.Should().Be(0);
            items.Should().BeEmpty();
        }

        await using var db = pg.NewContext();
        (await db.CampaignEncounters.AsNoTracking().SingleAsync(e => e.Id == w.Encounter, Ct)).RewardGivenAt
            .Should().NotBeNull();
    }

    [Fact]
    public async Task A_reward_someone_else_gave_first_says_so_when_its_card_goes()
    {
        var w = await SeedAsync(Reward());
        using var user = pg.Session.RunAsUser(OwnerId);
        var cut = RenderPending(w.Campaign);
        await using (var db = pg.NewContext())
            await db.Database.ExecuteSqlAsync(
                $"""UPDATE "CampaignEncounters" SET "RewardGivenAt" = now() WHERE "Id" = {w.Encounter}""", Ct);

        cut.Do(() => cut.Find("button.reward-give").Click());
        cut.Do(() => cut.Find("button.reward-confirm-give").Click());

        cut.WaitForAssertion(() => cut.FindAll(".reward-card").Should().BeEmpty(), Wait);
        cut.Find(".pending-rewards").TextContent.Should().Contain("by someone else");
    }

    [Fact]
    public async Task An_open_confirmation_closes_when_the_coins_or_the_heroes_change()
    {
        Services();
        var offer = new RewardOffer(
            5, 6, "Ambush", Reward(), [new(1, "Aria"), new(2, "Bran")], TreasureRules.Split(Reward().Coins, 2),
            DndVersion.Edition2014, []);
        var cut = _ctx.Render<RewardCard>(p => p.Add(c => c.Offer, offer));
        await cut.InvokeAsync(() => { });

        foreach (var changed in new[]
                 {
                     offer with { Reward = Reward() with { Coins = new Coins(Gold: 500) } },
                     offer with { Heroes = [new(1, "Aria")] },
                 })
        {
            cut.Do(() => cut.Find("button.reward-give").Click());
            cut.Find(".reward-confirm");
            cut.Render(p => p.Add(c => c.Offer, changed));
            cut.FindAll(".reward-confirm").Should().BeEmpty();
        }
    }

    [Fact]
    public async Task An_unsaved_edit_stays_when_the_saved_reward_changes_elsewhere()
    {
        var w = await SeedAsync(Reward());
        using var user = pg.Session.RunAsUser(OwnerId);
        Services();
        var library = _ctx.Services.GetRequiredService<EncounterLibraryRepository>();
        async Task<CampaignEncounterView> ItemAsync() => (await library.ListForCampaignAsync(w.Campaign, Ct)).Single();
        var item = await ItemAsync();
        var cut = _ctx.Render<CampaignReward>(p => p.Add(c => c.Item, item));
        cut.WaitForAssertion(() => cut.Find("button.reward-give"), Wait);
        cut.Do(() => cut.Find("button[aria-label='Remove Quartz from the reward']").Click());

        await StoreAsync(w.Encounter, Reward() with { Coins = new Coins(Gold: 500) });
        var newer = await ItemAsync();
        cut.Render(p => p.Add(c => c.Item, newer));

        cut.Find(".edit-notice").TextContent.Should().Contain("changed meanwhile");
        cut.FindAll("button[aria-label='Remove Quartz from the reward']").Should().BeEmpty("the edit stays");

        cut.Do(() => cut.Find(".edit-notice button.btn--primary").Click());

        cut.WaitForAssertion(() => cut.Find("button[aria-label='Remove Quartz from the reward']"), Wait);
        cut.FindAll(".edit-notice, button.reward-save").Should().BeEmpty();
    }
}