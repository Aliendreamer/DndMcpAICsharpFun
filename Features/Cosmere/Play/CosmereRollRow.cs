namespace DndMcpAICsharpFun.Features.Cosmere.Play;

/// <summary>Who may do what with a test at the table. The page draws by it, the service refuses by it.</summary>
public static class TestRights
{
    /// <param name="own">The caller rolled it.</param>
    public static bool MayKeep(bool isDm, bool own, Edge edge) => edge != Edge.None && (isDm || own && edge == Edge.Advantage);

    public static bool MaySpend(bool isDm, bool own, PlotKind kind) => isDm || own && kind == PlotKind.Opportunity;
}

/// <summary>Another face of a die that can be kept.</summary>
public sealed record FaceChoice(TestDie Die, int Place, string Text);

/// <param name="SpentOn">What it was spent on; null while it is open.</param>
/// <param name="Ways">What this reader can spend it on; empty when it isn't theirs to spend.</param>
public sealed record SideRow(TestDie Die, PlotKind Kind, string? SpentOn, IReadOnlyList<Spending> Ways);

/// <summary>What one test offers to one reader.</summary>
/// <param name="Open">The plot die's face is still to be chosen.</param>
public sealed record CosmereRollRow(bool Open, IReadOnlyList<FaceChoice> Choices, IReadOnlyList<SideRow> Sides)
{
    /// <param name="rules">Null when the handbook can't be read: then nothing can be spent.</param>
    public static CosmereRollRow Of(TestRoll test, PlayRules? rules, bool isDm, bool own)
    {
        var choices = new List<FaceChoice>();
        if (test.Spent is not { Count: > 0 })
        {
            Add(TestDie.D20, test.D20.Edge, test.D20.Faces, test.D20.Kept, face => $"{face}");
            if (test.Plot is { } plot) Add(TestDie.Plot, plot.Edge, plot.Faces, plot.Kept, CosmereDice.Text);
        }

        return new(test.Total is null, choices, [.. test.Total is null ? [] : test.Sides.Select(Side)]);

        void Add<T>(TestDie die, Edge edge, IReadOnlyList<T> faces, int? kept, Func<T, string> text)
        {
            // Two faces that are the same leave nothing to choose.
            if (!TestRights.MayKeep(isDm, own, edge) || faces.Distinct().Count() < 2) return;
            choices.AddRange(faces.Select((face, place) => new FaceChoice(die, place, text(face))).Where(c => c.Place != kept));
        }

        SideRow Side(SideEffect side)
        {
            var ways = (side.Kind == PlotKind.Opportunity ? rules?.Opportunities : rules?.Complications) ?? [];
            if (test.Spent?.FirstOrDefault(s => s.Die == side.Die) is { } spent)
                return new(side.Die, side.Kind, ways.FirstOrDefault(w => w.Id == spent.Id)?.Name ?? spent.Id, []);
            return new(side.Die, side.Kind, null, TestRights.MaySpend(isDm, own, side.Kind) ? ways : []);
        }
    }
}