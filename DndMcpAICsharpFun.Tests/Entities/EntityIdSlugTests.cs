using System.Text;

using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Infrastructure;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Entities;

public class EntityIdSlugTests
{
    [Theory]
    [InlineData("Player's Handbook 2014", EntityType.Class, "Fighter", "phb14.class.fighter")]
    [InlineData("Monster Manual 2014", EntityType.Monster, "Aboleth", "mm14.monster.aboleth")]
    [InlineData("Tasha's Cauldron of Everything", EntityType.Subclass, "Swashbuckler", "tce.subclass.swashbuckler")]
    public void Generates_expected_slug(string book, EntityType type, string name, string expected)
    {
        EntityIdSlug.For(book, type, name).Should().Be(expected);
    }

    [Fact]
    public void Folds_non_ascii_characters()
    {
        EntityIdSlug.For("Player's Handbook 2014", EntityType.Spell, "Déjà Vu")
            .Should().Be("phb14.spell.deja-vu");
    }

    /// <summary>
    /// Regression lock for the UUID v5 determinism that prevents orphaned Qdrant points.
    /// The expected value was computed once from the algorithm and hardcoded here so that
    /// any future change to the hashing logic (byte-swap order, version/variant bits, etc.)
    /// is immediately caught.
    /// Namespace: 6ba7b810-9dad-11d1-80b4-00c04fd430c8 (DNS namespace, RFC 4122 §C)
    /// Name:      UTF-8 bytes of "phb14.class.fighter"
    /// </summary>
    [Fact]
    public void UuidV5_produces_known_deterministic_value_for_entity_id()
    {
        // Arrange
        var ns = new Guid("6ba7b810-9dad-11d1-80b4-00c04fd430c8");
        var entityId = EntityIdSlug.For("PHB", EntityType.Class, "Fighter"); // == "phb14.class.fighter"
        entityId.Should().Be("phb14.class.fighter"); // guard: slug must be stable too

        var nameBytes = Encoding.UTF8.GetBytes(entityId);
        var expected = new Guid("ad8c7b93-b71f-54c1-bbb3-4ccb445a2d18");

        // Act
        var actual = UuidV5.Create(ns, nameBytes);

        // Assert — if this changes, re-ingest ALL books before merging
        actual.Should().Be(expected,
            because: "Qdrant point IDs are derived from this UUID; any change creates orphaned points");
    }

    // Source key alias tests — both pipelines must produce the same slug
    [Fact]
    public void Source_key_produces_expected_book_prefix()
    {
        using var _ = new AssertionScope();
        foreach (var (sourceKey, expectedPrefix) in new (string, string)[]
        {
            ("TCE", "tce"),
            ("PHB", "phb14"),
            ("DMG", "dmg14"),
            ("XPHB", "phb24"),
            ("XDMG", "dmg24"),
            ("MM", "mm14"),
    // XMM, not MM25: the revised Monster Manual's real 5etools source key is XMM (published 2025).
    // "MM25" appears nowhere in the 5etools data, so the old override matched nothing and a
    // registration would have slugged the book "xmm" instead of joining the phb24/dmg24 family.
            ("XMM", "mm24"),
            ("XGTE", "xgte"),
            ("MPMM", "mpmm"),
            ("VGM", "vgm"),
            ("ERLW", "erlw"),
        })
            EntityIdSlug.For(sourceKey, EntityType.Class, "Fighter").Should().StartWith(expectedPrefix + ".", "{0}", sourceKey);
    }

    [Fact]
    public void TCE_source_key_and_display_name_produce_same_prefix()
    {
        var fromKey = EntityIdSlug.For("TCE", EntityType.Subclass, "Circle of Spores");
        var fromName = EntityIdSlug.For("Tasha's Cauldron of Everything", EntityType.Subclass, "Circle of Spores");
        fromKey.Should().Be(fromName);
    }
}