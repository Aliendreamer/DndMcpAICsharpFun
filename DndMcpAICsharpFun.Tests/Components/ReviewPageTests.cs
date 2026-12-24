using System.Text.Json;

using AwesomeAssertions;

using Bunit;

using DndMcpAICsharpFun.CompanionUI.Pages.Review;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Admin;
using DndMcpAICsharpFun.Features.Admin.Review;
using DndMcpAICsharpFun.Features.Entities;
using DndMcpAICsharpFun.Features.Ingestion.Entities;
using DndMcpAICsharpFun.Features.Ingestion.EntityExtraction;
using DndMcpAICsharpFun.Features.Ingestion.Programmatic;
using DndMcpAICsharpFun.Features.Ingestion.Tracking;
using DndMcpAICsharpFun.Infrastructure.Ingestion;
using DndMcpAICsharpFun.Tests.Combat.Live;

using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace DndMcpAICsharpFun.Tests.Components;

/// <summary>The admin Review page over the real review service and a canonical file; page images are answered by the test.</summary>
public sealed class ReviewPageTests : IDisposable
{
    private const string Slug = "t14-book";

    private readonly BunitContext _ctx = new();
    private readonly string _dir = Directory.CreateTempSubdirectory("review-page-").FullName;
    private readonly IBookExtractorClient _client = Substitute.For<IBookExtractorClient>();

    /// <summary>Page image requests not yet answered, in the order they were made; empty while images answer at once.</summary>
    private readonly List<TaskCompletionSource<byte[]>> _held = [];

    private bool _hold;

    private readonly CanonicalBookLocks _locks = new();
    private readonly CapturingLogs _logs = new();

    public void Dispose()
    {
        _ctx.Dispose();
        Directory.Delete(_dir, recursive: true);
    }

    private static EntityEnvelope Monster(string slug, string name) => new(
        $"{Slug}.monster.{slug}", EntityType.Monster, name, "T14", "Edition2014", 7,
        new FirstAppearance("T14", "Edition2014", 7), [], [], name + " text",
        JsonDocument.Parse("""{"cr":"1"}""").RootElement.Clone(),
        DataSource: DataSources.Programmatic, Authority: "book",
        NeedsReview: true, Disposition: EntityDisposition.NeedsReview, Checks: [],
        Provenance: new EntityProvenance([new ProvenancePage(7, [new PageBox(10, 20, 110, 220)])]));

    private async Task<IRenderedComponent<Review>> RenderAsync(IReadOnlyList<EntityEnvelope>? entries = null)
    {
        var file = new CanonicalJsonFile("2", new CanonicalBookMetadata("T14", "Edition2014", "h", Slug),
            entries ?? [Monster("goblin", "Goblin"), Monster("orc", "Orc")]);
        await new CanonicalJsonWriter().WriteAsync(Path.Combine(_dir, Slug + ".json"), file, CancellationToken.None);

        var tracker = Substitute.For<IIngestionTracker>();
        tracker.GetAllAsync(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<CancellationToken>()).Returns(new List<IngestionRecord>
        {
            new() { Id = 1, DisplayName = Slug, FilePath = "/books/t14.pdf", FileName = "t14.pdf", FileHash = "h", Version = "Edition2014" },
        });
        _client.GetPageImageAsync(Arg.Any<string>(), Arg.Any<int>(), Arg.Any<CancellationToken>()).Returns(_ =>
        {
            if (!_hold) return Task.FromResult<byte[]>([0]);
            var answer = new TaskCompletionSource<byte[]>();
            _held.Add(answer);
            return answer.Task;
        });

        var entities = Options.Create(new EntityIngestionOptions { CanonicalDirectory = _dir });
        _ctx.JSInterop.Mode = JSRuntimeMode.Loose;
        _ctx.AddAuthorization().SetAuthorized("admin");
        _ctx.Services.AddSingleton(new EntityReviewService(
            new CanonicalJsonLoader(), new CanonicalJsonWriter(), new OverridesStore(entities), new ReviewReindexQueue(), _client, tracker,
            entities, Options.Create(new IngestionOptions { BooksPath = "/books" }), _locks, TimeProvider.System));
        _ctx.Services.AddLogging(b => b.AddProvider(_logs));
        _ctx.Services.AddSingleton(new EntitySchemaProvider(
            Options.Create(new EntityExtractionOptions { SchemasDirectory = _dir }), NullLogger<EntitySchemaProvider>.Instance));

        var cut = _ctx.Render<Review>();
        cut.WaitForAssertion(() => cut.Find(".review-image-wrap img"), TimeSpan.FromSeconds(10));
        return cut;
    }

    private static AngleSharp.Dom.IElement Item(IRenderedComponent<Review> cut, string name) =>
        cut.FindAll("button.review-item").Single(b => b.QuerySelector(".review-item-name")!.TextContent == name);

