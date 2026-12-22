using DndMcpAICsharpFun.Features.Equipment;

namespace DndMcpAICsharpFun.Features.LevelUp.Choices;

/// <summary>The kinds of choice, one class each, and the order a level asks and applies them in.</summary>
internal static class LevelChoices
{
    // The order is also the order of the features on the sheet:
    //   skills, multiclassSkills, multiclassTools
    //     (skills before expertise, which needs a skill the hero holds once this level's skills are applied)
    //   maneuvers, fightingStyle
    //   asi, subclass, metamagic, expertise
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
}
