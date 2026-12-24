using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Features.Entities.CanonicalText;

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

    // As the store holds them (GET /retrieval/entities/phb14.class.monk and .paladin): the line breaks inside a
    // class's feature list are lost, so the next feature's heading sits mid-line after a sentence end.
    private const string Monk2014Stored =
        "You start knowing three such features: Flurry of Blows, Patient Defense, and Step of the Wind. You learn more ki features as you gain levels in this class.\n" +
        "The saving throw DC is calculated as follows: Ki save DC = 8 + your proficiency bonus + your Wisdom modifier Flurry of Blows " +
        "Immediately after you take the Attack action on your turn, you can spend 1 ki point to make two unarmed strikes as a bonus action. " +
        "Patient Defense You can spend 1 ki point to take the Dodge action as a bonus action on your turn. " +
        "Step of the Wind You can spend 1 ki point to take the Disengage or Dash action as a bonus action on your turn, and your jump distance is doubled for the turn.\n" +
        "Unarmored Movement. Starting at 2nd level, your speed increases by 10 feet while you are not wearing armor.";

    private const string Paladin2014Stored =
        "Extra Attack. Beginning at 5th level, you can attack twice, instead of once, whenever you take the Attack action on your turn.\n" +
        "Aura of Protection. Starting at 6th level, whenever you or a friendly creature within 10 feet of you must make a saving throw, " +
        "the creature gains a bonus to the saving throw equal to your Charisma modifier (with a minimum bonus of +1). You must be conscious to grant this bonus.\n" +
        "At 18th level, the range of this aura increases to 30 feet.\n" +
        "Aura of Courage. Starting at 10th level, you and friendly creatures within 10 feet of you can't be frightened while you are conscious.\n" +
        "Level 6: proficiency bonus +3; features: Aura of Protection; spell slots: 1st-level 4";

    [Fact]
    public void Section_StoredMonk_FlurryEndsBeforePatientDefense()
    {
        FeatureSections.Heads(Monk2014Stored, "Flurry of Blows").Should().BeTrue();
        var s = FeatureSections.Section(Monk2014Stored, "Flurry of Blows");
        s.Should().StartWith("Flurry of Blows Immediately").And.Contain("two unarmed strikes as a bonus action.")
            .And.NotContain("take the Dodge action").And.NotContain("Patient Defense");
        FeatureSections.Section(Monk2014Stored, "Patient Defense").Should()
            .Contain("take the Dodge action").And.NotContain("Step of the Wind");
        FeatureSections.Section(Monk2014Stored, "Step of the Wind").Should()
            .Contain("Dash action").And.NotContain("Unarmored Movement");
    }

    [Fact]
    public void Section_StoredPaladin_AuraOfProtectionEndsAtAuraOfCourage()
    {
        var s = FeatureSections.Section(Paladin2014Stored, "Aura of Protection");
        s.Should().StartWith("Aura of Protection. Starting at 6th level").And.Contain("increases to 30 feet")
            .And.NotContain("Aura of Courage");
    }

    [Fact]
    public void Heads_AMentionInASentenceIsNotAHeading()
    {
        FeatureSections.Heads("When you use flurry of blows Immediately after, you move.", "Flurry of Blows").Should().BeFalse();
        FeatureSections.Heads("It lists Flurry of Healing and Harm (11), Hand of Ultimate Mercy (17).", "Flurry of Healing").Should().BeFalse();
    }

    // The stored 2014 druid: the feature names the table it prints, whose title and header row look like headings.
    private const string DruidWildShape2014 =
        "Wild Shape\nStarting at 2nd level, you can use your action to magically assume the shape of a beast. "
        + "You regain expended uses when you finish a short or long rest.\n"
        + "Your druid level determines the beasts you can transform into, as shown in the Beast Shapes table. At "
        + "2nd level, for example, you can transform into any beast that has a challenge rating of 1/4 or lower that doesn't "
        + "have a flying or swimming speed.\nBeast Shapes\nLevel Max. CR Limitations Example\n"
        + "2nd 1/4 No flying or swimming speed Wolf\n4th 1/2 No flying speed Crocodile\n8th 1 — Giant eagle\n"
        + "You can stay in a beast shape for a number of hours equal to half your druid level.\n"
        + "Timeless Body\nStarting at 18th level, the primal magic that you wield causes you to age more slowly.";

    [Fact]
    public void Section_KeepsTheTableTheFeatureNames()
    {
        var s = FeatureSections.Section(DruidWildShape2014, "Wild Shape");
        s.Should().Contain("4th 1/2 No flying speed Crocodile").And.Contain("You can stay in a beast shape")
            .And.NotContain("Timeless Body");
    }

    [Fact]
    public void Section_StillEndsAtATitleTheFeatureDoesNotName()
    {
        const string text = "Wild Shape\nYou can assume the shape of a beast.\nBeast Shapes\nLevel Max. CR Limitations Example\n2nd 1/4 Wolf";
        FeatureSections.Section(text, "Wild Shape").Should().Be("Wild Shape\nYou can assume the shape of a beast.");
    }

    // As get_entity serves the 2014 druid: the table's lines joined by spaces into the paragraph.
    private const string DruidWildShapeServed =
        "Wild Shape. Starting at 2nd level, you can use your action to magically assume the shape of a beast. "
        + "Your druid level determines the beasts you can transform into, as shown in the Beast Shapes table. At 2nd level, "
        + "for example, you can transform into any beast that has a challenge rating of 1/4 or lower that doesn't have a flying "
        + "or swimming speed. Beast Shapes Level Max. CR Limitations Example 2nd 1/4 No flying or swimming speed Wolf 4th 1/2 "
        + "No flying speed Crocodile 8th Giant eagle You can stay in a beast shape for a number of hours equal to half your "
        + "druid level (rounded down). Timeless Body Starting at 18th level, the primal magic that you wield slows you.";

    [Fact]
    public void Section_KeepsANamedTableJoinedIntoTheParagraph()
    {
        var s = FeatureSections.Section(DruidWildShapeServed, "Wild Shape");
        s.Should().Contain("4th 1/2 No flying speed Crocodile").And.Contain("You can stay in a beast shape")
            .And.NotContain("Timeless Body");
    }

    // As get_entity serves the 2014 bard (shortened).
    private const string BardServed =
        "Bardic Inspiration. You can inspire others through stirring words or music. That creature gains one Bardic "
        + "Inspiration die, a d6.\nOnce within the next 10 minutes, the creature can roll the die, but must decide before "
        + "the DM says whether the roll succeeds or fails. Once the Bardic Inspiration die is rolled, it is lost. You can "
        + "use this feature a number of times equal to your Charisma modifier. You regain any expended uses when you finish "
        + "a long rest.\nYour Bardic Inspiration die changes when you reach certain levels in this class.\n"
        + "Jack of All Trades. Starting at 2nd level, you can add half your proficiency bonus to any ability check.\n"
        + "Font of Inspiration. Beginning when you reach 5th level, you regain all of your expended uses of Bardic "
        + "Inspiration when you finish a short or long rest.\n"
        + "Countercharm. At 6th level, you gain the ability to use musical notes to disrupt mind-influencing effects.";

    [Fact]
    public void Section_AMentionOfTheFeaturesOwnNameIsNotAHeading()
    {
        // "… fails. Once the Bardic Inspiration die" read as a run-in heading "Once the Bardic" cut the section short.
        FeatureSections.Section(BardServed, "Bardic Inspiration").Should()
            .Contain("You regain any expended uses when you finish a long rest").And.NotContain("Jack of All Trades");
    }

    [Fact]
    public void Section_BringsALaterFeatureThatChangesIt()
    {
        var s = FeatureSections.Section(BardServed, "Bardic Inspiration");
        s.Should().Contain("Font of Inspiration. Beginning when you reach 5th level").And.Contain("short or long rest")
            .And.NotContain("Countercharm");
    }

    [Fact]
    public void Section_ALevelRowThatListsTheFeatureIsNotAChange()
    {
        const string text = "Sneak Attack. Once per turn, you deal an extra 1d6 damage.\nCunning Action. You can Dash.\n"
            + "Level 1: proficiency bonus +2; features: Expertise, Sneak Attack; Sneak Attack 1d6";
        FeatureSections.Section(text, "Sneak Attack").Should().Be("Sneak Attack. Once per turn, you deal an extra 1d6 damage.");
    }

    [Fact]
    public void IsFeaturePhrase_RejectsFragmentsThatStartOrEndOnASmallWord()
    {
        using var _ = new AssertionScope();
        foreach (var (phrase, expected) in new (string, bool)[]
        {
            ("flurry of", false),
            ("of protection", false),
            ("the fiend", false),
            ("aura of", false),
            ("flurry of blows", true),
            ("divine smite", true),
        })
            FeatureSections.IsFeaturePhrase(phrase).Should().Be(expected, "{0}", phrase);
    }
}