using System.Text.Json;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Entities;

namespace DndMcpAICsharpFun.Tools.GapAudit;

/// <summary>Reads the entities of the book files. Reads only.</summary>
public static class OurCorpus
{
    /// <summary>Files that are no book of their own; the report names them.</summary>
    public static readonly IReadOnlyList<string> LeftOut = ["dragonborn-slice", "system-reference-document"];

    private static readonly string[] Sidecars = ["overrides", "report", "errors", "warnings", "progress"];

    private static readonly JsonSerializerOptions Web = new(JsonSerializerDefaults.Web);

    public static async Task<IReadOnlyList<OurEntity>> LoadAsync(string canonicalDir, CancellationToken ct)
    {
        var loader = new CanonicalJsonLoader();
        var corpus = new List<OurEntity>();
        foreach (var path in Directory.EnumerateFiles(canonicalDir, "*.json").Order(StringComparer.Ordinal))
        {
            var slug = Path.GetFileNameWithoutExtension(path);
            if (LeftOut.Contains(slug) || Sidecars.Any(s => slug.EndsWith("." + s, StringComparison.Ordinal)))
                continue;

            var file = await loader.LoadAsync(path, ct);
            var removed = Removed(Path.Combine(canonicalDir, slug + ".overrides.json"));
            var lists = FileListValues(file);
            foreach (var entity in file.Entities.Where(e => e.Disposition != EntityDisposition.Declined))
            {
                corpus.Add(new OurEntity(
                    entity,
                    slug,
                    file.Book.DisplayName,
                    Enum.Parse<DndVersion>(entity.Edition),
                    removed[entity.Id].ToHashSet(StringComparer.Ordinal),
                    lists.GetValueOrDefault(entity.Id) ?? []));
            }
        }

        return corpus;
    }

    private static ILookup<string, string> Removed(string overridesPath)
    {
        const string prefix = "fields.";
        if (!File.Exists(overridesPath))
            return Array.Empty<(string, string)>().ToLookup(r => r.Item1, r => r.Item2);

        using var document = JsonDocument.Parse(File.ReadAllBytes(overridesPath));
        return document.RootElement.GetProperty("overrides").EnumerateArray()
            .Where(o => o.TryGetProperty("value", out var value) && value.ValueKind == JsonValueKind.Null)
            .Select(o => (Id: o.GetProperty("entityId").GetString()!, Field: o.GetProperty("field").GetString()!))
            .Where(o => o.Field.StartsWith(prefix, StringComparison.Ordinal))
            .ToLookup(o => o.Id, o => o.Field[prefix.Length..], StringComparer.Ordinal);
    }

    private static Dictionary<string, Dictionary<string, JsonElement>> FileListValues(CanonicalJsonFile file)
    {
        var values = new Dictionary<string, Dictionary<string, JsonElement>>(StringComparer.Ordinal);

        void Put(string entityId, string field, JsonElement value)
        {
            if (!values.TryGetValue(entityId, out var fields))
                values[entityId] = fields = new(StringComparer.Ordinal);
            fields[field] = value;
        }

        foreach (var weight in file.ItemWeights)
            Put(weight.EntityId!, "weight", JsonSerializer.SerializeToElement(weight.Pounds, Web));
        foreach (var package in file.StartingEquipment)
            Put(package.EntityId!, "startingEquipment", JsonSerializer.SerializeToElement(package, Web));

        return values;
    }
}