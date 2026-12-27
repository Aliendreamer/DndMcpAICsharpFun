using System.ComponentModel.DataAnnotations;

namespace DndMcpAICsharpFun.Features.Search;

public sealed class SearXNGOptions
{
    [Required]
    public string Url { get; init; } = "http://searxng.pcc.localhost";
    public int MaxResults { get; init; } = 5;
    public string[] AllowedDomains { get; init; } = [];

    /// <summary>The sites of the Cosmere tab's web search; configured ones replace these.</summary>
    public string[]? CosmereDomains { get; init; }

    public static readonly IReadOnlyList<string> DefaultCosmereDomains =
    [
        "brotherwisegames.com", "coppermind.net", "17thshard.com", "reddit.com", "enworld.org", "roll20.net",
    ];
}