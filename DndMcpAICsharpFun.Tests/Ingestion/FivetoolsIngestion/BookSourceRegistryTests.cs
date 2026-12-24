using System.IO;

using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion;

namespace DndMcpAICsharpFun.Tests.Ingestion.FivetoolsIngestion;

public class BookSourceRegistryTests : IDisposable
{
    private readonly string _tmpPath;

    public BookSourceRegistryTests()
    {
        _tmpPath = Path.GetTempFileName();
        var json = """
        {
          "book": [
            { "id": "PHB",  "name": "Player's Handbook (2014)", "source": "PHB",  "group": "core",       "published": "2014-08-19" },
            { "id": "XPHB", "name": "Player's Handbook (2024)", "source": "XPHB", "group": "core",       "published": "2024-09-17" },
            { "id": "TCE",  "name": "Tasha's Cauldron of Everything", "source": "TCE", "group": "supplement", "published": "2020-11-17" }
          ]
        }
        """;
        File.WriteAllText(_tmpPath, json);
    }

    public void Dispose() => File.Delete(_tmpPath);

    [Fact]
    public void Abbreviations_carry_the_year_and_an_intent_resolves_to_its_books()
    {
        using var _ = new AwesomeAssertions.Execution.AssertionScope();
        var sut = new BookSourceRegistry(_tmpPath);
        sut.TryGetBook("XPHB")!.DisplayAbbr.Should().Be("PHB'24");
        sut.TryGetBook("TCE")!.DisplayAbbr.Should().Be("TCE'20");
        sut.ResolveIntent("core books").Should().BeEquivalentTo(["PHB", "XPHB"]);
        sut.ResolveIntent("core").Should().BeEquivalentTo(["PHB", "XPHB"]);
        sut.ResolveIntent("2024").Should().BeEquivalentTo(["XPHB"]);
        sut.ResolveIntent("2014").Should().BeEquivalentTo(["PHB"]);
        sut.ResolveIntent("srd").Should().BeEquivalentTo(["srd52"]);
        sut.ResolveIntent("free rules").Should().BeEquivalentTo(["srd52"]);
    }

    [Fact]
    public void MissingBooksJson_DoesNotThrow_EmptyRegistry()
    {
        var sut = new BookSourceRegistry("/nonexistent/path/books.json");
        sut.TryGetBook("PHB").Should().BeNull();
        sut.GetByGroup("core").Should().BeEmpty();
    }

    [Fact]
    public void SuggestByName_PartialMatch_ReturnsSuggestions()
    {
        var sut = new BookSourceRegistry(_tmpPath);
        var suggestions = sut.SuggestByName("Player's Handbook");
        suggestions.Should().Contain("PHB");
    }
}