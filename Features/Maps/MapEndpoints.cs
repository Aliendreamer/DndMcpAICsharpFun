using System.Globalization;
using System.Security.Claims;

using Microsoft.Net.Http.Headers;

namespace DndMcpAICsharpFun.Features.Maps;

/// <summary>
/// The signed-in routes behind every map picture: a map in the caller's own library, and a map a campaign has.
/// </summary>
public static class MapEndpoints
{
    public static string ImageUrl(long campaignId, long mapId, MapImageSize size) =>
        string.Create(
            CultureInfo.InvariantCulture, $"/campaigns/{campaignId}/maps/{mapId}/image?size={SizeName(size)}");

    public static string LibraryImageUrl(long mapId, MapImageSize size) =>
        string.Create(CultureInfo.InvariantCulture, $"/maps/{mapId}/image?size={SizeName(size)}");

    internal static WebApplication MapMapImageEndpoints(this WebApplication app)
    {
        app.MapGet("/maps/{mapId:long}/image", LibraryImage)
            .RequireAuthorization().RequireRateLimiting("mapImages");
        app.MapGet("/campaigns/{campaignId:long}/maps/{mapId:long}/image", CampaignImage)
            .RequireAuthorization().RequireRateLimiting("mapImages");
        return app;
    }

    private static string SizeName(MapImageSize size) => size == MapImageSize.Full ? "full" : "thumb";

    private static MapImageSize? Asked(string? size) => size switch
    {
        null or "full" => MapImageSize.Full,
        "thumb" => MapImageSize.Thumb,
        _ => null,
    };

    // The row is read first, as the caller: without it there is no 304 and nothing is asked of the store.
    private static async Task<IResult> LibraryImage(
        long mapId, string? size, HttpContext ctx, MapLibraryRepository maps, IMapImageStore store, CancellationToken ct)
    {
        if (Asked(size) is not { } wanted) return Results.NotFound();
        if (!long.TryParse(
                ctx.User.FindFirst(ClaimTypes.NameIdentifier)?.Value, NumberStyles.None, CultureInfo.InvariantCulture,
                out var userId))
        {
            return Results.NotFound();
        }

        return await maps.GetAsync(userId, mapId, ct) is { } map
            ? await PictureAsync(new MapImageRef(map.UserId, map.ImageKey), wanted, ctx, store, ct)
            : Results.NotFound();
    }

    private static async Task<IResult> CampaignImage(
        long campaignId, long mapId, string? size, HttpContext ctx, MapRepository maps, IMapImageStore store,
        CancellationToken ct)
    {
        if (Asked(size) is not { } wanted) return Results.NotFound();
        return await maps.GetAsync(campaignId, mapId, ct) is { } map
            ? await PictureAsync(new MapImageRef(map.OwnerUserId, map.ImageKey), wanted, ctx, store, ct)
            : Results.NotFound();
    }

    private static async Task<IResult> PictureAsync(
        MapImageRef image, MapImageSize wanted, HttpContext ctx, IMapImageStore store, CancellationToken ct)
    {
        // The pictures under a key never change.
        var tag = new EntityTagHeaderValue($"\"{image.ImageKey:N}-{SizeName(wanted)}\"");
        if (ctx.Request.GetTypedHeaders().IfNoneMatch.Any(t => t.Compare(tag, useStrongComparison: false)))
        {
            SetHeaders(ctx.Response, tag);
            return Results.StatusCode(StatusCodes.Status304NotModified);
        }

        Stream? picture;
        try
        {
            picture = await store.OpenAsync(image, wanted, ct);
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
