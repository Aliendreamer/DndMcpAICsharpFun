namespace DndMcpAICsharpFun.Features.Maps.Generation;

public sealed class MapGenerationOptions
{
    public const string Section = "MapGeneration";

    public const int MaxTimeoutSeconds = 180;

    /// <summary>The ComfyUI server, e.g. <c>http://comfyui:8188</c>. Empty: the page offers no drawing.</summary>
    public string BaseUrl { get; set; } = "";

    /// <summary>The limit of a whole drawing; the chat waits that long at most.</summary>
    public int TimeoutSeconds { get; set; } = MaxTimeoutSeconds;

    public TimeSpan Limit =>
        TimeSpan.FromSeconds(TimeoutSeconds is > 0 and <= MaxTimeoutSeconds ? TimeoutSeconds : MaxTimeoutSeconds);

    /// <summary>The server's address with a trailing slash, or null when none that can be used is set.</summary>
    public Uri? Server =>
        Uri.TryCreate(BaseUrl?.Trim().TrimEnd('/') + "/", UriKind.Absolute, out var uri)
        && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps)
            ? uri
            : null;
}
