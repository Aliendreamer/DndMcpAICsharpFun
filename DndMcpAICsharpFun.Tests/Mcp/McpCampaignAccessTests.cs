using System.Text.Json;

using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Auth;
using DndMcpAICsharpFun.Features.CharacterAdvice;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Encounters;
using DndMcpAICsharpFun.Features.Lore;
using DndMcpAICsharpFun.Features.Mcp;
using DndMcpAICsharpFun.Features.Npc;
using DndMcpAICsharpFun.Features.Retrieval;
using DndMcpAICsharpFun.Features.Retrieval.Entities;
using DndMcpAICsharpFun.Features.SessionPrep;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;

using NSubstitute;

using ZiggyCreatures.Caching.Fusion;

namespace DndMcpAICsharpFun.Tests.Mcp;

/// <summary>Campaign and hero ids reach MCP tools and chat only through the campaign access gate.</summary>
[Collection("postgres")]
public sealed class McpCampaignAccessTests(PostgresFixture pg) : IAsyncLifetime
{
    private const string Shared = "shared-secret";

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private CampaignRepository _campaigns = null!;
    private HeroRepository _heroes = null!;
    private McpApiKeyRepository _keys = null!;
    private long _owner, _coDm, _player, _player2, _viewer, _stranger;
    private long _campaign;

