using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Features.Library;

public interface IReadingPositionRepository
{
    /// <summary>The PDF page the user last read in the book, or null when none is saved.</summary>
    Task<int?> GetAsync(long userId, string bookKey, CancellationToken ct);

    /// <summary>Remembers the page; replaces any earlier one for the same user and book.</summary>
    Task SaveAsync(long userId, string bookKey, int pdfPage, CancellationToken ct);
}

public sealed class ReadingPositionRepository(IDbContextFactory<AppDbContext> dbf, TimeProvider time)
    : IReadingPositionRepository
{
    public async Task<int?> GetAsync(long userId, string bookKey, CancellationToken ct)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        return await db.BookReadingPositions.AsNoTracking()
            .Where(p => p.UserId == userId && p.BookKey == bookKey)
            .Select(p => (int?)p.PdfPage)
            .FirstOrDefaultAsync(ct);
    }

    public async Task SaveAsync(long userId, string bookKey, int pdfPage, CancellationToken ct)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        var now = time.GetUtcNow().UtcDateTime;
        // One statement, so two tabs saving at once cannot collide on the unique index.
        await db.Database.ExecuteSqlAsync($"""
            INSERT INTO "BookReadingPositions" ("UserId", "BookKey", "PdfPage", "UpdatedAt")
            VALUES ({userId}, {bookKey}, {pdfPage}, {now})
            ON CONFLICT ("UserId", "BookKey") DO UPDATE
            SET "PdfPage" = EXCLUDED."PdfPage", "UpdatedAt" = EXCLUDED."UpdatedAt"
            """, ct);
    }
}