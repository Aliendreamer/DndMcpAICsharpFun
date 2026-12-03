using DndMcpAICsharpFun.Features.Entities.CanonicalText;

using FluentAssertions;

namespace DndMcpAICsharpFun.Tests.Entities.CanonicalText;

// Excerpts copied from the committed canonical texts (phb14 / phb24).
public sealed class FeatureSectionsTests
{
    private const string Monk2014 =
        "Ki\nMonk features use ki points.\nYou start knowing three such features: Flurry of Blows,\nPatient Defense, and Step of the Wind.\n" +
        "Ki save DC = 8 + your proficiency bonus +\nyour Wisdom modifier\nFlurry of Blows\n" +
        "Immediately after you take the Attack action on your\nturn, you can spend 1 ki point to make two unarmed\n" +
        "strikes as a bonus action.\nPatient Defense\nYou can spend 1 ki point to take the Dodge action as a\nbonus action on your turn.\n" +
        "Step of the Wind\nYou can spend 1 ki point to take the Disengage action.";

    private const string Monk2024 =
        "Martial Arts\nYour DC equals 8\nplus your Wisdom modifier and Proficiency Bonus.\n" +
        "Flurry of Blows. You can expend 1 Focus Point to\nmake two Unarmed Strikes as a Bonus Action.\n" +
        "Patient Defense. You can take the Disengage ac-\ntion as a Bonus Action. Alternatively, you can ex-\npend 1 Focus Point.";

    private const string Paladin2024 =
        "6 +3 Aura of Protection\n7 +3 Subclass feature\n" +
        "Level 6: Aura of Protection\nYou radiate a protective, unseeable aura in a 10-foot\nEmanation that originates from you.\n" +
        "Level 7: Aura of Devotion\nYou and your allies gain Immunity to the Charmed condition.";

    private const string Paladin2014Table = "5th +3 Extra Attack\n6th +3 Aura of Protection\n7th +3 Sacred Oath feature\n";

    private const string OpenHand =
        "Wholeness of Body\nYou can heal.\nIf you hit a creature with one of the\nattacks granted by your Flurry of Blows, you can impose\none of the following effects on that target:\n" +
        "It must succeed on a Dexterity saving throw.";

    private const string Mercy =
        "Level 3: Hand of Harm\nWhen you use your Flurry of Blows, you can replace\none of the Unarmed Strikes with a use of this feature.\n" +
        "Level 11: Flurry Of Healing and Harm\nWhen you use Flurry of Blows, you can replace each strike.";

    [Fact]
    public void Heads_2014Form() => FeatureSections.Heads(Monk2014, "Flurry of Blows").Should().BeTrue();

    [Fact]
    public void Heads_2024Inline() => FeatureSections.Heads(Monk2024, "flurry of blows").Should().BeTrue();

    [Fact]
    public void Heads_2024LevelForm() => FeatureSections.Heads(Paladin2024, "Aura of Protection").Should().BeTrue();

    [Fact]
    public void Heads_MentionIsNot()
    {
        FeatureSections.Heads(OpenHand, "Flurry of Blows").Should().BeFalse();
        FeatureSections.Heads(Mercy, "Flurry of Blows").Should().BeFalse();
    }

    [Fact]
    public void Heads_LevelTableIsNot() =>
        FeatureSections.Heads(Paladin2014Table, "Aura of Protection").Should().BeFalse();

    [Fact]
    public void Section_FlurryOfBlows2014_StopsBeforePatientDefense()
    {
        var s = FeatureSections.Section(Monk2014, "Flurry of Blows");
        s.Should().StartWith("Flurry of Blows").And.Contain("spend 1 ki point to make two unarmed")
            .And.NotContain("take the Dodge action").And.NotContain("Patient Defense");
    }

    [Fact]
    public void Section_2024_StopsAtNextRunInHeading()
    {
        var s = FeatureSections.Section(Monk2024, "Flurry of Blows");
        s.Should().Contain("Unarmed Strikes").And.NotContain("Disengage");
        FeatureSections.Section(Paladin2024, "Aura of Protection").Should().Contain("unseeable aura").And.NotContain("Charmed");
    }

    [Fact]
    public void Section_WrappedProseDoesNotEndIt()
    {
        // "Bonus Action ..." opens a wrapped line in capitals but continues in lower case: not a heading.
        const string text = "Patient Defense\nYou can take the Dodge action as a\nBonus Action on your turn, and you\nDexterity saves are better.\nStep of the Wind\nMove.";
        var s = FeatureSections.Section(text, "Patient Defense");
        s.Should().Contain("Dexterity saves are better").And.NotContain("Step of the Wind");
    }

    [Fact]
    public void Section_CappedAt1500()
    {
        var text = "Flurry of Blows\n" + string.Concat(Enumerable.Repeat("You strike with great force. ", 100));
        var s = FeatureSections.Section(text, "Flurry of Blows");
        s!.Length.Should().BeLessThanOrEqualTo(1500);
        s.Should().EndWith(".");
    }

    [Fact]
    public void Section_NotHeaded_ReturnsNull() =>
        FeatureSections.Section(OpenHand, "Flurry of Blows").Should().BeNull();
}
