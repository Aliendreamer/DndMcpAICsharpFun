using System.Text.Json;
using System.Text.RegularExpressions;

using AwesomeAssertions;

using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Entities;
using DndMcpAICsharpFun.Features.Ingestion.EntityExtraction;
using DndMcpAICsharpFun.Tests.PopularBuilds;

namespace DndMcpAICsharpFun.Tests.Entities;

/// <summary>The use counts of the two Player's Handbooks against the text of the same books.</summary>
public sealed partial class FeatureUseBookTests
{
    private const string Slots = "spell slots";
    private const string Choice = "a choice changed on a rest";
    private const string PerCreature = "limited per creature, not per hero";
    private const string Duration = "a duration, not a limit";
    private const string WithTheRest = "comes with the rest itself";

    /// <summary>Features that name a rest and need no counter, with the reason. A plain name counts for every class.</summary>
    private static readonly Dictionary<string, string> NoCounter = new()
    {
        ["Spellcasting"] = Slots,
        ["Pact Magic"] = Slots,
        ["Relentless Rage"] = "a save DC goes back",
        ["Weapon Mastery"] = Choice,
        ["Overchannel"] = "no limit, only damage",
        ["Fiendish Resilience"] = Choice,
        ["phb14.class.warlock Pact Boon"] = "a ritual during a rest",
        ["phb14.subclass.eldritch-knight Weapon Bond"] = "a ritual during a rest",
        ["phb24.subclass.eldritch-knight War Bond"] = "a ritual during a rest",
        ["phb14.subclass.knowledge-domain Channel Divinity: Read Thoughts"] = PerCreature,
        ["phb14.subclass.school-of-enchantment Hypnotic Gaze"] = PerCreature,
        ["phb14.subclass.school-of-enchantment Instinctive Charm"] = PerCreature,
        ["phb14.subclass.way-of-the-open-hand Tranquility"] = WithTheRest,
        ["phb24.class.druid Wild Companion"] = Duration,
        ["phb24.class.wizard Memorize Spell"] = Choice,
        ["phb24.subclass.path-of-the-wild-heart Aspect of the Wilds"] = Choice,
        ["phb24.subclass.trickery-domain Blessing of the Trickster"] = Duration,
        ["phb24.subclass.circle-of-the-land Circle of the Land Spells"] = Choice,
        ["phb24.subclass.beast-master Primal Companion"] = Choice,
        ["phb24.subclass.fey-wanderer Fey Wanderer Spells"] = "a story detail",
        ["phb24.subclass.hunter Hunter's Prey"] = Choice,
        ["phb24.subclass.hunter Defensive Tactics"] = Choice,
        ["phb24.subclass.clockwork-sorcery Bastion of Law"] = Duration,
        ["phb24.subclass.celestial-patron Celestial Resilience"] = WithTheRest,
    };

    private static string PathOf(string book) => Path.Combine(CanonicalBooks.Dir(), $"{book}.json");

    private static Task<CanonicalJsonFile> LoadAsync(string book) =>
        new CanonicalJsonLoader().LoadAsync(PathOf(book), TestContext.Current.CancellationToken);

    private static string Letters(string text) => string.Concat(text.Where(char.IsLetterOrDigit)).ToLowerInvariant();

    [GeneratedRegex(@"\b(short|long|a) rests?\b|\blong rests\b", RegexOptions.IgnoreCase)]
    private static partial Regex Rest();

    // "{@spell fireball|phb}" reads "fireball".
    [GeneratedRegex(@"\{@\w+ ([^}|]*)[^}]*\}")]
    private static partial Regex Tag();

    /// <summary>All text of a node of <c>fields.entries</c>, headings included.</summary>
    private static string Text(JsonElement e) => e.ValueKind switch
    {
        JsonValueKind.String => Tag().Replace(e.GetString()!, "$1"),
        JsonValueKind.Array => string.Join(' ', e.EnumerateArray().Select(Text)),
        JsonValueKind.Object => string.Join(' ', e.EnumerateObject()
            .Where(p => p.Name is "name" or "entries" or "items" or "entry" or "rows").Select(p => Text(p.Value))),
        _ => "",
    };

    private static JsonElement? Entries(EntityEnvelope e) =>
        e.Fields.ValueKind == JsonValueKind.Object && e.Fields.TryGetProperty("entries", out var entries) ? entries : null;

    [Theory]
    [InlineData("phb14", 61)]
    [InlineData("phb24", 124)]
    public async Task Every_use_count_rests_on_sentences_of_its_own_book(string book, int count)
    {
        var file = await LoadAsync(book);
        var text = file.Entities.ToDictionary(
            e => e.Id, e => Letters(e.CanonicalText + (Entries(e) is { } entries ? " " + Text(entries) : "")));

        file.FeatureUses.Should().HaveCount(count, "an entry must not get lost; change the number when one is added");
        file.FeatureUses.SelectMany(u => u.Sentences.Where(s => !text[u.EntityId].Contains(Letters(s))).Select(s => $"{u.Key}: {s}"))
            .Should().BeEmpty("a number that is not in our book is a guess");
    }

    [Theory]
    [InlineData("phb14")]
    [InlineData("phb24")]
    public async Task Every_class_feature_that_names_a_rest_has_an_entry_or_a_reason(string book)
    {
        var file = await LoadAsync(book);
        var sentences = file.FeatureUses.ToLookup(u => u.EntityId, u => u.Sentences.Select(Letters).ToList());

        var missing = new List<string>();
        foreach (var e in file.Entities.Where(e => e.Type is EntityType.Class or EntityType.Subclass))
        {
            if (Entries(e) is not { ValueKind: JsonValueKind.Array } entries) continue;
            foreach (var feature in entries.EnumerateArray().Where(f => f.ValueKind == JsonValueKind.Object))
            {
                var name = feature.TryGetProperty("name", out var n) ? n.GetString() ?? "" : "";
                var text = Text(feature);
                if (!Rest().IsMatch(text) || NoCounter.ContainsKey(name) || NoCounter.ContainsKey($"{e.Id} {name}")) continue;
                var letters = Letters(text);
                if (!sentences[e.Id].Any(use => use.Any(letters.Contains))) missing.Add($"{e.Id} {name}");
            }
        }

        missing.Should().BeEmpty("a limited feature must not go unnoticed");
    }

    // The entries were written by hand: a file the app writes again must show no other difference.
    [Theory]
    [InlineData("phb14")]
    [InlineData("phb24")]
    public async Task The_list_is_written_the_way_the_app_writes_it(string book)
    {
        const string start = "  \"featureUses\": ";
        var file = await LoadAsync(book);
        var onDisk = await File.ReadAllTextAsync(PathOf(book), TestContext.Current.CancellationToken);
        var written = JsonSerializer.Serialize(file with { Entities = [], Tables = [], ChoiceSets = [] }, CanonicalJson.WriteOptions);

        onDisk[onDisk.IndexOf(start, StringComparison.Ordinal)..].Should().Be(written[written.IndexOf(start, StringComparison.Ordinal)..]);
    }
}
