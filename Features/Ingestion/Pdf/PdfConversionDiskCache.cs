using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;

using DndMcpAICsharpFun.Features.Ingestion.EntityExtraction;

using Microsoft.Extensions.Options;

namespace DndMcpAICsharpFun.Features.Ingestion.Pdf;

public sealed class PdfConversionDiskCache(
    IPdfStructureConverter inner,
    IOptions<EntityExtractionOptions> options,
    ILogger<PdfConversionDiskCache> logger) : IPdfStructureConverter
{
    /// <summary>
    /// Suffix appended after the SHA-256 hash for cache files written by this version.
    /// The suffix doubles as a converter discriminator: MinerU writes/reads
    /// <c>&lt;hash&gt;.mineru.json</c> and never reuses the old Marker-era
    /// <c>&lt;hash&gt;.marker.json</c> (or legacy <c>&lt;hash&gt;.json</c>) files, which were
    /// written by a different converter and may have a different schema.
    /// </summary>
    private const string CacheSuffix = ".mineru.json";

    /// <summary>
    /// Bump whenever <see cref="MinerUPdfConverter"/>'s conversion/splitter/scanner logic changes
    /// in a way that would make previously-cached documents stale. Folded into the cache filename
    /// (<c>&lt;hash&gt;-v{ConverterVersion}.mineru.json</c>) so a bump automatically invalidates
    /// every prior-version cache entry by construction — no one has to remember to
    /// <c>rm books/conversion-cache/*.mineru.json</c> by hand.
    /// </summary>
    private const int ConverterVersion = 2;

    private static readonly JsonSerializerOptions CacheJsonOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = false,
        Converters = { new JsonStringEnumConverter() },
    };

    public async Task<PdfStructureDocument> ConvertAsync(
        string filePath, CancellationToken ct = default, IProgress<BookJobProgress>? progress = null)
    {
        var hash = ComputeFileHash(filePath);
        var cachePath = Path.Combine(
            options.Value.ConversionCacheDirectory, $"{hash}-v{ConverterVersion}{CacheSuffix}");

        try
        {
            await using var s = File.OpenRead(cachePath);
            var cached = await JsonSerializer.DeserializeAsync<PdfStructureDocument>(s, CacheJsonOptions, ct);
            if (cached is not null)
            {
                logger.LogInformation(
                    "PDF conversion cache hit for {FileName} (hash {Hash})",
                    Path.GetFileName(filePath), hash[..8]);
                return cached;
            }
        }
        catch (FileNotFoundException) { }
        catch (DirectoryNotFoundException) { } // cache dir not created yet — treat as miss
        catch (JsonException ex)
        {
            logger.LogWarning(
                "Corrupt PDF conversion cache file {CachePath}; deleting and re-converting: {Error}",
                cachePath, ex.Message);
            File.Delete(cachePath);
        }

        var doc = await inner.ConvertAsync(filePath, ct, progress);
        await TryCacheAsync(cachePath, doc, ct);
        return doc;
    }

    private async Task TryCacheAsync(string cachePath, PdfStructureDocument doc, CancellationToken ct)
    {
        var dir = Path.GetDirectoryName(cachePath) ?? ".";
        Directory.CreateDirectory(dir);
        var tmp = cachePath + ".tmp";
        try
        {
            await using (var s = File.Create(tmp))
                await JsonSerializer.SerializeAsync(s, doc, CacheJsonOptions, ct);
            File.Move(tmp, cachePath, overwrite: true);
        }
        catch (Exception ex)
        {
            logger.LogWarning(
                ex, "Failed to write PDF conversion cache to {CachePath}; result returned uncached", cachePath);
            try { File.Delete(tmp); } catch { /* swallow cleanup */ }
        }
    }

    private static string ComputeFileHash(string filePath)
    {
        using var stream = File.OpenRead(filePath);
        var hash = SHA256.HashData(stream);
        return Convert.ToHexString(hash).ToLowerInvariant();
    }
}