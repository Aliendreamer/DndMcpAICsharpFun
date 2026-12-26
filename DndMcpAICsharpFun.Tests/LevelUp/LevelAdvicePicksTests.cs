using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Features.CharacterAdvice;
using DndMcpAICsharpFun.Features.LevelUp;
using DndMcpAICsharpFun.Features.LevelUp.Advice;

using Xunit;

namespace DndMcpAICsharpFun.Tests.LevelUp;

/// <summary>What of the model's answer becomes a pick, and which part of the conversation counts.</summary>
public sealed class LevelAdvicePicksTests
{
    private static StepChoice List(int count, IReadOnlyList<string>? taken = null) => new(
        ChoiceKeys.Spells, OpenChoiceKind.Spells, "Spells", count,
        [new("s1", "Shield", "PHB"), new("s2", "Sleep", "PHB"), new("s3", "Mage Armor", "PHB")], false, taken);

    private static readonly StepChoice Asi = new(
        ChoiceKeys.Asi, OpenChoiceKind.AbilityScoreOrFeat, "Ability score or feat", 1,
        [new("f1", "Tough", "PHB"),
         new("f2", "Skill Expert", "PHB", null, false,
             [new FeatAbility(new Dictionary<string, int>(), ["STR", "DEX", "CON"], 1)])],
        false);

    [Fact]
    public void Only_a_pick_of_the_level_that_the_conversation_names_is_taken()
    {
        const string talk = "Assistant: take Shield and Sleep, or Fireball. Then Skill Expert with Strength, "
                            + "or +2 to CON, or +1 Dex and +1 Con. Tough is fine. Shielding is not a word I mean.";

        using var _ = new AssertionScope();
        foreach (var (why, choice, said, expected) in new (string, StepChoice, string[], string?)[]
                 {
                     ("two named options", List(2), ["shield", "Sleep"], "Shield,Sleep"),
                     ("one of two asked", List(2), ["Shield"], "Shield"),
                     ("a made-up name", List(2), ["Fireball", "Shield"], "Shield"),
                     ("an option nobody named", List(2), ["Mage Armor"], null),
                     ("already taken", List(2, ["Shield"]), ["Shield", "Sleep"], "Sleep"),
                     ("more than asked", List(1), ["Shield", "Sleep"], null),
                     ("two to one ability", Asi, ["CON+2"], "CON+2"),
                     ("one and one, long names", Asi, ["Dexterity +1", "Constitution +1"], "DEX+1,CON+1"),
                     ("one point only", Asi, ["CON"], null),
                     ("an ability nobody named", Asi, ["WIS+2"], null),
                     ("a feat", Asi, ["Tough"], "feat:Tough"),
                     ("a feat with a pick of its own", Asi, ["Skill Expert", "STR"], "feat:Skill Expert|STR+1"),
                     ("the feat's own pick missing", Asi, ["Skill Expert"], null),
                     ("a feat as the list shows it", Asi, ["Skill Expert (STR +1)"], "feat:Skill Expert|STR+1"),
                     ("the list's whole hint", Asi, ["Skill Expert (choose 1 of STR, DEX, CON +1)"], null),
                     ("a made-up feat", Asi, ["Great Cleaver"], null),
                     ("nothing", Asi, [], null),
                 })
        {
            LevelAdvicePicks.Check(choice, said, talk).Should().Be(expected, why);
        }

        foreach (var unreadable in new[] { "I would take Shield.", "{\"picks\": 3}", "{broken", null })
            LevelAnswer.Picks(unreadable).Should().BeEmpty(unreadable);

        LevelAnswer.Picks("<think>x</think>```json\n{\"picks\":{\"spells\":[\"Shield\"],\"asi\":\"CON+2\"}}\n```")
            .Select(p => $"{p.Key}={string.Join('/', p.Value)}").Should().Equal("spells=Shield", "asi=CON+2");

        const string longer = "Player: take Shield of Faith or Fire Shield. I con the guard, +2 to wis.";
        string[] known = ["Shield of Faith", "Fire Shield", "Shield"];
        LevelAdvicePicks.Check(List(1), ["Shield"], longer, known).Should().BeNull("named only inside longer names");
        LevelAdvicePicks.Check(List(1), ["Shield"], longer + " And Shield.", known).Should().Be("Shield");
        LevelAdvicePicks.Check(Asi, ["CON+2"], longer).Should().BeNull("'con' as a word is not the ability");
        LevelAdvicePicks.Check(Asi, ["WIS+2"], longer).Should().Be("WIS+2", "a short form next to +2");

        var scores = new Dictionary<string, int> { ["STR"] = 20, ["DEX"] = 16, ["CON"] = 19, ["WIS"] = 10 };
        foreach (var (value, over) in new[]
                 {
                     ("CON+2", true), ("CON+1,DEX+1", false), ("feat:Skill Expert|STR+1", true),
                     ("feat:Skill Expert|DEX+1", false), ("feat:Tough", false),
                 })
        {
            LevelAdvicePicks.OverCap(Asi, value, scores).Should().Be(over, value);
        }

        LevelAdvicePicks.IsOpen(List(2), "Shield").Should().BeTrue("one of two");
        LevelAdvicePicks.IsOpen(List(2), "Shield,Sleep").Should().BeFalse();
    }

