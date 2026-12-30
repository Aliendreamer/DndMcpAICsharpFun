using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Features.Chat;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Chat;

public sealed class ChatSourcesTests
{
    private static ToolCallTrace Trace(string? json, string? error = null, bool byApp = false) =>
        new("search_entities", "{}", json, error, byApp);

    private static string Item(string name, string book, int? page, string prop = "name") =>
        $"{{\"{prop}\":\"{name}\",\"sourceBook\":\"{book}\",\"page\":{(page is null ? "null" : page.ToString())}}}";

    private static string Arr(params string[] items) => "[" + string.Join(",", items) + "]";

    [Fact]
    public void Sources_are_the_pages_of_what_the_answer_names()
    {
        var spells = Trace(Arr(Item("Counterspell", "PHB", 228), Item("Dispel Magic", "PHB", 234)));
        var counterspell = Trace(Arr(Item("Counterspell", "PHB", 228)));
        using var _ = new AssertionScope();
        foreach (var (name, answer, traces, expected) in new (string, string, ToolCallTrace[], ChatSource[])[]
        {
            ("lore returned by get_entity", "The doppelganger mimics folk.",
                [Trace("{\"name\":\"Doppelganger\",\"sourceBook\":\"MM\",\"page\":82,"
                    + "\"loreSources\":[{\"name\":\"Doppelganger\",\"sourceBook\":\"MM\",\"page\":83}]}")],
                [new("MM", 83), new("MM", 82)]),
            ("differently named lore of a named entity", "The beholder is a paranoid tyrant.",
                [Trace("{\"name\":\"Beholder\",\"sourceBook\":\"MM\",\"page\":28,"
                    + "\"loreSources\":[{\"name\":\"Beholders\",\"sourceBook\":\"MM\",\"page\":26},"
                    + "{\"name\":\"A Beholder's Lair\",\"sourceBook\":\"MM\",\"page\":27}]}")],
                [new("MM", 26), new("MM", 27), new("MM", 28)]),
            ("the named entry only", "Counterspell, when cast...", [spells], [new("PHB", 228)]),
            ("case and punctuation", "COUNTERSPELL!", [spells], [new("PHB", 228)]),
            ("a list: the lines the answer names", "Dispel Magic does it.",
                [Trace($"{{\"total\":2,\"entries\":{Arr(Item("Counterspell", "PHB", 228), Item("Dispel Magic", "PHB", 234))}}}")],
                [new("PHB", 234)]),
            ("a list: nothing named, no first three", "There are two.",
                [Trace($"{{\"total\":2,\"entries\":{Arr(Item("Counterspell", "PHB", 228), Item("Dispel Magic", "PHB", 234))}}}")],
                []),
            ("nothing named: the first three", "nothing here",
                [Trace(Arr(Item("A1", "PHB", 1 + 10), Item("B1", "PHB", 20), Item("C1", "PHB", 30),
                    Item("D1", "PHB", 40), Item("E1", "PHB", 50)))],
                [new("PHB", 11), new("PHB", 20), new("PHB", 30)]),
            ("no page or no such book", "x",
                [Trace(Arr(Item("A1", "PHB", null), Item("B1", "NOPE", 5), Item("C1", "MM", 7)))],
                [new("MM", 7)]),
            ("a display name resolves", "Half cover and cover help.",
                [new ToolCallTrace("search_lore", "{}", Arr(Item("Cover", "PlayerHandbook 2014", 196, "title")), null)],
                [new("PHB", 196)]),
            ("a single object", "fireball",
                [new ToolCallTrace("get_entity", "{}", Item("Fireball", "PHB", 241), null)],
                [new("PHB", 241)]),
            ("junk results", "a",
                [Trace("No results found."), Trace(null), Trace(Arr(Item("A", "PHB", 3)), error: "boom"), Trace("[broken")],
                []),
            ("duplicates collapse", "counterspell", [counterspell, counterspell], [new("PHB", 228)]),
            ("the app's own lookup counts", "counterspell",
                [Trace(Arr(Item("Counterspell", "PHB", 228)), byApp: true)], [new("PHB", 228)]),
        })
        {
            ChatSources.Pick(answer, traces, ChatSources.DndBook).Should().Equal(expected, name);
        }
    }

    [Fact]
    public void Label_and_pdf_page()
    {
        ChatSources.Label(new ChatSource("PHB", 228)).Should().Be("📖 PHB p. 228");
        ChatSources.PdfPage(new ChatSource("PHB", 228)).Should().Be(229);
        ChatSources.PdfPage(new ChatSource("XPHB", 274)).Should().Be(273);
        ChatSources.PdfPage(new ChatSource("SRD", 10)).Should().BeNull();

        // A source saved before books had titles still loads; one with a title is named by it.
        System.Text.Json.JsonSerializer.Deserialize<List<ChatSource>>("""[{"Book":"PHB","Page":228}]""")
            .Should().Equal(new ChatSource("PHB", 228));
        ChatSources.Label(new ChatSource("some-world", 7, "Some World")).Should().Be("📖 Some World p. 7");
    }
}