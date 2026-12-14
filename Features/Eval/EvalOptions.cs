namespace DndMcpAICsharpFun.Features.Eval;

/// <summary>Where the eval case files and JSON reports live. Defaults are the repo-relative dev paths; compose overrides them.</summary>
public sealed class EvalOptions
{
    public const string Section = "Eval";

    public string CasesDir { get; set; } = "Tools/ModelEval/cases";

    public string ReportsDir { get; set; } = "Tools/ModelEval/reports";
}