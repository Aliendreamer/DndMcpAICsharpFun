using System.Security.Claims;
using System.Text.Json;

using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Chat;
using DndMcpAICsharpFun.Features.Chat.Systems;
using DndMcpAICsharpFun.Features.Chat.Tools;
using DndMcpAICsharpFun.Features.Downtime;
using DndMcpAICsharpFun.Features.Encounters;
using DndMcpAICsharpFun.Features.Lore;
using DndMcpAICsharpFun.Features.Npc;
using DndMcpAICsharpFun.Features.Retrieval;
using DndMcpAICsharpFun.Features.Retrieval.Entities;
using DndMcpAICsharpFun.Features.Rules;
using DndMcpAICsharpFun.Features.SessionPrep;
using DndMcpAICsharpFun.Infrastructure.Persistence;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;
using DndMcpAICsharpFun.Tests.TestDoubles;

using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DndMcpAICsharpFun.Tests.Chat;

internal sealed class NullHttpContextAccessor : IHttpContextAccessor
{
    public HttpContext? HttpContext { get; set; }
}

internal sealed class FakeMcpToolsProvider(IReadOnlyList<AITool> tools) : IMcpToolsProvider
{
    public Task<IReadOnlyList<AITool>> GetToolsAsync(CancellationToken ct = default) =>
        Task.FromResult(tools);
}

// Chat persistence only runs for an authenticated user; these tests use a null
// HttpContext, so the repository is never touched — a throwing factory is fine.
internal sealed class NoOpDbFactory : IDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext() => throw new NotSupportedException();
}

/// <summary>A campaign gate over the no-op factory: asking it for a signed-in session user reaches the (absent) database.</summary>
internal static class NoOpAccess
{
    public static readonly DndMcpAICsharpFun.Infrastructure.Persistence.DbSession.DbSessionContext Session =
        new(Microsoft.Extensions.Logging.Abstractions.NullLogger<DndMcpAICsharpFun.Infrastructure.Persistence.DbSession.DbSessionContext>.Instance);

    public static readonly DndMcpAICsharpFun.Features.Campaigns.Access.CampaignAccess Gate =
        new(new NoOpDbFactory(), Session,
            Microsoft.Extensions.Logging.Abstractions.NullLogger<DndMcpAICsharpFun.Features.Campaigns.Access.CampaignAccess>.Instance);
}

public sealed class DndChatServiceTests : IDisposable
{
    private readonly List<string> _tempDirs = [];

    public void Dispose()
    {
        // Clean up the per-test persona temp dirs instead of leaking one per invocation (COR-07).
        foreach (var dir in _tempDirs)
            try { if (Directory.Exists(dir)) Directory.Delete(dir, recursive: true); } catch { /* best effort */ }
    }

    private PersonaProvider CreatePersonaProvider(string personaText = "Test persona.")
    {
        var tempDir = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        Directory.CreateDirectory(tempDir);
        _tempDirs.Add(tempDir);
        Directory.CreateDirectory(Path.Combine(tempDir, "companion"));
        File.WriteAllText(Path.Combine(tempDir, "companion", "base.md"), personaText);
        var opts = Options.Create(new ChatPersonaOptions { PersonasDirectory = tempDir });
        return new PersonaProvider(opts);
    }

    /// <summary>
    /// Builds a real <see cref="EncounterDesignService"/> over <see cref="NoOpDbFactory"/>-backed
    /// repositories (mirroring <see cref="CharacterResolutionService"/> below) and a fake
    /// monster-source/search — sealed/concrete, so it cannot be substituted directly, but its own
    /// DB-touching dependencies can, keeping these chat-wiring tests DB-free.
    /// </summary>
    private static EncounterDesignService BuildEncounterDesignService(
        IEntityRetrievalService? search = null, IEncounterMonsterSource? source = null)
    {
        var assessor = new EncounterAssessor();
        var generator = new EncounterGenerator(source ?? Substitute.For<IEncounterMonsterSource>(), assessor);
        return new EncounterDesignService(
            assessor,
            generator,
            new DndMcpAICsharpFun.Features.Campaigns.HeroRepository(new NoOpDbFactory(), TimeProvider.System, NoOpAccess.Gate),
            new DndMcpAICsharpFun.Features.Campaigns.CampaignRepository(new NoOpDbFactory(), TimeProvider.System, NoOpAccess.Gate),
            search ?? Substitute.For<IEntityRetrievalService>());
    }

    internal static IHttpContextAccessor AuthenticatedAs(long userId)
    {
        var ctx = new DefaultHttpContext
        {
            User = new ClaimsPrincipal(new ClaimsIdentity(
                [new Claim(ClaimTypes.NameIdentifier, userId.ToString())])),
        };
        return new NullHttpContextAccessor { HttpContext = ctx };
    }

    /// <summary>Round-trips an anonymous object through JSON so values arrive as <see cref="JsonElement"/>,
    /// matching how a real LLM tool-call's arguments are bound.</summary>
    private static AIFunctionArguments ToArgs(object args)
    {
        var json = JsonSerializer.Serialize(args);
        var dict = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(json)!;
        var result = new AIFunctionArguments();
        foreach (var (key, value) in dict) result[key] = value;
        return result;
    }

    /// <summary>
    /// Builds a real <see cref="DndMcpAICsharpFun.Features.CharacterAdvice.LevelUpAdviceService"/> over
    /// <see cref="NoOpDbFactory"/>-backed repositories and a fake entity search — sealed/concrete, so it
    /// cannot be substituted directly, but its own DB-touching dependencies can, keeping these chat-wiring
    /// tests DB-free.
    /// </summary>
    private static DndMcpAICsharpFun.Features.CharacterAdvice.LevelUpAdviceService BuildLevelUpAdviceService(
        IEntityRetrievalService? search = null)
    {
        var retrieval = search ?? Substitute.For<IEntityRetrievalService>();
        return new DndMcpAICsharpFun.Features.CharacterAdvice.LevelUpAdviceService(
            new DndMcpAICsharpFun.Features.Campaigns.HeroRepository(new NoOpDbFactory(), TimeProvider.System, NoOpAccess.Gate),
            new DndMcpAICsharpFun.Features.CharacterAdvice.LevelUpPlanner(),
            new DndMcpAICsharpFun.Features.CharacterAdvice.EntityOptionProvider(retrieval));
    }

    /// <summary>
    /// Builds a real <see cref="DndMcpAICsharpFun.Features.CharacterAdvice.BuildRecommenderService"/> over
    /// a fake entity search and the real <see cref="DndMcpAICsharpFun.Features.CharacterAdvice.EntityOptionProvider"/>
    /// — sealed/concrete, so it cannot be substituted directly, but its own retrieval dependency can,
    /// keeping these chat-wiring tests DB-free.
    /// </summary>
    private static DndMcpAICsharpFun.Features.CharacterAdvice.BuildRecommenderService BuildBuildRecommenderService(
        IEntityRetrievalService? search = null)
    {
        var retrieval = search ?? Substitute.For<IEntityRetrievalService>();
        return new DndMcpAICsharpFun.Features.CharacterAdvice.BuildRecommenderService(
            retrieval,
            new DndMcpAICsharpFun.Features.CharacterAdvice.EntityOptionProvider(retrieval));
    }

