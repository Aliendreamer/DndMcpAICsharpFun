using System.Text.Json;
using System.Text.Json.Nodes;

using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Entities;
using DndMcpAICsharpFun.Features.Ingestion.EntityExtraction;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Entities;

public sealed class CanonicalJsonLoaderItemWeightTests : IDisposable
{
    private readonly string _path = Path.Combine(Path.GetTempPath(), $"weights-{Guid.NewGuid():N}.json");

    public void Dispose() => File.Delete(_path);

    private const string Cloak = """{"entityId":"tb.magicitem.cloak","pounds":2.5,"origin":"Foundry","note":"XDMG"}""";

    private static string Book(params string[] weights) => new JsonObject
    {
        ["schemaVersion"] = "2",
        ["book"] = JsonNode.Parse("""{"sourceBook":"TB","edition":"Edition2014","fileHash":"h","displayName":"TB"}"""),
        ["entities"] = new JsonArray(JsonNode.Parse("""
            {"id":"tb.magicitem.cloak","type":"MagicItem","name":"Cloak","sourceBook":"TB","edition":"Edition2014","page":1,
             "firstAppearedIn":{"book":"TB","edition":"Edition2014","page":1},"revisedIn":[],"settingTags":[],
             "canonicalText":"t","fields":{}}
            """)),
        ["itemWeights"] = new JsonArray([.. weights.Select(w => JsonNode.Parse(w))]),
    }.ToJsonString();

    private async Task<CanonicalJsonFile> LoadAsync(string json)
    {
        await File.WriteAllTextAsync(_path, json, TestContext.Current.CancellationToken);
        CanonicalJsonLoader.Invalidate(_path);
        return await new CanonicalJsonLoader().LoadAsync(_path, TestContext.Current.CancellationToken);
    }

    private static string With(Action<JsonObject> change)
    {
        var node = JsonNode.Parse(Cloak)!.AsObject();
        change(node);
        return node.ToJsonString();
    }

    [Fact]
    public async Task A_broken_entry_is_refused_and_named()
    {
        using var _ = new AssertionScope();
        foreach (var (row, json) in new (string, string)[]
        {
            ("unknown entity", Book(With(w => w["entityId"] = "tb.magicitem.nothing"))),
            ("second entry for one entity", Book(Cloak, Cloak)),
            ("negative weight", Book(With(w => w["pounds"] = -1))),
            ("origin Entry", Book(With(w => w["origin"] = "Entry"))),
            ("no origin", Book(With(w => w.Remove("origin")))),
            ("book text without a sentence", Book(With(w => w["origin"] = "BookText"))),
        })
        {
            var refused = await FluentActions.Awaiting(() => LoadAsync(json)).Should().ThrowAsync<CanonicalJsonSchemaException>(row);
            refused.Which.Message.Should().Contain("tb.magicitem.", "{0}", row);
        }

        // A missing number must not read as 0 pounds.
        await FluentActions.Awaiting(() => LoadAsync(Book(With(w => w.Remove("pounds")))))
            .Should().ThrowAsync<JsonException>("no weight");
    }

    [Fact]
    public async Task The_list_is_written_again_as_it_was_read()
    {
        await new CanonicalJsonWriter().WriteAsync(_path, await LoadAsync(Book(Cloak)), TestContext.Current.CancellationToken);
        var written = JsonNode.Parse(await File.ReadAllTextAsync(_path, TestContext.Current.CancellationToken))!;

        written["itemWeights"]!.ToJsonString().Should().Be($"[{Cloak}]");

        await new CanonicalJsonWriter().WriteAsync(_path, await LoadAsync(Book()), TestContext.Current.CancellationToken);
        (await File.ReadAllTextAsync(_path, TestContext.Current.CancellationToken))
            .Should().NotContain("itemWeights", "a book without the list is written as before");
    }
}
