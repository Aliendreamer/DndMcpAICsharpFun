using DndMcpAICsharpFun.Domain;

namespace DndMcpAICsharpFun.Features.Dice;

/// <summary>A paladin whose Aura of Protection covers a hero: the paladin's name and Charisma modifier. A null
/// <paramref name="ChaMod"/> means the paladin's sheet could not be read.</summary>
public sealed record AuraSource(string PaladinName, int? ChaMod);

/// <summary>A hero of the party as the aura rules see it; <paramref name="Sheet"/> is null when it cannot be read.
/// An <paramref name="Incapacitated"/> paladin (also one at 0 hit points) gives no aura.</summary>
public sealed record AuraMember(long HeroId, string Name, CharacterSheet? Sheet, bool Incapacitated = false);

/// <summary>A hero's aura state on the table: standing in a paladin's aura, and (for a paladin) the aura switched on.</summary>
public sealed record AuraState(bool InAura, bool AuraOn)
{
    public static readonly AuraState Default = new(false, true);
}

/// <summary>Pure rules for the Aura of Protection.</summary>
public static class AuraRules
{
    private const string AuraFeature = "Aura of Protection";
    private const string PaladinClass = "Paladin";
    private const int LongRangeLevel = 18;
    private const string ShortRange = "10 ft";
    private const string LongRange = "30 ft";

    /// <summary>A paladin: the sheet has a feature whose name starts with "Aura of Protection".</summary>
    public static bool HasAura(CharacterSheet sheet) =>
        sheet.Features.Any(f => f.Name.StartsWith(AuraFeature, StringComparison.OrdinalIgnoreCase));

    /// <summary>"30 ft" from paladin level 18, else "10 ft".</summary>
    public static string RangeLabel(CharacterSheet sheet)
    {
        var level = sheet.Classes
            .Where(c => string.Equals(c.Class, PaladinClass, StringComparison.OrdinalIgnoreCase)).Sum(c => c.Level);
        return level >= LongRangeLevel ? LongRange : ShortRange;
    }

    /// <summary>The paladin whose aura covers the hero (the paladin itself, or a hero standing in the aura), the one
    /// with the highest Charisma modifier; null when none. A missing state is the default.</summary>
    public static AuraSource? Covering(
        long heroId, IReadOnlyList<AuraMember> party, IReadOnlyDictionary<long, AuraState> states)
    {
        AuraState State(long id) => states.TryGetValue(id, out var s) ? s : AuraState.Default;
        var covered = State(heroId).InAura;
        AuraSource? best = null;
        foreach (var p in party)
        {
            if (p.Sheet is null || p.Incapacitated || !HasAura(p.Sheet) || !State(p.HeroId).AuraOn) continue;
            if (p.HeroId != heroId && !covered) continue;
            var source = new AuraSource(p.Name, CharacterSheet.Modifier(p.Sheet.Charisma));
            if (best is null || source.ChaMod > best.ChaMod) best = source;
        }
        return best;
    }
}
