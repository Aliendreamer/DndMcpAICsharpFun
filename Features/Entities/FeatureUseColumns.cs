using System.Globalization;
using System.Text.Json;

using DndMcpAICsharpFun.Domain.Entities;

namespace DndMcpAICsharpFun.Features.Entities;

/// <summary>Reading a use count from a column of a class's level table (shared by the loader's check and the projection).</summary>
public static class FeatureUseColumns
{
    public const int Unlimited = -1;

    private const string UnlimitedCell = "Unlimited";
    private const string LevelColumn = "Level";

    /// <summary>The subclass's class from its fields; null for any other entity.</summary>
    public static string? ClassName(EntityEnvelope entity) =>
        entity.Type == EntityType.Subclass && entity.Fields.ValueKind == JsonValueKind.Object
        && entity.Fields.TryGetProperty("className", out var name) && name.ValueKind == JsonValueKind.String
            ? name.GetString()
            : null;

    /// <summary>The level table of the entity's class (its own, or a subclass's class); null when the file has none.</summary>
    public static CanonicalTable? ClassTable(CanonicalJsonFile file, EntityEnvelope entity)
    {
        var className = entity.Type == EntityType.Class ? entity.Name : ClassName(entity);
        if (string.IsNullOrWhiteSpace(className)) return null;
        var suffix = $".table.{EntityIdSlug.Slug(className)}";
        return file.Tables.FirstOrDefault(t => t.Id.EndsWith(suffix, StringComparison.Ordinal));
    }

    /// <summary>The column as level reached to number, holding only the levels where the number changes. A blank, dash or
    /// zero cell gives nothing: the feature isn't there yet. False when the column is missing or a cell is no number.</summary>
    public static bool TryByLevel(CanonicalTable table, string column, out IReadOnlyDictionary<int, int> byLevel)
    {
        var result = new Dictionary<int, int>();
        byLevel = result;
        var columns = table.Columns.Select(c => c.Trim()).ToList();
        var col = columns.FindIndex(c => c.Equals(column.Trim(), StringComparison.OrdinalIgnoreCase));
        if (col < 0) return false;
        var levelCol = columns.FindIndex(c => c.Equals(LevelColumn, StringComparison.OrdinalIgnoreCase));

        int? previous = null;
        for (var i = 0; i < table.Rows.Count; i++)
        {
            var cells = table.Rows[i].Cells;
            var text = col < cells.Count ? cells[col].Value.Trim() : "";
            if (text is "" or "-" or "—" or "0") continue;
            int number;
            if (text.Equals(UnlimitedCell, StringComparison.OrdinalIgnoreCase)) number = Unlimited;
            else if (!int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out number)) return false;
            if (number == previous) continue;
            previous = number;
            result[Level(cells, levelCol) ?? i + 1] = number;
        }
        return true;
    }

    // "3rd" is 3.
    private static int? Level(IReadOnlyList<CanonicalCell> cells, int col)
    {
        if (col < 0 || col >= cells.Count) return null;
        var digits = new string([.. cells[col].Value.Trim().TakeWhile(char.IsAsciiDigit)]);
        return int.TryParse(digits, CultureInfo.InvariantCulture, out var level) ? level : null;
    }
}
