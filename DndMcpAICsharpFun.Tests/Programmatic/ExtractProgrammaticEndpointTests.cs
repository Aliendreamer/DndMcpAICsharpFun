using System.Net;

using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Admin;
using DndMcpAICsharpFun.Features.Ingestion;
using DndMcpAICsharpFun.Features.Ingestion.Entities;
using DndMcpAICsharpFun.Features.Ingestion.Programmatic;
using DndMcpAICsharpFun.Features.Ingestion.Tracking;

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace DndMcpAICsharpFun.Tests.Programmatic;

public class ExtractProgrammaticEndpointTests
{
    private static async Task<(HttpClient Client, IIngestionTracker Tracker, IProgrammaticExtractionQueue Queue)> BuildAsync(
        string? canonicalDirectory = null)
    {
        canonicalDirectory ??= Directory.CreateTempSubdirectory("extract-programmatic-").FullName;
        var tracker = Substitute.For<IIngestionTracker>();
        var queue = Substitute.For<IProgrammaticExtractionQueue>();
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Services.AddSingleton(tracker);
        builder.Services.AddSingleton(queue);
        builder.Services.AddSingleton(Substitute.For<IIngestionQueue>());
        builder.Services.AddSingleton(Substitute.For<IBookDeletionService>());
        builder.Services.Configure<EntityIngestionOptions>(o => o.CanonicalDirectory = canonicalDirectory);
        var app = builder.Build();
        app.MapGroup("/admin").MapBooksAdmin();
        await app.StartAsync();
        return (app.GetTestClient(), tracker, queue);
    }

    [Fact]
    public async Task Endpoint_202_404_409()
    {
        var (client, tracker, queue) = await BuildAsync();
        tracker.GetByIdAsync(404, Arg.Any<CancellationToken>()).Returns((IngestionRecord?)null);
        tracker.GetByIdAsync(1, Arg.Any<CancellationToken>()).Returns(new IngestionRecord { Id = 1, FivetoolsSourceKey = "MM" });
        tracker.GetByIdAsync(2, Arg.Any<CancellationToken>()).Returns(new IngestionRecord { Id = 2, FivetoolsSourceKey = "PHB" });
        queue.TryEnqueue(1).Returns(true);
        queue.TryEnqueue(2).Returns(false);

        var notFound = await client.PostAsync("/admin/books/404/extract-programmatic", null, TestContext.Current.CancellationToken);
        var accepted = await client.PostAsync("/admin/books/1/extract-programmatic", null, TestContext.Current.CancellationToken);
        var conflict = await client.PostAsync("/admin/books/2/extract-programmatic", null, TestContext.Current.CancellationToken);

        notFound.StatusCode.Should().Be(HttpStatusCode.NotFound);
        accepted.StatusCode.Should().Be(HttpStatusCode.Accepted);
        (await accepted.Content.ReadAsStringAsync(TestContext.Current.CancellationToken)).Should().Contain("\"bookId\":1");
        conflict.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task Endpoint_400_for_books_outside_the_allow_list()
    {
        var (client, tracker, queue) = await BuildAsync();
        queue.TryEnqueue(7).Returns(true);

        using var _ = new AssertionScope();
        foreach (var (key, displayName) in new (string?, string?)[] { ("AI", null), (null, "Some Homebrew Book"), ("WDH", null) })
        {
            tracker.GetByIdAsync(7, Arg.Any<CancellationToken>()).Returns(new IngestionRecord
            {
                Id = 7,
                FivetoolsSourceKey = key,
                DisplayName = displayName ?? "",
            });

            var res = await client.PostAsync("/admin/books/7/extract-programmatic", null, TestContext.Current.CancellationToken);

            res.StatusCode.Should().Be(HttpStatusCode.BadRequest, "{0}", key ?? displayName);
            (await res.Content.ReadAsStringAsync(TestContext.Current.CancellationToken)).Should().Contain("phb14").And.Contain("only enabled for");
        }

        queue.DidNotReceive().TryEnqueue(Arg.Any<int>());
    }

    [Fact]
    public async Task Endpoint_needs_force_to_replace_an_existing_canonical_file_of_that_book()
    {
        var dir = Directory.CreateTempSubdirectory("extract-programmatic-").FullName;
        await File.WriteAllTextAsync(Path.Combine(dir, "phb14.json"), "{}", TestContext.Current.CancellationToken);
        var (client, tracker, queue) = await BuildAsync(dir);
        tracker.GetByIdAsync(1, Arg.Any<CancellationToken>()).Returns(new IngestionRecord { Id = 1, FivetoolsSourceKey = "MM" });
        queue.TryEnqueue(1).Returns(true);

        // Another book's file does not block.
        var fresh = await client.PostAsync("/admin/books/1/extract-programmatic", null, TestContext.Current.CancellationToken);
        fresh.StatusCode.Should().Be(HttpStatusCode.Accepted);
        queue.Received(1).TryEnqueue(1);

        await File.WriteAllTextAsync(Path.Combine(dir, "mm14.json"), "{}", TestContext.Current.CancellationToken);
        queue.ClearReceivedCalls();

        var refused = await client.PostAsync("/admin/books/1/extract-programmatic", null, TestContext.Current.CancellationToken);
        refused.StatusCode.Should().Be(HttpStatusCode.Conflict);
        (await refused.Content.ReadAsStringAsync(TestContext.Current.CancellationToken)).Should().Contain("force=true");
        queue.DidNotReceive().TryEnqueue(Arg.Any<int>());

        var forced = await client.PostAsync("/admin/books/1/extract-programmatic?force=true", null, TestContext.Current.CancellationToken);
        forced.StatusCode.Should().Be(HttpStatusCode.Accepted);
        queue.Received(1).TryEnqueue(1);
    }
}
