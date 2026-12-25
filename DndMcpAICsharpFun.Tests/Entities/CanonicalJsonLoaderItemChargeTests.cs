using System.Text.Json;
using System.Text.Json.Nodes;

using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Entities;
using DndMcpAICsharpFun.Features.Ingestion.EntityExtraction;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Entities;

public sealed class CanonicalJsonLoaderItemChargeTests : IDisposable
{
    private readonly string _path = Path.Combine(Path.GetTempPath(), $"charges-{Guid.NewGuid():N}.json");

    public void Dispose() => File.Delete(_path);

    private const string Wand =
        """{"entityId":"tb.magicitem.wand","charges":7,"sentences":["It has 7 charges."],"regain":"1d3+1","when":"Dawn","lastCharge":{"die":20,"outcomes":[{"result":"Destroyed","on":1},{"result":"Regains","on":20,"regain":"1d8+2"}]}}""";

    private const string Gem =
        """{"entityId":"tb.magicitem.gem","charges":50,"sentences":["It has 50 charges."],"lastCharge":{"outcomes":[{"result":"LosesMagic"}]}}""";

    private static string Entity(string id) => $$$"""
        {"id":"{{{id}}}","type":"MagicItem","name":"{{{id}}}","sourceBook":"TB","edition":"Edition2014","page":1,
         "firstAppearedIn":{"book":"TB","edition":"Edition2014","page":1},"revisedIn":[],"settingTags":[],
         "canonicalText":"t","fields":{}}
        """;

    private static string Book(params string[] charges) => new JsonObject
    {
        ["schemaVersion"] = "2",
        ["book"] = JsonNode.Parse("""{"sourceBook":"TB","edition":"Edition2014","fileHash":"h","displayName":"TB"}"""),
        ["entities"] = new JsonArray(
            JsonNode.Parse(Entity("tb.magicitem.wand")), JsonNode.Parse(Entity("tb.magicitem.gem"))),
        ["itemCharges"] = new JsonArray([.. charges.Select(c => JsonNode.Parse(c))]),
    }.ToJsonString();

    private async Task<CanonicalJsonFile> LoadAsync(string json)
    {
        await File.WriteAllTextAsync(_path, json, TestContext.Current.CancellationToken);
        CanonicalJsonLoader.Invalidate(_path);
        return await new CanonicalJsonLoader().LoadAsync(_path, TestContext.Current.CancellationToken);
    }

    private static string With(Action<JsonObject> change)
    {
        var node = JsonNode.Parse(Wand)!.AsObject();
        change(node);
        return node.ToJsonString();
    }

    private static string Outcome(int index, Action<JsonObject> change) =>
        With(w => change(w["lastCharge"]!["outcomes"]![index]!.AsObject()));

    [Fact]
    public async Task A_broken_entry_is_refused_and_named()
    {
        using var _ = new AssertionScope();
        foreach (var (row, json) in new (string, string)[]
        {
            ("unknown entity", Book(With(w => w["entityId"] = "tb.magicitem.nothing"))),
            ("second entry for one entity", Book(Wand, Wand)),
            ("no charges", Book(With(w => w["charges"] = 0))),
            ("regain a word", Book(With(w => w["regain"] = "some"))),
            ("regain of nothing", Book(With(w => w["regain"] = "0"))),
            ("regain with advantage", Book(With(w => w["regain"] = "d20 adv"))),
            ("regain without when", Book(With(w => w.Remove("when")))),
            ("when without regain", Book(With(w => w.Remove("regain")))),
            ("no sentence", Book(With(w => w["sentences"] = new JsonArray()))),
            ("an empty sentence", Book(With(w => w["sentences"] = new JsonArray(" ")))),
            ("a die that is no d20", Book(With(w => w["lastCharge"]!["die"] = 6))),
            ("no outcome", Book(With(w => w["lastCharge"]!["outcomes"] = new JsonArray()))),
            ("a face without a die", Book(With(w => w["lastCharge"]!.AsObject().Remove("die")))),
            ("a die without a face", Book(Outcome(0, o => o.Remove("on")))),
            ("a face that is neither 1 nor 20", Book(Outcome(0, o => o["on"] = 7))),
            ("regains without dice", Book(Outcome(1, o => o.Remove("regain")))),
            ("regains a number", Book(Outcome(1, o => o["regain"] = "3"))),
            // Without a die nothing is rolled, so nothing would come back.
            ("regains without a die", Book(With(w => w["lastCharge"] = JsonNode.Parse(
                """{"outcomes":[{"result":"Regains","regain":"1d6"}]}""")))),
        })
        {
            var refused = await FluentActions.Awaiting(() => LoadAsync(json)).Should().ThrowAsync<CanonicalJsonSchemaException>(row);
            refused.Which.Message.Should().Contain("tb.magicitem.", "{0}", row);
        }

        // A missing number or result must not read as the first one.
        await FluentActions.Awaiting(() => LoadAsync(Book(With(w => w.Remove("charges")))))
            .Should().ThrowAsync<JsonException>("no charges");
        await FluentActions.Awaiting(() => LoadAsync(Book(Outcome(0, o => o.Remove("result")))))
            .Should().ThrowAsync<JsonException>("no result");
    }

    [Fact]
    public async Task The_list_is_written_again_as_it_was_read()
    {
        await new CanonicalJsonWriter().WriteAsync(_path, await LoadAsync(Book(Wand, Gem)), TestContext.Current.CancellationToken);
        CanonicalJsonLoader.Invalidate(_path);
        var again = await new CanonicalJsonLoader().LoadAsync(_path, TestContext.Current.CancellationToken);

        again.ItemCharges.Should().BeEquivalentTo(new[]
        {
            new CanonicalItemCharge("tb.magicitem.wand", 7, ["It has 7 charges."], "1d3+1", ChargeTime.Dawn,
                new LastCharge(20, [new(ChargeOutcome.Destroyed, 1), new(ChargeOutcome.Regains, 20, "1d8+2")])),
            new CanonicalItemCharge("tb.magicitem.gem", 50, ["It has 50 charges."],
                LastCharge: new LastCharge(null, [new(ChargeOutcome.LosesMagic)])),
        });

        await new CanonicalJsonWriter().WriteAsync(_path, await LoadAsync(Book()), TestContext.Current.CancellationToken);
        (await File.ReadAllTextAsync(_path, TestContext.Current.CancellationToken))
            .Should().NotContain("itemCharges", "a book without the list is written as before");
    }
}