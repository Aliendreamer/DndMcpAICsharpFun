using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.Features.Maps;
using DndMcpAICsharpFun.Features.Maps.Generation;

namespace DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;

public enum MapDrawState { Idle, Drawing, Drawn }

/// <summary>
/// The map library's drawing: the prompt's fields, the picture that is not kept yet and the words around them. Used only
/// on the renderer's thread.
/// </summary>
public sealed class MapDrawModel
{
    public const string CostText =
        "Making a map unloads the chat model: chat answers wait about a minute until it is done.";
    public const string DrawingText = "Making the map… Chat answers wait until it is done.";
    public const string DescriptionLabel = "Describe a map";
    public const string KindLabel = "Type";
    public const string PlaceLabel = "Place";
    public const string LightLabel = "Light";
    public const string ShapeLabel = "Shape";
    public const string NameLabel = "Name";
    public const string PictureName = "The new map";
    public const string CreateText = "Create";
    public const string StopText = "Stop";
    public const string KeepText = "Keep";
    public const string TryAgainText = "Try again";
    public const string DiscardText = "Discard";

    private CancellationTokenSource? _drawing;
    private MapRequest? _drawnFrom;
    private MapPicture? _picture;

    public string Description { get; set; } = "";
    public MapKind Kind { get; set; } = MapKind.Dungeon;
    public MapPlace Place { get; set; } = MapPlace.Underground;
    public MapLight Light { get; set; } = MapLight.Torchlight;
    public MapShape Shape { get; set; } = MapShape.Square;

    /// <summary>The name the picture gets on Keep.</summary>
    public string Name { get; set; } = "";

    /// <summary>The picture as an address a browser can show, made once for each picture.</summary>
    public string? PictureUrl { get; private set; }

    /// <summary>Drawing and keeping lock separately, and neither locks the page's other buttons.</summary>
    public UiAction Drawing { get; } = new();
    public UiAction Keeping { get; } = new();

    public MapDrawState State =>
        _drawing is not null ? MapDrawState.Drawing : _picture is not null ? MapDrawState.Drawn : MapDrawState.Idle;

    /// <summary>Stop was pressed and the drawing has not ended yet.</summary>
    public bool Stopping => _drawing?.IsCancellationRequested == true;

    public Task<string?> CreateAsync(Func<MapRequest, CancellationToken, Task<MapDrawing>> draw)
    {
        Name = Kind.Label();
        return DrawAsync(new MapRequest(Description, Kind, Place, Light, Shape), draw);
    }

    /// <summary>Another picture from the choices this one was made with; the typed name stays.</summary>
    public Task<string?> TryAgainAsync(Func<MapRequest, CancellationToken, Task<MapDrawing>> draw) =>
        _drawnFrom is { } request ? DrawAsync(request, draw) : Task.FromResult<string?>(null);

    public async Task<string?> KeepAsync(Func<string, MapPicture, Task<string?>> keep, Func<Task> reload)
    {
        if (_picture is not { } picture) return null;
        if (await keep(Name, picture) is { } refusal) return refusal;
        if (ReferenceEquals(_picture, picture)) Discard();
        await reload();
        return null;
    }

    public void Stop() => _drawing?.Cancel();

    public void Discard()
    {
        _picture = null;
        _drawnFrom = null;
        PictureUrl = null;
    }

    /// <summary>The page is left or may no longer write: cancels, and whatever still arrives is dropped.</summary>
    public void Forget()
    {
        var drawing = _drawing;
        _drawing = null;
        Discard();
        drawing?.Cancel();
    }

    /// <summary>Null when there is a picture or the drawing was cancelled, else why there is none.</summary>
    private async Task<string?> DrawAsync(MapRequest request, Func<MapRequest, CancellationToken, Task<MapDrawing>> draw)
    {
        using var drawing = new CancellationTokenSource();
        _drawing = drawing;
        Discard();
        try
        {
            var result = await draw(request, drawing.Token);
            if (drawing.IsCancellationRequested) return null;
            return result switch
            {
                MapPicture picture => Show(picture, request),
                MapNotDrawn notDrawn => notDrawn.Reason,
            };
        }
        catch (OperationCanceledException) when (drawing.IsCancellationRequested)
        {
            return null;
        }
        finally
        {
            if (ReferenceEquals(_drawing, drawing)) _drawing = null;
        }
    }

    private string? Show(MapPicture picture, MapRequest request)
    {
        _picture = picture;
        _drawnFrom = request;
        PictureUrl = "data:image/webp;base64," + Convert.ToBase64String(picture.Full);
        return null;
    }
}
