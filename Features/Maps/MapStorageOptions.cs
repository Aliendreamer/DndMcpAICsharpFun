namespace DndMcpAICsharpFun.Features.Maps;

/// <summary>Where map pictures are kept (section <c>MapStorage</c>). Left empty, maps are not available.</summary>
public sealed class MapStorageOptions
{
    public const string Section = "MapStorage";

    public string ServiceUrl { get; set; } = "";
    public string Bucket { get; set; } = "";
    public string AccessKey { get; set; } = "";
    public string SecretKey { get; set; } = "";
}
