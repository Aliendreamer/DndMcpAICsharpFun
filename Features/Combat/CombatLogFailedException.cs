namespace DndMcpAICsharpFun.Features.Combat;

/// <summary>
/// The fight was ended and the heroes' HP saved, but its log entry could not be written. Carries the names of the heroes
/// whose HP was not saved, so a caller that finishes the end anyway can still report them.
/// </summary>
public sealed class CombatLogFailedException(IReadOnlyList<string> notSaved, Exception inner)
    : Exception("The combat ended but its log entry could not be written", inner)
{
    public IReadOnlyList<string> NotSaved { get; } = notSaved;
}