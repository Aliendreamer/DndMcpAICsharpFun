using System.Collections.Concurrent;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

namespace DndMcpAICsharpFun.Features.Cosmere.Fights;

/// <summary>One fighter on the table's map, as one reader sees it.</summary>
/// <param name="X">The middle of the token, as a share of the map's width.</param>
/// <param name="Picture">The game's own token as a data address; null for one with a name only.</param>
public sealed record MapToken(
    int Fighter, string Name, bool Hero, double X, double Y, string? Picture, bool MayMove, bool Acting, bool Hidden, bool Defeated);

/// <param name="Size">A token's width in percent of the map's.</param>
public sealed record TokenBoard(bool IsDm, double Size, IReadOnlyList<MapToken> Tokens);

/// <summary>TRY-OUT, not finished work: the fighters of a running Cosmere fight as tokens on the table's map. Where they stand
/// is in memory only, so a restart puts everyone back to the edge.</summary>
public sealed class MapTokens(CosmereFightService fights, DbSessionContext session, IWebHostEnvironment host, ILiveAnnouncer? live = null)
{
    public const double LeastSize = 2, MostSize = 15;
    private const double FirstSize = 9;

    private readonly ConcurrentDictionary<(long Fight, long Map, int Fighter), (double X, double Y)> _places = new();
    private readonly ConcurrentDictionary<long, double> _sizes = new();
    private readonly Lazy<IReadOnlyDictionary<string, string>> _pictures = new(() => Read(host.ContentRootPath));

    /// <summary>Null when no fight runs, or for who can't see the campaign.</summary>
    public async Task<TokenBoard?> GetAsync(long campaignId, long mapId, long userId, CancellationToken ct)
    {
        if (await fights.GetAsync(campaignId, userId, ct) is not { } page) return null;
        var size = _sizes.GetValueOrDefault(mapId, FirstSize);
        if (page.Fight is { } whole)
        {
            return new(true, size, Placed(whole.Id, mapId, size, [.. whole.State.Fighters.Select(f => new MapToken(
                f.Id, f.Name, f.Side == FightSide.Hero, 0, 0, PictureOf(f.Name, f.HeroId), true, whole.State.Acting == f.Id, f.Hidden, f.Defeated))]));
        }

        return page.Seen is not { } seen ? null : new(false, size, Placed(seen.Id, mapId, size, [.. seen.Fighters.Select(f => new MapToken(
            f.Id, f.Name, f.Side == FightSide.Hero, 0, 0, PictureOf(f.Name, f.HeroId), f.Mine is not null, f.Acting, false, f.Defeated))]));
    }

    /// <summary>False when the caller may not move this one.</summary>
    public async Task<bool> MoveAsync(long campaignId, long mapId, long userId, int fighter, double x, double y, CancellationToken ct)
    {
        if (session.IsReadOnly || !double.IsFinite(x) || !double.IsFinite(y)) return false;
        if (await fights.GetAsync(campaignId, userId, ct) is not { } page) return false;
        var mine = page.Fight?.State.Fighters.Any(f => f.Id == fighter) ?? page.Seen?.Fighters.Any(f => f.Id == fighter && f.Mine is not null);
        if (mine != true) return false;
        _places[((page.Fight?.Id ?? page.Seen!.Id), mapId, fighter)] = (Math.Clamp(x, 0, 1), Math.Clamp(y, 0, 1));
        live?.CampaignChanged(campaignId, CampaignPart.Maps);
        return true;
    }

    public async Task ResizeAsync(long campaignId, long mapId, long userId, double size, CancellationToken ct)
    {
        if (session.IsReadOnly || await fights.GetAsync(campaignId, userId, ct) is not { IsDm: true, Fight: not null }) return;
        _sizes[mapId] = Math.Clamp(size, LeastSize, MostSize);
        live?.CampaignChanged(campaignId, CampaignPart.Maps);
    }

    // Who has not been moved yet waits at the edge: enemies at the top, heroes at the bottom.
    private IReadOnlyList<MapToken> Placed(long fight, long map, double size, List<MapToken> tokens)
    {
        var step = Math.Max(size / 100 * 1.25, 0.19); // room for the names
        var row = Math.Max(1, (int)(0.95 / step));
        return
        [
            .. tokens.GroupBy(t => t.Hero).SelectMany(side => side.Select((token, i) =>
            {
                if (_places.TryGetValue((fight, map, token.Fighter), out var place)) return token with { X = place.X, Y = place.Y };
                var y = 0.03 + i / row * (size / 100 + 0.04);
                return token with { X = 0.1 + i % row * step, Y = Math.Clamp(token.Hero ? 0.87 - y : y, 0, 1) };
            })),
        ];
    }

    private string? PictureOf(string name, long? hero)
    {
        if (hero is not null) return null;
        var slug = Slug(name);
        // "Archer 2" and "Husked One, wounded" have the picture of the plain one: the longest that fits.
        return _pictures.Value.Where(p => slug == p.Key || slug.StartsWith(p.Key + "-", StringComparison.Ordinal))
            .OrderByDescending(p => p.Key.Length).Select(p => p.Value).FirstOrDefault();
    }

    private static string Slug(string name) =>
        string.Join('-', new string([.. name.ToLowerInvariant().Select(c => char.IsLetterOrDigit(c) ? c : ' ')]).Split(' ', StringSplitOptions.RemoveEmptyEntries));

    private static Dictionary<string, string> Read(string root)
    {
        var folder = new[] { "/books/tokens", Path.Combine(root, "books", "tokens") }.FirstOrDefault(Directory.Exists);
        return folder is null
            ? []
            : Directory.EnumerateFiles(folder, "*.png").ToDictionary(
                f => Path.GetFileNameWithoutExtension(f), f => "data:image/png;base64," + Convert.ToBase64String(File.ReadAllBytes(f)));
    }
}
