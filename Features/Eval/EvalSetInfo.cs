namespace DndMcpAICsharpFun.Features.Eval;

/// <summary>The one place the per-set file names and labels live.</summary>
internal static class EvalSetInfo
{
    public static string CasesFile(EvalSet set) => set switch
    {
        EvalSet.Reference => "reference.json",
        EvalSet.Crosscheck => "crosscheck.json",
        EvalSet.Core => "manual.json",
        _ => throw new ArgumentOutOfRangeException(nameof(set)),
    };

    public static string? ReportFolder(EvalSet set) => set switch
    {
        EvalSet.Reference => "reference",
        EvalSet.Crosscheck => "crosscheck",
        EvalSet.Core => null,
        _ => throw new ArgumentOutOfRangeException(nameof(set)),
    };

    public static string Label(EvalSet set) => set switch
    {
        EvalSet.Reference => "Reference",
        EvalSet.Crosscheck => "Cross-check",
        EvalSet.Core => "Core",
        _ => throw new ArgumentOutOfRangeException(nameof(set)),
    };
}