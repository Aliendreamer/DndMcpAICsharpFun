using System.ComponentModel;
using System.Net;
using System.Text;
using System.Text.Json;

using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Auth;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Mcp;
using DndMcpAICsharpFun.Tests.Chat;
using DndMcpAICsharpFun.Tests.Persistence;
using DndMcpAICsharpFun.Tests.TestDoubles;

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;

using ZiggyCreatures.Caching.Fusion;

namespace DndMcpAICsharpFun.Tests.Mcp;

/// <summary>The six lookup tools, as registered on the real server, with trivial bodies.</summary>
[McpServerToolType]
public sealed class ParityLookupTools
{
    [McpServerTool(Name = "search_dnd"), Description("lookup")]
    public string search_dnd(string query, string? edition = null) => $"search_dnd edition={edition ?? "none"}";

    [McpServerTool(Name = "search_entities"), Description("lookup")]
    public string search_entities(string query, string? edition = null) => $"search_entities edition={edition ?? "none"}";

    [McpServerTool(Name = "list_entities"), Description("lookup")]
    public string list_entities(string? type = null) => "list_entities";

    [McpServerTool(Name = "get_entity"), Description("lookup")]
    public string get_entity(string id) => "get_entity";

    [McpServerTool(Name = "search_lore"), Description("lookup")]
    public string search_lore(string query, string? edition = null) => $"search_lore edition={edition ?? "none"}";

    [McpServerTool(Name = "search_web"), Description("lookup")]
    public string search_web(string query) => "search_web";
}

/// <summary>The chat's real companion functions (real names and schemas), wrapped so a call is recorded, not run.</summary>
public sealed class RecordingCompanionTools(IReadOnlyList<AIFunction> real) : ICompanionTools
{
    public List<(string Tool, long UserId, DndVersion Edition, string Args)> Calls { get; } = [];

    public List<bool> ExplicitFlags { get; } = [];

    public IReadOnlyList<AITool> CompanionTools(long userId, DndVersion edition, bool explicitEdition = false)
    {
        ExplicitFlags.Add(explicitEdition);
        return real.Select(f => (AITool)new Recording(f, userId, edition, Calls)).ToList();
    }

    private sealed class Recording(
        AIFunction inner, long userId, DndVersion edition,
        List<(string Tool, long UserId, DndVersion Edition, string Args)> calls) : DelegatingAIFunction(inner)
    {
        protected override ValueTask<object?> InvokeCoreAsync(AIFunctionArguments arguments, CancellationToken ct)
        {
            var args = JsonSerializer.Serialize(arguments.ToDictionary(kv => kv.Key, kv => kv.Value));
            calls.Add((Name, userId, edition, args));
            return new ValueTask<object?>($"ran {Name} uid={userId} edition={edition} args={args}");
        }
    }
}

[Collection("postgres")]
public sealed class McpParityTests(PostgresFixture pg) : IAsyncLifetime
{
    private const string Shared = "shared-secret";
    private const string Header = "X-Mcp-Api-Key";
    private static readonly string[] LookupNames =
        ["search_dnd", "search_entities", "list_entities", "get_entity", "search_lore", "search_web"];

    private McpApiKeyRepository _keys = null!;
    private CampaignRepository _campaigns = null!;
    private HeroRepository _heroes = null!;
    private long _alice;
    private long _bob;
    private string _alicePlain = "";
    private IHost _host = null!;
    private HttpClient _http = null!;
    private RecordingCompanionTools _companion = null!;
    private List<AIFunction> _chatCompanion = null!;

    public async ValueTask InitializeAsync()
    {
        await pg.ResetAsync();
        var db = new TestDb(pg);
        _keys = new McpApiKeyRepository(db, TimeProvider.System, pg.Session);
        _campaigns = new CampaignRepository(db, TimeProvider.System, pg.Gate);
        _heroes = new HeroRepository(db, TimeProvider.System, pg.Gate);
        var users = new UserRepository(db, TimeProvider.System);
        _alice = await users.CreateAsync("alice");
        _bob = await users.CreateAsync("bob");
        using (pg.Session.RunAsUser(_alice))
            _alicePlain = (await _keys.CreateAsync(_alice, "laptop")).Plaintext;

        _chatCompanion = await ChatCompanionFunctionsAsync();
        _companion = new RecordingCompanionTools(_chatCompanion);
        _host = await BuildHostAsync();
        _http = _host.GetTestClient();
    }

