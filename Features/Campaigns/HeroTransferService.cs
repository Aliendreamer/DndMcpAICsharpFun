using System.Text;

using DndMcpAICsharpFun.Domain;

namespace DndMcpAICsharpFun.Features.Campaigns;

public sealed record HeroExport(string FileName, string Json);

public sealed record HeroImportResult(long? HeroId, string? Error);

/// <summary>Exports a hero the caller owns to a file, and imports a file as the caller's practice hero.
/// Nothing in a file picks the owner, an id or a campaign. Never logs file contents or sheets.</summary>
public sealed class HeroTransferService(HeroRepository heroes)
{
    public const string ImportedLabel = "Imported";
    public const string FileSuffix = ".hero.json";
    public const string FallbackFileStem = "hero";

    public async Task<HeroExport?> ExportAsync(long userId, long heroId)
    {
        if (!heroes.IsSessionUser(userId)) return null;
        var found = await heroes.GetForUserAsync(heroId, userId);
        if (found is not { } f || f.Hero.LatestSnapshot is not { } snapshot) return null;
        return new HeroExport(Slug(f.Hero.Name) + FileSuffix, HeroJson.Write(f.Hero.Name, f.Edition, snapshot.Sheet, f.Hero.State));
    }

    public async Task<HeroImportResult> ImportAsync(long userId, string json)
    {
        var read = HeroJson.Read(json);
        if (read.Error is not null) return new HeroImportResult(null, read.Error);
        var id = await heroes.CreatePracticeAsync(userId, read.Name!, read.Edition, read.Sheet!, ImportedLabel, state: read.State);
        return new HeroImportResult(id, null);
    }

    private static string Slug(string name)
    {
        var sb = new StringBuilder();
        foreach (var ch in name.Trim().ToLowerInvariant())
        {
            if (char.IsAsciiLetterOrDigit(ch)) sb.Append(ch);
            else if (sb.Length > 0 && sb[^1] != '-') sb.Append('-');
        }
        var slug = sb.ToString().Trim('-');
        return slug.Length == 0 ? FallbackFileStem : slug;
    }
}
