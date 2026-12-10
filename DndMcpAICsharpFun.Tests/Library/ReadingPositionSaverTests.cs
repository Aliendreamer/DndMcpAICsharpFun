using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Library;

using Microsoft.Extensions.Time.Testing;

namespace DndMcpAICsharpFun.Tests.Library;

public sealed class ReadingPositionSaverTests
{
    private sealed class SlowFirstRepository : IReadingPositionRepository
    {
        private readonly object _lock = new();
        private int _calls;
        public TaskCompletionSource FirstGate { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public List<(long User, string Book, int Page)> Stored { get; } = [];

        public Task<int?> GetAsync(long userId, string bookKey, CancellationToken ct) => Task.FromResult<int?>(null);

        public async Task SaveAsync(long userId, string bookKey, int pdfPage, CancellationToken ct)
        {
            bool first;
            lock (_lock) first = ++_calls == 1;
            if (first) await FirstGate.Task.WaitAsync(ct);
            lock (_lock) Stored.Add((userId, bookKey, pdfPage));
        }
    }

    [Fact]
    public async Task A_slow_older_save_cannot_land_after_a_newer_one()
    {
        var repo = new SlowFirstRepository();
        var saver = new ReadingPositionSaver(repo, new FakeTimeProvider());

        var older = saver.SaveAsync(1, "PHB", 5);
        var newer = saver.SaveAsync(1, "PHB", 9);
        repo.FirstGate.SetResult();
        await Task.WhenAll(older, newer);

        repo.Stored.Select(s => s.Page).Should().Equal(5, 9);
    }

    [Fact]
    public async Task Saves_overtaken_while_waiting_are_skipped_and_the_last_one_is_stored()
    {
        var repo = new SlowFirstRepository();
        var saver = new ReadingPositionSaver(repo, new FakeTimeProvider());

        var first = saver.SaveAsync(1, "PHB", 5);
        var second = saver.SaveAsync(1, "PHB", 9);
        var third = saver.SaveAsync(1, "PHB", 12);
        repo.FirstGate.SetResult();
        await Task.WhenAll(first, second, third);

        repo.Stored.Select(s => s.Page).Should().Equal(5, 12);
    }

    [Fact]
    public async Task Another_book_is_not_overtaken_by_a_later_save_of_this_one()
    {
        var repo = new SlowFirstRepository();
        var saver = new ReadingPositionSaver(repo, new FakeTimeProvider());

        var phb = saver.SaveAsync(1, "PHB", 5);
        var mm = saver.SaveAsync(1, "MM", 7);
        repo.FirstGate.SetResult();
        await Task.WhenAll(phb, mm);

        repo.Stored.Should().BeEquivalentTo([(1L, "PHB", 5), (1L, "MM", 7)]);
    }
}