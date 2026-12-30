using DndMcpAICsharpFun.Domain;

namespace DndMcpAICsharpFun.Features.Eval;

/// <summary>The one place the per-set file names and labels live.</summary>
internal static class EvalSetInfo
{
    public static string CasesFile(EvalSet set) => set switch
    {
        EvalSet.Reference => "reference.json",
        EvalSet.Crosscheck => "crosscheck.json",
        EvalSet.Core => "manual.json",
        EvalSet.Cosmere => "questions.json",
        _ => throw new ArgumentOutOfRangeException(nameof(set)),
    };

    public static string? ReportFolder(EvalSet set) => set switch
    {
        EvalSet.Reference => "reference",
        EvalSet.Crosscheck => "crosscheck",
        EvalSet.Core => null,
        EvalSet.Cosmere => null,
        _ => throw new ArgumentOutOfRangeException(nameof(set)),
    };

    /// <summary>The game whose chat answers the set's questions.</summary>
    public static GameSystem Game(EvalSet set) => set switch
    {
        EvalSet.Reference or EvalSet.Crosscheck or EvalSet.Core => GameSystem.Dnd,
        EvalSet.Cosmere => GameSystem.Cosmere,
        _ => throw new ArgumentOutOfRangeException(nameof(set)),
    };

    public static string Label(EvalSet set) => set switch
    {
        EvalSet.Reference => "Reference",
        EvalSet.Crosscheck => "Cross-check",
        EvalSet.Core => "Core",
        EvalSet.Cosmere => "Cosmere",
        _ => throw new ArgumentOutOfRangeException(nameof(set)),
    };
}