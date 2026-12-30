using System.Text.Json.Serialization;

using DndMcpAICsharpFun.Features.Dice;

namespace DndMcpAICsharpFun.Features.Cosmere.Play;

/// <summary>What stands on a die: with either it is rolled twice, and who chooses the face differs.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<Edge>))]
public enum Edge { None, Advantage, Disadvantage }

[JsonConverter(typeof(JsonStringEnumConverter<TestDie>))]
public enum TestDie { D20, Plot }

/// <param name="Stakes">The plot die is rolled too.</param>
/// <param name="MoreOpportunity">By how much a talent widens the range of an Opportunity for this test.</param>
/// <param name="MoreComplication">The same for a Complication.</param>
public sealed record TestPool(
    int Modifier, int Bonus = 0, int Penalty = 0, bool Stakes = false, Edge D20 = Edge.None, Edge Plot = Edge.None,
    int MoreOpportunity = 0, int MoreComplication = 0);

/// <param name="Kept">The place of the face that counts.</param>
public sealed record D20Roll(IReadOnlyList<int> Faces, Edge Edge, int Kept)
{
    [JsonIgnore]
    public int Face => Faces[Kept];
}

/// <param name="Kept">The place of the face that counts; null while someone has to choose.</param>
public sealed record PlotRoll(IReadOnlyList<PlotFace> Faces, Edge Edge, int? Kept)
{
    [JsonIgnore]
    public PlotFace? Face => Kept is { } kept ? Faces[kept] : null;
}

/// <summary>An Opportunity or a Complication of a test, and the die it came from.</summary>
public sealed record SideEffect(TestDie Die, PlotKind Kind);

/// <summary>What one was spent on.</summary>
public sealed record SpentSide(TestDie Die, string Id);

/// <summary>A test as it was rolled, as the log keeps it. The ranges and the faces are those of that moment.</summary>
/// <param name="Skill">Null for a test of no skill.</param>
public sealed record TestRoll(
    string? Skill, int Modifier, int Bonus, int Penalty, int OpportunityFrom, int ComplicationTo, D20Roll D20, PlotRoll? Plot = null,
    IReadOnlyList<SpentSide>? Spent = null)
{
    /// <summary>Null while the face of the plot die is still to be chosen.</summary>
    [JsonIgnore]
    public int? Total => Plot is { Kept: null } ? null : Math.Max(0, D20.Face + Modifier + Bonus + (Plot?.Face?.Bonus ?? 0) - Penalty);

    [JsonIgnore]
    public IReadOnlyList<SideEffect> Sides
    {
        get
        {
            var sides = new List<SideEffect>(2);
            if (D20.Face >= OpportunityFrom) sides.Add(new(TestDie.D20, PlotKind.Opportunity));
            else if (D20.Face <= ComplicationTo) sides.Add(new(TestDie.D20, PlotKind.Complication));
            if (Plot?.Face is { Kind: not PlotKind.Blank } face) sides.Add(new(TestDie.Plot, face.Kind));
            return sides;
        }
    }
}

/// <summary>The dice of a Cosmere test. Pure but for the random source.</summary>
public static class CosmereDice
{
    public static TestRoll Roll(string? skill, TestPool pool, PlayRules rules, IRandomSource random)
    {
        var faces = Faces(pool.D20, () => random.Next(1, DicePool.D20 + 1));
        // Nobody wants the other face, but it can still be chosen.
        var best = pool.D20 == Edge.Disadvantage ? faces.Min() : faces.Max();
        PlotRoll? plot = null;
        if (pool.Stakes)
        {
            var sides = Faces(pool.Plot, () => rules.PlotDie[random.Next(1, rules.PlotDie.Count + 1) - 1]);
            // Which is better is a matter of the moment: a Complication may add what the test needs.
            plot = new(sides, pool.Plot, sides.Distinct().Count() == 1 ? 0 : null);
        }

        return new TestRoll(
            skill, pool.Modifier, pool.Bonus, pool.Penalty, rules.OpportunityFrom - pool.MoreOpportunity,
            rules.ComplicationTo + pool.MoreComplication, new(faces, pool.D20, faces.IndexOf(best)), plot);
    }

    private static List<T> Faces<T>(Edge edge, Func<T> roll) => edge == Edge.None ? [roll()] : [roll(), roll()];

    /// <summary>The test with another face kept; null when there is no such face, or when something of the test is spent already.</summary>
    public static TestRoll? Keep(TestRoll test, TestDie die, int place)
    {
        if (test.Spent is { Count: > 0 } || place < 0) return null;
        return die switch
        {
            TestDie.D20 when place < test.D20.Faces.Count => test with { D20 = test.D20 with { Kept = place } },
            TestDie.Plot when test.Plot is { } plot && place < plot.Faces.Count => test with { Plot = plot with { Kept = place } },
            _ => null,
        };
    }

    /// <summary>Marks a side effect as spent; null when the test has none on that die or it is spent already.</summary>
    public static TestRoll? Spend(TestRoll test, TestDie die, string id) =>
        test.Total is not null && test.Sides.Any(s => s.Die == die) && test.Spent?.Any(s => s.Die == die) != true
            ? test with { Spent = [.. test.Spent ?? [], new(die, id)] }
            : null;

    /// <summary>The roll in one line, as the log shows it.</summary>
    public static string Text(TestRoll test)
    {
        var d20 = test.D20.Faces.Count == 1 ? $"{test.D20.Face}" : $"{test.D20.Face} of {string.Join(" and ", test.D20.Faces)}";
        var parts = new List<string> { $"d20 {d20}" };
        if (test.Modifier != 0) parts.Add(Signed(test.Modifier));
        if (test.Bonus != 0) parts.Add(Signed(test.Bonus));
        if (test.Penalty != 0) parts.Add($"{Signed(-test.Penalty)} exhausted");
        if (test.Plot is { } plot)
            parts.Add(plot.Face is { } face ? $"plot die: {Text(face)}" : $"plot die: {string.Join(" or ", plot.Faces.Select(Text))}");
        return $"{string.Join(", ", parts)} = {(test.Total is { } total ? total : "?")}";
    }

    public static string Text(PlotFace face) => face.Kind switch
    {
        PlotKind.Blank => "blank",
        _ when face.Bonus == 0 => face.Kind.ToString(),
        _ => $"{face.Kind} {Signed(face.Bonus)}",
    };

    private static string Signed(int number) => number < 0 ? $"−{-number}" : $"+{number}";
}