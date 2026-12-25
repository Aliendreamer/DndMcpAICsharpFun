using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Campaigns.State;
using DndMcpAICsharpFun.Features.Campaigns.Stories;
using DndMcpAICsharpFun.Features.Encounters.Treasure;
using DndMcpAICsharpFun.Features.Equipment;

using Xunit;

using static DndMcpAICsharpFun.Tests.Campaign.UseBuilders;

namespace DndMcpAICsharpFun.Tests.Campaign;

/// <summary>What a story's changes make of the heroes as they are.</summary>
public sealed class StoryChangesTests
{
    private static readonly DateOnly StoryDay = new(2026, 12, 20);
    private static readonly DateTime Stamp = new(2026, 12, 18, 10, 0, 0, DateTimeKind.Utc);

    private static readonly ItemNames Names = ItemNames.Of(
        [
            new("Potion of Healing", "Wondrous Item", "Common", "DMG", Magic: true),
            new("Longsword", "Martial Melee Weapon", "Mundane", "PHB"),
            new("Weapon, +1, +2, or +3", "Wondrous Item", "Rare", "DMG", Magic: true) { Bonuses = [1, 2, 3] },
        ],
        new TreasureBook([]), DndVersion.Edition2014);

    private static StoryHeroNow Mira(
        long id = 1, int hp = 20, int temp = 0, Action<HeroState>? state = null, HeroStanding standing = HeroStanding.Active,
        bool inFight = false, DateOnly? changedOn = null, bool unreadable = false)
    {
        var sheet = Sheet(("Fighter", 3, ""));
        sheet.MaxHitPoints = 30;
        sheet.SpellSlots = [4, 2, 0, 0, 0, 0, 0, 0, 0];
        sheet.ExperiencePoints = 900;
        if (unreadable) sheet = new CharacterSheet { Unreadable = true };
        var now = new HeroState { HeroId = id, CurrentHp = hp, TempHp = temp, UpdatedAt = Stamp };
        state?.Invoke(now);
        var books = new HeroBooks(
            new Dictionary<string, int?> { ["Fighter"] = 10 }, [Use("rage", "Fighter", Number(3), name: "Rage")],
            DndVersion.Edition2014);
        return new StoryHeroNow(
            id, "Mira", sheet, now, books, standing, inFight, changedOn ?? new DateOnly(2026, 12, 18));
    }

    private static List<StoryHeroChange> Changes(long hero, params StoryChange[] changes) =>
        [.. changes.Select((c, i) => new StoryHeroChange($"{hero}:{i}", i + 1, hero, c))];

    private static (IReadOnlyList<StoryChangeRow> Rows, IReadOnlyList<StoryHeroResult> Results) Work(
        StoryHeroNow hero, IReadOnlyDictionary<string, bool>? ticks, params StoryChange[] changes) =>
        StoryChanges.Work(
            Changes(hero.Id, changes), [hero], StoryDay, ticks ?? new Dictionary<string, bool>(), Names);

    private static StoryChange.Treasure Treasure(Coins coins, params StoryItem[] items) => new(coins, items);

    [Fact]
    public void Changes_follow_each_other_in_the_order_of_the_text_and_show_before_and_after()
    {
        var hero = Mira();
        var (rows, results) = Work(
            hero, null, new StoryChange.Hp(-7, false), new StoryChange.Hp(2, false), new StoryChange.Slots(1, 2),
            new StoryChange.HitDice(10, 1), new StoryChange.Uses("rage", 2), new StoryChange.Experience(300),
            new StoryChange.Experience(50));

        using var _ = new AssertionScope();
        rows.Select(r => (r.Before, r.After, r.Ticked, r.Problem)).Should().Equal(
            ("20 of 30 HP", "13 of 30 HP", true, null),
            ("13 of 30 HP", "15 of 30 HP", true, null),
            ("4 of 4 level 1 slots", "2 of 4 level 1 slots", true, null),
            ("3 of 3 d10 Hit Dice", "2 of 3 d10 Hit Dice", true, null),
            ("3 of 3 Rage", "1 of 3 Rage", true, null),
            ("900 XP", "1200 XP", true, null),
            ("1200 XP", "1250 XP", true, null));
        var result = results.Should().ContainSingle().Subject;
        (result.HeroId, result.Stamp, result.Xp).Should().Be((1L, Stamp, 350));
        (result.Next.CurrentHp, result.Next.UsedSlots[0], result.Next.SpentHitDice[10]).Should().Be((15, 2, 1));
        result.Next.UsedFeatures["rage"].Used.Should().Be(2);
        hero.State.CurrentHp.Should().Be(20, "what was given is not changed");
    }

    [Fact]
    public void Has_so_many_uses_up_temporary_hit_points_and_ends_there_and_never_above_the_maximum()
    {
        using var _ = new AssertionScope();
        foreach (var (hp, temp, has) in new[] { (20, 5, 12), (10, 5, 12), (12, 5, 12), (20, 0, 30), (20, 3, 0) })
        {
            var next = Work(Mira(hp: hp, temp: temp), null, new StoryChange.Hp(has, true)).Results.Single().Next;
            (next.CurrentHp, next.TempHp).Should().Be((has, 0), $"{hp} and {temp} temporary, has {has}");
        }

        Work(Mira(temp: 5), null, new StoryChange.Hp(12, true)).Rows.Single().Before
            .Should().Be("20 of 30 HP, 5 temporary");
        var above = Work(Mira(), null, new StoryChange.Hp(31, true));
        above.Rows.Single().Problem.Should().NotBeNull();
        above.Results.Should().BeEmpty();
    }

