using System.Globalization;
using System.Text.Json;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Auth;
using DndMcpAICsharpFun.Features.Chat;
using DndMcpAICsharpFun.Features.Eval;
using DndMcpAICsharpFun.Infrastructure.Chat;
using DndMcpAICsharpFun.Infrastructure.Langfuse;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;
using DndMcpAICsharpFun.Infrastructure.Telemetry;

using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Options;

namespace DndMcpAICsharpFun.Features.Admin;

/// <summary>One prior chat message; Role is "user" or "assistant".</summary>
public sealed record EvalMessage(string Role, string Text);

public sealed record EvalTurnRequest(
    string Prompt, bool AllowWebSearch = false, IReadOnlyList<EvalMessage>? Messages = null,
    string? Session = null, string? CaseId = null, string? Set = null);

/// <summary>How an eval turn is grouped in Langfuse.</summary>
public sealed record EvalTraceTag(string Session, string CaseId, string Set, string? Expected = null)
{
    /// <summary>The game whose chat answers.</summary>
    public GameSystem Game { get; init; } = GameSystem.Dnd;
}

public sealed record EvalTurnResponse(
    string Model,
    string Text,
    IReadOnlyList<string> OfferedTools,
    IReadOnlyList<ToolCallTrace> ToolCalls,
    long LatencyMs,
    IReadOnlyList<AskedBook>? AskedBooks = null,
    string? TraceId = null);

/// <summary>One chat tool call: the tool's name and its arguments, as the model would send them.</summary>
public sealed record EvalToolRequest(string Name, Dictionary<string, JsonElement>? Arguments = null);

/// <summary>Which set a run asks: the name of an <see cref="EvalSet"/>, in any case.</summary>
public sealed record EvalRunRequestBody(string? Set);

/// <summary>A run that has begun: its number on Admin, Eval, and how many questions it asks.</summary>
public sealed record EvalRunStarted(long RunId, int Questions);

/// <summary>Seam over <see cref="DndChatService.RunTurnAsync"/> so the endpoint is testable without the chat stack.</summary>
public interface IEvalTurnRunner
{
    Task<ChatTurnResult> RunAsync(
        string prompt, long userId, bool allowWebSearch, CancellationToken ct,
        IReadOnlyList<EvalMessage>? history = null, EvalTraceTag? tag = null);

    /// <summary>Runs one chat tool by name; null when the chat offers no tool of that name.</summary>
    Task<ToolCallTrace?> RunToolAsync(
        string name, IReadOnlyDictionary<string, object?> arguments, long userId, CancellationToken ct);
}

public sealed class DndChatEvalTurnRunner : IEvalTurnRunner
{
    private readonly DndChatService _chat;
    private readonly DbSessionContext _session;
    private readonly LangfuseDatasetIds _datasetIds;
    private readonly IOptions<ChatModelOptions> _chatModel;
    private readonly IConfiguration? _configuration;
    private readonly Func<GameSystem, IReadOnlyList<ChatMessage>, long, bool, CancellationToken, Task<ChatTurnResult>> _runTurn;
    private readonly Func<GameSystem, bool> _mayTrace;

    public DndChatEvalTurnRunner(
        DndChatService chat, DbSessionContext session, LangfuseDatasetIds datasetIds, IOptions<ChatModelOptions> chatModel,
        IConfiguration? configuration = null)
        : this(chat, session, datasetIds, chatModel, configuration,
            (game, messages, user, web, token) => chat.RunTurnAsync(game, messages, user, web, token),
            game => chat.TextMayBeTraced(game))
    {
    }

    /// <summary>Test seam: the chat turn is a delegate so RunAsync can be exercised without the chat stack.</summary>
    internal DndChatEvalTurnRunner(
        DndChatService chat, DbSessionContext session, LangfuseDatasetIds datasetIds, IOptions<ChatModelOptions> chatModel,
        IConfiguration? configuration,
        Func<GameSystem, IReadOnlyList<ChatMessage>, long, bool, CancellationToken, Task<ChatTurnResult>> runTurn,
        Func<GameSystem, bool> mayTrace)
    {
        _mayTrace = mayTrace;
        _chat = chat;
        _session = session;
        _datasetIds = datasetIds;
        _chatModel = chatModel;
        _configuration = configuration;
        _runTurn = runTurn;
    }

