using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Entities;
using DndMcpAICsharpFun.Tests.PopularBuilds;

namespace DndMcpAICsharpFun.Tests.Entities;

/// <summary>The <c>startingEquipment</c> of the book files against the same files.</summary>
public sealed class StartingEquipmentBookTests
{
    // "Arrows" of a class stands as "Arrow" in the item list, and "Sheets of paper" as "Paper (one sheet)".
    private static string Letters(string text) =>
        string.Concat(text.Where(char.IsLetterOrDigit)).ToLowerInvariant().Replace("s", "", StringComparison.Ordinal);

    private static readonly string[] ItemTypes =
        [nameof(EntityType.Item), nameof(EntityType.Weapon), nameof(EntityType.Armor)];

    [Fact]
    public async Task Every_item_is_one_of_the_core_book_or_stands_in_the_text_that_gives_it()
    {
        var ct = TestContext.Current.CancellationToken;
        var files = new Dictionary<string, CanonicalJsonFile>();
        // A book's file has one dot; its sidecars (.overrides, .report, ...) have two.
        foreach (var path in Directory.GetFiles(CanonicalBooks.Dir(), "*.json")
                     .Where(p => !Path.GetFileNameWithoutExtension(p).Contains('.')))
        {
            var file = await new CanonicalJsonLoader().LoadAsync(path, ct);
            if (file.StartingEquipment.Count > 0) files[Path.GetFileNameWithoutExtension(path)] = file;
        }

        using var _ = new AssertionScope();
        files.Keys.Should().Contain(["phb14", "phb24"]);
        foreach (var (book, file) in files)
        {
            var entities = file.Entities.ToDictionary(e => e.Id, StringComparer.Ordinal);
            var core = files[file.StartingEquipment.Select(s => entities[s.EntityId].Edition).First().Contains("2024") ? "phb24" : "phb14"]
                .Entities.Where(e => ItemTypes.Contains(e.Type.ToString())).Select(e => e.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
            foreach (var package in file.StartingEquipment)
            {
                var entity = entities[package.EntityId];
                var text = Letters(entity.CanonicalText + " " + entity.Fields.GetRawText());
                foreach (var option in package.Choices.SelectMany(c => c.Options))
                {
                    foreach (var name in (option.Items ?? []).Select(i => i.Name))
                        (core.Contains(name) || text.Contains(Letters(name))).Should().BeTrue("{0} of {1}", name, package.EntityId);
                    foreach (var pick in option.Picks ?? [])
                        pick.From.Except(core, StringComparer.OrdinalIgnoreCase).Should()
                            .BeEmpty("{0} of {1} is picked from items of the core book", pick.Label, package.EntityId);
                }
            }
        }
    }
}