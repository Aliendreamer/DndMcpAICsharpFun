using System.Text.Json;
using System.Text.RegularExpressions;

using AwesomeAssertions;

using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Campaigns.State;
using DndMcpAICsharpFun.Features.Entities;
using DndMcpAICsharpFun.Features.Ingestion.EntityExtraction;
using DndMcpAICsharpFun.Tests.PopularBuilds;

namespace DndMcpAICsharpFun.Tests.Entities;

/// <summary>The traits that double a hero's carrying capacity, against the species and subclasses of the book files.</summary>
public sealed partial class CarryingTraitBookTests
{
    // "{@b Bear.}" and the like are left as they are: the two sentences have no tags inside.
    [GeneratedRegex(@"count as one size larger[^.]*carrying capacity|carrying capacity[^.]*is doubled", RegexOptions.IgnoreCase)]
    private static partial Regex Doubles();

    /// <summary>The names of the closest named nodes that hold such a sentence.</summary>
    private static IEnumerable<string> Traits(JsonElement node, string name)
    {
        switch (node.ValueKind)
        {
            case JsonValueKind.String:
                if (Doubles().IsMatch(node.GetString()!)) yield return name;
                break;
            case JsonValueKind.Array:
                foreach (var trait in node.EnumerateArray().SelectMany(n => Traits(n, name))) yield return trait;
                break;
            case JsonValueKind.Object:
                var own = node.TryGetProperty("name", out var n) && n.ValueKind == JsonValueKind.String
                    ? n.GetString()! : name;
                foreach (var trait in node.EnumerateObject().SelectMany(p => Traits(p.Value, own))) yield return trait;
                break;
        }
    }

    [Fact]
    public async Task The_doubling_traits_are_those_the_books_name()
    {
        var found = new SortedSet<string>(StringComparer.Ordinal);
        foreach (var path in Directory.EnumerateFiles(CanonicalBooks.Dir(), "*.json")
                     .Where(p => Path.GetFileName(p).Count(c => c == '.') == 1))
        {
            var file = await new CanonicalJsonLoader().LoadAsync(path, TestContext.Current.CancellationToken);
            foreach (var e in file.Entities.Where(e => e.Type is EntityType.Race or EntityType.Subrace
                         or EntityType.Subclass or EntityType.Class or EntityType.Feat))
                found.UnionWith(Traits(e.Fields, e.Name));
        }

        found.Should().BeEquivalentTo(CarryingRules.DoublingTraits);
    }
}