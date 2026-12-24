using System.Text.Json;

using AwesomeAssertions;
using AwesomeAssertions.Execution;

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
        public bool Throws;

        public void Add(string name, string edition, string fieldsJson, string source = "PHB")
        {
            using var doc = JsonDocument.Parse(fieldsJson);
            Weapons.Add(new EntityEnvelope($"{source}.weapon.{name}", EntityType.Weapon, name, source, edition, 1,
                new FirstAppearance(source, edition, 1), [], [], "", doc.RootElement.Clone()));
        }

        public Task<IReadOnlyList<EntityEnvelope>> ListFullAsync(EntitySearchQuery query, CancellationToken ct)
        {
            Interlocked.Increment(ref ListCalls);
            if (Throws) throw new InvalidOperationException("Qdrant is down");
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
        s.Add("Crossbow, hand", Ed, """{"type":"R","weaponCategory":"martial","dmg1":"1d6","property":["A","L","LD"]}""");
        s.Add("Crossbow, heavy", Ed, """{"type":"R","weaponCategory":"martial","dmg1":"1d10","property":["A","H","LD","2H"]}""");
        s.Add("Rifle, hunting", Ed, """{"type":"R","weaponCategory":"martial","dmg1":"2d6","property":["A","2H"]}""");
        s.Add("Net", Ed, """{"type":"R","weaponCategory":"martial","property":["S","T"]}""");
        return s;
    }

    private static WeaponLookup Lookup(WeaponStore store, TimeSpan? empty = null) =>
        new(store, new FusionCache(new FusionCacheOptions()), empty);

    private static Task<IReadOnlyList<WeaponInfo>> Find(WeaponLookup l, params string[] equipment) =>
        l.ForEquipmentAsync(equipment, DndVersion.Edition2014, TestContext.Current.CancellationToken);

    private static async Task<string[]> Names(WeaponLookup l, params string[] equipment) =>
        [.. (await Find(l, equipment)).Select(w => w.Name)];

    [Fact]
    public async Task A_failing_store_gives_no_weapons_and_the_empty_answer_is_cached()
    {
        var store = Store();
        store.Throws = true;
        var lookup = Lookup(store);

        (await Find(lookup, "Longsword")).Should().BeEmpty();
        (await Find(lookup, "Longsword")).Should().BeEmpty();

        store.ListCalls.Should().Be(1);
    }

    [Fact]
    public async Task A_failing_store_is_tried_again_after_the_short_empty_duration()
    {
        var store = Store();
        store.Throws = true;
        var lookup = Lookup(store, TimeSpan.FromMilliseconds(1));
        (await Find(lookup, "Longsword")).Should().BeEmpty();

        store.Throws = false;
        await Task.Delay(100, TestContext.Current.CancellationToken);
        (await Names(lookup, "Longsword")).Should().Equal("Longsword");
    }

    [Fact]
    public async Task A_cancelled_caller_still_cancels()
    {
        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();
        var store = Store();
        store.Throws = true;

        var act = () => Lookup(store).ForEquipmentAsync(["Longsword"], DndVersion.Edition2014, cts.Token);

        await act.Should().ThrowAsync<OperationCanceledException>();
    }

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
    public async Task A_two_handed_code_sets_TwoHanded_plain_or_tagged()
    {
        var store = Store();
        store.Add("Greatsword", Ed, """{"type":"M","weaponCategory":"martial","dmg1":"2d6","property":["H","2H|XPHB"]}""");
        var found = await Find(Lookup(store), "Greatsword", "Longsword", "Light crossbow");
        found.Single(w => w.Name == "Greatsword").TwoHanded.Should().BeTrue();
        found.Single(w => w.Name == "Light Crossbow").TwoHanded.Should().BeTrue();
        found.Single(w => w.Name == "Longsword").TwoHanded.Should().BeFalse();
    }

    [Fact]
    public async Task Shortbow_is_ranged_and_a_thrown_melee_weapon_is_not()
    {
        var found = await Find(Lookup(Store()), "Shortbow", "Handaxe");
        found.Single(w => w.Name == "Shortbow").Ranged.Should().BeTrue();
        found.Single(w => w.Name == "Handaxe").Ranged.Should().BeFalse();
    }

    [Fact]
    public async Task The_case_and_a_bracket_number_are_ignored_and_unknown_names_are_left_out()
    {
        (await Names(Lookup(Store()), "dagger (2)", "Frying pan")).Should().Equal("Dagger");
    }

    [Fact]
    public async Task A_renamed_weapon_matches_in_either_order()
    {
        (string Equipment, string Expected)[] rows =
        [
            ("Crossbow, light", "Light Crossbow"), ("Light Crossbow", "Light Crossbow"), ("Light Crossbows", "Light Crossbow"),
            ("Crossbow, light (20 bolts)", "Light Crossbow"), ("Crossbow, hand", "Hand Crossbow"),
            ("Hand Crossbow", "Hand Crossbow"), ("Crossbow, heavy", "Heavy Crossbow"), ("Rifle, hunting", "Hunting Rifle"),
            ("Hunting Rifle", "Hunting Rifle"),
        ];

        using var _ = new AssertionScope();
        foreach (var r in rows)
            (await Names(Lookup(Store()), r.Equipment)).Should().Equal([r.Expected], $"equipment {r.Equipment}");
    }

    [Fact]
    public async Task A_weapon_with_no_damage_is_left_out()
    {
        (await Names(Lookup(Store()), "Net")).Should().BeEmpty();
    }

    [Fact]
    public async Task A_magic_variant_matches_its_base_weapon()
    {
        (string Equipment, string Name, int Bonus)[] rows =
        [
            ("Longsword +1", "Longsword +1", 1), ("Longsword (+2)", "Longsword +2", 2), ("+3 Longsword", "Longsword +3", 3),
            ("Longsword +4", "Longsword", 0), ("Longsword", "Longsword", 0),
        ];

        using var _ = new AssertionScope();
        foreach (var r in rows)
        {
            var w = (await Find(Lookup(Store()), r.Equipment)).Single();
            w.Name.Should().Be(r.Name, $"equipment {r.Equipment}");
            w.MagicBonus.Should().Be(r.Bonus, $"equipment {r.Equipment}");
            w.Category.Should().Be("Martial");
            w.DamageDice.Should().Be("1d8");
        }
    }

    [Fact]
    public async Task Free_text_matches_every_weapon_it_names_as_whole_words()
    {
        (string Equipment, string? Expected)[] rows =
        [
            ("Two handaxes", "Handaxe"), ("Shortbow and quiver of 20 arrows", "Shortbow"),
            ("Light crossbow and 20 bolts", "Light Crossbow"), ("Longsword and shield", "Longsword"),
            ("a martial weapon and a shield", null), ("Daggers (2)", "Dagger"), ("Longsword +1 and shield", "Longsword +1"),
        ];

        using var _ = new AssertionScope();
        foreach (var r in rows)
        {
            var names = await Names(Lookup(Store()), r.Equipment);
            if (r.Expected is null) names.Should().BeEmpty($"equipment {r.Equipment}");
            else names.Should().Equal([r.Expected], $"equipment {r.Equipment}");
        }
    }

    [Fact]
    public async Task Free_text_can_name_several_weapons_in_order()
    {
        (await Names(Lookup(Store()), "Rapier, dagger and a shortbow")).Should().Equal("Rapier", "Dagger", "Shortbow");
    }

    [Fact]
    public async Task A_part_of_a_word_is_not_a_match()
    {
        (await Names(Lookup(Store()), "Daggerfall map", "Longswordsman")).Should().BeEmpty();
    }

    [Fact]
    public async Task The_longest_name_wins()
    {
        var store = Store();
        store.Add("Crossbow", Ed, """{"type":"R","weaponCategory":"simple","dmg1":"1d4","property":["A"]}""");
        (await Names(Lookup(store), "Light crossbow and 20 bolts")).Should().Equal("Light Crossbow");
        (await Names(Lookup(store), "Crossbow")).Should().Equal("Crossbow");
    }

    [Fact]
    public async Task A_weapon_listed_twice_gives_one_weapon()
    {
        (await Names(Lookup(Store()), "Dagger", "Dagger (spare)", "daggers")).Should().Equal("Dagger");
    }

    [Fact]
    public async Task The_phb_row_wins_then_the_source_name_not_the_store_order()
    {
        var store = Store();
        store.Add("Longsword", Ed, """{"type":"M","weaponCategory":"martial","dmg1":"1d12"}""", "AAA");
        store.Add("Spear", Ed, """{"type":"M","weaponCategory":"simple","dmg1":"1d10"}""", "ZZZ");
        store.Add("Spear", Ed, """{"type":"M","weaponCategory":"simple","dmg1":"1d6"}""", "BBB");
        store.Add("Spear", Ed, """{"type":"M","weaponCategory":"simple","dmg1":"1d8"}""", "CCC");
        var found = await Find(Lookup(store), "Longsword", "Spear");
        found.Single(w => w.Name == "Longsword").DamageDice.Should().Be("1d8");
        found.Single(w => w.Name == "Spear").DamageDice.Should().Be("1d6");
    }

    [Fact]
    public async Task The_2024_phb_source_wins_in_2024()
    {
        var store = new WeaponStore();
        store.Add("Longsword", "Edition2024", """{"type":"M","weaponCategory":"martial","dmg1":"1d12"}""", "AAA");
        store.Add("Longsword", "Edition2024", """{"type":"M","weaponCategory":"martial","dmg1":"1d8"}""", "XPHB");
        var found = await Lookup(store).ForEquipmentAsync(["Longsword"], DndVersion.Edition2024, TestContext.Current.CancellationToken);
        found.Single().DamageDice.Should().Be("1d8");
    }

    [Fact]
    public async Task An_edition_never_sees_the_other_editions_rows_and_each_edition_is_cached_on_its_own()
    {
        var store = new WeaponStore();
        store.Add("Longsword", Ed, """{"type":"M","weaponCategory":"martial","dmg1":"1d8"}""");
        store.Add("Greatsword", "Edition2024", """{"type":"M","weaponCategory":"martial","dmg1":"2d6"}""", "XPHB");
        var lookup = Lookup(store);
        var ct = TestContext.Current.CancellationToken;
        (await lookup.ForEquipmentAsync(["Longsword", "Greatsword"], DndVersion.Edition2014, ct)).Select(w => w.Name)
            .Should().Equal("Longsword");
        (await lookup.ForEquipmentAsync(["Longsword", "Greatsword"], DndVersion.Edition2024, ct)).Select(w => w.Name)
            .Should().Equal("Greatsword");
        store.ListCalls.Should().Be(2);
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

    [Fact]
    public async Task An_empty_list_is_kept_only_briefly()
    {
        var store = new WeaponStore();
        var lookup = Lookup(store, TimeSpan.FromMilliseconds(50));
        (await Find(lookup, "Longsword")).Should().BeEmpty();
        store.Add("Longsword", Ed, """{"type":"M","weaponCategory":"martial","dmg1":"1d8"}""");
        await Task.Delay(300, TestContext.Current.CancellationToken);
        (await Find(lookup, "Longsword")).Should().ContainSingle();
        store.ListCalls.Should().Be(2);
    }
}