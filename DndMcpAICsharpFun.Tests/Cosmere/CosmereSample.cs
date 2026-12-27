using System.Text.Json;

using DndMcpAICsharpFun.Features.Cosmere;

namespace DndMcpAICsharpFun.Tests.Cosmere;

/// <summary>Made-up records of a made-up Cosmere book.</summary>
internal static class CosmereSample
{
    public const string Slug = "some-world";
    public const string Id = "some-world.weapon.stick";

    public static JsonElement Json(string json) => JsonDocument.Parse(json).RootElement.Clone();

    public static CosmereRecord Record(
        string id = Id, string name = "Stick", string price = "2 mk", int page = 7,
        IReadOnlyList<int>? otherPages = null, IReadOnlyList<CosmereQuestion>? questions = null, string kind = "weapon") =>
        new(id, kind, name, ["Gear"], page,
            [.. new[] { page }.Concat(otherPages ?? []).Select(p => new CosmereMark(p, [61, 79, 306, 396]))],
            Json($$"""{"price":"{{price}}","ranks":2,"traits":[]}"""), "Made up words.", questions ?? []);

    public static CosmereRecordsFile File(params CosmereRecord[] records) =>
        new("cosmere", Slug, 4, [612, 792], [new CosmereContent("Chapter 1: Made Up", 1, 5)], records);

    /// <summary>The extractor's whole answer for a reading that gives these records.</summary>
    public static JsonElement Reading(params CosmereRecord[] records)
    {
        var made = JsonSerializer.SerializeToNode(File(records), CosmereJson.Options)!.AsObject();
        made["report"] = System.Text.Json.Nodes.JsonNode.Parse("""{"kinds":{"weapon":1},"questions":{},"unclaimed":[]}""");
        return JsonSerializer.SerializeToElement(new
        {
            game = "cosmere",
            book = Slug,
            blocks = new[] { new { id = "some-world.p1.1", page = 1 } },
            records = made,
            report = Json("""{"pages":3,"blocks":1,"tables":0,"symbols":{},"looks":[]}"""),
        });
    }
}