using System.Reflection;

using AwesomeAssertions;

using Bunit;

using DndMcpAICsharpFun.CompanionUI.Pages.Review;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Auth;
using DndMcpAICsharpFun.Features.Cosmere;
using DndMcpAICsharpFun.Features.Ingestion.Programmatic;
using DndMcpAICsharpFun.Features.Ingestion.Tracking;
using DndMcpAICsharpFun.Infrastructure.Ingestion;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;
using DndMcpAICsharpFun.Tests.Cosmere;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace DndMcpAICsharpFun.Tests.Components;

public sealed class CosmereReviewPageTests : IDisposable
{
    private readonly BunitContext _ctx = new();

    public void Dispose() => _ctx.Dispose();

    // The Cosmere review is a part of the Review page; an address of its own would need its own check.
    [Fact]
    public void Only_an_admin_gets_to_any_review_page()
    {
        // ReviewRedirect only sends the old address on to the guarded page.
        var pages = typeof(Review).Assembly.GetTypes()
            .Where(t => t.Namespace == typeof(Review).Namespace && t != typeof(ReviewRedirect)
                        && t.GetCustomAttributes<RouteAttribute>().Any())
            .ToList();

        pages.Should().Contain(typeof(Review)).And.OnlyContain(t =>
            t.GetCustomAttributes<AuthorizeAttribute>().Any(a => a.Policy == AuthPolicies.Admin));
    }

    [Fact]
    public void A_record_is_opened_beside_its_marked_page_and_approved()
    {
        var tracker = Substitute.For<IIngestionTracker>();
        tracker.GetAllAsync(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<CancellationToken>()).Returns(new List<IngestionRecord>
        {
            new() { Id = 1, DisplayName = "Some World", GameSystem = GameSystem.Cosmere, FilePath = "/books/w.pdf" },
        });
        var store = Substitute.For<ICosmereRecordStore>();
        var record = CosmereSample.Record(otherPages: [3], questions: [new CosmereQuestion("complete", 7, "made up")]);
        var old = new RecordApproval("some-world.weapon.old", "s", "r", DateTimeOffset.UnixEpoch);
        store.LoadAsync(CosmereSample.Slug, Arg.Any<CancellationToken>())
            .Returns(RecordOverlay.Apply(CosmereSample.File(record), new([], [old])));
        var extractor = Substitute.For<IBookExtractorClient>();
        extractor.GetPageImageAsync("w.pdf", 7, Arg.Any<CancellationToken>()).Returns([1]);
        _ctx.Services.AddSingleton(tracker);
        _ctx.Services.AddSingleton(store);
        _ctx.Services.AddSingleton(extractor);
        _ctx.Services.AddSingleton(Options.Create(new IngestionOptions { BooksPath = "/books" }));
        _ctx.Services.AddSingleton(new DbSessionContext(NullLogger<DbSessionContext>.Instance));

        var cut = _ctx.Render<CosmereReview>();
        cut.Find("button.review-item").Click();
        // The record's own page opens first, also when it has an earlier one.
        cut.WaitForAssertion(() => cut.FindAll(".review-image-wrap .review-box").Should().ContainSingle());

        cut.Find(".review-image-wrap").Click();
        cut.WaitForAssertion(() => _ctx.JSInterop.VerifyFocusAsyncInvoke());
        cut.Find(".review-zoom").KeyDown("Escape");
        cut.FindAll(".review-zoom").Should().BeEmpty();

        cut.Find(".review-actions input").Change("looked");
        cut.Find(".review-actions button.btn--ghost").Click();

        cut.WaitForAssertion(() => store.Received(1).ApproveAsync(
            CosmereSample.Slug, CosmereSample.Id, Arg.Any<string>(), "looked", Arg.Any<CancellationToken>()));

        Button("Remove").Click();
        Button("Keep").Click();
        store.DidNotReceiveWithAnyArgs().RemoveGoneAsync("", "", null, Xunit.TestContext.Current.CancellationToken);
        Button("Remove").Click();
        Button("Remove").Click();
        cut.WaitForAssertion(() => store.Received(1)
            .RemoveGoneAsync(CosmereSample.Slug, "some-world.weapon.old", null, Arg.Any<CancellationToken>()));

        AngleSharp.Dom.IElement Button(string text) =>
            cut.FindAll(".review-gone button").Single(b => b.TextContent.Trim() == text);
    }

