using System.Diagnostics;

namespace DndMcpAICsharpFun.Tools.ModelEval.Trend;

internal static class TrendRunner
{
    public static async Task<int> RunAsync(EvalArgs a)
    {
        try
        {
            var set = TrendSets.For(a.TrendSet!, Directory.GetCurrentDirectory());
            if (a.TrendRebuild)
            {
                var n = await TrendRecorder.RebuildAsync(set, Console.Error, CancellationToken.None);
                Console.Error.WriteLine($"[trend] {set.Name}: {n} run(s) loaded");
            }
            else
            {
                await TrendRecorder.RecordAsync(a.TrendReportPath!, set, CancellationToken.None);
                Console.Error.WriteLine($"[trend] {set.Name}: recorded {Path.GetFileName(a.TrendReportPath)}");
            }
            return await RenderAsync(set);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"[trend] failed: {ex.Message}");
            return 1;
        }
    }

    private static async Task<int> RenderAsync(TrendSet set)
    {
        if (!Directory.Exists(set.StoreDir)) return 0;
        var html = Path.Combine(Path.GetDirectoryName(set.StoreDir)!, "report.html");
        var psi = new ProcessStartInfo("dotnet")
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        };
        foreach (var arg in new[] { "tool", "run", "aieval", "report", "-p", set.StoreDir, "-o", html, "-n", "1000" })
            psi.ArgumentList.Add(arg);
        using var p = Process.Start(psi)!;
        var err = p.StandardError.ReadToEndAsync();
        await p.StandardOutput.ReadToEndAsync();
        await p.WaitForExitAsync();
        if (p.ExitCode != 0)
        {
            Console.Error.WriteLine($"[trend] aieval report failed: {await err}");
            return 1;
        }
        Console.Error.WriteLine($"[trend] html: {html}");
        return 0;
    }
}
