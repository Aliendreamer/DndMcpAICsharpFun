using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Chat;

using Microsoft.Extensions.AI;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Chat;

public sealed class ChatCardsTests
{
    private static string Entry(string id, string name, string type = "Monster", string book = "MM", string? edition = "2014") =>
        $$"""{"id":"{{id}}","name":"{{name}}","type":"{{type}}","sourceBook":"{{book}}"{{(edition is null ? "" : $",\"edition\":\"{edition}\"")}}}""";

    private static ToolCallTrace Call(params string[] entries) =>
        new("search_entities", "{}", "[" + string.Join(",", entries) + "]", null);

    private static IReadOnlyList<string> Pick(string? answer, ToolCallTrace call, DndVersion edition = DndVersion.Edition2014) =>
        ChatCards.Pick(answer, [call], edition);

    [Fact]
    public void Nothing_named_other_types_and_broken_results_give_none()
    {
        var call = Call(Entry("g", "Goblin"));
        Pick("A dragon sleeps.", call).Should().BeEmpty();
        Pick(null, call).Should().BeEmpty();
        ChatCards.Pick("The Goblin hides.", [], DndVersion.Edition2014).Should().BeEmpty();
        Pick("The Goblin hides.", new ToolCallTrace("x", "{}", Call(Entry("g", "Goblin")).Result, "boom")).Should().BeEmpty();
        Pick("The Goblin hides.", new ToolCallTrace("x", "{}", "No results found.", null)).Should().BeEmpty();

        Pick("The Fighter and Goblin Lore.", Call(
            Entry("c", "Fighter", "Class"), Entry("l", "Goblin Lore", "Lore"))).Should().BeEmpty();
        Pick("The Goblin.", Call("""{"id":"g","name":"Goblin","sourceBook":"MM"}""")).Should().BeEmpty();
        Pick("The Goblin.", Call("""{"name":"Goblin","type":"Monster","sourceBook":"MM"}""")).Should().BeEmpty();

        Pick("The Goblin.", new ToolCallTrace("x", "{}", "{", null)).Should().BeEmpty();
        Pick("The Goblin.", new ToolCallTrace("x", "{}", "[1,", null)).Should().BeEmpty();
        Pick("The Goblin.", new ToolCallTrace("x", "{}", "[1,2,\"Goblin\"]", null)).Should().BeEmpty();
    }

    [Fact]
    public void A_name_is_a_whole_word_with_its_marks_and_accents()
    {
        using var _ = new AssertionScope();
        foreach (var (answer, call, expected) in new (string, ToolCallTrace, string[])[]
        {
            ("a bright light", Call(Entry("l", "Light", "Spell", "PHB")), []),       // one-word name needs a capital
            ("Cast Light.", Call(Entry("l", "Light", "Spell", "PHB")), ["l"]),
            ("Cast **Light**.", Call(Entry("l", "Light", "Spell", "PHB")), ["l"]),
            ("Goblins and a Hobgoblin attack.", Call(Entry("g", "Goblin")), []),     // part of a word
            ("Cast _Light_ now.", Call(Entry("l", "Light", "Spell", "PHB")), ["l"]),
            ("A __Goblin__ hides.", Call(Entry("g", "Goblin")), ["g"]),
            ("A Will-o'-Wisp drifts.", Call(Entry("w", "Will-o'-Wisp")), ["w"]),
            ("Take the +1 Longsword.", Call(Entry("s", "+1 Longsword", "MagicItem", "DMG")), ["s"]),
            ("The Pégase flies.", Call(Entry("p", "Pégase")), ["p"]),
            // decomposed e + combining accent in the answer, precomposed in the entry
            ("The Pe\u0301gase flies.", Call(Entry("p", "Pégase")), ["p"]),
            ("Use Melf's Acid Arrow.", Call(Entry("a", "Melf’s Acid Arrow", "Spell", "PHB")), ["a"]),
            ("Use Melf’s Acid Arrow.", Call(Entry("a", "Melf's Acid Arrow", "Spell", "PHB")), ["a"]),
        })
        {
            Pick(answer, call).Should().Equal(expected, answer);
        }
    }

    [Fact]
    public void Part_of_a_longer_looked_up_name_does_not_count()
    {
        var call = Call(Entry("g", "Goblin"), Entry("b", "Goblin Boss"));
        Pick("The Goblin Boss leads.", call).Should().Equal("b");
        Pick("The Goblin Boss leads each Goblin.", call).Should().Equal("b", "g");
    }

