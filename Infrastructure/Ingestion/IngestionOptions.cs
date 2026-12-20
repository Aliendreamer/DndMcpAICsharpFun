namespace DndMcpAICsharpFun.Infrastructure.Ingestion;

public sealed class IngestionOptions
{
    public string BooksPath { get; set; } = "/books";
    public int MaxChunkTokens { get; set; } = 512;
    public int OverlapTokens { get; set; } = 64;

    /// <summary>Where block ingestion gets a book's structure. An unknown value fails startup.</summary>
    public BlockSource BlockSource { get; set; } = BlockSource.MinerU;
}

public enum BlockSource
{
    MinerU,
    BookExtractor,
}