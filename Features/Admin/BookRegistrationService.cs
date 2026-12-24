using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Ingestion;
using DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion;
using DndMcpAICsharpFun.Features.Ingestion.Tracking;
using DndMcpAICsharpFun.Features.Library;
using DndMcpAICsharpFun.Infrastructure.Ingestion;

using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Options;
using Microsoft.Net.Http.Headers;

namespace DndMcpAICsharpFun.Features.Admin;

public closed record BookRegistrationResult
{
    public sealed record Success(IngestionRecord Record, IReadOnlyList<string> Suggestions) : BookRegistrationResult;

    public sealed record BadRequest(string Message) : BookRegistrationResult;

    public sealed record Unprocessable(string Message) : BookRegistrationResult;

    /// <summary>The same file content is already registered; the message names that book.</summary>
    public sealed record Duplicate(string Message) : BookRegistrationResult;
}

public sealed partial class BookRegistrationService(
    IIngestionTracker tracker,
    BookSourceRegistry registry,
    IOptions<IngestionOptions> ingestionOptions,
    ILogger<BookRegistrationService> logger)
{
    public async Task<BookRegistrationResult> RegisterAsync(
        string? contentType, Stream body, CancellationToken ct)
    {
        if (string.IsNullOrEmpty(contentType) ||
            !contentType.StartsWith("multipart/", StringComparison.OrdinalIgnoreCase))
            return new BookRegistrationResult.BadRequest("Expected multipart/form-data.");

        var boundary = HeaderUtilities.RemoveQuotes(
            MediaTypeHeaderValue.Parse(contentType).Boundary).Value;
        if (string.IsNullOrEmpty(boundary))
            return new BookRegistrationResult.BadRequest("Missing multipart boundary.");

        var booksPath = ingestionOptions.Value.BooksPath;
        Directory.CreateDirectory(booksPath);

        string? version = null, displayName = null, originalFileName = null, filePath = null;
        string? bookTypeRaw = null;
        string? fivetoolsSourceKey = null;

        var reader = new MultipartReader(boundary, body);
        var section = await reader.ReadNextSectionAsync(ct);
        try
        {
            while (section is not null)
            {
                if (!ContentDispositionHeaderValue.TryParse(section.ContentDisposition, out var cd))
                {
                    section = await reader.ReadNextSectionAsync(ct);
                    continue;
                }

                if (cd.FileName.HasValue || cd.FileNameStar.HasValue)
                {
                    var rawName = (cd.FileNameStar.HasValue ? cd.FileNameStar.Value : cd.FileName.Value) ?? string.Empty;
                    originalFileName = SanitizeDisplayFileName(rawName);
                    if (!originalFileName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
                        return new BookRegistrationResult.BadRequest("Only PDF files are accepted.");

                    filePath = Path.Combine(booksPath, $"{Guid.NewGuid():N}.pdf");
                    await using var dest = File.Create(filePath);
                    await section.Body.CopyToAsync(dest, ct);
                }
                else if (cd.Name.HasValue)
                {
                    using var sr = new StreamReader(section.Body);
                    var value = await sr.ReadToEndAsync(ct);
                    switch (cd.Name.Value)
                    {
                        case "version": version = value; break;
                        case "displayName": displayName = value; break;
                        case "bookType": bookTypeRaw = value; break;
                        case "fivetoolsSourceKey": fivetoolsSourceKey = value; break;
                    }
                }

                section = await reader.ReadNextSectionAsync(ct);
            }

            var result = await CreateRecordAsync(
                filePath, originalFileName, displayName, version, bookTypeRaw, fivetoolsSourceKey, ct);
            if (result is BookRegistrationResult.Success)
                filePath = null;
            return result;
        }
        finally
        {
            if (filePath is not null && File.Exists(filePath))
                File.Delete(filePath);
        }
    }

    /// <summary>
    /// Registers an already-open PDF stream (the Blazor admin upload) with the same file-name sanitising, validation
    /// and record creation as the multipart route.
    /// </summary>
    public async Task<BookRegistrationResult> RegisterFileAsync(
        Stream pdf, string fileName, string? displayName, string? version, string? bookTypeRaw,
        string? fivetoolsSourceKey, CancellationToken ct)
    {
        var originalFileName = SanitizeDisplayFileName(fileName);
        if (!originalFileName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
            return new BookRegistrationResult.BadRequest("Only PDF files are accepted.");

        var booksPath = ingestionOptions.Value.BooksPath;
        Directory.CreateDirectory(booksPath);
        string? filePath = Path.Combine(booksPath, $"{Guid.NewGuid():N}.pdf");
        try
        {
            await using (var dest = File.Create(filePath))
                await pdf.CopyToAsync(dest, ct);

            var result = await CreateRecordAsync(
                filePath, originalFileName, displayName, version, bookTypeRaw, fivetoolsSourceKey, ct);
            if (result is BookRegistrationResult.Success)
                filePath = null;
            return result;
        }
        finally
        {
            if (filePath is not null && File.Exists(filePath))
                File.Delete(filePath);
        }
    }

    private async Task<BookRegistrationResult> CreateRecordAsync(
        string? filePath, string? originalFileName, string? displayName, string? version, string? bookTypeRaw,
        string? fivetoolsSourceKey, CancellationToken ct)
    {
        if (filePath is null || originalFileName is null)
            return new BookRegistrationResult.BadRequest("file is required.");
        if (string.IsNullOrEmpty(displayName))
            return new BookRegistrationResult.BadRequest("displayName is required.");
        if (!Enum.TryParse<DndVersion>(version, ignoreCase: true, out var parsedVersion))
            return new BookRegistrationResult.BadRequest(
                $"Invalid version '{version}'. Valid values: {string.Join(", ", Enum.GetNames<DndVersion>())}");

        var bookType = Enum.TryParse<BookType>(bookTypeRaw, ignoreCase: true, out var parsedType)
            ? parsedType
            : BookType.Unknown;

        if (fivetoolsSourceKey is not null && registry.TryGetBook(fivetoolsSourceKey) is null)
            return new BookRegistrationResult.Unprocessable(
                $"Unknown fivetoolsSourceKey '{fivetoolsSourceKey}'. Call GET /admin/5etools/sources for valid values.");

        var hash = await BookFileHash.OfAsync(filePath, ct);
        if (await FindSameFileAsync(hash, ct) is { } same)
            return new BookRegistrationResult.Duplicate(
                $"This file is already registered as \"{same.DisplayName}\". Nothing was added.");

        var record = new IngestionRecord
        {
            FilePath = filePath,
            FileName = originalFileName,
            FileHash = hash,
            Version = parsedVersion.ToString(),
            DisplayName = displayName,
            Status = IngestionStatus.Pending,
            BookType = bookType,
            FivetoolsSourceKey = fivetoolsSourceKey,
        };

        var created = await tracker.CreateAsync(record, ct);
        LogBookRegistered(logger, created.DisplayName, created.Id, originalFileName);
        var suggestions = fivetoolsSourceKey is null
            ? registry.SuggestByName(displayName)
            : (IReadOnlyList<string>)Array.Empty<string>();
        return new BookRegistrationResult.Success(created, suggestions);
    }

    // A row registered before hashes were kept is hashed from its file now; one whose file is gone or unreadable
    // cannot be compared and never stops a registration.
    private async Task<IngestionRecord?> FindSameFileAsync(string hash, CancellationToken ct)
    {
        foreach (var book in await tracker.GetAllAsync(int.MaxValue, 0, ct))
        {
            var known = book.FileHash;
            if (string.IsNullOrEmpty(known))
            {
                if (!File.Exists(book.FilePath)) continue;
                try { known = await BookFileHash.OfAsync(book.FilePath, ct); }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                {
                    LogUnreadableFile(logger, ex, book.Id);
                    continue;
                }
            }

            if (string.Equals(known, hash, StringComparison.OrdinalIgnoreCase)) return book;
        }

        return null;
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "The file of book {Id} could not be read to compare it with an upload")]
    private static partial void LogUnreadableFile(ILogger logger, Exception ex, int id);

    [LoggerMessage(Level = LogLevel.Information, Message = "Registered book {DisplayName} (id={Id}, file={File})")]
    private static partial void LogBookRegistered(ILogger logger, string displayName, int id, string file);

    private static string SanitizeDisplayFileName(string raw)
    {
        var name = Path.GetFileName(raw.Replace('\\', '/'));
        var invalid = Path.GetInvalidFileNameChars();
        var chars = name
            .Where(c => !char.IsControl(c) && Array.IndexOf(invalid, c) < 0)
            .ToArray();
        var cleaned = new string(chars).Trim().Trim('.');
        if (cleaned.Length > 200) cleaned = cleaned[..200];
        return cleaned.Length == 0 ? "upload.pdf" : cleaned;
    }
}