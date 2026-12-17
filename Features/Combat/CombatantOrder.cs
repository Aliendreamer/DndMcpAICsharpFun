using DndMcpAICsharpFun.Features.Combat.Live;

namespace DndMcpAICsharpFun.Features.Combat;

/// <summary>
/// Deterministic initiative ordering shared by the repository (turn advancement) and the UI, so the
/// displayed order and the turn marker never disagree. Order: highest <see cref="Combatant.InitiativeRoll"/>
/// first (an unset roll sorts last), then highest <see cref="Combatant.InitiativeModifier"/>, then
/// players before monsters, then lowest <see cref="Combatant.AddedOrder"/> (stable insertion).
/// </summary>
public static class CombatantOrder
{
    public static IReadOnlyList<Combatant> Sort(IEnumerable<Combatant> combatants) =>
        SortBy(combatants, c => new Key(c.InitiativeRoll, c.InitiativeModifier, c.IsPlayer, c.AddedOrder, c.Id));

    /// <summary>The same order for the live fight's fighters.</summary>
    public static IReadOnlyList<Fighter> Sort(IEnumerable<Fighter> fighters) =>
        SortBy(fighters, f => new Key(f.InitiativeRoll, f.InitiativeModifier, f.IsPlayer, f.AddedOrder, f.Id));

    // The one comparison both kinds share.
    private readonly record struct Key(int? Roll, int Modifier, bool IsPlayer, int AddedOrder, long Id);

    private static IReadOnlyList<T> SortBy<T>(IEnumerable<T> items, Func<T, Key> key) =>
        items
            .OrderByDescending(x => key(x).Roll.HasValue)
            .ThenByDescending(x => key(x).Roll ?? 0)
            .ThenByDescending(x => key(x).Modifier)
            .ThenByDescending(x => key(x).IsPlayer)
            .ThenBy(x => key(x).AddedOrder)
            .ThenBy(x => key(x).Id)
            .ToList();

    /// <summary>
    /// True when the sort cannot distinguish <paramref name="a"/> and <paramref name="b"/> by anything
    /// above <see cref="Combatant.AddedOrder"/> — equal initiative roll (both unset counts as equal),
    /// modifier, and side. This is exactly the condition under which swapping their AddedOrder reorders
    /// them, so it gates both the manual-reorder swap and the UI's ▲/▼ enable state.
    /// </summary>
    public static bool AreTied(Combatant a, Combatant b) =>
        Tied(new Key(a.InitiativeRoll, a.InitiativeModifier, a.IsPlayer, a.AddedOrder, a.Id),
            new Key(b.InitiativeRoll, b.InitiativeModifier, b.IsPlayer, b.AddedOrder, b.Id));

    /// <summary>The same tie rule for the live fight's fighters.</summary>
    public static bool AreTied(Fighter a, Fighter b) =>
        Tied(new Key(a.InitiativeRoll, a.InitiativeModifier, a.IsPlayer, a.AddedOrder, a.Id),
            new Key(b.InitiativeRoll, b.InitiativeModifier, b.IsPlayer, b.AddedOrder, b.Id));

    private static bool Tied(Key a, Key b) =>
        a.Roll == b.Roll && a.Modifier == b.Modifier && a.IsPlayer == b.IsPlayer;
}