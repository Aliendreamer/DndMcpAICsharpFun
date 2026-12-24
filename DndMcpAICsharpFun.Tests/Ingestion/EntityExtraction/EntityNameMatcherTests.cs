using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Ingestion.EntityExtraction;
using DndMcpAICsharpFun.Tests;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Ingestion.EntityExtraction;

public sealed class EntityNameMatcherTests
{
    // Shared across all test methods — builds the real index once.
    private static readonly EntityNameMatcher Matcher =
        new(new EntityNameIndex(TestPaths.RepoFile("5etools")));

    [Fact]
    public void Match_grounds_a_heading_in_the_5etools_roster()
    {
        using var _ = new AssertionScope();
        foreach (var (heading, expected) in new (string, (string, EntityType)?)[]
        {
            ("FIREBALL", ("Fireball", EntityType.Spell)),
            // "MAGEARMOR" → Normalize → "magearmor" == Normalize("Mage Armor") → EXACT hit.
            ("MAGEARMOR", ("Mage Armor", EntityType.Spell)),
            ("ACTIONS", null),
            ("Zxqwv Nonsense", null),
            // "thunderwve" (10) vs "thunderwave" (11) → dist=1, ratio≈0.909 ≥ 0.90.
            ("Thunderwve", ("Thunderwave", EntityType.Spell)),
            // "Dwarf" is both a Monster and a Race: first wins.
            ("Dwarf", ("Dwarf", EntityType.Monster)),
            // OCR merged the stat line onto the name.
            ("ANCIENT BLACK DRAGON Gargantuan dragon, chaotic evil", ("Ancient Black Dragon", EntityType.Monster)),
            ("Path of the Battlerager", ("Path of the Battlerager", EntityType.Subclass)),
        })
            Matcher.Match(heading).Should().Be(expected, "{0}", heading);

        // The concatenated magic-item heading normalises to a key in no index until it is stripped.
        Matcher.Match("Sun Blade Weapon (longsword), rare (requires attunement)")?.Canonical.Should().Be("Sun Blade");
        Matcher.Match("Sun Blade Weapon (longsword), rare (requires attunement)").Should().NotBeNull();
    }

    // Per-type lookup recovers the other side of a cross-type collision.
    [Fact]
    public void MatchOfType_finds_only_entries_of_the_asked_type()
    {
        using var _ = new AssertionScope();
        foreach (var (heading, type, expected) in new (string, EntityType, (string, EntityType)?)[]
        {
            ("Dwarf", EntityType.Monster, ("Dwarf", EntityType.Monster)),
            ("Dwarf", EntityType.Spell, null),
            ("Thunderwve", EntityType.Spell, ("Thunderwave", EntityType.Spell)),
            ("Thunderwve", EntityType.Monster, null),
            ("ANIMATED ARMOR Medium construct, unaligned", EntityType.Monster, ("Animated Armor", EntityType.Monster)),
        })
            Matcher.MatchOfType(heading, type).Should().Be(expected, "{0} as {1}", heading, type);
    }
}
