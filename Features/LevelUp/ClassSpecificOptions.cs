using DndMcpAICsharpFun.Domain;

namespace DndMcpAICsharpFun.Features.LevelUp;

/// <summary>
/// Hand lists of the names of class-specific option sets. A name is only offered when an entity of that exact name
/// exists in the edition's corpus (the data source checks that and takes the citation from the entity), so a name the
/// books on file lack is never offered. Invocations and 2024 Epic Boons have no hand list: invocations are the Lore
/// entities with category "Eldritch Invocations", Epic Boons are the Feat entities whose name starts with "Boon of".
/// </summary>
public static class ClassSpecificOptions
{
    public const string InvocationCategory = "Eldritch Invocations";
    public const string EpicBoonPrefix = "Boon of";

    private static readonly string[] FightingStyles2014 =
    [
        "Archery", "Defense", "Dueling", "Great Weapon Fighting", "Protection", "Two-Weapon Fighting",
        "Blind Fighting", "Interception", "Superior Technique", "Thrown Weapon Fighting", "Unarmed Fighting",
        "Blessed Warrior", "Druidic Warrior",
    ];

    private static readonly string[] FightingStyles2024 =
    [
        "Archery", "Blind Fighting", "Defense", "Dueling", "Great Weapon Fighting", "Interception", "Protection",
        "Thrown Weapon Fighting", "Two-Weapon Fighting", "Unarmed Fighting", "Blessed Warrior", "Druidic Warrior",
    ];

    private static readonly string[] Metamagic =
    [
        "Careful Spell", "Distant Spell", "Empowered Spell", "Extended Spell", "Heightened Spell", "Quickened Spell",
        "Subtle Spell", "Twinned Spell", "Seeking Spell", "Transmuted Spell",
    ];

    private static readonly string[] Maneuvers =
    [
        "Commander's Strike", "Disarming Attack", "Distracting Strike", "Evasive Footwork", "Feinting Attack",
        "Goading Attack", "Lunging Attack", "Maneuvering Attack", "Menacing Attack", "Parry", "Precision Attack",
        "Pushing Attack", "Rally", "Riposte", "Sweeping Attack", "Trip Attack",
        "Ambush", "Bait and Switch", "Brace", "Commanding Presence", "Grappling Strike", "Quick Toss",
        "Tactical Assessment",
    ];

    /// <summary>The hand list for a kind; empty for kinds that have none.</summary>
    public static IReadOnlyList<string> Names(ChoiceListKind kind, DndVersion edition) => kind switch
    {
        ChoiceListKind.FightingStyle => edition == DndVersion.Edition2024 ? FightingStyles2024 : FightingStyles2014,
        ChoiceListKind.Metamagic => Metamagic,
        ChoiceListKind.Maneuver => Maneuvers,
        _ => [],
    };
}