    [Fact]
    public void A_stored_answer_shows_in_the_panel_with_the_feats_own_pick()
    {
        using var _ = new AssertionScope();
        foreach (var stored in new[] { "feat:Skill Expert|DEX+1", "CON+2", "DEX+1,CON+1", "feat:Tough" })
            AsiAnswer.Of(ChoiceKeys.Asi, AsiAnswer.Read(ChoiceKeys.Asi, stored), Asi.Options).Should().Be(stored);
    }

    [Fact]
    public void The_conversation_counts_from_the_apps_opening_else_from_the_first_time_the_hero_is_named()
    {
        var opening = LevelChatOpening.For("Mira", 2, 5, 7, []);
        (string, string)[] turns =
        [
            ("user", "Mira died last week"), ("assistant", "sorry"),
            ("user", "hey! " + opening + " thx"), ("assistant", "Take Champion"),
            ("user", "give Mira the other one"), ("assistant", "Then Tough"),
        ];
        (string, string)[] unopened =
        [
            ("user", "rules?"), ("assistant", "Mira?"), ("user", "level up MIRA please"), ("assistant", "Champion"),
            ("user", "give Mira the other one"),
        ];

        // Snapshot 7 is this Mira's; 9 is another hero's, also a Mira (a copy).
        (string, string)[] others =
        [
            ("user", opening), ("assistant", "Take Champion"),
            ("user", LevelChatOpening.For("Borin", 1, 2, 3, [])), ("assistant", "Borin takes Tough"),
        ];
        (string, string)[] namesake =
        [
            ("user", LevelChatOpening.For("Mira", 2, 5, 9, [])), ("assistant", "Take Sleep"),
            ("user", "so Mira gets sleep"),
        ];
        (string, string)[] far = [("user", opening), ("assistant", "Champion"), ("user", "what is a long rest? " + new string('x', 60))];
        static string? Read((string, string)[] said, string hero = "Mira", int max = LevelAdvicePicks.ConversationMax) =>
            LevelAdvicePicks.Conversation(said, hero, [7], max).Text;

        using var _ = new AssertionScope();
        Read(turns).Should()
            .StartWith("Player: hey! Help me plan").And.Contain("Take Champion").And.EndWith("Then Tough");
        Read(unopened).Should().StartWith("Player: level up MIRA please").And.EndWith("other one");
        Read(unopened, "Mir").Should().BeNull("a part of a word is not the hero");
        Read([("assistant", "Mira")]).Should().BeNull("only the player names the hero");
        Read(turns, max: 70).Should()
            .Be("Player: give Mira the other one\nAssistant: Then Tough", "only whole messages are kept");
        Read(others).Should().EndWith("Take Champion", "another hero's talk is not this one's");
        Read(namesake).Should().BeNull("the other Mira's talk");
        LevelAdvicePicks.Conversation(far, "Mira", [7], max: 90).Should()
            .Be(((string?)null, true), "what is left says nothing about the hero");

        // The class last taken, unless the conversation names the one the model says.
        var classes = LevelAdvicePicks.Classes(
            new Dictionary<int, string> { [6] = "rogue", [7] = "Wizard" }, "Fighter", ["Fighter", "Rogue", "Wizard"],
            "Take a Rogue level at six.", from: 5, to: 7);
        classes.Should().Equal(new Dictionary<int, string> { [5] = "Fighter", [6] = "Rogue", [7] = "Rogue" });
    }
}