    private static AngleSharp.Dom.IElement SaveButton(IRenderedComponent<Review> cut) =>
        cut.Find(".review-actions button.btn--primary");

    private static void TypeNameAndReason(IRenderedComponent<Review> cut)
    {
        cut.Do(() => cut.Find("textarea#f-name").Change("Goblin Chief"));
        cut.Do(() => cut.Find(".review-actions input").Change("typo"));
    }

    [Fact]
    public async Task A_second_save_while_the_first_runs_is_ignored()
    {
        var cut = await RenderAsync();
        TypeNameAndReason(cut);
        Task first, second;
        using (await _locks.AcquireAsync(Slug, CancellationToken.None))
        {
            first = SaveButton(cut).ClickAsync(new());
            cut.WaitForAssertion(() => SaveButton(cut).HasAttribute("disabled").Should().BeTrue(), TimeSpan.FromSeconds(10));
            second = SaveButton(cut).ClickAsync(new());
        }
        await Task.WhenAll(first, second);

        cut.WaitForAssertion(() => cut.Find(".toast").TextContent.Should().Be("Saved 1 override(s)."), TimeSpan.FromSeconds(10));
        cut.Find(".toast").GetAttribute("role").Should().Be("status");
        SaveButton(cut).HasAttribute("disabled").Should().BeFalse();
    }

    [Fact]
    public async Task A_save_with_nothing_changed_says_so_and_is_not_logged()
    {
        var cut = await RenderAsync();

        await SaveButton(cut).ClickAsync(new());

        var toast = cut.Find(".toast--error");
        toast.TextContent.Should().Be("Nothing changed.");
        toast.GetAttribute("role").Should().Be("alert");
        _logs.Items.Should().NotContain(l => l.Level >= LogLevel.Warning);
    }

    [Fact]
    public async Task A_long_list_is_drawn_50_at_a_time_and_the_next_entry_opens_past_them()
    {
        var wait = TimeSpan.FromSeconds(10);
        var cut = await RenderAsync([.. Enumerable.Range(0, 120).Select(i => Monster($"m{i:000}", $"M{i:000}"))]);
        cut.FindAll("button.review-item").Should().HaveCount(50);
        // Without "Flagged only" a declined entry stays in the list, so the next one is the 51st.
        cut.Do(() => cut.Find(".review-toggle input").Change(false));
        cut.Do(() => Item(cut, "M049").Click());
        cut.WaitForAssertion(() => cut.Find(".review-entity-head h2").TextContent.Should().Be("M049"), wait);

        cut.Do(() => cut.Find(".review-actions input").Change("junk"));
        cut.Do(() => cut.FindAll(".review-actions button").Single(b => b.TextContent == "Decline").Click());

        cut.WaitForAssertion(() => cut.Find("button.review-item.selected .review-item-name").TextContent.Should().Be("M050"), wait);
        cut.FindAll("button.review-item").Should().HaveCount(100);
        cut.Do(() => cut.Find("button.review-more").Click());
        cut.WaitForAssertion(() => cut.FindAll("button.review-item").Should().HaveCount(120), wait);
        cut.FindAll("button.review-more").Should().BeEmpty();
    }

    [Fact]
    public async Task An_unexpected_failure_is_shown_and_logged_without_the_typed_text()
    {
        var cut = await RenderAsync();
        TypeNameAndReason(cut);
        File.Delete(Path.Combine(_dir, Slug + ".json"));

        await SaveButton(cut).ClickAsync(new());

        cut.Find(".toast--error").TextContent.Should().StartWith("Failed: ");
        var logged = _logs.Items.Should().ContainSingle(l => l.Level == LogLevel.Warning).Subject.Message;
        logged.Should().Contain($"{Slug}.monster.goblin").And.NotContain("Goblin Chief").And.NotContain("typo");
    }

    [Fact]
    public async Task A_late_page_image_of_the_entry_left_behind_is_dropped()
    {
        var cut = await RenderAsync();
        _hold = true;
        var goblin = Item(cut, "Goblin").ClickAsync(new());
        cut.WaitForAssertion(() => _held.Should().HaveCount(1), TimeSpan.FromSeconds(10));
        var orc = Item(cut, "Orc").ClickAsync(new());
        cut.WaitForAssertion(() => _held.Should().HaveCount(2), TimeSpan.FromSeconds(10));

        _held[1].SetResult([2]);
        await orc;
        _held[0].SetResult([1]);
        await goblin;

        cut.Find(".review-entity h2").TextContent.Should().Be("Orc");
        cut.Find(".review-image-wrap img").GetAttribute("src").Should().EndWith("," + Convert.ToBase64String([2]));
    }

}