namespace DndMcpAICsharpFun.Tools.ModelEval.Trend;

internal sealed record TrendSet(string Name, string ReportsDir, string CasesPath, string StoreDir);

internal static class TrendSets
{
    public static TrendSet For(string name, string repoRoot)
    {
        var reports = Path.Combine(repoRoot, "Tools", "ModelEval", "reports");
        var cases = Path.Combine(repoRoot, "Tools", "ModelEval", "cases");
        var store = Path.Combine(reports, "aieval", name, "store");
        return name switch
        {
            "core" => new TrendSet(name, reports, Path.Combine(cases, "manual.json"), store),
            "reference" or "crosscheck" => new TrendSet(name, Path.Combine(reports, name), Path.Combine(cases, name + ".json"), store),
            _ => throw new ArgumentException($"Unknown trend set '{name}'.", nameof(name)),
        };
    }
}