    /// <summary>
    /// Builds a real <see cref="DndMcpAICsharpFun.Features.CharacterAdvice.BuildCritiqueService"/> over a
    /// <see cref="NoOpDbFactory"/>-backed <c>HeroRepository</c> and a fake entity search — sealed/concrete,
    /// so it cannot be substituted directly, but its own DB-touching/retrieval dependencies can, keeping
    /// these chat-wiring tests DB-free.
    /// </summary>
    private static DndMcpAICsharpFun.Features.CharacterAdvice.BuildCritiqueService BuildBuildCritiqueService(
        IEntityRetrievalService? search = null) =>
        new(
            new DndMcpAICsharpFun.Features.Campaigns.HeroRepository(new NoOpDbFactory(), TimeProvider.System, NoOpAccess.Gate),
            search ?? Substitute.For<IEntityRetrievalService>());


    /// <summary>
    /// Builds a real <see cref="SettingLoreService"/> over a <see cref="NoOpDbFactory"/>-backed
    /// <c>CampaignRepository</c> and a substitute <see cref="IRagRetrievalService"/> — sealed/concrete,
    /// so it cannot be substituted directly, but its own DB-touching/retrieval dependencies can,
    /// keeping these chat-wiring tests DB-free.
    /// </summary>
    private static SettingLoreService BuildSettingLoreService(IRagRetrievalService? rag = null) =>
        new(
            new CampaignRepository(new NoOpDbFactory(), TimeProvider.System, NoOpAccess.Gate),
            rag ?? Substitute.For<IRagRetrievalService>());

    /// <summary>
    /// Builds a real <see cref="RulesAdjudicationService"/> over a substitute
    /// <see cref="IRagRetrievalService"/> — sealed/concrete, so it cannot be substituted directly,
    /// but its own retrieval dependency can, keeping these chat-wiring tests DB-free. Unlike
    /// <see cref="BuildSettingLoreService"/>, there is no repository at all — rules adjudication
    /// is ownership-free.
    /// </summary>
    private static RulesAdjudicationService BuildRulesAdjudicationService(IRagRetrievalService? rag = null) =>
        new(rag ?? Substitute.For<IRagRetrievalService>());

    private static DowntimeService BuildDowntimeService(IRagRetrievalService? rag = null) =>
        new(rag ?? Substitute.For<IRagRetrievalService>());

    /// <summary>
    /// Builds a real <see cref="NpcGenerationService"/> over a substitute <see cref="IEntityRetrievalService"/>
    /// — sealed/concrete, so it cannot be substituted directly, but its own retrieval dependency can, keeping
    /// these chat-wiring tests DB-free. Not ownership-gated, like <see cref="BuildRulesAdjudicationService"/>.
    /// </summary>
    private static NpcGenerationService BuildNpcGenerationService(IEntityRetrievalService? search = null) =>
        new(search ?? Substitute.For<IEntityRetrievalService>());

    /// <summary>
    /// Builds a real <see cref="SessionPrepService"/> over the DB-free
    /// <see cref="EncounterDesignService"/>/<see cref="NpcGenerationService"/>/<see cref="SettingLoreService"/>
    /// sub-service helpers above — sealed/concrete, so it cannot be substituted directly, but its
    /// sub-services' own DB-touching dependencies can, keeping these chat-wiring tests DB-free.
    /// </summary>
    private static SessionPrepService BuildSessionPrepService(
        EncounterDesignService? encounters = null,
        NpcGenerationService? npcs = null,
        SettingLoreService? lore = null) =>
        new(
            encounters ?? BuildEncounterDesignService(),
            npcs ?? BuildNpcGenerationService(),
            lore ?? BuildSettingLoreService(),
            new CampaignRepository(new NoOpDbFactory(), TimeProvider.System, NoOpAccess.Gate));

    internal DndChatService CreateService(
        FakeChatClient client,
        IReadOnlyList<AITool>? tools = null,
        PersonaProvider? personaProvider = null,
        IHttpContextAccessor? httpContextAccessor = null,
        EncounterDesignService? encounterService = null,
        DndMcpAICsharpFun.Features.CharacterAdvice.LevelUpAdviceService? levelUpService = null,
        DndMcpAICsharpFun.Features.CharacterAdvice.BuildRecommenderService? buildRecommenderService = null,
        DndMcpAICsharpFun.Features.CharacterAdvice.BuildCritiqueService? critiqueService = null,
        SettingLoreService? settingLoreService = null,
        RulesAdjudicationService? rulesAdjudicationService = null,
        DowntimeService? downtimeService = null,
        NpcGenerationService? npcGenerationService = null,
        SessionPrepService? sessionPrepService = null,
        DndMcpAICsharpFun.Features.Chat.Routing.QueryRouter? queryRouter = null,
        IMcpToolsProvider? toolsProvider = null,
        IChatClient? notesClient = null,
        TimeSpan? notesWaitBound = null,
        ChatRepository? chatRepository = null,
        IChatClient? clientOverride = null,
        IBookVersions? bookVersions = null,
        DndMcpAICsharpFun.Features.Campaigns.CampaignRepository? campaignRepository = null,
        DbSessionContext? session = null,
        ChatRateLimiter? rateLimiter = null,
        IReadOnlyList<IChatSystem>? otherSystems = null,
        IConfiguration? configuration = null,
        Microsoft.Extensions.Logging.ILogger<DndChatService>? logger = null) =>
        new(new ChatSystems([.. otherSystems ?? [], new DndChatSystem(WithNotes(clientOverride ?? client, notesClient),
            toolsProvider ?? new FakeMcpToolsProvider(tools ?? []),
            BuildCompanionToolset(campaignRepository, s => s
                .AddSingleton(new DndMcpAICsharpFun.Features.Resolution.CharacterResolutionService(
                    new NoOpDbFactory(),
                    new DndMcpAICsharpFun.Features.Campaigns.HeroRepository(new NoOpDbFactory(), TimeProvider.System, NoOpAccess.Gate)))
                .AddSingleton(encounterService ?? BuildEncounterDesignService())
                .AddSingleton(levelUpService ?? BuildLevelUpAdviceService())
                .AddSingleton(buildRecommenderService ?? BuildBuildRecommenderService())
                .AddSingleton(critiqueService ?? BuildBuildCritiqueService())
                .AddSingleton(settingLoreService ?? BuildSettingLoreService())
                .AddSingleton(rulesAdjudicationService ?? BuildRulesAdjudicationService())
                .AddSingleton(downtimeService ?? BuildDowntimeService())
                .AddSingleton(npcGenerationService ?? BuildNpcGenerationService())
                .AddSingleton(sessionPrepService ?? BuildSessionPrepService())
                .AddSingleton<DndMcpAICsharpFun.Features.LevelUp.IClassDataSource>(
                    new DndMcpAICsharpFun.Tests.Resolution.MulticlassFixtures.FixtureClassData())),
            queryRouter ?? BuildQueryRouter(enabled: false),
            bookVersions)]),
            chatRepository ?? new ChatRepository(new NoOpDbFactory(), TimeProvider.System),
            httpContextAccessor ?? new NullHttpContextAccessor(),
            rateLimiter ?? new ChatRateLimiter(1000, TimeProvider.System),
            personaProvider ?? CreatePersonaProvider(),
            session ?? new DbSessionContext(Microsoft.Extensions.Logging.Abstractions.NullLogger<DbSessionContext>.Instance),
            logger,
            notesClient is null ? null : new ConversationNotesWriter(),
            configuration)
        { NotesWaitBound = notesWaitBound ?? TimeSpan.FromSeconds(30) };

