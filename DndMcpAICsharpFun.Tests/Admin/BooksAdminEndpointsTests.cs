using System.Net;
using System.Text.Json;

using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Admin;
using DndMcpAICsharpFun.Features.Entities;
using DndMcpAICsharpFun.Features.Ingestion;
using DndMcpAICsharpFun.Features.Ingestion.EntityExtraction;
using DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion;
using DndMcpAICsharpFun.Features.Ingestion.Programmatic;
using DndMcpAICsharpFun.Features.Ingestion.Tracking;
using DndMcpAICsharpFun.Features.Resolution;
using DndMcpAICsharpFun.Features.VectorStore.Entities;
using DndMcpAICsharpFun.Infrastructure.Ingestion;
using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace DndMcpAICsharpFun.Tests.Admin;

public sealed class BooksAdminEndpointsTests : IDisposable
{
    private readonly string _booksDir =
        Path.Combine(Path.GetTempPath(), "books-admin-tests-" + Path.GetRandomFileName());

    private async Task<(
        HttpClient Client,
        IIngestionTracker Tracker,
        IIngestionQueue Queue,
        IBookDeletionService DeletionService)> BuildClientAsync(Action<IServiceCollection>? configure = null)
    {
        var tracker = Substitute.For<IIngestionTracker>();
        tracker.GetAllAsync(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<CancellationToken>()).Returns(new List<IngestionRecord>());
        var queue = Substitute.For<IIngestionQueue>();
        var deletionService = Substitute.For<IBookDeletionService>();

        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Services.AddSingleton(tracker);
        builder.Services.AddSingleton(queue);
        builder.Services.AddSingleton(deletionService);
        builder.Services.AddSingleton(Substitute.For<IBookExtractorClient>());
        builder.Services.AddSingleton(
            new BookSourceRegistry(TestPaths.RepoFile("5etools/books.json")));
        builder.Services.AddSingleton<ILogger<BookRegistrationService>>(
            NullLogger<BookRegistrationService>.Instance);
        builder.Services.AddScoped<BookRegistrationService>();
        builder.Services.Configure<AdminOptions>(o => o.ApiKey = "test-key");
        Directory.CreateDirectory(_booksDir);
        builder.Services.Configure<IngestionOptions>(o => o.BooksPath = _booksDir);

        configure?.Invoke(builder.Services);

        var app = builder.Build();
        app.MapGroup("/admin").MapBooksAdmin();

        await app.StartAsync();
        return (app.GetTestClient(), tracker, queue, deletionService);
    }

    public void Dispose()
    {
        if (Directory.Exists(_booksDir))
            Directory.Delete(_booksDir, recursive: true);
    }

    private static IngestionRecord MakeRecord(
        int id = 1,
        IngestionStatus status = IngestionStatus.Pending) => new()
        {
            Id = id,
            FilePath = "/tmp/test.pdf",
            FileName = "test.pdf",
            FileHash = string.Empty,
            Version = "5e",
            DisplayName = "Player's Handbook",
            Status = status,
        };

    // POST /admin/books/register
    [Fact]
    public async Task Registering_a_book_takes_only_a_pdf_with_a_known_edition_and_source_key()
    {
        await RegisterBook_ValidPdf_Returns201();
        await RegisterBook_NonPdfExtension_Returns400();
        await RegisterBook_InvalidVersion_Returns400();
        await RegisterBook_WithBookType_StoresParsedValue();
        await RegisterBook_WithValidSourceKey_StoresKey();
        await RegisterBook_WithUnknownSourceKey_Returns422();
        await RegisterBook_NoSourceKey_ResponseIncludesSuggestedSources();
    }

    [Fact]
    public async Task The_book_list_is_paged_searched_and_revalidated_by_its_etag()
    {
        await GetAllBooks_defaults_to_50_and_caps_at_200();
        await GetAllBooks_passes_search_and_edition_and_rejects_a_bad_edition();
        await GetAllBooks_sends_cache_headers_and_answers_a_matching_ETag_with_304();
        await GetAllBooks_a_changed_record_gives_a_new_ETag_and_a_full_response();
    }

