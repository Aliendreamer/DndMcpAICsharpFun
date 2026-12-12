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
        public List<(string Class, DndVersion Edition)> Classes { get; } = [];
        public List<(ChoiceListKind Kind, string Class, DndVersion Edition)> Lists { get; } = [];

        public Task<ClassData?> GetClassAsync(string className, DndVersion edition, CancellationToken ct)
        {
            if (failClass?.Invoke(className, edition) == true) throw new InvalidOperationException("Qdrant is down");
            Classes.Add((className, edition));
            return Task.FromResult<ClassData?>(null);
        }

        public Task<SubclassFields?> GetSubclassAsync(string subclass, DndVersion edition, CancellationToken ct) =>
            Task.FromResult<SubclassFields?>(null);

        public Task<IReadOnlyList<CitedOption>> OptionsAsync(
            ChoiceListKind kind, string className, int spellLevel, DndVersion edition, CancellationToken ct)
        {
            Lists.Add((kind, className, edition));
            return Task.FromResult<IReadOnlyList<CitedOption>>([]);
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
