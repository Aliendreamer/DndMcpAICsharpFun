namespace DndMcpAICsharpFun.Domain;

/// <summary>Why a view-as-user ended. Stored as text.</summary>
public enum ViewEndReason { Exit, TimeLimit, AdminInactive, Ended }

/// <summary>
/// One look-only view of the app as another user: who looked (<see cref="AdminUserId"/>), whom (<see cref="TargetUserId"/>),
/// when, and how it ended. An open row (no <see cref="EndedAt"/>) past the time limit counts as ended by the time limit.
/// The viewed user reads only their latest date through SQL functions, never this row.
/// </summary>
public sealed class ViewAsSession
{
    public long Id { get; set; }
    public long AdminUserId { get; set; }
    public long TargetUserId { get; set; }
    public DateTimeOffset StartedAt { get; set; }
    public DateTimeOffset? EndedAt { get; set; }
    public ViewEndReason? EndReason { get; set; }
    public DateTimeOffset? NoticeDismissedAt { get; set; }
}
