using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Maps.Generation;

namespace DndMcpAICsharpFun.Tests.Maps.Generation;

public sealed class MapPromptTests
{
    private const string Start =
        "Top-down fantasy tabletop role-playing battle map, seen straight from above, orthographic, no perspective.";

    private const string End =
        "Clear walls, floors and paths, readable at a glance, hand-painted style. No words, no letters, no labels, no grid lines, no people.";

    [Theory]
    [InlineData(MapKind.Dungeon, "Dungeon map", "")]
    [InlineData(MapKind.Cave, "Cave map", "")]
    [InlineData(MapKind.Building, "Building floor plan", "Medieval furniture and a brick hearth. ")]
    [InlineData(MapKind.Outdoors, "Outdoor map", "")]
    [InlineData(MapKind.Town, "Town map", "Medieval town with wooden carts and market stalls. ")]
    [InlineData(MapKind.Region, "Region map", "")]
    public void Each_kind_has_its_label_and_addition(MapKind kind, string label, string addition)
    {
        var prompt = MapPrompt.Build(new("A broken altar", kind, MapPlace.Underground, MapLight.Torchlight, MapShape.Square));

        prompt.Should().Be($"{Start} {label}. A broken altar. Underground. Torchlight. {addition}{End}");
        kind.Label().Should().Be(label);
    }

    [Fact]
    public void A_ship_is_described_as_a_room_without_a_roof_so_no_sails_hide_the_deck()
    {
        var prompt = MapPrompt.Build(new("Two cannons", MapKind.Ship, MapPlace.OpenSea, MapLight.Daylight, MapShape.Tall));

        prompt.Should().Be($"{Start} Floor plan of a long wooden boat-shaped room without a roof: plank floor, railing along "
            + $"the edge, round wooden posts, dark water all around. Two cannons. Open sea. Daylight. {End}");
        MapKind.Ship.Label().Should().Be("Ship deck plan");
    }

    [Theory]
    [InlineData("  A crypt.  ", "A crypt")]
    [InlineData("A crypt\r\nwith water\nand an altar.\n", "A crypt with water and an altar")]
    public void The_description_is_one_line_with_one_full_stop(string given, string expected)
    {
        var prompt = MapPrompt.Build(new(given, MapKind.Cave, MapPlace.OpenSea, MapLight.Dim, MapShape.Wide));

        prompt.Should().Be($"{Start} Cave map. {expected}. Open sea. Dim light. {End}");
    }

    [Fact]
    public void Every_choice_has_its_own_words()
    {
        Enum.GetValues<MapPlace>().Select(p => p.Label()).Should().OnlyHaveUniqueItems();
        Enum.GetValues<MapLight>().Select(l => l.Label()).Should().OnlyHaveUniqueItems();
        Enum.GetValues<MapShape>().Select(s => s.Label()).Should().OnlyHaveUniqueItems();
    }
}
