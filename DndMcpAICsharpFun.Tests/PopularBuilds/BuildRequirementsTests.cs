using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.PopularBuilds;
using DndMcpAICsharpFun.Features.Resolution;

namespace DndMcpAICsharpFun.Tests.PopularBuilds;

public sealed class BuildRequirementsTests
{
    private static MulticlassRules.AbilityRequirement Req(string ability, int minimum) => new(ability, minimum);

    private static MulticlassRules.MulticlassInfo Info(params IReadOnlyList<MulticlassRules.AbilityRequirement>[] groups) =>
        new(groups, [], [], [], null, []);

    private static Func<string, MulticlassRules.MulticlassInfo?> Rules(Dictionary<string, MulticlassRules.MulticlassInfo?> map) =>
        name => map.GetValueOrDefault(name);

    private static readonly Dictionary<string, MulticlassRules.MulticlassInfo?> Charisma = new()
    {
        ["Sorcerer"] = Info([Req("Charisma", 13)]),
        ["Warlock"] = Info([Req("Charisma", 13)]),
    };

    private static PopularBuild Build(string name, params (int Level, string Class)[] rows) => new()
    {
        Name = name,
        Progression = [.. rows.Select((r, i) => new ProgressionStep(r.Level, r.Class, 1, "x"))],
    };

    private static PopularBuild Sorlock() =>
        Build("Sorlock", (1, "Sorcerer"), (2, "Sorcerer"), (3, "Sorcerer"), (4, "Warlock"), (5, "Warlock"));

    [Fact]
    public void Needs_Sorlock_MergesIntoOneTextWithCharisma13()
    {
        var needs = BuildRequirements.Needs(Sorlock(), Rules(Charisma));

        needs.Select(n => (n.Class, n.FirstLevel)).Should().Equal(("Sorcerer", 1), ("Warlock", 4));
        BuildRequirements.Text(needs).Should().Be("Needs Charisma 13 (Sorcerer, Warlock)");
    }

    [Fact]
    public void PlaceStandardArray_FullOrder_HighestToFirst()
    {
        var placed = BuildRequirements.PlaceStandardArray(["CHA", "CON", "DEX", "WIS", "INT", "STR"]);

        placed["CHA"].Should().Be(15);
        placed["CON"].Should().Be(14);
        placed["DEX"].Should().Be(13);
        placed["WIS"].Should().Be(12);
        placed["INT"].Should().Be(10);
        placed["STR"].Should().Be(8);
    }

    [Fact]
    public void PlaceStandardArray_PartialOrder_RestFollowStrToChaOrder()
    {
        var placed = BuildRequirements.PlaceStandardArray(["cha", "con", "cha", "XYZ"]);

        placed["CHA"].Should().Be(15);
        placed["CON"].Should().Be(14);
        placed["STR"].Should().Be(13);
        placed["DEX"].Should().Be(12);
        placed["INT"].Should().Be(10);
        placed["WIS"].Should().Be(8);
    }

    [Fact]
    public void PlaceStandardArray_NoOrder_StrToChaDescending()
    {
        var placed = BuildRequirements.PlaceStandardArray(null);

        new[] { "STR", "DEX", "CON", "INT", "WIS", "CHA" }.Select(a => placed[a]).Should().Equal(15, 14, 13, 12, 10, 8);
    }

    [Fact]
    public void Missing_CharismaTooLow_NamesWarlockAtLevel4AndTheScore()
    {
        var needs = BuildRequirements.Needs(Sorlock(), Rules(Charisma));

        var messages = BuildRequirements.Missing(Sorlock(), needs, new CharacterSheet { Charisma = 10 });

        // Sorcerer and Warlock ask for the same thing: one message, anchored at the first multiclass step.
        messages.Should().Equal("Sorlock takes Warlock at level 4, which needs Charisma 13; you have Charisma 10");
    }

    [Fact]
    public void Missing_StartingClassNeedDiffers_OneMessageForItsLevels()
    {
        var build = Build("Paladin Lock", (1, "Paladin"), (2, "Paladin"), (3, "Warlock"));
        var rules = Rules(new()
        {
            ["Paladin"] = Info([Req("Strength", 13), Req("Charisma", 13)]),
            ["Warlock"] = Info([Req("Charisma", 13)]),
        });
        var needs = BuildRequirements.Needs(build, rules);

        var messages = BuildRequirements.Missing(build, needs, new CharacterSheet { Strength = 10, Charisma = 15 });

        var message = messages.Should().ContainSingle().Which;
        message.Should().Contain("for its Paladin levels").And.Contain("Strength").And.Contain("Warlock at level 3");
    }

    [Fact]
    public void Missing_SheetMeetsEverything_NoMessages()
    {
        var needs = BuildRequirements.Needs(Sorlock(), Rules(Charisma));

        BuildRequirements.Missing(Sorlock(), needs, new CharacterSheet { Charisma = 13 }).Should().BeEmpty();
    }

    [Fact]
    public void Needs_OneClassBuild_None()
    {
        var build = Build("Fighter", (1, "Fighter"), (2, "Fighter"));
        var rules = Rules(new() { ["Fighter"] = Info([Req("Strength", 13)], [Req("Dexterity", 13)]) });

        BuildRequirements.Needs(build, rules).Should().BeEmpty();
        BuildRequirements.Text([]).Should().BeEmpty();
    }

    [Fact]
    public void Needs_ClassWithoutInfoOrRequirement_Skipped()
    {
        var build = Build("Mix", (1, "Fighter"), (2, "Cleric"), (3, "Rogue"));
        var rules = Rules(new() { ["Fighter"] = Info(), ["Rogue"] = Info([Req("Dexterity", 13)]) });

        BuildRequirements.Needs(build, rules).Select(n => n.Class).Should().Equal("Rogue");
    }

    [Fact]
    public void Text_FighterOrGroup_KeepsOr_AndMissingListsBothScores()
    {
        var build = Build("Ranger Fighter", (1, "Ranger"), (6, "Fighter"));
        var rules = Rules(new()
        {
            ["Ranger"] = Info([Req("Dexterity", 13), Req("Wisdom", 13)]),
            ["Fighter"] = Info([Req("Strength", 13)], [Req("Dexterity", 13)]),
        });

        var needs = BuildRequirements.Needs(build, rules);

        BuildRequirements.Text(needs).Should().Contain("Strength 13 or Dexterity 13 (Fighter)")
            .And.Contain("Dexterity 13 and Wisdom 13 (Ranger)");
        var messages = BuildRequirements.Missing(build, needs, new CharacterSheet { Strength = 9, Dexterity = 11, Wisdom = 14 });
        messages.Should().Contain(m => m.Contains("Fighter at level 6") && m.Contains("Strength 9 and Dexterity 11"));
        BuildRequirements.Missing(build, needs, new CharacterSheet { Strength = 9, Dexterity = 13, Wisdom = 13 }).Should().BeEmpty();
    }
}