    public async ValueTask InitializeAsync()
    {
        await pg.ResetAsync();
        var db = new TestDb(pg);
        _campaigns = new CampaignRepository(db, TimeProvider.System, pg.Gate);
        _heroes = new HeroRepository(db, TimeProvider.System, pg.Gate);
        _keys = new McpApiKeyRepository(db, TimeProvider.System, pg.Session);
        var users = new UserRepository(db, TimeProvider.System);
        _owner = await users.CreateAsync("owner", Ct);
        _coDm = await users.CreateAsync("codm", Ct);
        _player = await users.CreateAsync("player", Ct);
        _player2 = await users.CreateAsync("player2", Ct);
        _viewer = await users.CreateAsync("viewer", Ct);
        _stranger = await users.CreateAsync("stranger", Ct);
        _campaign = await pg.CampaignAsync(_owner, "Table", DndVersion.Edition2024);
        await pg.MemberAsync(_campaign, _coDm, CampaignRole.CoDm);
        await pg.MemberAsync(_campaign, _player, CampaignRole.Player);
        await pg.MemberAsync(_campaign, _player2, CampaignRole.Player);
        await pg.MemberAsync(_campaign, _viewer, CampaignRole.Viewer);
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private async Task<long> SeedHeroAsync(long userId, int level)
    {
        var owner = await pg.FreePlayerAsync(_campaign, userId);
        await using var db = pg.NewContext();
        var hero = new Hero(0, _campaign, $"Hero{userId}", DateTime.UtcNow) { UserId = owner };
        db.Heroes.Add(hero);
        await db.SaveChangesAsync(Ct);
        var sheet = new CharacterSheet { Classes = [new ClassLevel { Class = "Fighter", Subclass = "", Level = level }] };
        var snap = new HeroSnapshot(0, hero.Id, 1, "L", level, DateTime.UtcNow, sheet);
        db.HeroSnapshots.Add(snap);
        await db.SaveChangesAsync(Ct);
        return snap.Id;
    }

    private sealed class EmptyMonsterSource : IEncounterMonsterSource
    {
        public Task<IReadOnlyList<MonsterRef>> FindAsync(
            DndVersion ed, double crGte, double crLte, string? theme, bool srdOnly, int limit, CancellationToken ct, string? environment = null) =>
            Task.FromResult<IReadOnlyList<MonsterRef>>([]);
    }

    private EncounterDesignService Encounters()
    {
        var assessor = new EncounterAssessor();
        return new EncounterDesignService(
            assessor, new EncounterGenerator(new EmptyMonsterSource(), assessor), _heroes, _campaigns,
            Substitute.For<IEntityRetrievalService>());
    }

    private SessionPrepService Prep()
    {
        var rag = Substitute.For<IRagRetrievalService>();
        rag.SearchAsync(Arg.Any<RetrievalQuery>(), Arg.Any<CancellationToken>()).Returns(new List<RetrievalResult>());
        return new SessionPrepService(
            Encounters(), new NpcGenerationService(Substitute.For<IEntityRetrievalService>()),
            new SettingLoreService(_campaigns, rag), _campaigns);
    }

    [Fact]
    public async Task Each_role_gets_from_a_campaign_and_its_heroes_only_what_it_may()
    {
        // The party-levels part counts the heroes, so it runs before the others seed theirs.
        await Player_build_encounter_uses_party_levels();
        await Viewer_campaign_is_rejected();
        await Player_prep_session_rejected();
        await CoDm_prep_session_allowed();
        await CoDm_critiques_player_hero();
        await Player_cannot_critique_other_player_hero();
        await Edition_from_member_campaign();
        await Personal_key_sees_its_campaign_through_a_tool();
    }

    // ---- through an MCP tool call ---------------------------------------------------------------------------

    private sealed class EditionProbeTools(CampaignRepository campaigns) : ICompanionTools
    {
        public IReadOnlyList<AITool> CompanionTools(long userId, DndVersion edition, bool explicitEdition = false) =>
        [
            AIFunctionFactory.Create(
                async (long? campaignId = null) =>
                {
                    var campaign = campaignId is { } id ? await campaigns.GetForChatAsync(id, userId) : null;
                    return $"edition={edition} campaign={campaign?.Name ?? "none"}";
                },
                name: "build_encounter", description: "probe"),
        ];
    }

    private async Task Personal_key_sees_its_campaign_through_a_tool()
    {
        string plain;
        using (pg.Session.RunAsUser(_player))
            plain = (await _keys.CreateAsync(_player, "laptop")).Plaintext;
        using var host = await BuildHostAsync();
        var http = host.GetTestClient();
        var transport = new HttpClientTransport(
            new HttpClientTransportOptions
            {
                Endpoint = new Uri("http://localhost/mcp"),
                AdditionalHeaders = new Dictionary<string, string> { ["X-Mcp-Api-Key"] = plain },
            },
            http, ownsHttpClient: false);
        await using var client = await McpClient.CreateAsync(transport, cancellationToken: Ct);

        var r = await client.CallToolAsync("build_encounter", new Dictionary<string, object?> { ["campaignId"] = _campaign }, cancellationToken: Ct);

        r.IsError.Should().NotBe(true);
        string.Concat(r.Content.OfType<TextContentBlock>().Select(c => c.Text))
            .Should().Contain("edition=Edition2024 campaign=Table");
    }

    private async Task<IHost> BuildHostAsync()
    {
        var host = new HostBuilder()
            .ConfigureWebHost(web => web
                .UseTestServer()
                .ConfigureServices(s =>
                {
                    s.AddRouting();
                    s.AddSingleton(_keys);
                    s.AddSingleton(pg.Session);
                    s.AddSingleton(new UserStatusCache(new UserRepository(new TestDb(pg), TimeProvider.System), new FusionCache(new FusionCacheOptions())));
                    s.AddSingleton(TimeProvider.System);
                    s.AddSingleton(_campaigns);
                    s.AddSingleton(_heroes);
                    s.AddSingleton(Options.Create(new McpOptions { ApiKey = Shared }));
                    s.AddSingleton<McpEditionRules>();
                    s.AddSingleton<ICompanionTools>(new EditionProbeTools(_campaigns));
                    s.AddHttpContextAccessor();
                    s.AddScoped<IMcpCaller, McpCaller>();
                    s.AddScoped<McpRequestEdition>();
                    s.AddMcpServer().WithHttpTransport().WithTools<ParityLookupTools>().AddCallerSurface();
                })
                .Configure(app =>
                {
                    app.UseMiddleware<McpAuthMiddleware>();
                    app.UseMiddleware<DndMcpAICsharpFun.Infrastructure.Persistence.DbSession.DbSessionMiddleware>();
                    app.UseRouting();
                    app.UseEndpoints(e => e.MapMcp("/mcp"));
                }))
            .Build();
        await host.StartAsync(Ct);
        return host;
    }

    // ---- editions and encounters ----------------------------------------------------------------------------

    private async Task Edition_from_member_campaign()
    {
        var rules = new McpEditionRules(_campaigns, _heroes);
        var args = new Dictionary<string, JsonElement> { ["campaignId"] = JsonSerializer.SerializeToElement(_campaign) };

        async Task<(DndVersion? Edition, string? Error)> Resolve(long user)
        {
            using var _ = pg.Session.RunAsUser(user);
            return await rules.ResolveAsync("build_encounter", args, user, Ct) switch
            {
                ResolvedEdition e => (e.Edition, null),
                NoEdition => (null, null),
                EditionError e => (null, e.Message),
            };
        }

        (await Resolve(_player)).Edition.Should().Be(DndVersion.Edition2024);

        // An explicit edition still wins over the campaign's.
        args["edition"] = JsonSerializer.SerializeToElement("2014");
        (await Resolve(_player)).Edition.Should().Be(DndVersion.Edition2014);

        // A viewer gets no edition from it, so the required tool errors.
        args.Remove("edition");
        (await Resolve(_viewer)).Error.Should().Be(McpEditionRules.RequiredError);
    }

    private async Task Player_build_encounter_uses_party_levels()
    {
        await SeedHeroAsync(_owner, 5);
        await SeedHeroAsync(_player2, 3);

        using var _ = pg.Session.RunAsUser(_player);
        var built = await Encounters().BuildForUserAsync(
            _player, _campaign, null, Difficulty.Medium, DndVersion.Edition2024, null, null, null, Ct);

        built.PartyLevels.Should().BeEquivalentTo([5, 3]);
    }

    private async Task Viewer_campaign_is_rejected()
    {
        await SeedHeroAsync(_owner, 5);

        using (pg.Session.RunAsUser(_viewer))
            await FluentActions.Awaiting(() => Encounters().BuildForUserAsync(
                    _viewer, _campaign, null, Difficulty.Medium, DndVersion.Edition2024, null, null, null, Ct))
                .Should().ThrowAsync<UnauthorizedAccessException>().WithMessage("Campaign not found or not available to the caller.");
        using (pg.Session.RunAsUser(_stranger))
            await FluentActions.Awaiting(() => Encounters().BuildForUserAsync(
                    _stranger, _campaign, null, Difficulty.Medium, DndVersion.Edition2024, null, null, null, Ct))
                .Should().ThrowAsync<UnauthorizedAccessException>();
        using (pg.Session.RunAsUser(_viewer))
            (await _campaigns.GetForChatAsync(_campaign, _viewer)).Should().BeNull();
    }

    // ---- session prep ---------------------------------------------------------------------------------------

    private async Task Player_prep_session_rejected()
    {
        await SeedHeroAsync(_owner, 5);

        using var _ = pg.Session.RunAsUser(_player);
        await FluentActions.Awaiting(() => Prep().PrepForUserAsync(
                _player, _campaign, "x", Difficulty.Medium, "Spy", DndVersion.Edition2024, Ct))
            .Should().ThrowAsync<UnauthorizedAccessException>();
    }

    private async Task CoDm_prep_session_allowed()
    {
        await SeedHeroAsync(_owner, 5);

        using var _ = pg.Session.RunAsUser(_coDm);
        var packet = await Prep().PrepForUserAsync(
            _coDm, _campaign, "x", Difficulty.Medium, "Spy", DndVersion.Edition2024, Ct);

        packet.Should().NotBeNull();
    }

    // ---- hero snapshots -------------------------------------------------------------------------------------

    private BuildCritiqueService Critique() => new(_heroes, Substitute.For<IEntityRetrievalService>());

    private async Task CoDm_critiques_player_hero()
    {
        var snap = await SeedHeroAsync(_player, 3);

        using var _ = pg.Session.RunAsUser(_coDm);
        var critique = await Critique().CritiqueForUserAsync(snap, _coDm, Ct);

        critique.HeroSnapshotId.Should().Be(snap);
    }

    private async Task Player_cannot_critique_other_player_hero()
    {
        var snap = await SeedHeroAsync(_player2, 3);

        using var _ = pg.Session.RunAsUser(_player);
        await FluentActions.Awaiting(() => Critique().CritiqueForUserAsync(snap, _player, Ct))
            .Should().ThrowAsync<UnauthorizedAccessException>()
            .WithMessage("Hero snapshot not found or not owned by the caller.");
    }
}