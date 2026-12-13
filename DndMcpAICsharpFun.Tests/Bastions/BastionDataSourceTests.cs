using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Bastions;
using DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion;
using DndMcpAICsharpFun.Features.Resolution;
using DndMcpAICsharpFun.Tests.LevelUp;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.Extensions.Logging.Abstractions;

using Xunit;

using ZiggyCreatures.Caching.Fusion;

namespace DndMcpAICsharpFun.Tests.Bastions;

[Collection("postgres")]
public sealed class BastionDataSourceTests(PostgresFixture pg) : IAsyncLifetime
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    public async ValueTask InitializeAsync() => await pg.ResetAsync();
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private const string Special = """
        {"level":5,"facilityType":"special","spaces":["Roomy","Vast"],"hirelingCount":1,"orders":["Craft"],"allowMultiple":false,
         "prerequisites":[{"kind":"focus","values":["arcane","tool"]},{"kind":"expertise","values":[],"label":"Expertise in Arcana"},{"kind":"fightingStyle","values":[]}],
         "orderOptions":[{"order":"Craft","option":"Book","minLevel":null,"costGp":10,"days":7,"text":"Book. Blank."},
                         {"order":"Craft","option":"Magic Item (Arcana)","minLevel":9,"costGp":null,"days":null,"costFrom":"Magic Item Crafting","rarities":["Common","Uncommon"],"text":"Magic."}],
         "entries":["Intro text.",{"type":"entries","name":"Charm","entries":["Cast Identify."]}]}
        """;

    private const string Basic = """{"facilityType":"basic","spaces":["Cramped","Roomy","Vast"],"prerequisites":[],"hirelingCount":null,"orderOptions":[],"allowMultiple":true}""";

    private BastionDataSource Source(FakeLevelUpRetrieval retrieval) =>
        new(retrieval, new TestDb(pg), new FusionCache(new FusionCacheOptions()));

    private static CanonicalTable Table(string slug, string[] columns, params string[][] rows) =>
        new($"dmg24.table.{slug}", slug, columns, [.. rows.Select(r => new CanonicalTableRow([.. r.Select(v => new CanonicalCell(v, null))]))]);

    private async Task SeedAsync(params CanonicalTable[] tables)
    {
        var file = new CanonicalJsonFile("1", new CanonicalBookMetadata("XDMG", "Edition2024", "x", "XDMG"), [], tables, []);
        await new StructuredFactProjector(new TestDb(pg)).ProjectAsync(file, Ct);
    }

    [Fact]
    public async Task Facilities_ParseKindsOptionsAndText()
    {
        var fake = new FakeLevelUpRetrieval();
        fake.Add(EntityType.BastionFacility, "Arcane Study", "Edition2024", Special, "XDMG");
        fake.Add(EntityType.BastionFacility, "Barrack", "Edition2024", Basic, "XDMG");
        fake.Add(EntityType.BastionFacility, "Old", "Edition2014", Special, "XDMG");

        var all = await Source(fake).GetFacilitiesAsync(Ct);

        all.Select(f => f.Name).Should().Equal("Barrack", "Arcane Study");
        var basic = all[0];
        basic.Type.Should().Be(FacilityType.Basic);
        basic.AllowMultiple.Should().BeTrue();
        basic.Hirelings.Should().Be(0);
        basic.Spaces.Should().Equal(FacilitySpace.Cramped, FacilitySpace.Roomy, FacilitySpace.Vast);

        var study = all[1];
        study.Type.Should().Be(FacilityType.Special);
        study.Level.Should().Be(5);
        study.Hirelings.Should().Be(1);
        study.Source.Should().Be("XDMG");
        study.Page.Should().Be(1);
        study.Orders.Should().Equal(BastionOrder.Craft);
        study.Prerequisites.Select(p => p.Kind).Should().Equal(
            PrerequisiteKind.Focus, PrerequisiteKind.Expertise, PrerequisiteKind.FightingStyle);
        study.Prerequisites[0].Foci.Should().Equal(FocusKind.Arcane, FocusKind.Tool);
        study.Prerequisites[0].AnyFocus.Should().BeFalse();
        study.Prerequisites[1].Label.Should().Be("Expertise in Arcana");
        study.Options.Should().HaveCount(2);
        study.Options[0].Should().Be(new OrderOption(BastionOrder.Craft, "Book", null, 10, 7, "Book. Blank."));
        study.Options[1].MinLevel.Should().Be(9);
        study.Options[1].CostFrom.Should().Be("Magic Item Crafting");
        study.Options[1].Rarities.Should().Equal("Common", "Uncommon");
        study.Options[0].Rarities.Should().BeNull();
        study.Text.Should().Be("Intro text.\nCharm. Cast Identify.");
    }

    [Fact]
    public async Task UnknownOrderOptions_AreSkipped_AndUnknownKindsBecomeOther()
    {
        const string odd = """
            {"level":5,"facilityType":"special","spaces":["Roomy","Palatial"],"hirelingCount":1,"orders":["Craft","Smelt"],
             "prerequisites":[{"kind":"somethingNew","values":[]}],
             "orderOptions":[{"order":"Smelt","option":"Melt","text":"x"},{"order":"harvest","option":"Reap","text":"y"}],
             "entries":[]}
            """;
        var fake = new FakeLevelUpRetrieval();
        fake.Add(EntityType.BastionFacility, "Odd", "Edition2024", odd, "XDMG");

        var f = (await Source(fake).GetFacilitiesAsync(Ct)).Single();

        f.Options.Select(o => o.Order).Should().Equal(BastionOrder.Harvest);
        f.Orders.Should().Equal(BastionOrder.Craft);
        f.Spaces.Should().Equal(FacilitySpace.Roomy);
        f.Prerequisites.Single().Kind.Should().Be(PrerequisiteKind.Other);
    }

    [Fact]
    public async Task Rules_ReadTheSeededTables()
    {
        await SeedAsync(
            Table("special-facility-acquisition", ["level", "specialFacilities"], ["5", "2"], ["9", "4"], ["13", "5"], ["17", "6"]),
            Table("basic-facility-costs", ["space", "gp", "days"], ["Cramped", "500", "20"], ["Roomy", "1000", "45"], ["Vast", "3000", "125"]),
            Table("basic-facility-enlarging", ["from", "to", "gp", "days"], ["Cramped", "Roomy", "500", "25"], ["Roomy", "Vast", "2000", "80"]),
            Table("magic-item-crafting", ["rarity", "days", "gp"], ["Common", "5", "50"], ["Uncommon", "10", "200"]),
            Table("bastion-events", ["from", "to", "event", "text"], ["1", "50", "All Is Well", "Calm."], ["51", "55", "Attack", "Hit."]));

        var rules = await Source(new FakeLevelUpRetrieval()).GetRulesAsync(Ct);

        rules.IsEmpty.Should().BeFalse();
        rules.SlotsByLevel.Select(s => (s.Level, s.Count)).Should().Equal((5, 2), (9, 4), (13, 5), (17, 6));
        rules.AddCost[FacilitySpace.Roomy].Should().Be(new GpDays(1000, 45));
        rules.AddCost[FacilitySpace.Vast].Should().Be(new GpDays(3000, 125));
        rules.Enlarge.Should().Equal(new EnlargeRow(FacilitySpace.Cramped, FacilitySpace.Roomy, 500, 25), new EnlargeRow(FacilitySpace.Roomy, FacilitySpace.Vast, 2000, 80));
        rules.Crafting["Uncommon"].Should().Be(new GpDays(200, 10));
        rules.Events.Select(e => (e.From, e.To, e.Name)).Should().Equal((1, 50, "All Is Well"), (51, 55, "Attack"));
        rules.Events[1].Text.Should().Be("Hit.");
    }

    [Fact]
    public async Task MissingTables_GiveEmptyRules_NotAnException()
    {
        var rules = await Source(new FakeLevelUpRetrieval()).GetRulesAsync(Ct);

        rules.IsEmpty.Should().BeTrue();
        rules.Events.Should().BeEmpty();
    }

    [Fact]
    public async Task SecondCall_IsServedFromCache()
    {
        var fake = new FakeLevelUpRetrieval();
        fake.Add(EntityType.BastionFacility, "Barrack", "Edition2024", Basic, "XDMG");
        var source = Source(fake);

        await source.GetFacilitiesAsync(Ct);
        var calls = fake.ListCalls;
        var again = await source.GetFacilitiesAsync(Ct);

        again.Should().ContainSingle();
        fake.ListCalls.Should().Be(calls);
    }

    [Fact]
    public async Task EmptyResult_IsKeptOnlyBriefly()
    {
        var fake = new FakeLevelUpRetrieval();
        var source = new BastionDataSource(fake, new TestDb(pg), new FusionCache(new FusionCacheOptions()), TimeSpan.FromMilliseconds(50));

        (await source.GetFacilitiesAsync(Ct)).Should().BeEmpty();
        fake.Add(EntityType.BastionFacility, "Barrack", "Edition2024", Basic, "XDMG");
        await Task.Delay(300, Ct);

        (await source.GetFacilitiesAsync(Ct)).Should().ContainSingle();
    }

    [Fact]
    public async Task Warmup_LoadsBoth_AndSwallowsFailure()
    {
        var fake = new FakeLevelUpRetrieval();
        fake.Add(EntityType.BastionFacility, "Barrack", "Edition2024", Basic, "XDMG");
        var source = Source(fake);
        var warm = new BastionDataWarmup(null!, NullLogger<BastionDataWarmup>.Instance);

        await warm.WarmAsync(source, Ct);
        var calls = fake.ListCalls;
        await source.GetFacilitiesAsync(Ct);
        fake.ListCalls.Should().Be(calls);

        fake.Throw = true;
        var cold = Source(fake);
        await warm.Invoking(w => w.WarmAsync(cold, Ct)).Should().NotThrowAsync();
    }
}