    /// <summary>One client for a game, whose notes writes go to <paramref name="notes"/> and the rest to <paramref name="turns"/>.</summary>
    private static IChatClient WithNotes(IChatClient turns, IChatClient? notes) =>
        notes is null ? turns : new SplitClient(turns, notes);

    private sealed class SplitClient(IChatClient turns, IChatClient notes) : IChatClient
    {
        public Task<ChatResponse> GetResponseAsync(
            IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
        {
            var sent = messages.ToList();
            var writesNotes = sent[0].Text == ConversationNotesWriter.NotesSystemFor(DndMcpAICsharpFun.Domain.GameSystem.Dnd);
            return (writesNotes ? notes : turns).GetResponseAsync(sent, options, cancellationToken);
        }

        public IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
            IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();

        public object? GetService(Type serviceType, object? serviceKey = null) => null;

        public void Dispose() { }
    }

    /// <summary>The companion set as the app makes it, over the given services. Without a campaign repository no
    /// campaign's edition is read.</summary>
    private static CompanionToolset BuildCompanionToolset(
        DndMcpAICsharpFun.Features.Campaigns.CampaignRepository? campaigns, Action<IServiceCollection> add)
    {
        var services = new ServiceCollection();
        add(services);
        if (campaigns is not null) services.AddSingleton(campaigns);
        services.AddCompanionTools();
        services.AddScoped<CompanionToolset>();
        return services.BuildServiceProvider().CreateScope().ServiceProvider.GetRequiredService<CompanionToolset>();
    }

    private sealed class RouterNullEmbedding : DndMcpAICsharpFun.Features.Embedding.IEmbeddingService
    {
        public Task<IList<float[]>> EmbedAsync(IList<string> texts, CancellationToken ct = default) =>
            Task.FromResult<IList<float[]>>(texts.Select(_ => new float[] { 0f }).ToList());
    }

    private sealed class RouterNullIndex : DndMcpAICsharpFun.Features.Chat.Routing.IExemplarIndex
    {
        public Task<(string? Group, double Confidence)> ClassifyAsync(float[] q, CancellationToken ct) =>
            Task.FromResult(((string?)null, 0d));
    }

    // A router whose deterministic signal pass is always active; the embedding path is a no-op stub
    // (unused for signal queries). Disabled by default so existing chat-wiring tests see the full set.
    internal static DndMcpAICsharpFun.Features.Chat.Routing.QueryRouter BuildQueryRouter(bool enabled) =>
        new(new RouterNullEmbedding(), new RouterNullIndex(),
            Microsoft.Extensions.Options.Options.Create(
                new DndMcpAICsharpFun.Features.Chat.Routing.QueryRouterOptions { Enabled = enabled }),
            Microsoft.Extensions.Logging.Abstractions.NullLogger<DndMcpAICsharpFun.Features.Chat.Routing.QueryRouter>.Instance);

    // ---- conversation notes ----

    internal sealed class GatedChatClient(string reply) : IChatClient
    {
        private readonly TaskCompletionSource _gate = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public int Calls { get; private set; }
        public IReadOnlyList<ChatMessage>? LastMessages { get; private set; }
        public bool ShouldThrow { get; set; }
        public void Open() => _gate.TrySetResult();

        public async Task<ChatResponse> GetResponseAsync(
            IEnumerable<ChatMessage> chatMessages, ChatOptions? options = null, CancellationToken cancellationToken = default)
        {
            Calls++;
            LastMessages = chatMessages.ToList();
            if (ShouldThrow) throw new HttpRequestException("notes model down");
            await _gate.Task.WaitAsync(cancellationToken);
            return new ChatResponse(new ChatMessage(ChatRole.Assistant, reply));
        }

        public IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
            IEnumerable<ChatMessage> chatMessages, ChatOptions? options = null, CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();

        public object? GetService(Type serviceType, object? key = null) => null;
        public void Dispose() { }
    }

    private static List<ChatMessage> Numbered(int count) =>
        [.. Enumerable.Range(1, count).Select(i =>
            new ChatMessage(i % 2 == 1 ? ChatRole.User : ChatRole.Assistant, $"m{i}"))];

    [Fact]
    public async Task RunTurn_puts_the_notes_after_the_persona_and_skips_the_covered_messages()
    {
        var client = new FakeChatClient();
        var svc = CreateService(client);
        var conversation = Numbered(10);
        conversation.Add(new ChatMessage(ChatRole.User, "now"));

        await svc.RunTurnAsync(conversation, null, false, CancellationToken.None, notes: "Pip is level 7", coveredMessages: 6);

        var sent = client.LastMessages!;
        sent[0].Role.Should().Be(ChatRole.System);
        sent[1].Role.Should().Be(ChatRole.System);
        sent[1].Text.Should().StartWith("Notes on this conversation so far").And.Contain("Pip is level 7");
        sent[2].Text.Should().StartWith("Two editions of the D&D rules are loaded");
        sent.Skip(3).Select(m => m.Text).Should().Equal("m7", "m8", "m9", "m10", "now");
    }

    [Fact]
    public async Task RunTurn_never_skips_the_current_prompt_even_when_covered_exceeds_the_conversation()
    {
        var client = new FakeChatClient();
        var svc = CreateService(client);
        var conversation = Numbered(5);
        conversation.Add(new ChatMessage(ChatRole.User, "now"));

        await svc.RunTurnAsync(conversation, null, false, CancellationToken.None, notes: "n", coveredMessages: 50);

        client.LastMessages!.Last().Text.Should().Be("now");
    }

    [Fact]
    public async Task RunTurn_without_notes_is_unchanged()
    {
        var client = new FakeChatClient();
        var svc = CreateService(client);
        var conversation = Numbered(20);

        await svc.RunTurnAsync(conversation, null, false, CancellationToken.None);

        var sent = client.LastMessages!;
        sent.Should().HaveCount(14);
        sent[1].Text.Should().StartWith("Two editions of the D&D rules are loaded");
        sent.Skip(2).Select(m => m.Text).Should().Equal(conversation.TakeLast(12).Select(m => m.Text));
    }

    private static async Task SendPromptsAsync(DndChatService svc, int from, int to)
    {
        for (var i = from; i <= to; i++)
            (await svc.SendAsync($"p{i}", false, CancellationToken.None)).Should().BeTrue();
    }

