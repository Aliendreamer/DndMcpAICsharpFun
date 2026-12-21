namespace DndMcpAICsharpFun.Features.Encounters;

/// <summary>One row of the DMG's "Monster Statistics by Challenge Rating".</summary>
public sealed record CrRow(double Cr, int ArmorClass, int HitPointsMid, int AttackBonus, double DamagePerRoundMid);

/// <summary>
/// The 2014 DMG "Monster Statistics by Challenge Rating" table (DMG p. 274): the armor class, hit points, attack bonus and
/// damage per round a monster of that CR is expected to have. It is the fallback when a stat block's attacks cannot be
/// read, and the estimate marks every monster that used it. Hit points and damage are the middle of the printed range.
/// </summary>
public static class CrStatistics
{
    // Source: DMG (2014) p. 274. Columns: CR, AC, middle of the hit point range, attack bonus, middle of the damage/round range.
    private static readonly CrRow[] Rows =
    [
        new(0, 13, 3, 3, 0.5), new(0.125, 13, 21, 3, 2.5), new(0.25, 13, 43, 3, 4.5), new(0.5, 13, 60, 3, 7),
        new(1, 13, 78, 3, 11.5), new(2, 13, 93, 3, 17.5), new(3, 13, 108, 4, 23.5), new(4, 14, 123, 5, 29.5),
        new(5, 15, 138, 6, 35.5), new(6, 15, 153, 6, 41.5), new(7, 15, 168, 6, 47.5), new(8, 16, 183, 7, 53.5),
        new(9, 16, 198, 7, 59.5), new(10, 17, 213, 7, 65.5), new(11, 17, 228, 8, 71.5), new(12, 17, 243, 8, 77.5),
        new(13, 18, 258, 8, 83.5), new(14, 18, 273, 8, 89.5), new(15, 18, 288, 8, 95.5), new(16, 18, 303, 9, 101.5),
        new(17, 19, 318, 10, 107.5), new(18, 19, 333, 10, 113.5), new(19, 19, 348, 10, 119.5), new(20, 19, 378, 10, 131.5),
        new(21, 19, 423, 11, 149.5), new(22, 19, 468, 11, 167.5), new(23, 19, 513, 11, 185.5), new(24, 19, 558, 12, 203.5),
        new(25, 19, 603, 12, 221.5), new(26, 19, 648, 12, 239.5), new(27, 19, 693, 13, 257.5), new(28, 19, 738, 13, 275.5),
        new(29, 19, 783, 13, 293.5), new(30, 19, 828, 14, 311.5),
    ];

    /// <summary>The row of the highest listed CR that is not above <paramref name="cr"/> (the first row below 0, the last above 30).</summary>
    public static CrRow For(double cr) => Rows.LastOrDefault(r => r.Cr <= cr) ?? Rows[0];
}
