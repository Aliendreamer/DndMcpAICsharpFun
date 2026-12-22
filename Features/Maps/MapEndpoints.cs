using System.Globalization;

using Microsoft.Net.Http.Headers;

namespace DndMcpAICsharpFun.Features.Maps;

/// <summary>The signed-in route behind every map picture.</summary>
public static class MapEndpoints
{
    public static string ImageUrl(long campaignId, long mapId, MapImageSize size) =>
        string.Create(
            CultureInfo.InvariantCulture, $"/campaigns/{campaignId}/maps/{mapId}/image?size={SizeName(size)}");

    internal static WebApplication MapMapImageEndpoints(this WebApplication app)
    {
        app.MapGet("/campaigns/{campaignId:long}/maps/{mapId:long}/image", Image)
            .RequireAuthorization().RequireRateLimiting("mapImages");
        return app;
    }

    private static string SizeName(MapImageSize size) => size == MapImageSize.Full ? "full" : "thumb";

    // The row is read first, as the caller: without it there is no 304 and nothing is asked of the store.
    private static async Task<IResult> Image(
        long campaignId, long mapId, string? size, HttpContext ctx, MapRepository maps, IMapImageStore store,
        CancellationToken ct)
    {
        MapImageSize? asked = size switch
        {
            null or "full" => MapImageSize.Full,
            "thumb" => MapImageSize.Thumb,
            _ => null,
        };
        if (asked is not { } wanted) return Results.NotFound();
        if (await maps.GetAsync(campaignId, mapId, ct) is not { } map) return Results.NotFound();

        // The pictures under a key never change.
        var tag = new EntityTagHeaderValue($"\"{map.ImageKey:N}-{SizeName(wanted)}\"");
        if (ctx.Request.GetTypedHeaders().IfNoneMatch.Any(t => t.Compare(tag, useStrongComparison: false)))
        {
            SetHeaders(ctx.Response, tag);
            return Results.StatusCode(StatusCodes.Status304NotModified);
        }

        Stream? picture;
        try
        {
            picture = await store.OpenAsync(new MapImageRef(campaignId, map.ImageKey), wanted, ct);
        }
        catch (MapStoreUnavailableException)
        {
            return Results.StatusCode(StatusCodes.Status503ServiceUnavailable);
        }

        if (picture is null) return Results.NotFound();
        SetHeaders(ctx.Response, tag);
        return Results.Stream(picture, "image/webp");
    }

    private static void SetHeaders(HttpResponse response, EntityTagHeaderValue tag)
    {
        // Asked for again every time, so a map that was hidden is gone at once.
        response.Headers.CacheControl = "private, no-cache";
        response.Headers.XContentTypeOptions = "nosniff";
        response.Headers.ETag = tag.ToString();
    }
}
