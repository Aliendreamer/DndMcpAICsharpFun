using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Sessions;
using DndMcpAICsharpFun.Features.Campaigns.State;
using DndMcpAICsharpFun.Features.Campaigns.Stories;
using DndMcpAICsharpFun.Features.Encounters.Treasure;

namespace DndMcpAICsharpFun.Tests.Campaign;

public sealed class StoryPlannerTests
{
    private static readonly DateOnly Today = new(2026, 12, 25);
    private static readonly DateOnly Past = new(2026, 12, 20);

    private static readonly StoryHero Mira = new(1, 10, "Mira", OwnerPlays: true);
    private static readonly StoryHero Red = new(2, 11, "Mira the Red", OwnerPlays: true);
    private static readonly StoryHero Thorn = new(3, 12, "Thorn", OwnerPlays: true);
    private static readonly StoryHero Ash = new(4, 13, "Ash", OwnerPlays: true);
    private static readonly StoryHero OtherAsh = new(5, 14, "ash", OwnerPlays: true);
    private static readonly StoryHero Gone = new(6, 15, "Gwen", OwnerPlays: false);

    private const string Head = "#session 2026-12-20 The mill\n";

    private static StoryPlan Plan(string text, DateOnly? open = null, bool newSession = false) => StoryPlanner.Plan(
        StoryParser.Parse(text), new StoryContext(Today, [Mira, Red, Thorn, Ash, OtherAsh, Gone], open), newSession);

    private static StoryPlan PlanHeroes(
        string text, DateOnly? open = null, long[]? joined = null, Dictionary<string, bool>? ticks = null)
    {
        StoryHero[] heroes = [Mira, Red, Thorn, Ash, OtherAsh, Gone];
        var context = new StoryContext(Today, heroes, open)
        {
            Now =
            [
                .. heroes.Select(h => new StoryHeroNow(
                    h.Id, h.Name, new CharacterSheet { MaxHitPoints = 30 }, new HeroState { HeroId = h.Id, CurrentHp = 20 },
                    new HeroBooks(new Dictionary<string, int?>(), [], DndVersion.Edition2014), HeroStanding.Active,
                    InFight: false, ChangedOn: new DateOnly(2026, 12, 1))),
            ],
            Joined = joined ?? [],
            Ticks = ticks ?? [],
            Names = ItemNames.Of(
                [new("Longsword", "Martial Melee Weapon", "Mundane", "PHB")],
                new TreasureBook([]), DndVersion.Edition2014),
        };
        return StoryPlanner.Plan(StoryParser.Parse(text), context, newSession: false);
    }

    [Fact]
    public void The_tags_about_heroes_give_one_change_per_line_and_hero_and_the_stash_its_own()
    {
        const string text = Head + "#xp shared 1000\n#hp mira the red -7\n#use Mira Second Wind\n"
            + "#treasure Thorn: 5 gp\n#treasure party: 120 gp, Rope x2\n#with Mira, Thorn, Mira the Red\n#xp each 10\n"
            + "#xp Thorn 5\n#xp shared 2";

        var plan = PlanHeroes(text, ticks: new() { ["2:3"] = false });
        var open = PlanHeroes(Head + "#xp each 10", open: Past, joined: [Thorn.Id]);

        using var scope = new AssertionScope();
        plan.CanSave.Should().BeTrue();
        plan.Changes.Select(c => (c.Of.Key, c.Of.HeroId)).Should().Equal(
            ("2:1", Mira.Id), ("2:2", Red.Id), ("2:3", Thorn.Id), ("3:2", Red.Id), ("4:1", Mira.Id), ("5:3", Thorn.Id),
            ("8:1", Mira.Id), ("8:2", Red.Id), ("8:3", Thorn.Id), ("9:3", Thorn.Id));
        // No counter of that name: listed with the reason, and the story goes on.
        plan.Lines.Single(l => l.Line == 4).State.Should().Be(StoryLineState.NotSaved);
        plan.Changes.Single(c => c.Of.Key == "4:1").Problem.Should().Be("No counter is named Second Wind.");
        plan.Lines.Single(l => l.Line == 10).State.Should().Be(StoryLineState.NotSaved, "2 shared by 3 is nothing");
        plan.Results.Select(r => (r.HeroId, r.Xp, r.Next.CurrentHp, r.Coins.Gold)).Should().BeEquivalentTo(
        [
            (Mira.Id, 343, 20, 0), (Red.Id, 343, 13, 0),
            // His share is unticked; the others' stays what it was.
            (Thorn.Id, 15, 20, 5),
        ]);
        plan.Stash.Should().ContainSingle().Which.Should().Match<StoryStashRow>(
            s => s.Key == "6:party" && s.Ticked == false && s.Coins.Gold == 120 && s.Notice == "Not in the books: Rope.");
        open.Changes.Should().ContainSingle().Which.Of.HeroId.Should().Be(Thorn.Id, "whoever joined the open session");
    }