    public async ValueTask DisposeAsync()
    {
        _http.Dispose();
        await _host.StopAsync();
        _host.Dispose();
    }

    // The tools the chat itself offers a signed-in user, minus the six lookups.
    private static async Task<List<AIFunction>> ChatCompanionFunctionsAsync()
    {
        var client = new FakeChatClient();
        using var tests = new DndChatServiceTests();
        var svc = tests.CreateService(
            client,
            tools: LookupNames.Select(n => (AITool)AIFunctionFactory.Create((string query) => query, n, "x")).ToList());
        await svc.RunTurnAsync([new ChatMessage(ChatRole.User, "hi")], 7L, true, CancellationToken.None);
        return client.LastOptions!.Tools!.OfType<AIFunction>().Where(t => !LookupNames.Contains(t.Name)).ToList();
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
                    s.AddSingleton<ICompanionTools>(_companion);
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
        await host.StartAsync();
        return host;
    }

    private async Task<McpClient> ConnectAsync(string key)
    {
        var transport = new HttpClientTransport(
            new HttpClientTransportOptions
            {
                Endpoint = new Uri("http://localhost/mcp"),
                AdditionalHeaders = new Dictionary<string, string> { [Header] = key },
            },
            _http, ownsHttpClient: false);
        return await McpClient.CreateAsync(transport);
    }

    private static string Text(CallToolResult r) => string.Concat(r.Content.OfType<TextContentBlock>().Select(c => c.Text));

    private static Task<CallToolResult> CallAsync(McpClient c, string tool, Dictionary<string, object?> args) =>
        c.CallToolAsync(tool, args).AsTask();

    private static bool IsRequired(JsonElement schema, string property) =>
        schema.TryGetProperty("required", out var req) && req.EnumerateArray().Any(e => e.GetString() == property);

    // One host and one database for each group; the recorded calls are cleared between its parts.

    [Fact]
    public async Task Each_caller_is_listed_its_own_tools_with_the_chats_schemas_plus_edition()
    {
        await SharedKey_ListsExactlyTheSixLookupTools_UnchangedSchemas();
        await ListingForAPersonalKey_DoesNotLeakIntoTheSharedKeyListing();
        await PersonalKey_ListsSixPlusFourteen_EditionRequiredOnRequiredToolsOnly();
        EveryChatTool_IsClassifiedExactlyOnce();
        await EveryChatCompanionTool_IsListedForAUserCaller_WithTheChatsSchemaPlusEdition();
    }

    [Fact]
    public async Task A_call_needs_an_edition_where_the_tool_does_and_the_shared_key_runs_no_companion_tool()
    {
        foreach (var part in new Func<Task>[]
        {
            AskRules_WithoutEdition_IsTheRequiredError,
            AskRules_With2024_RunsAsTheKeysUser_In2024,
            NumericEdition_IsTheAllowedValuesError,
            SharedKey_CallingACompanionTool_IsUnknownTool_AndNothingRuns,
            SharedKey_CallingACompanionToolOverRawHttp_NeverRunsIt,
            AskSettingLore_WithoutEdition_Runs,
            PlanDowntime_WithoutEdition_Runs,
            LookupTool_ForAUser_WithoutEdition_IsTheRequiredError_AndWithEditionGetsIt,
            LookupTool_ForTheSharedKey_StaysExactlyAsToday,
            GetEntity_ForAUser_AcceptsAnOptionalEdition,
        })
        {
            _companion.Calls.Clear();
            await part();
        }
    }

    [Fact]
    public async Task An_edition_is_taken_only_from_the_callers_own_campaign_or_hero_and_a_named_one_wins()
    {
        foreach (var part in new Func<Task>[]
        {
            BuildEncounter_OwnCampaign_NoEdition_UsesCampaignsEdition,
            BuildEncounter_AnotherUsersCampaign_NoEdition_IsTheRequiredError,
            CritiqueBuild_AnotherUsersSnapshot_NoEdition_DoesNotLeakTheirCampaignEdition,
            CritiqueBuild_OwnSnapshot_NoEdition_UsesItsCampaignsEdition,
            BuildEncounter_ExplicitEdition_WinsOverTheOwnedCampaignsEdition,
            BuildEncounter_NoEdition_CampaignFillsIt_AndIsNotMarkedExplicit,
        })
        {
            _companion.Calls.Clear();
            await part();
        }
    }

