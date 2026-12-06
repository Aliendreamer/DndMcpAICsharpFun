using DndMcpAICsharpFun.Tools.ModelEval;

const string persona =
    "You are a D&D companion assistant. When the user's request matches one of your tools, CALL " +
    "the tool and answer STRICTLY from its result — never fabricate numbers, stat blocks, or citations. " +
    "For casual conversation with no tool match, just reply normally without calling a tool. " +
    "Report tool results in prose, not as numbered lists.";

var a = EvalArgs.Parse(args);
if (a.Error is { } argError)
{
    Console.Error.WriteLine(argError);
    return 1;
}
if (a.Mode == "trend")
    return await DndMcpAICsharpFun.Tools.ModelEval.Trend.TrendRunner.RunAsync(a);
if (a.Mode == "full")
    return await DndMcpAICsharpFun.Tools.ModelEval.Full.FullModeRunner.RunAsync(a);

var client = ModelClientFactory.Build(a);

var systemPersona = a.PersonaPath is { } p ? await File.ReadAllTextAsync(p) : persona;
Console.Error.WriteLine($"[persona] {(a.PersonaPath ?? "<default>")}");

var results = new List<(Scenario, IReadOnlyList<RunResult>)>();
foreach (var scenario in Scenarios.All)
{
    var runs = new List<RunResult>();
    for (var i = 0; i < a.Runs; i++)
    {
        Console.Error.WriteLine($"[{scenario.Name}] run {i + 1}/{a.Runs}...");
        runs.Add(await ScenarioRunner.RunOnceAsync(client, scenario, a.ThinkOn, systemPersona));
    }
    results.Add((scenario, runs));
}

Scorecard.Print(a, results);
return 0;