    [Fact]
    public void A_fights_hit_points_are_one_change_per_hero_in_the_order_of_the_text()
    {
        const string text = Head + "#hp Thorn -2\n#fight Ambush\n#fighters Thorn, Mira, Rat\n#round 1\n"
            + "Rat hits Thorn for 5, Thorn heals Thorn 3, Mira heals Mira 50, Rat hits Mira for 1\n#round 2\n"
            + "Mira down\n#hp Thorn -1";

        var plan = PlanHeroes(text);
        var unticked = PlanHeroes(text, ticks: new() { [$"3:{Thorn.Id}"] = false });

        using var scope = new AssertionScope();
        plan.CanSave.Should().BeTrue();
        plan.Changes.Select(c => (c.Of.Key, c.Before, c.After)).Should().Equal(
            ($"2:{Thorn.Id}", "20 of 30 HP", "18 of 30 HP"),
            ($"3:{Thorn.Id}", "18 of 30 HP", "16 of 30 HP"),
            ($"3:{Mira.Id}", "20 of 30 HP", "0 of 30 HP"),
            ($"9:{Thorn.Id}", "16 of 30 HP", "15 of 30 HP"));
        unticked.Results.Single(r => r.HeroId == Thorn.Id).Next.CurrentHp.Should().Be(17);
        plan.Fights.Should().ContainSingle().Which.Name.Should().Be("Ambush");
    }

    [Fact]
    public void A_tag_about_heroes_that_can_not_be_read_or_matched_asks()
    {
        string[] lines =
        [
            "#hp Bob -1", "#hp Ash -1", "#hp Mira", "#hp Mira -1\nand more", "#spent Mira the slot 1", "#use Mira",
            "#xp 300", "#xp Mira", "#xp each 10", "#treasure Mira: +1 Weapon", "#treasure party: +1 Weapon",
            "#treasure Bob: 1 gp", "#treasure 1 gp",
        ];

        using var scope = new AssertionScope();
        foreach (var line in lines)
        {
            var plan = PlanHeroes(Head + line);
            plan.Lines[^1].State.Should().Be(StoryLineState.Asks, line);
            plan.Lines[^1].Problem.Should().NotBeNullOrEmpty(line);
            plan.CanSave.Should().BeFalse(line);
            plan.Results.Should().BeEmpty(line);
            plan.Stash.Should().BeEmpty(line);
        }
    }

    [Fact]
    public void A_full_story_becomes_entries_in_the_order_of_the_text()
    {
        var plan = Plan(
            Head + "#with mira, Thorn, Mira\n#history The old mill\nThe miller.\n#note The miller lied\nA key.\n"
            + "#roll mira the red Stealth 12\n#roll Mira Perception 17");

        using var scope = new AssertionScope();
        plan.CanSave.Should().BeTrue();
        (plan.Date, plan.Title, plan.IntoOpenSession).Should().Be((Past, "The mill", false));
        plan.HeroIds.Should().Equal(Mira.Id, Thorn.Id);
        plan.Entries.Should().Equal(
            new StoryEntry(StoryTag.History, "The old mill", "The miller.", null),
            new StoryEntry(StoryTag.Note, "The miller lied", "A key.", null),
            // The longest name wins, so "the red" is not part of the words.
            new StoryEntry(StoryTag.Roll, "Stealth", "", new StoryRoll(Red.Id, "Mira the Red", "Stealth", 12)),
            new StoryEntry(StoryTag.Roll, "Perception", "", new StoryRoll(Mira.Id, "Mira", "Perception", 17)));
        plan.Lines.Select(l => (l.Line, l.State)).Should().Equal(
            (1, StoryLineState.Ready), (2, StoryLineState.Ready), (3, StoryLineState.Ready),
            (5, StoryLineState.Ready), (7, StoryLineState.Ready), (8, StoryLineState.Ready));
        plan.Lines[2].Text.Should().Contain("The old mill").And.Contain("The miller.", "the preview shows what is saved");
    }

