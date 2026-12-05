using System.Net;
using System.Text.Json;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Admin;
using DndMcpAICsharpFun.Features.Entities;
using DndMcpAICsharpFun.Features.Ingestion;
using DndMcpAICsharpFun.Features.Ingestion.Entities;
using DndMcpAICsharpFun.Features.Ingestion.Programmatic;
using DndMcpAICsharpFun.Features.Ingestion.Tracking;
using DndMcpAICsharpFun.Features.VectorStore.Entities;

using FluentAssertions;

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace DndMcpAICsharpFun.Tests.Programmatic;

public class SyncRelatedLoreEndpointTests
{
    private static string Entity(string id, string type, string related) => $$"""
        {
          "id": "{{id}}", "type": "{{type}}", "name": "{{id}}",
          "sourceBook": "MM", "edition": "Edition2014", "page": 1,
          "firstAppearedIn": { "book": "MM", "edition": "Edition2014", "page": 1 },
          "revisedIn": [], "settingTags": [], "canonicalText": "", "fields": {}{{related}}
        }
        """;

    private readonly CanonicalBookLocks _locks = new();

    private async Task<(HttpClient Client, IIngestionTracker Tracker, IEntityVectorStore Store, string Dir)> BuildAsync()
    {
        var dir = Directory.CreateTempSubdirectory("sync-related-lore-").FullName;
        var tracker = Substitute.For<IIngestionTracker>();
        var store = Substitute.For<IEntityVectorStore>();
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Services.AddSingleton(tracker);
        builder.Services.AddSingleton(store);
        builder.Services.AddSingleton(new CanonicalJsonLoader());
        builder.Services.AddSingleton(_locks);
        builder.Services.AddSingleton(Substitute.For<IProgrammaticExtractionQueue>());
        builder.Services.AddSingleton(Substitute.For<IIngestionQueue>());
        builder.Services.AddSingleton(Substitute.For<IBookDeletionService>());
        builder.Services.Configure<EntityIngestionOptions>(o => o.CanonicalDirectory = dir);
        var app = builder.Build();
        app.MapGroup("/admin").MapBooksAdmin();
        await app.StartAsync();
        return (app.GetTestClient(), tracker, store, dir);
    }

    [Fact]
    public async Task Syncs_every_non_lore_entity_and_reports_the_count()
    {
        var (client, tracker, store, dir) = await BuildAsync();
        tracker.GetByIdAsync(1, Arg.Any<CancellationToken>())
            .Returns(new IngestionRecord { Id = 1, FivetoolsSourceKey = "MM" });
        await File.WriteAllTextAsync(Path.Combine(dir, "mm14.json"), $$"""
            {
              "schemaVersion": "2",
              "book": { "sourceBook": "MM", "edition": "Edition2014", "fileHash": "x", "displayName": "MM" },
              "entities": [
                {{Entity("mm14.monster.a", "Monster", ", \"relatedLore\": [\"mm14.lore.x\"]")}},
                {{Entity("mm14.monster.b", "Monster", "")}},
                {{Entity("mm14.lore.x", "Lore", "")}}
              ]
            }
            """, TestContext.Current.CancellationToken);
        IReadOnlyDictionary<string, IReadOnlyList<string>>? sent = null;
        store.SetRelatedLoreAsync(Arg.Any<IReadOnlyDictionary<string, IReadOnlyList<string>>>(), Arg.Any<CancellationToken>())
            .Returns(ci => { sent = ci.Arg<IReadOnlyDictionary<string, IReadOnlyList<string>>>(); return Task.FromResult(sent.Count); });

        var res = await client.PostAsync("/admin/books/1/sync-related-lore", null, TestContext.Current.CancellationToken);

        res.StatusCode.Should().Be(HttpStatusCode.OK);
        using var doc = JsonDocument.Parse(await res.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
        doc.RootElement.GetProperty("updated").GetInt32().Should().Be(2);
        sent!.Keys.Should().BeEquivalentTo("mm14.monster.a", "mm14.monster.b");
        sent["mm14.monster.a"].Should().Equal("mm14.lore.x");
        sent["mm14.monster.b"].Should().BeEmpty();
    }

    [Fact]
    public async Task Returns_404_for_an_unknown_book_and_409_without_a_canonical_file()
    {
        var (client, tracker, _, _) = await BuildAsync();
        tracker.GetByIdAsync(404, Arg.Any<CancellationToken>()).Returns((IngestionRecord?)null);
        tracker.GetByIdAsync(2, Arg.Any<CancellationToken>())
            .Returns(new IngestionRecord { Id = 2, FivetoolsSourceKey = "MM" });

        (await client.PostAsync("/admin/books/404/sync-related-lore", null, TestContext.Current.CancellationToken)).StatusCode.Should().Be(HttpStatusCode.NotFound);
        (await client.PostAsync("/admin/books/2/sync-related-lore", null, TestContext.Current.CancellationToken)).StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task Waits_for_the_per_book_canonical_lock()
    {
        var (client, tracker, store, dir) = await BuildAsync();
        tracker.GetByIdAsync(1, Arg.Any<CancellationToken>())
            .Returns(new IngestionRecord { Id = 1, FivetoolsSourceKey = "MM" });
        await File.WriteAllTextAsync(Path.Combine(dir, "mm14.json"), $$"""
            {
              "schemaVersion": "2",
              "book": { "sourceBook": "MM", "edition": "Edition2014", "fileHash": "x", "displayName": "MM" },
              "entities": [ {{Entity("mm14.monster.a", "Monster", "")}} ]
            }
            """, TestContext.Current.CancellationToken);
        var held = await _locks.AcquireAsync("mm14", CancellationToken.None);

        var pending = client.PostAsync("/admin/books/1/sync-related-lore", null, TestContext.Current.CancellationToken);
        await Task.Delay(300, TestContext.Current.CancellationToken);
        pending.IsCompleted.Should().BeFalse();
        await store.DidNotReceiveWithAnyArgs().SetRelatedLoreAsync(default!, TestContext.Current.CancellationToken);

        held.Dispose();
        (await pending).StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
