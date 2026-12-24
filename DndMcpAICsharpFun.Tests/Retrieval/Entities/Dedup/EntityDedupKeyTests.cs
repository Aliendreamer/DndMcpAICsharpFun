using AwesomeAssertions;

using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Retrieval.Entities.Dedup;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Retrieval.Entities.Dedup;

public sealed class EntityDedupKeyTests
{
    private static EntityEnvelope Env(string id, string name, EntityType type, string edition) =>
        TestEnvelopes.Make(id: id, name: name, type: type, edition: edition);

    [Fact]
    public void The_key_is_shared_by_name_type_and_edition_only()
    {
        var a = Env("phb14.spell.fireball", "Fireball", EntityType.Spell, "Edition2014");
        var b = Env("dmg14.spell.fireball", "FIRE BALL", EntityType.Spell, "Edition2014");
        EntityDedupKey.From(a).Should().Be(EntityDedupKey.From(b));

        // a different edition
        a = Env("phb14.spell.fireball", "Fireball", EntityType.Spell, "Edition2014");
        b = Env("phb24.spell.fireball", "Fireball", EntityType.Spell, "Edition2024");
        EntityDedupKey.From(a).Should().NotBe(EntityDedupKey.From(b));

        // a different type
        a = Env("x.race.dwarf", "Dwarf", EntityType.Race, "Edition2014");
        b = Env("x.monster.dwarf", "Dwarf", EntityType.Monster, "Edition2014");
        EntityDedupKey.From(a).Should().NotBe(EntityDedupKey.From(b));
    }
}