    [Fact]
    public void Whatever_can_not_be_saved_as_written_asks_and_nothing_is_guessed()
    {
        var longTitle = new string('x', HistoryRepository.TitleMax + 1);
        var longSessionTitle = new string('x', SessionRepository.TitleMax + 1);
        var longBody = new string('x', HistoryRepository.BodyMax + 1);
        var longWords = new string('x', 101);
        (string Name, string Text, int Line)[] table =
        [
            ("an unknown hero in #with", Head + "#with Mira, Bob", 2),
            ("a name two heroes use", Head + "#with Ash", 2),
            ("a hero whose player left", Head + "#with Gwen", 2),
            ("an unknown hero in a roll", Head + "#roll Bob Stealth 3", 2),
            ("a roll of a name two heroes use", Head + "#roll Ash Stealth 3", 2),
            ("a name that only starts like a hero's", Head + "#roll Thorny Stealth 3", 2),
            ("a roll without a total", Head + "#roll Mira Stealth", 2),
            ("words too long for a roll", Head + $"#roll Mira {longWords} 3", 2),
            ("no #session", "#history A\nb", 1),
            ("two #session", Head + "#session 2026-12-21 Again", 2),
            ("no date", "#session The mill", 1),
            ("a future date", "#session 2026-12-26 Soon", 1),
            ("a session title too long", "#session 2026-12-20 " + longSessionTitle, 1),
            ("no history title", Head + "#history\ntext", 2),
            ("a history title too long", Head + "#history " + longTitle, 2),
            ("a history text too long", Head + "#history A\n" + longBody, 2),
            ("a note title too long", Head + "#note " + longTitle, 2),
            ("a note text too long", Head + "#note A\n" + longBody, 2),
            ("a mistyped tag", Head + "#histroy The mill", 2),
            ("text that would be lost under #session", Head + "We met at night.", 1),
            ("text that would be lost under #with", Head + "#with Mira\nlate", 2),
            ("text that would be lost under #roll", Head + "#roll Mira Stealth 3\nlate", 2),
            ("a text over the whole limit", Head + string.Concat(Enumerable.Repeat(
                "#history A\n" + new string('x', HistoryRepository.BodyMax) + "\n", 3)), 1),
        ];

        using var scope = new AssertionScope();
        foreach (var (name, text, line) in table)
        {
            var plan = Plan(text);
            plan.CanSave.Should().BeFalse(name);
            var asks = plan.Lines.Where(l => l.State == StoryLineState.Asks).ToList();
            asks.Should().NotBeEmpty(name);
            asks.Should().OnlyContain(l => l.Line == line && !string.IsNullOrEmpty(l.Problem), name);
        }

        Plan(Head + "#histroy The mill").Lines[1].Text.Should().Contain("#histroy");
    }

    [Fact]
    public void A_campaign_of_another_game_takes_only_history_and_notes()
    {
        const string text = Head + "#with Mira\n#history The bridge\nIt fell.\n#xp each 10\n#hp Mira -7\n#treasure party: 5 gp\n"
            + "#fight Ambush\n#note Who did it?\n#histroy Typo";
        var plan = StoryPlanner.Plan(
            StoryParser.Parse(text), new StoryContext(Today, [Mira], null) { Game = GameSystem.Cosmere }, newSession: false);

        using var scope = new AssertionScope();
        plan.Entries.Select(e => e.Tag).Should().Equal(StoryTag.History, StoryTag.Note);
        plan.HeroIds.Should().BeEmpty();
        (plan.Changes.Count, plan.Results.Count, plan.Stash.Count, plan.Fights.Count).Should().Be((0, 0, 0, 0));
        plan.Lines.Where(l => l.State == StoryLineState.NotSaved).Should().HaveCount(5, "what is left out is named");
        plan.CanSave.Should().BeFalse("a tag nobody knows still asks");
    }

    [Fact]
    public void Which_session_it_goes_into_and_what_is_not_saved()
    {
        var text = Head + "#with Mira, Bob\n#history A\nb\n#fight Ambush";
        var open = Plan(text.Replace("Bob", "Thorn"), open: Past);
        var chosenNew = Plan(text.Replace("Bob", "Thorn"), open: Past, newSession: true);
        var otherDay = Plan(text.Replace("Bob", "Thorn"), open: Today);
        var before = Plan("Dear diary\n\n" + Head);
        var today = Plan("#session 2026-12-25");

        using var scope = new AssertionScope();
        open.IntoOpenSession.Should().BeTrue("the open session is of the same day");
        open.HeroIds.Should().BeEmpty("who is there is chosen on the Game table");
        open.Lines.Select(l => l.State).Should().Equal(
            StoryLineState.Ready, StoryLineState.NotSaved, StoryLineState.Ready, StoryLineState.Ready);
        open.CanSave.Should().BeTrue("what is not saved asks nothing");
        Plan(text, open: Past).CanSave.Should().BeTrue("an unsaved #with is not checked");

        chosenNew.IntoOpenSession.Should().BeFalse("the DM asked for a new one");
        chosenNew.HeroIds.Should().Equal(Mira.Id, Thorn.Id);
        otherDay.IntoOpenSession.Should().BeFalse("the open session is of another day");

        before.CanSave.Should().BeTrue();
        before.Lines.Select(l => (l.Line, l.State)).Should().Equal((1, StoryLineState.NotSaved), (1 + 2, StoryLineState.Ready));
        today.CanSave.Should().BeTrue("today is not the future");
    }
}