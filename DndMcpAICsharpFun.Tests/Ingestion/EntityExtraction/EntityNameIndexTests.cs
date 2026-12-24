using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Ingestion.EntityExtraction;
using DndMcpAICsharpFun.Tests;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Ingestion.EntityExtraction;

public sealed class EntityNameIndexTests
{
    private static readonly EntityNameIndex Index = new(TestPaths.RepoFile("5etools"));

    [Fact]
    public void Entries_hold_the_first_loaded_entry_of_each_name()
    {
        using var _ = new AssertionScope();
        foreach (var (name, expected, type) in new (string, string, EntityType)[]
        {
            ("FIREBALL", "Fireball", EntityType.Spell),
            // A subclass[] entry of class-barbarian.json (SCAG), by full name and by shortName.
            ("Path of the Battlerager", "Path of the Battlerager", EntityType.Subclass),
            ("Battlerager", "Path of the Battlerager", EntityType.Subclass),
            // Base classes are loaded before subclasses, so a collision resolves to Class.
            ("Barbarian", "Barbarian", EntityType.Class),
        })
            Index.Entries[EntityNameIndex.Normalize(name)].Should().Be((expected, type), "{0}", name);

        Index.Entries.Should().NotContainKey(EntityNameIndex.Normalize("Spellcasting"));
    }

    [Fact]
    public void EntriesByName_keeps_every_source_and_type_of_a_name()
    {
        using var _ = new AssertionScope();
        // "Orc" is the collision that mis-typed EGW's race pages as Monsters; the EGW subraces
        // (races.json subrace[]) were once never loaded.
        foreach (var (name, type, source) in new (string, EntityType, string?)[]
        {
            ("FIREBALL", EntityType.Spell, "PHB"),
            ("Orc", EntityType.Race, "EGW"),
            ("Orc", EntityType.Monster, null),
            ("Draconblood", EntityType.Subrace, "EGW"),
            ("Ravenite", EntityType.Subrace, "EGW"),
            ("Pallid", EntityType.Subrace, "EGW"),
            ("Lotusden", EntityType.Subrace, "EGW"),
        })
            Index.EntriesByName[EntityNameIndex.Normalize(name)]
                .Should().Contain(e => e.Type == type && (source == null || e.Source == source), "{0} {1}", name, type);
    }
}
