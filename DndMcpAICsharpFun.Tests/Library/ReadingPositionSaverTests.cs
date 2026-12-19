using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Library;

using Microsoft.Extensions.Time.Testing;

namespace DndMcpAICsharpFun.Tests.Library;

public sealed class ReadingPositionSaverTests
{
    private sealed class FirstCallRepository(bool failFirst = false) : IReadingPositionRepository
    {
        private readonly object _lock = new();
        private int _calls;
        public TaskCompletionSource FirstGate { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public List<int> Stored { get; } = [];

        public Task<int?> GetAsync(long userId, string bookKey, CancellationToken ct) => Task.FromResult<int?>(null);

        public async Task SaveAsync(long userId, string bookKey, int pdfPage, CancellationToken ct)
        {
            bool first;
            lock (_lock) first = ++_calls == 1;
            if (first)
            {
                await FirstGate.Task.WaitAsync(ct);
                if (failFirst) throw new InvalidOperationException("the first save failed");
            }
            lock (_lock) Stored.Add(pdfPage);
        }
    }

    [Fact]
    public async Task Saves_are_written_in_the_order_asked_even_when_the_first_is_slow()
    {
        var repo = new FirstCallRepository();
        var saver = new ReadingPositionSaver(repo, new FakeTimeProvider());

        var first = saver.SaveAsync(1, "PHB", 5);
        var second = saver.SaveAsync(1, "PHB", 9);
        var third = saver.SaveAsync(1, "PHB", 12);
        repo.Stored.Should().BeEmpty();
        repo.FirstGate.SetResult();
        await Task.WhenAll(first, second, third);

        repo.Stored.Should().Equal(5, 9, 12);
    }

    [Fact]
    public async Task Nothing_is_written_while_the_session_is_look_only()
    {
        var repo = new FirstCallRepository();
        var readOnly = true;
        var saver = new ReadingPositionSaver(repo, new FakeTimeProvider(), () => readOnly);
        repo.FirstGate.SetResult();

        await saver.SaveAsync(1, "PHB", 5);
        repo.Stored.Should().BeEmpty();

        readOnly = false;
        await saver.SaveAsync(1, "PHB", 9);
        repo.Stored.Should().Equal(9);
    }

    [Fact]
    public async Task A_failed_save_does_not_stop_the_next_and_reaches_its_own_caller()
    {
        var repo = new FirstCallRepository(failFirst: true);
        var saver = new ReadingPositionSaver(repo, new FakeTimeProvider());

        var first = saver.SaveAsync(1, "PHB", 5);
        var second = saver.SaveAsync(1, "PHB", 9);
        repo.FirstGate.SetResult();

        await first.Awaiting(t => t).Should().ThrowAsync<InvalidOperationException>();
        await second;
        repo.Stored.Should().Equal(9);
    }

    [Fact]
    public async Task A_save_that_times_out_does_not_stop_the_next()
    {
        var time = new FakeTimeProvider();
        var repo = new FirstCallRepository();
        var saver = new ReadingPositionSaver(repo, time);

        var first = saver.SaveAsync(1, "PHB", 5);
        var second = saver.SaveAsync(1, "PHB", 9);
        time.Advance(TimeSpan.FromSeconds(11));

        await first.Awaiting(t => t).Should().ThrowAsync<OperationCanceledException>();
        await second;
        repo.Stored.Should().Equal(9);
    }

    [Fact]
    public async Task Two_savers_do_not_wait_for_each_other()
    {
        var slow = new FirstCallRepository();
        var other = new FirstCallRepository();
        other.FirstGate.SetResult();

        var held = new ReadingPositionSaver(slow, new FakeTimeProvider()).SaveAsync(1, "PHB", 5);
        await new ReadingPositionSaver(other, new FakeTimeProvider()).SaveAsync(2, "MM", 7);

        other.Stored.Should().Equal(7);
        held.IsCompleted.Should().BeFalse();
        slow.FirstGate.SetResult();
        await held;
    }
}