    [Fact]
    public async Task The_fifth_prompt_starts_notes_without_waiting_for_them()
    {
        var client = new FakeChatClient();
        var writerClient = new GatedChatClient("Pip is level 7");
        var svc = CreateService(client, httpContextAccessor: AuthenticatedAs(1),
            notesClient: writerClient);

        await SendPromptsAsync(svc, 1, 5);
        writerClient.Open();
        await SendPromptsAsync(svc, 6, 6);

        var sent = client.LastMessages!;
        sent.Should().HaveCount(8);
        sent[1].Text.Should().StartWith("Notes on this conversation so far").And.Contain("Pip is level 7");
        sent.Skip(3).Select(m => m.Text).Should().Equal("p4", "Test reply", "p5", "Test reply", "p6");
        svc.Notes.Should().Be("Pip is level 7");
    }

    [Fact]
    public async Task A_failing_notes_writer_does_not_fail_the_turn()
    {
        var client = new FakeChatClient();
        var writerClient = new GatedChatClient("x") { ShouldThrow = true };
        var svc = CreateService(client, httpContextAccessor: AuthenticatedAs(1),
            notesClient: writerClient);

        await SendPromptsAsync(svc, 1, 6);

        client.LastMessages!.Should().NotContain(m =>
            m.Role == ChatRole.System && (m.Text ?? "").StartsWith("Notes on this conversation"));
    }

    [Fact]
    public async Task The_message_limit_is_per_user_and_a_message_over_it_never_reaches_the_model()
    {
        var limiter = new ChatRateLimiter(1, TimeProvider.System);
        var first = new FakeChatClient();
        var one = CreateService(first, httpContextAccessor: AuthenticatedAs(1), rateLimiter: limiter);
        await SendPromptsAsync(one, 1, 1);
        var answered = first.LastMessages;

        await SendPromptsAsync(one, 2, 2);

        first.LastMessages.Should().BeSameAs(answered, "the second message was not sent");
        one.History[^1].Text.Should().Contain("too quickly");

        // Somebody else at the same table (no address in either request) still gets an answer.
        var second = new FakeChatClient();
        await SendPromptsAsync(CreateService(second, httpContextAccessor: AuthenticatedAs(2), rateLimiter: limiter), 1, 1);
        second.LastMessages.Should().NotBeNull();
    }

    [Fact]
    public async Task A_hanging_notes_writer_is_waited_for_only_up_to_the_bound()
    {
        var client = new FakeChatClient();
        var writerClient = new GatedChatClient("never");
        var svc = CreateService(client, httpContextAccessor: AuthenticatedAs(1),
            notesClient: writerClient,
            notesWaitBound: TimeSpan.FromMilliseconds(200));

        await SendPromptsAsync(svc, 1, 5);
        var sixth = svc.SendAsync("p6", false, CancellationToken.None);

        (await sixth.WaitAsync(TimeSpan.FromSeconds(5), TestContext.Current.CancellationToken)).Should().BeTrue();
        client.LastMessages!.Should().NotContain(m =>
            m.Role == ChatRole.System && (m.Text ?? "").StartsWith("Notes on this conversation"));
    }

    [Fact]
    public async Task Anonymous_users_get_no_notes()
    {
        var client = new FakeChatClient();
        var writerClient = new GatedChatClient("x");
        var svc = CreateService(client, notesClient: writerClient);

        await SendPromptsAsync(svc, 1, 5);

        writerClient.Calls.Should().Be(0);
    }

    [Fact]
    public async Task Caller_cancellation_still_propagates_from_SendAsync()
    {
        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();
        var client = new FakeChatClient { ToThrow = new OperationCanceledException(cts.Token) };
        var svc = CreateService(client);

        var act = () => svc.SendAsync("hello", false, cts.Token);

        await act.Should().ThrowAsync<OperationCanceledException>();
    }

    [Fact]
    public async Task A_prompt_without_a_reply_does_not_misalign_the_window()
    {
        var client = new FakeChatClient();
        var writerClient = new GatedChatClient("notes");
        writerClient.Open();
        var svc = CreateService(client, httpContextAccessor: AuthenticatedAs(1),
            notesClient: writerClient);

        await SendPromptsAsync(svc, 1, 2);
        client.ShouldThrow = true;
        (await svc.SendAsync("p3", false, CancellationToken.None)).Should().BeFalse();
        client.ShouldThrow = false;
        await SendPromptsAsync(svc, 4, 6);

        // After prompt 5 History = p1 r p2 r p3 p4 r p5 r; the notes cover everything before the last 4.
        writerClient.Calls.Should().Be(1);
        var content = string.Concat(writerClient.LastMessages!.Last().Text);
        var order = new[] { "Player: p1", "Player: p2", "Player: p3" }
            .Select(t => content.IndexOf(t, StringComparison.Ordinal)).ToList();
        order.Should().OnlyContain(i => i >= 0);
        order.Should().BeInAscendingOrder();
        content.Should().NotContain("Player: p4");
    }

    [Fact]
    public async Task A_turn_cancelled_while_waiting_for_notes_throws_and_leaves_History_unchanged()
    {
        var client = new FakeChatClient();
        var writerClient = new GatedChatClient("never");
        var svc = CreateService(client, httpContextAccessor: AuthenticatedAs(1),
            notesClient: writerClient);
        await SendPromptsAsync(svc, 1, 5);
        var before = svc.History.Count;

        using var cts = new CancellationTokenSource();
        var sixth = svc.SendAsync("p6", false, cts.Token);
        cts.Cancel();

        await FluentActions.Awaiting(() => sixth).Should().ThrowAsync<OperationCanceledException>();
        svc.History.Should().HaveCount(before);
    }

    [Fact]
    public async Task SendAsync_does_not_force_think_mode_off()
    {
        // Guard: qwen3 reasons by default when RawRepresentationFactory is omitted. If a
        // Think=false override is ever re-added, the factory below will yield a ChatRequest
        // with Think explicitly false, and this assertion fails.
        var client = new FakeChatClient();
        var svc = CreateService(client);

        await svc.SendAsync("What does fireball do?", false, CancellationToken.None);

        var factory = client.LastOptions!.RawRepresentationFactory;
        if (factory is not null)
        {
            var raw = factory(client) as OllamaSharp.Models.Chat.ChatRequest;
            // ChatRequest.Think is OllamaSharp.Models.Chat.ThinkValue? (not plain bool?); convert via
            // ToBoolean() to compare — a raw `raw?.Think.Should().NotBe(false)` would trivially never
            // fail, since ThinkValue.Equals(object) returns false for a non-ThinkValue boxed bool.
            raw?.Think?.ToBoolean().Should().NotBe(false);
        }
    }

    [Fact]
    public async Task A_failed_turn_returns_false_and_keeps_only_the_user_message()
    {
        using var _ = new AssertionScope();
        foreach (var (name, svc) in new (string, DndChatService)[]
        {
            ("unreachable model", CreateService(new FakeChatClient { ShouldThrow = true })),
            ("model timeout", CreateService(new FakeChatClient { ToThrow = new Polly.Timeout.TimeoutRejectedException("model timed out") })),
            ("tools unavailable", CreateService(new FakeChatClient(), toolsProvider: new ThrowingToolsProvider())),
        })
        {
            var ok = await svc.SendAsync("Hello", false, CancellationToken.None);

            ok.Should().BeFalse(name);
            svc.History.Should().ContainSingle(name);          // user message only
            svc.History[0].Role.Should().Be(ChatRole.User, name);
            svc.History[0].Text.Should().Be("Hello", name);
        }
    }

