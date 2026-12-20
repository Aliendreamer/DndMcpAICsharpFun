using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Admin.Books;
using DndMcpAICsharpFun.Features.Ingestion;
using DndMcpAICsharpFun.Features.Ingestion.Tracking;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

namespace DndMcpAICsharpFun.Tests.Admin;

public sealed class BookJobProgressReporterTests
{
    private static BookJobTracker NewTracker() => new(
        new ServiceCollection().BuildServiceProvider().GetRequiredService<IServiceScopeFactory>(),
        TimeProvider.System, NullLogger<BookJobTracker>.Instance);

    [Fact]
    public void Report_updates_a_held_job()
    {
        var jobs = NewTracker();
        jobs.TryStart(1, BookAction.ExtractEntities).Should().BeTrue();

        new BookJobProgressReporter(jobs, 1).Report(new BookJobProgress(3, 9, null));

        var state = jobs.Snapshot()[1];
        state.Done.Should().Be(3);
        state.Total.Should().Be(9);
    }

    [Fact]
    public void Report_without_a_held_job_is_ignored()
    {
        var jobs = NewTracker();

        var act = () => new BookJobProgressReporter(jobs, 1).Report(new BookJobProgress(3, 9, null));

        act.Should().NotThrow();
        jobs.Snapshot().Should().BeEmpty();
    }
}
