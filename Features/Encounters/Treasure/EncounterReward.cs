using System.Text.Json.Serialization;

using DndMcpAICsharpFun.Domain;

namespace DndMcpAICsharpFun.Features.Encounters.Treasure;

/// <summary>What an encounter gives: nothing, what each monster carries, or a hoard.</summary>
public enum RewardKind { None, Individual, Hoard }

/// <summary>Gemstones or art objects of one name, each worth <paramref name="Worth"/> gold pieces.</summary>
public sealed record RewardValuable(string Name, int Worth, int Count);

/// <param name="Known">It can be given as it is (<see cref="TreasureRules.Item"/>); otherwise it is open ("+1 Weapon") or
/// a name neither our books nor the treasure tables have.</param>
public sealed record RewardItem(string Name, bool Known);

/// <summary>An encounter's reward.</summary>
/// <param name="ForMonsters">The monsters and edition it was rolled for (<see cref="TreasureRules.Key"/>).</param>
/// <param name="Edited">The DM changed it, so it is not rolled again by itself.</param>
public sealed record EncounterReward(
    RewardKind Kind,
    Coins Coins,
    IReadOnlyList<RewardValuable> Valuables,
    IReadOnlyList<RewardItem> Items,
    string? ForMonsters,
    bool Edited = false)
{
    public static EncounterReward Empty { get; } = new(RewardKind.None, new Coins(), [], [], null);

    /// <summary>Stands for a stored reward that can't be read. It is not "No reward" and nobody can give it.</summary>
    public static EncounterReward Unreadable { get; } = Empty with { IsUnreadable = true };

    [JsonIgnore] public bool IsUnreadable { get; private init; }

    [JsonIgnore] public bool IsEmpty => !IsUnreadable && Coins == new Coins() && Valuables.Count == 0 && Items.Count == 0;
}

/// <summary>A rolled reward, or what the books lack to roll it.</summary>
public sealed record RewardRoll(EncounterReward? Reward, string? Missing);

/// <summary>How the database's reward functions answer.</summary>
public enum RewardAnswer { Done, NotAllowed, Given, InFight, NotFought }