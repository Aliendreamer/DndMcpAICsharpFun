namespace DndMcpAICsharpFun.Features.Eval;

/// <summary>Display text for the Admin > Eval page, kept out of the component so it is unit-testable.</summary>
internal static class EvalAdminViewModel
{
    public static string ProgressText(EvalProgressSnapshot p) =>
        $"Question {Math.Min(p.Done + 1, p.Total)} of {p.Total}, {p.Passed} passed so far";

    public static int ProgressPercent(EvalProgressSnapshot p) =>
        p.Total <= 0 ? 0 : Math.Clamp(p.Done * 100 / p.Total, 0, 100);

    public static string EstimateText(EvalStartPreview p)
    {
        var minutes = Math.Max(1, (int)Math.Ceiling(p.Estimate.TotalMinutes));
        var m = minutes == 1 ? "minute" : "minutes";
        var q = p.CaseCount == 1 ? "question" : "questions";
        return $"about {minutes} {m} for {p.CaseCount} {q}";
    }

    public static string WarningText(EvalSet set, EvalStartPreview p) =>
        $"Run the {EvalSetInfo.Label(set)} set? This uses the GPU heavily, so close games and other GPU programs first; " +
        $"it takes {EstimateText(p)}. Only one run can be active at a time.";

    public static string ImportText(EvalImportResult r) =>
        $"Imported {r.Imported}, skipped {r.Skipped}, unreadable {r.Unreadable}.";
}