    [Fact]
    public async Task Every_request_runs_as_the_caller_of_its_own_key_and_a_revoked_key_is_401_at_once()
    {
        await EachRequest_RunsAsTheCallerOfItsOwnKey_NeverAnEarlierRequestsCaller();
        _companion.Calls.Clear();
        await StatelessRequests_ReadTheCurrentRequestsCaller_AndRevocationIs401OnTheNextRequest();
    }

    // ---- listing -------------------------------------------------------------------------------------------

    private async Task SharedKey_ListsExactlyTheSixLookupTools_UnchangedSchemas()
    {
        await using var client = await ConnectAsync(Shared);

        var tools = await client.ListToolsAsync(cancellationToken: TestContext.Current.CancellationToken);

        tools.Select(t => t.Name).Should().BeEquivalentTo(LookupNames);
        tools.Single(t => t.Name == "search_dnd").ProtocolTool.InputSchema.GetRawText()
            .Should().NotContain("\"enum\"").And.NotContain("\"required\":[\"query\",\"edition\"]");
    }

    private async Task PersonalKey_ListsSixPlusFourteen_EditionRequiredOnRequiredToolsOnly()
    {
        await using var client = await ConnectAsync(_alicePlain);

        var tools = await client.ListToolsAsync(cancellationToken: TestContext.Current.CancellationToken);

        tools.Should().HaveCount(6 + 14);
        foreach (var t in tools)
        {
            var schema = t.ProtocolTool.InputSchema;
            schema.GetProperty("properties").TryGetProperty("edition", out var ed).Should().BeTrue(t.Name);
            {
                ed.GetProperty("type").GetString().Should().Be("string", t.Name);
                ed.GetProperty("enum").EnumerateArray().Select(e => e.GetString()).Should().Equal("2014", "2024");
            }
            IsRequired(schema, "edition").Should().Be(McpEditionRules.Required.Contains(t.Name), t.Name);
        }
        tools.Where(t => McpEditionRules.Optional.Contains(t.Name))
            .Should().OnlyContain(t => !IsRequired(t.ProtocolTool.InputSchema, "edition"));
    }

    private async Task ListingForAPersonalKey_DoesNotLeakIntoTheSharedKeyListing()
    {
        await using (var user = await ConnectAsync(_alicePlain)) { await user.ListToolsAsync(cancellationToken: TestContext.Current.CancellationToken); }
        await using var shared = await ConnectAsync(Shared);

        var tools = await shared.ListToolsAsync(cancellationToken: TestContext.Current.CancellationToken);

        tools.Should().HaveCount(6);
        tools.Single(t => t.Name == "search_dnd").ProtocolTool.InputSchema.GetProperty("properties")
            .GetProperty("edition").TryGetProperty("enum", out _).Should().BeFalse();
        IsRequired(tools.Single(t => t.Name == "search_dnd").ProtocolTool.InputSchema, "edition").Should().BeFalse();
    }

    // ---- classification / parity guards ---------------------------------------------------------------------

    private void EveryChatTool_IsClassifiedExactlyOnce()
    {
        var all = McpEditionRules.Required.Concat(McpEditionRules.Optional).ToList();
        all.Should().OnlyHaveUniqueItems();
        foreach (var fn in _chatCompanion)
            all.Should().Contain(fn.Name, $"chat tool {fn.Name} must be classified REQUIRED or OPTIONAL");
        foreach (var name in LookupNames) all.Should().Contain(name);
        all.Should().HaveCount(LookupNames.Length + _chatCompanion.Count);
    }

