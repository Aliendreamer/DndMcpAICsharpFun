using System.Diagnostics;
using System.Security.Claims;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.CharacterAdvice;
using DndMcpAICsharpFun.Features.Chat.Tools;
using DndMcpAICsharpFun.Features.Crafting;
using DndMcpAICsharpFun.Features.Downtime;
using DndMcpAICsharpFun.Features.Encounters;
using DndMcpAICsharpFun.Features.Resolution;
using DndMcpAICsharpFun.Features.Retrieval;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

using Microsoft.Extensions.AI;

using Polly.Timeout;

namespace DndMcpAICsharpFun.Features.Chat;

public sealed class DndChatService(
    IChatClient chatClient,
    IMcpToolsProvider toolsProvider,
    ChatRepository chatRepository,
    IHttpContextAccessor httpContextAccessor,
    ChatRateLimiter rateLimiter,
    PersonaProvider personaProvider,
    CompanionToolset companionToolset,
    Routing.QueryRouter queryRouter,
    DbSessionContext session,
    ILogger<DndChatService>? logger = null,
    ConversationNotesWriter? notesWriter = null,
    IBookVersions? bookVersions = null,
    IConfiguration? configuration = null,
    TimeProvider? clock = null)
{
    // think-on reasoning cost grows with prompt size, so only the most recent window of
    // History is sent to the model; the full conversation is still loaded/displayed/persisted.
    // Only the trace's session day comes from it; a service built without a clock (tests) groups under the epoch day.
    private DateTimeOffset Now() => clock?.GetUtcNow() ?? DateTimeOffset.UnixEpoch;

    private const int MaxModelHistoryMessages = 12;

    // Conversation notes: every NotesEvery user prompts, one background call folds the turns older
    // than the last NotesKeepExchanges exchanges into the notes; the model then sees persona, notes
    // and only the turns the notes do not cover.
    private const int NotesEvery = 5;
    private const int NotesKeepExchanges = 2;

    // The notes text and how many persisted messages it covers change together, so they live in one
    // immutable value: a single reference write publishes both.
    private sealed record NotesState(string Text, int CoveredMessages);

    private NotesState? _notesState;
    // Persisted turns older than the load cap that History does not hold (set by LoadHistoryAsync).
    private int _notLoadedMessages;
    private int _notLoadedUserPrompts;
    // Bumped by Clear so a notes write started earlier is discarded; _notesStarts makes only the most
    // recently started write eligible, so an older one finishing late cannot overwrite newer notes.
    private int _notesGeneration;
    private int _notesStarts;
    private Task? _notesTask;
    private readonly SemaphoreSlim _notesLock = new(1, 1);

    // Question text goes in the trace name only with the same switch that records prompt text.
    private bool IncludeTraceText =>
        configuration?.GetSection("OpenTelemetry").GetValue<bool>("AiSensitiveData") ?? false;

    /// <summary>The current conversation notes, or null when none are written yet.</summary>
    internal string? Notes => _notesState?.Text;

    /// <summary>The running (or last started) notes write, for tests to await.</summary>
    internal Task? NotesTask => _notesTask;

    /// <summary>The longest a turn waits for a running notes write before it goes on without it.</summary>
    internal TimeSpan NotesWaitBound { get; init; } = TimeSpan.FromSeconds(30);

    public List<ChatMessage> History { get; } = [];

    private const string Greeting = "Hello, adventurer! Ask me anything about D&D rules, spells, monsters, and lore.";

    /// <summary>Opens an empty conversation on screen; the greeting is never saved.</summary>
    public void AddGreeting() => AddUnsaved(ChatRole.Assistant, Greeting);

    // Shown on screen only, so it must not count towards the persisted messages the notes cover.
    private const string UnsavedKey = "unsaved";

    private void AddUnsaved(ChatRole role, string text) =>
        History.Add(new ChatMessage(role, text)
        {
            AdditionalProperties = new AdditionalPropertiesDictionary { [UnsavedKey] = true },
        });

    private static bool IsSaved(ChatMessage message) =>
        message.AdditionalProperties?.ContainsKey(UnsavedKey) != true;

    /// <summary>The History index where the messages after the first <paramref name="saved"/> persisted ones start.</summary>
    private int IndexAfter(int saved)
    {
        if (saved <= 0) return 0;
        var seen = 0;
        for (var i = 0; i < History.Count; i++)
            if (IsSaved(History[i]) && seen++ == saved) return i;
        return History.Count;
    }

    /// <summary>
    /// Populate <see cref="History"/> from the signed-in user's persisted chat turns,
    /// so the conversation is replayed when the page is (re)opened. No-op if already loaded
    /// or if there is no authenticated user. Caps replay to the most recent turns to bound
    /// the LLM context window.
    /// </summary>
    public async Task LoadHistoryAsync(int maxTurns = 40)
    {
        if (History.Count > 0) return;
        var idClaim = httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!long.TryParse(idClaim, out var userId)) return;

        var recent = await chatRepository.GetRecentHistoryAsync(userId, GameSystem.Dnd, maxTurns);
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
            History.Add(message);
        }

        // Turns older than the cap are in the notes' coverage count but not in History.
        _notLoadedMessages = recent.Older;
        _notLoadedUserPrompts = recent.OlderUserTurns;

        try
        {
            var saved = await chatRepository.GetNotesAsync(userId, GameSystem.Dnd);
            _notesState = saved is null || string.IsNullOrWhiteSpace(saved.Notes)
                ? null
                : new NotesState(saved.Notes, saved.CoveredMessages);
        }
        catch (Exception ex)
        {
            logger?.LogWarning(ex, "Loading conversation notes failed; continuing without them.");
            _notesState = null;
        }
    }

    /// <remarks>
    /// A tools-provider failure is treated like a model failure: SendAsync returns false and the
    /// user message stays in <see cref="History"/> (no assistant message is added).
    /// </remarks>
    public async Task<bool> SendAsync(string userMessage, bool allowWebSearch, CancellationToken ct)
    {
        var idClaim = httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        long? userId = long.TryParse(idClaim, out var parsedId) ? parsedId : null;
        if (!rateLimiter.TryAcquire(userId))
        {
            const string limited = "You're sending messages too quickly. Please wait a moment.";
            AddUnsaved(ChatRole.User, userMessage);
            AddUnsaved(ChatRole.Assistant, limited);
            return true;
        }

        await AwaitNotesAsync(ct);

        History.Add(new ChatMessage(ChatRole.User, userMessage));
        await PersistAsync("user", userMessage);
        // One trace per question; a turn without a known user is grouped under user "unknown".
        using var turnSpan = DndMcpAICsharpFun.Infrastructure.Telemetry.TurnTracing.StartTurn(
            "chat turn", userMessage, DndMcpAICsharpFun.Infrastructure.Telemetry.TurnTracing.Chat(userId, Now()),
            IncludeTraceText);
        var traceId = turnSpan?.TraceId.ToHexString();
        try
        {
            var state = _notesState;
            var turn = await RunTurnAsync(
                History, userId, allowWebSearch, ct,
                notes: state?.Text, coveredMessages: IndexAfter((state?.CoveredMessages ?? 0) - _notLoadedMessages));
            var reply = turn.Text;
            var assistant = new ChatMessage(ChatRole.Assistant, reply);
            if (turn.Sources is { Count: > 0 } sources)
                (assistant.AdditionalProperties ??= [])[ChatSources.SourcesKey] = sources;
            if (turn.Cards is { Count: > 0 } cards)
                (assistant.AdditionalProperties ??= [])[ChatCards.CardsKey] = cards;
            if (traceId is not null)
                (assistant.AdditionalProperties ??= [])[ChatTraceLink.Key] = traceId;
            History.Add(assistant);
            await PersistAsync("assistant", reply, turn.Sources, turn.Cards, traceId);
            if (userId is { } id)
                StartNotesIfDue(id);
            return true;
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            turnSpan?.SetStatus(ActivityStatusCode.Error);
            logger?.LogWarning(ex, "A chat turn failed");
            // Failure (including a model timeout, which is not the caller leaving) is surfaced to the
            // caller (UI banner); no assistant bubble is injected.
            return false;
        }
    }

    /// <summary>
    /// Runs one model turn over <paramref name="conversation"/> using the production persona, tool
    /// surface and query router, and returns the reply plus the offered tools and tool-call trace.
    /// Performs no persistence, history mutation or rate limiting; throws on model failure.
    /// </summary>
    public async Task<ChatTurnResult> RunTurnAsync(
        IReadOnlyList<ChatMessage> conversation, long? userId, bool allowWebSearch, CancellationToken ct,
        string? notes = null, int coveredMessages = 0)
    {
        var askStopwatch = Stopwatch.StartNew();
        var effective = BookChoice.WithQuestionRestored(conversation);
        var edition = ChatEdition.Resolve(effective);
        if (await AskWhichBookAsync(conversation, edition, ct) is { } asked)
        {
            askStopwatch.Stop();
            return new ChatTurnResult(asked.Question, [], [], askStopwatch.ElapsedMilliseconds, asked.Books);
        }

        // The model path is pinned per request by EditionPinningChatClient; the app's own lookups below invoke tools directly.
        var toolList = await BuildToolsAsync(userId, allowWebSearch, edition, ct);
        var pinnedTools = EditionPinnedTools.Pin(toolList, edition);

        // Per-request message list: [System(persona), System(notes)?, ...uncovered conversation window]. Not persisted.
        var messages = new List<ChatMessage>
        {
            new(ChatRole.System, personaProvider.GetPersonaText()),
        };
        if (!string.IsNullOrWhiteSpace(notes))
            messages.Add(new ChatMessage(
                ChatRole.System,
                "Notes on this conversation so far (from earlier messages the player sent):\n" + notes));
        if (BookChoice.ChoiceNote(conversation) is { } choiceNote)
            messages.Add(new ChatMessage(ChatRole.System, choiceNote));
        // After a book pick the last message is the question it answered plus the chosen title (model pipeline only).
        messages.Add(new ChatMessage(ChatRole.System, ChatEdition.Note(edition)));
        // think-on reasoning cost grows with prompt size, so only the most recent window
        // is sent to the model; full history is still loaded/displayed/persisted.
        messages.AddRange(effective
            .Skip(Math.Clamp(coveredMessages, 0, Math.Max(0, effective.Count - 1)))
            .TakeLast(MaxModelHistoryMessages));

        var lastUser = effective.LastOrDefault(m => m.Role == ChatRole.User)?.Text ?? string.Empty;

        // chat-query-router: narrow the offered tools to the query's tool group (safe full-set
        // fallback on low confidence), so the model chooses over a smaller, on-topic surface.
        var offeredTools = await queryRouter.RouteAsync(lastUser, toolList, ct);

        // LatencyMs covers the model call only; it excludes the query router and the tool build above.
        var sw = Stopwatch.StartNew();
        var added = new List<ChatMessage>(); // the backstop's own lookup, filled by NamedEntityBackstopChatClient
        ChatResponse response;
        try
        {
            response = await AskModelAsync(messages, offeredTools, added, edition, ct);
        }
        catch (HttpRequestException ex) when (ex.StatusCode == System.Net.HttpStatusCode.InternalServerError
                                              && offeredTools.Count < toolList.Count)
        {
            // Ollama's ministral parser fails a call to a tool the router hid with a 500 ("tool 'x' not found";
            // "which ability scores do I need to multiclass into monk" routed to the character tools): ask again
            // with every tool.
            logger?.LogWarning(ex,
                "Ollama refused the reply with {Offered}/{Total} tools offered (a call to a hidden tool); asking again with all of them.",
                offeredTools.Count, toolList.Count);
            offeredTools = toolList;
            added.Clear();
            response = await AskModelAsync(messages, offeredTools, added, edition, ct);
        }
        IReadOnlyList<ChatMessage> lookups = [];
        if (!CalledATool(response) && ThoughtToolCalls.Find(response) is { Count: > 0 } thoughtCalls)
        {
            // qwen3 wrote its tool call inside its thinking, where Ollama drops it: run it and ask again.
            lookups = await RunCallsAsync(thoughtCalls, pinnedTools, ct);
            if (lookups.Count > 0)
            {
                logger?.LogInformation("Ran {Count} tool calls written in the model's thinking; asking again.", lookups.Count / 2);
                response = await AskModelAsync([.. messages, .. lookups], offeredTools, added, edition, ct);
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
            response = await AskModelAsync([.. messages, .. lookups], offeredTools, added, edition, ct);
        }

        if (lookups.Count == 0 && !CalledATool(response) && IsQuestion(lastUser))
        {
            lookups = await LookUpAsync(LookupQuery(effective), pinnedTools, ct);
            if (lookups.Count > 0)
            {
                logger?.LogInformation("Question answered without a tool call; asking again with {Count} lookups.", lookups.Count / 2);
                response = await AskModelAsync([.. messages, .. lookups], offeredTools, added, edition, ct);
            }
        }
        sw.Stop();

        var text = string.IsNullOrWhiteSpace(response.Text) ? EmptyReplyText : response.Text;
        var toolCalls = ChatTurnTraceBuilder.Build(response, [.. lookups, .. added]);
        return new ChatTurnResult(
            text,
            offeredTools.Select(t => t.Name).ToList(),
            toolCalls,
            sw.ElapsedMilliseconds,
            Sources: ChatSources.Pick(text, toolCalls),
            Cards: ChatCards.Pick(text, toolCalls, edition));
    }

    /// <summary>
    /// The app's own "which book?" question when the last user message names a thing that exists in several
    /// books with differing text and no book has been named or just asked about; otherwise null. A failed
    /// lookup is logged and treated as nothing to ask.
    /// </summary>
    private async Task<(string Question, IReadOnlyList<AskedBook> Books)?> AskWhichBookAsync(
        IReadOnlyList<ChatMessage> conversation, DndVersion edition, CancellationToken ct)
    {
        if (bookVersions is null || conversation.Count == 0 || conversation[^1].Role != ChatRole.User)
            return null;
        if (conversation.Count >= 2 && BookChoice.IsQuestion(conversation[^2].Text))
            return null;

        try
        {
            var versions = await bookVersions.FindAsync(conversation[^1].Text ?? string.Empty, ct);
            if (versions.Count == 0)
                return null;
            // Another edition's copy is not a choice: the chat's edition already decides between PHB and XPHB.
            versions = [.. versions.Where(v => BookCatalog.EditionOf(v.SourceBook) is not { } e || e == edition)];
            if (versions.Count == 0)
                return null;
            var books = BookChoice.Books(versions);
            if (books.Count < 2)
                return null;

            var named = books.Select(b => b.Key).ToHashSet();
            var mentioned = conversation
                .Where(m => m.Role == ChatRole.User)
                .SelectMany(m => BookMentions.Find(m.Text ?? string.Empty));
            if (mentioned.Any(b => named.Contains(b.Key)))
                return null;

            return (BookChoice.Question(versions[0].Name, books), books);
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            logger?.LogWarning(ex, "Looking up the named thing's book versions failed; answering without asking.");
            return null;
        }
    }

    /// <summary>Shown instead of an empty bubble when the model answers nothing twice.</summary>
    /// <summary>
    /// Runs one chat tool (MCP or in-process) as the model would call it and returns its trace with the
    /// full result; null when the chat offers no tool of that name. Used to replay saved eval turns.
    /// </summary>
    public async Task<ToolCallTrace?> RunToolAsync(
        string name, IReadOnlyDictionary<string, object?> arguments, long? userId, CancellationToken ct,
        DndVersion edition = DndVersion.Edition2014)
    {
        var tools = EditionPinnedTools.Pin(await BuildToolsAsync(userId, allowWebSearch: false, edition, ct), edition);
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

    internal const string EmptyReplyText = "I couldn't put an answer together for that. Please try asking it another way.";

    // qwen3 think ON (default): reasoning is required for multi-rule questions to come out correct.
    // Bench (model-eval-harness): tool selection/binding is a 36/36 tie between think-on and think-off,
    // so there is no accuracy cost to leaving it on. qwen3 reasons by default when no
    // RawRepresentationFactory overrides the outgoing request's `think` field; OllamaSharp surfaces the
    // model's reasoning in a separate field, so response.Text stays answer-only.
    private Task<ChatResponse> AskModelAsync(
        IReadOnlyList<ChatMessage> messages, IReadOnlyList<AITool> offered, List<ChatMessage> added, DndVersion edition,
        CancellationToken ct) =>
        chatClient.GetResponseAsync(
            messages,
            new ChatOptions
            {
                Tools = [.. offered],
                AdditionalProperties = new AdditionalPropertiesDictionary
                {
                    [NamedEntityBackstopChatClient.AddedKey] = added,
                    [NamedEntityBackstopChatClient.EditionKey] = edition,
                },
            },
            ct);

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
    /// Searches the books for the model: qwen3 often answers a rules question from memory, whatever the persona says,
    /// and Ollama cannot force a tool call. Returns each lookup as the call and its result, as if the model had made it;
    /// a failed lookup is left out.
    /// </summary>
    private Task<IReadOnlyList<ChatMessage>> LookUpAsync(
        string question, IReadOnlyList<AITool> tools, CancellationToken ct) =>
        RunCallsAsync(
            [("search_entities", new Dictionary<string, object?> { ["query"] = question }),
             (RulesTool.Name, new Dictionary<string, object?> { ["question"] = question })],
            tools, ct);

    /// <summary>Runs each call whose tool is offered and returns the call/result message pairs; a failing call is skipped.</summary>
    private async Task<IReadOnlyList<ChatMessage>> RunCallsAsync(
        IEnumerable<(string Name, Dictionary<string, object?> Arguments)> calls, IReadOnlyList<AITool> tools, CancellationToken ct)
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
                logger?.LogWarning(ex, "Lookup {Tool} failed.", name);
            }
        }
        return messages;
    }

    private async Task<List<AITool>> BuildToolsAsync(
        long? userId, bool allowWebSearch, DndVersion edition, CancellationToken ct) =>
        await companionToolset.BuildAsync(await toolsProvider.GetToolsAsync(ct), userId, allowWebSearch, edition, ct);

    /// <summary>
    /// Clears the in-memory conversation and permanently deletes the signed-in user's
    /// persisted chat turns and conversation notes so the conversation does not replay on reload.
    /// </summary>
    public async Task ClearAsync()
    {
        // A look-only view cannot delete: refuse before anything on screen or in memory changes.
        if (session.IsReadOnly) throw new LookOnlyException();
        History.Clear();
        // Reset the notes and delete under the notes lock: a write for the old conversation either
        // finished saving before this runs (and is deleted) or sees the new generation and is discarded.
        // The lock is only held for a write's short check/publish/save, never during its model call.
        await _notesLock.WaitAsync();
        try
        {
            _notesGeneration++;
            _notesState = null;
            _notLoadedMessages = 0;
            _notLoadedUserPrompts = 0;
            _notesTask = null;
            var idClaim = httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (long.TryParse(idClaim, out var userId))
                await chatRepository.DeleteConversationAsync(userId, GameSystem.Dnd);
        }
        finally
        {
            _notesLock.Release();
        }
    }

    private async Task PersistAsync(string role, string content, IReadOnlyList<ChatSource>? sources = null, IReadOnlyList<string>? cards = null, string? traceId = null)
    {
        // A look-only view (an admin viewing as this user) answers but leaves no trace in the user's chat.
        if (session.IsReadOnly) return;
        try
        {
            var idClaim = httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!long.TryParse(idClaim, out var userId)) return;
            await chatRepository.AddAsync(new ChatTurn
            {
                UserId = userId,
                GameSystem = GameSystem.Dnd,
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
    private async Task AwaitNotesAsync(CancellationToken ct)
    {
        if (_notesTask is not { } task) return;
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
            logger?.LogWarning(ex, "Conversation notes failed; continuing without them.");
        }
        _notesTask = null;
    }

    /// <summary>
    /// Every <see cref="NotesEvery"/> user prompts, starts (without awaiting) one background write that folds the
    /// turns before the last <see cref="NotesKeepExchanges"/> exchanges into the notes.
    /// </summary>
    private void StartNotesIfDue(long userId)
    {
        try
        {
            if (notesWriter is null || session.IsReadOnly) return;
            if ((_notLoadedUserPrompts + History.Count(m => m.Role == ChatRole.User)) % NotesEvery != 0) return;

            var state = _notesState;
            var start = IndexAfter((state?.CoveredMessages ?? 0) - _notLoadedMessages);
            var end = History.Count - 2 * NotesKeepExchanges;
            if (end <= start) return;

            var slice = History.Skip(start).Take(end - start).ToList();
            var previous = state?.Text;
            var generation = _notesGeneration;
            var started = ++_notesStarts;
            var covered = _notLoadedMessages + History.Take(end).Count(IsSaved);
            var bound = NotesWaitBound;
            var grouping = DndMcpAICsharpFun.Infrastructure.Telemetry.TurnTracing.Chat(userId, Now());
            // Own trace: StartTurn sets the question's span aside and starts a new root. The execution context still
            // flows, so the database session (and its read-only flag) reaches the save.
            _notesTask = Task.Run(async () =>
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
                    logger?.LogWarning(ex, "Writing conversation notes failed.");
                }
            });

            async Task WriteNotesAsync()
            {
                using var cts = new CancellationTokenSource(bound);
                var written = await notesWriter.WriteAsync(previous, slice, cts.Token);
                if (string.IsNullOrWhiteSpace(written)) return;
                // Check, publish and save as one step with respect to ClearAsync, so a Clear cannot
                // slip in between and have its reset or delete undone by this write.
                await _notesLock.WaitAsync();
                try
                {
                    if (generation != _notesGeneration || started != _notesStarts) return;
                    _notesState = new NotesState(written, covered);
                    try
                    {
                        await chatRepository.SaveNotesAsync(userId, GameSystem.Dnd, written, covered);
                    }
                    catch (Exception ex)
                    {
                        logger?.LogWarning(ex, "Saving conversation notes failed; keeping them in memory.");
                    }
                }
                finally
                {
                    _notesLock.Release();
                }
            }
        }
        catch (Exception ex)
        {
            logger?.LogWarning(ex, "Could not start conversation notes.");
        }
    }
}