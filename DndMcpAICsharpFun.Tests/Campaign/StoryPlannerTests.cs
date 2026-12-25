using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Sessions;
using DndMcpAICsharpFun.Features.Campaigns.Stories;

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
    public void Which_session_it_goes_into_and_what_is_not_saved()
    {
        var text = Head + "#with Mira, Bob\n#history A\nb\n#fight Ambush\nstuff";
        var open = Plan(text.Replace("Bob", "Thorn"), open: Past);
        var chosenNew = Plan(text.Replace("Bob", "Thorn"), open: Past, newSession: true);
        var otherDay = Plan(text.Replace("Bob", "Thorn"), open: Today);
        var before = Plan("Dear diary\n\n" + Head);
        var today = Plan("#session 2026-12-25");

        using var scope = new AssertionScope();
        open.IntoOpenSession.Should().BeTrue("the open session is of the same day");
        open.HeroIds.Should().BeEmpty("who is there is chosen on the Game table");
        open.Lines.Select(l => l.State).Should().Equal(
            StoryLineState.Ready, StoryLineState.NotSaved, StoryLineState.Ready, StoryLineState.NotSaved);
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