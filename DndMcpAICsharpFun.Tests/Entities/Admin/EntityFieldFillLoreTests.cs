using System.Text.Json;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Entities;
using DndMcpAICsharpFun.Features.Ingestion.EntityExtraction;
using DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Entities.Admin;

/// <summary>A book's Lore options (fighting styles) get their 5etools <c>featureType</c> from optionalfeatures.json.</summary>
public sealed class EntityFieldFillLoreTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "entity-fill-lore-" + Guid.NewGuid().ToString("N"));

    public void Dispose()
    {
        if (Directory.Exists(_root)) Directory.Delete(_root, true);
    }

    private static string Lore(string name, string dataSource) => $$"""
        { "id": "tce.lore.{{name.ToLowerInvariant().Replace(' ', '-')}}", "type": "Lore", "name": "{{name}}", "sourceBook": "TCE",
          "edition": "Edition2014", "page": 42,
          "firstAppearedIn": { "book": "TCE", "edition": "Edition2014", "page": 42 },
          "revisedIn": [], "settingTags": [], "canonicalText": "",
          "fields": { "entries": ["text"], "category": "Fighting Style Options" }, "dataSource": "{{dataSource}}", "srd": false, "srd52": false,
          "basicRules2024": false, "needsReview": false, "disposition": "Accepted", "keywords": [] }
        """;

    [Fact]
    public async Task Fill_LoreOption_GetsFeatureTypeOfTheSameSourceOnly()
    {
        var fivetools = Path.Combine(_root, "5etools");
        var canonical = Path.Combine(_root, "canonical");
        Directory.CreateDirectory(fivetools);
        Directory.CreateDirectory(canonical);
        // Records as in 5etools optionalfeatures.json (Blessed Warrior in TCE; Defense in PHB, a different source).
        File.WriteAllText(Path.Combine(fivetools, "optionalfeatures.json"), """
            { "optionalfeature": [
                { "name": "Blessed Warrior", "source": "TCE", "featureType": ["FS:P"] },
                { "name": "Interception", "source": "TCE", "featureType": ["FS:F", "FS:P"] },
                { "name": "Defense", "source": "PHB", "featureType": ["FS:F", "FS:P", "FS:R"] } ] }
            """);
        var path = Path.Combine(canonical, "tce.json");
        File.WriteAllText(path, $$"""
            { "schemaVersion": "1",
              "book": { "sourceBook": "TCE", "edition": "Edition2014", "fileHash": "", "displayName": "Tasha's" },
              "entities": [ {{Lore("Blessed Warrior", "programmatic")}}, {{Lore("Interception", "programmatic")}}, {{Lore("Defense", "programmatic")}} ] }
            """);
        var loader = new CanonicalJsonLoader();
        var service = new EntityFieldFillService(loader, new CanonicalJsonWriter(), canonical, fivetools);

        await service.FillAsync(new IngestionRecord
        {
            Id = 1, FilePath = "/tmp/x.pdf", FileName = "x.pdf", FileHash = "h", Version = "5e", DisplayName = "Tasha's",
            Status = IngestionStatus.JsonIngested, FivetoolsSourceKey = "TCE",
        }, CancellationToken.None);

        var file = await loader.LoadAsync(path, CancellationToken.None);
        string[] Codes(string name) =>
            file.Entities.Single(e => e.Name == name).Fields.TryGetProperty("featureType", out var ft)
                ? [.. ft.EnumerateArray().Select(e => e.GetString()!)]
                : [];
        Assert.Equal(["FS:P"], Codes("Blessed Warrior"));
        Assert.Equal(["FS:F", "FS:P"], Codes("Interception"));
        Assert.Empty(Codes("Defense"));
        Assert.True(file.Entities.Single(e => e.Name == "Blessed Warrior").Fields.TryGetProperty("entries", out _));
    }
}