    // Eval turns (HTTP endpoints and the run worker) act as the resolved user, not in system mode.
    public async Task<ChatTurnResult> RunAsync(
        string prompt, long userId, bool allowWebSearch, CancellationToken ct,
        IReadOnlyList<EvalMessage>? history = null, EvalTraceTag? tag = null)
    {
        var messages = new List<ChatMessage>();
        foreach (var m in history ?? [])
            messages.Add(new ChatMessage(ToRole(m.Role) ?? ChatRole.User, m.Text));
        messages.Add(new ChatMessage(ChatRole.User, prompt));
        // Untagged turns come from the D&D tool endpoints.
        var game = tag?.Game ?? GameSystem.Dnd;
        // The set "Cosmere" asks about adventures too, and only admins start it and see it: its turns read as an admin.
        using var scope = _session.RunAsUser(userId, isAdmin: game == GameSystem.Cosmere);
        var mayTrace = _mayTrace(game);
        var includeText = mayTrace
            && (_configuration?.GetSection("OpenTelemetry").GetValue<bool>("AiSensitiveData") ?? false);
        // The await stays here: StartTurn writes AsyncLocals, which only reach the chat turn when set in this flow.
        // A quiet game has no dataset in Langfuse, so its turns are no experiment items and carry no expected answer.
        var experiment = mayTrace ? await ResolveExperimentAsync(tag, ct) : null;
        using var span = BeginTurn(prompt, userId, mayTrace || tag is null ? tag : tag with { Expected = null }, experiment, includeText);
        var turn = await _runTurn(game, messages, userId, allowWebSearch, ct);
        return EndTurn(span, turn, includeText);
    }

    /// <summary>The Langfuse experiment a tagged turn belongs to: the session is the experiment, the case is the dataset item.</summary>
    internal async Task<ExperimentContext?> ResolveExperimentAsync(EvalTraceTag? tag, CancellationToken ct) =>
        tag is null
            ? null
            : new ExperimentContext(
                tag.Session,
                $"{tag.Session} \u00b7 {tag.Set} \u00b7 {_chatModel.Value.Model}",
                await _datasetIds.ResolveAsync(LangfuseEvalSink.DatasetName(tag.Set), ct),
                tag.CaseId);

    /// <summary>
    /// Opens the turn's root span (synchronously, so its ambient state reaches the caller). One trace per eval question;
    /// a call without a tag is grouped under the ad-hoc session.
    /// </summary>
    internal static TurnScope? BeginTurn(
        string prompt, long userId, EvalTraceTag? tag, ExperimentContext? experiment, bool includeText)
    {
        var grouping = tag is null
            ? new TraceGrouping("eval-adhoc", userId.ToString(CultureInfo.InvariantCulture), ["eval"])
            : TurnTracing.Eval(tag.Session, tag.CaseId, tag.Set, userId) with { Experiment = experiment };
        var span = TurnTracing.StartTurn("eval turn", prompt, grouping, includeText);
        if (span is not null)
        {
            if (includeText)
                span.SetInput(prompt);
            if (tag?.Expected is { } expected)
                span.SetExpectedOutput(expected);
        }

        return span;
    }

    /// <summary>Sets the answer on the root span (only with the sensitive-data switch on) and returns the result with its trace and root span ids.</summary>
    internal static ChatTurnResult EndTurn(TurnScope? span, ChatTurnResult turn, bool includeText)
    {
        if (includeText)
            span?.SetOutput(turn.Text);
        return turn with { TraceId = span?.TraceId.ToHexString(), RootSpanId = span?.RootSpanId };
    }

    /// <summary>"user"/"assistant" (case-insensitive) to a chat role; null for anything else.</summary>
    internal static ChatRole? ToRole(string? role) =>
        string.Equals(role, "user", StringComparison.OrdinalIgnoreCase) ? ChatRole.User
        : string.Equals(role, "assistant", StringComparison.OrdinalIgnoreCase) ? ChatRole.Assistant
        : null;

    public async Task<ToolCallTrace?> RunToolAsync(
        string name, IReadOnlyDictionary<string, object?> arguments, long userId, CancellationToken ct)
    {
        using var scope = _session.RunAsUser(userId);
        return await _chat.RunToolAsync(GameSystem.Dnd, name, arguments, userId, ct);
    }
}

/// <summary>Resolves the seeded <c>eval</c> user's id (null when absent).</summary>
public interface IEvalUserResolver
{
    Task<long?> ResolveTestUserAsync(CancellationToken ct);
}

public sealed class RepositoryEvalUserResolver(UserRepository users) : IEvalUserResolver
{
    public async Task<long?> ResolveTestUserAsync(CancellationToken ct) =>
        (await users.FindServiceUserAsync("eval", ct))?.Id;
}

