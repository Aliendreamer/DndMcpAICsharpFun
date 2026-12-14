using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.LevelUp;

namespace DndMcpAICsharpFun.Tests.LevelUp;

public sealed class LanguageCatalogTests : IDisposable
{
    private readonly string _dir = Path.Combine(Path.GetTempPath(), "lang-" + Guid.NewGuid());

    public LanguageCatalogTests() => Directory.CreateDirectory(_dir);

    public void Dispose() => Directory.Delete(_dir, true);

    private LanguageCatalog Catalog(string json = Sample)
    {
        File.WriteAllText(Path.Combine(_dir, "languages.json"), json);
        return new LanguageCatalog(_dir);
    }

    private const string Sample = """
        {"language":[
          {"name":"Common","source":"PHB","type":"standard"},
          {"name":"Common","source":"XPHB","type":"standard"},
          {"name":"Auran","source":"PHB","type":"exotic"},
          {"name":"Sign Language","source":"XPHB"},
          {"name":"Aarakocra","source":"MM"},
          {"name":"Abanasinian","source":"DSotDQ","type":"standard"}
        ]}
        """;

    [Fact]
    public void Names2014_LeaveOutTheNewCoreBook_DistinctAndSorted()
    {
        Catalog().Names(DndVersion.Edition2014).Should().Equal("Aarakocra", "Abanasinian", "Auran", "Common");
    }

    [Fact]
    public void Names2024_LeaveOutTheOldCoreBook()
    {
        Catalog().Names(DndVersion.Edition2024).Should().Equal("Aarakocra", "Abanasinian", "Common", "Sign Language");
    }

    [Fact]
    public void Canonical_MatchesAnyCaseAndGivesTheDisplayName()
    {
        var c = Catalog();
        c.Canonical(DndVersion.Edition2014, "auran").Should().Be("Auran");
        c.Canonical(DndVersion.Edition2014, " COMMON ").Should().Be("Common");
        c.Canonical(DndVersion.Edition2014, "other").Should().BeNull();
    }

    [Fact]
    public void MissingFile_GivesAnEmptyList()
    {
        new LanguageCatalog(Path.Combine(_dir, "none")).Names(DndVersion.Edition2014).Should().BeEmpty();
    }
}
