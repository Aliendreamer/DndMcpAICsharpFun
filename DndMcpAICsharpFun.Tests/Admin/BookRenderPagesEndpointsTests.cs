using System.Net;
using System.Text.Json;

using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Admin;
using DndMcpAICsharpFun.Features.Ingestion;
using DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion;
using DndMcpAICsharpFun.Features.Ingestion.Programmatic;
using DndMcpAICsharpFun.Features.Ingestion.Tracking;
using DndMcpAICsharpFun.Infrastructure.Ingestion;

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace DndMcpAICsharpFun.Tests.Admin;

public sealed class BookRenderPagesEndpointsTests : IDisposable
{
    private readonly string _dir = Directory.CreateTempSubdirectory("render-pages-").FullName;

    public void Dispose() => Directory.Delete(_dir, recursive: true);

    private static RenderPagesStatus Status(bool running = true) =>
        new(running, 0, 1, null, 3, 4, 0, new Dictionary<string, string>(), 1.5, null);

    private string MakeFile(string name)
    {
        var path = Path.Combine(_dir, name);
        File.WriteAllText(path, "%PDF");
        return path;
    }

    private async Task<(HttpClient Client, IIngestionTracker Tracker, IBookExtractorClient Extractor)> BuildAsync()
    {
        var tracker = Substitute.For<IIngestionTracker>();
        var extractor = Substitute.For<IBookExtractorClient>();
        extractor.StartRenderPagesAsync(Arg.Any<IReadOnlyList<string>>(), Arg.Any<CancellationToken>())
            .Returns(Status());
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Services.AddSingleton(tracker);
        builder.Services.AddSingleton(extractor);
        builder.Services.AddSingleton(Substitute.For<IIngestionQueue>());
        builder.Services.AddSingleton(Substitute.For<IBookDeletionService>());
        builder.Services.AddSingleton(new BookSourceRegistry(TestPaths.RepoFile("5etools/books.json")));
        builder.Services.AddSingleton(DndMcpAICsharpFun.Tests.Library.TestLibraryInvalidator.Create());
        builder.Services.AddScoped<BookRegistrationService>();
        builder.Services.Configure<AdminOptions>(o => o.ApiKey = "test-key");
        builder.Services.Configure<IngestionOptions>(o => o.BooksPath = _dir);
        var app = builder.Build();
        app.MapGroup("/admin").MapBooksAdmin();
        await app.StartAsync();
        return (app.GetTestClient(), tracker, extractor);
    }

    private static IngestionRecord Record(int id, string? path, IngestionStatus status = IngestionStatus.Pending) =>
        new() { Id = id, FilePath = path ?? string.Empty, FileName = "x.pdf", FileHash = string.Empty, Version = "5e", DisplayName = "B" + id, Status = status };

    [Fact]
    public async Task All_starts_every_registered_book_that_has_a_file()
    {
        var (client, tracker, extractor) = await BuildAsync();
        tracker.GetAllAsync(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<CancellationToken>()).Returns(
        [
            Record(1, MakeFile("a.pdf")),
            Record(2, MakeFile("b.pdf")),
            Record(3, Path.Combine(_dir, "gone.pdf")),
            Record(4, MakeFile("failed.pdf"), IngestionStatus.Failed),
        ]);

        var res = await client.PostAsync("/admin/books/render-pages", null, TestContext.Current.CancellationToken);

        res.StatusCode.Should().Be(HttpStatusCode.Accepted);
        await extractor.Received(1).StartRenderPagesAsync(
            Arg.Is<IReadOnlyList<string>>(p => p.SequenceEqual(new[] { "a.pdf", "b.pdf" })), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task One_starts_just_that_books_relative_path()
    {
        var (client, tracker, extractor) = await BuildAsync();
        tracker.GetByIdAsync(7, Arg.Any<CancellationToken>()).Returns(Record(7, MakeFile("seven.pdf")));

        var res = await client.PostAsync("/admin/books/7/render-pages", null, TestContext.Current.CancellationToken);

        res.StatusCode.Should().Be(HttpStatusCode.Accepted);
        await extractor.Received(1).StartRenderPagesAsync(
            Arg.Is<IReadOnlyList<string>>(p => p.SequenceEqual(new[] { "seven.pdf" })), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task One_returns_404_for_an_unknown_book_or_a_missing_file()
    {
        var (client, tracker, extractor) = await BuildAsync();
        tracker.GetByIdAsync(404, Arg.Any<CancellationToken>()).Returns((IngestionRecord?)null);
        tracker.GetByIdAsync(8, Arg.Any<CancellationToken>()).Returns(Record(8, Path.Combine(_dir, "none.pdf")));

        (await client.PostAsync("/admin/books/404/render-pages", null, TestContext.Current.CancellationToken))
            .StatusCode.Should().Be(HttpStatusCode.NotFound);
        (await client.PostAsync("/admin/books/8/render-pages", null, TestContext.Current.CancellationToken))
            .StatusCode.Should().Be(HttpStatusCode.NotFound);
        await extractor.DidNotReceiveWithAnyArgs().StartRenderPagesAsync(default!, TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task Status_passes_the_extractors_numbers_through()
    {
        var (client, _, extractor) = await BuildAsync();
        extractor.GetRenderPagesStatusAsync(Arg.Any<CancellationToken>()).Returns(Status(running: false));

        var res = await client.GetAsync("/admin/books/render-pages/status", TestContext.Current.CancellationToken);

        res.StatusCode.Should().Be(HttpStatusCode.OK);
        using var doc = JsonDocument.Parse(await res.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
        doc.RootElement.GetProperty("running").GetBoolean().Should().BeFalse();
        doc.RootElement.GetProperty("rendered").GetInt32().Should().Be(3);
        doc.RootElement.GetProperty("skipped").GetInt32().Should().Be(4);
    }

    [Fact]
    public async Task Registration_still_succeeds_when_the_render_start_throws()
    {
        var (client, tracker, extractor) = await BuildAsync();
        var started = new TaskCompletionSource();
        extractor.StartRenderPagesAsync(Arg.Any<IReadOnlyList<string>>(), Arg.Any<CancellationToken>())
            .Returns<Task<RenderPagesStatus>>(_ =>
            {
                started.SetResult();
                throw new HttpRequestException("extractor down");
            });
        tracker.CreateAsync(Arg.Any<IngestionRecord>(), Arg.Any<CancellationToken>())
            .Returns(ci => Record(1, MakeFile("new.pdf")));

        using var content = new MultipartFormDataContent();
        content.Add(new ByteArrayContent([0x25, 0x50, 0x44, 0x46]), "file", "test.pdf");
        content.Add(new StringContent("Edition2014"), "version");
        content.Add(new StringContent("Player's Handbook"), "displayName");

        var res = await client.PostAsync("/admin/books/register", content, TestContext.Current.CancellationToken);

        res.StatusCode.Should().Be(HttpStatusCode.Created);
        await started.Task.WaitAsync(TimeSpan.FromSeconds(5), TestContext.Current.CancellationToken);
    }
}
