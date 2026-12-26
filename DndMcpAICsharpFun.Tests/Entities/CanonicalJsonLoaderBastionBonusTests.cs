using System.Text.Json.Nodes;

using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Entities;
using DndMcpAICsharpFun.Features.Ingestion.EntityExtraction;

namespace DndMcpAICsharpFun.Tests.Entities;

public sealed class CanonicalJsonLoaderBastionBonusTests : IDisposable
{
    private readonly string _path = Path.Combine(Path.GetTempPath(), $"boons-{Guid.NewGuid():N}.json");

    public void Dispose() => File.Delete(_path);

    private const string Charm =
        """{"entityId":"tb.bastionfacility.hall","key":"charm","name":"Charm","when":"LongRest","days":7,"uses":1,"effect":{"kind":"Spell","spell":"Bless"},"sentences":["A charm."]}""";

    private const string Calm =
        """{"entityId":"tb.bastionfacility.hall","key":"calm","name":"Calm","when":"Order","option":"Rites","days":7,"effect":{"kind":"Saves","count":2,"from":["Wisdom","Charisma"]},"oddRollOnly":true,"sentences":["Calm."]}""";

    private static string Entity(string id, string type) => $$$"""
        {"id":"{{{id}}}","type":"{{{type}}}","name":"{{{id}}}","sourceBook":"TB","edition":"Edition2024","page":1,
         "firstAppearedIn":{"book":"TB","edition":"Edition2024","page":1},"revisedIn":[],"settingTags":[],
         "canonicalText":"t","fields":{}}
        """;

    private static string Book(params string[] bonuses) => new JsonObject
    {
        ["schemaVersion"] = "2",
        ["book"] = JsonNode.Parse("""{"sourceBook":"TB","edition":"Edition2024","fileHash":"h","displayName":"TB"}"""),
        ["entities"] = new JsonArray(
            JsonNode.Parse(Entity("tb.bastionfacility.hall", "BastionFacility")),
            JsonNode.Parse(Entity("tb.magicitem.wand", "MagicItem"))),
        ["bastionBonuses"] = new JsonArray([.. bonuses.Select(b => JsonNode.Parse(b))]),
    }.ToJsonString();

    private async Task<CanonicalJsonFile> LoadAsync(string json)
    {
        await File.WriteAllTextAsync(_path, json, TestContext.Current.CancellationToken);
        CanonicalJsonLoader.Invalidate(_path);
        return await new CanonicalJsonLoader().LoadAsync(_path, TestContext.Current.CancellationToken);
    }

    private static string With(string entry, Action<JsonObject> change)
    {
        var node = JsonNode.Parse(entry)!.AsObject();
        change(node);
        return node.ToJsonString();
    }

    private static string Effect(string entry, Action<JsonObject> change) =>
        With(entry, b => change(b["effect"]!.AsObject()));

    [Fact]
    public async Task A_broken_entry_is_refused_and_named()
    {
        using var _ = new AssertionScope();
        foreach (var (row, json) in new (string, string)[]
        {
            ("unknown entity", Book(With(Charm, b => b["entityId"] = "tb.bastionfacility.none"))),
            ("no facility", Book(With(Charm, b => b["entityId"] = "tb.magicitem.wand"))),
            ("a key twice", Book(Charm, With(Calm, b => b["key"] = "charm"))),
            ("no key", Book(With(Charm, b => b["key"] = " "))),
            ("no name", Book(With(Charm, b => b.Remove("name")))),
            ("no sentence", Book(With(Charm, b => b["sentences"] = new JsonArray()))),
            ("no days at all", Book(With(Charm, b => b["days"] = 0))),
            ("no uses at all", Book(With(Charm, b => b["uses"] = 0))),
            ("an order without its option", Book(With(Calm, b => b.Remove("option")))),
            ("an option without an order", Book(With(Charm, b => b["option"] = "Rites"))),
            ("a rest that would need picks", Book(With(Calm, b => { b["when"] = "LongRest"; b.Remove("option"); b.Remove("oddRollOnly"); }))),
            ("a roll no order rolls", Book(With(Charm, b => b["oddRollOnly"] = true))),
            ("back with nothing to use", Book(With(Charm, b => { b["backOnLongRest"] = true; b.Remove("uses"); }))),
            ("a spell without a name", Book(Effect(Charm, e => e.Remove("spell")))),
            ("more picks than there are", Book(Effect(Calm, e => e["count"] = 3))),
            ("a save that is none", Book(Effect(Calm, e => e["from"] = new JsonArray("Luck", "Wisdom")))),
            ("a skill that is none", Book(Effect(Calm, e => { e["kind"] = "Skill"; e["count"] = 1; }))),
            ("temporary hit points of nothing", Book(Effect(Charm, e => e["kind"] = "TempHp"))),
            ("a slot of no level", Book(Effect(Charm, e => e["kind"] = "Slot"))),
        })
        {
            var refused = await FluentActions.Awaiting(() => LoadAsync(json)).Should().ThrowAsync<CanonicalJsonSchemaException>(row);
            refused.Which.Message.Should().Contain("tb.", "{0}", row);
        }
    }

    [Fact]
    public async Task The_list_is_written_again_as_it_was_read()
    {
        var read = await LoadAsync(Book(Charm, Calm));
        await new CanonicalJsonWriter().WriteAsync(_path, read, TestContext.Current.CancellationToken);
        CanonicalJsonLoader.Invalidate(_path);
        var again = await new CanonicalJsonLoader().LoadAsync(_path, TestContext.Current.CancellationToken);

        again.BastionBonuses.Should().BeEquivalentTo(read.BastionBonuses);
        again.BastionBonuses.Should().HaveCount(2);

        await new CanonicalJsonWriter().WriteAsync(_path, await LoadAsync(Book()), TestContext.Current.CancellationToken);
        (await File.ReadAllTextAsync(_path, TestContext.Current.CancellationToken))
            .Should().NotContain("bastionBonuses", "a book without the list is written as before");
    }
}