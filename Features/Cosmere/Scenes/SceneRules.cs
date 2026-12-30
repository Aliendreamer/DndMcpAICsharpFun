using System.Text.Json.Serialization;

using DndMcpAICsharpFun.Features.Cosmere.Heroes;

namespace DndMcpAICsharpFun.Features.Cosmere.Scenes;

/// <summary>What a handbook says about conversations and endeavors: the part <c>scenes</c> of its rules list.</summary>
/// <param name="Resist">What it costs to resist influence, the weakest argument first.</param>
/// <param name="Thresholds">The book's examples, the simplest first.</param>
public sealed record SceneNumbers(IReadOnlyList<ResistCost> Resist, IReadOnlyList<Threshold> Thresholds);

/// <param name="Name">How strong the argument is.</param>
public sealed record ResistCost(string Name, int Focus, Proof Proof);

/// <param name="Successes">Null when the book counts none for it.</param>
public sealed record Threshold(string Name, int? Successes, int Failures, Proof Proof);

[JsonConverter(typeof(JsonStringEnumConverter<SceneKind>))]
public enum SceneKind { Conversation, Endeavor }

/// <summary>Someone the heroes talk to.</summary>
public sealed record Talker(int Id, string Name, int Focus, int MostFocus);

/// <summary>Where a scene stands. A conversation has its people, an endeavor its two counts.</summary>
/// <param name="NextId">The id the next talker gets.</param>
/// <param name="NeedSuccesses">Null when no number of successes ends it.</param>
/// <param name="NeedFailures">Null when no number of failures ends it.</param>
public sealed record SceneState(
    SceneKind Kind, int NextId, IReadOnlyList<Talker> Talkers, int Successes = 0, int Failures = 0, int? NeedSuccesses = null,
    int? NeedFailures = null)
{
    public static SceneState Conversation { get; } = new(SceneKind.Conversation, 1, []);

    public static SceneState Endeavor(int? successes, int? failures) =>
        new(SceneKind.Endeavor, 1, [], NeedSuccesses: successes, NeedFailures: failures);

    [JsonIgnore]
    public bool Won => NeedSuccesses is { } need && Successes >= need;

    [JsonIgnore]
    public bool Lost => NeedFailures is { } need && Failures >= need;
}

public sealed record AddTalker(string Name, int Focus);

public sealed record RemoveTalker(int Id);

/// <summary>An NPC resists influence: it pays the whole price or can't.</summary>
public sealed record Resist(int Id, int Focus);

/// <param name="By">Below zero takes some away.</param>
public sealed record ChangeFocus(int Id, int By);

/// <param name="By">Below zero takes a wrong one back; a spectacular success may count twice.</param>
public sealed record Count(bool Success, int By);

public sealed record SetNeeds(int? Successes, int? Failures);

public readonly union SceneStep(AddTalker, RemoveTalker, Resist, ChangeFocus, Count, SetNeeds);

/// <summary>The steps of a scene. Pure. They count for the DM; what follows is told at the table.</summary>
public static class SceneRules
{
    public const int MostTalkers = 20;
    public const int MostFocus = 99;
    public const int MostNeeded = 99;
    public const int LongestName = 80;

    public static bool IsPossible(SceneState scene) => Fits(scene.NeedSuccesses) && Fits(scene.NeedFailures);

    private static bool Fits(int? needed) => needed is null or >= 1 and <= MostNeeded;

    /// <returns>The scene after the step; the same one when there is nothing to change.</returns>
    public static SceneState Apply(SceneState scene, SceneStep step)
    {
        return step switch
        {
            AddTalker(var name, var focus) => name.Trim() is { Length: > 0 and <= LongestName } trimmed && focus is >= 0 and <= MostFocus
                                              && scene.Talkers.Count < MostTalkers
                ? scene with { NextId = scene.NextId + 1, Talkers = [.. scene.Talkers, new(scene.NextId, trimmed, focus, focus)] }
                : scene,
            RemoveTalker(var id) => scene.Talkers.Any(t => t.Id == id)
                ? scene with { Talkers = [.. scene.Talkers.Where(t => t.Id != id)] }
                : scene,
            Resist(var id, var focus) => Change(id, t => focus > 0 && t.Focus >= focus ? t with { Focus = t.Focus - focus } : t),
            ChangeFocus(var id, var by) => Change(id, t => t with { Focus = Math.Clamp(t.Focus + by, 0, t.MostFocus) }),
            Count(var success, var by) => success
                ? scene with { Successes = Math.Clamp(scene.Successes + by, 0, MostNeeded) }
                : scene with { Failures = Math.Clamp(scene.Failures + by, 0, MostNeeded) },
            SetNeeds(var successes, var failures) => Fits(successes) && Fits(failures)
                ? scene with { NeedSuccesses = successes, NeedFailures = failures }
                : scene,
        };

        SceneState Change(int id, Func<Talker, Talker> change) => scene.Talkers.FirstOrDefault(t => t.Id == id) is { } talker && change(talker) != talker
            ? scene with { Talkers = [.. scene.Talkers.Select(t => t.Id == id ? change(t) : t)] }
            : scene;
    }
}