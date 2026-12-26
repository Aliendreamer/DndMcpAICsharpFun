namespace DndMcpAICsharpFun.Features.Combat.Live;

/// <summary>
/// What a change of the running fight adds to its rounds, as a pure function of the fight before and after it. Only a
/// hit or a heal gives <see cref="FightLineKind.Hurt"/> or <see cref="FightLineKind.Healed"/>; a new maximum, a
/// correction of death saves or a new name gives nothing, and an undo takes lines away (<c>FightRules</c>).
/// </summary>
public static class FightLines
{
    /// <summary>How many lines a fight keeps; one more then says that the rest is not kept.</summary>
    public const int MaxLines = 500;

    public const string RestNotKept = "The rest of the fight is not kept.";

    /// <summary>The lines of one change, not yet numbered. No command: fighters added, or changed outside the fight.</summary>
    public static IReadOnlyList<FightLine> Of(FightState before, FightCommand? command, FightState after)
    {
        if (command is UndoHp) return [];

        var lines = new List<FightLine>();
        var turnBefore = Turn(before);
        // First who left, so that what the turn passing on brings, maybe a new round, comes after it.
        foreach (var gone in before.Fighters.Where(f => after.Fighters.All(a => a.Id != f.Id)))
            lines.Add(new FightLine(0, before.Round, FightLineKind.Leaves, turnBefore, Name(gone)));

        foreach (var was in before.Fighters)
        {
            if (after.Fighters.FirstOrDefault(f => f.Id == was.Id) is not { } now) continue;

            // What runs out with a new round belongs to that round and to whoever starts it.
            var newRound = after.Round != before.Round;
            var round = newRound ? after.Round : before.Round;
            var turn = newRound ? Turn(after) : turnBefore;
            void Add(FightLineKind kind, int? amount = null, Condition? condition = null) =>
                lines.Add(new FightLine(0, round, kind, turn, Name(was), amount, condition));

            if (command is AdjustHp hit && hit.FighterId == was.Id)
            {
                // The amount as the DM typed it; a negative one is as large as an int can show.
                var amount = (int)Math.Min(Math.Abs((long)hit.Delta), int.MaxValue);
                Add(hit.Delta < 0 ? FightLineKind.Hurt : FightLineKind.Healed, amount);
                if (was.CurrentHp > 0 && now.CurrentHp == 0) Add(FightLineKind.Down);
            }
            if (command is CountDeathSave save && save.FighterId == was.Id)
                Add(save.Face == 20 || (save.Face != 1 && save.Total >= 10)
                    ? FightLineKind.SaveMade
                    : FightLineKind.SaveFailed);
            if (command is AdjustHp or CountDeathSave && Reached(was.DeathSuccesses, now.DeathSuccesses))
                Add(FightLineKind.Stable);
            // A failure the DM adds is a thing that happens; corrected counts (SetDeathSaves) are not.
            if (command is AdjustHp or CountDeathSave or AddDeathFailure && Reached(was.DeathFailures, now.DeathFailures))
                Add(FightLineKind.Dies);

            foreach (var condition in Set(now).Except(Set(was)).Order())
                Add(FightLineKind.Gains, condition: condition);
            foreach (var condition in Set(was).Except(Set(now)).Order())
                Add(FightLineKind.Loses, condition: condition);
        }

        var known = before.Fighters.Select(f => f.Id).ToHashSet();
        foreach (var added in after.Fighters.Where(f => !known.Contains(f.Id)))
            lines.Add(new FightLine(0, before.Round, FightLineKind.Joins, turnBefore, Name(added)));
        return lines;

        static bool Reached(int was, int now) => was < FightRules.DeathSaveLimit && now >= FightRules.DeathSaveLimit;

        static IEnumerable<Condition> Set(Fighter f) => f.Conditions.Select(t => t.Condition);
    }

    /// <summary>
    /// The lines to add to those already kept, numbered after them. Null when there is nothing to add: once the list
    /// said that the rest is not kept, nothing follows, also after an undo made room.
    /// </summary>
    public static IReadOnlyList<FightLine>? Number(IReadOnlyList<FightLine>? kept, IReadOnlyList<FightLine> made)
    {
        kept ??= [];
        if (made.Count == 0 || kept.Any(IsRestNotKept)) return null;

        var next = kept.Count == 0 ? 1 : kept.Max(l => l.Seq) + 1;
        var room = Math.Max(0, MaxLines - kept.Count);
        var added = made.Take(room).Select((line, i) => line with { Seq = next + i }).ToList();
        if (made.Count > room)
            added.Add(new FightLine(
                next + added.Count, made[room].Round, FightLineKind.Text, null, null, Text: RestNotKept));
        return added;
    }

    public static bool IsRestNotKept(FightLine line) => line is { Kind: FightLineKind.Text, Who: null, Text: RestNotKept };

    private static FightLineName Name(Fighter f) => new(f.Id, f.Name, f.PlayerName, f.Hidden, f.IsPlayer);

    private static FightLineName? Turn(FightState state) =>
        FightRules.CurrentId(state) is { } id && state.Fighters.FirstOrDefault(f => f.Id == id) is { } f ? Name(f) : null;
}
