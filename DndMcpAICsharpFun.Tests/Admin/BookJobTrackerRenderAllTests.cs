using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Admin.Books;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Time.Testing;

namespace DndMcpAICsharpFun.Tests.Admin;

public sealed class BookJobTrackerRenderAllTests
{
    private readonly FakeTimeProvider _clock = new(new DateTimeOffset(2026, 12, 20, 9, 0, 0, TimeSpan.Zero));
    private readonly BookJobTracker _tracker;

    public BookJobTrackerRenderAllTests()
    {
        var scopes = new ServiceCollection().BuildServiceProvider().GetRequiredService<IServiceScopeFactory>();
        _tracker = new BookJobTracker(scopes, _clock, NullLogger<BookJobTracker>.Instance);
    }

    [Fact]
    public void Render_all_is_held_once_apart_from_book_jobs_and_keeps_its_outcome()
    {
        _tracker.TryStart(1, BookAction.RenderPages).Should().BeTrue();
        _tracker.TryStartRenderAll().Should().BeTrue();
        _tracker.TryStartRenderAll().Should().BeFalse();
        _tracker.RenderAll!.StartedAt.Should().Be(_clock.GetUtcNow());
        _tracker.Snapshot().Keys.Should().BeEquivalentTo([1]);

        _tracker.ReportRenderAll(2, 5, "phb.pdf");
        _tracker.RenderAll.Should().Be(new RenderAllState(_clock.GetUtcNow(), 2, 5, "phb.pdf"));

        _tracker.EndRenderAll(false, "lost");
        _tracker.RenderAll.Should().BeNull();
        _tracker.LastRenderAll.Should().Be(new RenderAllOutcome(false, "lost", _clock.GetUtcNow()));
        _tracker.TryStartRenderAll().Should().BeTrue();
    }
}
