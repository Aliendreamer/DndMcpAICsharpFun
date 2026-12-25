using System.Text.Json;

using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Tools.GapAudit;

using Xunit;

namespace DndMcpAICsharpFun.Tests.GapAudit;

public sealed class MatcherTests
{
    [Fact]
    public void An_entry_pairs_only_within_its_edition_race_and_item_group()
    {
        var old = GapData.Ours("phb14", EntityType.Spell, "Acid Splash");
        var revised = GapData.Ours("phb24", EntityType.Spell, "Acid Splash", DndVersion.Edition2024);
        var elf = GapData.Ours("phb14", EntityType.Subrace, "High", fields: """{"raceName":"Elf"}""");
        var dwarf = GapData.Ours("phb14", EntityType.Subrace, "High", fields: """{"raceName":"Dwarf"}""");
        var wand = GapData.Ours("dmg14", EntityType.MagicItem, "Wand of Fireballs");

        var result = Matcher.Match(
            [old, revised, elf, dwarf, wand],
            [
                GapData.Theirs(EntityType.Spell, "ACID SPLASH", DndVersion.Edition2024),
                GapData.Theirs(EntityType.Subrace, "High", raceName: "Dwarf"),
                GapData.Theirs(EntityType.Item, "Wand of Fireballs"),
                GapData.Theirs(EntityType.Monster, "Acid Splash"),
            ]);

        result.Pairs.Select(p => p.Ours).Should().Equal(revised, dwarf, wand);
        result.Unmatched.Should().ContainSingle().Which.Type.Should().Be(EntityType.Monster);
    }

    [Fact]
    public void A_reprint_is_paired_by_the_book_and_is_ambiguous_without_one()
    {
        var mm = GapData.Ours("mm14", EntityType.Monster, "Banshee");
        var mpmm = GapData.Ours("mpmm", EntityType.Monster, "Banshee");

        var result = Matcher.Match(
            [mm, mpmm],
            [
                GapData.Theirs(EntityType.Monster, "Banshee", bookSlug: "mpmm"),
                GapData.Theirs(EntityType.Monster, "Banshee"),
                GapData.Theirs(EntityType.Monster, "Banshee", bookSlug: "tce"),
            ]);

        result.Pairs.Should().ContainSingle().Which.Ours.Should().Be(mpmm);
        result.Ambiguous.Should().HaveCount(2);
        result.Unmatched.Should().BeEmpty();
    }

    [Fact]
    public async Task The_corpus_leaves_out_declined_entries_and_knows_removed_and_file_list_values()
    {
        using var folder = new TempFolder();
        folder.Write("phb14.json", GapData.Book(
            """
            {"id":"phb14.item.rope","type":"Item","name":"Rope","fields":{}},
            {"id":"phb14.item.noise","type":"Item","name":"Noise","fields":{},"disposition":"Declined"}
            """,
            """, "itemWeights":[{"entityId":"phb14.item.rope","pounds":10,"origin":"FiveTools","note":"PHB"}]"""));
        folder.Write("phb14.overrides.json", """{"overrides":[{"entityId":"phb14.item.rope","field":"fields.trait","value":null}]}""");
        folder.Write("phb14.report.json", "{}");
        folder.Write("dragonborn-slice.json", "not read");

        var corpus = await OurCorpus.LoadAsync(folder.Path, TestContext.Current.CancellationToken);

        var rope = corpus.Should().ContainSingle().Subject;
        rope.Slug.Should().Be("phb14");
        rope.Removed.Should().BeEquivalentTo("trait");
        rope.FileListValues["weight"].GetDecimal().Should().Be(10);
    }
}

internal static class GapData
{
    public static JsonElement Json(string json) => JsonSerializer.Deserialize<JsonElement>(json);

    public static IReadOnlyDictionary<string, JsonElement> Values(string json) =>
        JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(json)!;

    public static OurEntity Ours(
        string slug, EntityType type, string name, DndVersion edition = DndVersion.Edition2014, string fields = "{}",
        string[]? removed = null, string fileList = "{}") =>
        new(
            new EntityEnvelope(
                $"{slug}.{type}.{name}", type, name, slug, edition.ToString(), null,
                new FirstAppearance(slug, edition.ToString(), null), [], [], "", Json(fields)),
            slug, edition, new HashSet<string>(removed ?? []), Values(fileList));

    public static SourceEntry Theirs(
        EntityType type, string name, DndVersion edition = DndVersion.Edition2014, string? raceName = null,
        string? bookSlug = null, string fields = "{}") =>
        new(SourceId.Foundry, edition, type, name, raceName, bookSlug, Values(fields), []);

    public static string Book(string entities, string lists = "") =>
        $$"""
        {"schemaVersion":"2","book":{"sourceBook":"PHB","edition":"Edition2014","fileHash":"x","displayName":"Test"},
        "entities":[{{Entities(entities)}}]{{lists}}}
        """;

    // Fills in the members every entity must have, so a fixture shows only what its test is about.
    private static string Entities(string entities)
    {
        var rows = JsonSerializer.Deserialize<List<Dictionary<string, object>>>($"[{entities}]")!;
        foreach (var row in rows)
        {
            row.TryAdd("sourceBook", "PHB");
            row.TryAdd("edition", "Edition2014");
            row.TryAdd("firstAppearedIn", new { book = "PHB", edition = "Edition2014" });
            row.TryAdd("revisedIn", Array.Empty<string>());
            row.TryAdd("settingTags", Array.Empty<string>());
            row.TryAdd("canonicalText", "");
        }

        return string.Join(",", rows.Select(r => JsonSerializer.Serialize(r)));
    }
}

internal sealed class TempFolder : IDisposable
{
    public string Path { get; } = Directory.CreateTempSubdirectory("gap-").FullName;

    public string Write(string name, string content)
    {
        var path = System.IO.Path.Combine(Path, name);
        Directory.CreateDirectory(System.IO.Path.GetDirectoryName(path)!);
        File.WriteAllText(path, content);
        return path;
    }

    public void Dispose() => Directory.Delete(Path, recursive: true);
}