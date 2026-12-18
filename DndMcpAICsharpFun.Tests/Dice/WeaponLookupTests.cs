using System.Text.Json;

using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Dice;
using DndMcpAICsharpFun.Features.Retrieval.Entities;

using Xunit;

using ZiggyCreatures.Caching.Fusion;

namespace DndMcpAICsharpFun.Tests.Dice;

public sealed class WeaponLookupTests
{
    private sealed class WeaponStore : IEntityRetrievalService
    {
        public List<EntityEnvelope> Weapons { get; } = [];
        public int ListCalls;

        public void Add(string name, string edition, string fieldsJson)
        {
            using var doc = JsonDocument.Parse(fieldsJson);
            Weapons.Add(new EntityEnvelope($"x.weapon.{name}", EntityType.Weapon, name, "PHB", edition, 1,
                new FirstAppearance("PHB", edition, 1), [], [], "", doc.RootElement.Clone()));
        }

        public Task<IReadOnlyList<EntityEnvelope>> ListFullAsync(EntitySearchQuery query, CancellationToken ct)
        {
            Interlocked.Increment(ref ListCalls);
            return Task.FromResult<IReadOnlyList<EntityEnvelope>>(
                [.. Weapons.Where(w => w.Type == query.Type && w.Edition == query.Edition)]);
        }

        public Task<EntityFullResult?> GetByIdAsync(string id, CancellationToken ct) => Task.FromResult<EntityFullResult?>(null);

        public Task<IList<EntitySearchResult>> SearchAsync(EntitySearchQuery query, CancellationToken ct) =>
            Task.FromResult<IList<EntitySearchResult>>([]);

        public Task<EntitySetResult> ListAsync(EntitySearchQuery query, int cap, CancellationToken ct) =>
            Task.FromResult(new EntitySetResult(0, 0, []));

        public Task<IList<EntityDiagnosticResult>> SearchDiagnosticAsync(EntitySearchQuery query, CancellationToken ct) =>
            Task.FromResult<IList<EntityDiagnosticResult>>([]);
    }

    private const string Ed = "Edition2014";

    private static WeaponStore Store()
    {
        var s = new WeaponStore();
        s.Add("Longsword", Ed, """{"type":"M","weaponCategory":"martial","dmg1":"1d8","property":["V"]}""");
        s.Add("Rapier", Ed, """{"type":"M","weaponCategory":"martial","dmg1":"1d8","property":["F"]}""");
        s.Add("Dagger", Ed, """{"type":"M","weaponCategory":"simple","dmg1":"1d4","property":["F|XPHB","L","T"]}""");
        s.Add("Shortbow", Ed, """{"type":"R","weaponCategory":"simple","dmg1":"1d6","property":["A","2H"]}""");
        s.Add("Handaxe", Ed, """{"type":"M","weaponCategory":"simple","dmg1":"1d6","property":["L","T"]}""");
        s.Add("Crossbow, light", Ed, """{"type":"R","weaponCategory":"simple","dmg1":"1d8","property":["A","LD","2H"]}""");
        s.Add("Net", Ed, """{"type":"R","weaponCategory":"martial","property":["S","T"]}""");
        return s;
    }

    private static WeaponLookup Lookup(WeaponStore store) => new(store, new FusionCache(new FusionCacheOptions()));

    private static Task<IReadOnlyList<WeaponInfo>> Find(WeaponLookup l, params string[] equipment) =>
        l.ForEquipmentAsync(equipment, DndVersion.Edition2014, TestContext.Current.CancellationToken);

    [Fact]
    public async Task Longsword_is_martial_1d8_not_finesse()
    {
        var w = (await Find(Lookup(Store()), "Longsword")).Single();
        w.Should().Be(new WeaponInfo("Longsword", "Martial", "1d8", false, false));
    }

    [Fact]
    public async Task Rapier_is_finesse_and_a_tagged_finesse_code_is_read()
    {
        var found = await Find(Lookup(Store()), "Rapier", "Dagger");
        found.Select(w => w.Finesse).Should().AllBeEquivalentTo(true);
        found.Single(w => w.Name == "Dagger").Category.Should().Be("Simple");
    }

    [Fact]
    public async Task Shortbow_is_ranged_and_a_thrown_melee_weapon_is_not()
    {
        var found = await Find(Lookup(Store()), "Shortbow", "Handaxe");
        found.Single(w => w.Name == "Shortbow").Ranged.Should().BeTrue();
        found.Single(w => w.Name == "Handaxe").Ranged.Should().BeFalse();
    }

    [Fact]
    public async Task A_trailing_bracket_and_the_case_are_ignored_and_unknown_names_are_left_out()
    {
        var found = await Find(Lookup(Store()), "longsword (+1)", "Frying pan");
        found.Select(w => w.Name).Should().Equal("Longsword");
    }

    [Fact]
    public async Task Crossbow_matches_in_either_order_and_is_named_naturally()
    {
        var found = await Find(Lookup(Store()), "Light Crossbow", "Crossbow, light");
        found.Should().ContainSingle().Which.Name.Should().Be("Light Crossbow");
        (await Find(Lookup(Store()), "Crossbow, light (20 bolts)")).Should().ContainSingle();
    }

    [Fact]
    public async Task A_weapon_with_no_damage_is_left_out()
    {
        (await Find(Lookup(Store()), "Net")).Should().BeEmpty();
    }

    [Fact]
    public async Task The_edition_list_is_cached()
    {
        var store = Store();
        var lookup = Lookup(store);
        await Find(lookup, "Longsword");
        await Find(lookup, "Rapier");
        store.ListCalls.Should().Be(1);
    }
}