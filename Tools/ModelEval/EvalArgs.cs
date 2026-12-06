namespace DndMcpAICsharpFun.Tools.ModelEval;

internal sealed record EvalArgs(
    string Model,
    bool ThinkOn,
    int Runs,
    string BaseUrl,
    string? PersonaPath,
    string Mode = "stub",
    string Host = "http://localhost:5101",
    string? AdminKey = null,
    int? Seed = null,
    int? Count = null,
    string? Books = null,
    string? Categories = null,
    string? Baseline = null,
    string CanonicalDir = "books/canonical",
    string ReportsDir = "Tools/ModelEval/reports",
    string ManualPath = "Tools/ModelEval/cases/manual.json",
    string? Error = null,
    string? TrendSet = null,
    string? TrendReportPath = null,
    bool TrendRebuild = false)
{
    public static EvalArgs Parse(string[] args)
    {
        var model = "qwen3:8b";
        var thinkOn = true;
        int? runs = null;
        var baseUrl = "http://localhost:11434";
        var personaPath = (string?)null;
        var mode = "stub";
        var host = "http://localhost:5101";
        string? adminKey = null;
        int? seed = null;
        int? count = null;
        string? books = null;
        string? categories = null;
        string? baseline = null;
        var canonicalDir = "books/canonical";
        var reportsDir = "Tools/ModelEval/reports";
        var manualPath = "Tools/ModelEval/cases/manual.json";
        string? error = null;
        string? trendSet = null;
        string? trendReport = null;
        var trendRebuild = false;

        for (var i = 0; i < args.Length; i++)
        {
            if (args[i] == "--rebuild") { trendRebuild = true; continue; }
            if (i == args.Length - 1) break; // a trailing valued flag has no value; ignore it as before
            switch (args[i])
            {
                case "--model": model = args[++i]; break;
                case "--think": thinkOn = !string.Equals(args[++i], "off", StringComparison.OrdinalIgnoreCase); break;
                case "--runs": runs = int.Parse(args[++i]); break;
                case "--base-url": baseUrl = args[++i]; break;
                case "--persona": personaPath = args[++i]; break;
                case "--mode":
                    var m = args[++i].ToLowerInvariant();
                    if (m is "stub" or "full" or "trend") mode = m;
                    else error = $"Unknown --mode '{m}'. Expected 'stub', 'full' or 'trend'.";
                    break;
                case "--set": trendSet = args[++i].ToLowerInvariant(); break;
                case "--report": trendReport = args[++i]; break;
                case "--host": host = args[++i]; break;
                case "--admin-key": adminKey = args[++i]; break;
                case "--seed": seed = int.Parse(args[++i]); break;
                case "--count": count = int.Parse(args[++i]); break;
                case "--books": books = args[++i]; break;
                case "--categories": categories = args[++i]; break;
                case "--baseline": baseline = args[++i]; break;
                case "--canonical-dir": canonicalDir = args[++i]; break;
                case "--reports-dir": reportsDir = args[++i]; break;
                case "--manual": manualPath = args[++i]; break;
            }
        }

        adminKey ??= Environment.GetEnvironmentVariable("ADMIN_API_KEY");
        var effectiveRuns = runs ?? (mode == "full" ? 1 : 5);

        if (error is null && mode == "trend")
        {
            if (trendSet is not ("core" or "reference" or "crosscheck"))
                error = $"--mode trend needs --set core|reference|crosscheck (got '{trendSet}').";
            else if ((trendReport is null) == !trendRebuild)
                error = "--mode trend needs exactly one of --report <file> or --rebuild.";
        }

        return new EvalArgs(model, thinkOn, effectiveRuns, baseUrl, personaPath, mode, host, adminKey,
            seed, count, books, categories, baseline, canonicalDir, reportsDir, manualPath, error,
            trendSet, trendReport, trendRebuild);
    }
}