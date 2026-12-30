using System.Text.Json;
using System.Text.RegularExpressions;

namespace DndMcpAICsharpFun.Features.Cosmere.Heroes;

/// <param name="Health">What the level adds to the maximum health, without Strength.</param>
/// <param name="AddsStrength">Strength is added once more at this level.</param>
/// <param name="HighestRank">The most ranks a skill may have.</param>
/// <param name="RankOrTalent">The level gives a skill rank or a talent, not both.</param>
public sealed record LevelRow(
    int Level, int Tier, int AttributePoints, int Health, bool AddsStrength, int HighestRank, int SkillRanks, int Talents,
    bool RankOrTalent);

/// <summary>A handbook's level table, read from its entry. The last row holds for every later level too.</summary>
public sealed partial class LevelTable
{
    public const string Kind = "level-table";

    private readonly IReadOnlyList<LevelRow> _rows;

    private LevelTable(IReadOnlyList<LevelRow> rows) => _rows = rows;

    /// <exception cref="FormatException">A cell says something this table doesn't know; the message names only the level.</exception>
    public static LevelTable Of(CosmereRecord record)
    {
        var rows = new List<LevelRow>();
        foreach (var cells in record.Fields.GetProperty("levels").EnumerateArray())
        {
            var level = rows.Count + 1;
            string Cell(string name) => cells.TryGetProperty(name, out var cell) ? cell.GetString()?.Trim() ?? "" : "";
            Match Read(Regex shape, string name) => shape.Match(Cell(name)) is { Success: true } match ? match : throw Unknown(level);
            int Number(Regex shape, string name) => int.Parse(Read(shape, name).Groups[1].ValueSpan);

            if (Number(NumberCell(), "characterLevel") != level) throw Unknown(level);
            var health = Read(HealthCell(), "healthGained");
            var ranks = Read(RanksCell(), "skillRanks");
            var either = ranks.Groups["either"].Success;
            rows.Add(new LevelRow(
                level, Number(NumberCell(), "tier"),
                Cell("attributePoints") is "—" ? 0 : Number(PointsCell(), "attributePoints"),
                int.Parse(health.Groups[1].ValueSpan), health.Groups["strength"].Success,
                Number(NumberCell(), "maximumSkillRank"), int.Parse(ranks.Groups[1].ValueSpan),
                either ? 1 : Number(TalentsCell(), "talentsGained"), either));
        }

        return rows.Count > 0 ? new LevelTable(rows) : throw Unknown(1);
    }

    public LevelRow this[int level] => level <= _rows.Count ? _rows[level - 1] : _rows[^1] with { Level = level };

    /// <summary>The rows from level 1 to this one.</summary>
    public IEnumerable<LevelRow> Until(int level) => Enumerable.Range(1, level).Select(l => this[l]);

    /// <summary>The maximum health of a level with the Strength of now: a changed Strength counts for all levels.</summary>
    public int Health(int level, int strength) => Until(level).Sum(r => r.Health + (r.AddsStrength ? strength : 0));

    private static FormatException Unknown(int level) => new($"The level table can't be read at level {level}.");

    [GeneratedRegex(@"^(\d+)\+?$")]
    private static partial Regex NumberCell();

    [GeneratedRegex(@"^\+?(\d+) attribute points?$")]
    private static partial Regex PointsCell();

    [GeneratedRegex(@"^\+?(\d+)(?<strength> \+ STR)? health$")]
    private static partial Regex HealthCell();

    [GeneratedRegex(@"^(?<either>Either )?\+?(\d+) skill ranks?\b")]
    private static partial Regex RanksCell();

    [GeneratedRegex(@"^\+?(\d+) talents?\b")]
    private static partial Regex TalentsCell();
}