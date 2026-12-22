namespace DndMcpAICsharpFun.Features.LevelUp.Choices;

/// <summary>One kind of pick a level can ask for: whether this level asks, what an answer may not be, and what it does
/// to the hero.</summary>
internal interface ILevelChoice
{
    /// <summary>Stored in saved heroes: never change it.</summary>
    string Key { get; }

    Task<ChoiceOffer> OfferAsync(LevelChoiceContext ctx, CancellationToken ct);

    /// <summary>Why a new answer is refused, or null. A replay never asks: it keeps what was saved.</summary>
    string? Refuse(StepChoice choice, string answer);

    Task ApplyAsync(ApplyContext ctx, StepChoice choice, string answer, CancellationToken ct);
}

/// <param name="Informational">A note that only explains a count; replay does not repeat it as a warning.</param>
internal sealed record ChoiceNote(string Text, bool Informational);

/// <param name="Choice">Null when this level does not ask.</param>
internal sealed record ChoiceOffer(StepChoice? Choice, IReadOnlyList<ChoiceNote> Notes)
{
    public static readonly ChoiceOffer None = new(null, []);
}

/// <summary>What every list of picks refuses.</summary>
internal static class PickRules
{
    /// <summary>A wrong number of picks, a pick the hero already has, or the same pick twice.</summary>
    /// <param name="alwaysCounted">Also count the picks of a choice that has no list on file.</param>
    public static string? Refuse(
        StepChoice choice, string answer, Func<string, string> alreadyHad, bool alwaysCounted = false)
    {
        var picks = SheetEdits.Split(answer).ToList();
        // With no list on file the pick is typed, and nothing says how many names it takes.
        if ((alwaysCounted || choice.Options.Count > 0) && picks.Count != choice.Count)
            return $"{choice.Label} needs {choice.Count} pick(s), got {picks.Count}.";

        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var pick in picks)
        {
            if (choice.Taken?.Contains(pick, StringComparer.OrdinalIgnoreCase) == true) return alreadyHad(pick);
            if (!seen.Add(pick)) return $"{pick} is picked twice; pick another.";
        }
        return null;
    }
}
