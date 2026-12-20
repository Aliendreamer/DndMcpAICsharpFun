using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.CharacterAdvice;
using DndMcpAICsharpFun.Features.Resolution;

using ZiggyCreatures.Caching.Fusion;

namespace DndMcpAICsharpFun.Features.LevelUp;

/// <summary>
/// Pre-loads the class data and option lists the creation page and the level-up engine read, so the first hero is not
/// built from a cold cache (a class lookup can take 30 s). It starts after the host is up, works a few loads at a time
/// at low priority, logs a failed item as a warning and goes on, stops at once when the host stops, and never throws.
/// </summary>
public sealed class ClassDataWarmup(
    IServiceScopeFactory scopes, ILogger<ClassDataWarmup> log, TimeSpan? startDelay = null, IFusionCache? cache = null) : BackgroundService
{
    private static readonly TimeSpan DefaultDelay = TimeSpan.FromSeconds(15);

    private static readonly string[] CasterClasses =
        ["Artificer", "Bard", "Cleric", "Druid", "Paladin", "Ranger", "Sorcerer", "Warlock", "Wizard"];
    private static readonly string[] FightingStyleClasses = ["Fighter", "Paladin", "Ranger"];

    /// <summary>The "levelup" cache the passes fill; each pass empties it first. Null in tests that need no cache.</summary>
    private readonly IFusionCache? _cache = cache;

    private readonly object _gate = new();
    private CancellationToken _hostStopping;
    private bool _running;
    private bool _again;
    private Task _worker = Task.CompletedTask;

    /// <summary>Loads everything again in the background, after a book change. Needs no signed-in user (like the start-up
    /// run). One worker runs the passes one at a time; a call that arrives while a pass is going (or while the worker is
    /// finishing) makes one more pass after it, which empties the cache first, so a pass that read old entities before
    /// the change cannot leave them in the cache. Failures are logged, never thrown.</summary>
    public void Rewarm() => Request();

    private Task Request()
    {
        lock (_gate)
        {
            _again = true;
            if (!_running)
            {
                _running = true;
                _worker = Task.Run(RunPassesAsync);
            }
            return _worker;
        }
    }

    private async Task RunPassesAsync()
    {
        while (true)
        {
            // The check and the release are one step under the lock, so a request cannot arrive in between and be lost.
            lock (_gate)
            {
                if (!_again || _hostStopping.IsCancellationRequested)
                {
                    _again = false;
                    _running = false;
                    return;
                }
                _again = false;
            }
            try
            {
                _cache?.Clear(allowFailSafe: false);
                await using var scope = scopes.CreateAsyncScope();
                await WarmAsync(scope.ServiceProvider.GetRequiredService<IClassDataSource>(), _hostStopping);
            }
            catch (OperationCanceledException)
            {
                // the host is stopping
            }
            catch (Exception ex)
            {
                log.LogWarning(ex, "Class data warm-up pass failed");
            }
        }
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _hostStopping = stoppingToken;
        try
        {
            await Task.Delay(startDelay ?? DefaultDelay, stoppingToken);
            // The start-up pass is one of the worker's passes, so a book change during it is queued behind it.
            await Request().WaitAsync(stoppingToken);
        }
        catch (OperationCanceledException)
        {
            // the host is stopping
        }
        catch (Exception ex)
        {
            log.LogWarning(ex, "Class data warm-up stopped early");
        }
    }

    /// <summary>How many loads run at once: enough to overlap the store and embedding round trips, few enough not to
    /// flood them.</summary>
    internal const int Parallelism = 4;

    /// <summary>Every item is tried; a failure is logged and skipped. The requests are the ones the level-up engine
    /// makes, with the same arguments (so the engine's first read of each is a cache hit).</summary>
    public async Task WarmAsync(IClassDataSource data, CancellationToken ct)
    {
        var loaded = 0;
        var failed = 0;
        var items = new List<(string What, Func<Task> Load)>();
        void Item(string what, Func<Task> load) => items.Add((what, load));

        foreach (var edition in new[] { DndVersion.Edition2024, DndVersion.Edition2014 })
        {
            var ed = edition;
            // The creation form's own lists first, then the lists every class shares, then the classes.
            Item($"species {ed}", () => data.OptionsAsync(ChoiceListKind.Species, "", 0, ed, ct));
            Item($"backgrounds {ed}", () => data.OptionsAsync(ChoiceListKind.Background, "", 0, ed, ct));
            Item($"feats {ed}", () => data.OptionsAsync(ChoiceListKind.Feat, "", 0, ed, ct));
            Item($"origin feats {ed}", () => data.OptionsAsync(ChoiceListKind.FeatCategory, "O", 0, ed, ct));
            Item($"metamagic {ed}", () => data.OptionsAsync(ChoiceListKind.Metamagic, "", 0, ed, ct));
            Item($"maneuvers {ed}", () => data.OptionsAsync(ChoiceListKind.Maneuver, "", 0, ed, ct));
            Item($"invocations {ed}", () => data.OptionsAsync(ChoiceListKind.Invocation, "", 0, ed, ct));
            if (ed == DndVersion.Edition2024)
                Item($"epic boons {ed}", () => data.OptionsAsync(ChoiceListKind.EpicBoon, "", 0, ed, ct));

            foreach (var cls in MulticlassRules.KnownClassesFor(ed))
            {
                var name = cls;
                Item($"{name} {ed}", () => data.GetClassAsync(name, ed, ct));
                Item($"{name} {ed} subclasses", () => data.OptionsAsync(ChoiceListKind.Subclass, name, 0, ed, ct));
                if (FightingStyleClasses.Contains(name))
                    Item($"{name} {ed} fighting styles", () => data.OptionsAsync(ChoiceListKind.FightingStyle, name, 0, ed, ct));
                if (!CasterClasses.Contains(name)) continue;
                Item($"{name} {ed} cantrips", () => data.OptionsAsync(ChoiceListKind.Cantrip, name, 0, ed, ct));
                // Classes that prepare from their whole list never get a spell pick at level-up: no lists to load.
                if (LevelUpEngine.NoPickCasters.Contains(name)) continue;
                // Every spell level the class reaches: the engine asks for 1..highest when it plans a spell pick.
                var highest = Math.Max(1, SpellAccess.For(new ClassLevel { Class = name, Subclass = "", Level = 20 }, ed).HighestLevel);
                for (var level = 1; level <= highest; level++)
                {
                    var spellLevel = level;
                    Item($"{name} {ed} level-{spellLevel} spells", () => data.OptionsAsync(ChoiceListKind.Spell, name, spellLevel, ed, ct));
                }
            }
        }

        try
        {
            await Parallel.ForEachAsync(items, new ParallelOptions { MaxDegreeOfParallelism = Parallelism, CancellationToken = ct },
                async (item, _) =>
                {
                    if (ct.IsCancellationRequested) return;
                    try
                    {
                        await item.Load();
                        Interlocked.Increment(ref loaded);
                    }
                    catch (OperationCanceledException) when (ct.IsCancellationRequested)
                    {
                    }
                    catch (Exception ex)
                    {
                        Interlocked.Increment(ref failed);
                        log.LogWarning(ex, "Class data warm-up: {Item} failed", item.What);
                    }
                });
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            // the host is stopping
        }
        log.LogInformation("Class data warm-up finished: {Loaded} loaded, {Failed} failed", loaded, failed);
    }
}
