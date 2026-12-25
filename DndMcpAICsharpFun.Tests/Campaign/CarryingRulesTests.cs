using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.State;
using DndMcpAICsharpFun.Features.Dice;
using DndMcpAICsharpFun.Features.Resolution;

namespace DndMcpAICsharpFun.Tests.Campaign;

/// <summary>What a hero's carried weight does, pure.</summary>
public sealed class CarryingRulesTests
{
    private static readonly WeightBook Weights = new(
    [
        new ItemWeightRow { Edition = nameof(DndVersion.Edition2014), Name = "Stone", Pounds = 1m },
        new ItemWeightRow { Edition = nameof(DndVersion.Edition2014), Name = "Ring", Pounds = 0m },
    ]);

    private static CharacterSheet Sheet(int strength, int stones = 0, params (string Name, string Description)[] features) => new()
    {
        Strength = strength,
        Equipment = stones > 0 ? [new EquipmentLine("Stone", stones)] : [],
        Features = [.. features.Select(f => new CharacterFeature { Name = f.Name, Description = f.Description })],
    };

    private static CarriedLoad Load(
        CharacterSheet sheet, bool variant = false, DndVersion edition = DndVersion.Edition2014, Coins? coins = null) =>
        CarryingRules.For(sheet, coins ?? new Coins(), Weights, edition, variant)!;

    [Fact]
    public void The_band_changes_only_above_a_border()
    {
        (int Pounds, bool Variant, DndVersion Edition, int Limit, LoadBand Band)[] rows =
        [
            (150, false, DndVersion.Edition2014, 150, LoadBand.Free),
            (151, false, DndVersion.Edition2014, 150, LoadBand.OverLimit),
            (300, false, DndVersion.Edition2024, 150, LoadBand.OverLimit),
            (301, false, DndVersion.Edition2024, 150, LoadBand.OverDrag),
            (110, false, DndVersion.Edition2014, 150, LoadBand.Free),
            (50, true, DndVersion.Edition2014, 150, LoadBand.Free),
            (51, true, DndVersion.Edition2014, 150, LoadBand.Encumbered),
            (100, true, DndVersion.Edition2014, 150, LoadBand.Encumbered),
            (101, true, DndVersion.Edition2014, 150, LoadBand.HeavilyEncumbered),
            (150, true, DndVersion.Edition2014, 150, LoadBand.HeavilyEncumbered),
            (151, true, DndVersion.Edition2014, 150, LoadBand.OverLimit),
            (301, true, DndVersion.Edition2014, 150, LoadBand.OverDrag),
            (110, true, DndVersion.Edition2024, 150, LoadBand.Free), // the variant is 2014's alone
        ];

        using var _ = new AssertionScope();
        foreach (var (pounds, variant, edition, limit, band) in rows)
        {
            var load = Load(Sheet(10, pounds), variant, edition);
            (load.Pounds, load.Limit, load.Band, load.Variant).Should().Be(
                ((decimal)pounds, limit, band, variant && edition == DndVersion.Edition2014),
                $"{pounds} lb, variant {variant}, {edition}");
        }
    }

    [Fact]
    public void A_trait_that_counts_as_larger_doubles_the_limit_and_the_steps()
    {
        (string Name, string Description, int Limit, LoadBand At110)[] rows =
        [
            ("Powerful Build", "Species trait, Goliath", 300, LoadBand.Encumbered),
            (" equine build ", "", 300, LoadBand.Encumbered),
            ("Little Giant", "", 300, LoadBand.Encumbered),
            ("Aspect of the Beast (Bear)", "PHB, Barbarian 6", 300, LoadBand.Encumbered),
            ("Aspect of the Beast", "Bear", 300, LoadBand.Encumbered),
            // Which animal is not recorded, so nothing is guessed.
            ("Aspect of the Beast", "PHB, Barbarian 6", 150, LoadBand.HeavilyEncumbered),
            ("Aspect of the Beast (Eagle)", "", 150, LoadBand.HeavilyEncumbered),
            ("Darkvision", "", 150, LoadBand.HeavilyEncumbered),
        ];

        using var _ = new AssertionScope();
        foreach (var (name, description, limit, band) in rows)
        {
            var load = Load(Sheet(10, 110, (name, description)), variant: true);
            (load.Limit, load.Band).Should().Be((limit, band), $"'{name}' ({description})");
        }
    }

