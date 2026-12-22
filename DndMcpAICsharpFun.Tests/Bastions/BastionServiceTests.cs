using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Bastions;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Dice;
using DndMcpAICsharpFun.Tests.Combat.Live;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Time.Testing;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Bastions;

[Collection("postgres")]
public sealed class BastionServiceTests(PostgresFixture pg) : IAsyncLifetime
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private sealed class FakeData(IReadOnlyList<FacilityData> facilities, BastionRules rules) : IBastionDataSource
    {
        public Task<IReadOnlyList<FacilityData>> GetFacilitiesAsync(CancellationToken ct) => Task.FromResult(facilities);
        public Task<BastionRules> GetRulesAsync(CancellationToken ct) => Task.FromResult(rules);
    }

    private static readonly BastionRules Rules = new(
        [new SlotRow(5, 2), new SlotRow(9, 4)],
        new Dictionary<FacilitySpace, GpDays> { [FacilitySpace.Cramped] = new(500, 20), [FacilitySpace.Roomy] = new(1000, 45), [FacilitySpace.Vast] = new(3000, 125) },
        [new EnlargeRow(FacilitySpace.Cramped, FacilitySpace.Roomy, 500, 25), new EnlargeRow(FacilitySpace.Roomy, FacilitySpace.Vast, 2000, 80)],
        new Dictionary<string, GpDays>(), []);

    private static FacilityData Special(string name, params Prerequisite[] pre) =>
        new(name, FacilityType.Special, 5, pre, [FacilitySpace.Roomy, FacilitySpace.Vast], 1, [], [], "", "XDMG", 1);

    private static FacilityData Basic(string name) =>
        new(name, FacilityType.Basic, 0, [], [FacilitySpace.Cramped, FacilitySpace.Roomy, FacilitySpace.Vast], 0, [], [], "", "XDMG", 1);

    private static readonly IReadOnlyList<FacilityData> Facilities =
    [
        Special("Armory"), Special("Library"),
        Special("Arcane Study", new Prerequisite(PrerequisiteKind.Focus, [FocusKind.Arcane], false, "")),
        Basic("Bedroom"), Basic("Kitchen"), Basic("Storage"),
    ];

    private readonly FakeTimeProvider _clock = new(DateTimeOffset.Parse("2026-12-13T10:00:00Z"));

    public async ValueTask InitializeAsync() => await pg.ResetAsync();
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private BastionService Svc() => new(
        new BastionRepository(new TestDb(pg), _clock, pg.Gate), new HeroRepository(new TestDb(pg), _clock, pg.Gate),
        new CampaignRepository(new TestDb(pg), _clock, pg.Gate), new FakeData(Facilities, Rules), _clock, new CryptoRandomSource());

    private Task<long> Hero(long user, string cls, int level, DndVersion edition = DndVersion.Edition2024) =>
        new HeroRepository(new TestDb(pg), _clock, pg.Gate).CreatePracticeAsync(
            user, $"{cls}{level}", edition, new CharacterSheet { Classes = [new ClassLevel { Class = cls, Level = level }] });

    private async Task<BastionContext> NewAsync(long user = 1)
    {
        var svc = Svc();
        var b = (await svc.CreateAsync(user, "Keep"))!;
        return (await svc.LoadAsync(b.Id, user, Ct))!;
    }

    [Fact]
    public async Task List_runs_the_same_number_of_queries_for_one_bastion_as_for_three()
    {
        using var _ = pg.Session.RunAsUser(1);
        var probe = new CommandProbe();
        var db = new ProbeDb(pg, probe);
        var svc = new BastionService(
            new BastionRepository(db, _clock, pg.Gate), new HeroRepository(db, _clock, pg.Gate),
            new CampaignRepository(db, _clock, pg.Gate), new FakeData(Facilities, Rules), _clock, new CryptoRandomSource());
        var campaigns = new CampaignRepository(new TestDb(pg), _clock, pg.Gate);

        async Task AddBastionInItsOwnCampaignAsync()
        {
            await campaigns.CreateAsync(1, "C", "", edition: DndVersion.Edition2024);
            var bastion = (await svc.CreateAsync(1, "Keep"))!;
            var hero = await Hero(1, "Fighter", 5);
            await new BastionRepository(new TestDb(pg), _clock, pg.Gate).LinkHeroAsync(bastion.Id, hero, 1);
        }

        async Task<int> CommandsAsync(int bastions)
        {
            var before = probe.Count;
            var rows = await svc.ListAsync(1, Ct);
            rows.Should().HaveCount(bastions).And.AllSatisfy(r => r.HeroNames.Should().ContainSingle());
            return probe.Count - before;
        }

        await AddBastionInItsOwnCampaignAsync();
        var one = await CommandsAsync(1);
        await AddBastionInItsOwnCampaignAsync();
        await AddBastionInItsOwnCampaignAsync();

        (await CommandsAsync(3)).Should().Be(one);
    }

    [Fact]
    public async Task Create_StartsInFunModeAtLevel5_AndRefusesBlank()
    {
        using var _ = pg.Session.RunAsUser(1);
        var svc = Svc();
        (await svc.CreateAsync(1, "  ")).Should().BeNull();

        var ctx = await NewAsync();

        ctx.FunMode.Should().BeTrue();
        ctx.Saved.FunLevel.Should().Be(5);
        ctx.Plan.Slots.Single().Total.Should().Be(2);
        ctx.Draft.Layout.Basic.Should().BeEmpty();
    }

    [Fact]
    public async Task Load_AndSave_AreScopedByOwner()
    {
        using var _ = pg.Session.RunAsUser(1);
        var ctx = await NewAsync(1);
        var svc = Svc();

        (await svc.LoadAsync(ctx.Saved.Id, 2, Ct)).Should().BeNull();
        ctx.Draft.Name = "Hacked";
        (await svc.SaveAsync(ctx, 2)).Should().Be("Bastion not found.");
        (await svc.LoadAsync(ctx.Saved.Id, 1, Ct))!.Saved.Name.Should().Be("Keep");
        (await svc.ListAsync(2, Ct)).Should().BeEmpty();
    }

    [Fact]
    public async Task AddSpecial_RefusedWhenNotQualified_OrDuplicate_OrOutOfSlots()
    {
        using var _ = pg.Session.RunAsUser(1);
        var ctx = await NewAsync();
        var svc = Svc();

        svc.AddSpecial(ctx, null, "Arcane Study", null).Should().Contain("spellcasting focus");
        svc.AddSpecial(ctx, null, "Armory", null).Should().BeNull();
        svc.AddSpecial(ctx, null, "Armory", null).Should().Be("Already in this Bastion");
        svc.AddSpecial(ctx, null, "Library", null).Should().BeNull();
        svc.AddSpecial(ctx, null, "Library", FacilitySpace.Cramped).Should().NotBeNull();
        ctx.Draft.Layout.Special.Should().HaveCount(2);
        ctx.Plan.Slots.Single().Used.Should().Be(2);

        // No slot left (level 5 gives 2).
        var extra = svc.AddSpecial(ctx, null, "Arcane Study", null);
        extra.Should().NotBeNull();
    }

    [Fact]
    public async Task SetFun_TickMakesFacilityQualify_AndLevelRaisesSlots()
    {
        using var _ = pg.Session.RunAsUser(1);
        var ctx = await NewAsync();
        var svc = Svc();

        svc.SetFun(ctx, 4, new FocusTicks()).Should().Contain("5");
        svc.SetFun(ctx, 9, new FocusTicks(Arcane: true)).Should().BeNull();

        ctx.Plan.Slots.Single().Total.Should().Be(4);
        svc.AddSpecial(ctx, null, "Arcane Study", FacilitySpace.Roomy).Should().BeNull();
    }

    [Fact]
    public async Task AddBasic_FreeRule_Duplicates_AndEnlarge()
    {
        using var _ = pg.Session.RunAsUser(1);
        var ctx = await NewAsync();
        var svc = Svc();

        svc.AddBasic(ctx, "Bedroom", FacilitySpace.Cramped, free: true).Should().BeNull();
        svc.AddBasic(ctx, "Kitchen", FacilitySpace.Cramped, free: true).Should().NotBeNull("two free basics must be one Cramped and one Roomy");
        svc.AddBasic(ctx, "Kitchen", FacilitySpace.Roomy, free: true).Should().BeNull();
        svc.AddBasic(ctx, "Storage", FacilitySpace.Roomy, free: true).Should().NotBeNull("only two basics are free");
        svc.AddBasic(ctx, "Bedroom", FacilitySpace.Roomy, free: false).Should().Be("Already in this Bastion");
        svc.AddBasic(ctx, "Storage", FacilitySpace.Cramped, free: false).Should().BeNull();

        ctx.Plan.TotalGp.Should().Be(500);
        svc.EnlargeBasic(ctx, "Storage").Should().BeNull();
        ctx.Draft.Layout.Basic.Single(b => b.Facility == "Storage").Should().Be(new BasicPick("Storage", FacilitySpace.Roomy, false, FacilitySpace.Cramped));
        ctx.Plan.TotalGp.Should().Be(1000);
        svc.EnlargeBasic(ctx, "Storage").Should().BeNull();
        svc.EnlargeBasic(ctx, "Storage").Should().Contain("as large");
        svc.RemoveBasic(ctx, "Storage").Should().BeNull();
        svc.RemoveBasic(ctx, "Storage").Should().NotBeNull();
    }

    [Fact]
    public async Task Save_PersistsPicks_AndRecordsOneHistoryEntry()
    {
        using var _ = pg.Session.RunAsUser(1);
        var ctx = await NewAsync();
        var svc = Svc();
        svc.AddSpecial(ctx, null, "Armory", FacilitySpace.Vast);
        svc.AddBasic(ctx, "Bedroom", FacilitySpace.Cramped, free: true);

        (await svc.SaveAsync(ctx, 1)).Should().BeNull();
        (await svc.SaveAsync(ctx, 1)).Should().BeNull();

        var reloaded = (await svc.LoadAsync(ctx.Saved.Id, 1, Ct))!;
        reloaded.Draft.Layout.Special.Should().ContainSingle().Which.Space.Should().Be(FacilitySpace.Vast);
        reloaded.Draft.Layout.Basic.Should().ContainSingle();
        var entry = reloaded.Draft.History.Should().ContainSingle().Subject;
        entry.Summary.Should().Contain("Added Armory (Vast)").And.Contain("Added Bedroom (Cramped, free)");
        entry.At.Should().Be(_clock.GetUtcNow().UtcDateTime);

        svc.RemoveSpecial(reloaded, null, "Armory").Should().BeNull();
        (await svc.SaveAsync(reloaded, 1)).Should().BeNull();
        (await svc.LoadAsync(ctx.Saved.Id, 1, Ct))!.Draft.History.Should().HaveCount(2);
    }

    [Fact]
    public async Task LinkAndUnlink_Hero_ChangesContributors_AndUnlinkDropsItsPicks()
    {
        using var _ = pg.Session.RunAsUser(1);
        var wizard = await Hero(1, "Wizard", 9);
        var ctx = await NewAsync();
        var svc = Svc();

        (await svc.LinkHeroAsync(ctx, wizard, 1)).Should().BeNull();

        ctx.FunMode.Should().BeFalse();
        ctx.Heroes.Single().Level.Should().Be(9);
        ctx.Plan.Slots.Single().Total.Should().Be(4);
        svc.AddSpecial(ctx, wizard, "Arcane Study", null).Should().BeNull();
        svc.AddSpecial(ctx, null, "Armory", null).Should().Be("That contributor is not part of this Bastion");

        (await svc.SaveAsync(ctx, 1)).Should().BeNull();
        (await svc.UnlinkHeroAsync(ctx, wizard, 1)).Should().BeNull();

        ctx.FunMode.Should().BeTrue();
        ctx.Draft.Layout.Special.Should().BeEmpty();

        // The stored row itself no longer holds the picks (not merely hidden on read).
        await using (var db = pg.NewContext())
            (await db.Bastions.AsNoTracking().SingleAsync(b => b.Id == ctx.Saved.Id, Ct)).Layout.Special.Should().BeEmpty();

        // Relinking does not bring them back; the list count follows.
        (await svc.LinkHeroAsync(ctx, wizard, 1)).Should().BeNull();
        ctx.Draft.Layout.Special.Should().BeEmpty();
        (await svc.LoadAsync(ctx.Saved.Id, 1, Ct))!.Draft.Layout.Special.Should().BeEmpty();
        (await svc.ListAsync(1, Ct)).Single().SpecialUsed.Should().Be(0);
    }

    [Fact]
    public async Task FunPick_AfterLinkingAHero_IsFlagged_CanBeRemoved_OrGivenToTheHero()
    {
        using var _ = pg.Session.RunAsUser(1);
        var wizard = await Hero(1, "Wizard", 9);
        var ctx = await NewAsync();
        var svc = Svc();
        svc.AddSpecial(ctx, null, "Armory", null).Should().BeNull();
        svc.AddSpecial(ctx, null, "Library", null).Should().BeNull();
        (await svc.SaveAsync(ctx, 1)).Should().BeNull();

        (await svc.LinkHeroAsync(ctx, wizard, 1)).Should().BeNull();

        // Both picks stay in the layout, flagged, and still block re-adding.
        ctx.Draft.Layout.Special.Should().HaveCount(2);
        ctx.Plan.Picks.Where(p => p.Special).Should().OnlyContain(p => p.Unqualified && p.Reason!.Contains("no longer linked"));
        svc.AddSpecial(ctx, wizard, "Armory", null).Should().Be("Already in this Bastion");

        // Remove one; give the other to the wizard (level 9: 4 slots).
        svc.RemoveSpecial(ctx, null, "Library").Should().BeNull();
        svc.ReassignSpecial(ctx, null, "Armory", wizard).Should().BeNull();

        ctx.Draft.Layout.Special.Should().ContainSingle().Which.HeroId.Should().Be(wizard);
        ctx.Plan.Picks.Where(p => p.Special).Should().OnlyContain(p => !p.Unqualified);
        svc.ReassignSpecial(ctx, null, "Armory", wizard).Should().Be("That facility is not in this Bastion.");
    }

    [Fact]
    public async Task Reassign_IsRefused_WhenTheHeroHasNoFreeSlot()
    {
        using var _ = pg.Session.RunAsUser(1);
        var wizard = await Hero(1, "Wizard", 5); // 2 slots
        var ctx = await NewAsync();
        var svc = Svc();
        svc.AddSpecial(ctx, null, "Armory", null).Should().BeNull();
        svc.AddSpecial(ctx, null, "Library", null).Should().BeNull();
        (await svc.SaveAsync(ctx, 1)).Should().BeNull();
        (await svc.LinkHeroAsync(ctx, wizard, 1)).Should().BeNull();
        svc.AddSpecial(ctx, wizard, "Arcane Study", null).Should().BeNull();
        svc.AddSpecial(ctx, wizard, "Armory", null).Should().NotBeNull(); // already in the Bastion

        svc.RemoveSpecial(ctx, null, "Armory").Should().BeNull();
        svc.AddSpecial(ctx, wizard, "Armory", null).Should().BeNull(); // wizard now has 2 of 2

        svc.ReassignSpecial(ctx, null, "Library", wizard).Should().Contain("No free special facility slot");
        ctx.Draft.Layout.Special.Should().Contain(p => p.HeroId == null && p.Facility == "Library");
    }

    [Fact]
    public async Task Name_IsValidatedInTheService()
    {
        using var _ = pg.Session.RunAsUser(1);
        var svc = Svc();
        var tooLong = new string('x', 81);

        (await svc.CreateAsync(1, tooLong)).Should().BeNull();
        (await svc.CreateAsync(1, new string('x', 80))).Should().NotBeNull();

        var ctx = await NewAsync();
        ctx.Draft.Name = tooLong;
        (await svc.SaveAsync(ctx, 1)).Should().Contain("80");
        ctx.Draft.Name = " ";
        (await svc.SaveAsync(ctx, 1)).Should().Contain("name");
        (await svc.LoadAsync(ctx.Saved.Id, 1, Ct))!.Saved.Name.Should().Be("Keep");
    }

    [Fact]
    public async Task Link_RefusesLowLevel_2014_OtherUsers_AndOtherCampaignHeroes()
    {
        using var _ = pg.Session.RunAsUser(1);
        var low = await Hero(1, "Wizard", 4);
        var old = await Hero(1, "Wizard", 9, DndVersion.Edition2014);
        long theirs;
        using (pg.Session.RunAsUser(2))
            theirs = await Hero(2, "Wizard", 9);
        var ok = await Hero(1, "Wizard", 5);
        var ctx = await NewAsync();
        var svc = Svc();

        (await svc.LinkHeroAsync(ctx, low, 1)).Should().NotBeNull();
        (await svc.LinkHeroAsync(ctx, old, 1)).Should().NotBeNull();
        (await svc.LinkHeroAsync(ctx, theirs, 1)).Should().NotBeNull();
        (await svc.LinkableHeroesAsync(ctx, 1)).Select(h => h.Id).Should().Equal(ok);

        // A campaign-bound Bastion only offers that campaign's heroes (a practice hero is outside it).
        var campaignRepo = new CampaignRepository(new TestDb(pg), _clock, pg.Gate);
        var campaign = await campaignRepo.CreateAsync(1, "Camp", "", null, DndVersion.Edition2024);
        await campaignRepo.SetUsesBastionsAsync(campaign, 1, true);
        (await svc.SetCampaignAsync(ctx, campaign, 1)).Should().BeNull();
        (await svc.LinkableHeroesAsync(ctx, 1)).Should().BeEmpty();
        (await svc.LinkHeroAsync(ctx, ok, 1)).Should().NotBeNull();
    }

    [Fact]
    public async Task Save_DropsPicksOfHeroesThatAreNoLongerLinked()
    {
        using var _ = pg.Session.RunAsUser(1);
        var wizard = await Hero(1, "Wizard", 9);
        var ctx = await NewAsync();
        var svc = Svc();
        await svc.LinkHeroAsync(ctx, wizard, 1);
        svc.AddSpecial(ctx, wizard, "Armory", null);
        // Stale picks: a hero that is not linked, and a fun pick while heroes are linked (kept, flagged).
        ctx.Draft.Layout.Special.Add(new SpecialPick("Library", 999, FacilitySpace.Roomy));
        ctx.Draft.Layout.Special.Add(new SpecialPick("Arcane Study", null, FacilitySpace.Roomy));

        (await svc.SaveAsync(ctx, 1)).Should().BeNull();

        var saved = (await svc.LoadAsync(ctx.Saved.Id, 1, Ct))!;
        saved.Draft.Layout.Special.Select(p => (p.Facility, p.HeroId)).Should()
            .BeEquivalentTo(new[] { ("Armory", (long?)wizard), ("Arcane Study", (long?)null) });
        saved.Plan.Picks.Single(p => p.Facility == "Arcane Study").Unqualified.Should().BeTrue();
    }

    [Fact]
    public async Task List_ShowsHeroesCampaignAndSpecialCount()
    {
        using var _ = pg.Session.RunAsUser(1);
        var wizard = await Hero(1, "Wizard", 9);
        var ctx = await NewAsync();
        var svc = Svc();
        await svc.LinkHeroAsync(ctx, wizard, 1);
        svc.AddSpecial(ctx, wizard, "Armory", null);
        await svc.SaveAsync(ctx, 1);

        var row = (await svc.ListAsync(1, Ct)).Single();

        row.HeroNames.Should().Equal("Wizard9");
        (row.SpecialUsed, row.SpecialTotal).Should().Be((1, 4));
    }

    [Fact]
    public async Task TurnsEnabled_OnlyWhenTheCampaignIsTicked()
    {
        using var _ = pg.Session.RunAsUser(1);
        var campaigns = new CampaignRepository(new TestDb(pg), _clock, pg.Gate);
        var campaign = await campaigns.CreateAsync(1, "Camp", "", null, DndVersion.Edition2024);
        var ctx = await NewAsync();
        var svc = Svc();

        ctx.TurnsEnabled.Should().BeFalse("no campaign");
        // A Bastion is brought in only while the campaign uses Bastions; the tick may be removed afterwards.
        (await svc.SetCampaignAsync(ctx, campaign, 1)).Should().Be("That campaign does not use Bastions.");
        (await campaigns.SetUsesBastionsAsync(campaign, 1, true)).Should().BeTrue();
        (await svc.SetCampaignAsync(ctx, campaign, 1)).Should().BeNull();
        (await campaigns.SetUsesBastionsAsync(campaign, 1, false)).Should().BeTrue();
        (await svc.LoadAsync(ctx.Saved.Id, 1, Ct)).Should().NotBeNull();
        ctx = (await svc.LoadAsync(ctx.Saved.Id, 1, Ct))!;
        ctx.TurnsEnabled.Should().BeFalse("campaign not ticked");
        ctx.TurnsHint.Should().Contain("uses Bastions");

        var wizard = await Hero(1, "Wizard", 5);
        (await new HeroRepository(new TestDb(pg), _clock, pg.Gate).MoveToCampaignAsync(wizard, campaign, 1)).Should().Be(MoveResult.Moved);
        (await svc.LinkHeroAsync(ctx, wizard, 1)).Should().BeNull();

        (await campaigns.SetUsesBastionsAsync(campaign, 1, true)).Should().BeTrue();
        (await svc.LoadAsync(ctx.Saved.Id, 1, Ct))!.TurnsEnabled.Should().BeTrue();
        (await svc.ListForCampaignAsync(campaign, 1)).Should().ContainSingle(b => b.Name == "Keep");

        (await campaigns.SetUsesBastionsAsync(campaign, 1, false)).Should().BeTrue();
        (await svc.LoadAsync(ctx.Saved.Id, 1, Ct))!.TurnsEnabled.Should().BeFalse();
    }
}