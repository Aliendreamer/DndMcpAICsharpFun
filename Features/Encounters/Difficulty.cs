namespace DndMcpAICsharpFun.Features.Encounters;

/// <summary>
/// Encounter difficulty band. The 2024 DMG's three-tier scale (Low/Moderate/High) maps onto
/// this five-value scale as Low→Easy, Moderate→Medium, High→Hard; there is no 2024 "Deadly"
/// band — High is the top band. Trivial is, in 2014, anything below the Easy threshold; in 2024, only no monsters.
/// </summary>
public enum Difficulty
{
    Trivial,
    Easy,
    Medium,
    Hard,
    Deadly
}