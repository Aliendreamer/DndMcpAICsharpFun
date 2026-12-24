using AwesomeAssertions;
using AwesomeAssertions.Execution;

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

    [Fact]
    public void Delete_confirm_needs_the_exact_name()
    {
        using var _ = new AssertionScope();
        foreach (var (typed, expected) in new (string, bool)[]
        {
            ("Player's Handbook", true),
            ("  Player's Handbook  ", true),
            ("player's handbook", false),
            ("Player's", false),
            ("", false),
        })
            BooksTabModel.DeleteConfirmMatches(typed, "Player's Handbook").Should().Be(expected, "'{0}'", typed);
    }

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
}