    private async Task EveryChatCompanionTool_IsListedForAUserCaller_WithTheChatsSchemaPlusEdition()
    {
        await using var client = await ConnectAsync(_alicePlain);

        var tools = (await client.ListToolsAsync(cancellationToken: TestContext.Current.CancellationToken)).ToDictionary(t => t.Name);

        _chatCompanion.Should().HaveCount(14);
        foreach (var chat in _chatCompanion)
        {
            tools.Should().ContainKey(chat.Name);
            var mcpSchema = tools[chat.Name].ProtocolTool.InputSchema;
            var mcpProps = mcpSchema.GetProperty("properties").EnumerateObject()
                .Where(p => p.Name != "edition").ToDictionary(p => p.Name, p => p.Value.GetRawText());
            var chatProps = chat.JsonSchema.GetProperty("properties").EnumerateObject()
                .ToDictionary(p => p.Name, p => p.Value.GetRawText());
            // Same property names AND the same definition (type, items, description, ...) for each.
            mcpProps.Should().BeEquivalentTo(chatProps, chat.Name);

            static string[] Req(JsonElement s) => s.TryGetProperty("required", out var r)
                ? r.EnumerateArray().Select(e => e.GetString()!).Where(n => n != "edition").Order().ToArray() : [];
            Req(mcpSchema).Should().Equal(Req(chat.JsonSchema), chat.Name);
        }
    }

    // ---- calling -------------------------------------------------------------------------------------------

    private async Task AskRules_WithoutEdition_IsTheRequiredError()
    {
        await using var client = await ConnectAsync(_alicePlain);

        var r = await CallAsync(client, "ask_rules", new() { ["question"] = "grapple?" });

        r.IsError.Should().BeTrue();
        Text(r).Should().Be(McpEditionRules.RequiredError);
        _companion.Calls.Should().BeEmpty();
    }

    private async Task AskRules_With2024_RunsAsTheKeysUser_In2024()
    {
        await using var client = await ConnectAsync(_alicePlain);

        var r = await CallAsync(client, "ask_rules", new() { ["question"] = "grapple?", ["edition"] = "2024" });

        r.IsError.Should().NotBe(true);
        var call = _companion.Calls.Should().ContainSingle().Subject;
        call.Tool.Should().Be("ask_rules");
        call.UserId.Should().Be(_alice);
        call.Edition.Should().Be(DndVersion.Edition2024);
        call.Args.Should().NotContain("edition");
    }

    private async Task NumericEdition_IsTheAllowedValuesError()
    {
        await using var client = await ConnectAsync(_alicePlain);

        var r = await CallAsync(client, "ask_rules", new() { ["question"] = "q", ["edition"] = 2014 });

        r.IsError.Should().BeTrue();
        Text(r).Should().Be(McpEditionRules.BadValueError).And.Contain("2014").And.Contain("2024");
    }

    private async Task BuildEncounter_OwnCampaign_NoEdition_UsesCampaignsEdition()
    {
        using var asAlice = pg.Session.RunAsUser(_alice);
        var campaign = await _campaigns.CreateAsync(_alice, "Mine", "", edition: DndVersion.Edition2024);
        await using var client = await ConnectAsync(_alicePlain);

        var r = await CallAsync(client, "build_encounter", new() { ["difficulty"] = "Hard", ["campaignId"] = campaign });

        r.IsError.Should().NotBe(true);
        _companion.Calls.Should().ContainSingle().Which.Edition.Should().Be(DndVersion.Edition2024);
    }

    private async Task BuildEncounter_AnotherUsersCampaign_NoEdition_IsTheRequiredError()
    {
        using var asBob = pg.Session.RunAsUser(_bob);
        var bobs = await _campaigns.CreateAsync(_bob, "Bobs", "", edition: DndVersion.Edition2024);
        await using var client = await ConnectAsync(_alicePlain);

        var r = await CallAsync(client, "build_encounter", new() { ["difficulty"] = "Hard", ["campaignId"] = bobs });

        r.IsError.Should().BeTrue();
        Text(r).Should().Be(McpEditionRules.RequiredError);
        _companion.Calls.Should().BeEmpty();
    }

    private async Task CritiqueBuild_AnotherUsersSnapshot_NoEdition_DoesNotLeakTheirCampaignEdition()
    {
        long snapshot;
        using (pg.Session.RunAsUser(_bob))
        {
            var campaign = await _campaigns.CreateAsync(_bob, "Bobs", "", edition: DndVersion.Edition2024);
            var hero = await _heroes.CreateAsync(campaign, "Edda");
            snapshot = (await _heroes.GetSnapshotsAsync(_bob, hero))[0].Id;
        }
        await using var client = await ConnectAsync(_alicePlain);

        var r = await CallAsync(client, "critique_build", new() { ["heroSnapshotId"] = snapshot });

        r.IsError.Should().BeTrue();
        Text(r).Should().Be(McpEditionRules.RequiredError);
        _companion.Calls.Should().BeEmpty();
    }

