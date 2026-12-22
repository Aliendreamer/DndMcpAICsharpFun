namespace DndMcpAICsharpFun.Features.Maps.Generation;

public enum MapKind { Dungeon, Cave, Building, Outdoors, Town, Region, Ship }

public enum MapPlace { Underground, Forest, Mountains, Coast, OpenSea, Desert, Swamp, Snow, City }

public enum MapLight { Daylight, Torchlight, Lamplight, Moonlight, Dim }

public enum MapShape { Square, Wide, Tall }

/// <summary>What the DM asks for. The description is never stored or logged.</summary>
public sealed record MapRequest(string Description, MapKind Kind, MapPlace Place, MapLight Light, MapShape Shape);

/// <summary>The words for each choice, on the page and in the prompt, and the size of each shape.</summary>
public static class MapChoices
{
    /// <summary>Also the name a kept map gets until the DM changes it.</summary>
    public static string Label(this MapKind kind) => kind switch
    {
        MapKind.Dungeon => "Dungeon map",
        MapKind.Cave => "Cave map",
        MapKind.Building => "Building floor plan",
        MapKind.Outdoors => "Outdoor map",
        MapKind.Town => "Town map",
        MapKind.Region => "Region map",
        MapKind.Ship => "Ship deck plan",
        _ => throw new ArgumentOutOfRangeException(nameof(kind)),
    };

    public static string Label(this MapPlace place) => place switch
    {
        MapPlace.Underground => "Underground",
        MapPlace.Forest => "Forest",
        MapPlace.Mountains => "Mountains",
        MapPlace.Coast => "Coast",
        MapPlace.OpenSea => "Open sea",
        MapPlace.Desert => "Desert",
        MapPlace.Swamp => "Swamp",
        MapPlace.Snow => "Snow",
        MapPlace.City => "City",
        _ => throw new ArgumentOutOfRangeException(nameof(place)),
    };

    public static string Label(this MapLight light) => light switch
    {
        MapLight.Daylight => "Daylight",
        MapLight.Torchlight => "Torchlight",
        MapLight.Lamplight => "Warm lamplight",
        MapLight.Moonlight => "Moonlight",
        MapLight.Dim => "Dim light",
        _ => throw new ArgumentOutOfRangeException(nameof(light)),
    };

    public static string Label(this MapShape shape) => shape switch
    {
        MapShape.Square => "Square",
        MapShape.Wide => "Wide",
        MapShape.Tall => "Tall",
        _ => throw new ArgumentOutOfRangeException(nameof(shape)),
    };

    public static (int Width, int Height) Size(this MapShape shape) => shape switch
    {
        MapShape.Square => (1024, 1024),
        MapShape.Wide => (1216, 832),
        MapShape.Tall => (832, 1216),
        _ => throw new ArgumentOutOfRangeException(nameof(shape)),
    };
}
