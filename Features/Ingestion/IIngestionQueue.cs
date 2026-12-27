namespace DndMcpAICsharpFun.Features.Ingestion;

public enum IngestionWorkType { IngestBlocks, IngestEntities }

/// <param name="Correction">A fill that an admin's correction asked for: nobody pressed a button for it.</param>
public record IngestionWorkItem(IngestionWorkType Type, int BookId, bool Correction = false);

public interface IIngestionQueue
{
    /// <summary>
    /// Enqueues <paramref name="item"/> for background processing. Returns <c>false</c> (without
    /// enqueueing) when the same <see cref="IngestionWorkItem.BookId"/> is already enqueued or
    /// currently being processed — callers should treat this as a duplicate-request conflict.
    /// </summary>
    bool TryEnqueue(IngestionWorkItem item);

    /// <summary>Whether the book is enqueued or being processed.</summary>
    bool IsBusy(int bookId);
}