using System.Diagnostics;
using System.Globalization;

namespace DndMcpAICsharpFun.Infrastructure.Telemetry;

/// <summary>How Langfuse groups a trace: the session, the user and the tags.</summary>
public sealed record TraceGrouping(string SessionId, string UserId, IReadOnlyList<string> Tags);

/// <summary>
/// One trace per question. <see cref="StartTurn"/> opens a new root span on the AI source and keeps its grouping in an
/// <see cref="AsyncLocal{T}"/> until it is disposed, so <see cref="TraceGroupingProcessor"/> can stamp it on every child span.
/// </summary>
public static class TurnTracing
{
    public const string SessionKey = "langfuse.session.id";
    public const string UserKey = "langfuse.user.id";
    public const string TagsKey = "langfuse.trace.tags";
    public const string TraceNameKey = "langfuse.trace.name";
    public const string ObservationTypeKey = "langfuse.observation.type";

    private const int MaxNameLength = 200;
    private static readonly ActivitySource Source = new(AiTelemetry.SourceName);
    private static readonly AsyncLocal<(Activity Root, TraceGrouping Grouping, string TraceName)?> CurrentGrouping = new();

    /// <summary>The grouping of the turn running in this async flow; null once the turn's root span has stopped.</summary>
    public static TraceGrouping? Current =>
        CurrentGrouping.Value is { Root.IsStopped: false } held ? held.Grouping : null;

    /// <summary>The trace name of the turn running in this async flow; null once its root span has stopped.</summary>
    public static string? CurrentTraceName =>
        CurrentGrouping.Value is { Root.IsStopped: false } held ? held.TraceName : null;

    /// <summary>Chat grouping; a null user is <c>unknown</c>.</summary>
    public static TraceGrouping Chat(long? userId, DateTimeOffset now)
    {
        var user = userId?.ToString(CultureInfo.InvariantCulture) ?? "unknown";
        return new($"chat-{user}-{now.UtcDateTime:yyyy-MM-dd}", user, ["chat"]);
    }

    public static TraceGrouping Eval(string session, string caseId, string set, long userId) =>
        new(session, userId.ToString(CultureInfo.InvariantCulture), ["eval", $"case:{caseId}", $"set:{set}"]);

    /// <summary>
    /// Null when nothing listens to the AI source. Dispose the result to end the turn. The trace is named after the
    /// question only when <paramref name="includeText"/> (the sensitive-data switch) is on; otherwise after the span.
    /// The span is a true root: the ambient <see cref="Activity.Current"/> is set aside while it starts and put back on dispose.
    /// </summary>
    public static TurnScope? StartTurn(string spanName, string question, TraceGrouping grouping, bool includeText)
    {
        var outer = Activity.Current;
        Activity.Current = null;
        var activity = Source.StartActivity(spanName, ActivityKind.Internal, parentContext: default);
        if (activity is null)
        {
            // Nothing records this turn: drop any outer turn's grouping so it isn't stamped onto this flow's spans.
            CurrentGrouping.Value = null;
            Activity.Current = outer;
            return null;
        }

        var trimmed = question.Length > MaxNameLength ? question[..MaxNameLength] : question;
        var name = includeText && trimmed.Length > 0 ? trimmed : spanName;
        activity.SetTag(TraceNameKey, name);
        activity.SetTag(ObservationTypeKey, "chain");
        Stamp(activity, grouping, name);
        CurrentGrouping.Value = (activity, grouping, name);
        return new TurnScope(activity, outer);
    }

    internal static void Stamp(Activity activity, TraceGrouping grouping, string? traceName = null)
    {
        if (traceName is not null && activity.GetTagItem(TraceNameKey) is null) activity.SetTag(TraceNameKey, traceName);
        if (activity.GetTagItem(SessionKey) is null) activity.SetTag(SessionKey, grouping.SessionId);
        if (activity.GetTagItem(UserKey) is null) activity.SetTag(UserKey, grouping.UserId);
        if (activity.GetTagItem(TagsKey) is null) activity.SetTag(TagsKey, grouping.Tags.ToArray());
    }
}

/// <summary>A running turn's root span. Disposing stops it and restores the <see cref="Activity.Current"/> from before the turn.</summary>
public sealed class TurnScope(Activity activity, Activity? outer) : IDisposable
{
    public Activity Activity { get; } = activity;

    public ActivityTraceId TraceId => Activity.TraceId;

    public void SetStatus(ActivityStatusCode code) => Activity.SetStatus(code);

    public void Dispose()
    {
        Activity.Dispose();
        Activity.Current = outer;
    }
}
