using System.Diagnostics;
using System.Security.Claims;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Chat.Systems;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

using Microsoft.Extensions.AI;

namespace DndMcpAICsharpFun.Features.Chat;

/// <summary>
/// The chat of every game: each has its own <see cref="ChatConversation"/> (messages and notes), and what a game brings
/// to a turn is its <see cref="IChatSystem"/>. What is the same for all stands here.
/// </summary>
public sealed class DndChatService(
    ChatSystems systems,
    ChatRepository chatRepository,
    IHttpContextAccessor httpContextAccessor,
    ChatRateLimiter rateLimiter,
    PersonaProvider personaProvider,
    DbSessionContext session,
    ILogger<DndChatService>? logger = null,
    ConversationNotesWriter? notesWriter = null,
    IConfiguration? configuration = null,
    TimeProvider? clock = null)
{
    // think-on reasoning cost grows with prompt size, so only the most recent window of
    // a conversation is sent to the model; the full one is still loaded/displayed/persisted.
    // Only the trace's session day comes from it; a service built without a clock (tests) groups under the epoch day.
    private DateTimeOffset Now() => clock?.GetUtcNow() ?? DateTimeOffset.UnixEpoch;

    private const int MaxModelHistoryMessages = 12;

    // Conversation notes: every NotesEvery user prompts, one background call folds the turns older
    // than the last NotesKeepExchanges exchanges into the notes; the model then sees persona, notes
    // and only the turns the notes do not cover.
    private const int NotesEvery = 5;
    private const int NotesKeepExchanges = 2;

    private readonly Dictionary<GameSystem, ChatConversation> _conversations = [];

    // Question text goes in the trace name only with the same switch that records prompt text.
    private bool IncludeTraceText =>
        configuration?.GetSection("OpenTelemetry").GetValue<bool>("AiSensitiveData") ?? false;

    /// <summary>The game's conversation notes, or null when none are written yet.</summary>
    internal string? NotesOf(GameSystem game) => Conversation(game).Notes?.Text;

    /// <summary>The running (or last started) notes write, for tests to await.</summary>
    internal Task? NotesTaskOf(GameSystem game) => Conversation(game).NotesTask;

    /// <summary>The longest a turn waits for a running notes write before it goes on without it.</summary>
    internal TimeSpan NotesWaitBound { get; init; } = TimeSpan.FromSeconds(30);

    /// <summary>The games a conversation can be held about, in the order of their tabs.</summary>
    public IReadOnlyList<GameSystem> Games => systems.All;

    /// <summary>The placeholder of the game's empty message box.</summary>
    public string PlaceholderOf(GameSystem game) => systems.For(game).Placeholder;

    public bool TextMayBeTraced(GameSystem game) => systems.For(game).TextMayBeTraced;

    public List<ChatMessage> HistoryOf(GameSystem game) => Conversation(game).Messages;

    private ChatConversation Conversation(GameSystem game)
    {
        if (_conversations.TryGetValue(game, out var conversation)) return conversation;
        _ = systems.For(game); // refuses a game the chat does not serve
        return _conversations[game] = new ChatConversation(game);
    }

    private long? UserId() =>
        long.TryParse(httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var id)
            ? id
            : null;

    /// <summary>The game of the signed-in user's newest message; D&amp;D without one.</summary>
    public async Task<GameSystem> OpeningGameAsync() =>
        UserId() is { } userId
        && await chatRepository.LastGameAsync(userId) is { } last
        && systems.All.Contains(last)
            ? last
            : GameSystem.Dnd;

    /// <summary>Opens an empty conversation on screen; the greeting is never saved.</summary>
    public void AddGreeting(GameSystem game) =>
        Conversation(game).AddUnsaved(ChatRole.Assistant, systems.For(game).Greeting);

    /// <summary>
    /// Populate the game's conversation from the signed-in user's persisted chat turns,
    /// so it is replayed when the page is (re)opened. No-op if already loaded
    /// or if there is no authenticated user. Caps replay to the most recent turns to bound
    /// the LLM context window.
    /// </summary>
    public Task LoadHistoryAsync(GameSystem game, int maxTurns = 40)
    {
        var conversation = Conversation(game);
        // A tab opened again while it is still loading must not load a second time.
        if (conversation.Loading is { IsCompleted: false } running) return running;
        if (conversation.Messages.Count > 0) return Task.CompletedTask;
        return conversation.Loading = LoadAsync(conversation, maxTurns);
    }

    private async Task LoadAsync(ChatConversation conversation, int maxTurns)
    {
        if (UserId() is not { } userId) return;

        var recent = await chatRepository.GetRecentHistoryAsync(userId, conversation.Game, maxTurns);
        foreach (var t in recent.Turns)
        {
            var message = new ChatMessage(
                t.Role == "user" ? ChatRole.User : ChatRole.Assistant, t.Content);
            if (t.Sources is { Count: > 0 } sources)
                (message.AdditionalProperties ??= [])[ChatSources.SourcesKey] = sources;
            if (t.Cards is { Count: > 0 } cards)
                (message.AdditionalProperties ??= [])[ChatCards.CardsKey] = cards;
            if (!string.IsNullOrEmpty(t.TraceId))
                (message.AdditionalProperties ??= [])[ChatTraceLink.Key] = t.TraceId;
            conversation.Messages.Add(message);
        }

        // Turns older than the cap are in the notes' coverage count but not in the conversation.
        conversation.NotLoadedMessages = recent.Older;
        conversation.NotLoadedUserPrompts = recent.OlderUserTurns;

        try
        {
            var saved = await chatRepository.GetNotesAsync(userId, conversation.Game);
            conversation.Notes = saved is null || string.IsNullOrWhiteSpace(saved.Notes)
                ? null
                : new NotesState(saved.Notes, saved.CoveredMessages);
        }
        catch (Exception ex)
        {
            logger?.LogWarning(ex, "Loading conversation notes failed; continuing without them.");
            conversation.Notes = null;
        }
    }

    /// <summary>
    /// Sends a message in a game's conversation; the answer goes there, whichever one is looked at meanwhile.
    /// </summary>
    /// <remarks>
    /// A tools-provider failure is treated like a model failure: SendAsync returns false and the
    /// user message stays in the conversation (no assistant message is added).
    /// </remarks>
    public async Task<bool> SendAsync(GameSystem game, string userMessage, bool allowWebSearch, CancellationToken ct)
    {
        var system = systems.For(game);
        var conversation = Conversation(game);
        var userId = UserId();
        if (!rateLimiter.TryAcquire(userId))
        {
            const string limited = "You're sending messages too quickly. Please wait a moment.";
            conversation.AddUnsaved(ChatRole.User, userMessage);
            conversation.AddUnsaved(ChatRole.Assistant, limited);
            return true;
        }

        if (conversation.Loading is { IsCompleted: false } loading) await loading;
        await AwaitNotesAsync(conversation, system, ct);

        conversation.Messages.Add(new ChatMessage(ChatRole.User, userMessage));
        await PersistAsync(game, "user", userMessage);
        // One trace per question; a turn without a known user is grouped under user "unknown".
        using var turnSpan = DndMcpAICsharpFun.Infrastructure.Telemetry.TurnTracing.StartTurn(
            "chat turn", userMessage, DndMcpAICsharpFun.Infrastructure.Telemetry.TurnTracing.Chat(userId, Now()),
            IncludeTraceText && system.TextMayBeTraced);
        var traceId = turnSpan?.TraceId.ToHexString();
        try
        {
            var state = conversation.Notes;
            var turn = await RunTurnAsync(
                game, conversation.Messages, userId, allowWebSearch, ct,
                notes: state?.Text,
                coveredMessages: conversation.IndexAfter((state?.CoveredMessages ?? 0) - conversation.NotLoadedMessages));
            var reply = turn.Text;
            var assistant = new ChatMessage(ChatRole.Assistant, reply);
            if (turn.Sources is { Count: > 0 } sources)
                (assistant.AdditionalProperties ??= [])[ChatSources.SourcesKey] = sources;
            if (turn.Cards is { Count: > 0 } cards)
                (assistant.AdditionalProperties ??= [])[ChatCards.CardsKey] = cards;
            if (traceId is not null)
                (assistant.AdditionalProperties ??= [])[ChatTraceLink.Key] = traceId;
            conversation.Messages.Add(assistant);
            await PersistAsync(game, "assistant", reply, turn.Sources, turn.Cards, traceId);
            if (userId is { } id)
                StartNotesIfDue(conversation, system, id);
            return true;
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            turnSpan?.SetStatus(ActivityStatusCode.Error);
            logger?.LogWarning(Loggable(system, ex), "A chat turn failed ({ExceptionType})", ex.GetType().Name);
            // Failure (including a model timeout, which is not the caller leaving) is surfaced to the
            // caller (UI banner); no assistant bubble is injected.
            return false;
        }
    }

    /// <summary>A provider's or a tool's error can quote what was said: where that may not be kept, only its type is logged.</summary>
    private static Exception? Loggable(IChatSystem system, Exception ex) => system.TextMayBeTraced ? ex : null;

    /// <summary>
    /// Runs one model turn over <paramref name="conversation"/> using the production persona and the game's tools,
    /// and returns the reply plus the offered tools and tool-call trace.
    /// Performs no persistence, history mutation or rate limiting; throws on model failure.
    /// </summary>
    public async Task<ChatTurnResult> RunTurnAsync(
        GameSystem game, IReadOnlyList<ChatMessage> conversation, long? userId, bool allowWebSearch, CancellationToken ct,
        string? notes = null, int coveredMessages = 0)
    {
        var system = systems.For(game);
        var askStopwatch = Stopwatch.StartNew();
        var plan = await system.PrepareAsync(conversation, userId, allowWebSearch, ct);
        if (plan.Reply is { } reply)
        {
            askStopwatch.Stop();
            return new ChatTurnResult(reply, [], [], askStopwatch.ElapsedMilliseconds, plan.AskedBooks);
        }

        var effective = plan.Conversation;
        var toolList = plan.Tools;

        // Per-request message list: [System(persona), System(notes)?, ...the game's notes, ...uncovered conversation window]. Not persisted.
        var messages = new List<ChatMessage>
        {
            new(ChatRole.System, personaProvider.GetPersonaText(game)),
        };
        if (!string.IsNullOrWhiteSpace(notes))
            messages.Add(new ChatMessage(
                ChatRole.System,
                "Notes on this conversation so far (from earlier messages the player sent):\n" + notes));
        messages.AddRange(plan.Notes.Select(note => new ChatMessage(ChatRole.System, note)));
        // think-on reasoning cost grows with prompt size, so only the most recent window
        // is sent to the model; full history is still loaded/displayed/persisted.
        messages.AddRange(effective
            .Skip(Math.Clamp(coveredMessages, 0, Math.Max(0, effective.Count - 1)))
            .TakeLast(MaxModelHistoryMessages));

        var lastUser = effective.LastOrDefault(m => m.Role == ChatRole.User)?.Text ?? string.Empty;
        var offeredTools = plan.Offered;

        // LatencyMs covers the model call only; it excludes the query router and the tool build.
        var sw = Stopwatch.StartNew();
        var added = new List<ChatMessage>(); // the backstop's own lookup, filled by NamedEntityBackstopChatClient
        Task<ChatResponse> AskAsync(IReadOnlyList<ChatMessage> request) =>
            AskModelAsync(system.Client, request, offeredTools, added, plan.Properties, ct);

        ChatResponse response;
        try
        {
            response = await AskAsync(messages);
        }
        catch (HttpRequestException ex) when (ex.StatusCode == System.Net.HttpStatusCode.InternalServerError
                                              && offeredTools.Count < toolList.Count)
        {
            // Ollama's ministral parser fails a call to a tool the router hid with a 500 ("tool 'x' not found";
            // "which ability scores do I need to multiclass into monk" routed to the character tools): ask again
            // with every tool.
            logger?.LogWarning(Loggable(system, ex),
                "Ollama refused the reply with {Offered}/{Total} tools offered (a call to a hidden tool); asking again with all of them.",
                offeredTools.Count, toolList.Count);
            offeredTools = toolList;
            added.Clear();
            response = await AskAsync(messages);
        }
        IReadOnlyList<ChatMessage> lookups = [];
        if (!CalledATool(response) && ThoughtToolCalls.Find(response) is { Count: > 0 } thoughtCalls)
        {
            // qwen3 wrote its tool call inside its thinking, where Ollama drops it: run it and ask again.
            lookups = await RunCallsAsync(system, thoughtCalls, plan.Callable, ct);
            if (lookups.Count > 0)
            {
                logger?.LogInformation("Ran {Count} tool calls written in the model's thinking; asking again.", lookups.Count / 2);
                response = await AskAsync([.. messages, .. lookups]);
            }
        }
        if (string.IsNullOrWhiteSpace(response.Text))
        {
            // The model called a tool the router had hidden (Ollama drops such a call) or stopped after
            // thinking: ask once more with every tool.
            logger?.LogWarning(
                "Empty chat reply with {Offered}/{Total} tools offered; asking again with all of them.",
                offeredTools.Count, toolList.Count);
            offeredTools = toolList;
            response = await AskAsync([.. messages, .. lookups]);
        }

        if (lookups.Count == 0 && !CalledATool(response) && IsQuestion(lastUser))
        {
            // qwen3 often answers a rules question from memory, whatever the persona says, and Ollama cannot force a
            // tool call: the app looks it up itself.
            lookups = await RunCallsAsync(system, plan.Lookups(LookupQuery(effective)), plan.Callable, ct);
            if (lookups.Count > 0)
            {
                logger?.LogInformation("Question answered without a tool call; asking again with {Count} lookups.", lookups.Count / 2);
                response = await AskAsync([.. messages, .. lookups]);
            }
        }
        sw.Stop();

        var text = string.IsNullOrWhiteSpace(response.Text) ? EmptyReplyText : response.Text;
        var toolCalls = ChatTurnTraceBuilder.Build(response, [.. lookups, .. added]);
        var (sources, cards) = plan.Cite(text, toolCalls);
        return new ChatTurnResult(
            text,
            offeredTools.Select(t => t.Name).ToList(),
            toolCalls,
            sw.ElapsedMilliseconds,
            Sources: sources,
            Cards: cards);
    }

    /// <summary>
    /// Runs one chat tool (MCP or in-process) as the model would call it and returns its trace with the
    /// full result; null when the chat offers no tool of that name. Used to replay saved eval turns.
    /// </summary>
    public async Task<ToolCallTrace?> RunToolAsync(
        GameSystem game, string name, IReadOnlyDictionary<string, object?> arguments, long? userId, CancellationToken ct,
        DndVersion edition = DndVersion.Edition2014)
    {
        var tools = await systems.For(game).ReplayToolsAsync(userId, edition, ct);
        if (tools.OfType<AIFunction>().FirstOrDefault(t => t.Name == name) is not { } tool) return null;

        var args = new Dictionary<string, object?>(arguments);
        var result = await tool.InvokeAsync(new AIFunctionArguments(args), ct);
        const string callId = "eval-tool";
        ChatMessage[] pair =
        [
            new(ChatRole.Assistant, [new FunctionCallContent(callId, name, args)]),
            new(ChatRole.Tool, [new FunctionResultContent(callId, result)]),
        ];
        return ChatTurnTraceBuilder.Build(new ChatResponse([]), pair)[0] with { ByApp = false };
    }

    /// <summary>Shown instead of an empty bubble when the model answers nothing twice.</summary>
    internal const string EmptyReplyText = "I couldn't put an answer together for that. Please try asking it another way.";

    // qwen3 think ON (default): reasoning is required for multi-rule questions to come out correct.
    // Bench (model-eval-harness): tool selection/binding is a 36/36 tie between think-on and think-off,
    // so there is no accuracy cost to leaving it on. qwen3 reasons by default when no
    // RawRepresentationFactory overrides the outgoing request's `think` field; OllamaSharp surfaces the
    // model's reasoning in a separate field, so response.Text stays answer-only.
    private static Task<ChatResponse> AskModelAsync(
        IChatClient client, IReadOnlyList<ChatMessage> messages, IReadOnlyList<AITool> offered, List<ChatMessage> added,
        IReadOnlyDictionary<string, object?> properties, CancellationToken ct)
    {
        var additional = new AdditionalPropertiesDictionary { [NamedEntityBackstopChatClient.AddedKey] = added };
        foreach (var (key, value) in properties)
            additional[key] = value;
        return client.GetResponseAsync(
            messages, new ChatOptions { Tools = [.. offered], AdditionalProperties = additional }, ct);
    }

    private static bool CalledATool(ChatResponse response) =>
        response.Messages.SelectMany(m => m.Contents).Any(c => c is FunctionCallContent);

    private static readonly string[] AskingWords =
    [
        "what", "which", "who", "whose", "when", "where", "why", "how", "can", "could", "do", "does", "did", "is", "are",
        "will", "would", "should", "may", "must", "tell", "explain", "describe", "compare", "list", "give", "name", "show",
    ];

    private static bool IsQuestion(string message)
    {
        if (message.Contains('?', StringComparison.Ordinal)) return true;
        var words = message.Split((char[]?)null, 3, StringSplitOptions.RemoveEmptyEntries);
        return words.Length > 1 && AskingWords.Contains(words[0], StringComparer.OrdinalIgnoreCase);
    }

    private const int FollowUpWords = 6;

    /// <summary>The user's message; a short follow-up ("and at 5th level?") is searched with the message before it.</summary>
    private static string LookupQuery(IReadOnlyList<ChatMessage> conversation)
    {
        var asked = conversation.Where(m => m.Role == ChatRole.User).Select(m => m.Text).TakeLast(2).ToList();
        var last = asked[^1];
        return asked.Count > 1 && last.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Length < FollowUpWords
            ? $"{asked[0]} {last}"
            : last;
    }

    /// <summary>
    /// Runs each call whose tool is offered and returns the call/result message pairs, as if the model had made them;
    /// a failing call is skipped.
    /// </summary>
    private async Task<IReadOnlyList<ChatMessage>> RunCallsAsync(
        IChatSystem system, IEnumerable<(string Name, Dictionary<string, object?> Arguments)> calls,
        IReadOnlyList<AITool> tools, CancellationToken ct)
    {
        var messages = new List<ChatMessage>();
        var index = 0;
        foreach (var (name, arguments) in calls)
        {
            if (tools.OfType<AIFunction>().FirstOrDefault(t => t.Name == name) is not { } tool) continue;
            try
            {
                var result = await tool.InvokeAsync(new AIFunctionArguments(arguments), ct);
                var callId = $"app-{name}-{index++}";
                messages.Add(new ChatMessage(ChatRole.Assistant, [new FunctionCallContent(callId, name, arguments)]));
                messages.Add(new ChatMessage(ChatRole.Tool, [new FunctionResultContent(callId, result)]));
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger?.LogWarning(Loggable(system, ex), "Lookup {Tool} failed ({ExceptionType}).", name, ex.GetType().Name);
            }
        }
        return messages;
    }

    /// <summary>
    /// Clears a game's conversation in memory and permanently deletes the signed-in user's
    /// persisted chat turns and conversation notes of it, so it does not replay on reload.
    /// </summary>
    public async Task ClearAsync(GameSystem game)
    {
        // A look-only view cannot delete: refuse before anything on screen or in memory changes.
        if (session.IsReadOnly) throw new LookOnlyException();
        var conversation = Conversation(game);
        conversation.Messages.Clear();
        // Reset the notes and delete under the notes lock: a write for the old conversation either
        // finished saving before this runs (and is deleted) or sees the new generation and is discarded.
        // The lock is only held for a write's short check/publish/save, never during its model call.
        await conversation.NotesLock.WaitAsync();
        try
        {
            conversation.NotesGeneration++;
            conversation.Notes = null;
            conversation.NotLoadedMessages = 0;
            conversation.NotLoadedUserPrompts = 0;
            conversation.NotesTask = null;
            if (UserId() is { } userId)
                await chatRepository.DeleteConversationAsync(userId, game);
        }
        finally
        {
            conversation.NotesLock.Release();
        }
    }

    private async Task PersistAsync(
        GameSystem game, string role, string content, IReadOnlyList<ChatSource>? sources = null,
        IReadOnlyList<string>? cards = null, string? traceId = null)
    {
        // A look-only view (an admin viewing as this user) answers but leaves no trace in the user's chat.
        if (session.IsReadOnly) return;
        try
        {
            if (UserId() is not { } userId) return;
            await chatRepository.AddAsync(new ChatTurn
            {
                UserId = userId,
                GameSystem = game,
                Role = role,
                Content = content,
                Sources = sources is { Count: > 0 } ? sources.ToList() : null,
                Cards = cards is { Count: > 0 } ? cards.ToList() : null,
                TraceId = traceId,
            });
        }
        catch (Exception ex)
        {
            // Persistence of chat history must never break the chat response, but a lost message has to show somewhere.
            logger?.LogWarning(ex, "A chat message ({Role}) could not be saved: it is missing from the user's history", role);
        }
    }

    /// <summary>Waits (bounded) for a running notes write so the turn sees fresh notes; never fails the turn.</summary>
    private async Task AwaitNotesAsync(ChatConversation conversation, IChatSystem system, CancellationToken ct)
    {
        if (conversation.NotesTask is not { } task) return;
        try
        {
            await task.WaitAsync(NotesWaitBound, ct);
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            throw;
        }
        catch (TimeoutException)
        {
            logger?.LogWarning("Conversation notes were not ready in {Bound}; continuing without them.", NotesWaitBound);
        }
        catch (Exception ex)
        {
            logger?.LogWarning(Loggable(system, ex),
                "Conversation notes failed ({ExceptionType}); continuing without them.", ex.GetType().Name);
        }
        conversation.NotesTask = null;
    }

    /// <summary>
    /// Every <see cref="NotesEvery"/> user prompts of a conversation, starts (without awaiting) one background write
    /// that folds the turns before the last <see cref="NotesKeepExchanges"/> exchanges into its notes.
    /// </summary>
    private void StartNotesIfDue(ChatConversation conversation, IChatSystem system, long userId)
    {
        try
        {
            if (notesWriter is null || session.IsReadOnly) return;
            var history = conversation.Messages;
            if ((conversation.NotLoadedUserPrompts + history.Count(m => m.Role == ChatRole.User)) % NotesEvery != 0) return;

            var state = conversation.Notes;
            var start = conversation.IndexAfter((state?.CoveredMessages ?? 0) - conversation.NotLoadedMessages);
            var end = history.Count - 2 * NotesKeepExchanges;
            if (end <= start) return;

            var slice = history.Skip(start).Take(end - start).ToList();
            var previous = state?.Text;
            var generation = conversation.NotesGeneration;
            var started = ++conversation.NotesStarts;
            var covered = conversation.NotLoadedMessages + history.Take(end).Count(ChatConversation.IsSaved);
            var bound = NotesWaitBound;
            var grouping = DndMcpAICsharpFun.Infrastructure.Telemetry.TurnTracing.Chat(userId, Now());
            // Own trace: StartTurn sets the question's span aside and starts a new root. The execution context still
            // flows, so the database session (and its read-only flag) reaches the save.
            conversation.NotesTask = Task.Run(async () =>
            {
                using var notesSpan = DndMcpAICsharpFun.Infrastructure.Telemetry.TurnTracing.StartTurn(
                    "conversation notes", "", grouping, includeText: false);
                try
                {
                    await WriteNotesAsync();
                }
                catch (Exception ex)
                {
                    notesSpan?.SetStatus(ActivityStatusCode.Error);
                    logger?.LogWarning(Loggable(system, ex),
                        "Writing conversation notes failed ({ExceptionType}).", ex.GetType().Name);
                }
            });

            async Task WriteNotesAsync()
            {
                using var cts = new CancellationTokenSource(bound);
                var written = await notesWriter.WriteAsync(system, previous, slice, cts.Token);
                if (string.IsNullOrWhiteSpace(written)) return;
                // Check, publish and save as one step with respect to ClearAsync, so a Clear cannot
                // slip in between and have its reset or delete undone by this write.
                await conversation.NotesLock.WaitAsync();
                try
                {
                    if (generation != conversation.NotesGeneration || started != conversation.NotesStarts) return;
                    conversation.Notes = new NotesState(written, covered);
                    try
                    {
                        await chatRepository.SaveNotesAsync(userId, conversation.Game, written, covered);
                    }
                    catch (Exception ex)
                    {
                        logger?.LogWarning(ex, "Saving conversation notes failed; keeping them in memory.");
                    }
                }
                finally
                {
                    conversation.NotesLock.Release();
                }
            }
        }
        catch (Exception ex)
        {
            logger?.LogWarning(ex, "Could not start conversation notes.");
        }
    }
}