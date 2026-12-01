namespace DndMcpAICsharpFun.Features.Chat;

/// <summary>One book's copy of a named thing.</summary>
public sealed record EntityVersion(string Id, string Name, string SourceBook);

/// <summary>The books that hold a named thing in versions that differ.</summary>
public interface IBookVersions
{
    /// <summary>One version per book for the first named thing the question names that several books print
    /// differently; empty when there is none.</summary>
    Task<IReadOnlyList<EntityVersion>> FindAsync(string question, CancellationToken ct);
}
