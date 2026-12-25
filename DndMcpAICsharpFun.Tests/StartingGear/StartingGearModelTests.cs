using System.Text.Json;

using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Dice;
using DndMcpAICsharpFun.Features.Equipment;
using DndMcpAICsharpFun.Features.StartingGear;

using Microsoft.Extensions.Logging.Abstractions;

using NSubstitute;

namespace DndMcpAICsharpFun.Tests.StartingGear;

/// <summary>A few packages in place of the books.</summary>
internal sealed class FixedStartingGear(params StartingEquipmentRow[] rows) : IStartingGearSource
{
    public static StartingEquipmentRow Row(EntityType type, CanonicalStartingEquipment package, string source = "PHB") => new()
    {
        Edition = nameof(DndVersion.Edition2014),
        SourceBook = source,
        EntityType = type,
        Name = package.EntityId,
        PackageJson = JsonSerializer.Serialize(package),
    };

    public Task<StartingGearBook> GetAsync(CancellationToken ct) => Task.FromResult(new StartingGearBook(rows, []));
}

/// <summary>What the "Equipment" part of the New hero page keeps and drops.</summary>
public sealed class StartingGearModelTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static PackageChoice AorB() => new(
        [new PackageOption("A", [new PackageItem("Torch", 1)]), new PackageOption("B", [new PackageItem("Rope", 1)])]);

    private readonly IRandomSource _dice = Substitute.For<IRandomSource>();
    private readonly StartingGearModel _model;

    public StartingGearModelTests()
    {
        var catalog = Substitute.For<IEquipmentCatalog>();
        catalog.GetAsync(Arg.Any<DndVersion>(), Arg.Any<CancellationToken>()).Returns(
            [new CatalogItem("Chain mail", "Heavy Armor", "Mundane", "PHB", Price: 7500)]);
        _model = new StartingGearModel(new FixedStartingGear(
            FixedStartingGear.Row(EntityType.Class, new("Fighter", [AorB()], new StartingGold(5, 4, 10))),
            FixedStartingGear.Row(EntityType.Class, new("Monk", [AorB()])),
            FixedStartingGear.Row(EntityType.Background, new("Soldier", [AorB()]))), catalog, _dice, NullLogger.Instance);
    }

    private Task ShowAsync(string className, string background = "Soldier") =>
        _model.ShowAsync(DndVersion.Edition2014, className, background, null, Ct);

    [Fact]
    public async Task Another_class_drops_only_what_was_chosen_for_the_class()
    {
        await ShowAsync("Fighter");
        _model.Mode.Should().Be(GearMode.Package, "the books' package comes first");
        _model.TakeOption(GearPart.Class, 0, "A");
        _model.TakeOption(GearPart.Background, 0, "B");
        _model.Result.Problem.Should().BeNull();

        await ShowAsync("Monk");

        using var _ = new AssertionScope();
        _model.Taken(GearPart.Class, 0).Should().BeNull();
        _model.Taken(GearPart.Background, 0)!.Key.Should().Be("B");
        _model.Result.Problem.Should().NotBeNull();
    }

    [Fact]
    public async Task The_gold_of_a_class_is_rolled_once_while_the_page_is_open()
    {
        _dice.Next(1, 5).Returns(4, 4, 4, 4, 4, 1);
        await ShowAsync("Fighter");
        _model.Want(GearMode.Gold);
        _model.RollGold();
        _model.RollGold();
        await ShowAsync("Monk");
        _model.Mode.Should().Be(GearMode.Package, "a Monk here has no gold to roll");
        await ShowAsync("Fighter");
        _model.RollGold();

        (_model.Mode, _model.RolledGold).Should().Be((GearMode.Gold, 200));
    }

    [Fact]
    public async Task No_more_is_bought_than_the_money_pays()
    {
        _dice.Next(1, 5).Returns(4);
        await ShowAsync("Fighter");
        _model.Want(GearMode.Gold);
        _model.RollGold();

        for (var i = 0; i < 4; i++) _model.Buy("Chain mail");

        _model.Basket.Should().Equal(new PackageItem("Chain mail", 2));
        _model.Result.Problem.Should().BeNull();
    }

    [Fact]
    public async Task Without_a_package_in_the_books_the_equipment_is_decided_later()
    {
        await ShowAsync("Artificer", "Homebrew");

        (_model.Mode, _model.Result.Problem).Should().Be((GearMode.Later, null));
    }
}