namespace DndMcpAICsharpFun.Features.Maps;

public enum MapImageSize
{
    Full,
    Thumb,
}

/// <summary>The two stored pictures of one map, under its owner's id.</summary>
public readonly record struct MapImageRef(long UserId, Guid ImageKey);

public sealed record StoredMapImage(MapImageRef Ref, DateTimeOffset StoredAt);

/// <summary>The picture store is not set up, cannot be reached or refused the request.</summary>
public sealed class MapStoreUnavailableException : Exception;

/// <summary>Keeps map pictures. Every call but <see cref="IsConfigured"/> can throw <see cref="MapStoreUnavailableException"/>.</summary>
public interface IMapImageStore
{
    bool IsConfigured { get; }

    Task SaveAsync(MapImageRef image, MapPicture picture, CancellationToken ct);

    /// <summary>Null when the picture is not there.</summary>
    Task<Stream?> OpenAsync(MapImageRef image, MapImageSize size, CancellationToken ct);

    /// <summary>Removes both sizes; a picture that is not there is fine.</summary>
    Task DeleteAsync(MapImageRef image, CancellationToken ct);

    /// <summary>One entry for each map with a stored picture; objects with other names are skipped.</summary>
    IAsyncEnumerable<StoredMapImage> ListAsync(CancellationToken ct);
}
