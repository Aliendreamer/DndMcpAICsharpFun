using System.Text.Json;
using System.Text.RegularExpressions;

using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Entities;
using DndMcpAICsharpFun.Tests.PopularBuilds;

namespace DndMcpAICsharpFun.Tests.Entities;

/// <summary>The <c>itemWeights</c> of the book files against the same files.</summary>
public sealed partial class ItemWeightBookTests
{
    private static string Letters(string text) => string.Concat(text.Where(char.IsLetterOrDigit)).ToLowerInvariant();

    // "{@item rope|phb}" reads "rope".
    [GeneratedRegex(@"\{@\w+ ([^}|]*)[^}]*\}")]
    private static partial Regex Tag();

    private static IEnumerable<string> Strings(JsonElement e) => e.ValueKind switch
    {
        JsonValueKind.String => [Tag().Replace(e.GetString()!, "$1")],
        JsonValueKind.Array => e.EnumerateArray().SelectMany(Strings),
        JsonValueKind.Object => e.EnumerateObject().SelectMany(p => Strings(p.Value)),
        _ => [],
    };

    /// <summary>Every text of a book file: each entity's, and each table row's.</summary>
    private static List<string> Texts(CanonicalJsonFile file) =>
    [
        .. file.Entities.Select(e => Letters(e.CanonicalText + " " + string.Join(' ', Strings(e.Fields)))),
        .. file.Tables.SelectMany(t => t.Rows).Select(r => Letters(string.Join(' ', r.Cells.Select(c => c.Value)))),
    ];

    [Fact]
    public async Task Every_listed_weight_names_an_item_without_one_and_quotes_its_own_book()
    {
        using var _ = new AssertionScope();
        // A book's file has one dot; its sidecars (.overrides, .report, ...) have two.
        foreach (var path in Directory.GetFiles(CanonicalBooks.Dir(), "*.json")
                     .Where(p => !Path.GetFileNameWithoutExtension(p).Contains('.')))
        {
            var book = Path.GetFileNameWithoutExtension(path);
            var file = await new CanonicalJsonLoader().LoadAsync(path, TestContext.Current.CancellationToken);
            if (file.ItemWeights.Count == 0) continue;
            var entities = file.Entities.ToDictionary(e => e.Id, StringComparer.Ordinal);
            var texts = Texts(file);

            foreach (var weight in file.ItemWeights)
            {
                var entity = entities[weight.EntityId];
                entity.Type.Should().BeOneOf(
                    [EntityType.Item, EntityType.Weapon, EntityType.Armor, EntityType.MagicItem],
                    "{0} of {1} is never read otherwise", weight.EntityId, book);
                (entity.Fields.ValueKind == JsonValueKind.Object && entity.Fields.TryGetProperty("weight", out var own)
                        && own.ValueKind == JsonValueKind.Number)
                    .Should().BeFalse("{0} has a weight of its own", weight.EntityId);
                if (weight.Origin == ItemWeightOrigin.BookText)
                    texts.Any(t => t.Contains(Letters(weight.Sentence!)))
                        .Should().BeTrue("the sentence of {0} stands in {1}", weight.EntityId, book);
            }
        }
    }
}
