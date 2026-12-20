using AwesomeAssertions;

using DndMcpAICsharpFun.CompanionUI.Pages.Admin;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Admin.Books;

namespace DndMcpAICsharpFun.Tests.Admin;

public sealed class BooksTabModelTests
{
    private static BookRow Row(
        bool hasFile = true, bool canExtract = false, BookJobState? running = null,
        BookAction? last = null, bool? ok = null, string? message = null, DateTime? at = null) =>
        new(1, "Player's Handbook", "phb14", "PHB", 322, 400, IngestionStatus.EntitiesIngested, hasFile, canExtract,
            last, at, ok, message, running);

    [Theory]
    [InlineData(2, 5, "phb.pdf", "Rendering pages: book 2 of 5 (phb.pdf)")]
    [InlineData(2, 5, null, "Rendering pages: book 2 of 5")]
    [InlineData(2, 5, " ", "Rendering pages: book 2 of 5")]
    [InlineData(0, 0, null, "Rendering pages...")]
    public void RenderAllText_shows_book_progress(int done, int total, string? current, string expected) =>
        BooksTabModel.RenderAllText(new RenderAllState(DateTimeOffset.UnixEpoch, done, total, current)).Should().Be(expected);

    [Fact]
    public void ExtractEntities_is_offered_only_for_programmatic_books()
    {
        BooksTabModel.ActionsFor(Row(canExtract: false)).Should().NotContain(BookAction.ExtractEntities);
        BooksTabModel.ActionsFor(Row(canExtract: true)).Should().Contain(BookAction.ExtractEntities);
    }

    [Fact]
    public void A_running_row_offers_no_actions()
    {
        var running = new BookJobState(BookAction.IngestText, DateTimeOffset.UnixEpoch, 0, 0, null);
        BooksTabModel.ActionsFor(Row(running: running)).Should().BeEmpty();
    }

    [Fact]
    public void A_book_without_a_pdf_cannot_ingest_text_or_render_pages()
    {
        var actions = BooksTabModel.ActionsFor(Row(hasFile: false));
        actions.Should().NotContain(BookAction.IngestText).And.NotContain(BookAction.RenderPages);
        actions.Should().Contain(BookAction.ApplyOverrides);
    }

    [Fact]
    public void Delete_is_never_in_the_row_actions_list()
    {
        // Delete has its own button and confirm flow.
        BooksTabModel.ActionsFor(Row(canExtract: true)).Should().NotContain(BookAction.Delete);
    }

    [Theory]
    [InlineData("Player's Handbook", true)]
    [InlineData("  Player's Handbook  ", true)]
    [InlineData("player's handbook", false)]
    [InlineData("Player's", false)]
    [InlineData("", false)]
    public void Delete_confirm_needs_the_exact_name(string typed, bool expected) =>
        BooksTabModel.DeleteConfirmMatches(typed, "Player's Handbook").Should().Be(expected);

    [Fact]
    public void State_shows_progress_for_a_running_job()
    {
        var running = new BookJobState(BookAction.RenderPages, DateTimeOffset.UnixEpoch, 12, 0, "PHB");
        BooksTabModel.StateText(Row(running: running)).Should().Be("Running: Render pages (12) - PHB");

        var noCount = new BookJobState(BookAction.IngestText, DateTimeOffset.UnixEpoch, 0, 0, "Reading PDF");
        BooksTabModel.StateText(Row(running: noCount)).Should().Be("Running: Ingest text - Reading PDF");

        var withTotal = new BookJobState(BookAction.IngestText, DateTimeOffset.UnixEpoch, 5, 20, null);
        BooksTabModel.StateText(Row(running: withTotal)).Should().Be("Running: Ingest text (5/20)");
    }

    [Fact]
    public void State_shows_the_last_outcome_or_a_dash()
    {
        BooksTabModel.StateText(Row()).Should().Be("-");

        var at = new DateTime(2026, 12, 14, 9, 30, 0, DateTimeKind.Utc);
        BooksTabModel.StateText(Row(last: BookAction.ApplyOverrides, ok: true, message: "Applied 3", at: at))
            .Should().Be("Apply overrides ok 2026-12-14 09:30 - Applied 3");
        BooksTabModel.StateText(Row(last: BookAction.FillFields, ok: false, message: "boom", at: at))
            .Should().Be("Fill fields failed 2026-12-14 09:30 - boom");
    }
}