public static class EvalAdminEndpoints
{
    public static RouteGroupBuilder MapEvalAdmin(this RouteGroupBuilder group)
    {
        // POST /admin/eval/turn — one isolated production chat turn; returns text + tool trace.
        group.MapPost("/eval/turn", async (
            EvalTurnRequest? body,
            IEvalTurnRunner runner,
            IEvalUserResolver users,
            IOptions<ChatModelOptions> chatModel,
            CancellationToken ct) =>
        {
            if (body is null || string.IsNullOrWhiteSpace(body.Prompt))
                return Results.Problem("prompt is required.", statusCode: StatusCodes.Status400BadRequest);

            if (body.Messages?.Any(m => DndChatEvalTurnRunner.ToRole(m?.Role) is null || m?.Text is null) == true)
                return Results.Problem("messages[].role must be 'user' or 'assistant' and text is required.",
                    statusCode: StatusCodes.Status400BadRequest);

            // Always the seeded eval user: the admin key never lets a caller act as somebody.
            var userId = await users.ResolveTestUserAsync(ct);
            if (userId is null)
                return Results.Problem("The seeded eval user was not found.", statusCode: StatusCodes.Status400BadRequest);

            ChatTurnResult turn;
            try
            {
                turn = await runner.RunAsync(body.Prompt, userId.Value, body.AllowWebSearch, ct, body.Messages,
                    string.IsNullOrWhiteSpace(body.Session) ? null
                        : new EvalTraceTag(body.Session, body.CaseId ?? "adhoc", (body.Set ?? "adhoc").ToLowerInvariant()));
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested)
            {
                // Only the caller aborting propagates; an HttpClient timeout (also an
                // OperationCanceledException) is a model/infra failure -> 502 below.
                throw;
            }
            catch (Exception ex)
            {
                return Results.Problem($"Chat turn failed: {ex.Message}", statusCode: StatusCodes.Status502BadGateway);
            }

            return Results.Ok(new EvalTurnResponse(
                chatModel.Value.Model,
                turn.Text, turn.OfferedTools, turn.ToolCalls, turn.LatencyMs, turn.AskedBooks, turn.TraceId));
        });

        // POST /admin/eval/runs — starts a whole set, as the button on Admin ▸ Eval does; the page shows it running.
        group.MapPost("/eval/runs", async (
            EvalRunRequestBody? body,
            [FromServices] EvalRunService runs,
            IEvalUserResolver users,
            CancellationToken ct) =>
        {
            var names = Enum.GetNames<EvalSet>();
            if (names.FirstOrDefault(n => n.Equals(body?.Set, StringComparison.OrdinalIgnoreCase)) is not { } name)
                return Results.Problem($"set must be one of: {string.Join(", ", names)}.", statusCode: StatusCodes.Status400BadRequest);

            var userId = await users.ResolveTestUserAsync(ct);
            if (userId is null)
                return Results.Problem("The seeded eval user was not found.", statusCode: StatusCodes.Status400BadRequest);

            var set = Enum.Parse<EvalSet>(name);
            var questions = runs.Preview(set).CaseCount;
            // Not the request's token: a caller that hangs up must not leave a run half started.
            var start = await runs.StartAsync(set, userId.Value, CancellationToken.None);
            return start is { Started: true, RunId: { } id }
                ? Results.Accepted(value: new EvalRunStarted(id, questions))
                : Results.Problem(start.Message, statusCode: StatusCodes.Status409Conflict);
        });

        // POST /admin/eval/tool — runs one chat tool (MCP or in-process, e.g. ask_rules) and returns its
        // full, uncut result, so saved eval turns can be replayed against the model with other prompts.
        group.MapPost("/eval/tool", async (
            EvalToolRequest? body,
            IEvalTurnRunner runner,
            IEvalUserResolver users,
            CancellationToken ct) =>
        {
            if (body is null || string.IsNullOrWhiteSpace(body.Name))
                return Results.Problem("name is required.", statusCode: StatusCodes.Status400BadRequest);

            var userId = await users.ResolveTestUserAsync(ct);
            if (userId is null)
                return Results.Problem("The seeded eval user was not found.", statusCode: StatusCodes.Status400BadRequest);

            var arguments = (body.Arguments ?? []).ToDictionary(kv => kv.Key, kv => (object?)kv.Value);
            ToolCallTrace? trace;
            try
            {
                trace = await runner.RunToolAsync(body.Name, arguments, userId.Value, ct);
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                return Results.Problem($"Tool failed: {ex.Message}", statusCode: StatusCodes.Status502BadGateway);
            }

            return trace is null
                ? Results.Problem($"The chat offers no tool named '{body.Name}'.", statusCode: StatusCodes.Status404NotFound)
                : Results.Ok(trace);
        });

        return group;
    }
}