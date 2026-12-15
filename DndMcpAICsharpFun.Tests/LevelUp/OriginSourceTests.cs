using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.LevelUp;

namespace DndMcpAICsharpFun.Tests.LevelUp;

public sealed class OriginSourceTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static RetrievalOriginData Origins()
    {
        var store = new FakeLevelUpRetrieval();
        var ed = DndVersion.Edition2014.ToString();
        store.Add(EntityType.Race, "Aarakocra", ed, "{}", "MPMM");
        store.Add(EntityType.Race, "Aarakocra", ed, """{"languageProficiencies":[{"common":true,"auran":true}]}""", "DMG");
        store.Add(EntityType.Background, "Acolyte", ed, """{"languageProficiencies":[{"anyStandard":2}]}""", "PHB");
        store.Add(EntityType.Background, "Acolyte", ed, """{"toolProficiencies":[{"dice set":true}]}""", "XYZ");
        return new RetrievalOriginData(store);
    }

    [Fact]
    public async Task Species_WithASource_IsThatBooksEntry()
    {
        var o = Origins();

        (await o.GetSpeciesAsync("Aarakocra", DndVersion.Edition2014, Ct, "DMG"))!.Languages.Should().Equal("Common", "Auran");
        (await o.GetSpeciesAsync("Aarakocra", DndVersion.Edition2014, Ct, "mpmm"))!.Languages.Should().BeEmpty();
    }

    [Fact]
    public async Task Species_WithoutASource_IsTheFirstOfThatName()
    {
        (await Origins().GetSpeciesAsync("Aarakocra", DndVersion.Edition2014, Ct))!.Languages.Should().BeEmpty();
    }

    [Fact]
    public async Task Species_WithASourceNoEntryHas_IsNull()
    {
        (await Origins().GetSpeciesAsync("Aarakocra", DndVersion.Edition2014, Ct, "PHB")).Should().BeNull();
    }

    [Fact]
    public async Task Lookups_NeverUseTheEmbeddingModel()
    {
        var store = new FakeLevelUpRetrieval();
        var ed = DndVersion.Edition2014.ToString();
        store.Add(EntityType.Race, "Elf", ed, "{}");
        store.Add(EntityType.Subrace, "High Elf", ed, """{"raceName":"Elf"}""");
        store.Add(EntityType.Background, "Acolyte", ed, "{}");
        var o = new RetrievalOriginData(store);

        (await o.GetSpeciesAsync("elf", DndVersion.Edition2014, Ct)).Should().NotBeNull();
        (await o.SubraceNamesAsync("Elf", Ct)).Should().Equal("High Elf");
        (await o.GetSubraceAsync("High Elf", "Elf", Ct)).Should().NotBeNull();
        (await o.GetBackgroundAsync("Acolyte", DndVersion.Edition2014, Ct)).Should().NotBeNull();

        store.ListCalls.Should().Be(4);
        store.EmbeddingCalls.Should().Be(0);
    }

    [Fact]
    public async Task Background_WithASource_IsThatBooksEntry()
    {
        var o = Origins();

        (await o.GetBackgroundAsync("Acolyte", DndVersion.Edition2014, Ct, "XYZ"))!.Tools.Should().Equal("Dice Set");
        (await o.GetBackgroundAsync("Acolyte", DndVersion.Edition2014, Ct, "PHB"))!.Tools.Should().BeEmpty();
    }
}
