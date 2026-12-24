using System.Text.Json;

using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Entities.CanonicalText;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Entities.CanonicalText;

public class SimpleEntityRendererTests
{
    private static JsonElement J(string json) => JsonSerializer.Deserialize<JsonElement>(json);

    [Fact]
    public void Race_renderer_includes_size_and_speed_as_number_or_modes()
    {
        var fields = J("{\"size\":[\"M\"],\"speed\":30,\"traitTags\":[\"Darkvision\"]}");
        var text = new RaceCanonicalTextRenderer().Render("Human", fields);
        text.Should().Contain("Medium").And.Contain("30 ft").And.Contain("Darkvision");

        var modes = new RaceCanonicalTextRenderer().Render("Aarakocra",
            J("{\"size\":[\"M\"],\"speed\":{\"fly\":50,\"walk\":25}}"));
        modes.Should().Contain("Speed: 25 ft., fly 50 ft.");
    }

    [Fact]
    public void Background_renderer_reads_open_skill_shapes_as_prose()
    {
        var any = new BackgroundCanonicalTextRenderer().Render("Custom",
            J("{\"skillProficiencies\":[{\"any\":2}]}"));
        any.Should().Contain("any 2 of your choice");

        var choose = new BackgroundCanonicalTextRenderer().Render("Guide",
            J("{\"skillProficiencies\":[{\"choose\":{\"from\":[\"nature\",\"survival\",\"stealth\"],\"count\":2}}]}"));
        choose.Should().Contain("choose 2 from nature, survival, stealth");

        var fixedAndOpen = new BackgroundCanonicalTextRenderer().Render("Mixed",
            J("{\"skillProficiencies\":[{\"insight\":true,\"any\":1}]}"));
        fixedAndOpen.Should().Contain("insight").And.Contain("any 1 of your choice").And.NotContain("any.");
    }

    // Live-validation regression: Bountiful Luck's canonicalText contained the literal
    // "Prerequisite: [{"race":[{"name":"halfling"}]}]" — the 5etools "prerequisite" array was
    // dumped as raw JSON instead of rendered as prose. FeatCanonicalTextRenderer must translate
    // the known 5etools prerequisite shapes (race/ability/spellcasting/level/proficiency/other)
    // into readable text and never leak a raw '{' or '[' into canonicalText.
    [Fact]
    public void Feat_prerequisite_race_renders_as_prose_not_raw_json()
    {
        var fields = J("{\"prerequisite\":[{\"race\":[{\"name\":\"halfling\"}]}],\"entries\":[\"You are unfailingly lucky.\"]}");
        var text = new FeatCanonicalTextRenderer().Render("Bountiful Luck", fields);
        text.Should().Contain("halfling");
        text.Should().NotContainAny("{", "[");

        // An unknown prerequisite shape degrades without raw JSON or a throw.
        var unknown = J("{\"prerequisite\":[{\"someUnknownKey\":{\"weird\":[1,2,3]}}],\"entries\":[\"Something odd.\"]}");
        var odd = new FeatCanonicalTextRenderer().Render("Odd Feat", unknown);
        odd.Should().Contain("Odd Feat");
        odd.Should().NotContainAny("{", "[");
    }

    [Fact]
    public void Rule_renderer_includes_ruletype_and_entries()
    {
        var fields = J("{\"ruleType\":\"O\",\"entries\":[\"This optional rule lets players do something cool.\"]}");
        var text = new RuleCanonicalTextRenderer().Render("Flanking", fields);
        text.Should().Contain("Flanking").And.Contain("optional").And.Contain("cool");
    }

    // Live-validation regression: JsonElement.TryGetInt32 THROWS InvalidOperationException when
    // the element's ValueKind is not Number (it only returns false for overflow/format issues on
    // an actual Number) — so a backfilled "value": null (e.g. Sling Bullet, Trinket) made
    // ItemCanonicalTextRenderer throw, and the throwing renderer caused the entity to be SKIPPED
    // out of dnd_entities entirely (EntityIngestionOrchestrator catches the render exception and
    // continues). A canonicalText renderer must never throw for any Fields JSON shape.
    [Fact]
    public void Item_and_armor_renderers_with_a_null_value_or_ac_do_not_throw()
    {
        var fields = J("{\"type\":\"A\",\"value\":null,\"entries\":[\"Ammunition for a sling.\"]}");
        var text = new ItemCanonicalTextRenderer().Render("Sling Bullet", fields);
        text.Should().Contain("Sling Bullet").And.Contain("Ammunition for a sling").And.NotContain("Value:");

        var padded = J("{\"type\":\"LA\",\"ac\":null,\"entries\":[\"Padded armor consists of quilted layers of cloth.\"]}");
        var armor = new ArmorCanonicalTextRenderer().Render("Padded", padded);
        armor.Should().Contain("Padded").And.Contain("quilted layers").And.NotContain("AC:");
    }
}
