using DndMcpAICsharpFun.Features.Cosmere.Fights;

namespace DndMcpAICsharpFun.CompanionUI.Pages.Cosmere;

/// <summary>What the pages of a Cosmere fight call things.</summary>
public static class CosmereFightText
{
    public static readonly IReadOnlyList<FightPhase> Phases = Enum.GetValues<FightPhase>();

    public static string Name(this FightPhase phase) => phase switch
    {
        FightPhase.FastHeroes => "Fast heroes",
        FightPhase.FastEnemies => "Fast enemies",
        FightPhase.SlowHeroes => "Slow heroes",
        FightPhase.SlowEnemies => "Slow enemies",
        _ => throw new ArgumentOutOfRangeException(nameof(phase), phase, null),
    };

    /// <summary>What a DM's button to go on leads to.</summary>
    public static string Next(FightPhase phase) =>
        (int)phase + 1 < Phases.Count ? $"Next: {Name(phase + 1).ToLowerInvariant()}" : "Next round";

    public static string About(Adversary a) =>
        $"{(a.Tier is { } tier ? $"Tier {tier} " : "")}{a.Role?.ToString() ?? "no role"} · health {a.Health}";

    public static string Of(int now, int? most) => most is { } known ? $"{now} of {known}" : $"{now}";
}