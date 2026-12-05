using DndMcpAICsharpFun.Domain;

namespace DndMcpAICsharpFun.Features.Npc;

/// <summary>Curated common NPC stat-block names (the MM NPC appendix roster) used as the suggestion
/// list when the caller's chosen archetype isn't in the corpus. The service can fetch ANY monster by
/// name; this is only the fallback menu. <see cref="Common"/> is the 2014 Monster Manual roster;
/// <see cref="For"/> returns the roster for an edition (2024 renames/replaces a few names).</summary>
public static class NpcArchetypes
{
    public static readonly IReadOnlyList<string> Common =
    [
        "Commoner", "Guard", "Acolyte", "Bandit", "Cultist", "Noble", "Spy", "Thug", "Scout",
        "Bandit Captain", "Priest", "Veteran", "Knight", "Mage", "Assassin", "Berserker",
        "Gladiator", "Cult Fanatic", "Archmage",
    ];

    // 2014 spelling -> 2024 Monster Manual (XMM) name. Thug and Cult Fanatic were reworked in 2024.
    private static readonly Dictionary<string, string> To2024 = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Thug"] = "Bandit",
        ["Cult Fanatic"] = "Cultist Fanatic",
        ["Veteran"] = "Warrior Veteran",
        ["Acolyte"] = "Priest Acolyte",
    };

    private static readonly IReadOnlyList<string> Common2024 =
        Common.Select(n => To2024.GetValueOrDefault(n, n)).Distinct(StringComparer.OrdinalIgnoreCase).ToList();

    public static IReadOnlyList<string> For(DndVersion edition) =>
        edition == DndVersion.Edition2024 ? Common2024 : Common;

    /// <summary>Maps a 2014 archetype spelling to the edition's name (identity for 2014 and unknown names).</summary>
    public static string Normalize(string archetype, DndVersion edition) =>
        edition == DndVersion.Edition2024 && archetype is not null && To2024.TryGetValue(archetype.Trim(), out var mapped)
            ? mapped
            : archetype!;
}
