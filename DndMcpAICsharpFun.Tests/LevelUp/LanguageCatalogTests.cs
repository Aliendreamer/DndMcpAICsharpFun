using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.LevelUp;

using Microsoft.Extensions.Logging;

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
    public void StandardNames_AreTheOnesTheFileMarksStandard()
    {
        Catalog().StandardNames(DndVersion.Edition2014).Should().Equal("Abanasinian", "Common");
        Catalog().StandardNames(DndVersion.Edition2024).Should().Equal("Abanasinian", "Common");
    }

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
    public void Dialects_AreLanguagesOfTheirOwn_ButNotStandardOnes()
    {
        var c = Catalog("""{"language":[{"name":"Primordial","dialects":["Auran","Aquan"],"source":"PHB","type":"standard"}]}""");

        c.Names(DndVersion.Edition2014).Should().Equal("Aquan", "Auran", "Primordial");
        c.Canonical(DndVersion.Edition2014, "auran").Should().Be("Auran");
        c.StandardNames(DndVersion.Edition2014).Should().Equal("Primordial");
    }

    [Fact]
    public void Canonical_MatchesAnyCaseAndGivesTheDisplayName()
    {
        var c = Catalog();
        c.Canonical(DndVersion.Edition2014, "auran").Should().Be("Auran");
        c.Canonical(DndVersion.Edition2014, " COMMON ").Should().Be("Common");
        c.Canonical(DndVersion.Edition2014, "other").Should().BeNull();
    }

    [Theory]
    [InlineData("{ not json")]
    [InlineData("[1,2]")]
    [InlineData("""{"language":[]}""")]
    public void MalformedOrEmptyFile_GivesEmptyLists_NeverThrows_NotEvenTheSecondTime(string json)
    {
        var c = Catalog(json);

        c.Names(DndVersion.Edition2014).Should().BeEmpty();
        c.Names(DndVersion.Edition2024).Should().BeEmpty();
        c.Canonical(DndVersion.Edition2014, "Common").Should().BeNull();
    }

    [Fact]
    public void MalformedFile_LogsAnError_MissingFileAWarning()
    {
        var log = new ListLogger();
        File.WriteAllText(Path.Combine(_dir, "languages.json"), "{ not json");
        _ = new LanguageCatalog(_dir, log).Names(DndVersion.Edition2014);
        var missing = new ListLogger();
        _ = new LanguageCatalog(Path.Combine(_dir, "none"), missing).Names(DndVersion.Edition2014);

        log.Levels.Should().Equal(LogLevel.Error);
        missing.Levels.Should().Equal(LogLevel.Warning);
    }

    private sealed class ListLogger : ILogger<LanguageCatalog>
    {
        public List<LogLevel> Levels { get; } = [];
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
        public bool IsEnabled(LogLevel logLevel) => true;
        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception,
            Func<TState, Exception?, string> formatter) => Levels.Add(logLevel);
    }

    [Fact]
    public void LanguageEdits_OnlyNewlyAddedValuesMustBeBookLanguages()
    {
        var c = Catalog();
        var ed = DndVersion.Edition2014;

        LanguageEdits.FirstRefused(c, ed, ["Thieves' Cant"], ["Thieves' Cant", "common", "AURAN"]).Should().BeNull();
        LanguageEdits.FirstRefused(c, ed, ["Common"], ["Common", "Klingon"]).Should().Be("Klingon");
        LanguageEdits.FirstRefused(c, ed, null, ["Elvish"]).Should().Be("Elvish");
        LanguageEdits.FirstRefused(c, ed, ["Common"], []).Should().BeNull();
    }

    [Fact]
    public void MissingFile_GivesAnEmptyList()
    {
        new LanguageCatalog(Path.Combine(_dir, "none")).Names(DndVersion.Edition2014).Should().BeEmpty();
    }
}
