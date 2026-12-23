using AwesomeAssertions;

using Bunit;

using DndMcpAICsharpFun.CompanionUI.Pages.Admin;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Admin;
using DndMcpAICsharpFun.Features.Admin.Books;
using DndMcpAICsharpFun.Features.Entities;
using DndMcpAICsharpFun.Features.Ingestion;
using DndMcpAICsharpFun.Features.Ingestion.Entities;
using DndMcpAICsharpFun.Features.Ingestion.EntityExtraction;
using DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion;
using DndMcpAICsharpFun.Features.Ingestion.Programmatic;
using DndMcpAICsharpFun.Features.Ingestion.Tracking;
using DndMcpAICsharpFun.Features.Resolution;
using DndMcpAICsharpFun.Features.VectorStore.Entities;
using DndMcpAICsharpFun.Infrastructure.Ingestion;
using DndMcpAICsharpFun.Infrastructure.Persistence;
using DndMcpAICsharpFun.Tests.Admin;

using Microsoft.AspNetCore.Components.Web;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

using ZiggyCreatures.Caching.Fusion;

namespace DndMcpAICsharpFun.Tests.Components;

/// <summary>The admin Books page over the real service with a substitute tracker: its dialogs.</summary>
public sealed class AdminBooksPageTests : IDisposable
{
    private readonly BunitContext _ctx = new();
    private readonly string _dir = Directory.CreateTempSubdirectory("books-page-").FullName;
    private readonly IIngestionTracker _tracker = Substitute.For<IIngestionTracker>();
    private readonly ServiceProvider _sp;

    public AdminBooksPageTests()
    {
        var services = new ServiceCollection();
        services.AddSingleton(_tracker);
        _sp = services.BuildServiceProvider();
    }

    public void Dispose()
    {
        _ctx.Dispose();
        _sp.Dispose();
        Directory.Delete(_dir, recursive: true);
    }

    private IngestionRecord Book(int id, string? sourceKey)
    {
        var path = Path.Combine(_dir, $"b{id}.pdf");
        File.WriteAllText(path, "%PDF");
        return new IngestionRecord
        {
            Id = id,
            DisplayName = $"Book {id}",
            FileName = $"b{id}.pdf",
            FilePath = path,
            Version = "2014",
            FivetoolsSourceKey = sourceKey,
            Status = IngestionStatus.EntitiesIngested,
        };
    }

    private IRenderedComponent<AdminBooks> Render(params IngestionRecord[] records)
    {
        _tracker.GetPageAsync(Arg.Any<BookListQuery>(), Arg.Any<CancellationToken>())
            .Returns(new BookRecordPage(records, records.Length));
        var time = TimeProvider.System;
        var jobs = new BookJobTracker(_sp.GetRequiredService<IServiceScopeFactory>(), time, NullLogger<BookJobTracker>.Instance);
        var loader = new CanonicalJsonLoader();
        var canonical = Path.Combine(_dir, "canonical");
        var coverage = new FivetoolsCoverageService(new Dictionary<DndMcpAICsharpFun.Domain.Entities.EntityType, EntityBackfillService>(), _dir);
        var registration = new BookRegistrationService(_tracker, new BookSourceRegistry(Path.Combine(_dir, "none.json")),
            Options.Create(new IngestionOptions { BooksPath = _dir }), NullLogger<BookRegistrationService>.Instance);
        _ctx.JSInterop.Mode = JSRuntimeMode.Loose;
        _ctx.AddAuthorization().SetAuthorized("admin");
        _ctx.Services.AddLogging();
        _ctx.Services.AddSingleton(jobs);
        _ctx.Services.AddSingleton(new BookAdminService(
            _tracker, jobs, Substitute.For<IIngestionQueue>(), Substitute.For<IProgrammaticExtractionQueue>(),
            Substitute.For<IOverridesApplier>(), new EntityFieldFillService(loader, new CanonicalJsonWriter(), canonical, _dir), loader,
            Substitute.For<IEntityVectorStore>(), new StructuredFactProjector(Substitute.For<IDbContextFactory<AppDbContext>>()),
            new CanonicalBookLocks(), Substitute.For<IBookExtractorClient>(), Substitute.For<IBookDeletionService>(), coverage, registration,
            Options.Create(new IngestionOptions { BooksPath = _dir }),
            Options.Create(new EntityIngestionOptions { CanonicalDirectory = canonical }),
            Options.Create(new EntityExtractionOptions { CanonicalDirectory = canonical }),
            new FusionCache(new FusionCacheOptions()), new BookListCache(new FusionCache(new FusionCacheOptions()), jobs), time,
            new FakeUserStatus(), NullLogger<BookAdminService>.Instance));
        var cut = _ctx.Render<AdminBooks>();
        cut.WaitForAssertion(() => cut.FindAll("tbody tr").Should().HaveCount(records.Length), TimeSpan.FromSeconds(10));
        return cut;
    }

    private static AngleSharp.Dom.IElement CoverageButton(IRenderedComponent<AdminBooks> cut, int row) =>
        cut.FindAll("tbody tr")[row].QuerySelectorAll("button").Single(b => b.TextContent.Trim() == "Coverage");

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task A_late_coverage_answer_of_another_book_leaves_the_open_one_alone(bool fails)
    {
        var first = new TaskCompletionSource<IngestionRecord?>();
        var a = Book(1, "PHB");
        var b = Book(2, null);
        _tracker.GetByIdAsync(1, Arg.Any<CancellationToken>()).Returns(first.Task);
        _tracker.GetByIdAsync(2, Arg.Any<CancellationToken>()).Returns(b);
        var cut = Render(a, b);
        var opening = CoverageButton(cut, 0).ClickAsync(new());
        cut.Do(() => cut.Find(".spell-close").Click());
        cut.Do(() => CoverageButton(cut, 1).Click());
        cut.WaitForAssertion(() => cut.Find(".spell-dialog").TextContent.Should().Contain("no 5etools source key"), TimeSpan.FromSeconds(10));

        if (fails) first.SetException(new InvalidOperationException("boom"));
        else first.SetResult(a);
        await opening;

        cut.Find(".spell-dialog").TextContent.Should().Contain("Coverage: Book 2").And.Contain("no 5etools source key");
        cut.FindAll(".toast").Should().BeEmpty();
    }

    [Fact]
    public void A_dialog_takes_the_focus_and_closes_on_escape()
    {
        var cut = Render(Book(1, "PHB"));
        cut.Do(() => cut.FindAll("button").Single(b => b.TextContent.Trim() == "Register book").Click());
        cut.WaitForAssertion(() => _ctx.JSInterop.VerifyFocusAsyncInvoke());

        cut.Find(".spell-dialog").KeyDown(new KeyboardEventArgs { Key = "Escape" });

        cut.FindAll(".spell-dialog").Should().BeEmpty();
    }
}