    [Fact]
    public async Task Deleting_and_ingesting_a_book_answer_for_missing_and_busy_books()
    {
        await DeleteBook_Deleted_Returns204();
        await DeleteBook_NotFound_Returns404();
        await DeleteBook_Conflict_Returns409();
        await IngestBlocks_RecordNotFound_Returns404();
        await IngestBlocks_AlreadyProcessing_Returns409();
        await IngestBlocks_Success_Returns202_AndEnqueues();
    }

    [Fact]
    public async Task A_Cosmere_book_takes_no_edition_type_or_key_and_an_unknown_game_is_refused()
    {
        var (client, tracker, _, _) = await BuildClientAsync();
        tracker.CreateAsync(Arg.Any<IngestionRecord>(), Arg.Any<CancellationToken>()).Returns(MakeRecord());

        async Task<HttpStatusCode> RegisterAsync(params (string Name, string Value)[] fields)
        {
            using var content = new MultipartFormDataContent();
            content.Add(new ByteArrayContent([0x25, 0x50, 0x44, 0x46]), "file", "test.pdf");
            content.Add(new StringContent("Some World"), "displayName");
            foreach (var (name, value) in fields) content.Add(new StringContent(value), name);
            return (await client.PostAsync("/admin/books/register", content, TestContext.Current.CancellationToken)).StatusCode;
        }

        using (new AssertionScope())
        {
            (await RegisterAsync(("game", "cosmere"), ("version", "Edition2014"))).Should().Be(HttpStatusCode.BadRequest, "an edition");
            (await RegisterAsync(("game", "cosmere"), ("bookType", "Core"))).Should().Be(HttpStatusCode.BadRequest, "a book type");
            (await RegisterAsync(("game", "cosmere"), ("fivetoolsSourceKey", "PHB"))).Should().Be(HttpStatusCode.BadRequest, "a key");
            (await RegisterAsync(("game", "pathfinder"), ("version", "Edition2014"))).Should().Be(HttpStatusCode.BadRequest, "no fallback");
            (await RegisterAsync(("game", "cosmere"))).Should().Be(HttpStatusCode.BadRequest, "no world");
            (await RegisterAsync(("game", "cosmere"), ("world", "Elsewhere"))).Should().Be(HttpStatusCode.BadRequest, "an unknown world");
            (await RegisterAsync(("game", "cosmere"), ("world", "1"))).Should().Be(HttpStatusCode.BadRequest, "a number");
            (await RegisterAsync(("version", "Edition2014"), ("world", "Mistborn"))).Should().Be(HttpStatusCode.BadRequest, "D&D");
            (await RegisterAsync(("game", "cosmere"), ("world", "Mistborn"))).Should().Be(HttpStatusCode.BadRequest, "no answer on adventure");
            (await RegisterAsync(("game", "cosmere"), ("world", "Mistborn"), ("adventure", "maybe"))).Should().Be(HttpStatusCode.BadRequest, "no such answer");
            (await RegisterAsync(("version", "Edition2014"), ("adventure", "false"))).Should().Be(HttpStatusCode.BadRequest, "D&D takes no answer");
        }

        await tracker.DidNotReceiveWithAnyArgs().CreateAsync(default!, TestContext.Current.CancellationToken);

        (await RegisterAsync(("game", "cosmere"), ("world", "mistborn"), ("adventure", "TRUE"))).Should().Be(HttpStatusCode.Created);
        await tracker.Received(1).CreateAsync(
            Arg.Is<IngestionRecord>(r => r.GameSystem == GameSystem.Cosmere && r.Version == "" && r.World == CosmereWorld.Mistborn && r.IsAdventure),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task The_DnD_routes_refuse_a_Cosmere_book()
    {
        // The routes' own services, so that a route that lets the book through answers instead of failing to bind.
        var (client, tracker, queue, _) = await BuildClientAsync(services =>
        {
            var loader = new CanonicalJsonLoader();
            services.AddSingleton(loader);
            services.AddSingleton(new CanonicalBookLocks());
            services.AddSingleton(Substitute.For<IOverridesApplier>());
            services.AddSingleton(Substitute.For<IEntityVectorStore>());
            services.AddSingleton(new StructuredFactProjector(Substitute.For<IDbContextFactory<AppDbContext>>()));
            services.AddSingleton(new EntityFieldFillService(loader, new CanonicalJsonWriter(), _booksDir, _booksDir));
            IReadOnlyDictionary<EntityType, EntityBackfillService> backfill = new Dictionary<EntityType, EntityBackfillService>();
            services.AddSingleton(backfill);
            services.AddSingleton(new FivetoolsCoverageService(backfill, _booksDir));
        });
        var book = MakeRecord();
        book.GameSystem = GameSystem.Cosmere;
        tracker.GetByIdAsync(1, Arg.Any<CancellationToken>()).Returns(book);

        using var _ = new AssertionScope();
        foreach (var (method, route) in new[]
        {
            (HttpMethod.Post, "ingest-blocks"),
            (HttpMethod.Post, "apply-overrides"),
            (HttpMethod.Post, "sync-related-lore"),
            (HttpMethod.Post, "fill-fields"),
            (HttpMethod.Post, "project-structured"),
            (HttpMethod.Get, "coverage"),
            (HttpMethod.Get, "entity-recall?type=Spell"),
        })
        {
            using var request = new HttpRequestMessage(method, "/admin/books/1/" + route);
            var response = await client.SendAsync(request, TestContext.Current.CancellationToken);
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest, route);
        }

        queue.DidNotReceiveWithAnyArgs().TryEnqueue(default!);
    }

    private async Task RegisterBook_ValidPdf_Returns201()
    {
        var (client, tracker, _, _) = await BuildClientAsync();
        tracker.CreateAsync(Arg.Any<IngestionRecord>(), Arg.Any<CancellationToken>())
            .Returns(MakeRecord());

        using var content = new MultipartFormDataContent();
        content.Add(new ByteArrayContent([0x25, 0x50, 0x44, 0x46]), "file", "test.pdf");
        content.Add(new StringContent("Edition2014"), "version");
        content.Add(new StringContent("Player's Handbook"), "displayName");

        var response = await client.PostAsync("/admin/books/register", content, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        await tracker.Received(1).CreateAsync(
            Arg.Is<IngestionRecord>(r => r.DisplayName == "Player's Handbook"),
            Arg.Any<CancellationToken>());
    }

    private async Task RegisterBook_NonPdfExtension_Returns400()
    {
        var (client, _, _, _) = await BuildClientAsync();

        using var content = new MultipartFormDataContent();
        content.Add(new ByteArrayContent([0x00]), "file", "test.docx");
        content.Add(new StringContent("5e"), "version");
        content.Add(new StringContent("PHB"), "displayName");

        var response = await client.PostAsync("/admin/books/register", content, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private async Task RegisterBook_InvalidVersion_Returns400()
    {
        var (client, _, _, _) = await BuildClientAsync();

        using var content = new MultipartFormDataContent();
        content.Add(new ByteArrayContent([0x25, 0x50, 0x44, 0x46]), "file", "test.pdf");
        content.Add(new StringContent("invalid_version"), "version");
        content.Add(new StringContent("PHB"), "displayName");

        var response = await client.PostAsync("/admin/books/register", content, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private async Task RegisterBook_WithBookType_StoresParsedValue()
    {
        var (client, tracker, _, _) = await BuildClientAsync();
        tracker.CreateAsync(Arg.Any<IngestionRecord>(), Arg.Any<CancellationToken>())
            .Returns(MakeRecord());

        using var content = new MultipartFormDataContent();
        content.Add(new ByteArrayContent([0x25, 0x50, 0x44, 0x46]), "file", "test.pdf");
        content.Add(new StringContent("Edition2014"), "version");
        content.Add(new StringContent("Player's Handbook"), "displayName");
        content.Add(new StringContent("supplement"), "bookType"); // case-insensitive

        var response = await client.PostAsync("/admin/books/register", content, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        await tracker.Received(1).CreateAsync(
            Arg.Is<IngestionRecord>(r => r.BookType == DndMcpAICsharpFun.Domain.BookType.Supplement),
            Arg.Any<CancellationToken>());
    }

    // GET /admin/books
    private async Task GetAllBooks_defaults_to_50_and_caps_at_200()
    {
        var (client, tracker, _, _) = await BuildClientAsync();
        tracker.GetPageAsync(Arg.Any<BookListQuery>(), Arg.Any<CancellationToken>()).Returns(new BookRecordPage([], 0));
        var ct = TestContext.Current.CancellationToken;

        await client.GetAsync("/admin/books", ct);
        await client.GetAsync("/admin/books?limit=5000&offset=7", ct);

        await tracker.Received(1).GetPageAsync(
            Arg.Is<BookListQuery>(q => q.PageSize == 50 && q.Skip == 0), Arg.Any<CancellationToken>());
        await tracker.Received(1).GetPageAsync(
            Arg.Is<BookListQuery>(q => q.PageSize == 200 && q.Skip == 7), Arg.Any<CancellationToken>());
    }

    private async Task GetAllBooks_passes_search_and_edition_and_rejects_a_bad_edition()
    {
        var (client, tracker, _, _) = await BuildClientAsync();
        tracker.GetPageAsync(Arg.Any<BookListQuery>(), Arg.Any<CancellationToken>()).Returns(new BookRecordPage([], 0));
        var ct = TestContext.Current.CancellationToken;

        (await client.GetAsync("/admin/books?search=phb&edition=2024", ct)).StatusCode.Should().Be(HttpStatusCode.OK);
        (await client.GetAsync("/admin/books?edition=1999", ct)).StatusCode.Should().Be(HttpStatusCode.BadRequest);

        await tracker.Received(1).GetPageAsync(
            Arg.Is<BookListQuery>(q => q.Search == "phb" && q.Edition == DndMcpAICsharpFun.Domain.DndVersion.Edition2024),
            Arg.Any<CancellationToken>());
    }

    private async Task GetAllBooks_sends_cache_headers_and_answers_a_matching_ETag_with_304()
    {
        var (client, tracker, _, _) = await BuildClientAsync();
        tracker.GetPageAsync(Arg.Any<BookListQuery>(), Arg.Any<CancellationToken>())
            .Returns(new BookRecordPage([MakeRecord()], 1));
        var ct = TestContext.Current.CancellationToken;

        var first = await client.GetAsync("/admin/books", ct);
        var etag = first.Headers.ETag;

        etag.Should().NotBeNull();
        etag!.IsWeak.Should().BeTrue();
        first.Headers.CacheControl!.ToString().Should().Be("max-age=30, private");

        using var again = new HttpRequestMessage(HttpMethod.Get, "/admin/books");
        again.Headers.IfNoneMatch.Add(etag);
        var second = await client.SendAsync(again, ct);

        second.StatusCode.Should().Be(HttpStatusCode.NotModified);
        (await second.Content.ReadAsStringAsync(ct)).Should().BeEmpty();
        second.Headers.ETag.Should().Be(etag);
    }

    private async Task GetAllBooks_a_changed_record_gives_a_new_ETag_and_a_full_response()
    {
        var (client, tracker, _, _) = await BuildClientAsync();
        var record = MakeRecord();
        tracker.GetPageAsync(Arg.Any<BookListQuery>(), Arg.Any<CancellationToken>()).Returns(_ => new BookRecordPage([record], 1));
        var ct = TestContext.Current.CancellationToken;
        var etag = (await client.GetAsync("/admin/books", ct)).Headers.ETag!;

        record.Status = IngestionStatus.EntitiesIngested;
        record.LastActionAt = new DateTime(2026, 12, 14, 9, 0, 0, DateTimeKind.Utc);
        using var again = new HttpRequestMessage(HttpMethod.Get, "/admin/books");
        again.Headers.IfNoneMatch.Add(etag);
        var second = await client.SendAsync(again, ct);

        second.StatusCode.Should().Be(HttpStatusCode.OK);
        second.Headers.ETag.Should().NotBe(etag);
    }

    // DELETE /admin/books/{id}
    private async Task DeleteBook_Deleted_Returns204()
    {
        var (client, _, _, deletionService) = await BuildClientAsync();
        deletionService.DeleteBookAsync(1, Arg.Any<CancellationToken>())
            .Returns(DeleteBookResult.Deleted);

        var response = await client.DeleteAsync("/admin/books/1", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    private async Task DeleteBook_NotFound_Returns404()
    {
        var (client, _, _, deletionService) = await BuildClientAsync();
        deletionService.DeleteBookAsync(99, Arg.Any<CancellationToken>())
            .Returns(DeleteBookResult.NotFound);

        var response = await client.DeleteAsync("/admin/books/99", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    private async Task DeleteBook_Conflict_Returns409()
    {
        var (client, _, _, deletionService) = await BuildClientAsync();
        deletionService.DeleteBookAsync(1, Arg.Any<CancellationToken>())
            .Returns(DeleteBookResult.Conflict);

        var response = await client.DeleteAsync("/admin/books/1", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    // POST /admin/books/{id}/ingest-blocks
    private async Task IngestBlocks_RecordNotFound_Returns404()
    {
        var (client, tracker, _, _) = await BuildClientAsync();
        tracker.GetByIdAsync(99, Arg.Any<CancellationToken>()).Returns((IngestionRecord?)null);

        var response = await client.PostAsync("/admin/books/99/ingest-blocks", null, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    private async Task IngestBlocks_AlreadyProcessing_Returns409()
    {
        var (client, tracker, _, _) = await BuildClientAsync();
        tracker.GetByIdAsync(1, Arg.Any<CancellationToken>())
            .Returns(MakeRecord(1, IngestionStatus.Processing));

        var response = await client.PostAsync("/admin/books/1/ingest-blocks", null, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    private async Task IngestBlocks_Success_Returns202_AndEnqueues()
    {
        var (client, tracker, queue, _) = await BuildClientAsync();
        tracker.GetByIdAsync(1, Arg.Any<CancellationToken>()).Returns(MakeRecord(1));
        queue.TryEnqueue(Arg.Any<IngestionWorkItem>()).Returns(true);

        var response = await client.PostAsync("/admin/books/1/ingest-blocks", null, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Accepted, response.StatusCode);
        queue.Received(1).TryEnqueue(Arg.Is<IngestionWorkItem>(w =>
            w.Type == IngestionWorkType.IngestBlocks && w.BookId == 1));
    }

    // POST /admin/books/register — fivetoolsSourceKey tests

    private async Task RegisterBook_WithValidSourceKey_StoresKey()
    {
        var (client, tracker, _, _) = await BuildClientAsync();
        tracker.CreateAsync(Arg.Any<IngestionRecord>(), Arg.Any<CancellationToken>())
            .Returns(MakeRecord());

        using var content = new MultipartFormDataContent();
        content.Add(new ByteArrayContent([0x25, 0x50, 0x44, 0x46]), "file", "test.pdf");
        content.Add(new StringContent("Edition2014"), "version");
        content.Add(new StringContent("Player's Handbook"), "displayName");
        content.Add(new StringContent("PHB"), "fivetoolsSourceKey");

        var response = await client.PostAsync("/admin/books/register", content, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        await tracker.Received(1).CreateAsync(
            Arg.Is<IngestionRecord>(r => r.FivetoolsSourceKey == "PHB"),
            Arg.Any<CancellationToken>());
    }

    private async Task RegisterBook_WithUnknownSourceKey_Returns422()
    {
        var (client, _, _, _) = await BuildClientAsync();

        using var content = new MultipartFormDataContent();
        content.Add(new ByteArrayContent([0x25, 0x50, 0x44, 0x46]), "file", "test.pdf");
        content.Add(new StringContent("Edition2014"), "version");
        content.Add(new StringContent("Player's Handbook"), "displayName");
        content.Add(new StringContent("NOTABOOK"), "fivetoolsSourceKey");

        var response = await client.PostAsync("/admin/books/register", content, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
    }

    private async Task RegisterBook_NoSourceKey_ResponseIncludesSuggestedSources()
    {
        var (client, tracker, _, _) = await BuildClientAsync();
        tracker.CreateAsync(Arg.Any<IngestionRecord>(), Arg.Any<CancellationToken>())
            .Returns(MakeRecord());

        using var content = new MultipartFormDataContent();
        content.Add(new ByteArrayContent([0x25, 0x50, 0x44, 0x46]), "file", "test.pdf");
        content.Add(new StringContent("Edition2014"), "version");
        content.Add(new StringContent("Player's Handbook"), "displayName");
        // No fivetoolsSourceKey

        var response = await client.PostAsync("/admin/books/register", content, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        Assert.Contains("suggestedSources", body, StringComparison.OrdinalIgnoreCase);
    }
}