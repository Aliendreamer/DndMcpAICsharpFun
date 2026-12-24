using System.Text;

using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Mcp;
using DndMcpAICsharpFun.Features.Retrieval;
using DndMcpAICsharpFun.Features.Retrieval.Entities;

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;

using NSubstitute;

namespace DndMcpAICsharpFun.Tests.Mcp;

/// <summary>list_entities honours a personal-key call's edition through the request holder; its schema is unchanged.</summary>
public sealed class McpListEntitiesEditionTests : IAsyncLifetime
{
    private sealed class EditionFilteringEntityService : IEntityRetrievalService
    {
        public List<string?> Editions { get; } = [];

        public Task<EntitySetResult> ListAsync(EntitySearchQuery query, int cap, CancellationToken ct)
        {
            Editions.Add(query.Edition);
            var all = new[]
            {
                new EntitySetRow("spell:a-2014", EntityType.Spell, "A", "PHB", 1, null, 1, null),
                new EntitySetRow("spell:a-2024", EntityType.Spell, "A", "XPHB", 1, null, 1, null),
            };
            var rows = all.Where(r => query.Edition is null
                || r.Id.EndsWith(query.Edition.Replace("Edition", ""), StringComparison.Ordinal)).ToList();
            return Task.FromResult(new EntitySetResult(rows.Count, rows.Count, rows));
        }

        public Task<EntityFullResult?> GetByIdAsync(string id, CancellationToken ct) => Task.FromResult<EntityFullResult?>(null);
        public Task<IList<EntitySearchResult>> SearchAsync(EntitySearchQuery query, CancellationToken ct) =>
            Task.FromResult<IList<EntitySearchResult>>([]);
        public Task<IList<EntityDiagnosticResult>> SearchDiagnosticAsync(EntitySearchQuery query, CancellationToken ct) =>
            Task.FromResult<IList<EntityDiagnosticResult>>([]);
    }

    private sealed class NoCompanion : ICompanionTools
    {
        public IReadOnlyList<AITool> CompanionTools(long userId, DndVersion edition, bool explicitEdition = false) => [];
    }

    private readonly EditionFilteringEntityService _entities = new();
    private IHost _host = null!;
    private HttpClient _http = null!;

    public async ValueTask InitializeAsync()
    {
        _host = new HostBuilder()
            .ConfigureWebHost(web => web
                .UseTestServer()
                .ConfigureServices(s =>
                {
                    s.AddRouting();
                    s.AddHttpContextAccessor();
                    s.AddScoped<IMcpCaller, McpCaller>();
                    s.AddScoped<McpRequestEdition>();
                    s.AddSingleton(new McpEditionRules(null!, null!));
                    s.AddSingleton<ICompanionTools, NoCompanion>();
                    s.AddSingleton<IEntityRetrievalService>(_entities);
                    s.AddSingleton(Substitute.For<IRagRetrievalService>());
                    s.AddSingleton(Substitute.For<IFusedRetrievalService>());
                    s.AddMcpServer().WithHttpTransport().WithTools<DndMcpTools>().AddCallerSurface();
                })
                .Configure(app =>
                {
                    // Stands in for McpAuthMiddleware: "user:5" or "service".
                    app.Use((ctx, next) =>
                    {
                        var who = ctx.Request.Headers["X-Test-Caller"].ToString();
                        ctx.Items[McpCaller.ItemKey] = who.StartsWith("user:")
                            ? new McpCallerInfo(McpCallerKind.User, long.Parse(who[5..]))
                            : new McpCallerInfo(McpCallerKind.Service, null);
                        return next(ctx);
                    });
                    app.UseRouting();
                    app.UseEndpoints(e => e.MapMcp("/mcp"));
                }))
            .Build();
        await _host.StartAsync();
        _http = _host.GetTestClient();
    }

    public async ValueTask DisposeAsync()
    {
        _http.Dispose();
        await _host.StopAsync();
        _host.Dispose();
    }

    private async Task<McpClient> ConnectAsync(string caller) =>
        await McpClient.CreateAsync(new HttpClientTransport(
            new HttpClientTransportOptions
            {
                Endpoint = new Uri("http://localhost/mcp"),
                AdditionalHeaders = new Dictionary<string, string> { ["X-Test-Caller"] = caller },
            },
            _http, ownsHttpClient: false));

    private static string Text(CallToolResult r) => string.Concat(r.Content.OfType<TextContentBlock>().Select(c => c.Text));

    [Fact]
    public async Task List_entities_filters_by_a_user_calls_edition_only_and_the_shared_listing_has_none()
    {
        foreach (var part in new Func<Task>[]
        {
            UserCall_With2024_ReturnsOnly2024Rows,
            UserCall_With2014_ReturnsOnly2014Rows,
            SharedKeyCall_IsUnaffected_NoEditionFilter,
            EditionOfOneUserCall_DoesNotLeakIntoTheNextSharedCall,
            ListEntitiesSchema_ForTheSharedKey_HasNoEditionProperty,
        })
        {
            _entities.Editions.Clear();
            await part();
        }
    }

    private async Task UserCall_With2024_ReturnsOnly2024Rows()
    {
        await using var client = await ConnectAsync("user:5");

        var r = await client.CallToolAsync("list_entities", new Dictionary<string, object?> { ["type"] = "Spell", ["edition"] = "2024" }, cancellationToken: TestContext.Current.CancellationToken);

        r.IsError.Should().NotBe(true);
        Text(r).Should().Contain("spell:a-2024").And.NotContain("spell:a-2014");
        _entities.Editions.Should().Equal("Edition2024");
    }

    private async Task UserCall_With2014_ReturnsOnly2014Rows()
    {
        await using var client = await ConnectAsync("user:5");

        var r = await client.CallToolAsync("list_entities", new Dictionary<string, object?> { ["type"] = "Spell", ["edition"] = "2014" }, cancellationToken: TestContext.Current.CancellationToken);

        Text(r).Should().Contain("spell:a-2014").And.NotContain("spell:a-2024");
        _entities.Editions.Should().Equal("Edition2014");
    }

    private async Task SharedKeyCall_IsUnaffected_NoEditionFilter()
    {
        await using var client = await ConnectAsync("service");

        var r = await client.CallToolAsync("list_entities", new Dictionary<string, object?> { ["type"] = "Spell" }, cancellationToken: TestContext.Current.CancellationToken);

        Text(r).Should().Contain("spell:a-2014").And.Contain("spell:a-2024");
        _entities.Editions.Should().Equal([null]);
    }

    private async Task EditionOfOneUserCall_DoesNotLeakIntoTheNextSharedCall()
    {
        await using var user = await ConnectAsync("user:5");
        await user.CallToolAsync("list_entities", new Dictionary<string, object?> { ["edition"] = "2024" }, cancellationToken: TestContext.Current.CancellationToken);
        await using var shared = await ConnectAsync("service");

        await shared.CallToolAsync("list_entities", new Dictionary<string, object?>(), cancellationToken: TestContext.Current.CancellationToken);

        _entities.Editions.Should().Equal("Edition2024", null);
    }

    private async Task ListEntitiesSchema_ForTheSharedKey_HasNoEditionProperty()
    {
        await using var client = await ConnectAsync("service");

        var tool = (await client.ListToolsAsync(cancellationToken: TestContext.Current.CancellationToken)).Single(t => t.Name == "list_entities");

        tool.ProtocolTool.InputSchema.GetProperty("properties").TryGetProperty("edition", out _).Should().BeFalse();
    }
}