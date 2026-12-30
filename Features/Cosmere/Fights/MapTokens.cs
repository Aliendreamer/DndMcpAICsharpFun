using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

namespace DndMcpAICsharpFun.Features.Cosmere.Fights;

/// <summary>One fighter on the table's map, as one reader sees it.</summary>
/// <param name="X">The middle of the token, as a share of the map's width.</param>
/// <param name="Y">Its top, as a share of the height; of one still waiting, the height its rows start at.</param>
/// <param name="Row">The row it waits in, which the page spaces by the token's drawn height; null once it was put somewhere.
/// Heroes' rows count from the bottom.</param>
/// <param name="Picture">The game's own token as a data address; null for one with a name only.</param>
public sealed record MapToken(
    int Fighter, string Name, bool Hero, double X, double Y, string? Picture, bool MayMove, bool Acting, bool Hidden, bool Defeated, int? Row);

/// <param name="Size">A token's width in percent of the map's.</param>
public sealed record TokenBoard(long Fight, bool CanSize, double Size, IReadOnlyList<MapToken> Tokens);

/// <summary>The fighters of a running Cosmere fight as tokens on the table's map. It only reads; what is moved and who may is
/// <see cref="CosmereFightService"/>'s.</summary>
public sealed class MapTokens(CosmereFightService fights, DbSessionContext session, IWebHostEnvironment host)
{
    public const double LeastSize = 2, MostSize = 15;
    private const double FirstSize = 9;

    private readonly Lazy<IReadOnlyDictionary<string, string>> _pictures = new(() => Read(host.ContentRootPath));

    /// <summary>Null when no fight runs, or for who can't see the campaign.</summary>
    public async Task<TokenBoard?> GetAsync(long campaignId, long mapId, long userId, CancellationToken ct)
    {
        if (await fights.GetAsync(campaignId, userId, ct) is not { } page) return null;
        var look = session.IsReadOnly;
        if (page.Fight is { } whole)
        {
            var size = SizeOn(whole.State.Sizes, mapId);
            var unseen = 0;
            return new(whole.Id, !look, size, [.. FightTurns.Seated(whole.State.Fighters).Select(f => Token(
                mapId, size, whole.State.Places, f.Id, f.Name, f.Side == FightSide.Hero, f.Slot, f.Slot is null ? unseen++ : 0, f.HeroId,
                !look, whole.State.Acting == f.Id, f.Hidden, f.Defeated))]);
        }

        if (page.Seen is not { } seen) return null;
        var width = SizeOn(seen.Sizes, mapId);
        return new(seen.Id, false, width, [.. seen.Fighters.Select(f => Token(
            mapId, width, seen.Places, f.Id, f.Name, f.Side == FightSide.Hero, f.Slot, 0, f.HeroId,
            !look && f.Mine is not null, f.Acting, false, f.Defeated))]);
    }

    private static double SizeOn(IReadOnlyList<TokenSize>? sizes, long map) =>
        Math.Clamp(sizes?.FirstOrDefault(s => s.Map == map)?.Size ?? FirstSize, LeastSize, MostSize);

    // Who has not been moved waits at the edge, enemies at the top and heroes at the bottom; a hidden one, which only the
    // DMs get, in a row of its own across the middle.
    private MapToken Token(
        long map, double size, IReadOnlyList<TokenPlace>? places, int fighter, string name, bool hero, int? slot, int unseen,
        long? heroId, bool mayMove, bool acting, bool hidden, bool defeated)
    {
        var step = Math.Max(size / 100 * 1.25, 0.19); // room for the names
        var row = Math.Max(1, (int)(0.95 / step));
        var at = slot ?? unseen;
        var (x, y, waits) = places?.FirstOrDefault(p => p.Map == map && p.Fighter == fighter) is { } put
            ? (put.X, put.Y, (int?)null)
            : (0.1 + at % row * step, slot is null ? 0.42 : hero ? 1 : 0, at / row);
        return new(fighter, name, hero, x, y, PictureOf(name, heroId), mayMove, acting, hidden, defeated, waits);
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
