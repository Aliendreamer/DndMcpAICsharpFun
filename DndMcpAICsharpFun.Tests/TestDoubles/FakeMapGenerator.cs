using DndMcpAICsharpFun.Features.Maps.Generation;

namespace DndMcpAICsharpFun.Tests.TestDoubles;

/// <summary>An image model that draws nothing by itself: each drawing ends when the test ends it.</summary>
public sealed class FakeMapGenerator : IMapGenerator
{
    public bool Configured { get; set; }

    public List<Drawing> Drawings { get; } = [];

    public Task<MapDrawing> DrawAsync(long userId, long campaignId, MapRequest request, CancellationToken ct)
    {
        var drawing = new Drawing(request, ct, new TaskCompletionSource<MapDrawing>());
        Drawings.Add(drawing);
        return drawing.Result.Task;
    }

    public sealed record Drawing(MapRequest Request, CancellationToken Token, TaskCompletionSource<MapDrawing> Result);
}