    [Fact]
    public void A_beast_whose_animal_the_sheet_does_not_name_is_told()
    {
        (string Name, string Description, bool Unnamed)[] rows =
        [
            ("Aspect of the Beast", "Path of the Totem Warrior, Barbarian 6", true),
            ("Aspect of the Beast", "Bear", false),
            ("Aspect of the Beast (Eagle)", "", false),
            ("Aspect of the Beast", "the wolf", false),
            ("Darkvision", "", false),
        ];

        using var _ = new AssertionScope();
        foreach (var (name, description, unnamed) in rows)
            Load(Sheet(10, 0, (name, description))).AnimalUnnamed.Should().Be(unnamed, $"'{name}' ({description})");
    }

    [Fact]
    public void Carried_lines_and_coins_count_and_an_unknown_weight_is_named()
    {
        var sheet = Sheet(10);
        sheet.Equipment =
        [
            new EquipmentLine("Stone", 3),
            new EquipmentLine("Stone", 500, Carried: false),
            new EquipmentLine("Ring", 2),
            new EquipmentLine("Broom"),
            new EquipmentLine("broom", 2),
            new EquipmentLine("Idol", 2, Weight: 2.5m),
            new EquipmentLine("Tent", Carried: false),
        ];

        var load = Load(sheet, coins: new Coins(10, 10, 10, 10, 35));

        load.Pounds.Should().Be(3m + 5m + 1.5m);
        load.Unknown.Should().Equal("Broom");
        load.Band.Should().Be(LoadBand.Free);
    }

    [Fact]
    public void Without_a_strength_there_is_no_limit_and_nothing_slows()
    {
        var load = CarryingRules.For(Sheet(0, 900), new Coins(), Weights, DndVersion.Edition2014, true);

        load.Should().BeNull();
        CarryingRules.Speed(DndVersion.Edition2014, 30, 0, load).Should().Be((30, false));
        CarryingRules.Hinders(load, Ability.Strength).Should().BeFalse();
    }

    [Fact]
    public void Speed_loses_the_weight_first_then_exhaustion_then_stops_at_five()
    {
        (int Pounds, bool Variant, DndVersion Edition, int Speed, int Exhaustion, int Left, bool Slowed)[] rows =
        [
            (10, true, DndVersion.Edition2014, 30, 0, 30, false),
            (60, true, DndVersion.Edition2014, 30, 0, 20, true),
            (110, true, DndVersion.Edition2014, 30, 0, 10, true),
            (110, true, DndVersion.Edition2014, 30, 2, 5, true), // (30 - 20) / 2
            (60, true, DndVersion.Edition2014, 30, 5, 0, false), // exhaustion alone stops the hero
            (160, false, DndVersion.Edition2014, 30, 0, 5, true),
            (160, false, DndVersion.Edition2014, 30, 2, 5, true),
            (160, true, DndVersion.Edition2014, 40, 0, 5, true),
            (160, false, DndVersion.Edition2024, 30, 6, 0, false),
            (110, false, DndVersion.Edition2024, 30, 2, 20, false),
            (160, false, DndVersion.Edition2024, 0, 0, 0, false),
        ];

        using var _ = new AssertionScope();
        foreach (var (pounds, variant, edition, speed, exhaustion, left, slowed) in rows)
            CarryingRules.Speed(edition, speed, exhaustion, Load(Sheet(10, pounds), variant, edition)).Should().Be(
                (left, slowed), $"{pounds} lb, speed {speed}, exhaustion {exhaustion}, variant {variant}, {edition}");
    }

    [Fact]
    public void Only_a_heavy_load_of_the_variant_hinders_strength_dexterity_and_constitution()
    {
        var heavy = Load(Sheet(10, 101), variant: true);
        var encumbered = Load(Sheet(10, 100), variant: true);
        var overPlain = Load(Sheet(10, 160));
        var overVariant = Load(Sheet(10, 160), variant: true);

        using var _ = new AssertionScope();
        foreach (var ability in Enum.GetValues<Ability>())
        {
            var physical = ability is Ability.Strength or Ability.Dexterity or Ability.Constitution;
            CarryingRules.Hinders(heavy, ability).Should().Be(physical, $"heavy, {ability}");
            CarryingRules.Hinders(overVariant, ability).Should().Be(physical, $"over the limit, {ability}");
            CarryingRules.Hinders(encumbered, ability).Should().BeFalse($"encumbered, {ability}");
            CarryingRules.Hinders(overPlain, ability).Should().BeFalse($"without the variant, {ability}");
        }

        CarryingRules.Hinders(heavy, null).Should().BeFalse();
    }
}