    [Fact]
    public async Task SendAsync_offers_search_web_only_when_web_search_is_enabled()
    {
        using var _ = new AssertionScope();
        foreach (var (allowWebSearch, expected) in new (bool, string[])[]
        {
            (false, ["search_dnd"]),
            (true, ["search_web", "search_dnd"]),
        })
        {
            var client = new FakeChatClient();
            var searchWeb = AIFunctionFactory.Create(() => "result", "search_web");
            var searchDnd = AIFunctionFactory.Create(() => "result", "search_dnd");
            var svc = CreateService(client, [searchWeb, searchDnd]);

            await svc.SendAsync("Hello", allowWebSearch, CancellationToken.None);

            client.LastOptions!.Tools!.OfType<AIFunction>().Select(t => t.Name)
                .Should().BeEquivalentTo(expected, $"web search {allowWebSearch}");
        }
    }

    [Fact]
    public async Task SendAsync_does_not_add_encounter_tools_when_unauthenticated()
    {
        var client = new FakeChatClient();
        var svc = CreateService(client); // default NullHttpContextAccessor: no signed-in user

        await svc.SendAsync("Rate my encounter", false, CancellationToken.None);

        var toolNames = client.LastOptions!.Tools!.OfType<AIFunction>().Select(t => t.Name).ToList();
        toolNames.Should().NotContain("rate_encounter");
        toolNames.Should().NotContain("build_encounter");
        toolNames.Should().NotContain("recommend_build");
        toolNames.Should().NotContain("critique_build");
        toolNames.Should().NotContain("ask_setting_lore");
        toolNames.Should().NotContain("ask_rules");
        toolNames.Should().NotContain("plan_downtime");
        toolNames.Should().NotContain("calculate_crafting");
        toolNames.Should().NotContain("generate_npc");
        toolNames.Should().NotContain("generate_npc_party");
        toolNames.Should().NotContain("prep_session");
    }

    [Fact]
    public async Task SendAsync_adds_rate_and_build_encounter_tools_when_authenticated()
    {
        var client = new FakeChatClient();
        var svc = CreateService(client, httpContextAccessor: AuthenticatedAs(1));

        await svc.SendAsync("Rate my encounter", false, CancellationToken.None);

        var toolNames = client.LastOptions!.Tools!.OfType<AIFunction>().Select(t => t.Name).ToList();
        toolNames.Should().Contain("rate_encounter");
        toolNames.Should().Contain("build_encounter");
        toolNames.Should().Contain("recommend_build");
        toolNames.Should().Contain("critique_build");
        toolNames.Should().Contain("ask_setting_lore");
        toolNames.Should().Contain("ask_rules");
        toolNames.Should().Contain("plan_downtime");
        toolNames.Should().Contain("calculate_crafting");
        toolNames.Should().Contain("generate_npc");
        toolNames.Should().Contain("generate_npc_party");
        toolNames.Should().Contain("prep_session");
    }

    [Fact]
    public async Task Encounter_tool_schemas_do_not_expose_userId_as_a_caller_supplied_argument()
    {
        // SEC-08: userId must come from the signed-in user's claim (the closure), never from a
        // caller-controlled tool argument — otherwise a caller could pass another user's id.
        var client = new FakeChatClient();
        var svc = CreateService(client, httpContextAccessor: AuthenticatedAs(7));

        await svc.SendAsync("Rate my encounter", false, CancellationToken.None);

        var tools = client.LastOptions!.Tools!.OfType<AIFunction>()
            .Where(t => t.Name is "resolve_character_feature" or "multiclass_prerequisites"
                or "rate_encounter" or "build_encounter" or "plan_level_up" or "recommend_build"
                or "critique_build" or "ask_setting_lore" or "ask_rules" or "plan_downtime" or "calculate_crafting"
                or "generate_npc" or "generate_npc_party" or "prep_session");
        foreach (var tool in tools)
        {
            var hasUserId = tool.JsonSchema.TryGetProperty("properties", out var props)
                && props.TryGetProperty("userId", out _);
            hasUserId.Should().BeFalse($"{tool.Name} must not expose userId as a caller argument");
        }
    }

    [Fact]
    public async Task RateEncounterTool_expands_quantity_pairs_into_repeated_monsters()
    {
        var search = Substitute.For<IEntityRetrievalService>();
        search.GetByIdAsync("mm.monster.goblin", Arg.Any<CancellationToken>())
            .Returns(new EntityFullResult(new EntityEnvelope(
                "mm.monster.goblin", EntityType.Monster, "Goblin", "MM", "Edition2014", null,
                new FirstAppearance("MM", "Edition2014"), Array.Empty<Revision>(), Array.Empty<string>(),
                "", System.Text.Json.JsonDocument.Parse("""{"cr":"1/4"}""").RootElement)));
        var client = new FakeChatClient();
        var svc = CreateService(client, httpContextAccessor: AuthenticatedAs(42),
            encounterService: BuildEncounterDesignService(search: search));

        await svc.SendAsync("Rate it", false, CancellationToken.None);
        var tool = client.LastOptions!.Tools!.OfType<AIFunction>().Single(t => t.Name == "rate_encounter");

        var result = await tool.InvokeAsync(
            ToArgs(new
            {
                campaignId = (long?)null,
                partyLevels = new[] { 5 },
                monsters = new[] { new { name = "mm.monster.goblin", quantity = 8 } }
            }),
            CancellationToken.None);

        var assessment = ((JsonElement)result!).Deserialize<EncounterAssessment>(tool.JsonSerializerOptions);
        assessment!.Monsters.Should().HaveCount(8);
    }

    [Fact]
    public async Task Chat_offers_search_dnd_and_never_the_prose_only_search_lore()
    {
        var client = new FakeChatClient();
        var svc = CreateService(client,
            [AIFunctionFactory.Create(() => "", "search_lore"), AIFunctionFactory.Create(() => "", "search_dnd")]);

        await svc.SendAsync("hi", true, CancellationToken.None);

        client.LastOptions!.Tools!.Select(t => t.Name).Should().Contain("search_dnd").And.NotContain("search_lore");
    }

    [Fact]
    public async Task An_empty_reply_is_asked_again_with_every_tool()
    {
        var client = new FakeChatClient { Replies = new Queue<string>(["", "Half the price."]) };
        var tools = new[] { AIFunctionFactory.Create(() => "", "search_dnd"), AIFunctionFactory.Create(() => "", "generate_npc") };
        var svc = CreateService(client, tools, queryRouter: BuildQueryRouter(enabled: true));

        var turn = await svc.RunTurnAsync(
            [new ChatMessage(ChatRole.User, "what is my breath weapon")], null, false, CancellationToken.None);

        turn.Text.Should().Be("Half the price.");
        turn.OfferedTools.Should().Contain("generate_npc");
    }


