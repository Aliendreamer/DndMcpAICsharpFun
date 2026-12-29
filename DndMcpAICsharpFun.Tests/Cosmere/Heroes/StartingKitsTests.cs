using System.Text.RegularExpressions;

using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Cosmere.Heroes;

using static DndMcpAICsharpFun.Tests.Cosmere.Heroes.MadeUpRulebook;

namespace DndMcpAICsharpFun.Tests.Cosmere.Heroes;

public sealed partial class StartingKitsTests
{
    [Fact]
    public void A_kit_is_read_as_items_money_and_choices()
    {
        var kit = StartingKits.Read(Book.Records[TravelKit], Book, era: 2);

        using var scope = new AssertionScope();
        kit.Items.Should().Equal(
            new CosmereItem("Plate Coat", Worn: true, RecordId: PlateCoat), new CosmereItem("Coat", RecordId: LeatherCoat),
            new CosmereItem("Bag with rope (10 feet, wet)"), new CosmereItem("5 candles"), new CosmereItem("Kite"));
        kit.Money.Should().Be(new KitMoney(10, 3, 6));
        StartingKits.Read(Book.Records[TravelKit], Book, era: 1).Money.Should().Be(new KitMoney(1, 3, 6));
        kit.Expertise.Should().Be("Knots");
        kit.Choices.Should().HaveCount(2, "the weapon and the words about the expertise are the player's to read");
    }

    [Theory]
    [InlineData(CosmereWorld.Stormlight, null)]
    [InlineData(CosmereWorld.Mistborn, 1)]
    [InlineData(CosmereWorld.Mistborn, 2)]
    public void Every_kit_of_the_books_is_read_whole(CosmereWorld world, int? era)
    {
        var book = RealHeroBooks.Rulebook(world);
        var kits = book.Records.Values.Where(r => r.Kind == HeroRecords.Kit).ToList();

        using var scope = new AssertionScope();
        kits.Should().NotBeEmpty();
        foreach (var (kit, i) in kits.Select((k, i) => (k, i)))
        {
            var read = StartingKits.Read(kit, book, era);
            read.Items.Should().NotBeEmpty("kit {0}", i);
            (read.Money is not null).Should().Be(AnyDice().IsMatch(kit.Text), "kit {0} has money", i);
            var armor = kit.Fields.TryGetProperty("armor", out var text) && text.GetString() != "None";
            read.Items.Count(item => item.Worn).Should().Be(armor ? 1 : 0, "kit {0} has armour", i);
            (read.Expertise is not null).Should().Be(kit.Fields.TryGetProperty(SheetCheck.KitExpertise, out _), "kit {0}", i);
        }
    }

    [GeneratedRegex(@"\dd\d")]
    private static partial Regex AnyDice();
}