    [Fact]
    public void A_change_that_cannot_be_made_is_named_and_does_not_stop_the_others()
    {
        var (rows, results) = Work(
            Mira(state: s => s.OwnCounters.Add(new OwnCounter("own", "Luck", 1, new(), new(), 0))), null,
            new StoryChange.Slots(1, 5), new StoryChange.Slots(3, 1), new StoryChange.PactSlots(1),
            new StoryChange.HitDice(8, 1), new StoryChange.HitDice(10, 4), new StoryChange.Uses("Rage", 4),
            new StoryChange.Uses("Ki", 1), new StoryChange.Hp(0, false), new StoryChange.Experience(0),
            new StoryChange.Experience(1_000_001), new StoryChange.Hp(-1, false));
        var twice = Work(
            Mira(state: s => s.OwnCounters.Add(new OwnCounter("own", "rage", 1, new(), new(), 0))), null,
            new StoryChange.Uses("Rage", 1));
        var full = Work(Mira(hp: 30), null, new StoryChange.Hp(1, false));

        using var _ = new AssertionScope();
        rows.SkipLast(1).Should().OnlyContain(r => !string.IsNullOrEmpty(r.Problem) && !r.Ticked);
        rows[^1].Problem.Should().BeNull();
        var next = results.Single().Next;
        (next.CurrentHp, next.UsedSlots[0], next.UsedFeatures.Count).Should().Be((19, 0, 0));
        twice.Rows.Single().Problem.Should().Contain("More than one");
        full.Rows.Single().Problem.Should().NotBeNull();

        (string Why, StoryHeroNow Hero)[] refused =
        [
            ("former", Mira(standing: HeroStanding.Former)), ("dead", Mira(standing: HeroStanding.Dead)),
            ("in a fight", Mira(inFight: true)), ("unreadable", Mira(unreadable: true)),
        ];
        foreach (var (why, hero) in refused)
        {
            var all = Work(hero, new Dictionary<string, bool> { ["1:0"] = true }, new StoryChange.Experience(5));
            all.Rows.Single().Problem.Should().NotBeNull(why);
            all.Rows.Single().Ticked.Should().BeFalse(why);
            all.Results.Should().BeEmpty(why);
        }
    }

    [Fact]
    public void A_hero_changed_since_the_story_starts_unticked_and_an_unticked_change_is_left_out()
    {
        using var _ = new AssertionScope();
        foreach (var day in new[] { StoryDay, StoryDay.AddDays(1) })
        {
            var old = Work(Mira(changedOn: day), null, new StoryChange.Hp(-7, false));
            old.Rows.Single().Ticked.Should().BeFalse();
            old.Rows.Single().Notice.Should().Contain("Changed since");
            old.Rows.Single().After.Should().Be("13 of 30 HP");
            old.Results.Should().BeEmpty();
            Work(Mira(changedOn: day), new Dictionary<string, bool> { ["1:0"] = true }, new StoryChange.Hp(-7, false))
                .Results.Single().Next.CurrentHp.Should().Be(13);
        }

        var middle = Work(
            Mira(), new Dictionary<string, bool> { ["1:1"] = false },
            new StoryChange.Hp(-7, false), new StoryChange.Hp(-5, false), new StoryChange.Hp(2, false));
        middle.Rows.Select(r => (r.Before, r.After, r.Ticked)).Should().Equal(
            ("20 of 30 HP", "13 of 30 HP", true),
            ("13 of 30 HP", "8 of 30 HP", false),
            ("13 of 30 HP", "15 of 30 HP", true));
        middle.Results.Single().Next.CurrentHp.Should().Be(15);
    }

    [Fact]
    public void Treasure_takes_the_books_names_and_an_unknown_one_starts_unticked()
    {
        var known = Treasure(new(Gold: 50), new("potion of healing", 2, false), new("LONGSWORD", 1, true));
        var unknown = Treasure(new(), new StoryItem("The miller's key", 1, true));
        var open = Treasure(new(), new StoryItem("+1 Weapon", 1, false));
        var (rows, results) = Work(Mira(state: s => s.Coins = new(Gold: 10)), null, known, unknown, open);
        var kept = Work(Mira(), new Dictionary<string, bool> { ["1:0"] = true }, unknown);
        var rich = Work(Mira(state: s => s.Coins = new(Gold: Coins.Max)), null, Treasure(new(Gold: 1)));
        var many = Treasure(new(), [.. Enumerable.Repeat(new StoryItem("Longsword", 1, false), 30)]);

        using var _ = new AssertionScope();
        rows[0].Should().Match<StoryChangeRow>(r => r.Ticked && r.Before == "10 gp"
            && r.After == "60 gp, Potion of Healing x2, Longsword (secret)");
        rows[1].Should().Match<StoryChangeRow>(r => !r.Ticked && r.Problem == null
            && r.Notice == "Not in the books: The miller's key.");
        rows[2].Problem.Should().Contain("+1 Weapon");
        var result = results.Single();
        (result.Coins, result.Next.Coins).Should().Be((new Coins(Gold: 50), new Coins(Gold: 60)));
        result.Items.Should().Equal(new StoryItem("Potion of Healing", 2, false), new StoryItem("Longsword", 1, true));
        kept.Results.Single().Items.Should().Equal(new StoryItem("The miller's key", 1, true));
        rich.Rows.Single().Problem.Should().NotBeNull();
        Work(Mira(), null, many, many).Rows[1].Problem.Should().NotBeNull("one story gives at most 50 lines");
    }

    [Fact]
    public void A_shared_amount_is_divided_and_rounded_down()
    {
        using var _ = new AssertionScope();
        foreach (var (total, heroes, each) in new[] { (1000, 3, 333), (1200, 4, 300), (2, 3, 0), (100, 0, 0) })
            StoryChanges.Share(total, heroes).Should().Be(each, $"{total} by {heroes}");
    }
}