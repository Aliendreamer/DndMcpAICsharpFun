using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Cosmere;
using DndMcpAICsharpFun.Features.Cosmere.Heroes;
using DndMcpAICsharpFun.Tests.Persistence;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;
using static DndMcpAICsharpFun.Tests.Cosmere.Heroes.MadeUpRulebook;

namespace DndMcpAICsharpFun.Tests.Cosmere.Heroes;

[Collection("postgres")]
public sealed class HeroDeskTests(PostgresFixture pg) : IAsyncLifetime
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private readonly CosmereHeroRepository _repo = new(new TestDb(pg), TimeProvider.System);
    private readonly MadeUpHandbook _book = new();

    private HeroDesk Desk => new(_book.Heroes(_repo), _repo);

    public async ValueTask InitializeAsync() => await pg.ResetAsync();

    public ValueTask DisposeAsync()
    {
        _book.Dispose();
        return ValueTask.CompletedTask;
    }

    /// <summary>The whole hero has 9 health and 5 focus at most.</summary>
    private Task<long> HeroAsync(HeroValues? values = null) =>
        _repo.CreateAsync(PlayerId, "Tarn", CosmereWorld.Stormlight, null, Whole(), values ?? new HeroValues(9, 5, 0, 10m), Ct);

    [Fact]
    public void An_edit_is_refused_for_what_it_makes_wrong_and_not_for_what_was_wrong_before()
    {
        var odd = Whole() with { SkillRanks = new Dictionary<string, int> { ["Climbing"] = 3, ["Riddles"] = 2 } };
        var edit = SheetEdit.Of(odd);
        IReadOnlyList<string> Problems(SheetEdit changed) => HeroEditRules.Apply(odd, changed, Book, null).Problems;
        var coat = new CosmereItem("Plate Coat", Worn: true, RecordId: Book.Records.Values.First(r => r.Kind == HeroRecords.Armor).Id);

        using var scope = new AssertionScope();
        Problems(edit).Should().BeEmpty();
        Problems(edit with { Equipment = [coat] }).Should().BeEmpty();
        Problems(edit with { Equipment = [coat, coat] }).Should().ContainSingle();
        Problems(edit with { Equipment = [new(" ")] }).Should().ContainSingle();
        Problems(edit with { Equipment = [new("Rope", 0)] }).Should().ContainSingle();
        Problems(edit with { Equipment = [new("Rope", RecordId: "nowhere")] }).Should().ContainSingle();
        Problems(edit with { Goals = [new("Find a boat", 4)] }).Should().ContainSingle();
        Problems(edit with { Reached = ["Fire"] }).Should().ContainSingle();
        Problems(edit with { Form = "nowhere" }).Should().ContainSingle();
        Problems(edit with { Ideals = 90 }).Should().ContainSingle();
        Problems(edit with { Adjustments = new Dictionary<CosmereNumber, int> { [CosmereNumber.Health] = 100 } }).Should().ContainSingle();
    }

    [Fact]
    public void A_power_is_full_once_its_goal_is_reached_and_not_after_the_tick_is_gone()
    {
        var sheet = Hero() with { StartingPath = "Spark", Talents = [new(Spark, 1)], Powers = [new("Fire")] };
        HeroEditRules.Powers(sheet, Book, null).Should().Equal(new CosmerePower("Fire"));

        var full = HeroEditRules.Apply(sheet, SheetEdit.Of(sheet) with { Reached = ["Fire"] }, Book, null).Sheet;
        full.Powers.Should().Equal(new CosmerePower("Fire", true));
        HeroEditRules.Apply(full, SheetEdit.Of(full) with { Reached = [] }, Book, null).Sheet.Powers.Should().Equal(new CosmerePower("Fire"));
    }

    [Fact]
    public async Task An_edit_saves_a_version_and_keeps_the_values_within_the_new_most()
    {
        using var _ = pg.Session.RunAsUser(PlayerId);
        var id = await HeroAsync();
        var first = (await _repo.GetAsync(id, Ct))!.Version;
        var edit = SheetEdit.Of(first.Sheet) with
        {
            Notes = " Owes Senn a boat ",
            Goals = [new("Find a boat", 2), new(" ", 0)],
            Adjustments = new Dictionary<CosmereNumber, int> { [CosmereNumber.Health] = -4 },
        };

        (await Desk.EditAsync(id, first.Id, edit, Ct)).Problems.Should().BeEmpty();

        var hero = (await _repo.GetAsync(id, Ct))!;
        using var scope = new AssertionScope();
        (hero.Version.Sheet.Notes, hero.State.Health, hero.State.Focus).Should().Be(("Owes Senn a boat", 5, 5));
        hero.Version.Sheet.Goals.Should().Equal(new CosmereGoal("Find a boat", 2));
        (await _repo.VersionsAsync(id, Ct)).Should().HaveCount(2);
        await FluentActions.Awaiting(() => Desk.EditAsync(id, first.Id, edit, Ct)).Should().ThrowAsync<HeroChangedException>();
    }

    [Fact]
    public async Task A_level_is_saved_whole_and_raises_what_the_hero_has_with_its_most()
    {
        using var _ = pg.Session.RunAsUser(PlayerId);
        var id = await HeroAsync(new HeroValues(4, 1, 0, 10m));
        var first = (await _repo.GetAsync(id, Ct))!.Version;
        var picks = LevelPicks.None with { SkillRanks = new Dictionary<string, int> { ["Riddles"] = 0 }, Talents = [new(Sturdy, 0)] };
        (await Desk.LevelAsync(id, first.Id, picks, Ct)).Problems.Should().NotBeEmpty("two ranks are left");
        (await _repo.VersionsAsync(id, Ct)).Should().HaveCount(1);

        // At level 2 no skill goes above rank 2, and both have it: the made-up book has two skills only, so one starts lower.
        var low = await _repo.CreateAsync(PlayerId, "Senn", CosmereWorld.Stormlight, null, LowRanks(), new HeroValues(4, 1, 0, 0), Ct);
        var version = (await _repo.GetAsync(low, Ct))!.Version;
        var whole = LevelPicks.None with { SkillRanks = new Dictionary<string, int> { ["Riddles"] = 1, ["Climbing"] = 1 }, Talents = [new(Sturdy, 0)] };
        (await Desk.LevelAsync(low, version.Id, whole, Ct)).Problems.Should().BeEmpty();

        var hero = (await _repo.GetAsync(low, Ct))!;
        using var scope = new AssertionScope();
        // The level gives 4 and the talent 2 for each of the two levels.
        (hero.Version.Level, hero.Version.Sheet.Level, hero.State.Health, hero.State.Focus).Should().Be((2, 2, 12, 1));
        hero.Version.Sheet.Talents.Last().Should().Be(new TakenTalent(Sturdy, 2));
        await FluentActions.Awaiting(() => Desk.LevelAsync(low, version.Id, whole, Ct)).Should().ThrowAsync<HeroChangedException>();
    }

    /// <summary>A hero who left two of its first ranks out, as a printed one may.</summary>
    private static CosmereSheet LowRanks() => Whole() with { SkillRanks = new Dictionary<string, int> { ["Climbing"] = 1, ["Riddles"] = 1 } };

    [Fact]
    public async Task Marks_are_saved_as_a_version_that_changes_nothing_else_and_only_for_talents_of_the_book()
    {
        using var _ = pg.Session.RunAsUser(PlayerId);
        var id = await HeroAsync(new HeroValues(4, 2, 0, 10m));
        var first = (await _repo.GetAsync(id, Ct))!.Version;
        (await Desk.MarkAsync(id, first.Id, [Oar], Ct)).Problems.Should().ContainSingle();
        (await Desk.MarkAsync(id, first.Id, [.. Enumerable.Range(0, HeroEditRules.MostMarked + 1).Select(i => $"{i}")], Ct)).Problems.Should().NotBeEmpty();
        (await Desk.MarkAsync(id, first.Id, [Calm, Sturdy, Calm], Ct)).Problems.Should().BeEmpty();

        var saved = (await _repo.GetAsync(id, Ct))!;
        using var scope = new AssertionScope();
        saved.Version.Sheet.Marked.Should().Equal(Calm, Sturdy);
        saved.Version.Sheet.Should().BeEquivalentTo(first.Sheet, o => o.Excluding(s => s.Marked));
        (saved.State.Health, saved.State.Focus).Should().Be((4, 2));
        await FluentActions.Awaiting(() => Desk.MarkAsync(id, first.Id, [], Ct)).Should().ThrowAsync<HeroChangedException>();
    }

    [Fact]
    public async Task Values_stop_at_nothing_and_at_the_most_and_money_is_never_owed()
    {
        using var _ = pg.Session.RunAsUser(PlayerId);
        var id = await HeroAsync();
        using var scope = new AssertionScope();

        (await Desk.ChangeAsync(id, CosmereNumber.Health, -4, Ct))!.Health.Should().Be(5);
        (await Desk.ChangeAsync(id, CosmereNumber.Health, 50, Ct))!.Health.Should().Be(9);
        (await Desk.ChangeAsync(id, CosmereNumber.Focus, -50, Ct))!.Focus.Should().Be(0);
        (await Desk.ChangeAsync(id, CosmereNumber.Investiture, 3, Ct))!.Investiture.Should().Be(0, "this hero has none");
        (await Desk.MoneyAsync(id, -10.5m, Ct)).Problems.Should().Equal(HeroDesk.NotEnough);
        (await Desk.MoneyAsync(id, -9.5m, Ct)).Problems.Should().BeEmpty();
        (await _repo.GetAsync(id, Ct))!.State.Money.Should().Be(0.5m);
    }

    [Fact]
    public async Task Another_user_changes_nothing()
    {
        long id;
        CosmereHeroVersion version;
        using (pg.Session.RunAsUser(PlayerId))
        {
            id = await HeroAsync();
            version = (await _repo.GetAsync(id, Ct))!.Version;
        }

        using (pg.Session.RunAsUser(OwnerId))
        {
            using var scope = new AssertionScope();
            (await Desk.EditAsync(id, version.Id, SheetEdit.Of(version.Sheet), Ct)).Problems.Should().Equal(HeroDesk.Gone);
            (await Desk.ChangeAsync(id, CosmereNumber.Health, -1, Ct)).Should().BeNull();
            (await Desk.MoneyAsync(id, 5, Ct)).Problems.Should().Equal(HeroDesk.Gone);
        }
    }
}