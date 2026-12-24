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
    public void Heads_knows_the_printed_heading_forms_and_no_mention_or_table_row()
    {
        using var _ = new AssertionScope();
        foreach (var (row, text, feature, expected) in new (string, string, string, bool)[]
        {
            ("2014 form", Monk2014, "Flurry of Blows", true),
            ("2024 inline", Monk2024, "flurry of blows", true),
            ("2024 level form", Paladin2024, "Aura of Protection", true),
            ("mention in Open Hand", OpenHand, "Flurry of Blows", false),
            ("mention in Mercy", Mercy, "Flurry of Blows", false),
            ("level table", Paladin2014Table, "Aura of Protection", false),
            ("stored monk", Monk2014Stored, "Flurry of Blows", true),
            ("mention mid-sentence", "When you use flurry of blows Immediately after, you move.", "Flurry of Blows", false),
            ("mention in a list", "It lists Flurry of Healing and Harm (11), Hand of Ultimate Mercy (17).", "Flurry of Healing", false),
        })
            FeatureSections.Heads(text, feature).Should().Be(expected, "{0}", row);
    }

    // Patient Defense: "Bonus Action ..." opens a wrapped line in capitals but continues in lower case: not a heading.
    private const string WrappedProse =
        "Patient Defense\nYou can take the Dodge action as a\nBonus Action on your turn, and you\nDexterity saves are better.\nStep of the Wind\nMove.";

    [Fact]
    public void Section_runs_from_its_heading_to_the_next_feature()
    {
        using var _ = new AssertionScope();
        foreach (var (row, text, feature, start, contains, excludes) in new (string, string, string, string, string[], string[])[]
        {
            ("2014 monk", Monk2014, "Flurry of Blows", "Flurry of Blows",
                ["spend 1 ki point to make two unarmed"], ["take the Dodge action", "Patient Defense"]),
            ("2024 run-in heading", Monk2024, "Flurry of Blows", "", ["Unarmed Strikes"], ["Disengage"]),
            ("2024 level heading", Paladin2024, "Aura of Protection", "", ["unseeable aura"], ["Charmed"]),
            ("wrapped prose does not end it", WrappedProse, "Patient Defense", "",
                ["Dexterity saves are better"], ["Step of the Wind"]),
            ("stored flurry", Monk2014Stored, "Flurry of Blows", "Flurry of Blows Immediately",
                ["two unarmed strikes as a bonus action."], ["take the Dodge action", "Patient Defense"]),
            ("stored patient defense", Monk2014Stored, "Patient Defense", "", ["take the Dodge action"], ["Step of the Wind"]),
            ("stored step of the wind", Monk2014Stored, "Step of the Wind", "", ["Dash action"], ["Unarmored Movement"]),
            ("stored paladin", Paladin2014Stored, "Aura of Protection", "Aura of Protection. Starting at 6th level",
                ["increases to 30 feet"], ["Aura of Courage"]),
            ("keeps the table the feature names", DruidWildShape2014, "Wild Shape", "",
                ["4th 1/2 No flying speed Crocodile", "You can stay in a beast shape"], ["Timeless Body"]),
            ("keeps a named table joined into the paragraph", DruidWildShapeServed, "Wild Shape", "",
                ["4th 1/2 No flying speed Crocodile", "You can stay in a beast shape"], ["Timeless Body"]),
            // "… fails. Once the Bardic Inspiration die" read as a run-in heading "Once the Bardic" cut the section short.
            ("a mention of its own name is no heading", BardServed, "Bardic Inspiration", "",
                ["You regain any expended uses when you finish a long rest"], ["Jack of All Trades"]),
            ("brings a later feature that changes it", BardServed, "Bardic Inspiration", "",
                ["Font of Inspiration. Beginning when you reach 5th level", "short or long rest"], ["Countercharm"]),
        })
        {
            var s = FeatureSections.Section(text, feature);
            if (start.Length > 0) s.Should().StartWith(start, "{0}", row);
            foreach (var part in contains) s.Should().Contain(part, "{0}", row);
            foreach (var part in excludes) s.Should().NotContain(part, "{0}", row);
        }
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
    public void Section_ends_at_an_unnamed_title_or_a_level_row_and_is_null_without_a_heading()
    {
        const string title = "Wild Shape\nYou can assume the shape of a beast.\nBeast Shapes\nLevel Max. CR Limitations Example\n2nd 1/4 Wolf";
        FeatureSections.Section(title, "Wild Shape").Should().Be("Wild Shape\nYou can assume the shape of a beast.");

        const string levelRow = "Sneak Attack. Once per turn, you deal an extra 1d6 damage.\nCunning Action. You can Dash.\n"
            + "Level 1: proficiency bonus +2; features: Expertise, Sneak Attack; Sneak Attack 1d6";
        FeatureSections.Section(levelRow, "Sneak Attack").Should().Be("Sneak Attack. Once per turn, you deal an extra 1d6 damage.");

        FeatureSections.Section(OpenHand, "Flurry of Blows").Should().BeNull();
    }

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

    // As get_entity serves the 2014 druid: the table's lines joined by spaces into the paragraph.
    private const string DruidWildShapeServed =
        "Wild Shape. Starting at 2nd level, you can use your action to magically assume the shape of a beast. "
        + "Your druid level determines the beasts you can transform into, as shown in the Beast Shapes table. At 2nd level, "
        + "for example, you can transform into any beast that has a challenge rating of 1/4 or lower that doesn't have a flying "
        + "or swimming speed. Beast Shapes Level Max. CR Limitations Example 2nd 1/4 No flying or swimming speed Wolf 4th 1/2 "
        + "No flying speed Crocodile 8th Giant eagle You can stay in a beast shape for a number of hours equal to half your "
        + "druid level (rounded down). Timeless Body Starting at 18th level, the primal magic that you wield slows you.";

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