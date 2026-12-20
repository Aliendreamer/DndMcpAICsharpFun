using AwesomeAssertions;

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
    public void Named_monster_only()
    {
        var call = Call(Entry("g", "Goblin"), Entry("h", "Hobgoblin"));
        Pick("The Goblin hides.", call).Should().Equal("g");
    }

    [Fact]
    public void Nothing_named_or_looked_up_gives_none()
    {
        var call = Call(Entry("g", "Goblin"));
        Pick("A dragon sleeps.", call).Should().BeEmpty();
        Pick(null, call).Should().BeEmpty();
        ChatCards.Pick("The Goblin hides.", [], DndVersion.Edition2014).Should().BeEmpty();
        Pick("The Goblin hides.", new ToolCallTrace("x", "{}", Call(Entry("g", "Goblin")).Result, "boom")).Should().BeEmpty();
        Pick("The Goblin hides.", new ToolCallTrace("x", "{}", "No results found.", null)).Should().BeEmpty();
    }

    [Fact]
    public void Other_types_give_none()
    {
        Pick("The Fighter and Goblin Lore.", Call(
            Entry("c", "Fighter", "Class"), Entry("l", "Goblin Lore", "Lore"))).Should().BeEmpty();
        Pick("The Goblin.", Call("""{"id":"g","name":"Goblin","sourceBook":"MM"}""")).Should().BeEmpty();
        Pick("The Goblin.", Call("""{"name":"Goblin","type":"Monster","sourceBook":"MM"}""")).Should().BeEmpty();
    }

    [Fact]
    public void One_word_name_needs_a_capital()
    {
        var call = Call(Entry("l", "Light", "Spell", "PHB"));
        Pick("a bright light", call).Should().BeEmpty();
        Pick("Cast Light.", call).Should().Equal("l");
        Pick("Cast **Light**.", call).Should().Equal("l");
    }

    [Fact]
    public void Longer_name_matches_whatever_the_case()
    {
        Pick("you cast magic missile", Call(Entry("m", "Magic Missile", "Spell", "PHB"))).Should().Equal("m");
    }

    [Fact]
    public void Part_of_a_word_is_not_a_name()
    {
        var call = Call(Entry("g", "Goblin"));
        Pick("Goblins and a Hobgoblin attack.", call).Should().BeEmpty();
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
    public void Chats_edition_wins_for_one_name()
    {
        var call = Call(Entry("old", "Goblin", edition: "2014"), Entry("new", "Goblin", book: "MM24", edition: "2024"));
        Pick("The Goblin.", call, DndVersion.Edition2024).Should().Equal("new");
        Pick("The Goblin.", call, DndVersion.Edition2014).Should().Equal("old");
        Pick("The Goblin.", Call(Entry("new", "Goblin", book: "MM24", edition: "2024")), DndVersion.Edition2014).Should().Equal("new");
    }

    [Fact]
    public void Reads_list_entities_rows()
    {
        var rows = $$"""{"total":1,"rows":[{"id":"g","name":"[2014] Goblin","type":"Monster","sourceBook":"MM"}]}""";
        Pick("The Goblin.", new ToolCallTrace("list_entities", "{}", rows, null)).Should().Equal("g");
        Pick("The Goblin.", new ToolCallTrace("get_entity", "{}", Entry("g", "Goblin"), null)).Should().Equal("g");
    }

    [Fact]
    public void Apostrophes_match()
    {
        var call = Call(Entry("a", "Melf's Acid Arrow", "Spell", "PHB"));
        Pick("Use Melf’s Acid Arrow.", call).Should().Equal("a");
    }

    [Fact]
    public void Chats_edition_wins_whichever_copy_comes_first()
    {
        var call = Call(Entry("new", "Goblin", book: "MM24", edition: "2024"), Entry("old", "Goblin", edition: "2014"));
        Pick("The Goblin.", call, DndVersion.Edition2014).Should().Equal("old");
        Pick("The Goblin.", call, DndVersion.Edition2024).Should().Equal("new");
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
    public void Underscore_emphasis_marks_are_not_word_characters()
    {
        Pick("Cast _Light_ now.", Call(Entry("l", "Light", "Spell", "PHB"))).Should().Equal("l");
        Pick("A __Goblin__ hides.", Call(Entry("g", "Goblin"))).Should().Equal("g");
    }

    [Fact]
    public void Broken_or_odd_json_gives_none()
    {
        Pick("The Goblin.", new ToolCallTrace("x", "{}", "{", null)).Should().BeEmpty();
        Pick("The Goblin.", new ToolCallTrace("x", "{}", "[1,", null)).Should().BeEmpty();
        Pick("The Goblin.", new ToolCallTrace("x", "{}", "[1,2,\"Goblin\"]", null)).Should().BeEmpty();
    }

    [Fact]
    public void Numeric_ids_are_ignored()
    {
        Pick("The Goblin.", Call("""{"id":7,"name":"Goblin","type":"Monster","sourceBook":"MM"}""")).Should().BeEmpty();
    }

    [Fact]
    public void Hyphen_digit_and_accent_names_match()
    {
        Pick("A Will-o'-Wisp drifts.", Call(Entry("w", "Will-o'-Wisp"))).Should().Equal("w");
        Pick("Take the +1 Longsword.", Call(Entry("s", "+1 Longsword", "MagicItem", "DMG"))).Should().Equal("s");
        Pick("The Pégase flies.", Call(Entry("p", "Pégase"))).Should().Equal("p");
        // decomposed e + combining accent in the answer, precomposed in the entry
        Pick("The Pégase flies.", Call(Entry("p", "Pégase"))).Should().Equal("p");
    }

    [Fact]
    public void Straight_and_curly_apostrophes_match_both_ways()
    {
        Pick("Use Melf's Acid Arrow.", Call(Entry("a", "Melf’s Acid Arrow", "Spell", "PHB"))).Should().Equal("a");
        Pick("Use Melf’s Acid Arrow.", Call(Entry("a", "Melf's Acid Arrow", "Spell", "PHB"))).Should().Equal("a");
    }

[Fact]
    public void Same_named_other_thing_in_the_chats_edition_gives_no_card()
    {
        var call = Call(Entry("bg", "Acolyte", "Background", "XPHB", "2024"), Entry("m", "Acolyte", "Monster", "MM", "2014"));
        Pick("The Acolyte prays.", call, DndVersion.Edition2024).Should().BeEmpty();
        Pick("The Acolyte prays.", call, DndVersion.Edition2014).Should().Equal("m");
    }

    [Fact]
    public void Same_named_other_thing_first_in_the_same_edition_gives_no_card()
    {
        var call = Call(Entry("sc", "Champion", "Subclass", "PHB"), Entry("m", "Champion", "Monster", "MM"));
        Pick("The Champion fights.", call).Should().BeEmpty();
    }

    [Fact]
    public void Same_named_rule_does_not_hide_the_item()
    {
        var call = Call(Entry("r", "Net", "Rule", "PHB"), Entry("i", "Net", "Item", "PHB"));
        Pick("Throw the Net.", call).Should().Equal("i");
    }

    [Fact]
    public void Lore_only_name_gives_no_card_but_still_shadows_a_shorter_name()
    {
        var call = Call(Entry("l", "Goblin Boss", "Lore"), Entry("g", "Goblin"));
        Pick("The Goblin Boss leads.", call).Should().BeEmpty();
    }

    [Fact]
    public void A_lone_surrogate_in_the_answer_gives_none()
    {
        Pick("The Goblin \ud800 hides.", Call(Entry("g", "Goblin"))).Should().BeEmpty();
    }

    [Fact]
    public void A_lone_surrogate_in_one_tool_result_skips_only_that_call()
    {
        var bad = new ToolCallTrace("x", "{}", """[{"id":"b","name":"Bad\ud800","type":"Monster","sourceBook":"MM"}]""", null);
        var good = Call(Entry("g", "Goblin"));
        ChatCards.Pick("The Goblin hides.", [bad, good], DndVersion.Edition2014).Should().Equal("g");
    }

    [Fact]
    public void Of_reads_the_message_property()
    {
        var m = new ChatMessage(ChatRole.Assistant, "x") { AdditionalProperties = new() { [ChatCards.CardsKey] = new List<string> { "a" } } };
        ChatCards.Of(m).Should().Equal("a");
        ChatCards.Of(new ChatMessage(ChatRole.User, "y")).Should().BeEmpty();
    }

    private static ToolCallTrace EncounterCall(params DndMcpAICsharpFun.Features.Encounters.MonsterCount[] groups)
    {
        var view = new DndMcpAICsharpFun.Features.Encounters.BuiltEncounterView(
            DndMcpAICsharpFun.Features.Encounters.Difficulty.Medium, 200, 400, true, null, [3, 3, 3], groups);
        return new ToolCallTrace("build_encounter", "{}",
            System.Text.Json.JsonSerializer.Serialize(view, new System.Text.Json.JsonSerializerOptions(System.Text.Json.JsonSerializerDefaults.Web)), null);
    }

    [Fact]
    public void Encounter_monsters_get_cards()
    {
        var call = EncounterCall(
            new(new("mm14.monster.goblin", "Goblin", 0.25, 50), 4),
            new(new("mm14.monster.hobgoblin", "Hobgoblin", 0.5, 100), 1));
        Pick("Four Goblin scouts follow a Hobgoblin captain.", call)
            .Should().Equal("mm14.monster.goblin", "mm14.monster.hobgoblin");
    }

    [Fact]
    public void Encounter_group_without_monster_is_skipped()
    {
        var call = new ToolCallTrace("build_encounter", "{}",
            """{"difficulty":"Medium","groups":[{"count":2},{"monster":null,"count":1},{"monster":{"id":"mm14.monster.goblin","name":"Goblin"},"count":3}]}""", null);
        Pick("The Goblin hides.", call).Should().Equal("mm14.monster.goblin");
    }
}