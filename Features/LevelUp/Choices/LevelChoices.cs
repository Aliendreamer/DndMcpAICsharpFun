using DndMcpAICsharpFun.Features.CharacterAdvice;
using DndMcpAICsharpFun.Features.Equipment;

namespace DndMcpAICsharpFun.Features.LevelUp.Choices;

/// <summary>The kinds of choice, one class each, and the order a level asks and applies them in.</summary>
internal static class LevelChoices
{
    // The order of all kinds:
    //   skills, multiclassSkills, multiclassTools
    //     (skills before expertise, which needs a skill the hero holds once this level's skills are applied)
    //   maneuvers, fightingStyle
    //     (a subclass table's picks before the planner's feature picks; they use a subclass picked in this level)
    //   asi, subclass, metamagic, expertise
    //     (the planner's open choices)
    //   epicBoon, invocations, weaponMastery
    //   cantrips, spells, mysticArcanum
    //     (a spell taken by an earlier one of these is one spell on the sheet)
    public static IReadOnlyList<ILevelChoice> All(IClassDataSource data, IEquipmentCatalog? equipment, ILogger? log) =>
    [
        new SkillsChoice(),
        new MulticlassSkillsChoice(),
        new MulticlassToolsChoice(),
        new ManeuversChoice(),
        new FightingStyleChoice(),
        new AsiChoice(),
        new SubclassChoice(data),
        new MetamagicChoice(),
        new ExpertiseChoice(),
        new EpicBoonChoice(),
        new InvocationsChoice(),
        new WeaponMasteryChoice(equipment, log),
        new CantripsChoice(),
        new SpellsChoice(),
        new MysticArcanumChoice(),
    ];

    /// <summary>Where a due choice stands in this level's plan. The list above is not enough: maneuvers and a fighting
    /// style come first when the subclass table gives them, but at the planner's place when a class feature names them.
    /// The order is also the order of the features on the sheet.</summary>
    public static (int Group, int Place) Order(LevelChoiceContext ctx, string key)
    {
        string[] first = [ChoiceKeys.Skills, ChoiceKeys.MulticlassSkills, ChoiceKeys.MulticlassTools];
        if (Array.IndexOf(first, key) is var start and >= 0) return (0, start);

        var code = key switch { ChoiceKeys.Maneuvers => "MV:", ChoiceKeys.FightingStyle => "FS:", _ => null };
        if (code is not null)
        {
            var row = ctx.SubclassPicks().ToList().FindIndex(p => p.Code.StartsWith(code, StringComparison.OrdinalIgnoreCase));
            if (row >= 0) return (1, row);
        }

        var open = ctx.Delta.OpenChoices.ToList().FindIndex(o => key switch
        {
            ChoiceKeys.Subclass => o.Kind == OpenChoiceKind.Subclass,
            ChoiceKeys.Asi => o.Kind == OpenChoiceKind.AbilityScoreOrFeat,
            ChoiceKeys.Metamagic => Marked(o, "Metamagic"),
            ChoiceKeys.Maneuvers => Marked(o, "Maneuver"),
            ChoiceKeys.Expertise => Marked(o, "Expertise"),
            ChoiceKeys.FightingStyle => Marked(o, "Fighting Style"),
            _ => false,
        });
        if (open >= 0) return (2, open);

        string[] last =
        [
            ChoiceKeys.EpicBoon, ChoiceKeys.Invocations, ChoiceKeys.WeaponMastery, ChoiceKeys.Cantrips, ChoiceKeys.Spells,
            ChoiceKeys.MysticArcanum,
        ];
        return (3, Array.IndexOf(last, key));

        static bool Marked(OpenChoice o, string marker) =>
            o.Kind == OpenChoiceKind.ClassSpecific && o.Label.Contains(marker, StringComparison.OrdinalIgnoreCase);
    }
}
