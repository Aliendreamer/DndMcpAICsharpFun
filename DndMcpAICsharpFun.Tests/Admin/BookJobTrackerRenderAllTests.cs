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
    private int _changed;

    public BookJobTrackerRenderAllTests()
    {
        var scopes = new ServiceCollection().BuildServiceProvider().GetRequiredService<IServiceScopeFactory>();
        _tracker = new BookJobTracker(scopes, _clock, NullLogger<BookJobTracker>.Instance);
        _tracker.Changed += () => _changed++;
    }

    [Fact]
    public void TryStartRenderAll_holds_once()
    {
        _tracker.TryStartRenderAll().Should().BeTrue();
        _tracker.TryStartRenderAll().Should().BeFalse();
        _tracker.RenderAll!.StartedAt.Should().Be(_clock.GetUtcNow());
    }

    [Fact]
    public void ReportRenderAll_updates_the_slot()
    {
        _tracker.TryStartRenderAll();
        _tracker.ReportRenderAll(2, 5, "phb.pdf");

        _tracker.RenderAll.Should().Be(new RenderAllState(_clock.GetUtcNow(), 2, 5, "phb.pdf"));
    }

    [Fact]
    public void Report_and_End_without_a_slot_do_nothing()
    {
        _tracker.ReportRenderAll(1, 2, "x");
        _tracker.EndRenderAll(true, "done");

        _tracker.RenderAll.Should().BeNull();
        _tracker.LastRenderAll.Should().BeNull();
        _changed.Should().Be(0);
    }

    [Fact]
    public void EndRenderAll_clears_and_records_outcome()
    {
        _tracker.TryStartRenderAll();
        _tracker.EndRenderAll(false, "lost");

        _tracker.RenderAll.Should().BeNull();
        _tracker.LastRenderAll.Should().Be(new RenderAllOutcome(false, "lost", _clock.GetUtcNow()));
        _tracker.TryStartRenderAll().Should().BeTrue();
    }

    [Fact]
    public void Each_change_raises_Changed()
    {
        _tracker.TryStartRenderAll();
        _tracker.ReportRenderAll(1, 2, "a");
        _tracker.EndRenderAll(true, "ok");

        _changed.Should().Be(3);
    }

    [Fact]
    public void RenderAll_slot_is_independent_of_book_jobs()
    {
        _tracker.TryStart(1, BookAction.RenderPages).Should().BeTrue();
        _tracker.TryStartRenderAll().Should().BeTrue();

        _tracker.Snapshot().Keys.Should().BeEquivalentTo([1]);
    }
}
