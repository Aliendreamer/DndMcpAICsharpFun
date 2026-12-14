namespace DndMcpAICsharpFun.Features.Eval;

internal sealed record EvalProgressSnapshot(long RunId, EvalSet Set, int Done, int Total, int Passed, DateTimeOffset StartedAt);

internal enum EvalCancelResult { Cancelled, NothingRunning, UserInactive }

internal sealed record EvalStartResult(bool Started, long? RunId, string? Message)
{
    public static EvalStartResult Refused(string message) => new(false, null, message);
}

internal sealed record EvalStartPreview(int CaseCount, TimeSpan Estimate, string? Error)
{
    public const int SecondsPerCase = 18;
}

internal sealed record EvalRunRequest(long RunId, EvalSet Set, IReadOnlyList<Runner.EvalCase> Cases, CancellationToken Token);