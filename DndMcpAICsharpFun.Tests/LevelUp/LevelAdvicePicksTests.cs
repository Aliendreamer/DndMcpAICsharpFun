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
    public void The_conversation_counts_from_the_last_message_that_names_the_hero_and_keeps_its_newest_end()
    {
        (string, string)[] turns =
        [
            ("user", "Level up Mira please"), ("assistant", "old advice"),
            ("user", "And now MIRA again"), ("assistant", "Mira should take Sleep"), ("user", "ok"),
        ];

        using var _ = new AssertionScope();
        var part = LevelAdvicePicks.Conversation(turns, "Mira")!;
        part.Should().StartWith("Player: And now MIRA again").And.EndWith("Player: ok").And.NotContain("old advice");
        LevelAdvicePicks.Conversation(turns, "Mir").Should().BeNull("a part of a word is not the hero");
        LevelAdvicePicks.Conversation([("assistant", "Mira")], "Mira").Should().BeNull("only the player names the hero");
        LevelAdvicePicks.Conversation(turns, "Mira", max: 30).Should()
            .EndWith("Player: ok").And.NotContain("And now");

        // The class last taken, unless the conversation names the one the model says.
        var classes = LevelAdvicePicks.Classes(
            new Dictionary<int, string> { [6] = "rogue", [7] = "Wizard" }, "Fighter", ["Fighter", "Rogue", "Wizard"],
            "Take a Rogue level at six.", from: 5, to: 7);
        classes.Should().Equal(new Dictionary<int, string> { [5] = "Fighter", [6] = "Rogue", [7] = "Rogue" });
    }
}
