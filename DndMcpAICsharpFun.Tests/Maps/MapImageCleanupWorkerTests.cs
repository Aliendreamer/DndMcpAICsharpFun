using AwesomeAssertions;

using DndMcpAICsharpFun.Extensions;
using DndMcpAICsharpFun.Features.Maps;
using DndMcpAICsharpFun.Tests.Persistence;
using DndMcpAICsharpFun.Tests.TestDoubles;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Time.Testing;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Maps;

[Collection("postgres")]
public sealed class MapImageCleanupWorkerTests(PostgresFixture pg) : IAsyncLifetime
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private readonly FakeMapImageStore _store = new();
    private readonly Clock _clock = new();

    /// <summary>Also counts the timers, to know that the worker is waiting before the time is moved.</summary>
    private sealed class Clock() : FakeTimeProvider(new DateTimeOffset(2026, 12, 14, 9, 0, 0, TimeSpan.Zero))
    {
        private int _timers;

        public int Timers => Volatile.Read(ref _timers);

        public override ITimer CreateTimer(TimerCallback callback, object? state, TimeSpan dueTime, TimeSpan period)
        {
            var timer = base.CreateTimer(callback, state, dueTime, period);
            Interlocked.Increment(ref _timers);
            return timer;
        }
    }

    public async ValueTask InitializeAsync() => await MapWorld.ResetAsync(pg);

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private MapImageCleanupWorker Worker(HookedDbFactory? rows = null, TimeSpan? startDelay = null) =>
        new(_store, new MapLibraryRepository(rows ?? new HookedDbFactory(new TestDb(pg), _ => { }), _clock), pg.Session, _clock,
            NullLogger<MapImageCleanupWorker>.Instance, startDelay);

    private MapImageRef Stored(long campaign, double daysOld, Guid? key = null)
    {
        var image = new MapImageRef(campaign, key ?? Guid.NewGuid());
        _store.Put(image, _clock.GetUtcNow().AddDays(-daysOld));
        return image;
    }

    private static async Task WaitUntil(Func<bool> condition)
    {
        for (var i = 0; i < 500 && !condition(); i++) await Task.Delay(10, Ct);
        condition().Should().BeTrue();
    }

    [Fact]
    public async Task Removes_only_old_pictures_that_no_map_names()
    {
        // A map that no campaign uses keeps its pictures.
        var map = (await MapWorld.LibraryAsync(pg)).Single();
        var named = Stored(OwnerId, 30, map.ImageKey);
        var old = Stored(OwnerId, 8);
        var young = Stored(OwnerId, 6);
        var ofAGoneUser = Stored(OwnerId + 1000, 8);

        await Worker().RunOnceAsync(Ct);

        _store.Deleted.Should().BeEquivalentTo([old, ofAGoneUser]);
        _store.Stored.Keys.Should().BeEquivalentTo([named, young]);
    }

    [Fact]
    public async Task Nothing_goes_when_the_listing_fails()
    {
        Stored(1, 8);
        _store.FailList = true;

        await Worker().RunOnceAsync(Ct);

        _store.Deleted.Should().BeEmpty();
    }

    [Fact]
    public async Task Nothing_goes_when_the_rows_cannot_be_read()
    {
        Stored(1, 8);

        await Worker(new HookedDbFactory(new TestDb(pg), _ => throw new InvalidOperationException("db down")))
            .RunOnceAsync(Ct);

        _store.Deleted.Should().BeEmpty();
    }

    [Fact]
    public async Task One_picture_that_cannot_be_removed_does_not_stop_the_rest()
    {
        var first = Stored(1, 8);
        var second = Stored(1, 8);
        _store.OnDelete = image => image == first ? throw new MapStoreUnavailableException() : Task.CompletedTask;

        await Worker().RunOnceAsync(Ct);

        _store.Deleted.Should().Equal(second);
    }

    [Fact]
    public async Task Without_a_store_nothing_happens()
    {
        _store.IsConfigured = false;
        var rows = new HookedDbFactory(new TestDb(pg), _ => { });

        await Worker(rows).RunOnceAsync(Ct);

        _store.Calls.Should().BeEmpty();
        rows.Calls.Should().Be(0);
    }

    [Fact]
    public async Task Runs_after_ten_minutes_and_again_the_next_day_after_a_failure()
    {
        var image = Stored(1, 8);
        _store.FailList = true;
        var worker = Worker();
        await worker.StartAsync(Ct);
        await WaitUntil(() => _clock.Timers == 1);

        _clock.Advance(TimeSpan.FromMinutes(9));
        await Task.Delay(100, Ct);
        _store.Calls.Should().BeEmpty();

        _clock.Advance(TimeSpan.FromMinutes(1));
        await WaitUntil(() => worker.Passes == 1);
        _store.Deleted.Should().BeEmpty();

        _store.FailList = false;
        _clock.Advance(TimeSpan.FromHours(24));
        await WaitUntil(() => worker.Passes == 2);
        await worker.StopAsync(Ct);

        _store.Deleted.Should().Equal(image);
    }

    [Fact]
    public void The_app_runs_the_cleanup()
    {
        var config = DndMcpAICsharpFun.Tests.Di.FullContainerScopeValidationTests.BuildMinimalConfig();
        var services = DndMcpAICsharpFun.Tests.Di.FullContainerScopeValidationTests.BuildServiceCollection(config);

        services.Should().Contain(d =>
            d.ServiceType == typeof(Microsoft.Extensions.Hosting.IHostedService)
            && d.ImplementationType == typeof(MapImageCleanupWorker));
        services.Should().Contain(d => d.ServiceType == typeof(IMapService));
    }
}