    /// <summary>Ollama's ministral parser fails a call to a tool the request does not offer: 500 "tool 'x' not found".</summary>
    private sealed class HiddenToolRefusingClient(int allTools) : IChatClient
    {
        public List<int> OfferedCounts { get; } = [];

        public Task<ChatResponse> GetResponseAsync(
            IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
        {
            var offered = options?.Tools?.Count ?? 0;
            OfferedCounts.Add(offered);
            if (offered < allTools)
                throw new HttpRequestException("Response status code does not indicate success: 500 (Internal Server Error).",
                    null, System.Net.HttpStatusCode.InternalServerError);
            return Task.FromResult(new ChatResponse(new ChatMessage(ChatRole.Assistant, "Dexterity 13 and Wisdom 13.")));
        }

        public IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
            IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();

        public object? GetService(Type serviceType, object? serviceKey = null) => null;

        public void Dispose() { }
    }

    [Fact]
    public async Task A_refused_call_to_a_hidden_tool_is_asked_again_with_every_tool()
    {
        var tools = new[] { AIFunctionFactory.Create(() => "", "search_dnd"), AIFunctionFactory.Create(() => "", "generate_npc") };
        var client = new HiddenToolRefusingClient(allTools: tools.Length);
        var svc = CreateService(new FakeChatClient(), tools, queryRouter: BuildQueryRouter(enabled: true), clientOverride: client);

        var turn = await svc.RunTurnAsync(
            [new ChatMessage(ChatRole.User, "what is my breath weapon")], null, false, CancellationToken.None);

        turn.Text.Should().Be("Dexterity 13 and Wisdom 13.");
        client.OfferedCounts.Should().Equal(1, 2);
        turn.OfferedTools.Should().Contain("generate_npc");
    }

    [Fact]
    public async Task A_server_error_with_every_tool_offered_is_not_asked_again()
    {
        var tools = new[] { AIFunctionFactory.Create(() => "", "search_dnd") };
        var client = new HiddenToolRefusingClient(allTools: 2);
        var svc = CreateService(new FakeChatClient(), tools, clientOverride: client);

        var act = () => svc.RunTurnAsync([new ChatMessage(ChatRole.User, "hi")], null, false, CancellationToken.None);

        await act.Should().ThrowAsync<HttpRequestException>();
        client.OfferedCounts.Should().Equal(1);
    }

    [Fact]
    public async Task Two_empty_replies_give_a_message_not_an_empty_bubble()
    {
        var client = new FakeChatClient { Replies = new Queue<string>(["", "  "]) };
        var turn = await CreateService(client).RunTurnAsync(
            [new ChatMessage(ChatRole.User, "hi")], null, false, CancellationToken.None);

        turn.Text.Should().Be(DndChatService.EmptyReplyText);
    }

    private sealed class BackstopSimulatingClient : IChatClient
    {
        public Task<ChatResponse> GetResponseAsync(
            IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
        {
            var added = (List<ChatMessage>)options!.AdditionalProperties![DndMcpAICsharpFun.Features.Chat.NamedEntityBackstopChatClient.AddedKey]!;
            const string callId = DndMcpAICsharpFun.Features.Chat.NamedEntityBackstopChatClient.CallId;
            added.Add(new ChatMessage(ChatRole.Assistant,
                [new FunctionCallContent(callId, "get_entity", new Dictionary<string, object?> { ["id"] = "vrgr.plane.lamordia" })]));
            added.Add(new ChatMessage(ChatRole.Tool, [new FunctionResultContent(callId, "Lamordia text")]));
            return Task.FromResult(new ChatResponse(new ChatMessage(ChatRole.Assistant, "ok")));
        }

        public IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
            IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();

        public object? GetService(Type serviceType, object? serviceKey = null) => null;
        public void Dispose() { }
    }

    [Fact]
    public async Task The_backstops_lookup_shows_in_the_turn_trace_as_made_by_the_app()
    {
        var svc = CreateService(new FakeChatClient(), clientOverride: new BackstopSimulatingClient());

        var turn = await svc.RunTurnAsync(
            [new ChatMessage(ChatRole.User, "Tell me about Lamordia")], null, false, CancellationToken.None);

        turn.Text.Should().Be("ok");
        var call = turn.ToolCalls.Should().ContainSingle(t => t.Name == "get_entity").Subject;
        call.ByApp.Should().BeTrue();
        call.ArgumentsJson.Should().Contain("vrgr.plane.lamordia");
        call.Result.Should().Contain("Lamordia text");
    }

    private static Task<ChatTurnResult> Ask(DndChatService svc, params string[] messages) =>
        svc.RunTurnAsync(
            [.. messages.Select((m, i) => new ChatMessage(i % 2 == 0 ? ChatRole.User : ChatRole.Assistant, m))],
            null, false, CancellationToken.None);

    private static AIFunction Lookup(string name, List<string> queries, string result = "The books say so.") =>
        name == "ask_rules"
            ? AIFunctionFactory.Create((string question) => { queries.Add(question); return result; }, name)
            : AIFunctionFactory.Create((string query) => { queries.Add(query); return result; }, name);

    [Fact]
    public async Task A_question_answered_without_a_tool_is_looked_up_and_asked_again()
    {
        using var _ = new AssertionScope();
        foreach (var question in new[] { "What DC is the concentration save?", "explain grappling to me" })
        {
            var queries = new List<string>();
            var client = new FakeChatClient { Replies = new Queue<string>(["I guess 8.", "DC 10 or half the damage."]) };
            var svc = CreateService(client, [Lookup("search_entities", queries), Lookup("ask_rules", queries)]);

            var turn = await Ask(svc, question);

            turn.Text.Should().Be("DC 10 or half the damage.", question);
            queries.Should().Equal(question, question);
            turn.ToolCalls.Select(c => c.Name).Should().Equal("search_entities", "ask_rules");
            turn.ToolCalls.Should().OnlyContain(c => c.ByApp && c.Result == "The books say so.", question);
            client.LastMessages!.Select(m => m.Text).Should().NotContain("I guess 8.", question);
            client.LastMessages!.SelectMany(m => m.Contents).OfType<FunctionResultContent>().Should().HaveCount(2, question);
        }
    }

    [Fact]
    public async Task What_is_no_question_is_not_looked_up()
    {
        using var _ = new AssertionScope();
        foreach (var message in new[] { "hi", "thanks, great session" })
        {
            var queries = new List<string>();
            var client = new FakeChatClient();

            var turn = await Ask(CreateService(client, [Lookup("search_entities", queries)]), message);

            turn.Text.Should().Be(client.Reply, message);
            queries.Should().BeEmpty(message);
        }
    }

    [Fact]
    public async Task A_reply_after_a_tool_call_is_not_looked_up()
    {
        var queries = new List<string>();
        var client = new FakeChatClient
        {
            Response = new ChatResponse([
                new ChatMessage(ChatRole.Assistant, [new FunctionCallContent("c1", "search_dnd")]),
                new ChatMessage(ChatRole.Tool, [new FunctionResultContent("c1", "found")]),
                new ChatMessage(ChatRole.Assistant, "Grounded."),
            ])
        };

        var turn = await Ask(CreateService(client, [Lookup("search_entities", queries)]), "How does grappling work?");

        turn.Text.Should().Be("Grounded.");
        queries.Should().BeEmpty();
        turn.ToolCalls.Should().ContainSingle().Which.ByApp.Should().BeFalse();
    }

