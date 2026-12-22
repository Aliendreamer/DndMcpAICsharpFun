namespace DndMcpAICsharpFun.Domain;

/// <summary>
/// A map in a user's own library (table <c>Maps</c>). Its owner reads and changes it; others read it only through a
/// campaign that shows it to them.
/// </summary>
public sealed class LibraryMap
{
    public long Id { get; set; }
    public long UserId { get; set; }
    public string Name { get; set; } = string.Empty;
    /// <summary>Names the pictures in the store, under the owner's id.</summary>
    public Guid ImageKey { get; set; }
    public long Bytes { get; set; }
    public int Width { get; set; }
    public int Height { get; set; }
    public MapSource Source { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
