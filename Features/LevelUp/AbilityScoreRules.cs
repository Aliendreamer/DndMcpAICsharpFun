using DndMcpAICsharpFun.Domain;

namespace DndMcpAICsharpFun.Features.LevelUp;

public static class AbilityScoreRules
{
    public const int PointBuyBudget = 27;

    public static readonly int[] StandardArray = [15, 14, 13, 12, 10, 8];

    private static readonly Dictionary<int, int> Costs = new()
    {
        [8] = 0, [9] = 1, [10] = 2, [11] = 3, [12] = 4, [13] = 5, [14] = 7, [15] = 9,
    };

    private static int[] Values(AbilityScores s) => [s.Str, s.Dex, s.Con, s.Int, s.Wis, s.Cha];

    /// <summary>Total point-buy cost; scores outside 8-15 count as 0 (Validate refuses them).</summary>
    public static int PointBuyCost(AbilityScores scores)
        => Values(scores).Sum(v => Costs.GetValueOrDefault(v));

    /// <summary>Null when valid, otherwise the message to show.</summary>
    public static string? Validate(string method, AbilityScores scores)
    {
        var values = Values(scores);
        switch (method)
        {
            case "pointbuy":
                if (values.Any(v => v is < 8 or > 15))
                    return "Point buy scores must be between 8 and 15";
                var cost = PointBuyCost(scores);
                return cost > PointBuyBudget
                    ? $"{cost - PointBuyBudget} points over the {PointBuyBudget}-point budget"
                    : null;
            case "array":
                return values.OrderByDescending(v => v).SequenceEqual(StandardArray)
                    ? null
                    : "Scores must use each of 15, 14, 13, 12, 10 and 8 once";
            case "manual":
                return values.Any(v => v is < 1 or > 20) ? "Scores must be between 1 and 20" : null;
            default:
                return $"Unknown score method '{method}'";
        }
    }
}