    private static ChatResponse Thought(string thinking, string text = "") =>
        new(new ChatMessage(ChatRole.Assistant, [new TextReasoningContent(thinking), new TextContent(text)]));

    [Fact]
    public async Task A_tool_call_written_in_the_thinking_is_run_and_the_model_asked_again()
    {
        var queries = new List<string>();
        var client = new FakeChatClient
        {
            Responses = new Queue<ChatResponse>([
                Thought("""Let me check. <tool_call> {"name": "ask_rules", "arguments": {"question": "Counterspell DC"}} </tool_call>""", "From memory: DC 15."),
            ]),
            Reply = "DC 10 + the spell's level.",
        };
        var svc = CreateService(client, [Lookup("search_entities", queries), Lookup("ask_rules", queries)]);

        var turn = await Ask(svc, "What DC is the Counterspell check?");

        turn.Text.Should().Be("DC 10 + the spell's level.");
        queries.Should().Equal("Counterspell DC");
        turn.ToolCalls.Should().ContainSingle().Which.Name.Should().Be("ask_rules");
        client.LastMessages!.SelectMany(m => m.Contents).OfType<FunctionResultContent>().Should().ContainSingle();
    }

    [Fact]
    public async Task A_thought_call_to_a_tool_not_offered_falls_back_to_the_lookup()
    {
        var queries = new List<string>();
        var client = new FakeChatClient
        {
            Responses = new Queue<ChatResponse>([
                Thought("""<tool_call>{"name": "no_such_tool", "arguments": {}}</tool_call>""", "Guess."),
            ]),
        };
        var svc = CreateService(client, [Lookup("search_entities", queries)]);

        await Ask(svc, "How does grappling work?");

        queries.Should().Equal("How does grappling work?");
    }

    [Fact]
    public void Thought_tool_calls_are_parsed_once_each()
    {
        using var _ = new AssertionScope();
        foreach (var (thinking, expected) in new[]
        {
            ("""<tool_call>{"name": "ask_rules", "arguments": {"question": "a"}}</tool_call> again <tool_call>{"name": "ask_rules", "arguments": {"question": "a"}}</tool_call>""", 1),
            ("""<tool_call>{not json}</tool_call>""", 0),
            ("""I should call ask_rules.""", 0),
            ("""<tool_call>{"name": "search_entities", "arguments": {"query": "x", "limit": 3}}</tool_call><tool_call>{"name": "ask_rules", "arguments": {"question": "y"}}</tool_call>""", 2),
        })
        {
            ThoughtToolCalls.Find(Thought(thinking)).Should().HaveCount(expected, thinking);
        }
    }

    [Fact]
    public async Task A_failed_lookup_keeps_the_first_reply()
    {
        var failing = AIFunctionFactory.Create(
            new Func<string, string>(query => throw new InvalidOperationException("down")), "search_entities");
        var client = new FakeChatClient { Replies = new Queue<string>(["From memory.", "never asked"]) };

        (await Ask(CreateService(client, [failing]), "How does grappling work?")).Text.Should().Be("From memory.");
    }

    [Fact]
    public async Task A_short_follow_up_is_looked_up_with_the_question_before_it()
    {
        var queries = new List<string>();
        var svc = CreateService(new FakeChatClient(), [Lookup("search_entities", queries)]);

        await Ask(svc, "How much damage does fireball deal?", "8d6.", "And at 5th level?");

        queries.Should().Equal("How much damage does fireball deal? And at 5th level?");
    }

    private sealed class ThrowingToolsProvider : IMcpToolsProvider
    {
        public Task<IReadOnlyList<AITool>> GetToolsAsync(CancellationToken ct = default) =>
            throw new InvalidOperationException("tools unavailable");
    }

    // ---- chat-ask-which-book ----

    private sealed class FakeBookVersions(IReadOnlyList<EntityVersion>? versions = null, bool throws = false) : IBookVersions
    {
        public Task<IReadOnlyList<EntityVersion>> FindAsync(string question, CancellationToken ct) =>
            throws ? throw new InvalidOperationException("lookup failed") : Task.FromResult(versions ?? []);
    }

    private static readonly IReadOnlyList<EntityVersion> ShadarKai =
    [
        new EntityVersion("mtf.race.shadar-kai", "Shadar-kai", "MTF"),
        new EntityVersion("mpmm.race.shadar-kai", "Shadar-kai", "MPMM"),
    ];

    private const string ShadarKaiQuestion =
        "Shadar-kai is in Mordenkainen's Tome of Foes and Mordenkainen Presents: Monsters of the Multiverse, and the versions differ. Which one do you want?";

    [Fact]
    public async Task Asks_which_book_without_calling_the_model()
    {
        var client = new FakeChatClient();
        var svc = CreateService(client, bookVersions: new FakeBookVersions(ShadarKai));

        var turn = await Ask(svc, "What traits do shadar-kai have?");

        turn.Text.Should().Be(ShadarKaiQuestion);
        client.LastMessages.Should().BeNull();
        turn.AskedBooks!.Select(b => b.Key).Should().Equal("MTF", "MPMM");
        turn.ToolCalls.Should().BeEmpty();
        turn.OfferedTools.Should().BeEmpty();
    }

    [Fact]
    public async Task Answer_with_tool_results_has_sources()
    {
        const string result = """[{"name":"Counterspell","sourceBook":"PHB","page":228}]""";
        var client = new FakeChatClient
        {
            Response = new ChatResponse([
                new ChatMessage(ChatRole.Assistant, [new FunctionCallContent("c1", "search_dnd")]),
                new ChatMessage(ChatRole.Tool, [new FunctionResultContent("c1", result)]),
                new ChatMessage(ChatRole.Assistant, "Counterspell stops a spell."),
            ])
        };
        var svc = CreateService(client);

        (await svc.SendAsync("What does Counterspell do?", false, CancellationToken.None)).Should().BeTrue();

        ChatSource[] expected = [new("PHB", 228)];
        svc.History[^1].Role.Should().Be(ChatRole.Assistant);
        ChatSources.Of(svc.History[^1]).Should().Equal(expected);
        var turn = await Ask(svc, "What does Counterspell do?");
        turn.Sources.Should().Equal(expected);
    }

    [Fact]
    public async Task Answer_naming_a_looked_up_entry_has_its_card()
    {
        const string result = """[{"id":"goblin-id","name":"Goblin","type":"Monster","sourceBook":"MM","page":166}]""";
        var client = new FakeChatClient
        {
            Response = new ChatResponse([
                new ChatMessage(ChatRole.Assistant, [new FunctionCallContent("c1", "search_entities")]),
                new ChatMessage(ChatRole.Tool, [new FunctionResultContent("c1", result)]),
                new ChatMessage(ChatRole.Assistant, "The Goblin is small and sneaky."),
            ])
        };
        var svc = CreateService(client);

        (await svc.SendAsync("Tell me about goblins", false, CancellationToken.None)).Should().BeTrue();

        ChatCards.Of(svc.History[^1]).Should().Equal("goblin-id");
        var turn = await Ask(svc, "Tell me about goblins");
        turn.Cards.Should().Equal("goblin-id");
    }

