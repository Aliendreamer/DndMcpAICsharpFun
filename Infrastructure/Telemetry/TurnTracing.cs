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
    private static readonly AsyncLocal<(Activity Root, TraceGrouping Grouping)?> CurrentGrouping = new();

    /// <summary>The grouping of the turn running in this async flow; null once the turn's root span has stopped.</summary>
    public static TraceGrouping? Current =>
        CurrentGrouping.Value is { Root.IsStopped: false } held ? held.Grouping : null;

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
    /// </summary>
    public static Activity? StartTurn(string spanName, string question, TraceGrouping grouping, bool includeText)
    {
        // A new root: a Blazor circuit's leftover Activity.Current must not become its parent.
        var activity = Source.StartActivity(spanName, ActivityKind.Internal, parentContext: default);
        if (activity is null) return null;

        var trimmed = question.Length > MaxNameLength ? question[..MaxNameLength] : question;
        activity.SetTag(TraceNameKey, includeText && trimmed.Length > 0 ? trimmed : spanName);
        activity.SetTag(ObservationTypeKey, "chain");
        Stamp(activity, grouping);
        CurrentGrouping.Value = (activity, grouping);
        return activity;
    }

    internal static void Stamp(Activity activity, TraceGrouping grouping)
    {
        if (activity.GetTagItem(SessionKey) is null) activity.SetTag(SessionKey, grouping.SessionId);
        if (activity.GetTagItem(UserKey) is null) activity.SetTag(UserKey, grouping.UserId);
        if (activity.GetTagItem(TagsKey) is null) activity.SetTag(TagsKey, grouping.Tags.ToArray());
    }
}
