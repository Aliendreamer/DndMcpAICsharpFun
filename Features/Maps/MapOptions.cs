namespace DndMcpAICsharpFun.Features.Maps;

/// <summary>
/// Everything maps need from appsettings: where their pictures are kept (empty: maps are not available) and the image
/// server that draws them (empty: the page offers uploading only).
/// </summary>
public sealed class MapOptions
{
    public const string Section = "MapGeneration";

    public const int MaxTimeoutSeconds = 180;

    /// <summary>The S3-compatible picture store, e.g. <c>http://seaweedfs:8333</c>.</summary>
    public string ServiceUrl { get; set; } = "";
    public string Bucket { get; set; } = "";
    public string AccessKey { get; set; } = "";
    public string SecretKey { get; set; } = "";

    /// <summary>The ComfyUI server, e.g. <c>http://comfyui:8188</c>.</summary>
    public string BaseUrl { get; set; } = "";

    /// <summary>The limit of a whole drawing; the chat waits that long at most.</summary>
    public int TimeoutSeconds { get; set; } = MaxTimeoutSeconds;

    public TimeSpan Limit =>
        TimeSpan.FromSeconds(TimeoutSeconds is > 0 and <= MaxTimeoutSeconds ? TimeoutSeconds : MaxTimeoutSeconds);

    /// <summary>The image server's address with a trailing slash, or null when none that can be used is set.</summary>
    public Uri? ImageServer =>
        Uri.TryCreate(BaseUrl?.Trim().TrimEnd('/') + "/", UriKind.Absolute, out var uri)
        && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps)
            ? uri
            : null;
}
