using DndMcpAICsharpFun.Domain;

namespace DndMcpAICsharpFun.Features.Encounters;

/// <summary>
/// What a difficulty band is called where a person reads it: the 2024 rules say Low, Moderate and High where 2014 says
/// Easy, Medium and Hard. Stored values and the tools' answers keep the enum's own names.
/// </summary>
public static class DifficultyNames
{
    public static string Of(Difficulty band, DndVersion edition) => (edition, band) switch
    {
        (DndVersion.Edition2024, Difficulty.Easy) => "Low",
        (DndVersion.Edition2024, Difficulty.Medium) => "Moderate",
        (DndVersion.Edition2024, Difficulty.Hard) => "High",
        _ => band.ToString(),
    };
}
