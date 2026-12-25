using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.Stories;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Campaign;

/// <summary>The head lines of the tags that change heroes and the stash.</summary>
public sealed class StoryHeadsTests
{
    [Fact]
    public void Hit_points_spending_and_uses_are_read_and_the_rest_asks()
    {
        using var _ = new AssertionScope();
        (string Head, Func<string, (string Subject, StoryChange? Change, string? Problem)> Read, string Subject,
            StoryChange Change)[] good =
        [
            ("Mira -7", StoryHeads.Hp, "Mira", new StoryChange.Hp(-7, false)),
            ("Mira +5", StoryHeads.Hp, "Mira", new StoryChange.Hp(5, false)),
            ("Mira the Red 12", StoryHeads.Hp, "Mira the Red", new StoryChange.Hp(12, true)),
            ("Mira slot 1 x2", StoryHeads.Spent, "Mira", new StoryChange.Slots(1, 2)),
            ("Mira the Red Pact", StoryHeads.Spent, "Mira the Red", new StoryChange.PactSlots(1)),
            ("Mira hit die d8 x2", StoryHeads.Spent, "Mira", new StoryChange.HitDice(8, 2)),
            // Where the hero's name ends is known only with the heroes.
            ("Mira Second Wind x2", StoryHeads.Use, "Mira Second Wind", new StoryChange.Uses("", 2)),
            ("Mira Rage", StoryHeads.Use, "Mira Rage", new StoryChange.Uses("", 1)),
        ];
        foreach (var row in good)
            row.Read(row.Head).Should().Be((row.Subject, row.Change, (string?)null), row.Head);

        (string Head, Func<string, (string Subject, StoryChange? Change, string? Problem)> Read)[] bad =
        [
            ("", StoryHeads.Hp), ("Mira", StoryHeads.Hp), ("-7", StoryHeads.Hp), ("Mira seven", StoryHeads.Hp),
            ("Mira 99999999999", StoryHeads.Hp), ("Mira slot", StoryHeads.Spent), ("Mira slot 1 x0", StoryHeads.Spent),
            ("pact x1", StoryHeads.Spent), ("Mira Rage", StoryHeads.Spent), ("Mira hit die 8", StoryHeads.Spent),
            ("", StoryHeads.Use), ("Mira", StoryHeads.Use), ("Mira Rage x0", StoryHeads.Use),
        ];
        foreach (var row in bad)
        {
            var read = row.Read(row.Head);
            read.Change.Should().BeNull(row.Head);
            read.Problem.Should().NotBeNullOrEmpty(row.Head);
        }
    }

    [Fact]
    public void Experience_says_how_it_is_given_or_leaves_it_unsaid_and_never_guesses_an_amount()
    {
        (string Head, XpHead Read)[] rows =
        [
            ("each 300", new(XpTo.Each, "", 300)),
            ("Shared 1200", new(XpTo.Shared, "", 1200)),
            ("Mira the Red +300", new(XpTo.Hero, "Mira the Red", 300)),
            ("300", new(XpTo.Unsaid, "", 300)),
            ("", new(XpTo.Unsaid, "", null)),
            ("each", new(XpTo.Each, "", null)),
            ("Mira", new(XpTo.Hero, "Mira", null)),
            ("each 0", new(XpTo.Each, "", null)),
            ("Mira -5", new(XpTo.Hero, "Mira", null)),
            ("shared 1000001", new(XpTo.Shared, "", null)),
        ];

        using var _ = new AssertionScope();
        foreach (var row in rows) StoryHeads.Xp(row.Head).Should().Be(row.Read, row.Head);
    }

    [Fact]
    public void Treasure_adds_up_coins_and_reads_items_and_asks_about_what_it_cannot_read()
    {
        using var _ = new AssertionScope();
        var mira = StoryHeads.Treasure("Mira: 50 gp, 20gp, 3 sp, Potion of Healing x2, Cursed Ring (secret)", "");
        mira.Problem.Should().BeNull();
        (mira.Subject, mira.Party, mira.Coins).Should().Be(("Mira", false, new Coins(Silver: 3, Gold: 70)));
        mira.Items.Should().Equal(new StoryItem("Potion of Healing", 2, false), new StoryItem("Cursed Ring", 1, true));

        var party = StoryHeads.Treasure("Party:", "Shield, +1\n\nRope x2\n1 pp");
        party.Problem.Should().BeNull();
        (party.Party, party.Coins).Should().Be((true, new Coins(Platinum: 1)));
        party.Items.Should().Equal(new StoryItem("Shield, +1", 1, false), new StoryItem("Rope", 2, false));

        StoryHeads.Treasure("Mira: Ring (secret) x3", "").Items.Should().Equal(new StoryItem("Ring", 3, true));

        string[] bad =
        [
            "Mira 50 gp", ": 5 gp", "Mira:", "Mira: 0 gp", "Mira: -5 gp", "Mira: Rope x0", "Mira: Rope x1000",
            "Mira: 50 gold", "Mira: 1,200 gp", "Mira: 1000000 gp, 1 gp", "Mira: (secret)", "party: Ring (secret)",
            $"Mira: {new string('a', 201)}", "Mira: " + string.Join(", ", Enumerable.Repeat("Rope", 51)),
        ];
        foreach (var head in bad) StoryHeads.Treasure(head, "").Problem.Should().NotBeNullOrEmpty(head);
    }
}