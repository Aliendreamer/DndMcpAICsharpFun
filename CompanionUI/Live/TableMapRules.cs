namespace DndMcpAICsharpFun.CompanionUI.Live;

/// <summary>The Game table's "new" mark on the Map tab.</summary>
public static class TableMapRules
{
    /// <param name="before">The map on the table before a live read, null for none.</param>
    /// <param name="after">The map on the table after it.</param>
    public static bool Marks(bool marked, long? before, long? after, bool mapOpen) =>
        !mapOpen && after is not null && (marked || after != before);
}
