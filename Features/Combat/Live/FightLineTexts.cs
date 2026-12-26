using DndMcpAICsharpFun.Features.Campaigns;

namespace DndMcpAICsharpFun.Features.Combat.Live;

/// <summary>
/// The only place that turns a fight's lines into words. <see cref="ForPlayers"/> makes what every member of the
/// campaign may read after the fight: a new kind of line or a new value on one is secret until it is worded here.
/// </summary>
public static class FightLineTexts
{
    /// <summary>
    /// Without a line kept for the DM, or about or by a fighter who was hidden then or is hidden at the end; with the
    /// names players see at the end; without a number on a monster; the turn of a hidden fighter is not named. A round
    /// with nothing left is not listed. <paramref name="combatants"/> are the rows at the end: a fighter without one
    /// (removed, or from a story) is judged by the last line that names it.
    /// </summary>
    public static IReadOnlyList<CombatRoundLog> ForPlayers(
        IReadOnlyList<FightLine> lines, IReadOnlyList<Combatant> combatants)
    {
        var ordered = lines.OrderBy(l => l.Seq).ToList();

        var atEnd = new Dictionary<(long?, string?), (string Shown, bool Hidden)>();
        foreach (var name in ordered.SelectMany(l => new[] { l.Turn, l.Who, l.By }).OfType<FightLineName>())
            atEnd[Key(name)] = (name.PlayerName ?? name.Name, name.Hidden);
        foreach (var row in combatants)
            atEnd[(row.Id, null)] = (string.IsNullOrWhiteSpace(row.PlayerName) ? row.Name : row.PlayerName, row.Hidden);

        // Past the limit, a fighter with no row may have been hidden after the last line that names it. A story's
        // fighters have no id and no limit line.
        var cut = ordered.Any(FightLines.IsRestNotKept);
        var rows = combatants.Select(c => c.Id).ToHashSet();
        bool Secret(FightLineName? name) => name is not null
            && (name.Hidden || atEnd[Key(name)].Hidden || (cut && name.Id is { } id && !rows.Contains(id)));
        string Shown(FightLineName name) => atEnd[Key(name)].Shown;

        var rounds = new List<(int Round, List<string> Lines)>();
        var rest = false;
        foreach (var line in ordered)
        {
            // Said under the last round that is shown: a round of its own would tell that something happened in it.
            if (FightLines.IsRestNotKept(line)) { rest = true; continue; }
            if (line.DmOnly || Secret(line.Who) || Secret(line.By)) continue;

            Add(rounds, line.Round, Words(
                line, Secret(line.Turn) ? null : line.Turn, Shown, line.Who?.IsPlayer == true ? line.Amount : null));
        }
        if (rest && rounds.Count > 0) rounds.MaxBy(r => r.Round).Lines.Add(FightLines.RestNotKept);
        return Done(rounds);

        // A story's fighters have no id: then the name is who it is.
        static (long?, string?) Key(FightLineName name) => name.Id is { } id ? (id, null) : (null, name.Name);
    }

    /// <summary>Every line with its number, by the fighters' own names; for the Owner, Co-DMs and admins only.</summary>
    public static IReadOnlyList<CombatRoundLog> ForDm(IReadOnlyList<FightLine> lines)
    {
        var rounds = new List<(int Round, List<string> Lines)>();
        foreach (var line in lines.OrderBy(l => l.Seq))
            Add(rounds, line.Round, Words(line, line.Turn, n => n.Name, line.Amount));
        return Done(rounds);
    }

    private static void Add(List<(int Round, List<string> Lines)> rounds, int round, string text)
    {
        var at = rounds.FindIndex(r => r.Round == round);
        if (at < 0)
        {
            rounds.Add((round, []));
            at = rounds.Count - 1;
        }

        rounds[at].Lines.Add(text);
    }

    /// <summary>One group per round, in the rounds' order: a page may key them by it.</summary>
    private static IReadOnlyList<CombatRoundLog> Done(List<(int Round, List<string> Lines)> rounds) =>
        [.. rounds.OrderBy(r => r.Round).Select(r => new CombatRoundLog(r.Round, r.Lines))];

    private static string Words(FightLine line, FightLineName? turn, Func<FightLineName, string> name, int? amount)
    {
        var who = line.Who is { } w ? name(w) : "";
        var by = line.By is { } b ? name(b) : null;
        var text = line.Kind switch
        {
            FightLineKind.Hurt => by is null
                ? $"{who} is hit{(amount is null ? "" : $" for {amount}")}"
                : $"{by} hits {who}{(amount is null ? "" : $" for {amount}")}",
            FightLineKind.Healed => by is null
                ? $"{who} is healed{(amount is null ? "" : $" {amount}")}"
                : $"{by} heals {who}{(amount is null ? "" : $" {amount}")}",
            FightLineKind.Down => $"{who} goes down",
            FightLineKind.Dies => $"{who} dies",
            FightLineKind.Stable => $"{who} is stable",
            FightLineKind.SaveMade => $"{who} makes a death save",
            FightLineKind.SaveFailed => $"{who} fails a death save",
            FightLineKind.Gains => $"{who} is now {line.Condition.ToString()!.ToLowerInvariant()}",
            FightLineKind.Loses => $"{who} is no longer {line.Condition.ToString()!.ToLowerInvariant()}",
            FightLineKind.Joins => $"{who} joins the fight",
            FightLineKind.Leaves => $"{who} leaves the fight",
            FightLineKind.Missed => by is null ? $"{who} is missed" : $"{by} misses {who}",
            FightLineKind.Text => line.Text ?? "",
            _ => "",
        };
        // Coming, going and a story's own words happen on nobody's turn.
        return turn is null || line.Kind is FightLineKind.Joins or FightLineKind.Leaves or FightLineKind.Text
            ? text
            : $"{name(turn)}'s turn: {text}";
    }
}
