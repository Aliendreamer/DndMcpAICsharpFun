using System.Diagnostics;
using System.Security.Claims;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.CharacterAdvice;
using DndMcpAICsharpFun.Features.Crafting;
using DndMcpAICsharpFun.Features.Downtime;
using DndMcpAICsharpFun.Features.Encounters;
using DndMcpAICsharpFun.Features.Resolution;
using DndMcpAICsharpFun.Features.Retrieval;

using Microsoft.Extensions.AI;

namespace DndMcpAICsharpFun.Features.Chat;

public sealed class DndChatService(
    IChatClient chatClient,
    IMcpToolsProvider toolsProvider,
    ChatRepository chatRepository,
    IHttpContextAccessor httpContextAccessor,
    ChatRateLimiter rateLimiter,
    PersonaProvider personaProvider,
    CharacterResolutionService resolutionService,
    EncounterDesignService encounterService,
    LevelUpAdviceService levelUpService,
    BuildRecommenderService buildRecommender,
    BuildCritiqueService critiqueService,
    DndMcpAICsharpFun.Features.Lore.SettingLoreService settingLoreService,
    DndMcpAICsharpFun.Features.Rules.RulesAdjudicationService rulesAdjudicationService,
    DowntimeService downtimeService,
    DndMcpAICsharpFun.Features.Npc.NpcGenerationService npcGenerationService,
    DndMcpAICsharpFun.Features.SessionPrep.SessionPrepService sessionPrepService,
    Routing.QueryRouter queryRouter,
    ILogger<DndChatService>? logger = null,
    ConversationNotesWriter? notesWriter = null,
    IBookVersions? bookVersions = null,
    DndMcpAICsharpFun.Features.Campaigns.CampaignRepository? campaignRepository = null)
{
    // think-on reasoning cost grows with prompt size, so only the most recent window of
    // History is sent to the model; the full conversation is still loaded/displayed/persisted.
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

    /// <summary>The current conversation notes, or null when none are written yet.</summary>
    internal string? Notes => _notesState?.Text;

    /// <summary>The running (or last started) notes write, for tests to await.</summary>
    internal Task? NotesTask => _notesTask;

    /// <summary>The longest a turn waits for a running notes write before it goes on without it.</summary>
    internal TimeSpan NotesWaitBound { get; init; } = TimeSpan.FromSeconds(30);

    public List<ChatMessage> History { get; } = [];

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

        var turns = await chatRepository.GetHistoryAsync(userId);
        var loaded = turns.TakeLast(maxTurns).ToList();
        foreach (var t in loaded)
        {
            var message = new ChatMessage(
                t.Role == "user" ? ChatRole.User : ChatRole.Assistant, t.Content);
            if (t.Sources is { Count: > 0 } sources)
                (message.AdditionalProperties ??= [])[ChatSources.SourcesKey] = sources;
            History.Add(message);
        }

        // Turns older than the cap are in the notes' coverage count but not in History.
        var notLoaded = turns.Count - loaded.Count;
        _notLoadedMessages = notLoaded;
        _notLoadedUserPrompts = turns.Take(notLoaded).Count(t => t.Role == "user");

        try
        {
            var saved = await chatRepository.GetNotesAsync(userId);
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
        var ip = httpContextAccessor.HttpContext?.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        if (!rateLimiter.TryAcquire(ip))
        {
            const string limited = "You're sending messages too quickly. Please wait a moment.";
            History.Add(new ChatMessage(ChatRole.User, userMessage));
            History.Add(new ChatMessage(ChatRole.Assistant, limited));
            return true;
        }

        var idClaim = httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        long? userId = long.TryParse(idClaim, out var parsedId) ? parsedId : null;

        await AwaitNotesAsync(ct);

        History.Add(new ChatMessage(ChatRole.User, userMessage));
        await PersistAsync("user", userMessage);
        try
        {
            var state = _notesState;
            var turn = await RunTurnAsync(
                History, userId, allowWebSearch, ct,
                notes: state?.Text, coveredMessages: (state?.CoveredMessages ?? 0) - _notLoadedMessages);
            var reply = turn.Text;
            var assistant = new ChatMessage(ChatRole.Assistant, reply);
            if (turn.Sources is { Count: > 0 } sources)
                (assistant.AdditionalProperties ??= [])[ChatSources.SourcesKey] = sources;
            History.Add(assistant);
            await PersistAsync("assistant", reply, turn.Sources);
            if (userId is { } id)
                StartNotesIfDue(id);
            return true;
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception)
        {
            // Failure is surfaced to the caller (UI banner); no assistant bubble is injected.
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

        var toolList = EditionPinnedTools.Pin(await BuildToolsAsync(userId, allowWebSearch, edition, ct), edition);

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
            lookups = await RunCallsAsync(thoughtCalls, toolList, ct);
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
            lookups = await LookUpAsync(LookupQuery(effective), toolList, ct);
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
            Sources: ChatSources.Pick(text, toolCalls));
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
             ("ask_rules", new Dictionary<string, object?> { ["question"] = question })],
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

    /// <summary>The edition a campaign tool works in: the caller's own campaign's, else the chat's.</summary>
    internal static async Task<DndVersion> ToolEditionAsync(
        DndMcpAICsharpFun.Features.Campaigns.CampaignRepository? campaigns, long userId, long? campaignId, DndVersion chatEdition)
    {
        if (campaigns is null || campaignId is not { } id) return chatEdition;
        return (await campaigns.GetByIdAsync(id, userId))?.Edition ?? chatEdition;
    }

    private async Task<List<AITool>> BuildToolsAsync(
        long? userId, bool allowWebSearch, DndVersion edition, CancellationToken ct)
    {
        var tools = await toolsProvider.GetToolsAsync(ct);
        // search_lore reads prose only; search_dnd covers prose and entities together, and the model
        // picks search_lore over it whenever both are offered.
        var activeTools = tools.Where(t => t is not AIFunction fn
            || (fn.Name != "search_lore" && (allowWebSearch || fn.Name != "search_web"))).ToList();

        // Character-scoped resolution and per-user encounter design are NOT exposed on the
        // shared-key MCP surface (SEC-08). They are added here as per-user in-process tools that
        // close over the signed-in user's id, so the ownership check in *ForUserAsync is always
        // applied. Unauthenticated callers get no tool.
        var toolList = activeTools.ToList();
        if (userId is { } uid)
        {
            toolList.Add(AIFunctionFactory.Create(
                (long heroSnapshotId, string feature, CancellationToken toolCt) =>
                    resolutionService.ResolveForUserAsync(heroSnapshotId, uid, feature, toolCt),
                name: "resolve_character_feature",
                description: "Compute a character-specific, cited rule fact for a hero snapshot the " +
                    "signed-in user owns. Supported features: \"breath weapon\", \"spell slots\" " +
                    "(multiclass-aware combined caster level; Warlock pact reported separately), " +
                    "\"spell save dc\" (one value per caster class), \"spell attack\" (spell attack " +
                    "bonus per caster class), \"class features\" (base-class features by level + " +
                    "proficiency bonus, per class), \"subclass spells\" (spells a spellcasting " +
                    "subclass grants, up to the character's level). Returns the value plus the rule " +
                    "components and their source provenance."));

            toolList.Add(AIFunctionFactory.Create(
                (long heroSnapshotId, string targetClass, CancellationToken toolCt) =>
                    resolutionService.ResolveMulticlassValidityForUserAsync(
                        heroSnapshotId, uid, targetClass, edition, toolCt),
                name: "multiclass_prerequisites",
                description: "Check whether the signed-in user's hero snapshot may multiclass into a " +
                    "given class (targetClass, e.g. \"Rogue\"). Returns allowed/not-allowed with the " +
                    "failed ability-score prerequisite and the reduced proficiency subset the class " +
                    "grants. Works for any combination, caster or not. With heroSnapshotId 0 (no saved hero) it " +
                    "gives the class's general ability-score prerequisite."));

            toolList.Add(AIFunctionFactory.Create(
                async (MonsterQuantity[] monsters, long? campaignId = null, int[]? partyLevels = null,
                    CancellationToken toolCt = default) =>
                    await encounterService.RateForUserAsync(
                        uid, campaignId, partyLevels, monsters,
                        await ToolEditionAsync(campaignRepository, uid, campaignId, edition), toolCt),
                name: "rate_encounter",
                description: "Rate a combat encounter's difficulty (Trivial/Easy/Medium/Hard/Deadly) " +
                    "for the signed-in user's party. The party comes from the caller's own campaign " +
                    "(campaignId) or an explicit partyLevels list (one level per party member); " +
                    "campaignId wins ownership-checked access, partyLevels overrides it when supplied. " +
                    "monsters is a list of {name, quantity} pairs — name is an entity id or free-text " +
                    "name to look up, quantity is how many of it (e.g. eight goblins is one pair " +
                    "{name:\"goblin\", quantity:8})."));

            toolList.Add(AIFunctionFactory.Create(
                async (string difficulty, long? campaignId = null, string? theme = null,
                    double? maxCr = null, double? minCr = null, CancellationToken toolCt = default) =>
                {
                    var built = await encounterService.BuildForUserAsync(
                        uid, campaignId, partyLevels: null, ParseDifficulty(difficulty),
                        await ToolEditionAsync(campaignRepository, uid, campaignId, edition),
                        theme, crLte: maxCr, crGte: minCr, toolCt);
                    var a = built.Assessment;
                    return new BuiltEncounterView(
                        a.Difficulty, a.TotalMonsterXp, a.AdjustedXp, built.FullyMatched, built.Note,
                        built.PartyLevels, MonsterGrouping.Group(a.Monsters));
                },
                name: "build_encounter",
                description: "Build a combat encounter for a target difficulty " +
                    "(Trivial/Easy/Medium/Hard/Deadly) and optional theme, for the signed-in user's " +
                    "party (from the caller's own campaignId). Builds swarms — a strong anchor plus " +
                    "multiples of cheaper monsters — returned grouped as {monster, count} (e.g. one " +
                    "hobgoblin leading eight goblins). Rated by the same math as rate_encounter, so a " +
                    "built encounter and a subsequent rate_encounter call agree on its difficulty. " +
                    "Optional maxCr/minCr constrain the candidate " +
                    "monsters' CR range; when omitted, a sensible CR ceiling/floor is derived from the " +
                    "target difficulty band."));

            toolList.Add(AIFunctionFactory.Create(
                (long heroSnapshotId, string? targetClass = null, bool? considerDip = null, CancellationToken toolCt = default) =>
                    levelUpService.PlanForUserAsync(
                        heroSnapshotId, uid, targetClass, considerDip ?? false, toolCt),
                name: "plan_level_up",
                description: "Plan the next level-up for a hero snapshot the signed-in user owns. Returns, " +
                    "for each way to advance (each existing class, plus legal new-class dips when considerDip " +
                    "is true), the rule-grounded delta (HP, proficiency bonus, spell-slot change, features " +
                    "gained) and the real cited options for each open choice (ability-score-or-feat, subclass, " +
                    "new spells). RECOMMEND a specific pick with reasons that reference the character's own " +
                    "sheet, but ONLY from the options returned here — never invent a feat, subclass, or spell. " +
                    "targetClass (optional) limits advice to one class."));

            toolList.Add(AIFunctionFactory.Create(
                (string className, string concept, int? targetLevel = null, CancellationToken toolCt = default) =>
                    buildRecommender.RecommendBuildOptionsAsync(className, concept, targetLevel, edition, toolCt),
                name: "recommend_build",
                description: "Recommend a single-class D&D character build for a text concept (e.g. 'a tanky " +
                    "dwarf who controls the battlefield'). YOU pick the class that best fits the concept and " +
                    "pass it as className plus the concept; if the result says the class is not in the corpus " +
                    "(ClassInCorpus false), pick a different class from its availableClasses list and call again. " +
                    "Then recommend a subclass, key feats, and signature spells STRICTLY from the returned cited " +
                    "options, plus ability-score priorities from the returned save proficiencies / spellcasting " +
                    "ability, and explain why it fits the concept. Never invent a subclass, feat, or spell. " +
                    "Single-class only — if the concept implies multiclassing, recommend the primary class and " +
                    "note a dip direction."));

            toolList.Add(AIFunctionFactory.Create(
                (long heroSnapshotId, CancellationToken toolCt) =>
                    critiqueService.CritiqueForUserAsync(heroSnapshotId, uid, toolCt),
                name: "critique_build",
                description: "Review a hero snapshot the signed-in user owns and critique the build. Returns " +
                    "grounded findings — untaken choices (a subclass not chosen, class features not recorded), " +
                    "stat inconsistencies (recorded save DC/attack/slots vs computed), and ability misalignment. " +
                    "Frame these into a critique anchored to the findings; do NOT invent problems or free-judge. " +
                    "Where a finding suggests it, hand off: an untaken subclass/feature → suggest plan_level_up; " +
                    "an ability misalignment → suggest recommend_build."));

            toolList.Add(AIFunctionFactory.Create(
                async (string question, string? setting = null, long? campaignId = null,
                    CancellationToken toolCt = default) =>
                {
                    if (campaignId is not { } id)
                        return await settingLoreService.AskAsync(setting, question, toolCt);
                    try
                    {
                        return await settingLoreService.AskForUserAsync(uid, id, question, version: null, toolCt);
                    }
                    catch (UnauthorizedAccessException)
                    {
                        // Not the caller's campaign (the model often makes an id up): answer from the books
                        // alone. Nothing of any campaign is read.
                        return await settingLoreService.AskAsync(setting, question, toolCt);
                    }
                },
                name: "ask_setting_lore",
                description: "Answer a lore/worldbuilding question about a SETTING (e.g. Eberron, Ravenloft) " +
                    "from its source books. Pass the question, and the setting name if the question names " +
                    "one. Pass campaignId ONLY when the user gave you one of their campaigns' ids — never " +
                    "make one up. Returns cited passages. Compose your answer STRICTLY from the returned " +
                    "passages and CITE each (source book + section); if no passages are returned, say the " +
                    "sources don't cover it — never invent world lore."));

            toolList.Add(AIFunctionFactory.Create(
                async (string question, string[]? ruleTopics = null, CancellationToken toolCt = default) =>
                    // Every topic's passages are in Passages too; sending both doubled the text in the 8k context.
                    (await rulesAdjudicationService.AskAsync(question, ruleTopics, edition, toolCt)) with { Topics = [] },
                name: "ask_rules",
                description: "Answer a D&D RULES question (including multi-rule interactions like " +
                    "'can I grapple a creature that's already prone?'). Identify the DISTINCT rules the " +
                    "question involves and pass them as ruleTopics (e.g. [\"grappling\", \"prone condition\"]) " +
                    "so each rule is grounded on its own retrieval; omit ruleTopics for a simple single-rule " +
                    "question. Returns cited rule passages retrieved ONLY from the core rulebooks, the best-matching " +
                    "rule or class text first. Compose your ruling STRICTLY from the returned passages: NAME each rule you " +
                    "combine and CITE it (source book + section); where the rules don't explicitly resolve an " +
                    "interaction, say so and distinguish rules-as-written from a DM ruling; if no passages are " +
                    "returned, say the rules don't directly cover it — never invent a rule. Not tied to any " +
                    "campaign or character."));

            toolList.Add(AIFunctionFactory.Create(
                (string activity, CancellationToken toolCt = default) =>
                    downtimeService.PlanAsync(activity, null, toolCt),
                name: "plan_downtime",
                description: "Plan a D&D DOWNTIME activity (crafting an item, training, carousing, running a " +
                    "business, scribing a spell scroll, research, etc.). Pass the activity as free text (e.g. " +
                    "'craft plate armor', 'run a tavern for a month'). Returns cited rule passages retrieved ONLY " +
                    "from the downtime rulebooks (Xanathar's + DMG). Compose a downtime plan STRICTLY from the " +
                    "returned passages — the activity's TIME cost, GOLD cost, and outcome — and CITE each (source " +
                    "book + section); if no passages are returned, say the rules don't detail this activity — never " +
                    "invent times or costs. Not tied to any campaign or character."));

            toolList.Add(AIFunctionFactory.Create(
                (int? marketValue = null, string? rarity = null, int? crafters = null) =>
                {
                    var hasValue = marketValue.HasValue;
                    var hasRarity = !string.IsNullOrWhiteSpace(rarity);
                    if (hasValue == hasRarity)
                    {
                        return (object)new { error = "Supply exactly ONE of marketValue (nonmagical item) or rarity (magic item)." };
                    }

                    if (hasValue)
                    {
                        if (marketValue!.Value <= 0)
                        {
                            return new { error = "marketValue must be a positive gold amount." };
                        }
                        if (edition == DndVersion.Edition2024)
                        {
                            var n24 = CraftingMath.CraftNonmagical2024(marketValue.Value, crafters ?? 1);
                            const string nonmagical24Citation = "Player's Handbook (2024) — Crafting Nonmagical Items";
                            if ((crafters ?? 1) > 2)
                            {
                                return new
                                {
                                    kind = "nonmagical",
                                    materialsGp = n24.MaterialsGp,
                                    days = n24.Days,
                                    crafters = n24.Crafters,
                                    citation = nonmagical24Citation,
                                    note = "Normally only one other character can assist (PHB 2024); the DM may allow more."
                                };
                            }
                            return new
                            {
                                kind = "nonmagical",
                                materialsGp = n24.MaterialsGp,
                                days = n24.Days,
                                crafters = n24.Crafters,
                                citation = nonmagical24Citation
                            };
                        }
                        var n = CraftingMath.CraftNonmagical(marketValue.Value, crafters ?? 1);
                        return new
                        {
                            kind = "nonmagical",
                            materialsGp = n.MaterialsGp,
                            totalWorkweeks = n.TotalWorkweeks,
                            perCrafterWorkweeks = n.PerCrafterWorkweeks,
                            days = n.Days,
                            crafters = Math.Max(1, crafters ?? 1),
                            citation = "Xanathar's Guide to Everything / PHB — Crafting (downtime)"
                        };
                    }

                    var parsed = ParseRarity(rarity);
                    if (parsed is null)
                    {
                        return new { error = "Unknown rarity. Use common, uncommon, rare, very rare, or legendary." };
                    }
                    if (edition == DndVersion.Edition2024)
                    {
                        var m24 = CraftingMath.CraftMagicItem2024(parsed.Value);
                        return new
                        {
                            kind = "magic-item",
                            rarity = m24.Rarity.ToString(),
                            days = m24.Days,
                            goldCostGp = m24.GoldCostGp,
                            citation = "Dungeon Master's Guide (2024) — Crafting Magic Items",
                            note = "Consumable items other than Spell Scrolls take half the time and cost (DMG 2024)."
                        };
                    }
                    var m = CraftingMath.CraftMagicItem(parsed.Value);
                    return new
                    {
                        kind = "magic-item",
                        rarity = m.Rarity.ToString(),
                        workweeks = m.Workweeks,
                        goldCostGp = m.GoldCostGp,
                        citation = "Xanathar's Guide to Everything — Crafting Magic Items"
                    };
                },
                name: "calculate_crafting",
                description: "Calculate the EXACT time and cost to CRAFT an item. For a NONMAGICAL item pass its " +
                    "marketValue (gold) and optionally crafters; for a MAGIC item pass its rarity (common/uncommon/" +
                    "rare/very rare/legendary). Supply exactly ONE of marketValue or rarity. If you don't know the " +
                    "item's price or rarity, look it up with search_entities FIRST. Returns deterministic numbers " +
                    "(materials/gold cost, workweeks, days) and a rule citation — report these numbers and the " +
                    "citation EXACTLY as returned; never re-derive the arithmetic or invent numbers. Not tied to any " +
                    "campaign or character."));

            toolList.Add(AIFunctionFactory.Create(
                (string concept, string archetype, double? maxCr = null, CancellationToken toolCt = default) =>
                    npcGenerationService.GenerateAsync(concept, archetype, maxCr, edition, toolCt),
                name: "generate_npc",
                description: "Generate an NPC for a scene from a concept (e.g. 'a shifty Sharn dockworker'). " +
                    "YOU pick the stat-block archetype that best fits the concept and pass it as archetype " +
                    "(e.g. Spy, Commoner, Guard, Bandit Captain, Veteran); the tool returns that archetype's " +
                    "REAL stat block (CR/HP/ability scores + the rendered block). Compose the NPC's name, " +
                    "personality, appearance, and a hook to fit the concept, but take ALL mechanical stats " +
                    "from the returned block and CITE it (source book) — NEVER invent stat numbers. If the " +
                    "result says the archetype is not in the corpus (archetypeInCorpus false), pick a different " +
                    "one from availableArchetypes and call again. Optional maxCr caps the archetype's power. " +
                    "Not tied to any campaign or character."));

            toolList.Add(AIFunctionFactory.Create(
                (string theme, CancellationToken toolCt) =>
                    npcGenerationService.GeneratePartyAsync(theme, edition, toolCt),
                name: "generate_npc_party",
                description: "Generate a themed CAST of NPCs for a scene from a single theme string (e.g. " +
                    "'a Sharn heist crew', 'a temple cult', 'the city watch'). Returns an ENSEMBLE — a leader plus " +
                    "supporting members — each anchored to a REAL Monster stat block (CR/HP/abilities + rendered " +
                    "block). Compose each member's name, personality, and hook to fit the theme, but take ALL " +
                    "mechanical stats from the returned blocks and CITE them (source book); NEVER invent stat " +
                    "numbers. If a member says archetypeInCorpus false, drop or replace it. Not tied to any " +
                    "campaign or character."));

            toolList.Add(AIFunctionFactory.Create(
                async (long campaignId, string theme, string npcArchetype, string? difficulty = null,
                    CancellationToken toolCt = default) =>
                    await sessionPrepService.PrepForUserAsync(
                        uid, campaignId, theme, ParseDifficulty(difficulty), npcArchetype,
                        await ToolEditionAsync(campaignRepository, uid, campaignId, edition), toolCt),
                name: "prep_session",
                description: "Prep a game session for the signed-in user's OWN campaign (campaignId). Pass a " +
                    "theme (e.g. 'Sharn intrigue'), an optional difficulty (Trivial/Easy/Medium/Hard/Deadly), " +
                    "and the NPC stat-block archetype you pick to fit the theme (e.g. Spy, Guard, Cult Fanatic). " +
                    "Returns a cohesive packet: an encounter built for the campaign's party, a grounded NPC, and " +
                    "setting lore hooks scoped to the campaign's world. The encounter is a party-appropriate " +
                    "baseline (built for the party's power level, not filtered by the narrative theme) — RE-SKIN " +
                    "it in your session outline to fit the theme (reflavor the monsters' names/descriptions), " +
                    "but keep their real stat blocks. Compose a session outline STRICTLY from " +
                    "the returned pieces — cite the encounter's monsters, the NPC's real stat block, and the " +
                    "lore hooks; if the NPC archetype isn't in the corpus (npc.archetypeInCorpus false), re-pick " +
                    "from npc.availableArchetypes. Never invent stat numbers or world lore."));
        }

        return toolList;
    }

    /// <summary>
    /// Clears the in-memory conversation and permanently deletes the signed-in user's
    /// persisted chat turns and conversation notes so the conversation does not replay on reload.
    /// </summary>
    public async Task ClearAsync()
    {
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
                await chatRepository.DeleteConversationAsync(userId);
        }
        finally
        {
            _notesLock.Release();
        }
    }

    private async Task PersistAsync(string role, string content, IReadOnlyList<ChatSource>? sources = null)
    {
        try
        {
            var idClaim = httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!long.TryParse(idClaim, out var userId)) return;
            await chatRepository.AddAsync(new ChatTurn
            {
                UserId = userId,
                Role = role,
                Content = content,
                Sources = sources is { Count: > 0 } ? sources.ToList() : null,
                CreatedAt = DateTime.UtcNow,
            });
        }
        catch
        {
            // Persistence of chat history must never break the chat response.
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
            if (notesWriter is null) return;
            if ((_notLoadedUserPrompts + History.Count(m => m.Role == ChatRole.User)) % NotesEvery != 0) return;

            var state = _notesState;
            var start = Math.Max(0, (state?.CoveredMessages ?? 0) - _notLoadedMessages);
            var end = History.Count - 2 * NotesKeepExchanges;
            if (end <= start) return;

            var slice = History.Skip(start).Take(end - start).ToList();
            var previous = state?.Text;
            var generation = _notesGeneration;
            var started = ++_notesStarts;
            var covered = _notLoadedMessages + end;
            var bound = NotesWaitBound;
            _notesTask = Task.Run(async () =>
            {
                try
                {
                    await WriteNotesAsync();
                }
                catch (Exception ex)
                {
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
                        await chatRepository.SaveNotesAsync(userId, written, covered);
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

    /// <summary>
    /// Parses a caller-supplied difficulty string (case-insensitive) into a <see cref="Difficulty"/>.
    /// Defaults to <see cref="Difficulty.Medium"/> for anything unrecognized, since build_encounter
    /// requires some target and "Medium" is the least surprising default.
    /// </summary>
    private static Difficulty ParseDifficulty(string? difficulty) => difficulty?.Trim().ToLowerInvariant() switch
    {
        "trivial" => Difficulty.Trivial,
        "easy" => Difficulty.Easy,
        "hard" => Difficulty.Hard,
        "deadly" => Difficulty.Deadly,
        _ => Difficulty.Medium,
    };

    /// <summary>
    /// Parses a caller-supplied rarity string (case-insensitive) into a <see cref="Rarity"/>.
    /// Returns null for unknown/blank input so callers can distinguish "not supplied/unrecognized"
    /// from a valid rarity (unlike ParseEdition/ParseDifficulty, which default rather than fail).
    /// </summary>
    private static Rarity? ParseRarity(string? rarity) => rarity?.Trim().ToLowerInvariant() switch
    {
        "common" => Rarity.Common,
        "uncommon" => Rarity.Uncommon,
        "rare" => Rarity.Rare,
        "very rare" or "veryrare" or "very-rare" => Rarity.VeryRare,
        "legendary" => Rarity.Legendary,
        _ => null
    };
}