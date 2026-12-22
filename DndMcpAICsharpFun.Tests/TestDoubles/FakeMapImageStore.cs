using System.Runtime.CompilerServices;

using DndMcpAICsharpFun.Features.Maps;

namespace DndMcpAICsharpFun.Tests.TestDoubles;

/// <summary>A picture store in memory that records its calls and fails when a test tells it to.</summary>
public sealed class FakeMapImageStore : IMapImageStore
{
    private readonly object _gate = new();
    private readonly List<string> _calls = [];

    public bool IsConfigured { get; set; } = true;

    public Dictionary<MapImageRef, (MapPicture Picture, DateTimeOffset StoredAt)> Stored { get; } = [];

    public IReadOnlyList<string> Calls
    {
        get { lock (_gate) return [.. _calls]; }
    }

    public List<MapImageRef> Saved { get; } = [];

    public List<MapImageRef> Deleted { get; } = [];

    /// <summary>Whether a removal came with a token that can be cancelled.</summary>
    public bool DeleteCouldBeCancelled { get; private set; }

    public Func<Task>? OnSave { get; set; }
    public Func<MapImageRef, Task>? OnDelete { get; set; }

    public bool FailSave { get; set; }
    public bool FailOpen { get; set; }
    public bool FailDelete { get; set; }

    /// <summary>The listing breaks after its first entry.</summary>
    public bool FailList { get; set; }

    public void Put(MapImageRef image, DateTimeOffset storedAt, byte[]? full = null, byte[]? thumb = null) =>
        Stored[image] = (new MapPicture(full ?? [1], thumb ?? [2], 1, 1), storedAt);

    public async Task SaveAsync(MapImageRef image, MapPicture picture, CancellationToken ct)
    {
        Record("save");
        if (FailSave) throw new MapStoreUnavailableException();
        Saved.Add(image);
        Stored[image] = (picture, DateTimeOffset.UtcNow);
        if (OnSave is { } hook) await hook();
    }

    public Task<Stream?> OpenAsync(MapImageRef image, MapImageSize size, CancellationToken ct)
    {
        Record("open");
        if (FailOpen) throw new MapStoreUnavailableException();
        return Task.FromResult<Stream?>(Stored.TryGetValue(image, out var found)
            ? new MemoryStream(size == MapImageSize.Full ? found.Picture.Full : found.Picture.Thumb)
            : null);
    }

    public async Task DeleteAsync(MapImageRef image, CancellationToken ct)
    {
        Record("delete");
        DeleteCouldBeCancelled |= ct.CanBeCanceled;
        if (OnDelete is { } hook) await hook(image);
        ct.ThrowIfCancellationRequested();
        if (FailDelete) throw new MapStoreUnavailableException();
        Deleted.Add(image);
        Stored.Remove(image);
    }

    public async IAsyncEnumerable<StoredMapImage> ListAsync([EnumeratorCancellation] CancellationToken ct)
    {
        Record("list");
        foreach (var (image, value) in Stored.ToList())
        {
            await Task.Yield();
            yield return new StoredMapImage(image, value.StoredAt);
            if (FailList) throw new MapStoreUnavailableException();
        }

        if (FailList) throw new MapStoreUnavailableException();
    }

    private void Record(string call)
    {
        lock (_gate) _calls.Add(call);
    }
}
