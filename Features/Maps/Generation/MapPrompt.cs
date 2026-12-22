namespace DndMcpAICsharpFun.Features.Maps.Generation;

/// <summary>The text the image model gets: always a view from above, without words, labels or grid.</summary>
public static class MapPrompt
{
    public static string Build(MapRequest request)
    {
        var description = request.Description.ReplaceLineEndings(" ").Trim().TrimEnd('.').TrimEnd();
        var addition = Addition(request.Kind);
        return "Top-down fantasy tabletop role-playing battle map, seen straight from above, orthographic, no perspective. "
            + $"{request.Kind.Label()}. {description}. {request.Place.Label()}. {request.Light.Label()}. "
            + (addition is null ? "" : addition + " ")
            + "Clear walls, floors and paths, readable at a glance, hand-painted style. "
            + "No words, no letters, no labels, no grid lines, no people.";
    }

    /// <summary>What the model needs to be told to draw this kind of place from above.</summary>
    private static string? Addition(MapKind kind) => kind switch
    {
        MapKind.Town => "Medieval town with wooden carts and market stalls.",
        MapKind.Ship => "Plan of the open deck, masts seen from above, sails furled.",
        MapKind.Building => "Medieval furniture and a brick hearth.",
        _ => null,
    };
}
