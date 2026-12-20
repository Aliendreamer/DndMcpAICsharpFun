namespace DndMcpAICsharpFun.Features.Eval;

public sealed class EvalRun
{
    public long Id { get; set; }
    public EvalSet Set { get; set; }
    public EvalRunSource Source { get; set; }
    public EvalRunStatus Status { get; set; }
    public string Model { get; set; } = "";
    public DateTimeOffset StartedAt { get; set; }
    public DateTimeOffset? FinishedAt { get; set; }
    public int Passed { get; set; }
    public int Total { get; set; }
    public int InfraErrors { get; set; }
    public long? StartedByUserId { get; set; }
    public string? ReportFileName { get; set; }
    public string? CaseSetHash { get; set; }
    public string? Error { get; set; }
    public List<EvalCaseResult> Cases { get; set; } = [];
}

public sealed class EvalCaseResult
{
    public long Id { get; set; }
    public long RunId { get; set; }
    public string CaseId { get; set; } = "";
    public string Category { get; set; } = "";
    public string Tag { get; set; } = "";
    public bool Passed { get; set; }
    public List<string> Outcomes { get; set; } = [];

    /// <summary>Serialised, capped list of per-run details (see <see cref="EvalDetailCap"/>).</summary>
    public string? Detail { get; set; }

    /// <summary>The Langfuse trace id (32 hex) of the case's first run; null when the run was not traced.</summary>
    public string? TraceId { get; set; }
}