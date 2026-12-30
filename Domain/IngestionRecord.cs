using System.Text.Json.Serialization;

namespace DndMcpAICsharpFun.Domain;

public sealed class IngestionRecord
{
    public int Id { get; set; }

    public string FilePath { get; set; } = string.Empty;

    public string FileName { get; set; } = string.Empty;

    public string FileHash { get; set; } = string.Empty;

    /// <summary>The D&amp;D edition; empty for a book of another game.</summary>
    public string Version { get; set; } = string.Empty;

    public GameSystem GameSystem { get; set; } = GameSystem.Dnd;

    /// <summary>A Cosmere book's world, set when it is added and never changed; null for a D&amp;D book.</summary>
    public CosmereWorld? World { get; set; }

    /// <summary>Whether only admins see this Cosmere book; set when it is added and never changed; false for a D&amp;D book.</summary>
    public bool IsAdventure { get; set; }

    public string DisplayName { get; set; } = string.Empty;

    public IngestionStatus Status { get; set; } = IngestionStatus.Pending;

    public string? Error { get; set; }

    public int? ChunkCount { get; set; }

    public int? EntityCount { get; set; }

    public DateTime? IngestedAt { get; set; }

    /// <summary>
    /// Whether readers see this book: not a duplicate, and not one whose only load failed. A loaded book stays visible when a
    /// later reload fails, because the reload leaves what was there.
    /// </summary>
    [JsonIgnore]
    public bool IsReadable => Status != IngestionStatus.Duplicate && (Status != IngestionStatus.Failed || IngestedAt is not null);

    public DateTime CreatedAt { get; set; }

    public BookType BookType { get; set; } = BookType.Unknown;

    public string? FivetoolsSourceKey { get; set; }

    /// <summary>The last admin action that ended on this book, and when/how it ended.</summary>
    public BookAction? LastAction { get; set; }

    public DateTime? LastActionAt { get; set; }

    public bool? LastActionOk { get; set; }

    public string? LastActionMessage { get; set; }

    /// <summary>Work queued for this book and not yet started. A value found at startup was lost with the queue.</summary>
    [JsonIgnore]
    public BookAction? WaitingAction { get; set; }
}