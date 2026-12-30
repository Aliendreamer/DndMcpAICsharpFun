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

    [Fact]
    public void A_row_offers_only_what_its_book_can_do_and_nothing_while_a_job_runs()
    {
        BooksTabModel.ActionsFor(Row(canExtract: false)).Should().NotContain(BookAction.ExtractEntities);
        BooksTabModel.ActionsFor(Row(canExtract: true)).Should().Contain(BookAction.ExtractEntities);
        // Delete has its own button and confirm flow.
        BooksTabModel.ActionsFor(Row(canExtract: true)).Should().NotContain(BookAction.Delete);

        var running = new BookJobState(BookAction.IngestText, DateTimeOffset.UnixEpoch, 0, 0, null);
        BooksTabModel.ActionsFor(Row(running: running)).Should().BeEmpty();

        var noPdf = BooksTabModel.ActionsFor(Row(hasFile: false));
        noPdf.Should().NotContain(BookAction.IngestText).And.NotContain(BookAction.RenderPages);
        noPdf.Should().Contain(BookAction.ApplyOverrides);
    }

    [Fact]
    public void A_Cosmere_row_offers_only_reading_searching_and_drawing_its_pages()
    {
        var cosmere = Row(canExtract: true) with { Game = GameSystem.Cosmere };

        BooksTabModel.ActionsFor(cosmere).Should().Equal(
            BookAction.ExtractEntities, BookAction.ReembedEntities, BookAction.RenderPages);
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

}