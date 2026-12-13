using System.ComponentModel.DataAnnotations;

namespace DndMcpAICsharpFun.Features.Ingestion.EntityExtraction;

public sealed class EntityExtractionOptions
{
    [Required]
    public string CanonicalDirectory { get; set; } = "books/canonical";
    [Required]
    public string SchemasDirectory { get; set; } = "Schemas/canonical";
    public string ConversionCacheDirectory { get; set; } = "books/conversion-cache";
}