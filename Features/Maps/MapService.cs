using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.Access;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

namespace DndMcpAICsharpFun.Features.Maps;

/// <summary>What the pages do to a campaign's maps beyond the rows: everything that also touches the picture store.</summary>
public interface IMapService
{
    bool StorageConfigured { get; }

    /// <summary>Null when the map was saved, else the sentence to show.</summary>
    Task<string?> UploadAsync(long userId, long campaignId, string name, byte[] file, CancellationToken ct);

    /// <summary>Saves a drawn picture; answers as <see cref="UploadAsync"/> does.</summary>
    Task<string?> KeepAsync(long userId, long campaignId, string name, MapPicture picture, CancellationToken ct);

    Task<bool> DeleteAsync(long campaignId, long mapId, CancellationToken ct);

    /// <summary>
    /// Why this user cannot add a map now (role, archived, the campaign is full), without asking for a name; null when
    /// they can. Throws <see cref="LookOnlyException"/> in a look-only view.
    /// </summary>
    Task<string?> WhyNotAddAsync(long userId, long campaignId, CancellationToken ct);
}

public sealed partial class MapService(
    IMapImageStore store, MapImages images, MapRepository maps, CampaignAccess access, DbSessionContext session,
    ILogger<MapService> log) : IMapService
{
    public const string NotAllowed = "You can't change this campaign's maps.";
    public const string StoreDown = "Maps are not available right now. Try again later.";

    public bool StorageConfigured => store.IsConfigured;

    public async Task<string?> UploadAsync(long userId, long campaignId, string name, byte[] file, CancellationToken ct)
    {
        if (await RefusalAsync(userId, campaignId, name, ct) is { } refusal) return refusal;
        return await images.ReadAsync(file, ct) switch
        {
            MapPicture picture => await SaveAsync(userId, campaignId, name, picture, MapSource.Uploaded, ct),
            PictureRefused bad => bad.Reason,
        };
    }

    public async Task<string?> KeepAsync(
        long userId, long campaignId, string name, MapPicture picture, CancellationToken ct) =>
        await RefusalAsync(userId, campaignId, name, ct)
        ?? await SaveAsync(userId, campaignId, name, picture, MapSource.Generated, ct);

    public async Task<bool> DeleteAsync(long campaignId, long mapId, CancellationToken ct)
    {
        if (await maps.DeleteAsync(campaignId, mapId, ct) is not { } key) return false;
        await RemovePicturesAsync(new MapImageRef(campaignId, key));
        return true;
    }

    /// <summary>Why this user cannot add a map of this name now, before any picture is read or stored.</summary>
    private async Task<string?> RefusalAsync(long userId, long campaignId, string name, CancellationToken ct) =>
        MapRepository.ValidateName(name) ?? await WhyNotAddAsync(userId, campaignId, ct);

    public async Task<string?> WhyNotAddAsync(long userId, long campaignId, CancellationToken ct)
    {
        if (session.IsReadOnly) throw new LookOnlyException();
        var info = await access.ForAsync(campaignId, userId, ct);
        if (info is null || !CampaignPermissions.CanWriteMaps(info.Viewer, info.IsArchived)) return NotAllowed;
        // After the role: the count is right only for those who read every row.
        return await maps.HasRoomAsync(campaignId, ct) ? null : MapRepository.TooMany;
    }

    private async Task<string?> SaveAsync(
        long userId, long campaignId, string name, MapPicture picture, MapSource source, CancellationToken ct)
    {
        var image = new MapImageRef(campaignId, Guid.NewGuid());
        string refusal;
        try
        {
            await store.SaveAsync(image, picture, ct);
            var added = await maps.AddAsync(
                userId,
                new NewMap(campaignId, name, image.ImageKey, picture.Full.Length, picture.Width, picture.Height, source),
                ct);
            if (added is not MapRefused refused) return null;
            refusal = refused.Reason ?? NotAllowed;
        }
        catch (MapStoreUnavailableException)
        {
            refusal = StoreDown;
        }
        catch
        {
            await RemoveUnusedAsync(image);
            throw;
        }

        // A lost commit that was tried again is refused by its own first row, which is stored.
        return await RemoveUnusedAsync(image) ? null : refusal;
    }

    /// <summary>
    /// Removes the pictures of a map that was not saved, unless a row names them after all: a lost connection can hide
    /// a commit from the caller. It never throws, so that the first answer reaches the caller.
    /// </summary>
    /// <returns>True when a row names the pictures; false also when that could not be asked.</returns>
    private async Task<bool> RemoveUnusedAsync(MapImageRef image)
    {
        try
        {
            using var _ = session.EnterSystemMode("check of an unsaved map picture");
            if (await maps.ImageKeyInUseAsync(image.ImageKey, CancellationToken.None)) return true;
        }
        catch (Exception e)
        {
            LogKept(log, e.GetType().Name);
            return false;
        }

        await RemovePicturesAsync(image);
        return false;
    }

    private async Task RemovePicturesAsync(MapImageRef image)
    {
        try
        {
            await store.DeleteAsync(image, CancellationToken.None);
        }
        catch (Exception e)
        {
            LogNotRemoved(log, e.GetType().Name);
        }
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "Map pictures were not removed ({Error}); the daily cleanup removes them")]
    private static partial void LogNotRemoved(ILogger logger, string error);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Map pictures were kept: their row could not be looked for ({Error})")]
    private static partial void LogKept(ILogger logger, string error);
}
