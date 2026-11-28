using System.Text.Json;

using DndMcpAICsharpFun.Features.Auth;
using DndMcpAICsharpFun.Features.Chat;

using DndMcpAICsharpFun.Infrastructure.Ollama;

using Microsoft.Extensions.AI;
using Microsoft.Extensions.Options;

namespace DndMcpAICsharpFun.Features.Admin;

public sealed record EvalTurnRequest(string Prompt, long? UserId = null, bool AllowWebSearch = false);

public sealed record EvalTurnResponse(
    string Model,
    string Text,
    IReadOnlyList<string> OfferedTools,
    IReadOnlyList<ToolCallTrace> ToolCalls,
    long LatencyMs);

/// <summary>One chat tool call: the tool's name and its arguments, as the model would send them.</summary>
public sealed record EvalToolRequest(string Name, Dictionary<string, JsonElement>? Arguments = null, long? UserId = null);

/// <summary>Seam over <see cref="DndChatService.RunTurnAsync"/> so the endpoint is testable without the chat stack.</summary>
public interface IEvalTurnRunner
{
    Task<ChatTurnResult> RunAsync(string prompt, long userId, bool allowWebSearch, CancellationToken ct);

    /// <summary>Runs one chat tool by name; null when the chat offers no tool of that name.</summary>
    Task<ToolCallTrace?> RunToolAsync(
        string name, IReadOnlyDictionary<string, object?> arguments, long userId, CancellationToken ct);
}

public sealed class DndChatEvalTurnRunner(DndChatService chat) : IEvalTurnRunner
{
    public Task<ChatTurnResult> RunAsync(string prompt, long userId, bool allowWebSearch, CancellationToken ct) =>
        chat.RunTurnAsync([new ChatMessage(ChatRole.User, prompt)], userId, allowWebSearch, ct);

    public Task<ToolCallTrace?> RunToolAsync(
        string name, IReadOnlyDictionary<string, object?> arguments, long userId, CancellationToken ct) =>
        chat.RunToolAsync(name, arguments, userId, ct);
}

/// <summary>Resolves the seeded <c>test</c> user's id (null when absent).</summary>
public interface IEvalUserResolver
{
    Task<long?> ResolveTestUserAsync(CancellationToken ct);
}

public sealed class RepositoryEvalUserResolver(UserRepository users) : IEvalUserResolver
{
    public async Task<long?> ResolveTestUserAsync(CancellationToken ct) =>
        (await users.FindByUsernameAsync("test"))?.Id;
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
            IOptions<OllamaOptions> ollama,
            CancellationToken ct) =>
        {
            if (body is null || string.IsNullOrWhiteSpace(body.Prompt))
                return Results.Problem("prompt is required.", statusCode: StatusCodes.Status400BadRequest);

            var userId = body.UserId;
            if (userId is null)
            {
                userId = await users.ResolveTestUserAsync(ct);
                if (userId is null)
                    return Results.Problem("No userId supplied and the seeded 'test' user was not found.",
                        statusCode: StatusCodes.Status400BadRequest);
            }

            ChatTurnResult turn;
            try
            {
                turn = await runner.RunAsync(body.Prompt, userId.Value, body.AllowWebSearch, ct);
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
                ollama.Value.ChatModel,
                turn.Text, turn.OfferedTools, turn.ToolCalls, turn.LatencyMs));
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

            var userId = body.UserId ?? await users.ResolveTestUserAsync(ct);
            if (userId is null)
                return Results.Problem("No userId supplied and the seeded 'test' user was not found.",
                    statusCode: StatusCodes.Status400BadRequest);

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