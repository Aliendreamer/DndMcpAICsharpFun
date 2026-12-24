using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.CharacterAdvice;

namespace DndMcpAICsharpFun.Features.LevelUp;

/// <summary>One decision a level asks for. <c>Key</c> is the <see cref="LevelStep.Choices"/> key; the answer is the
/// chosen names joined by commas. FreeText means the UI also takes a typed pick.</summary>
/// <param name="Taken">Names the hero already has: the engine refuses them, and those among the options are shown
/// disabled.</param>
/// <param name="Boons">Which options are Epic Boons (their increase can pass 20); null where there are none.</param>
public sealed record StepChoice(
    string Key, OpenChoiceKind Kind, string Label, int Count, IReadOnlyList<CitedOption> Options, bool FreeText,
    IReadOnlyList<string>? Taken = null, IReadOnlyList<string>? Boons = null);

/// <summary>What the next level of a class gives and asks for.</summary>
public sealed record StepPlan(
    int Level, string Class, int ClassLevel, int HpGain,
    IReadOnlyList<FeatureGain> Features, IReadOnlyList<StepChoice> Choices, IReadOnlyList<string> Notes, int HitDie = 0);

/// <summary>A recorded answer the replay could not apply.</summary>
public sealed record DroppedChoice(int Level, string Key, string Value, string Reason);

/// <summary>A due choice a recorded step has no answer for.</summary>
public sealed record PendingChoice(int Level, string Key);

/// <summary>The sheet rebuilt from its level history, plus what could not be applied.</summary>
public sealed record ReplayResult(
    CharacterSheet Sheet, IReadOnlyList<DroppedChoice> Dropped,
    IReadOnlyList<PendingChoice> Pending, IReadOnlyList<string> Warnings)
{
    /// <summary>Classes of recorded steps that are not on file: their levels are missing from the sheet, so it must
    /// not be saved.</summary>
    public IReadOnlyList<string> MissingClasses { get; init; } = [];
}

/// <summary>A save was refused because a class in the hero's history is not on file.</summary>
public sealed class ClassNotOnFileException(string className)
    : ArgumentException($"{className} isn't in the books on file right now, so nothing was saved. Try again later.");

/// <summary>A class the hero could take a level in, and why not when it is closed ("needs Charisma 13").</summary>
public sealed record ClassOption(string Class, bool Allowed, string Reason);
