using System.Security.Cryptography;
using System.Text;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Cosmere;
using DndMcpAICsharpFun.Features.Cosmere.Search;
using DndMcpAICsharpFun.Features.Ingestion;
using DndMcpAICsharpFun.Features.Ingestion.Entities;
using DndMcpAICsharpFun.Features.Ingestion.Programmatic;
using DndMcpAICsharpFun.Features.Ingestion.Tracking;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace DndMcpAICsharpFun.Tests.Cosmere.Search;

/// <summary>Made-up entries, and made-up Cosmere books in a folder of their own for the real store and catalog.</summary>
internal sealed class CosmereShelf : IDisposable
{
    private readonly List<IngestionRecord> _books = [];
    private readonly ServiceProvider _services;

    public CosmereShelf(params string[] titles)
    {
        for (var i = 0; i < titles.Length; i++)
            _books.Add(new IngestionRecord
            {
                Id = i + 1,
                DisplayName = titles[i],
                GameSystem = GameSystem.Cosmere,
                World = titles[i].StartsWith("Stormlight", StringComparison.Ordinal) ? CosmereWorld.Stormlight
                    : titles[i].StartsWith("Mistborn", StringComparison.Ordinal) ? CosmereWorld.Mistborn
                    : CosmereWorld.Several,
                FilePath = $"/books/{i}.pdf",
            });
        Tracker.GetAllAsync(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<CancellationToken>())
            .Returns(_ => _books.ToList());
        var services = new ServiceCollection();
        services.AddSingleton(Tracker);
        services.AddSingleton(Options.Create(new EntityIngestionOptions { CanonicalDirectory = Folder }));
        services.AddSingleton<CanonicalBookLocks>();
        services.AddSingleton(Session);
        services.AddSingleton(TimeProvider.System);
        services.AddSingleton(Substitute.For<IIngestionQueue>());
        services.AddScoped<ICosmereRecordStore, CosmereRecordStore>();
        _services = services.BuildServiceProvider();
    }

    public string Folder { get; } = Directory.CreateTempSubdirectory("cosmere-shelf-").FullName;

    public IIngestionTracker Tracker { get; } = Substitute.For<IIngestionTracker>();

    public CosmereCatalog Catalog(ILogger<CosmereCatalog>? logger = null) => new(
        _services.GetRequiredService<IServiceScopeFactory>(),
        _services.GetRequiredService<IOptions<EntityIngestionOptions>>(),
        Session,
        logger ?? NullLogger<CosmereCatalog>.Instance);

    public Task ReadAsync(string slug, params CosmereRecord[] records) =>
        CosmereReading.WriteAsync(Folder, slug, CosmereSample.Reading(records), TestContext.Current.CancellationToken);

    public async Task CorrectAsync(string slug, string recordId, string field, string json)
    {
        await using var scope = _services.CreateAsyncScope();
        var store = scope.ServiceProvider.GetRequiredService<ICosmereRecordStore>();
        var ct = TestContext.Current.CancellationToken;
        var shown = (await store.LoadAsync(slug, ct))!.Records.Single(r => r.Record.Id == recordId).Shown;
        await store.CorrectAsync(
            slug, recordId, shown, new Dictionary<string, System.Text.Json.JsonElement> { [field] = CosmereSample.Json(json) },
            "misread", ct);
    }

    public DbSessionContext Session { get; } = new(NullLogger<DbSessionContext>.Instance);

    public void SetWorld(string title, CosmereWorld world) => _books.Single(b => b.DisplayName == title).World = world;

    public void SetAdventure(string title, bool adventure = true) =>
        _books.Single(b => b.DisplayName == title).IsAdventure = adventure;

    public void Remove(string title) => _books.RemoveAll(b => b.DisplayName == title);

    public void Dispose()
    {
        _services.Dispose();
        Directory.Delete(Folder, recursive: true);
    }

    public static CosmereRecord Made(
        string name, string kind = "rule", string text = "Made up words.", string fields = "{}", int page = 7,
        string slug = CosmereSample.Slug) =>
        new($"{slug}.{kind}.{name.ToLowerInvariant().Replace(' ', '-')}", kind, name, ["Chapter"], page, [],
            CosmereSample.Json(fields), text, []);

    public static CosmereEntry Entry(
        string name, string kind = "rule", string text = "Made up words.", string fields = "{}",
        string slug = "stormlight-made", int page = 7)
    {
        var record = Made(name, kind, text, fields, page, slug);
        var whole = CosmereText.Of(record);
        var world = slug.StartsWith("stormlight", StringComparison.Ordinal) ? "Stormlight"
            : slug.StartsWith("mistborn", StringComparison.Ordinal) ? "Mistborn" : null;
        return new(slug, slug + " book", world, null, record, whole,
            Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(whole))), page, IsAdventure: false);
    }
}