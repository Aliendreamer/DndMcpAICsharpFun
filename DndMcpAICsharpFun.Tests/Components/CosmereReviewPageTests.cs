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
        var record = CosmereSample.Record(questions: [new CosmereQuestion("complete", 7, "made up")]);
        store.LoadAsync(CosmereSample.Slug, Arg.Any<CancellationToken>())
            .Returns(RecordOverlay.Apply(CosmereSample.File(record), RecordOverrides.None));
        var extractor = Substitute.For<IBookExtractorClient>();
        extractor.GetPageImageAsync("w.pdf", 7, Arg.Any<CancellationToken>()).Returns([1]);
        _ctx.Services.AddSingleton(tracker);
        _ctx.Services.AddSingleton(store);
        _ctx.Services.AddSingleton(extractor);
        _ctx.Services.AddSingleton(Options.Create(new IngestionOptions { BooksPath = "/books" }));
        _ctx.Services.AddSingleton(new DbSessionContext(NullLogger<DbSessionContext>.Instance));

        var cut = _ctx.Render<CosmereReview>();
        cut.Find("button.review-item").Click();
        cut.WaitForAssertion(() => cut.FindAll(".review-image-wrap .review-box").Should().ContainSingle());
        cut.Find(".review-actions input").Change("looked");
        cut.Find(".review-actions button.btn--ghost").Click();

        cut.WaitForAssertion(() => store.Received(1)
            .ApproveAsync(CosmereSample.Slug, CosmereSample.Id, "looked", Arg.Any<CancellationToken>()));
    }
}