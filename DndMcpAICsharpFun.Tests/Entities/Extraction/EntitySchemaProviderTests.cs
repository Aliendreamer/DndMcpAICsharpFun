using System.Text.Json;

using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Ingestion.EntityExtraction;

using Microsoft.Extensions.Options;

namespace DndMcpAICsharpFun.Tests.Entities.Extraction;

public sealed class EntitySchemaProviderTests
{
    // ── LoadSchemas ───────────────────────────────────────────────────────────

    [Fact]
    public void LoadSchemas_returns_empty_when_directory_is_empty()
    {
        var schemasDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        Directory.CreateDirectory(schemasDir);
        try
        {
            var opts = Options.Create(new EntityExtractionOptions { SchemasDirectory = schemasDir });
            var provider = new EntitySchemaProvider(opts, NullLogger<EntitySchemaProvider>.Instance);

            var result = provider.LoadSchemas();

            result.Should().BeEmpty("no schema files were written");
        }
        finally
        {
            Directory.Delete(schemasDir, true);
        }
    }

    [Fact]
    public void LoadSchemas_loads_matching_file_unchanged()
    {
        var schemasDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        Directory.CreateDirectory(schemasDir);
        try
        {
            // Write a minimal Monster schema.
            File.WriteAllText(
                Path.Combine(schemasDir, "MonsterFields.schema.json"),
                """{"type":"object","properties":{"cr":{"type":"string"}}}""");

            var opts = Options.Create(new EntityExtractionOptions { SchemasDirectory = schemasDir });
            var provider = new EntitySchemaProvider(opts, NullLogger<EntitySchemaProvider>.Instance);

            var result = provider.LoadSchemas();

            result.Should().ContainKey(DndMcpAICsharpFun.Domain.Entities.EntityType.Monster);
            var schema = result[DndMcpAICsharpFun.Domain.Entities.EntityType.Monster];
            schema.TryGetProperty("properties", out var props).Should().BeTrue();
            props.TryGetProperty("confidence", out _).Should().BeFalse("no synthetic field is added");
            props.TryGetProperty("cr", out _).Should().BeTrue("original property must be preserved");
        }
        finally
        {
            Directory.Delete(schemasDir, true);
        }
    }
}