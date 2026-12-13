namespace DndMcpAICsharpFun.Domain;

/// <summary>The nine character alignments (PHB 2014 ch. 4 / PHB 2024 ch. 2); a hero picks one when it is created.</summary>
public static class Alignments
{
    public static readonly IReadOnlyList<string> All =
    [
        "Lawful Good", "Neutral Good", "Chaotic Good",
        "Lawful Neutral", "Neutral", "Chaotic Neutral",
        "Lawful Evil", "Neutral Evil", "Chaotic Evil",
    ];

    /// <summary>The canonical spelling of <paramref name="value"/>, or null when it is not one of the nine
    /// ("True Neutral" is accepted as Neutral).</summary>
    public static string? Normalize(string? value)
    {
        var v = value?.Trim() ?? "";
        if (string.Equals(v, "True Neutral", StringComparison.OrdinalIgnoreCase)) return "Neutral";
        return All.FirstOrDefault(a => string.Equals(a, v, StringComparison.OrdinalIgnoreCase));
    }
}
