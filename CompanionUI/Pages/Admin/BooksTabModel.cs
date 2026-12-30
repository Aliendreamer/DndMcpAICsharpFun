using System.Globalization;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Admin.Books;

namespace DndMcpAICsharpFun.CompanionUI.Pages.Admin;

/// <summary>The decisions of the Books tab, kept out of the markup so they can be unit-tested.</summary>
public static class BooksTabModel
{
    /// <summary>The upload limit: the same 500 MB the host allows for the register route (Kestrel MaxRequestBodySize).</summary>
    public const long MaxPdfBytes = 500L * 1024 * 1024;

    /// <summary>The actions a row offers (Delete has its own button). A running row offers none.</summary>
    public static IReadOnlyList<BookAction> ActionsFor(BookRow row)
    {
        if (row.Running is not null) return [];

        var actions = new List<BookAction>();
        if (row.HasFile) actions.Add(BookAction.IngestText);
        if (row.CanExtract) actions.Add(BookAction.ExtractEntities);
        actions.Add(BookAction.ApplyOverrides);
        actions.Add(BookAction.FillFields);
        actions.Add(BookAction.ReembedEntities);
        actions.Add(BookAction.SyncRelatedLore);
        actions.Add(BookAction.RebuildRuleTables);
        if (row.HasFile) actions.Add(BookAction.RenderPages);
        var fitting = BookActions.For(row.Game);
        return actions.Where(fitting.Contains).ToList();
    }

    /// <summary>The progress line of the server-held Render all run.</summary>
    public static string RenderAllText(RenderAllState s) =>
        s.BooksTotal == 0
            ? "Rendering pages..."
            : $"Rendering pages: book {s.BooksDone} of {s.BooksTotal}" +
              (string.IsNullOrWhiteSpace(s.CurrentBook) ? "" : $" ({s.CurrentBook})");

    /// <summary>The delete confirmation: the typed text, trimmed, must equal the display name exactly (case-sensitive).</summary>
    public static bool DeleteConfirmMatches(string? typed, string displayName) =>
        string.Equals(typed?.Trim(), displayName.Trim(), StringComparison.Ordinal);

    public static string Label(BookAction action, GameSystem game = GameSystem.Dnd) => action switch
    {
        BookAction.ExtractEntities when game == GameSystem.Cosmere => "Read the book",
        BookAction.ReembedEntities when game == GameSystem.Cosmere => "Put into the search",
        BookAction.IngestText => "Ingest text",
        BookAction.ExtractEntities => "Extract entities",
        BookAction.ApplyOverrides => "Apply overrides",
        BookAction.FillFields => "Fill fields",
        BookAction.ReembedEntities => "Re-embed entities",
        BookAction.SyncRelatedLore => "Sync related lore and tags",
        BookAction.RebuildRuleTables => "Rebuild rule tables",
        BookAction.RenderPages => "Render pages",
        BookAction.Delete => "Delete",
        BookAction.UpdateSearch => "Search update",
        _ => action.ToString(),
    };

    /// <summary>Live progress while a job runs, otherwise the last outcome, otherwise a dash.</summary>
    public static string StateText(BookRow row)
    {
        if (row.Running is { } job)
        {
            var bareNote = job.Done == 0 && job.Total == 0 && !string.IsNullOrWhiteSpace(job.Note);
            if (bareNote) return $"Running: {Label(job.Action, row.Game)} - {job.Note}";
            var progress = job.Total > 0 ? $"{job.Done}/{job.Total}" : job.Done.ToString(CultureInfo.InvariantCulture);
            var note = string.IsNullOrWhiteSpace(job.Note) ? "" : $" - {job.Note}";
            return $"Running: {Label(job.Action, row.Game)} ({progress}){note}";
        }

        if (row.LastAction is not { } last) return "-";
        var outcome = row.LastActionOk == true ? "ok" : "failed";
        var when = row.LastActionAt is { } at
            ? " " + at.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture)
            : "";
        var message = string.IsNullOrWhiteSpace(row.LastActionMessage) ? "" : $" - {row.LastActionMessage}";
        return $"{Label(last, row.Game)} {outcome}{when}{message}";
    }
}