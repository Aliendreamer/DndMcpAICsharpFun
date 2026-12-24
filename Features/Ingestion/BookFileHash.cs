using System.Security.Cryptography;

namespace DndMcpAICsharpFun.Features.Ingestion;

/// <summary>The hash a book's file is known by (<c>IngestionRecord.FileHash</c>): SHA-256 in lower-case hex.</summary>
public static class BookFileHash
{
    public static async Task<string> OfAsync(string filePath, CancellationToken ct)
    {
        await using var stream = File.OpenRead(filePath);
        var hash = await SHA256.HashDataAsync(stream, ct);
        return Convert.ToHexString(hash).ToLowerInvariant();
    }
}