using System.Text.Json.Serialization;

namespace DndMcpAICsharpFun.Domain.Entities;

public enum FeatureUseKind { Counter, Change, ShortRestDie, ShortRestExhaustion, Unknown }

/// <summary>Sum of the parts that are set, at least <paramref name="Least"/>. <paramref name="Column"/> is a column of
/// the class's level table; <paramref name="ByLevel"/> is level reached to number.</summary>
public sealed record UseCount(
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] int Number = 0,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Ability = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] int Proficiency = 0,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] int PerLevel = 0,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] IReadOnlyDictionary<int, int>? ByLevel = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Column = null,
    int Least = 1);

/// <summary>What a rest gives back: all, or a number.</summary>
public sealed record UsesBack(
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] bool All = false,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] int Number = 0);

/// <summary>How often one limited feature can be used, as a book file's <c>featureUses</c> says it. Keys are stored in
/// heroes' states: never change one.</summary>
/// <param name="Changes">Kind Change: the key it changes.</param>
/// <param name="Pool">Counters of one pool are one counter, the highest maximum counts.</param>
/// <param name="RecoversSlotsUpTo">May be used at the end of a short rest to regain slots up to this level, half the class
/// level rounded up.</param>
/// <param name="RecoversHalfLevelOf">Same moment: gives back half the class level rounded down to this key.</param>
/// <param name="WaitDice">"2d4": after a special use it waits that many long rests.</param>
/// <param name="WaitDays">After a special use it waits that many days.</param>
/// <param name="Die">Kind ShortRestDie: level reached to die size.</param>
/// <param name="Repeats">A feat that can be taken more than once: each taking has its own counter.</param>
/// <param name="NotFor">A species: the variants, also of other books, that replace this trait. A feat: the species with a
/// trait of the same name.</param>
public sealed record CanonicalFeatureUse(
    string Key,
    string EntityId,
    string Feature,
    int Level,
    FeatureUseKind Kind,
    IReadOnlyList<string> Sentences,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] UseCount? Count = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] UsesBack? ShortRest = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] UsesBack? LongRest = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Changes = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Pool = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] int? RecoversSlotsUpTo = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? RecoversHalfLevelOf = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? WaitDice = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] int? WaitDays = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] IReadOnlyDictionary<int, int>? Die = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] bool Repeats = false,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] IReadOnlyList<string>? NotFor = null);
