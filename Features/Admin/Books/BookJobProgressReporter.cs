using DndMcpAICsharpFun.Features.Ingestion;

namespace DndMcpAICsharpFun.Features.Admin.Books;

/// <summary>Forwards a job's progress to <see cref="BookJobTracker"/> synchronously (not <c>Progress&lt;T&gt;</c>, which posts).</summary>
public sealed class BookJobProgressReporter(BookJobTracker jobs, int bookId) : IProgress<BookJobProgress>
{
    public void Report(BookJobProgress p) => jobs.Report(bookId, p.Done, p.Total, p.Note);
}
