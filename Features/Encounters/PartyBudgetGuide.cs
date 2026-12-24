using System.Globalization;

using DndMcpAICsharpFun.Domain;

namespace DndMcpAICsharpFun.Features.Encounters;

/// <summary>One band of the party's budget: its XP (2014: where it starts; 2024: the most it takes) and the strongest CR
/// that fits that as 1, 2 or 4 equal monsters.</summary>
public sealed record BudgetBand(Difficulty Band, int Xp, IReadOnlyList<BudgetExample> Examples);

/// <summary>"2 × CR 1/4": <paramref name="Count"/> monsters of this CR fit the band (after the 2014 group multiplier).</summary>
public sealed record BudgetExample(int Count, double Cr)
{
    public string Text => $"{Count} × CR {MonsterGrouping.CrText(Cr)}";
}

/// <summary>
/// The party's encounter budget shown above the monster list: each band's XP and the strongest CR that fits it as one,
/// two or four equal monsters. All numbers come from <see cref="EncounterMath"/> (2014 thresholds and group multiplier;
/// 2024 budgets with no multiplier and no Deadly band).
/// </summary>
public static class PartyBudgetGuide
{
    private static readonly int[] Counts = [1, 2, 4];

    public static IReadOnlyList<BudgetBand> For(IReadOnlyList<int> party, DndVersion ed)
    {
        if (party.Count == 0) return [];
        var budget = EncounterMath.PartyBudget(party, ed);
        Difficulty[] bands = ed == DndVersion.Edition2014
            ? [Difficulty.Easy, Difficulty.Medium, Difficulty.Hard, Difficulty.Deadly]
            : [Difficulty.Easy, Difficulty.Medium, Difficulty.Hard];
        var result = new List<BudgetBand>(bands.Length);
        for (var i = 0; i < bands.Length; i++)
        {
            var examples = new List<BudgetExample>();
            foreach (var n in Counts)
            {
                var perMonster = budget[i] / (n * EncounterMath.Multiplier(n, party.Count, ed));
                var cr = EncounterMath.HighestCrAtOrBelowXp((int)Math.Floor(perMonster));
                if (EncounterMath.CrToXp(cr) <= perMonster) examples.Add(new BudgetExample(n, cr));
            }
            result.Add(new BudgetBand(bands[i], budget[i], examples));
        }
        return result;
    }

    public static string XpText(int xp) => xp.ToString("N0", CultureInfo.InvariantCulture);
}
