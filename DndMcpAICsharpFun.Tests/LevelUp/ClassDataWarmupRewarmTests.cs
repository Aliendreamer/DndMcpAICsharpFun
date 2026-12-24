using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities.Fields;
using DndMcpAICsharpFun.Features.CharacterAdvice;
using DndMcpAICsharpFun.Features.LevelUp;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

using Xunit;

using ZiggyCreatures.Caching.Fusion;

namespace DndMcpAICsharpFun.Tests.LevelUp;

/// <summary>A re-warm after a book change always ends with fresh data and is never lost.</summary>
public sealed class ClassDataWarmupRewarmTests
{
    /// <summary>Counts passes (the first item of a pass is the 2024 species list) and holds the first pass until released.</summary>
    private sealed class PassSource(IFusionCache cache) : IClassDataSource
    {
        private int _passes;
        public TaskCompletionSource FirstPassStarted { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public TaskCompletionSource ReleaseFirstPass { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public int Passes => Volatile.Read(ref _passes);
        public bool? StaleValueSeenByLaterPass { get; private set; }

        public Task<ClassData?> GetClassAsync(string className, DndVersion edition, CancellationToken ct) =>
            Task.FromResult<ClassData?>(null);

        public Task<SubclassFields?> GetSubclassAsync(string subclass, DndVersion edition, CancellationToken ct) =>
            Task.FromResult<SubclassFields?>(null);

        public async Task<IReadOnlyList<CitedOption>> OptionsAsync(
            ChoiceListKind kind, string className, int spellLevel, DndVersion edition, CancellationToken ct)
        {
            if (kind != ChoiceListKind.Species || edition != DndVersion.Edition2024) return [];
            var pass = Interlocked.Increment(ref _passes);
            if (pass == 1)
            {
                FirstPassStarted.TrySetResult();
                await ReleaseFirstPass.Task;
            }
            else if (pass == 2)
            {
                StaleValueSeenByLaterPass = (await cache.TryGetAsync<int>("stale", token: ct)).HasValue;
            }
            return [];
        }
    }

    private static (ClassDataWarmup Warmup, PassSource Source, IFusionCache Cache, ServiceProvider Sp) Build()
    {
        var services = new ServiceCollection();
        services.AddFusionCache("levelup");
        var cacheSp = services.BuildServiceProvider();
        var cache = cacheSp.GetRequiredService<IFusionCacheProvider>().GetCache("levelup");
        var source = new PassSource(cache);
        var scopeServices = new ServiceCollection();
        scopeServices.AddScoped<IClassDataSource>(_ => source);
        var sp = scopeServices.BuildServiceProvider();
        var warmup = new ClassDataWarmup(sp.GetRequiredService<IServiceScopeFactory>(),
            NullLogger<ClassDataWarmup>.Instance, TimeSpan.Zero, cache);
        return (warmup, source, cache, sp);
    }

    private static async Task<bool> UntilAsync(Func<bool> condition)
    {
        var deadline = DateTime.UtcNow.AddSeconds(15);
        while (DateTime.UtcNow < deadline)
        {
            if (condition()) return true;
            await Task.Delay(10, TestContext.Current.CancellationToken);
        }
        return condition();
    }

    [Fact]
    public async Task A_book_change_during_a_pass_runs_one_more_pass_that_starts_from_an_empty_cache()
    {
        var (warmup, source, cache, sp) = Build();
        using var _ = sp;
        var ct = TestContext.Current.CancellationToken;

        warmup.Rewarm();
        await source.FirstPassStarted.Task.WaitAsync(TimeSpan.FromSeconds(15), ct);
        // The book changes while the first pass still holds old data; it then writes that into the cache.
        warmup.Rewarm();
        await cache.SetAsync("stale", 1, token: ct);
        source.ReleaseFirstPass.SetResult();

        // The pass is counted a moment before it has looked into the cache: wait for what it saw.
        (await UntilAsync(() => source.StaleValueSeenByLaterPass is not null)).Should().BeTrue();
        source.Passes.Should().Be(2);
        source.StaleValueSeenByLaterPass.Should().BeFalse("the second pass empties the cache before it loads");
    }

    [Fact]
    public async Task Requests_racing_the_end_of_a_pass_are_never_lost()
    {
        var (warmup, source, _, sp) = Build();
        using var _ = sp;
        source.ReleaseFirstPass.SetResult();

        await Task.WhenAll(Enumerable.Range(0, 4).Select(_ => Task.Run(async () =>
        {
            for (var i = 0; i < 100; i++)
            {
                warmup.Rewarm();
                await Task.Yield();
            }
        }, TestContext.Current.CancellationToken)));

        // Quiet once the passes stop; a request made now must still start a pass.
        var last = -1;
        while (await UntilAsync(() => source.Passes > 0) && source.Passes != last)
        {
            last = source.Passes;
            await Task.Delay(300, TestContext.Current.CancellationToken);
        }
        var before = source.Passes;

        warmup.Rewarm();

        (await UntilAsync(() => source.Passes > before)).Should().BeTrue();
    }
}
