using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Resolution;

namespace DndMcpAICsharpFun.Features.LevelUp;

/// <summary>
/// Pre-loads the class data and option lists the creation page and the level-up engine read, so the first hero is not
/// built from a cold cache (a class lookup can take 30 s). It starts after the host is up, works sequentially at low
/// priority, logs a failed item as a warning and goes on, stops at once when the host stops, and never throws.
/// </summary>
public sealed class ClassDataWarmup(
    IServiceScopeFactory scopes, ILogger<ClassDataWarmup> log, TimeSpan? startDelay = null) : BackgroundService
{
    private static readonly TimeSpan DefaultDelay = TimeSpan.FromSeconds(15);

    private static readonly string[] CasterClasses = ["Artificer", "Bard", "Cleric", "Druid", "Sorcerer", "Warlock", "Wizard"];
    private static readonly string[] FightingStyleClasses = ["Fighter", "Paladin", "Ranger"];

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            await Task.Delay(startDelay ?? DefaultDelay, stoppingToken);
            await using var scope = scopes.CreateAsyncScope();
            await WarmAsync(scope.ServiceProvider.GetRequiredService<IClassDataSource>(), stoppingToken);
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

    /// <summary>Every item is tried; a failure is logged and skipped.</summary>
    public async Task WarmAsync(IClassDataSource data, CancellationToken ct)
    {
        var loaded = 0;
        var failed = 0;
        async Task Item(string what, Func<Task> load)
        {
            if (ct.IsCancellationRequested) return;
            try
            {
                await load();
                loaded++;
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested)
            {
            }
            catch (Exception ex)
            {
                failed++;
                log.LogWarning(ex, "Class data warm-up: {Item} failed", what);
            }
        }

        foreach (var edition in new[] { DndVersion.Edition2024, DndVersion.Edition2014 })
        {
            // The creation form's own lists first, then the classes.
            await Item($"species {edition}", () => data.OptionsAsync(ChoiceListKind.Species, "", 0, edition, ct));
            await Item($"backgrounds {edition}", () => data.OptionsAsync(ChoiceListKind.Background, "", 0, edition, ct));
            await Item($"feats {edition}", () => data.OptionsAsync(ChoiceListKind.Feat, "", 0, edition, ct));
            await Item($"origin feats {edition}", () => data.OptionsAsync(ChoiceListKind.FeatCategory, "O", 0, edition, ct));

            foreach (var cls in MulticlassRules.KnownClassesFor(edition))
            {
                var name = cls;
                await Item($"{name} {edition}", () => data.GetClassAsync(name, edition, ct));
                await Item($"{name} {edition} subclasses", () => data.OptionsAsync(ChoiceListKind.Subclass, name, 0, edition, ct));
                if (FightingStyleClasses.Contains(name))
                    await Item($"{name} {edition} fighting styles", () => data.OptionsAsync(ChoiceListKind.FightingStyle, name, 0, edition, ct));
                if (name == "Sorcerer")
                    await Item($"{name} {edition} metamagic", () => data.OptionsAsync(ChoiceListKind.Metamagic, name, 0, edition, ct));
                if (name == "Warlock")
                    await Item($"{name} {edition} invocations", () => data.OptionsAsync(ChoiceListKind.Invocation, name, 0, edition, ct));
                if (CasterClasses.Contains(name))
                {
                    await Item($"{name} {edition} cantrips", () => data.OptionsAsync(ChoiceListKind.Cantrip, name, 0, edition, ct));
                    await Item($"{name} {edition} level-1 spells", () => data.OptionsAsync(ChoiceListKind.Spell, name, 1, edition, ct));
                }
            }
        }
        log.LogInformation("Class data warm-up finished: {Loaded} loaded, {Failed} failed", loaded, failed);
    }
}
