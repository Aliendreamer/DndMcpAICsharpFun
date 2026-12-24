using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.Features.Live;

namespace DndMcpAICsharpFun.Tests.Live;

public sealed class LiveReloadQueueTests
{
    private static readonly LiveChange Notes = new(CampaignPart.Notes, null);
    private static readonly LiveChange Party = new(CampaignPart.Party, null);
    private static readonly LiveChange CatchUp = new(null, null);

    private readonly List<LiveChange> _ran = [];

    [Fact]
    public async Task FiveMessagesDuringAReload_CauseOneMoreReload()
    {
        using var queue = new LiveReloadQueue();
        var gate = new TaskCompletionSource();
        var first = queue.PostAsync(Notes, async c =>
        {
            _ran.Add(c);
            await gate.Task;
        });

        var others = Enumerable.Range(0, 5).Select(_ => queue.PostAsync(Notes, c =>
        {
            _ran.Add(c);
            return Task.CompletedTask;
        })).ToList();
        await Task.WhenAll(others);
        _ran.Should().HaveCount(1);

        gate.SetResult();
        await first;

        _ran.Should().HaveCount(2);
    }

    [Fact]
    public async Task DifferentParts_AreEachReloaded()
    {
        using var queue = new LiveReloadQueue();
        var gate = new TaskCompletionSource();
        var first = queue.PostAsync(Notes, async c =>
        {
            _ran.Add(c);
            await gate.Task;
        });
        await queue.PostAsync(Party, Record);
        await queue.PostAsync(new LiveChange(CampaignPart.Log, null), Record);
        gate.SetResult();
        await first;

        _ran.Select(c => c.Part).Should().Equal(CampaignPart.Notes, CampaignPart.Party, CampaignPart.Log);
    }

    [Fact]
    public async Task CatchUp_ReplacesWaitingParts()
    {
        using var queue = new LiveReloadQueue();
        var gate = new TaskCompletionSource();
        var first = queue.PostAsync(Notes, async c =>
        {
            _ran.Add(c);
            await gate.Task;
        });
        await queue.PostAsync(Party, Record);
        await queue.PostAsync(CatchUp, Record);
        await queue.PostAsync(new LiveChange(CampaignPart.Log, null), Record);
        gate.SetResult();
        await first;

        _ran.Should().Equal(Notes, CatchUp);
    }

    [Fact]
    public async Task AFailedReload_DoesNotStopTheNext()
    {
        using var queue = new LiveReloadQueue();
        var gate = new TaskCompletionSource();
        var first = queue.PostAsync(Notes, async c =>
        {
            _ran.Add(c);
            await gate.Task;
            throw new InvalidOperationException("boom");
        });
        await queue.PostAsync(Party, Record);
        gate.SetResult();
        await first;

        _ran.Select(c => c.Part).Should().Equal(CampaignPart.Notes, CampaignPart.Party);
    }

    [Fact]
    public async Task AfterDispose_NothingRuns()
    {
        var queue = new LiveReloadQueue();
        var gate = new TaskCompletionSource();
        var first = queue.PostAsync(Notes, async c =>
        {
            _ran.Add(c);
            await gate.Task;
        });
        await queue.PostAsync(Party, Record);
        queue.Dispose();
        gate.SetResult();
        await first;
        await queue.PostAsync(Notes, Record);

        _ran.Should().Equal(Notes);
    }

    [Fact]
    public async Task SamePartWithDifferentItems_BecomesOneReloadOfThePart()
    {
        using var queue = new LiveReloadQueue();
        var gate = new TaskCompletionSource();
        var first = queue.PostAsync(Party, async c =>
        {
            _ran.Add(c);
            await gate.Task;
        });
        await queue.PostAsync(new LiveChange(CampaignPart.Notes, 1), Record);
        await queue.PostAsync(new LiveChange(CampaignPart.Notes, 2), Record);
        gate.SetResult();
        await first;

        _ran.Should().Equal(Party, new LiveChange(CampaignPart.Notes, null));
    }

    [Fact]
    public void Only_exact_part_names_are_parsed()
    {
        using var _ = new AssertionScope();
        foreach (var (name, expected) in new[] { ("Notes", CampaignPart.Notes), ("Deleted", CampaignPart.Deleted) })
        {
            LiveChange.TryParse(name, 5, out var change).Should().BeTrue($"name {name}");
            change.Should().Be(new LiveChange(expected, 5));
        }

        foreach (var name in new[] { null, "", "Wibble", "3", "notes" })
            LiveChange.TryParse(name, null, out var ignored).Should().BeFalse($"name '{name}'");
    }

    private Task Record(LiveChange change)
    {
        _ran.Add(change);
        return Task.CompletedTask;
    }
}
