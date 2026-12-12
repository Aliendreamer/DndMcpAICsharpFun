using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.LevelUp;
using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

using ZiggyCreatures.Caching.Fusion;

namespace DndMcpAICsharpFun.Tests.LevelUp;

public sealed class ClassSpecificOptionsTests
{
    private sealed class NoDb : IDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext() => throw new InvalidOperationException("no database in this test");
    }

    private static ClassDataSource Source(FakeLevelUpRetrieval fake) =>
        new(fake, new NoDb(), new FusionCache(new FusionCacheOptions()));

    [Fact]
    public async Task Metamagic2014_KeepsOnlyNamesInCorpus()
    {
        var fake = new FakeLevelUpRetrieval();
        fake.Add(EntityType.Lore, "Careful Spell", "Edition2014", """{"category":"Metamagic Options"}""", "TCE");
        fake.Add(EntityType.Lore, "Twinned Spell", "Edition2014", """{"category":"Metamagic Options"}""", "TCE");
        fake.Add(EntityType.Lore, "Careful Spell", "Edition2024", """{}""", "XPHB");

        var options = await Source(fake).OptionsAsync(ChoiceListKind.Metamagic, "Sorcerer", 0, DndVersion.Edition2014, TestContext.Current.CancellationToken);

        options.Select(o => o.Name).Should().Equal("Careful Spell", "Twinned Spell");
        options.Should().OnlyContain(o => o.Source == "TCE");
    }

    [Fact]
    public async Task Invocations2014_AreLoreOfThatCategory()
    {
        var fake = new FakeLevelUpRetrieval();
        fake.Add(EntityType.Lore, "Agonizing Blast", "Edition2014", """{"category":"Eldritch Invocations"}""");
        fake.Add(EntityType.Lore, "Armor of Shadows", "Edition2014", """{"category":"Eldritch Invocations"}""");
        fake.Add(EntityType.Lore, "Some Story", "Edition2014", """{"category":"Backgrounds"}""");

        var options = await Source(fake).OptionsAsync(ChoiceListKind.Invocation, "Warlock", 0, DndVersion.Edition2014, TestContext.Current.CancellationToken);

        options.Select(o => o.Name).Should().Equal("Agonizing Blast", "Armor of Shadows");
    }

    [Fact]
    public async Task FightingStyle2024_AreFeatEntitiesFromTheHandList()
    {
        var fake = new FakeLevelUpRetrieval();
        fake.Add(EntityType.Feat, "Archery", "Edition2024", """{}""", "XPHB");
        fake.Add(EntityType.Feat, "Alert", "Edition2024", """{}""", "XPHB");

        var options = await Source(fake).OptionsAsync(ChoiceListKind.FightingStyle, "Fighter", 0, DndVersion.Edition2024, TestContext.Current.CancellationToken);

        options.Select(o => o.Name).Should().Equal("Archery");
    }

    [Fact]
    public async Task FightingStyle2014_SameNameLoreOfAnotherCategory_IsNotOffered()
    {
        var fake = new FakeLevelUpRetrieval();
        fake.Add(EntityType.Lore, "Protection", "Edition2014", """{"category":"Adventure Types"}""", "GGR");
        fake.Add(EntityType.Lore, "Dueling", "Edition2014", """{"category":"Fighting Style Options"}""", "TCE");

        var options = await Source(fake).OptionsAsync(ChoiceListKind.FightingStyle, "Fighter", 0, DndVersion.Edition2014, TestContext.Current.CancellationToken);

        options.Select(o => o.Name).Should().Equal("Dueling");
    }

    [Fact]
    public async Task Invocations_AreCollectedPastTheFirstPage()
    {
        var fake = new FakeLevelUpRetrieval();
        for (var i = 0; i < 150; i++)
            fake.Add(EntityType.Lore, $"Invocation {i:000}", "Edition2014", """{"category":"Eldritch Invocations"}""");
        fake.Add(EntityType.Lore, "Other", "Edition2014", """{"category":"Backgrounds"}""");

        var options = await Source(fake).OptionsAsync(ChoiceListKind.Invocation, "Warlock", 0, DndVersion.Edition2014, TestContext.Current.CancellationToken);

        options.Should().HaveCount(150);
    }

    [Fact]
    public void Names_HaveHandListsOnlyForTheFixedSets()
    {
        ClassSpecificOptions.Names(ChoiceListKind.Maneuver, DndVersion.Edition2014).Should().Contain("Parry");
        ClassSpecificOptions.Names(ChoiceListKind.Invocation, DndVersion.Edition2014).Should().BeEmpty();
        ClassSpecificOptions.Names(ChoiceListKind.EpicBoon, DndVersion.Edition2024).Should().BeEmpty();
    }
}
