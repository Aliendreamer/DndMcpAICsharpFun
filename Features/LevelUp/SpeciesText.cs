namespace DndMcpAICsharpFun.Features.LevelUp;

/// <summary>A sheet's species as the creator writes it: "Dwarf" or "Dwarf (Hill Dwarf)".</summary>
internal static class SpeciesText
{
    public static (string Species, string? Subrace) Split(string text)
    {
        var open = text.IndexOf(" (", StringComparison.Ordinal);
        if (open < 0) return (text, null);
        return (text[..open], text.EndsWith(')') ? text[(open + 2)..^1] : null);
    }
}