    [Fact]
    public async Task Does_not_ask_which_book_when_the_chat_already_settles_it()
    {
        using var _ = new AssertionScope();
        EntityVersion[] editionsOnly =
        [
            new EntityVersion("phb14.spell.x", "X", "PHB"),
            new EntityVersion("phb24.spell.x", "X", "XPHB"),
        ];
        foreach (var (name, versions, messages) in new (string, IReadOnlyList<EntityVersion>, string[])[]
        {
            ("the question names a book", ShadarKai, ["What traits do shadar-kai have in Tome of Foes?"]),
            ("an earlier message named a book", ShadarKai,
                ["I play from Tome of Foes", "Nice.", "What traits do shadar-kai have?"]),
            ("asked just before", ShadarKai, ["What traits do shadar-kai have?", ShadarKaiQuestion, "either"]),
            ("only the editions differ", editionsOnly, ["What does X do?"]),
            ("a 2024 chat and a 2014 pair", ShadarKai,
                ["We play the 2024 rules", "Nice.", "What traits do shadar-kai have?"]),
        })
        {
            var client = new FakeChatClient();
            var svc = CreateService(client, bookVersions: new FakeBookVersions(versions));

            var turn = await Ask(svc, messages);

            client.LastMessages.Should().NotBeNull(name);
            turn.AskedBooks.Should().BeNullOrEmpty(name);
        }
    }

    [Fact]
    public async Task RunTurn_PinsEditionOnLookupPath()
    {
        var editions = new List<string?>();
        var tool = AIFunctionFactory.Create(
            (string query, string? edition = null) => { editions.Add(edition); return "The books say so."; }, "search_entities");
        var client = new FakeChatClient { Replies = new Queue<string>(["I guess 8.", "DC 10."]) };
        var svc = CreateService(client, [tool]);

        await Ask(svc, "We use the 2024 rules", "ok", "What DC is the concentration save?");

        editions.Should().NotBeEmpty().And.OnlyContain(e => e == "2024");
    }

    [Fact]
    public async Task Adds_the_choice_note_for_the_model()
    {
        var client = new FakeChatClient();
        var svc = CreateService(client, bookVersions: new FakeBookVersions(ShadarKai));

        await Ask(svc, "What traits do shadar-kai have?", ShadarKaiQuestion, "Tome of Foes");

        var note = BookChoice.ChoiceNote(
        [
            new ChatMessage(ChatRole.User, "What traits do shadar-kai have?"),
            new ChatMessage(ChatRole.Assistant, ShadarKaiQuestion),
            new ChatMessage(ChatRole.User, "Tome of Foes"),
        ]);
        note.Should().NotBeNull();
        var systems = client.LastMessages!.Where(m => m.Role == ChatRole.System).ToList();
        systems.Should().HaveCount(3);
        systems[0].Text.Should().Be("Test persona.");
        systems[1].Text.Should().Be(note);
        systems[2].Text.Should().Be(ChatEdition.Note(DndMcpAICsharpFun.Domain.DndVersion.Edition2014));
        client.LastMessages![1].Should().BeSameAs(systems[1]);
    }

    [Fact]
    public async Task After_the_book_pick_the_model_reads_the_question_with_the_title()
    {
        var client = new FakeChatClient();
        var svc = CreateService(client, bookVersions: new FakeBookVersions(ShadarKai));
        var conversation = new List<ChatMessage>
        {
            new(ChatRole.User, "What traits do shadar-kai have?"),
            new(ChatRole.Assistant, ShadarKaiQuestion),
            new(ChatRole.User, "Tome of Foes"),
        };

        await svc.RunTurnAsync(conversation, null, false, CancellationToken.None);

        var lastUser = client.LastMessages!.Last(m => m.Role == ChatRole.User).Text;
        lastUser.Should().Contain("What traits do shadar-kai have?").And.Contain("Mordenkainen's Tome of Foes");
        conversation.Should().HaveCount(3);
        conversation[2].Text.Should().Be("Tome of Foes");
    }

    [Fact]
    public async Task A_failing_version_lookup_does_not_break_the_turn()
    {
        var client = new FakeChatClient { Reply = "Shadar-kai have Blessing of the Raven Queen." };
        var svc = CreateService(client, bookVersions: new FakeBookVersions(throws: true));

        var turn = await Ask(svc, "What traits do shadar-kai have?");

        turn.Text.Should().Be("Shadar-kai have Blessing of the Raven Queen.");
        turn.AskedBooks.Should().BeNullOrEmpty();
    }

    private static IEntityRetrievalService EditionCapturingSearch(List<string?> editions)
    {
        var s = Substitute.For<IEntityRetrievalService>();
        s.SearchDiagnosticAsync(Arg.Any<EntitySearchQuery>(), Arg.Any<CancellationToken>())
            .Returns(ci => { editions.Add(ci.Arg<EntitySearchQuery>().Edition); return new List<EntityDiagnosticResult>(); });
        return s;
    }

    private async Task<AIFunction> ToolIn2024Async(string name, NpcGenerationService? npcs = null,
        DndMcpAICsharpFun.Features.CharacterAdvice.BuildRecommenderService? recommender = null)
    {
        var client = new FakeChatClient();
        var svc = CreateService(client, httpContextAccessor: AuthenticatedAs(9),
            npcGenerationService: npcs, buildRecommenderService: recommender);
        await svc.SendAsync("we use the 2024 rules", false, CancellationToken.None);
        return client.LastOptions!.Tools!.OfType<AIFunction>().Single(t => t.Name == name);
    }

    [Fact]
    public async Task A_tool_the_model_gives_no_edition_to_uses_the_chats()
    {
        using var _ = new AssertionScope();
        foreach (var (name, args) in new (string, object)[]
        {
            ("generate_npc", new { concept = "x", archetype = "Spy", maxCr = (double?)null }),
            ("generate_npc_party", new { theme = "temple cult" }),
            ("recommend_build", new { className = "Fighter", concept = "tank", targetLevel = (int?)null }),
        })
        {
            var editions = new List<string?>();
            var tool = await ToolIn2024Async(name,
                BuildNpcGenerationService(EditionCapturingSearch(editions)),
                BuildBuildRecommenderService(EditionCapturingSearch(editions)));

            await tool.InvokeAsync(ToArgs(args), CancellationToken.None);

            editions.Should().NotBeEmpty(name).And.OnlyContain(e => e == "Edition2024", name);
        }

        var multiclass = await ToolIn2024Async("multiclass_prerequisites");
        var result = await multiclass.InvokeAsync(
            ToArgs(new { heroSnapshotId = 0L, targetClass = "Artificer" }), CancellationToken.None);
        result!.ToString().Should().Contain("aren't in the books on file");
    }
}