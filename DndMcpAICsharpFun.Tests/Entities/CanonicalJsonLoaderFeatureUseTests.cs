using System.Text.Json;
using System.Text.Json.Nodes;

using AwesomeAssertions;

using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Entities;
using DndMcpAICsharpFun.Features.Ingestion.EntityExtraction;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Entities;

public sealed class CanonicalJsonLoaderFeatureUseTests : IDisposable
{
    private readonly string _path = Path.Combine(Path.GetTempPath(), $"features-{Guid.NewGuid():N}.json");

    public void Dispose() => File.Delete(_path);

    private const string Rage = """
        {"key":"barbarian.rage","entityId":"tb.class.barbarian","feature":"Rage","level":1,"kind":"Counter",
         "sentences":["You can rage."],"count":{"column":"Rages"},"longRest":{"all":true}}
        """;

    private static JsonObject Entity(string id, string type, string name, string fields = "{}") => JsonNode.Parse($$"""
        {"id":"{{id}}","type":"{{type}}","name":"{{name}}","sourceBook":"TB","edition":"Edition2014","page":1,
         "firstAppearedIn":{"book":"TB","edition":"Edition2014","page":1},"revisedIn":[],"settingTags":[],
         "canonicalText":"t","fields":{{fields}}}
        """)!.AsObject();

    private static string Book(params string[] uses) => new JsonObject
    {
        ["schemaVersion"] = "2",
        ["book"] = JsonNode.Parse("""{"sourceBook":"TB","edition":"Edition2014","fileHash":"h","displayName":"TB"}"""),
        ["entities"] = new JsonArray(Entity("tb.class.barbarian", "Class", "Barbarian")),
        ["tables"] = JsonNode.Parse("""[{"id":"tb.table.barbarian","name":"Barbarian","columns":["Level","Rages"],"rows":[]}]"""),
        ["featureUses"] = new JsonArray([.. uses.Select(u => JsonNode.Parse(u))]),
    }.ToJsonString();

    private async Task<CanonicalJsonFile> LoadAsync(string json)
    {
        await File.WriteAllTextAsync(_path, json, TestContext.Current.CancellationToken);
        CanonicalJsonLoader.Invalidate(_path);
        return await new CanonicalJsonLoader().LoadAsync(_path, TestContext.Current.CancellationToken);
    }

    private static string With(string use, Action<JsonObject> change)
    {
        var node = JsonNode.Parse(use)!.AsObject();
        change(node);
        return node.ToJsonString();
    }

    private async Task RefusedAsync(string json, string mentions) =>
        (await FluentActions.Awaiting(() => LoadAsync(json)).Should().ThrowAsync<CanonicalJsonSchemaException>())
            .Which.Message.Should().Contain(mentions);

    [Fact]
    public async Task A_book_file_carries_its_feature_uses()
    {
        var use = (await LoadAsync(Book(Rage))).FeatureUses.Should().ContainSingle().Subject;

        use.Key.Should().Be("barbarian.rage");
        use.Kind.Should().Be(FeatureUseKind.Counter);
        use.Count!.Column.Should().Be("Rages");
        use.Count.Least.Should().Be(1);
        use.LongRest.Should().Be(new UsesBack(All: true));
        use.ShortRest.Should().BeNull();
    }

    [Fact]
    public async Task A_key_used_twice_is_refused() =>
        await RefusedAsync(Book(Rage, Rage), "barbarian.rage");

    [Fact]
    public async Task An_unknown_entity_is_refused() =>
        await RefusedAsync(Book(With(Rage, u => u["entityId"] = "tb.class.nobody")), "barbarian.rage");

    [Theory]
    [InlineData(null)]
    [InlineData("barbarian.nothing")]
    public async Task A_change_without_a_known_key_to_change_is_refused(string? changes) =>
        await RefusedAsync(Book(Rage, With(Rage, u =>
        {
            u["key"] = "barbarian.more-rage";
            u["kind"] = "Change";
            u.Remove("count");
            u["changes"] = changes;
        })), "barbarian.more-rage");

    [Fact]
    public async Task A_return_to_an_unknown_key_is_refused() =>
        await RefusedAsync(Book(With(Rage, u => u["recoversHalfLevelOf"] = "barbarian.nothing")), "barbarian.rage");

    [Fact]
    public async Task A_counter_without_a_count_is_refused() =>
        await RefusedAsync(Book(With(Rage, u => u.Remove("count"))), "barbarian.rage");

    [Theory]
    [InlineData("[]")]
    [InlineData("""["  "]""")]
    [InlineData("null")]
    public async Task An_entry_without_a_sentence_is_refused(string sentences) =>
        await RefusedAsync(Book(With(Rage, u => u["sentences"] = JsonNode.Parse(sentences))), "barbarian.rage");

    [Fact]
    public async Task An_unknown_ability_is_refused() =>
        await RefusedAsync(
            Book(With(Rage, u => u["count"] = JsonNode.Parse("""{"ability":"luck"}"""))), "barbarian.rage");

    [Fact]
    public async Task A_column_the_class_table_lacks_is_refused() =>
        await RefusedAsync(
            Book(With(Rage, u => u["count"] = JsonNode.Parse("""{"column":"Furies"}"""))), "barbarian.rage");

    [Fact]
    public async Task A_column_cell_that_is_no_number_is_refused()
    {
        var file = JsonNode.Parse(Book(Rage))!.AsObject();
        file["tables"]![0]!["rows"] = JsonNode.Parse("""[{"cells":[{"value":"1"},{"value":"1d4"}]}]""");

        await RefusedAsync(file.ToJsonString(), "barbarian.rage");
    }

    [Fact]
    public async Task A_file_without_tables_yet_still_loads_with_a_column()
    {
        // A re-extraction writes the file without tables; project-tables adds them afterwards.
        var file = JsonNode.Parse(Book(Rage))!.AsObject();
        file.Remove("tables");

        (await LoadAsync(file.ToJsonString())).FeatureUses.Should().ContainSingle();
    }

    [Fact]
    public async Task A_file_without_the_list_is_written_again_without_it()
    {
        var file = JsonNode.Parse(Book())!.AsObject();
        file.Remove("featureUses");
        var writer = new CanonicalJsonWriter();
        var loaded = await LoadAsync(file.ToJsonString());
        loaded.FeatureUses.Should().BeEmpty();
        await writer.WriteAsync(_path, loaded, TestContext.Current.CancellationToken);
        var first = await File.ReadAllTextAsync(_path, TestContext.Current.CancellationToken);

        first.Should().NotContain("featureUses");
        // Byte for byte what these options wrote before the list existed.
        var before = JsonSerializer.Serialize(
            new { loaded.SchemaVersion, loaded.Book, loaded.Entities, loaded.Tables, loaded.ChoiceSets }, CanonicalJson.WriteOptions);
        first.Should().Be(before);
    }

    [Fact]
    public async Task The_list_is_written_with_names_enums_as_text_and_without_empty_parts()
    {
        await new CanonicalJsonWriter().WriteAsync(_path, await LoadAsync(Book(Rage)), TestContext.Current.CancellationToken);

        var use = JsonNode.Parse(await File.ReadAllTextAsync(_path, TestContext.Current.CancellationToken))!["featureUses"]![0]!;

        use.ToJsonString().Should().Be(
            """{"key":"barbarian.rage","entityId":"tb.class.barbarian","feature":"Rage","level":1,"kind":"Counter","sentences":["You can rage."],"count":{"column":"Rages","least":1},"longRest":{"all":true}}""");
    }
}