    private async Task CritiqueBuild_OwnSnapshot_NoEdition_UsesItsCampaignsEdition()
    {
        long snapshot;
        using (pg.Session.RunAsUser(_alice))
        {
            using var asAlice = pg.Session.RunAsUser(_alice);
            var campaign = await _campaigns.CreateAsync(_alice, "Mine", "", edition: DndVersion.Edition2024);
            var hero = await _heroes.CreateAsync(campaign, "Edda");
            snapshot = (await _heroes.GetSnapshotsAsync(_alice, hero))[0].Id;
        }
        await using var client = await ConnectAsync(_alicePlain);

        var r = await CallAsync(client, "critique_build", new() { ["heroSnapshotId"] = snapshot });

        r.IsError.Should().NotBe(true);
        var call = _companion.Calls.Should().ContainSingle().Subject;
        call.UserId.Should().Be(_alice);
        call.Edition.Should().Be(DndVersion.Edition2024);
    }

    private async Task SharedKey_CallingACompanionTool_IsUnknownTool_AndNothingRuns()
    {
        await using var client = await ConnectAsync(Shared);

        var r = await CallAsync(client, "ask_rules", new() { ["question"] = "q", ["edition"] = "2024" });

        r.IsError.Should().BeTrue();
        Text(r).Should().Contain("unknown tool");
        _companion.Calls.Should().BeEmpty();
    }

    private async Task AskSettingLore_WithoutEdition_Runs()
    {
        await using var client = await ConnectAsync(_alicePlain);

        var r = await CallAsync(client, "ask_setting_lore", new() { ["question"] = "Who is Strahd?" });

        r.IsError.Should().NotBe(true);
        _companion.Calls.Should().ContainSingle().Which.Tool.Should().Be("ask_setting_lore");
    }

    private async Task LookupTool_ForAUser_WithoutEdition_IsTheRequiredError_AndWithEditionGetsIt()
    {
        await using var client = await ConnectAsync(_alicePlain);

        var missing = await CallAsync(client, "search_dnd", new() { ["query"] = "fireball" });
        var given = await CallAsync(client, "search_dnd", new() { ["query"] = "fireball", ["edition"] = "2024" });
        var lore = await CallAsync(client, "search_lore", new() { ["query"] = "waterdeep" });

        missing.IsError.Should().BeTrue();
        Text(missing).Should().Be(McpEditionRules.RequiredError);
        Text(given).Should().Be("search_dnd edition=2024");
        lore.IsError.Should().NotBe(true);
    }

    private async Task LookupTool_ForTheSharedKey_StaysExactlyAsToday()
    {
        await using var client = await ConnectAsync(Shared);

        var r = await CallAsync(client, "search_dnd", new() { ["query"] = "fireball" });

        r.IsError.Should().NotBe(true);
        Text(r).Should().Be("search_dnd edition=none");
    }

    private async Task GetEntity_ForAUser_AcceptsAnOptionalEdition()
    {
        await using var client = await ConnectAsync(_alicePlain);

        var r = await CallAsync(client, "get_entity", new() { ["id"] = "spell:fireball", ["edition"] = "2024" });
        var bad = await CallAsync(client, "get_entity", new() { ["id"] = "spell:fireball", ["edition"] = 2024 });

        r.IsError.Should().NotBe(true);
        Text(r).Should().Be("get_entity");
        bad.IsError.Should().BeTrue();
    }

    // ---- end to end: identity is per HTTP request, never captured at initialize -----------------------------

