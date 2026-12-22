using System.Security.Claims;
using System.Text.Json;

using AwesomeAssertions;

using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Chat;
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
        File.WriteAllText(Path.Combine(tempDir, "companion.md"), personaText);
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

    // A fake that grounds ANY queried archetype: the returned hit is named after the query text.
    // Mirrors NpcGenerationServicePartyTests.EchoSearch so GeneratePartyAsync resolves a real ensemble
    // through the chat tool delegate, not just an empty not-in-corpus stub.
    private static IEntityRetrievalService EchoNpcSearch()
    {
        var s = Substitute.For<IEntityRetrievalService>();
        s.SearchDiagnosticAsync(Arg.Any<EntitySearchQuery>(), Arg.Any<CancellationToken>())
            .Returns(ci =>
            {
                var name = ci.Arg<EntitySearchQuery>().QueryText;
                var id = "mm.monster." + name.ToLowerInvariant().Replace(' ', '-');
                return new List<EntityDiagnosticResult> { new(id, EntityType.Monster, name, "MM",
                    "Edition2014", null, [], "pt",
                    JsonDocument.Parse("""{"cr":"1","hp":{"average":11},"dex":14}""").RootElement, 0.9f) };
            });
        s.GetByIdAsync(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(ci =>
            {
                var id = ci.Arg<string>();
                var name = id.Replace("mm.monster.", "").Replace('-', ' ');
                return new EntityFullResult(new EntityEnvelope(id, EntityType.Monster, name, "MM",
                    "Edition2014", null, new FirstAppearance("MM", "Edition2014"), [], [],
                    $"{name}\nAC 12\nHP 27\nSTR 10 DEX 15",
                    JsonDocument.Parse("""{"cr":"1","hp":{"average":27},"str":10,"dex":15,"con":10,"int":12,"wis":14,"cha":16}""").RootElement));
            });
        return s;
    }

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
        ConversationNotesWriter? notesWriter = null,
        TimeSpan? notesWaitBound = null,
        ChatRepository? chatRepository = null,
        IChatClient? clientOverride = null,
        IBookVersions? bookVersions = null,
        DndMcpAICsharpFun.Features.Campaigns.CampaignRepository? campaignRepository = null,
        DbSessionContext? session = null) =>
        new(clientOverride ?? client,
            toolsProvider ?? new FakeMcpToolsProvider(tools ?? []),
            chatRepository ?? new ChatRepository(new NoOpDbFactory(), TimeProvider.System),
            httpContextAccessor ?? new NullHttpContextAccessor(),
            new ChatRateLimiter(1000, TimeProvider.System),
            personaProvider ?? CreatePersonaProvider(),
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
            session ?? new DbSessionContext(Microsoft.Extensions.Logging.Abstractions.NullLogger<DbSessionContext>.Instance),
            null,
            notesWriter,
            bookVersions)
        { NotesWaitBound = notesWaitBound ?? TimeSpan.FromSeconds(30) };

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
    private static DndMcpAICsharpFun.Features.Chat.Routing.QueryRouter BuildQueryRouter(bool enabled) =>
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
            notesWriter: new ConversationNotesWriter(writerClient));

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
            notesWriter: new ConversationNotesWriter(writerClient));

        await SendPromptsAsync(svc, 1, 6);

        client.LastMessages!.Should().NotContain(m =>
            m.Role == ChatRole.System && (m.Text ?? "").StartsWith("Notes on this conversation"));
    }

    [Fact]
    public async Task A_hanging_notes_writer_is_waited_for_only_up_to_the_bound()
    {
        var client = new FakeChatClient();
        var writerClient = new GatedChatClient("never");
        var svc = CreateService(client, httpContextAccessor: AuthenticatedAs(1),
            notesWriter: new ConversationNotesWriter(writerClient),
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
        var svc = CreateService(client, notesWriter: new ConversationNotesWriter(writerClient));

        await SendPromptsAsync(svc, 1, 5);

        writerClient.Calls.Should().Be(0);
    }

    [Fact]
    public async Task A_model_timeout_gives_the_failure_result_not_an_exception()
    {
        var client = new FakeChatClient { ToThrow = new Polly.Timeout.TimeoutRejectedException("model timed out") };
        var svc = CreateService(client);

        var ok = await svc.SendAsync("hello", false, CancellationToken.None);

        ok.Should().BeFalse();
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
            notesWriter: new ConversationNotesWriter(writerClient));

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
            notesWriter: new ConversationNotesWriter(writerClient));
        await SendPromptsAsync(svc, 1, 5);
        var before = svc.History.Count;

        using var cts = new CancellationTokenSource();
        var sixth = svc.SendAsync("p6", false, cts.Token);
        cts.Cancel();

        await FluentActions.Awaiting(() => sixth).Should().ThrowAsync<OperationCanceledException>();
        svc.History.Should().HaveCount(before);
    }

    [Fact]
    public async Task SendAsync_appends_user_and_assistant_messages_to_history()
    {
        var client = new FakeChatClient { Reply = "Fireball deals 8d6 fire damage." };
        var svc = CreateService(client);

        var ok = await svc.SendAsync("What does fireball do?", false, CancellationToken.None);

        ok.Should().BeTrue();
        svc.History.Should().HaveCount(2);
        svc.History[0].Role.Should().Be(ChatRole.User);
        svc.History[0].Text.Should().Be("What does fireball do?");
        svc.History[1].Role.Should().Be(ChatRole.Assistant);
        svc.History[1].Text.Should().Be("Fireball deals 8d6 fire damage.");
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
    public async Task SendAsync_returns_false_and_adds_no_assistant_message_when_unreachable()
    {
        var client = new FakeChatClient { ShouldThrow = true };
        var svc = CreateService(client);

        var ok = await svc.SendAsync("Hello", false, CancellationToken.None);

        ok.Should().BeFalse();
        svc.History.Should().ContainSingle();          // user message only
        svc.History[0].Role.Should().Be(ChatRole.User);
    }

    [Fact]
    public async Task SendAsync_excludes_search_web_tool_when_web_search_disabled()
    {
        var client = new FakeChatClient();
        var searchWeb = AIFunctionFactory.Create(() => "result", "search_web");
        var searchDnd = AIFunctionFactory.Create(() => "result", "search_dnd");
        var svc = CreateService(client, [searchWeb, searchDnd]);

        await svc.SendAsync("Hello", allowWebSearch: false, CancellationToken.None);

        client.LastOptions.Should().NotBeNull();
        var activeTools = client.LastOptions!.Tools!;
        activeTools.Should().ContainSingle();
        activeTools.OfType<AIFunction>()
            .Should().ContainSingle(t => t.Name == "search_dnd");
        activeTools.OfType<AIFunction>()
            .Should().NotContain(t => t.Name == "search_web");
    }

    [Fact]
    public async Task SendAsync_offers_the_query_router_narrowed_tools_to_the_llm_turn()
    {
        // chat-query-router (task 4.5): an ENABLED router + a character-referential query ("my ...")
        // narrows the offered Tools to the character-resolution group + the always-safe core.
        var client = new FakeChatClient();
        var tools = new[]
        {
            AIFunctionFactory.Create(() => "", "search_dnd"),                // always-safe core
            AIFunctionFactory.Create(() => "", "list_entities"),             // structured-lookup group
            AIFunctionFactory.Create(() => "", "resolve_character_feature"), // character-resolution group
        };
        var svc = CreateService(client, tools, queryRouter: BuildQueryRouter(enabled: true));

        await svc.SendAsync("what is my breath weapon", allowWebSearch: false, CancellationToken.None);

        var offered = client.LastOptions!.Tools!.OfType<AIFunction>().Select(t => t.Name).ToList();
        offered.Should().Contain("resolve_character_feature")
            .And.Contain("search_dnd")                // safe core always present
            .And.NotContain("list_entities");         // a different group → narrowed out
    }

    [Fact]
    public async Task SendAsync_includes_search_web_tool_when_web_search_enabled()
    {
        var client = new FakeChatClient();
        var searchWeb = AIFunctionFactory.Create(() => "result", "search_web");
        var searchDnd = AIFunctionFactory.Create(() => "result", "search_dnd");
        var svc = CreateService(client, [searchWeb, searchDnd]);

        await svc.SendAsync("Hello", allowWebSearch: true, CancellationToken.None);

        client.LastOptions.Should().NotBeNull();
        var activeTools = client.LastOptions!.Tools!;
        activeTools.Should().HaveCount(2);
        activeTools.OfType<AIFunction>()
            .Should().Contain(t => t.Name == "search_web");
    }

    [Fact]
    public async Task SendAsync_prepends_system_message_equal_to_active_persona()
    {
        const string personaText = "You are a D&D companion.";
        var client = new FakeChatClient();
        var provider = CreatePersonaProvider(personaText);
        var svc = CreateService(client, personaProvider: provider);

        await svc.SendAsync("Tell me about fighters.", false, CancellationToken.None);

        client.LastMessages.Should().NotBeNull();
        client.LastMessages![0].Role.Should().Be(ChatRole.System);
        client.LastMessages![0].Text.Should().Be(personaText);
    }

    [Fact]
    public async Task SendAsync_sends_system_then_history_messages_to_chat_client()
    {
        const string personaText = "You are a D&D companion.";
        var client = new FakeChatClient();
        var provider = CreatePersonaProvider(personaText);
        var svc = CreateService(client, personaProvider: provider);

        await svc.SendAsync("What is a paladin?", false, CancellationToken.None);

        // First message is system; second is the user message
        client.LastMessages.Should().HaveCount(3);
        client.LastMessages![0].Role.Should().Be(ChatRole.System);
        client.LastMessages![1].Role.Should().Be(ChatRole.System);
        client.LastMessages![2].Role.Should().Be(ChatRole.User);
        client.LastMessages![2].Text.Should().Be("What is a paladin?");
    }


    [Fact]
    public async Task SendAsync_bounds_history_sent_to_model_to_last_12_messages()
    {
        var client = new FakeChatClient();
        var svc = CreateService(client);

        // Seed 14 history messages (well over the 12-message model window).
        for (var i = 0; i < 7; i++)
        {
            svc.History.Add(new ChatMessage(ChatRole.User, $"user turn {i}"));
            svc.History.Add(new ChatMessage(ChatRole.Assistant, $"assistant turn {i}"));
        }

        await svc.SendAsync("final question", false, CancellationToken.None);

        // SendAsync appends the new user message AND the assistant reply to History; the
        // reply is added only after the model call, so it was never part of what was sent.
        // Drop it to reconstruct the History snapshot that was actually sent to the model.
        var preResponseHistory = svc.History.Take(svc.History.Count - 1).ToList();
        var expected = preResponseHistory.TakeLast(12).ToList();
        client.LastMessages.Should().HaveCount(14);
        client.LastMessages![0].Role.Should().Be(ChatRole.System);
        for (var i = 0; i < expected.Count; i++)
        {
            client.LastMessages![i + 2].Role.Should().Be(expected[i].Role);
            client.LastMessages![i + 2].Text.Should().Be(expected[i].Text);
        }
    }

    [Fact]
    public async Task SendAsync_sends_entire_history_when_12_or_fewer_messages()
    {
        var client = new FakeChatClient();
        var svc = CreateService(client);

        // Seed 10 history messages (under the 12-message model window).
        for (var i = 0; i < 5; i++)
        {
            svc.History.Add(new ChatMessage(ChatRole.User, $"user turn {i}"));
            svc.History.Add(new ChatMessage(ChatRole.Assistant, $"assistant turn {i}"));
        }

        await svc.SendAsync("final question", false, CancellationToken.None);

        // SendAsync appends the new user message AND the assistant reply to History; the
        // reply is added only after the model call, so it was never part of what was sent.
        // Drop it to reconstruct the History snapshot that was actually sent to the model.
        var preResponseHistory = svc.History.Take(svc.History.Count - 1).ToList();
        client.LastMessages.Should().HaveCount(preResponseHistory.Count + 2);
        client.LastMessages![0].Role.Should().Be(ChatRole.System);
        for (var i = 0; i < preResponseHistory.Count; i++)
        {
            client.LastMessages![i + 2].Role.Should().Be(preResponseHistory[i].Role);
            client.LastMessages![i + 2].Text.Should().Be(preResponseHistory[i].Text);
        }
    }

    [Fact]
    public async Task SendAsync_does_not_add_system_message_to_History()
    {
        const string personaText = "You are a D&D companion.";
        var client = new FakeChatClient();
        var provider = CreatePersonaProvider(personaText);
        var svc = CreateService(client, personaProvider: provider);

        await svc.SendAsync("Hello", false, CancellationToken.None);

        svc.History.Should().NotContain(m => m.Role == ChatRole.System);
        svc.History.Should().HaveCount(2); // user + assistant only
    }

    [Fact]
    public async Task SendAsync_history_contains_only_user_and_assistant_roles()
    {
        var client = new FakeChatClient { Reply = "Here is your answer." };
        var svc = CreateService(client);

        await svc.SendAsync("A question", false, CancellationToken.None);

        svc.History.Should().OnlyContain(m =>
            m.Role == ChatRole.User || m.Role == ChatRole.Assistant);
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
    public async Task RateEncounterTool_routes_partyLevels_and_monsters_to_EncounterDesignService()
    {
        var client = new FakeChatClient();
        var svc = CreateService(client, httpContextAccessor: AuthenticatedAs(42));

        await svc.SendAsync("Rate it", false, CancellationToken.None);

        var tool = client.LastOptions!.Tools!.OfType<AIFunction>().Single(t => t.Name == "rate_encounter");
        var result = await tool.InvokeAsync(
            ToArgs(new { campaignId = (long?)null, partyLevels = new[] { 5 }, monsters = Array.Empty<object>() }),
            CancellationToken.None);

        // AIFunction.InvokeAsync marshals the delegate's return value through the tool's
        // JsonSerializerOptions (the same path a real LLM tool-call result takes), so the raw
        // result is a JsonElement rather than the EncounterAssessment instance directly.
        result.Should().BeOfType<JsonElement>();
        var assessment = ((JsonElement)result!).Deserialize<EncounterAssessment>(tool.JsonSerializerOptions);
        assessment.Should().NotBeNull();
        assessment!.Monsters.Should().BeEmpty();
    }

    [Fact]
    public async Task PlanLevelUpTool_withoutHeroOrClass_namesTheMissingArguments()
    {
        var client = new FakeChatClient();
        var svc = CreateService(client, httpContextAccessor: AuthenticatedAs(42));
        await svc.SendAsync("Level up", false, CancellationToken.None);
        var tool = client.LastOptions!.Tools!.OfType<AIFunction>().Single(t => t.Name == "plan_level_up");

        var result = await tool.InvokeAsync(ToArgs(new { subclass = "Champion" }), CancellationToken.None);

        var text = ((JsonElement)result!).GetString();
        text.Should().Contain("className").And.Contain("currentLevel");
    }

    [Fact]
    public async Task PlanLevelUpTool_heroIdWinsOverClassAndLevel()
    {
        var client = new FakeChatClient();
        var svc = CreateService(client, httpContextAccessor: AuthenticatedAs(42));
        await svc.SendAsync("Level up", false, CancellationToken.None);
        var tool = client.LastOptions!.Tools!.OfType<AIFunction>().Single(t => t.Name == "plan_level_up");
        using var scope = NoOpAccess.Session.RunAsUser(42);

        // The hero path hits the (no-op) database, which throws NotSupportedException; the heroless
        // path never touches it and would return a plan or a message instead.
        var act = () => tool.InvokeAsync(
            ToArgs(new { heroSnapshotId = 7L, className = "Fighter", currentLevel = 4 }), CancellationToken.None).AsTask();

        await act.Should().ThrowAsync<NotSupportedException>();
    }

    [Fact]
    public async Task PlanLevelUpTool_levelOutOfRange_returnsMessage()
    {
        var client = new FakeChatClient();
        var svc = CreateService(client, httpContextAccessor: AuthenticatedAs(42));
        await svc.SendAsync("Level up", false, CancellationToken.None);
        var tool = client.LastOptions!.Tools!.OfType<AIFunction>().Single(t => t.Name == "plan_level_up");

        var result = await tool.InvokeAsync(ToArgs(new { className = "Fighter", currentLevel = 20 }), CancellationToken.None);

        ((JsonElement)result!).GetString().Should().Contain("between 1 and 19");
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
    public async Task BuildEncounterTool_forwards_difficulty_and_theme_to_EncounterDesignService()
    {
        var client = new FakeChatClient();
        var svc = CreateService(client, httpContextAccessor: AuthenticatedAs(42));

        await svc.SendAsync("Build it", false, CancellationToken.None);

        var tool = client.LastOptions!.Tools!.OfType<AIFunction>().Single(t => t.Name == "build_encounter");

        // build_encounter never supplies partyLevels (always null per BuildForUserAsync's contract),
        // so with no campaignId either, EncounterDesignService.ResolvePartyAsync's
        // "supply campaignId or partyLevels" guard fires — proving the tool actually reached
        // BuildForUserAsync with the caller's difficulty/theme rather than short-circuiting.
        var act = () => tool.InvokeAsync(
            ToArgs(new { campaignId = (long?)null, difficulty = "Hard", theme = (string?)null }),
            CancellationToken.None).AsTask();

        await act.Should().ThrowAsync<ArgumentException>();
    }


    [Fact]
    public async Task AskSettingLoreTool_routes_campaignId_into_SettingLoreService_and_reaches_ownership_check()
    {
        var client = new FakeChatClient();
        var svc = CreateService(client, httpContextAccessor: AuthenticatedAs(42));

        await svc.SendAsync("Tell me about Eberron", false, CancellationToken.None);

        var tool = client.LastOptions!.Tools!.OfType<AIFunction>().Single(t => t.Name == "ask_setting_lore");
        using var scope = NoOpAccess.Session.RunAsUser(42);

        // BuildSettingLoreService wires a NoOpDbFactory-backed CampaignRepository (DB-free, mirroring
        // BuildEncounterDesignService), so any real campaignId — foreign or absent — drives
        // SettingLoreService.AskForUserAsync into CampaignRepository.GetByIdAsync, which then fails
        // because there is no real database. That failure proves campaignId/userId were actually
        // forwarded into the service's ownership check rather than the tool short-circuiting.
        var act = () => tool.InvokeAsync(
            ToArgs(new { campaignId = (long)999, question = "who holds power" }),
            CancellationToken.None).AsTask();

        await act.Should().ThrowAsync<NotSupportedException>();
    }

    [Fact]
    public async Task AskSettingLoreTool_answers_from_the_named_settings_books_without_a_campaign()
    {
        var rag = Substitute.For<IRagRetrievalService>();
        rag.SearchAsync(Arg.Any<RetrievalQuery>(), Arg.Any<CancellationToken>()).Returns([]);
        var client = new FakeChatClient();
        var svc = CreateService(client, httpContextAccessor: AuthenticatedAs(42),
            settingLoreService: new SettingLoreService(
                new DndMcpAICsharpFun.Features.Campaigns.CampaignRepository(new NoOpDbFactory(), TimeProvider.System, NoOpAccess.Gate), rag));
        await svc.SendAsync("hi", false, CancellationToken.None);
        var tool = client.LastOptions!.Tools!.OfType<AIFunction>().Single(t => t.Name == "ask_setting_lore");

        await tool.InvokeAsync(ToArgs(new { question = "City of Towers", setting = "Eberron" }), CancellationToken.None);

        await rag.Received().SearchAsync(
            Arg.Is<RetrievalQuery>(q => q.SourceKeys!.Contains("ERLW") && q.Version == null), Arg.Any<CancellationToken>());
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

    [Theory]
    [InlineData("What DC is the concentration save?")]
    [InlineData("explain grappling to me")]
    public async Task A_question_answered_without_a_tool_is_looked_up_and_asked_again(string question)
    {
        var queries = new List<string>();
        var client = new FakeChatClient { Replies = new Queue<string>(["I guess 8.", "DC 10 or half the damage."]) };
        var svc = CreateService(client, [Lookup("search_entities", queries), Lookup("ask_rules", queries)]);

        var turn = await Ask(svc, question);

        turn.Text.Should().Be("DC 10 or half the damage.");
        queries.Should().Equal(question, question);
        turn.ToolCalls.Select(c => c.Name).Should().Equal("search_entities", "ask_rules");
        turn.ToolCalls.Should().OnlyContain(c => c.ByApp && c.Result == "The books say so.");
        client.LastMessages!.Select(m => m.Text).Should().NotContain("I guess 8.");
        client.LastMessages!.SelectMany(m => m.Contents).OfType<FunctionResultContent>().Should().HaveCount(2);
    }

    [Theory]
    [InlineData("hi")]
    [InlineData("thanks, great session")]
    public async Task What_is_no_question_is_not_looked_up(string message)
    {
        var queries = new List<string>();
        var client = new FakeChatClient();

        var turn = await Ask(CreateService(client, [Lookup("search_entities", queries)]), message);

        turn.Text.Should().Be(client.Reply);
        queries.Should().BeEmpty();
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

    [Theory]
    [InlineData("""<tool_call>{"name": "ask_rules", "arguments": {"question": "a"}}</tool_call> again <tool_call>{"name": "ask_rules", "arguments": {"question": "a"}}</tool_call>""", 1)]
    [InlineData("""<tool_call>{not json}</tool_call>""", 0)]
    [InlineData("""I should call ask_rules.""", 0)]
    [InlineData("""<tool_call>{"name": "search_entities", "arguments": {"query": "x", "limit": 3}}</tool_call><tool_call>{"name": "ask_rules", "arguments": {"question": "y"}}</tool_call>""", 2)]
    public void Thought_tool_calls_are_parsed_once_each(string thinking, int expected) =>
        ThoughtToolCalls.Find(Thought(thinking)).Should().HaveCount(expected);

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

    [Fact]
    public async Task AskRulesTool_exposes_no_user_or_campaign_id_and_reaches_the_service()
    {
        var rag = Substitute.For<IRagRetrievalService>();
        rag.SearchAsync(Arg.Any<RetrievalQuery>(), Arg.Any<CancellationToken>())
            .Returns(new List<RetrievalResult>());
        var client = new FakeChatClient();
        var svc = CreateService(client, httpContextAccessor: AuthenticatedAs(42),
            rulesAdjudicationService: BuildRulesAdjudicationService(rag));

        await svc.SendAsync("rules?", false, CancellationToken.None);
        var tool = client.LastOptions!.Tools!.OfType<AIFunction>().Single(t => t.Name == "ask_rules");

        tool.JsonSchema.TryGetProperty("properties", out var props);
        props.TryGetProperty("userId", out _).Should().BeFalse();
        props.TryGetProperty("campaignId", out _).Should().BeFalse();

        rag.ClearReceivedCalls(); // SendAsync's own lookup already asked the rules once
        var result = await tool.InvokeAsync(
            ToArgs(new
            {
                question = "grapple while prone",
                ruleTopics = new[] { "grappling", "prone condition" },
            }),
            CancellationToken.None);
        var ruling = ((JsonElement)result!).Deserialize<RulesRulingResult>(tool.JsonSerializerOptions);
        ruling!.Passages.Should().BeEmpty(); // reached the service (empty rag → empty passages)
        ruling.Topics.Should().BeEmpty(); // topic passages are all in Passages; not sent twice
        await rag.Received(3).SearchAsync(Arg.Any<RetrievalQuery>(), Arg.Any<CancellationToken>()); // 2 topics + whole
    }


    [Fact]
    public async Task PlanDowntimeTool_exposes_no_user_or_campaign_id_and_reaches_the_service()
    {
        var rag = Substitute.For<IRagRetrievalService>();
        rag.SearchAsync(Arg.Any<RetrievalQuery>(), Arg.Any<CancellationToken>()).Returns(new List<RetrievalResult>());
        var client = new FakeChatClient();
        var svc = CreateService(client, httpContextAccessor: AuthenticatedAs(11), downtimeService: BuildDowntimeService(rag));

        await svc.SendAsync("downtime", false, CancellationToken.None);
        var tool = client.LastOptions!.Tools!.OfType<AIFunction>().Single(t => t.Name == "plan_downtime");

        tool.JsonSchema.TryGetProperty("properties", out var props);
        props.TryGetProperty("userId", out _).Should().BeFalse();
        props.TryGetProperty("campaignId", out _).Should().BeFalse();

        var result = await tool.InvokeAsync(ToArgs(new { activity = "craft plate armor" }), CancellationToken.None);
        var plan = ((JsonElement)result!).Deserialize<DowntimePlanResult>(tool.JsonSerializerOptions);
        plan!.Passages.Should().BeEmpty(); // reached the service (empty rag → empty passages)
    }

    [Fact]
    public async Task CalculateCraftingTool_exposes_no_user_or_campaign_id()
    {
        var client = new FakeChatClient();
        var svc = CreateService(client, httpContextAccessor: AuthenticatedAs(11));

        await svc.SendAsync("crafting", false, CancellationToken.None);
        var tool = client.LastOptions!.Tools!.OfType<AIFunction>().Single(t => t.Name == "calculate_crafting");

        tool.JsonSchema.TryGetProperty("properties", out var props);
        props.TryGetProperty("userId", out _).Should().BeFalse();
        props.TryGetProperty("campaignId", out _).Should().BeFalse();
    }

    [Fact]
    public async Task CalculateCraftingTool_guards_when_both_marketValue_and_rarity_supplied()
    {
        var client = new FakeChatClient();
        var svc = CreateService(client, httpContextAccessor: AuthenticatedAs(11));

        await svc.SendAsync("crafting", false, CancellationToken.None);
        var tool = client.LastOptions!.Tools!.OfType<AIFunction>().Single(t => t.Name == "calculate_crafting");

        var result = await tool.InvokeAsync(
            ToArgs(new { marketValue = (int?)1500, rarity = "rare", crafters = (int?)null }),
            CancellationToken.None);
        var error = ((JsonElement)result!).GetProperty("error").GetString();
        error.Should().Contain("exactly ONE");
    }

    [Fact]
    public async Task CalculateCraftingTool_guards_when_neither_marketValue_nor_rarity_supplied()
    {
        var client = new FakeChatClient();
        var svc = CreateService(client, httpContextAccessor: AuthenticatedAs(11));

        await svc.SendAsync("crafting", false, CancellationToken.None);
        var tool = client.LastOptions!.Tools!.OfType<AIFunction>().Single(t => t.Name == "calculate_crafting");

        var result = await tool.InvokeAsync(
            ToArgs(new { marketValue = (int?)null, rarity = (string?)null, crafters = (int?)null }),
            CancellationToken.None);
        var error = ((JsonElement)result!).GetProperty("error").GetString();
        error.Should().Contain("exactly ONE");
    }

    [Fact]
    public async Task CalculateCraftingTool_computes_nonmagical_numbers_and_citation()
    {
        var client = new FakeChatClient();
        var svc = CreateService(client, httpContextAccessor: AuthenticatedAs(11));

        await svc.SendAsync("crafting", false, CancellationToken.None);
        var tool = client.LastOptions!.Tools!.OfType<AIFunction>().Single(t => t.Name == "calculate_crafting");

        var result = await tool.InvokeAsync(
            ToArgs(new { marketValue = (int?)1500, rarity = (string?)null, crafters = (int?)null }),
            CancellationToken.None);
        var json = (JsonElement)result!;
        json.GetProperty("kind").GetString().Should().Be("nonmagical");
        json.GetProperty("materialsGp").GetInt32().Should().Be(750);
        json.GetProperty("totalWorkweeks").GetDouble().Should().Be(30);
        json.GetProperty("days").GetInt32().Should().Be(150);
        json.GetProperty("citation").GetString().Should().Contain("Crafting");
    }

    [Fact]
    public async Task CalculateCraftingTool_binds_when_optional_keys_are_omitted()
    {
        // Regression: the LLM sends only { "marketValue": 1500 } and omits the rarity/crafters
        // keys entirely. If those parameters lack C# defaults, AIFunctionFactory marks them
        // required and the omission fails argument binding (the "function error" the model then
        // narrates around while fabricating math). The other CalculateCrafting tests pass every
        // key explicitly, so they never exercise this path.
        var client = new FakeChatClient();
        var svc = CreateService(client, httpContextAccessor: AuthenticatedAs(11));

        await svc.SendAsync("crafting", false, CancellationToken.None);
        var tool = client.LastOptions!.Tools!.OfType<AIFunction>().Single(t => t.Name == "calculate_crafting");

        // Only the marketValue key is present — exactly what qwen3:8b emits for a nonmagical item.
        var result = await tool.InvokeAsync(ToArgs(new { marketValue = 1500 }), CancellationToken.None);
        var json = (JsonElement)result!;
        json.GetProperty("kind").GetString().Should().Be("nonmagical");
        json.GetProperty("materialsGp").GetInt32().Should().Be(750);
        json.GetProperty("totalWorkweeks").GetDouble().Should().Be(30);
        json.GetProperty("days").GetInt32().Should().Be(150);
    }

    [Fact]
    public async Task CalculateCraftingTool_binds_when_only_rarity_key_is_present()
    {
        // Companion to the omission regression: the magic-item branch when the model sends only
        // { "rarity": "rare" } and omits marketValue/crafters.
        var client = new FakeChatClient();
        var svc = CreateService(client, httpContextAccessor: AuthenticatedAs(11));

        await svc.SendAsync("crafting", false, CancellationToken.None);
        var tool = client.LastOptions!.Tools!.OfType<AIFunction>().Single(t => t.Name == "calculate_crafting");

        var result = await tool.InvokeAsync(ToArgs(new { rarity = "rare" }), CancellationToken.None);
        var json = (JsonElement)result!;
        json.GetProperty("kind").GetString().Should().Be("magic-item");
        json.GetProperty("workweeks").GetInt32().Should().Be(10);
        json.GetProperty("goldCostGp").GetInt32().Should().Be(2000);
    }

    [Fact]
    public async Task CalculateCraftingTool_computes_magic_item_numbers_and_citation()
    {
        var client = new FakeChatClient();
        var svc = CreateService(client, httpContextAccessor: AuthenticatedAs(11));

        await svc.SendAsync("crafting", false, CancellationToken.None);
        var tool = client.LastOptions!.Tools!.OfType<AIFunction>().Single(t => t.Name == "calculate_crafting");

        var result = await tool.InvokeAsync(
            ToArgs(new { marketValue = (int?)null, rarity = "rare", crafters = (int?)null }),
            CancellationToken.None);
        var json = (JsonElement)result!;
        json.GetProperty("kind").GetString().Should().Be("magic-item");
        json.GetProperty("workweeks").GetInt32().Should().Be(10);
        json.GetProperty("goldCostGp").GetInt32().Should().Be(2000);
        json.GetProperty("citation").GetString().Should().Contain("Crafting Magic Items");
    }

    [Fact]
    public async Task CalculateCraftingTool_guards_on_unknown_rarity()
    {
        var client = new FakeChatClient();
        var svc = CreateService(client, httpContextAccessor: AuthenticatedAs(11));

        await svc.SendAsync("crafting", false, CancellationToken.None);
        var tool = client.LastOptions!.Tools!.OfType<AIFunction>().Single(t => t.Name == "calculate_crafting");

        var result = await tool.InvokeAsync(
            ToArgs(new { marketValue = (int?)null, rarity = "bogus", crafters = (int?)null }),
            CancellationToken.None);
        var error = ((JsonElement)result!).GetProperty("error").GetString();
        error.Should().Contain("Unknown rarity");
    }

    [Fact]
    public async Task GenerateNpcTool_exposes_no_user_or_campaign_id_and_reaches_the_service()
    {
        var search = Substitute.For<IEntityRetrievalService>();
        search.SearchDiagnosticAsync(Arg.Any<EntitySearchQuery>(), Arg.Any<CancellationToken>())
            .Returns(new List<EntityDiagnosticResult>()); // no hit → not-in-corpus
        var client = new FakeChatClient();
        var svc = CreateService(client, httpContextAccessor: AuthenticatedAs(9),
            npcGenerationService: BuildNpcGenerationService(search));

        await svc.SendAsync("npc", false, CancellationToken.None);
        var tool = client.LastOptions!.Tools!.OfType<AIFunction>().Single(t => t.Name == "generate_npc");

        tool.JsonSchema.TryGetProperty("properties", out var props);
        props.TryGetProperty("userId", out _).Should().BeFalse();
        props.TryGetProperty("setting", out _).Should().BeTrue();   // optional setting lore (roadmap 43)
        props.TryGetProperty("campaignId", out _).Should().BeTrue();

        var result = await tool.InvokeAsync(
            ToArgs(new { concept = "a shifty dockworker", archetype = "Spy", maxCr = (double?)null }),
            CancellationToken.None);
        var npc = ((JsonElement)result!).Deserialize<GeneratedNpc>(tool.JsonSerializerOptions);
        npc!.ArchetypeInCorpus.Should().BeFalse();            // empty search → not-in-corpus (reached the service)
        npc.AvailableArchetypes.Should().NotBeEmpty();
    }

    [Fact]
    public async Task GenerateNpcPartyTool_exposes_a_single_theme_param_and_returns_a_grounded_ensemble()
    {
        var client = new FakeChatClient();
        var svc = CreateService(client, httpContextAccessor: AuthenticatedAs(9),
            npcGenerationService: BuildNpcGenerationService(EchoNpcSearch()));

        await svc.SendAsync("npc party", false, CancellationToken.None);
        var tool = client.LastOptions!.Tools!.OfType<AIFunction>().Single(t => t.Name == "generate_npc_party");

        tool.JsonSchema.TryGetProperty("properties", out var props);
        props.EnumerateObject().Select(p => p.Name).Should().BeEquivalentTo("theme", "setting", "campaignId");
        props.TryGetProperty("theme", out var themeSchema).Should().BeTrue();
        themeSchema.GetProperty("type").GetString().Should().Be("string");
        props.TryGetProperty("userId", out _).Should().BeFalse();

        var result = await tool.InvokeAsync(
            ToArgs(new { theme = "temple cult" }),
            CancellationToken.None);
        var party = ((JsonElement)result!).Deserialize<GeneratedNpcParty>(tool.JsonSerializerOptions);
        party!.Template.Should().Be("cult");
        party.Members[0].Role.Should().Be("high priest");
        party.Members[0].Npc.StatBlock!.Name.Should().Be("Cult Fanatic");
        party.Members.Should().OnlyContain(m => m.Npc.ArchetypeInCorpus);
    }

    [Fact]
    public async Task PrepSessionTool_reaches_the_service_and_exposes_no_userId()
    {
        var client = new FakeChatClient();
        var svc = CreateService(client, httpContextAccessor: AuthenticatedAs(42));
        await svc.SendAsync("prep", false, CancellationToken.None);
        var tool = client.LastOptions!.Tools!.OfType<AIFunction>().Single(t => t.Name == "prep_session");

        tool.JsonSchema.TryGetProperty("properties", out var props);
        props.TryGetProperty("userId", out _).Should().BeFalse();

        // With a NoOpDbFactory-backed campaign repo, the encounter sub-service's ownership fetch throws
        // (NotSupportedException) — proving prep_session routed campaignId/userId through to PrepForUserAsync.
        var act = () => tool.InvokeAsync(
            ToArgs(new { campaignId = 1L, theme = "Sharn intrigue", difficulty = "Medium", npcArchetype = "Spy" }),
            CancellationToken.None).AsTask();
        await act.Should().ThrowAsync<Exception>();
    }


    public static IEnumerable<object[]> NoReorderOptionalParams() =>
    [
        ["plan_level_up", "targetClass"],
        ["plan_level_up", "considerDip"],
        ["ask_setting_lore", "setting"],
        ["ask_setting_lore", "campaignId"],
        ["ask_rules", "ruleTopics"],
        ["generate_npc", "maxCr"],
        ["generate_npc", "setting"],
        ["generate_npc", "campaignId"],
        ["generate_npc_party", "setting"],
        ["generate_npc_party", "campaignId"],
        ["recommend_build", "targetLevel"],
    ];

    [Theory]
    [MemberData(nameof(NoReorderOptionalParams))]
    public async Task Optional_chat_tool_param_is_not_in_the_schema_required_set(
        string toolName, string paramName)
    {
        // AIFunctionFactory marks a parameter required unless it has a C# default value; a nullable
        // type is NOT enough. These params are documented-optional, so the model must be able to omit
        // them — i.e. they must be absent from the tool schema's `required` array.
        var client = new FakeChatClient();
        var svc = CreateService(client, httpContextAccessor: AuthenticatedAs(42));

        await svc.SendAsync("hello", false, CancellationToken.None);

        var tool = client.LastOptions!.Tools!.OfType<AIFunction>().Single(t => t.Name == toolName);
        var required = tool.JsonSchema.TryGetProperty("required", out var req)
            ? req.EnumerateArray().Select(e => e.GetString()).ToArray()
            : Array.Empty<string?>();
        required.Should().NotContain(paramName,
            $"{toolName}.{paramName} is optional and the model must be able to omit it");
    }

    public static IEnumerable<object[]> ReorderOptionalParams() =>
    [
        ["build_encounter", "campaignId"],
        ["build_encounter", "theme"],
        ["build_encounter", "maxCr"],
        ["build_encounter", "minCr"],
        ["prep_session", "difficulty"],
        ["rate_encounter", "campaignId"],
        ["rate_encounter", "partyLevels"],
    ];

    [Theory]
    [MemberData(nameof(ReorderOptionalParams))]
    public async Task Reordered_optional_chat_tool_param_is_not_in_the_schema_required_set(
        string toolName, string paramName)
    {
        var client = new FakeChatClient();
        var svc = CreateService(client, httpContextAccessor: AuthenticatedAs(42));

        await svc.SendAsync("hello", false, CancellationToken.None);

        var tool = client.LastOptions!.Tools!.OfType<AIFunction>().Single(t => t.Name == toolName);
        var required = tool.JsonSchema.TryGetProperty("required", out var req)
            ? req.EnumerateArray().Select(e => e.GetString()).ToArray()
            : Array.Empty<string?>();
        required.Should().NotContain(paramName);
    }

    [Fact]
    public async Task BuildEncounterTool_binds_when_the_model_omits_all_optional_params()
    {
        // Regression for the required-param binding bug: the model calls build_encounter with only the
        // required difficulty and OMITS campaignId/theme/maxCr/minCr. Binding must succeed and
        // reach EncounterDesignService's party-resolution guard (proving the tool ran), rather than
        // throwing a MEAI "missing required parameter" binding error.
        var client = new FakeChatClient();
        var svc = CreateService(client, httpContextAccessor: AuthenticatedAs(42));

        await svc.SendAsync("Build it", false, CancellationToken.None);
        var tool = client.LastOptions!.Tools!.OfType<AIFunction>().Single(t => t.Name == "build_encounter");

        var act = () => tool.InvokeAsync(
            ToArgs(new { difficulty = "Hard" }), CancellationToken.None).AsTask();

        await act.Should().ThrowAsync<ArgumentException>()
            .WithMessage("*supply campaignId or partyLevels*");
    }

    [Fact]
    public async Task RunTurnAsync_WithUserId_OffersPerUserTools()
    {
        var client = new FakeChatClient();
        var svc = CreateService(client);

        await svc.RunTurnAsync([new ChatMessage(ChatRole.User, "hi")], 7, false, CancellationToken.None);

        var names = client.LastOptions!.Tools!.Select(t => t.Name).ToList();
        names.Should().Contain("calculate_crafting").And.Contain("resolve_character_feature");
    }

    [Fact]
    public async Task RunTurnAsync_NullUser_OffersNoPerUserTools()
    {
        var client = new FakeChatClient();
        var svc = CreateService(client);

        await svc.RunTurnAsync([new ChatMessage(ChatRole.User, "hi")], null, false, CancellationToken.None);

        var names = client.LastOptions!.Tools!.Select(t => t.Name).ToList();
        names.Should().NotContain("calculate_crafting").And.NotContain("resolve_character_feature");
    }

    [Fact]
    public async Task RunTurnAsync_DoesNotTouchHistory()
    {
        var client = new FakeChatClient();
        var svc = CreateService(client);

        await svc.RunTurnAsync([new ChatMessage(ChatRole.User, "hi")], 7, false, CancellationToken.None);

        svc.History.Should().BeEmpty();
    }

    [Fact]
    public async Task RunTurnAsync_ReturnsTraceAndOfferedTools()
    {
        var client = new FakeChatClient
        {
            Response = new ChatResponse(
            [
                new ChatMessage(ChatRole.Assistant,
                    [new FunctionCallContent("c1", "search_dnd", new Dictionary<string, object?> { ["q"] = "x" })]),
                new ChatMessage(ChatRole.Tool, [new FunctionResultContent("c1", "found it")]),
                new ChatMessage(ChatRole.Assistant, "final answer"),
            ]),
        };
        var tools = new[] { AIFunctionFactory.Create(() => "", "search_dnd") };
        var svc = CreateService(client, tools);

        var result = await svc.RunTurnAsync(
            [new ChatMessage(ChatRole.User, "hi")], null, false, CancellationToken.None);

        result.ToolCalls.Should().ContainSingle(t => t.Name == "search_dnd" && t.Result == "found it");
        // The default router is disabled (pass-through), so the offered tools equal the input tools.
        result.OfferedTools.Should().Equal("search_dnd");
        result.Text.Should().Contain("final answer");
        result.LatencyMs.Should().BeGreaterThanOrEqualTo(0);
    }

    private sealed class ThrowingToolsProvider : IMcpToolsProvider
    {
        public Task<IReadOnlyList<AITool>> GetToolsAsync(CancellationToken ct = default) =>
            throw new InvalidOperationException("tools unavailable");
    }

    [Fact]
    public async Task SendAsync_ToolsProviderThrows_ReturnsFalseAndKeepsUserMessage()
    {
        var client = new FakeChatClient();
        var svc = CreateService(client, toolsProvider: new ThrowingToolsProvider());

        var ok = await svc.SendAsync("Hello", false, CancellationToken.None);

        ok.Should().BeFalse();
        svc.History.Should().ContainSingle();
        svc.History[0].Role.Should().Be(ChatRole.User);
        svc.History[0].Text.Should().Be("Hello");
        svc.History.Should().NotContain(m => m.Role == ChatRole.Assistant);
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
    public async Task Book_question_has_no_sources()
    {
        var svc = CreateService(new FakeChatClient(), bookVersions: new FakeBookVersions(ShadarKai));

        var turn = await Ask(svc, "What traits do shadar-kai have?");
        turn.Sources.Should().BeNullOrEmpty();

        (await svc.SendAsync("What traits do shadar-kai have?", false, CancellationToken.None)).Should().BeTrue();
        ChatSources.Of(svc.History[^1]).Should().BeEmpty();
    }

    [Fact]
    public async Task Answers_normally_when_the_question_names_a_book()
    {
        var client = new FakeChatClient();
        var svc = CreateService(client, bookVersions: new FakeBookVersions(ShadarKai));

        var turn = await Ask(svc, "What traits do shadar-kai have in Tome of Foes?");

        client.LastMessages.Should().NotBeNull();
        turn.AskedBooks.Should().BeNullOrEmpty();
    }

    [Fact]
    public async Task Answers_normally_when_an_earlier_user_message_named_a_book()
    {
        var client = new FakeChatClient();
        var svc = CreateService(client, bookVersions: new FakeBookVersions(ShadarKai));

        var turn = await Ask(svc, "I play from Tome of Foes", "Nice.", "What traits do shadar-kai have?");

        client.LastMessages.Should().NotBeNull();
        turn.AskedBooks.Should().BeNullOrEmpty();
    }

    [Fact]
    public async Task Does_not_ask_twice_in_a_row()
    {
        var client = new FakeChatClient();
        var svc = CreateService(client, bookVersions: new FakeBookVersions(ShadarKai));

        var turn = await Ask(svc, "What traits do shadar-kai have?", ShadarKaiQuestion, "either");

        client.LastMessages.Should().NotBeNull();
        turn.AskedBooks.Should().BeNullOrEmpty();
    }

    [Fact]
    public async Task AskWhichBook_SkipsWhenOnlyEditionsDiffer()
    {
        var client = new FakeChatClient();
        var svc = CreateService(client, bookVersions: new FakeBookVersions(
        [
            new EntityVersion("phb14.spell.x", "X", "PHB"),
            new EntityVersion("phb24.spell.x", "X", "XPHB"),
        ]));

        var turn = await Ask(svc, "What does X do?");

        client.LastMessages.Should().NotBeNull();
        turn.AskedBooks.Should().BeNullOrEmpty();
    }

    [Fact]
    public async Task AskWhichBook_StillAsksSameEditionBooks()
    {
        var svc = CreateService(new FakeChatClient(), bookVersions: new FakeBookVersions(ShadarKai));

        var turn = await Ask(svc, "What traits do shadar-kai have?");

        turn.AskedBooks.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task AskWhichBook_2024Chat_FiltersOut2014Pair()
    {
        var client = new FakeChatClient();
        var svc = CreateService(client, bookVersions: new FakeBookVersions(ShadarKai));

        var turn = await Ask(svc, "We play the 2024 rules", "Nice.", "What traits do shadar-kai have?");

        client.LastMessages.Should().NotBeNull();
        turn.AskedBooks.Should().BeNullOrEmpty();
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
    public async Task RunTurn_AddsEditionNote_2014ByDefault()
    {
        var client = new FakeChatClient();
        var svc = CreateService(client);

        await Ask(svc, "What does Fireball do?");

        client.LastMessages!.Where(m => m.Role == ChatRole.System).Select(m => m.Text)
            .Should().Contain(ChatEdition.Note(DndMcpAICsharpFun.Domain.DndVersion.Edition2014));
    }

    [Fact]
    public async Task RunTurn_AddsEditionNote_2024WhenNamed()
    {
        var client = new FakeChatClient();
        var svc = CreateService(client);

        await Ask(svc, "How does Flurry of Blows work in the 2024 rules?");

        var systems = client.LastMessages!.Where(m => m.Role == ChatRole.System).Select(m => m.Text).ToList();
        systems.Should().Contain(ChatEdition.Note(DndMcpAICsharpFun.Domain.DndVersion.Edition2024));
        systems.Should().NotContain(ChatEdition.Note(DndMcpAICsharpFun.Domain.DndVersion.Edition2014));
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
    public async Task GenerateNpcTool_passes_the_chats_edition()
    {
        var editions = new List<string?>();
        var tool = await ToolIn2024Async("generate_npc", BuildNpcGenerationService(EditionCapturingSearch(editions)));

        await tool.InvokeAsync(ToArgs(new { concept = "x", archetype = "Spy", maxCr = (double?)null }), CancellationToken.None);

        editions.Should().NotBeEmpty().And.OnlyContain(e => e == "Edition2024");
    }

    [Fact]
    public async Task GenerateNpcPartyTool_passes_the_chats_edition()
    {
        var editions = new List<string?>();
        var tool = await ToolIn2024Async("generate_npc_party", BuildNpcGenerationService(EditionCapturingSearch(editions)));

        await tool.InvokeAsync(ToArgs(new { theme = "temple cult" }), CancellationToken.None);

        editions.Should().NotBeEmpty().And.OnlyContain(e => e == "Edition2024");
    }

    [Fact]
    public async Task RecommendBuildTool_passes_the_chats_edition()
    {
        var editions = new List<string?>();
        var tool = await ToolIn2024Async("recommend_build",
            recommender: BuildBuildRecommenderService(EditionCapturingSearch(editions)));

        await tool.InvokeAsync(ToArgs(new { className = "Fighter", concept = "tank", targetLevel = (int?)null }), CancellationToken.None);

        editions.Should().NotBeEmpty().And.OnlyContain(e => e == "Edition2024");
    }

    [Fact]
    public async Task MulticlassPrerequisitesTool_without_a_hero_uses_the_chats_edition()
    {
        var tool = await ToolIn2024Async("multiclass_prerequisites");

        var result = await tool.InvokeAsync(ToArgs(new { heroSnapshotId = 0L, targetClass = "Artificer" }), CancellationToken.None);

        result!.ToString().Should().Contain("aren't in the books on file");
    }

    [Fact]
    public async Task CalculateCraftingTool_2024_nonmagical_uses_the_2024_maths_and_cites_the_PHB_2024()
    {
        var tool = await ToolIn2024Async("calculate_crafting");

        var json = (JsonElement)(await tool.InvokeAsync(ToArgs(new { marketValue = 1000, crafters = (int?)null }), CancellationToken.None))!;

        var expected = DndMcpAICsharpFun.Features.Crafting.CraftingMath.CraftNonmagical2024(1000);
        json.GetProperty("kind").GetString().Should().Be("nonmagical");
        json.GetProperty("materialsGp").GetInt32().Should().Be(expected.MaterialsGp).And.Be(500);
        json.GetProperty("days").GetInt32().Should().Be(expected.Days).And.Be(100);
        json.GetProperty("crafters").GetInt32().Should().Be(1);
        json.GetProperty("citation").GetString().Should().Be("Player's Handbook (2024) — Crafting Nonmagical Items");
        json.TryGetProperty("note", out _).Should().BeFalse();
    }

    [Fact]
    public async Task CalculateCraftingTool_2024_nonmagical_reports_the_two_crafter_cap()
    {
        var tool = await ToolIn2024Async("calculate_crafting");

        var json = (JsonElement)(await tool.InvokeAsync(ToArgs(new { marketValue = 1000, crafters = 5 }), CancellationToken.None))!;

        json.GetProperty("crafters").GetInt32().Should().Be(2);
        json.GetProperty("days").GetInt32().Should().Be(50);
        json.GetProperty("note").GetString().Should().Be(
            "Normally only one other character can assist (PHB 2024); the DM may allow more.");
    }

    [Fact]
    public async Task CalculateCraftingTool_2024_magic_item_uses_the_DMG_2024_table()
    {
        var tool = await ToolIn2024Async("calculate_crafting");

        var json = (JsonElement)(await tool.InvokeAsync(ToArgs(new { rarity = "rare" }), CancellationToken.None))!;

        json.GetProperty("kind").GetString().Should().Be("magic-item");
        json.GetProperty("rarity").GetString().Should().Be("Rare");
        json.GetProperty("days").GetInt32().Should().Be(50);
        json.GetProperty("goldCostGp").GetInt32().Should().Be(2000);
        json.GetProperty("citation").GetString().Should().Be("Dungeon Master's Guide (2024) — Crafting Magic Items");
        json.GetProperty("note").GetString().Should().Be(
            "Consumable items other than Spell Scrolls take half the time and cost (DMG 2024).");
    }

    [Fact]
    public async Task CalculateCraftingTool_2014_output_has_no_note()
    {
        var client = new FakeChatClient();
        var svc = CreateService(client, httpContextAccessor: AuthenticatedAs(9));
        await svc.SendAsync("crafting", false, CancellationToken.None);
        var tool = client.LastOptions!.Tools!.OfType<AIFunction>().Single(t => t.Name == "calculate_crafting");

        var json = (JsonElement)(await tool.InvokeAsync(ToArgs(new { rarity = "rare" }), CancellationToken.None))!;

        json.TryGetProperty("note", out _).Should().BeFalse();
        json.GetProperty("citation").GetString().Should().Be("Xanathar's Guide to Everything — Crafting Magic Items");
    }

    [Fact]
    public async Task Companion_tool_names_and_parameters_are_unchanged()
    {
        var client = new FakeChatClient();
        var svc = CreateService(client, httpContextAccessor: AuthenticatedAs(9));
        await svc.SendAsync("hello", false, CancellationToken.None);
        var tools = client.LastOptions!.Tools!.OfType<AIFunction>().ToDictionary(t => t.Name);

        string[] Params(string n) => tools[n].JsonSchema.GetProperty("properties").EnumerateObject().Select(p => p.Name).ToArray();

        Params("calculate_crafting").Should().BeEquivalentTo("marketValue", "rarity", "crafters");
        Params("generate_npc").Should().BeEquivalentTo("concept", "archetype", "maxCr", "setting", "campaignId");
        Params("generate_npc_party").Should().BeEquivalentTo("theme", "setting", "campaignId");
        Params("recommend_build").Should().BeEquivalentTo("className", "concept", "targetLevel");
        Params("multiclass_prerequisites").Should().BeEquivalentTo("heroSnapshotId", "targetClass");
    }
}