using DndMcpAICsharpFun.Domain;

namespace DndMcpAICsharpFun.Features.LevelUp.Choices;

/// <summary>How an answer is read and how it is written on a sheet.</summary>
internal static class SheetEdits
{
    public static IEnumerable<string> Split(string value) =>
        value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    public static void AddUnique(List<string> list, string value)
    {
        if (!list.Contains(value, StringComparer.OrdinalIgnoreCase)) list.Add(value);
    }

    public static void AddFeature(CharacterSheet w, string name, string description)
    {
        if (w.Features.Any(f => string.Equals(f.Name, name, StringComparison.OrdinalIgnoreCase)
                && string.Equals(f.Description, description, StringComparison.OrdinalIgnoreCase))) return;
        w.Features.Add(new CharacterFeature { Name = name, Description = description });
    }
}
