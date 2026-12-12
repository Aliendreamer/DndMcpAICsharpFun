using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities.Fields;
using DndMcpAICsharpFun.Features.CharacterAdvice;
using DndMcpAICsharpFun.Features.LevelUp;
using DndMcpAICsharpFun.Features.Resolution;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

using Xunit;

namespace DndMcpAICsharpFun.Tests.LevelUp;

public sealed class ClassDataWarmupTests
{
    private sealed class RecordingSource(Func<string, DndVersion, bool>? failClass = null) : IClassDataSource
    {
        // The warm-up loads several items at once.
        private readonly object _gate = new();
        private readonly List<(string Class, DndVersion Edition)> _classes = [];
        private readonly List<(ChoiceListKind Kind, string Class, int SpellLevel, DndVersion Edition)> _lists = [];
        private int _running;
        public int MaxRunning { get; private set; }

        public List<(string Class, DndVersion Edition)> Classes { get { lock (_gate) return [.. _classes]; } }
        public List<(ChoiceListKind Kind, string Class, DndVersion Edition)> Lists
        {
            get { lock (_gate) return [.. _lists.Select(l => (l.Kind, l.Class, l.Edition))]; }
        }
        public List<(ChoiceListKind Kind, string Class, int SpellLevel, DndVersion Edition)> ListsWithLevel
        {
            get { lock (_gate) return [.. _lists]; }
        }

        public async Task<ClassData?> GetClassAsync(string className, DndVersion edition, CancellationToken ct)
        {
            if (failClass?.Invoke(className, edition) == true) throw new InvalidOperationException("Qdrant is down");
            await Task.Yield();
            lock (_gate) _classes.Add((className, edition));
            return null;
        }

        public Task<SubclassFields?> GetSubclassAsync(string subclass, DndVersion edition, CancellationToken ct) =>
            Task.FromResult<SubclassFields?>(null);

        public async Task<IReadOnlyList<CitedOption>> OptionsAsync(
            ChoiceListKind kind, string className, int spellLevel, DndVersion edition, CancellationToken ct)
        {
            var running = Interlocked.Increment(ref _running);
            lock (_gate)
            {
                MaxRunning = Math.Max(MaxRunning, running);
                _lists.Add((kind, className, spellLevel, edition));
            }
            await Task.Delay(5, ct);
            Interlocked.Decrement(ref _running);
            return [];
        }
    }

    private static ClassDataWarmup Warmup() =>
        new(new ServiceCollection().BuildServiceProvider().GetRequiredService<IServiceScopeFactory>(),
            NullLogger<ClassDataWarmup>.Instance, TimeSpan.Zero);

    [Fact]
    public async Task Warm_LoadsEveryClassOfBothEditions_AndTheOriginLists()
    {
        var source = new RecordingSource();

        await Warmup().WarmAsync(source, TestContext.Current.CancellationToken);

        foreach (var edition in new[] { DndVersion.Edition2014, DndVersion.Edition2024 })
        {
            source.Classes.Where(c => c.Edition == edition).Select(c => c.Class)
                .Should().BeEquivalentTo(MulticlassRules.KnownClassesFor(edition));
            source.Lists.Should().Contain((ChoiceListKind.Species, "", edition));
            source.Lists.Should().Contain((ChoiceListKind.Background, "", edition));
            source.Lists.Should().Contain((ChoiceListKind.Subclass, "Fighter", edition));
            source.Lists.Should().Contain((ChoiceListKind.FightingStyle, "Fighter", edition));
            source.Lists.Should().Contain((ChoiceListKind.Cantrip, "Wizard", edition));
        }
    }

    [Fact]
    public async Task Warm_WarmsEverySpellLevelAClassReaches()
    {
        var source = new RecordingSource();

        await Warmup().WarmAsync(source, TestContext.Current.CancellationToken);

        foreach (var edition in new[] { DndVersion.Edition2014, DndVersion.Edition2024 })
        {
            var wizard = source.ListsWithLevel.Where(l => l.Kind == ChoiceListKind.Spell && l.Class == "Wizard" && l.Edition == edition)
                .Select(l => l.SpellLevel);
            wizard.Should().BeEquivalentTo(Enumerable.Range(1, 9));
            var ranger = source.ListsWithLevel.Where(l => l.Kind == ChoiceListKind.Spell && l.Class == "Ranger" && l.Edition == edition)
                .Select(l => l.SpellLevel);
            ranger.Should().BeEquivalentTo(Enumerable.Range(1, 5)); // a half caster stops at level 5
            // Classes that never pick spells at level-up load no spell lists.
            foreach (var none in new[] { "Cleric", "Druid", "Paladin", "Artificer" })
                source.ListsWithLevel.Should().NotContain(l => l.Kind == ChoiceListKind.Spell && l.Class == none && l.Edition == edition);
        }
    }

    [Fact]
    public async Task Warm_AsksTheClassIndependentListsWithTheSameArgumentsTheEngineUses_AndRunsABoundedNumberAtOnce()
    {
        var source = new RecordingSource();

        await Warmup().WarmAsync(source, TestContext.Current.CancellationToken);

        // The engine asks Feat, Invocation, Metamagic and Maneuver with a class name; the cache key leaves it out, so one
        // warm-up request per edition covers every class.
        foreach (var kind in new[] { ChoiceListKind.Feat, ChoiceListKind.Invocation, ChoiceListKind.Metamagic, ChoiceListKind.Maneuver })
        {
            ClassDataSource.ClassIndependent(kind).Should().BeTrue();
            source.Lists.Count(l => l.Kind == kind && l.Edition == DndVersion.Edition2014).Should().Be(1);
        }
        source.Lists.Should().Contain((ChoiceListKind.EpicBoon, "", DndVersion.Edition2024));
        source.MaxRunning.Should().BeInRange(2, ClassDataWarmup.Parallelism);
    }

    [Fact]
    public async Task Warm_OneFailingItem_DoesNotStopTheRest()
    {
        var source = new RecordingSource((cls, ed) => cls == "Fighter" && ed == DndVersion.Edition2024);

        await Warmup().WarmAsync(source, TestContext.Current.CancellationToken);

        source.Classes.Should().NotContain(("Fighter", DndVersion.Edition2024));
        source.Classes.Should().Contain(("Wizard", DndVersion.Edition2024));
        source.Classes.Should().Contain(("Fighter", DndVersion.Edition2014));
    }

    [Fact]
    public async Task Warm_Cancelled_StopsWithoutThrowing()
    {
        var source = new RecordingSource();
        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();

        await Warmup().WarmAsync(source, cts.Token);

        source.Classes.Should().BeEmpty();
    }
}
