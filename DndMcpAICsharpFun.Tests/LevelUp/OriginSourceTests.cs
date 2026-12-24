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
    public async Task ASubrace_BelongsToItsOwnSpeciesOnly()
    {
        var store = new FakeLevelUpRetrieval();
        var ed = DndVersion.Edition2014.ToString();
        store.Add(EntityType.Subrace, "High Elf", ed, """{"raceName":"Elf"}""");
        store.Add(EntityType.Subrace, "Hill Dwarf", ed, """{"raceName":"Dwarf"}""");
        var o = new RetrievalOriginData(store);

        (await o.SubraceNamesAsync("elf", Ct)).Should().Equal("High Elf");
        (await o.GetSubraceAsync("high elf", "Elf", Ct)).Should().NotBeNull();
        (await o.GetSubraceAsync("Hill Dwarf", "Elf", Ct)).Should().BeNull();
    }
}