    [Fact]
    public void First_three_in_answer_order()
    {
        var call = Call(Entry("1", "Ogre"), Entry("2", "Troll"), Entry("3", "Wolf"), Entry("4", "Orc"), Entry("5", "Bear"));
        Pick("Orc, then Bear, then Wolf, then Troll, then Ogre.", call).Should().Equal("4", "5", "3");
    }

    [Fact]
    public void Entries_that_share_a_name_are_settled_by_edition_and_kind()
    {
        using var _ = new AssertionScope();
        var goblins = Call(Entry("old", "Goblin", edition: "2014"), Entry("new", "Goblin", book: "MM24", edition: "2024"));
        var acolyte = Call(Entry("bg", "Acolyte", "Background", "XPHB", "2024"), Entry("m", "Acolyte", "Monster", "MM", "2014"));
        foreach (var (name, answer, call, edition, expected) in new (string, string, ToolCallTrace, DndVersion, string[])[]
        {
            ("the chat's edition wins (2024)", "The Goblin.", goblins, DndVersion.Edition2024, ["new"]),
            ("the chat's edition wins (2014)", "The Goblin.", goblins, DndVersion.Edition2014, ["old"]),
            ("the only edition looked up", "The Goblin.", Call(Entry("new", "Goblin", book: "MM24", edition: "2024")),
                DndVersion.Edition2014, ["new"]),
            ("same-named lore first does not hide the card", "The Beholder floats.",
                Call(Entry("lore", "Beholder", "Lore"), Entry("m", "Beholder")), DndVersion.Edition2014, ["m"]),
            ("longer-named lore shadows a shorter card", "Read the Goblin Lore.",
                Call(Entry("lore", "Goblin Lore", "Lore"), Entry("g", "Goblin")), DndVersion.Edition2014, []),
            ("another thing in the chat's edition", "The Acolyte prays.", acolyte, DndVersion.Edition2024, []),
            ("another thing in the other edition", "The Acolyte prays.", acolyte, DndVersion.Edition2014, ["m"]),
            ("another thing first in the same edition", "The Champion fights.",
                Call(Entry("sc", "Champion", "Subclass", "PHB"), Entry("m", "Champion", "Monster", "MM")),
                DndVersion.Edition2014, []),
            ("a same-named rule does not hide the item", "Throw the Net.",
                Call(Entry("r", "Net", "Rule", "PHB"), Entry("i", "Net", "Item", "PHB")), DndVersion.Edition2014, ["i"]),
        })
        {
            Pick(answer, call, edition).Should().Equal(expected, name);
        }
    }

    [Fact]
    public void Reads_list_entities_rows()
    {
        var rows = $$"""{"total":1,"rows":[{"id":"g","name":"[2014] Goblin","type":"Monster","sourceBook":"MM"}]}""";
        Pick("The Goblin.", new ToolCallTrace("list_entities", "{}", rows, null)).Should().Equal("g");
        Pick("The Goblin.", new ToolCallTrace("get_entity", "{}", Entry("g", "Goblin"), null)).Should().Equal("g");
    }

    [Fact]
    public void Same_named_lore_first_does_not_hide_the_card()
    {
        var call = Call(Entry("lore", "Beholder", "Lore"), Entry("m", "Beholder"));
        Pick("The Beholder floats.", call).Should().Equal("m");
    }

    [Fact]
    public void Lore_with_a_longer_name_still_shadows_a_shorter_card()
    {
        var call = Call(Entry("lore", "Goblin Lore", "Lore"), Entry("g", "Goblin"));
        Pick("Read the Goblin Lore.", call).Should().BeEmpty();
    }

    [Fact]
    public void A_lone_surrogate_in_one_tool_result_skips_only_that_call()
    {
        var bad = new ToolCallTrace("x", "{}", """[{"id":"b","name":"Bad\ud800","type":"Monster","sourceBook":"MM"}]""", null);
        var good = Call(Entry("g", "Goblin"));
        ChatCards.Pick("The Goblin hides.", [bad, good], DndVersion.Edition2014).Should().Equal("g");
    }

    [Fact]
    public void Encounter_group_without_monster_is_skipped()
    {
        var call = new ToolCallTrace("build_encounter", "{}",
            """{"difficulty":"Medium","groups":[{"count":2},{"monster":null,"count":1},{"monster":{"id":"mm14.monster.goblin","name":"Goblin"},"count":3}]}""", null);
        Pick("The Goblin hides.", call).Should().Equal("mm14.monster.goblin");
    }
}