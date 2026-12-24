using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Retrieval;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Retrieval;

public class BookCatalogTests
{
    [Fact]
    public void Keys_and_display_names_round_trip()
    {
        BookCatalog.KeyToDisplayName["DMG"].Should().Be("Dungeon Master's Guide 2014");
        BookCatalog.DisplayNameToKey["Dungeon Master's Guide 2014"].Should().Be("DMG");
        BookCatalog.DisplayNameToKey["PlayerHandbook 2014"].Should().Be("PHB");
    }

    [Fact]
    public void ResolveKey_accepts_a_key_or_a_book_name()
    {
        using var _ = new AssertionScope();
        foreach (var (book, expected) in new (string?, string?)[]
        {
            ("MTF", "MTF"),
            ("mtf", "MTF"),
            ("Mordenkainen's Tome of Foes", "MTF"),
            ("Mordenkainen’s Tome of Foes", "MTF"),
            ("Player's Handbook", "PHB"),
            ("Dungeon Master's Guide", "DMG"),
            ("Monsters of the Multiverse", null),
            ("Mordenkainen Presents: Monsters of the Multiverse", "MPMM"),
            ("Player's Handbook 2024", "XPHB"),
            ("Player's Handbook (2024)", "XPHB"),
            ("Dungeon Master's Guide 2024", "XDMG"),
            ("Dungeon Master's Guide (2024)", "XDMG"),
            ("Monster Manual 2024", "XMM"),
            ("Monster Manual 2025", "XMM"),
            ("Monster Manual (2025)", "XMM"),
            ("Player's Handbook 2014", "PHB"),
            ("Dungeon Master's Guide (2014)", "DMG"),
            ("Monster Manual", "MM"),
            ("Some Homebrew", null),
            ("", null),
            (null, null),
        })
            BookCatalog.ResolveKey(book).Should().Be(expected, "{0}", book);
    }

    [Fact]
    public void ToDisplayNames_maps_scope_keys_back_to_citation_names()
    {
        // ScopedBooks in tool results must be human/LLM-facing display names, not the terse
        // filtering keys — the passages cite "Dungeon Master's Guide 2014", so the scope summary must too.
        BookCatalog.ToDisplayNames(new[] { "DMG", "PHB" })
            .Should().Equal("Dungeon Master's Guide 2014", "PlayerHandbook 2014");
        BookCatalog.ToDisplayNames(new[] { "XGE" }).Should().ContainSingle()
            .Which.Should().Be("Xanathar's Guide to Everything");
    }

    [Fact]
    public void Keys_are_unique_and_nonempty()
    {
        BookCatalog.All.Should().OnlyContain(b =>
            !string.IsNullOrWhiteSpace(b.Key) && !string.IsNullOrWhiteSpace(b.DisplayName));
        BookCatalog.Keys.Count.Should().Be(BookCatalog.All.Count);
    }



    [Fact]
    public void Revised_core_2024_books_are_registered_with_Edition2024()
    {
        // Registered ahead of ingest so the drift guard recognises their source_key immediately.
        BookCatalog.KeyToDisplayName["XPHB"].Should().Be("Player's Handbook 2024");
        BookCatalog.KeyToDisplayName["XDMG"].Should().Be("Dungeon Master's Guide 2024");
        BookCatalog.KeyToDisplayName["XMM"].Should().Be("Monster Manual 2025");

        BookCatalog.All.Where(b => b.Key is "XPHB" or "XDMG" or "XMM")
            .Should().OnlyContain(b => b.Version == DndVersion.Edition2024)
            .And.HaveCount(3);
    }

    [Fact]
    public void Revised_core_display_names_agree_with_the_EntityIdSlug_override_table()
    {
        // The canonical file slug and the dnd_blocks payload must agree, so the catalog display name
        // has to be a key the override table recognises — otherwise registering with that displayName
        // slugifies it instead ("playerhandbook-2024.json"), the mis-named-file gotcha.
        EntityIdSlug.BookSlug(BookCatalog.KeyToDisplayName["XPHB"]).Should().Be("phb24");
        EntityIdSlug.BookSlug(BookCatalog.KeyToDisplayName["XDMG"]).Should().Be("dmg24");
        EntityIdSlug.BookSlug(BookCatalog.KeyToDisplayName["XMM"]).Should().Be("mm24");

        // ...and the 5etools source keys must slug identically, since ids derive from the KEY.
        EntityIdSlug.BookSlug("XPHB").Should().Be("phb24");
        EntityIdSlug.BookSlug("XDMG").Should().Be("dmg24");
        EntityIdSlug.BookSlug("XMM").Should().Be("mm24",
            "XMM is the real 5etools key; the old MM25 entry matched nothing, so a registration would "
            + "have produced xmm.monster.* instead of mm24.monster.*");
    }





    [Fact]
    public void Printed_page_is_the_stored_page_less_the_books_offset()
    {
        using var _ = new AssertionScope();
        foreach (var (book, stored, printed) in new (string, int, int)[]
        {
            ("PHB", 204, 203),                  // Concentration: PDF page 204, printed page 203
            ("PlayerHandbook 2014", 204, 203),  // prose blocks carry the display name
            ("DMG", 153, 153),
            ("MPMM", 100, 100),
            ("FTD", 216, 214),
            ("XPHB", 273, 274),                 // Fireball: PDF page 273, printed page 274
            ("Player's Handbook 2024", 273, 274),
            ("XDMG", 238, 234),                 // Bag of Holding
            ("XMM", 307, 305),                  // Tarrasque
        })
            BookCatalog.PrintedPage(book, stored).Should().Be(printed, "{0} page {1}", book, stored);
    }

    [Theory]
    [InlineData("System Reference Document", 10)]  // not in the catalog
    [InlineData("PHB", 1)]                         // the cover
    [InlineData("PHB", 0)]                         // payload without a page
    [InlineData("PHB", null)]
    public void Printed_page_is_null_when_it_is_not_known(string book, int? stored) =>
        BookCatalog.PrintedPage(book, stored).Should().BeNull();

    [Fact]
    public void Title_is_the_printed_book_title_for_a_citation()
    {
        using var _ = new AssertionScope();
        foreach (var (book, expected) in new (string?, string?)[]
        {
            ("MTF", "Mordenkainen's Tome of Foes"),
            ("MPMM", "Mordenkainen Presents: Monsters of the Multiverse"),
            ("MM", "Monster Manual"),
            ("PHB", "Player's Handbook"),
            ("Monster Manual 2014", "Monster Manual"),   // a block's stored display name
            ("XPHB", "Player's Handbook 2024"),
            ("Some Homebrew", "Some Homebrew"),
            (null, null),
        })
            BookCatalog.Title(book).Should().Be(expected, "{0}", book);
    }
}