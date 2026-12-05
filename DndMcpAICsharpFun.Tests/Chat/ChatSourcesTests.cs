using DndMcpAICsharpFun.Features.Chat;

using FluentAssertions;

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
    public void Lore_returned_by_get_entity_is_a_source()
    {
        var t = Trace("{\"name\":\"Doppelganger\",\"sourceBook\":\"MM\",\"page\":82,"
            + "\"loreSources\":[{\"name\":\"Doppelganger\",\"sourceBook\":\"MM\",\"page\":83}]}");
        ChatSources.Pick("The doppelganger mimics folk.", [t]).Should().Equal(
            new ChatSource("MM", 83), new ChatSource("MM", 82));
    }

    [Fact]
    public void Differently_named_lore_is_a_source_when_its_entity_is_named()
    {
        var t = Trace("{\"name\":\"Beholder\",\"sourceBook\":\"MM\",\"page\":28,"
            + "\"loreSources\":[{\"name\":\"Beholders\",\"sourceBook\":\"MM\",\"page\":26},"
            + "{\"name\":\"A Beholder's Lair\",\"sourceBook\":\"MM\",\"page\":27}]}");
        ChatSources.Pick("The beholder is a paranoid tyrant.", [t]).Should().Equal(
            new ChatSource("MM", 26), new ChatSource("MM", 27), new ChatSource("MM", 28));
    }

    [Fact]
    public void Named_entry_only()
    {
        var t = Trace(Arr(Item("Counterspell", "PHB", 228), Item("Dispel Magic", "PHB", 234)));
        ChatSources.Pick("Counterspell, when cast...", [t]).Should().Equal(new ChatSource("PHB", 228));
    }

    [Fact]
    public void Case_and_punctuation()
    {
        var t = Trace(Arr(Item("Counterspell", "PHB", 228), Item("Dispel Magic", "PHB", 234)));
        ChatSources.Pick("COUNTERSPELL!", [t]).Should().Equal(new ChatSource("PHB", 228));
    }

    [Fact]
    public void Fallback_first_three()
    {
        var t = Trace(Arr(Item("A1", "PHB", 1 + 10), Item("B1", "PHB", 20), Item("C1", "PHB", 30),
            Item("D1", "PHB", 40), Item("E1", "PHB", 50)));
        ChatSources.Pick("nothing here", [t]).Should().Equal(
            new ChatSource("PHB", 11), new ChatSource("PHB", 20), new ChatSource("PHB", 30));
    }

    [Fact]
    public void Null_page_skipped()
    {
        var t = Trace(Arr(Item("A1", "PHB", null), Item("B1", "NOPE", 5), Item("C1", "MM", 7)));
        ChatSources.Pick("x", [t]).Should().Equal(new ChatSource("MM", 7));
    }

    [Fact]
    public void Display_name_resolves()
    {
        var t = new ToolCallTrace("search_lore", "{}", Arr(Item("Cover", "PlayerHandbook 2014", 196, "title")), null);
        ChatSources.Pick("Half cover and cover help.", [t]).Should().Equal(new ChatSource("PHB", 196));
    }

    [Fact]
    public void Object_result()
    {
        var t = new ToolCallTrace("get_entity", "{}", Item("Fireball", "PHB", 241), null);
        ChatSources.Pick("fireball", [t]).Should().Equal(new ChatSource("PHB", 241));
    }

    [Fact]
    public void Junk_results_ignored()
    {
        var traces = new[]
        {
            Trace("No results found."), Trace(null), Trace(Arr(Item("A", "PHB", 3)), error: "boom"), Trace("[broken"),
        };
        ChatSources.Pick("a", traces).Should().BeEmpty();
    }

    [Fact]
    public void Duplicates_collapse()
    {
        var a = Trace(Arr(Item("Counterspell", "PHB", 228)));
        var b = Trace(Arr(Item("Counterspell", "PHB", 228)));
        ChatSources.Pick("counterspell", [a, b]).Should().HaveCount(1);
    }

    [Fact]
    public void ByApp_included()
    {
        var t = Trace(Arr(Item("Counterspell", "PHB", 228)), byApp: true);
        ChatSources.Pick("counterspell", [t]).Should().Equal(new ChatSource("PHB", 228));
    }

    [Fact]
    public void Label_and_pdf_page()
    {
        ChatSources.Label(new ChatSource("PHB", 228)).Should().Be("📖 PHB p. 228");
        ChatSources.PdfPage(new ChatSource("PHB", 228)).Should().Be(229);
        ChatSources.PdfPage(new ChatSource("XPHB", 274)).Should().Be(273);
        ChatSources.PdfPage(new ChatSource("SRD", 10)).Should().BeNull();
    }
}