    private async Task StatelessRequests_ReadTheCurrentRequestsCaller_AndRevocationIs401OnTheNextRequest()
    {
        using var asAlice = pg.Session.RunAsUser(_alice);
        var key = (await _keys.ListAsync(_alice)).Single();

        var init = await RawPostAsync(_alicePlain, InitBody);
        init.StatusCode.Should().Be(HttpStatusCode.OK);
        init.Headers.Contains("Mcp-Session-Id").Should().BeFalse("the transport is stateless");
        await init.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

        var call = await RawPostAsync(_alicePlain, AskRulesBody);
        call.StatusCode.Should().Be(HttpStatusCode.OK);
        (await call.Content.ReadAsStringAsync(TestContext.Current.CancellationToken)).Should().Contain($"uid={_alice}");
        _companion.Calls.Should().ContainSingle().Which.UserId.Should().Be(_alice);

        await _keys.RevokeAsync(key.Id, _alice);

        var after = await RawPostAsync(_alicePlain, AskRulesBody);
        after.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        _companion.Calls.Should().HaveCount(1);
    }

    // ---- per-request identity (no sessions to own) -----------------------------------------------------------

    private const string InitBody =
        """{"jsonrpc":"2.0","id":1,"method":"initialize","params":{"protocolVersion":"2025-06-18","capabilities":{},"clientInfo":{"name":"t","version":"1"}}}""";

    private const string AskRulesBody =
        """{"jsonrpc":"2.0","id":2,"method":"tools/call","params":{"name":"ask_rules","arguments":{"question":"q","edition":"2024"}}}""";

    private async Task<HttpResponseMessage> RawPostAsync(string key, string body)
    {
        var req = new HttpRequestMessage(HttpMethod.Post, "/mcp")
        {
            Content = new StringContent(body, Encoding.UTF8, "application/json"),
        };
        req.Headers.TryAddWithoutValidation("Accept", "application/json, text/event-stream");
        req.Headers.TryAddWithoutValidation(Header, key);
        return await _http.SendAsync(req);
    }

    private async Task EachRequest_RunsAsTheCallerOfItsOwnKey_NeverAnEarlierRequestsCaller()
    {
        string bobPlain;
        using (pg.Session.RunAsUser(_bob))
            bobPlain = (await _keys.CreateAsync(_bob, "bob laptop")).Plaintext;

        (await RawPostAsync(_alicePlain, AskRulesBody)).StatusCode.Should().Be(HttpStatusCode.OK);
        (await RawPostAsync(bobPlain, AskRulesBody)).StatusCode.Should().Be(HttpStatusCode.OK);

        _companion.Calls.Select(c => c.UserId).Should().Equal(_alice, _bob);
    }

    private async Task SharedKey_CallingACompanionToolOverRawHttp_NeverRunsIt()
    {
        var resp = await RawPostAsync(Shared, AskRulesBody);

        (await resp.Content.ReadAsStringAsync(TestContext.Current.CancellationToken)).Should().Contain("nknown tool");
        _companion.Calls.Should().BeEmpty();
    }

    private async Task BuildEncounter_ExplicitEdition_WinsOverTheOwnedCampaignsEdition()
    {
        using var asAlice = pg.Session.RunAsUser(_alice);
        var campaign = await _campaigns.CreateAsync(_alice, "Mine", "", edition: DndVersion.Edition2014);
        await using var client = await ConnectAsync(_alicePlain);

        var r = await CallAsync(client, "build_encounter",
            new() { ["difficulty"] = "Hard", ["campaignId"] = campaign, ["edition"] = "2024" });

        r.IsError.Should().NotBe(true);
        _companion.Calls.Should().ContainSingle().Which.Edition.Should().Be(DndVersion.Edition2024);
        _companion.ExplicitFlags.Last().Should().BeTrue();
    }

    private async Task BuildEncounter_NoEdition_CampaignFillsIt_AndIsNotMarkedExplicit()
    {
        using var asAlice = pg.Session.RunAsUser(_alice);
        var campaign = await _campaigns.CreateAsync(_alice, "Mine", "", edition: DndVersion.Edition2024);
        await using var client = await ConnectAsync(_alicePlain);

        await CallAsync(client, "build_encounter", new() { ["difficulty"] = "Hard", ["campaignId"] = campaign });

        _companion.ExplicitFlags.Last().Should().BeFalse();
    }

    private async Task PlanDowntime_WithoutEdition_Runs()
    {
        await using var client = await ConnectAsync(_alicePlain);

        var r = await CallAsync(client, "plan_downtime", new() { ["activity"] = "carousing" });

        r.IsError.Should().NotBe(true);
    }
}