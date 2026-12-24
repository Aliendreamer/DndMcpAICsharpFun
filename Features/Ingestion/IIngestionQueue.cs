namespace DndMcpAICsharpFun.Features.Ingestion;

public enum IngestionWorkType { IngestBlocks, IngestEntities }

public record IngestionWorkItem(IngestionWorkType Type, int BookId);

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