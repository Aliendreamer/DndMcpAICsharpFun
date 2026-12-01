using DndMcpAICsharpFun.Features.Chat;
using DndMcpAICsharpFun.Features.Retrieval;

using FluentAssertions;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Chat;

public class BookMentionsTests
{
    private static string[] Keys(string text) => BookMentions.Find(text).Select(b => b.Key).ToArray();

    [Fact]
    public void Find_recognises_keys_full_names_and_aliases()
    {
        Keys("the xanathars one").Should().Equal("XGE");
        Keys("in Tome of Foes?").Should().Equal("MTF");
        Keys("MPMM or PHB").Should().Equal("PHB", "MPMM");
        Keys("Monsters of the Multiverse").Should().Equal("MPMM");
        Keys("Tasha’s").Should().Equal("TCE");
    }

    [Fact]
    public void Find_ignores_keys_inside_words()
    {
        Keys("summon a mmm creature").Should().BeEmpty();
        Keys("phb").Should().Equal("PHB");
    }

    [Fact]
    public void Resolve_accepts_key_or_display_name()
    {
        BookMentions.Resolve("MTF")!.Key.Should().Be("MTF");
        BookMentions.Resolve("Elemental Evil Player's Companion")!.Key.Should().Be("EEPC");
    }

    [Fact]
    public void Title_uses_the_human_name()
    {
        BookMentions.Title(BookMentions.Resolve("PHB")!).Should().Be("Player's Handbook");
    }
}