    // A record's id is made from the book's words, and a failure's own text can quote them.
    [Fact]
    public void A_failure_never_writes_book_words_into_the_log()
    {
        const string words = "words of the book";
        var tracker = Substitute.For<IIngestionTracker>();
        tracker.GetAllAsync(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<CancellationToken>()).Returns(new List<IngestionRecord>
        {
            new() { Id = 1, DisplayName = "Some World", GameSystem = GameSystem.Cosmere, FilePath = "/books/w.pdf" },
        });
        var store = Substitute.For<ICosmereRecordStore>();
        var old = new RecordApproval("some-world.weapon.old", "s", "r", DateTimeOffset.UnixEpoch);
        store.LoadAsync(CosmereSample.Slug, Arg.Any<CancellationToken>())
            .Returns(RecordOverlay.Apply(
                CosmereSample.File(CosmereSample.Record(questions: [new CosmereQuestion("complete", 7, "made up")])), new([], [old])));
        store.ApproveAsync("", "", "", "", Arg.Any<CancellationToken>())
            .ReturnsForAnyArgs(Task.FromException<string?>(new TimeoutException(words)));
        store.RemoveGoneAsync("", "", null, Arg.Any<CancellationToken>())
            .ReturnsForAnyArgs(Task.FromException<string?>(new TimeoutException(words)));
        var extractor = Substitute.For<IBookExtractorClient>();
        extractor.GetPageImageAsync("w.pdf", 7, Arg.Any<CancellationToken>())
            .Returns(Task.FromException<byte[]>(new InvalidOperationException(words)));
        var log = new LogText<CosmereReview>();
        _ctx.Services.AddSingleton(tracker);
        _ctx.Services.AddSingleton(store);
        _ctx.Services.AddSingleton(extractor);
        _ctx.Services.AddSingleton<ILogger<CosmereReview>>(log);
        _ctx.Services.AddSingleton(Options.Create(new IngestionOptions { BooksPath = "/books" }));
        _ctx.Services.AddSingleton(new DbSessionContext(NullLogger<DbSessionContext>.Instance));

        var cut = _ctx.Render<CosmereReview>();
        cut.Find("button.review-item").Click();
        cut.WaitForAssertion(() => log.Lines.Should().HaveCount(1));
        cut.Find(".review-actions input").Change("looked");
        cut.Find(".review-actions button.btn--ghost").Click();
        cut.WaitForAssertion(() => log.Lines.Should().HaveCount(2));
        cut.FindAll(".review-gone button").Single(b => b.TextContent.Trim() == "Remove").Click();
        cut.FindAll(".review-gone button").Single(b => b.TextContent.Trim() == "Remove").Click();
        cut.WaitForAssertion(() => log.Lines.Should().HaveCount(3));

        // The list of books fails to load: the fourth way to the log.
        tracker.GetAllAsync(0, 0, Arg.Any<CancellationToken>())
            .ReturnsForAnyArgs(Task.FromException<List<IngestionRecord>>(new InvalidOperationException(words)));
        _ctx.Render<CosmereReview>();
        cut.WaitForAssertion(() => log.Lines.Should().HaveCount(4));

        log.Lines.Should().NotContain(l => l.Contains(words) || l.Contains(CosmereSample.Id) || l.Contains(old.RecordId));
    }

    private sealed class LogText<T> : ILogger<T>
    {
        public List<string> Lines { get; } = [];

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception,
            Func<TState, Exception?, string> formatter) => Lines.Add($"{formatter(state, exception)} {exception}");
    }
}