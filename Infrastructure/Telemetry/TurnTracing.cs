using System.Diagnostics;
using System.Globalization;

namespace DndMcpAICsharpFun.Infrastructure.Telemetry;

/// <summary>How Langfuse groups a trace: the session, the user and the tags.</summary>
public sealed record TraceGrouping(string SessionId, string UserId, IReadOnlyList<string> Tags, ExperimentContext? Experiment = null);

/// <summary>The Langfuse v4 experiment an eval turn belongs to: the run, its dataset and the dataset item (the case).</summary>
public sealed record ExperimentContext(string Id, string Name, string DatasetId, string ItemId);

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
    public const string ExperimentIdKey = "langfuse.experiment.id";
    public const string ExperimentNameKey = "langfuse.experiment.name";
    public const string ExperimentDatasetIdKey = "langfuse.experiment.dataset.id";
    public const string ExperimentItemIdKey = "langfuse.experiment.item.id";
    public const string ExperimentItemRootKey = "langfuse.experiment.item.root_observation_id";
    public const string ExperimentItemExpectedOutputKey = "langfuse.experiment.item.expected_output";
    public const string ObservationInputKey = "langfuse.observation.input";
    public const string ObservationOutputKey = "langfuse.observation.output";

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
        // A new turn must not be stamped with an outer turn's grouping (also when nothing records this turn).
        CurrentGrouping.Value = null;
        var activity = Source.StartActivity(spanName, ActivityKind.Internal, parentContext: default);
        if (activity is null)
        {
            Activity.Current = outer;
            return null;
        }

        var trimmed = question.Length > MaxNameLength ? question[..MaxNameLength] : question;
        var name = includeText && trimmed.Length > 0 ? trimmed : spanName;
        activity.SetTag(TraceNameKey, name);
        activity.SetTag(ObservationTypeKey, "chain");
        CurrentGrouping.Value = (activity, grouping, name);
        Stamp(activity, grouping, name);
        return new TurnScope(activity, outer);
    }

    internal static void Stamp(Activity activity, TraceGrouping grouping, string? traceName = null)
    {
        if (traceName is not null && activity.GetTagItem(TraceNameKey) is null) activity.SetTag(TraceNameKey, traceName);
        if (activity.GetTagItem(SessionKey) is null) activity.SetTag(SessionKey, grouping.SessionId);
        if (activity.GetTagItem(UserKey) is null) activity.SetTag(UserKey, grouping.UserId);
        if (activity.GetTagItem(TagsKey) is null) activity.SetTag(TagsKey, grouping.Tags.ToArray());
        // The experiment's root id always comes from the current turn (CurrentGrouping), not from the passed grouping.
        if (grouping.Experiment is { } experiment && CurrentGrouping.Value is { } held)
        {
            SetIfAbsent(activity, ExperimentIdKey, experiment.Id);
            SetIfAbsent(activity, ExperimentNameKey, experiment.Name);
            SetIfAbsent(activity, ExperimentDatasetIdKey, experiment.DatasetId);
            SetIfAbsent(activity, ExperimentItemIdKey, experiment.ItemId);
            SetIfAbsent(activity, ExperimentItemRootKey, held.Root.SpanId.ToHexString());
        }
    }

    private static void SetIfAbsent(Activity activity, string key, string value)
    {
        if (activity.GetTagItem(key) is null) activity.SetTag(key, value);
    }
}

/// <summary>A running turn's root span. Disposing stops it and restores the <see cref="Activity.Current"/> from before the turn.</summary>
public sealed class TurnScope(Activity activity, Activity? outer) : IDisposable
{
    public Activity Activity { get; } = activity;

    public ActivityTraceId TraceId => Activity.TraceId;

    /// <summary>The root span's id in hex, the id Langfuse's experiment item points at.</summary>
    public string RootSpanId => Activity.SpanId.ToHexString();

    public void SetStatus(ActivityStatusCode code) => Activity.SetStatus(code);

    /// <summary>Root span only: the question, as the experiment item's input.</summary>
    public void SetInput(string text) => Activity.SetTag(TurnTracing.ObservationInputKey, text);

    /// <summary>Root span only: the answer, as the experiment item's output.</summary>
    public void SetOutput(string text) => Activity.SetTag(TurnTracing.ObservationOutputKey, text);

    /// <summary>Root span only: the case's expected answer.</summary>
    public void SetExpectedOutput(string text) => Activity.SetTag(TurnTracing.ExperimentItemExpectedOutputKey, text);

    public void Dispose()
    {
        Activity.Dispose();
        Activity.Current = outer;
    }
}
