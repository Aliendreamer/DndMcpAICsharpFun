using System.Net;
using System.Net.Http.Json;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Admin;
using DndMcpAICsharpFun.Features.Entities;
using DndMcpAICsharpFun.Features.Ingestion;
using DndMcpAICsharpFun.Features.Ingestion.EntityExtraction;
using DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion;
using DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion.Providers;
using DndMcpAICsharpFun.Features.Ingestion.Tracking;
using DndMcpAICsharpFun.Infrastructure.Ingestion;

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace DndMcpAICsharpFun.Tests.Admin;

/// <summary>Covers the live <c>GET /admin/books/{id}/entity-recall</c> route (type-parameterized, 5etools vs canonical).</summary>
public sealed class EntityRecallEndpointTests : IDisposable
{
    private readonly string _root;
    private readonly string _fivetoolsDir;
    private readonly string _canonicalDir;

    public EntityRecallEndpointTests()
    {
        _root = Path.Combine(Path.GetTempPath(), "entity-recall-ep-" + Guid.NewGuid().ToString("N"));
        _fivetoolsDir = Path.Combine(_root, "5etools");
        _canonicalDir = Path.Combine(_root, "canonical");
        Directory.CreateDirectory(Path.Combine(_fivetoolsDir, "bestiary"));
        Directory.CreateDirectory(_canonicalDir);

        File.WriteAllText(Path.Combine(_fivetoolsDir, "books.json"), """
        { "book": [
          { "id": "MM", "name": "Monster Manual (2014)", "group": "core", "published": "2014-09-30" }
        ] }
        """);
        File.WriteAllText(Path.Combine(_fivetoolsDir, "bestiary", "bestiary-mm.json"), """
        { "monster": [
          { "name": "Goblin", "source": "MM", "page": 166, "size": ["S"], "type": "humanoid", "str": 8, "cr": "1/4" },
          { "name": "Bullywug", "source": "MM", "page": 35, "size": ["M"], "type": "humanoid", "str": 12, "cr": "1/4" }
        ] }
        """);
        File.WriteAllText(Path.Combine(_canonicalDir, "mm14.json"), """
        {
          "schemaVersion": "1",
          "book": { "sourceBook": "MM", "edition": "Edition2014", "fileHash": "", "displayName": "Monster Manual 2014" },
          "entities": [
            { "id": "mm14.monster.goblin", "type": "Monster", "name": "Goblin", "sourceBook": "MM",
              "edition": "Edition2014", "page": 166,
              "firstAppearedIn": { "book": "MM", "edition": "Edition2014", "page": 166 },
              "revisedIn": [], "settingTags": [], "canonicalText": "",
              "fields": { "str": 8 }, "dataSource": "", "srd": false, "srd52": false,
              "basicRules2024": false, "needsReview": false, "disposition": "Accepted", "keywords": [] },
            { "id": "mm14.monster.vault-guardian", "type": "Monster", "name": "Vault Guardian", "sourceBook": "MM",
              "edition": "Edition2014", "page": 999,
              "firstAppearedIn": { "book": "MM", "edition": "Edition2014", "page": 999 },
              "revisedIn": [], "settingTags": [], "canonicalText": "",
              "fields": { "str": 20 }, "dataSource": "", "srd": false, "srd52": false,
              "basicRules2024": false, "needsReview": false, "disposition": "Accepted", "keywords": [] }
          ]
        }
        """);
    }

    public void Dispose()
    {
        try { Directory.Delete(_root, true); } catch (IOException) { }
    }

    private async Task<(WebApplication App, HttpClient Client, IIngestionTracker Tracker)> BuildClientAsync()
    {
        var tracker = Substitute.For<IIngestionTracker>();
        var registry = new BookSourceRegistry(Path.Combine(_fivetoolsDir, "books.json"));
        var loader = new CanonicalJsonLoader();
        var services = new Dictionary<EntityType, EntityBackfillService>
        {
            [EntityType.Monster] = new(new MonsterBackfillProvider(), registry, loader, _canonicalDir, _fivetoolsDir),
        };

        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Services.AddSingleton(tracker);
        builder.Services.AddSingleton(loader);
        builder.Services.AddSingleton(new CanonicalJsonWriter());
        builder.Services.AddSingleton<IReadOnlyDictionary<EntityType, EntityBackfillService>>(services);
        builder.Services.AddSingleton(Substitute.For<IIngestionQueue>());
        builder.Services.AddSingleton(Substitute.For<IBookDeletionService>());
        builder.Services.AddSingleton<ILogger<RegisterBookRequest>>(NullLogger<RegisterBookRequest>.Instance);
        builder.Services.Configure<AdminOptions>(o => o.ApiKey = "test-key");
        builder.Services.Configure<IngestionOptions>(o => o.BooksPath = Path.GetTempPath());
        builder.Services.Configure<EntityExtractionOptions>(o => o.CanonicalDirectory = _canonicalDir);

        var app = builder.Build();
        app.MapGroup("/admin").MapBooksAdmin();
        await app.StartAsync(TestContext.Current.CancellationToken);
        var client = app.GetTestClient();
        client.DefaultRequestHeaders.Add("X-Admin-Api-Key", "test-key");
        return (app, client, tracker);
    }

    private static IngestionRecord Record(int id, string displayName, string? sourceKey) => new()
    {
        Id = id,
        FilePath = "/tmp/x.pdf",
        FileName = "x.pdf",
        FileHash = "h",
        Version = "5e",
        DisplayName = displayName,
        Status = IngestionStatus.JsonIngested,
        FivetoolsSourceKey = sourceKey,
    };

    private sealed record RecallResponse(
        bool HasSourceKey,
        string? CanonicalPath,
        int Present,
        int Grounded,
        int Backfilled,
        List<string> Missing,
        List<string> Extra,
        List<string> ExtraOtherSource,
        List<string> ExtraUnknown);

    [Fact]
    public async Task Entity_recall_compares_a_books_entities_with_5etools_for_a_supported_type()
    {
        await EntityRecall_Monster_ReturnsRecallShape();
        await EntityRecall_UnsupportedType_Returns400();
    }

    private async Task EntityRecall_Monster_ReturnsRecallShape()
    {
        var (app, client, tracker) = await BuildClientAsync();
        await using var _ = app;
        tracker.GetByIdAsync(1, Arg.Any<CancellationToken>()).Returns(Record(1, "Monster Manual 2014", "MM"));

        var response = await client.GetAsync("/admin/books/1/entity-recall?type=Monster", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<RecallResponse>(TestContext.Current.CancellationToken);
        Assert.NotNull(body);
        Assert.True(body!.HasSourceKey);
        Assert.Equal(1, body.Present);
        Assert.Contains("Bullywug", body.Missing);
        Assert.Contains("Vault Guardian", body.Extra);
    }

    private async Task EntityRecall_UnsupportedType_Returns400()
    {
        var (app, client, tracker) = await BuildClientAsync();
        await using var _ = app;
        tracker.GetByIdAsync(1, Arg.Any<CancellationToken>()).Returns(Record(1, "Monster Manual 2014", "MM"));

        var response = await client.GetAsync("/admin/books/1/entity-recall?type=Plane", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
