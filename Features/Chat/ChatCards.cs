using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Retrieval;

using Microsoft.Extensions.AI;

namespace DndMcpAICsharpFun.Features.Chat;

/// <summary>Picks the looked-up entries an answer shows as cards: the ones it names, three at most.</summary>
public static partial class ChatCards
{
    /// <summary>The <see cref="ChatMessage.AdditionalProperties"/> key holding a message's card entry ids.</summary>
    public const string CardsKey = "cards";

    public const int MaxCards = 3;

    private sealed record Entry(string? Id, string Name, EntityType? Type, DndVersion? Edition);

    private sealed record Mention(Entry? Entry, int Start, int Length);

    public static IReadOnlyList<string> Of(ChatMessage m) =>
        m.AdditionalProperties?.TryGetValue(CardsKey, out var v) == true && v is IReadOnlyList<string> l ? l : [];

    public static bool HasCard(EntityType type) =>
        type is EntityType.Monster or EntityType.Spell or EntityType.MagicItem
            or EntityType.Item or EntityType.Weapon or EntityType.Armor;

    public static IReadOnlyList<string> Pick(string? answer, IReadOnlyList<ToolCallTrace> toolCalls, DndVersion edition)
    {
        if (string.IsNullOrWhiteSpace(answer)) return [];
        var entries = new List<Entry>();
        foreach (var call in toolCalls)
        {
            if (call.Error is not null || string.IsNullOrWhiteSpace(call.Result)) continue;
            var fromCall = new List<Entry>();
            try
            {
                using var doc = JsonDocument.Parse(call.Result);
                var root = doc.RootElement;
                if (root.ValueKind == JsonValueKind.Array)
                {
                    foreach (var e in root.EnumerateArray()) Add(fromCall, e);
                }
                else if (root.ValueKind == JsonValueKind.Object && root.TryGetProperty("rows", out var rows)
                         && rows.ValueKind == JsonValueKind.Array)
                {
                    foreach (var e in rows.EnumerateArray()) Add(fromCall, e);
                }
                else if (root.ValueKind == JsonValueKind.Object && root.TryGetProperty("groups", out var groups)
                         && groups.ValueKind == JsonValueKind.Array)
                {
                    // a built encounter: its monsters are nested in groups[].monster
                    foreach (var g in groups.EnumerateArray())
                    {
                        if (g.ValueKind == JsonValueKind.Object && g.TryGetProperty("monster", out var monster))
                            Add(fromCall, monster, EntityType.Monster);
                    }
                }
                else
                {
                    Add(fromCall, root);
                }
                entries.AddRange(fromCall);
            }
            catch (Exception ex) when (ex is JsonException or InvalidOperationException or ArgumentException)
            {
                // plain text such as "No results found.", or text .NET cannot read (a lone surrogate): the call is skipped
            }
        }
        if (entries.Count == 0) return [];

        try
        {
            return PickFrom(answer, entries, edition);
        }
        catch (Exception ex) when (ex is InvalidOperationException or ArgumentException)
        {
            return [];
        }
    }

    private static IReadOnlyList<string> PickFrom(string answer, List<Entry> entries, DndVersion edition)
    {

        var words = Words(answer.Normalize(NormalizationForm.FormC));
        var wordText = words.Select(w => w.Value.ToLowerInvariant()).ToList();

        // Every looked-up name can shadow a shorter one; only a card entry can be picked, one per name:
        // the chat's edition first, else the first looked up.
        var byName = entries
            .GroupBy(e => string.Join(' ', Words(e.Name.Normalize(NormalizationForm.FormC)).Select(w => w.Value.ToLowerInvariant())))
            .Where(g => g.Key.Length > 0)
            .Select(g => (g.Key, Card: CardOf(g, edition)))
            .ToList();

        var found = new List<Mention>();
        foreach (var (key, card) in byName)
        {
            var parts = key.Split(' ');
            for (var i = 0; i + parts.Length <= wordText.Count; i++)
            {
                if (!Matches(wordText, i, parts)) continue;
                found.Add(new Mention(card, i, parts.Length));
            }
        }

        var counted = found
            .Where(m => m.Entry is not null && (m.Length > 1 || char.IsUpper(words[m.Start].Value[0])))
            .Where(m => !found.Any(o => o.Length > m.Length && o.Start <= m.Start && m.Start + m.Length <= o.Start + o.Length))
            .OrderBy(m => m.Start)
            .ToList();

        return [.. counted.Select(m => m.Entry!.Id!).Distinct().Take(MaxCards)];
    }

    /// <summary>
    /// The entry a name gets its card from: lore and rules never; of the others the chat's edition first, else the
    /// first looked up. When that one has no card (or no id) the name gets none: it is a different thing, such as a
    /// Background of the same name as a monster.
    /// </summary>
    private static Entry? CardOf(IEnumerable<Entry> sameName, DndVersion edition)
    {
        var winner = sameName
            .Where(e => e.Type is not (EntityType.Lore or EntityType.Rule))
            .OrderBy(e => e.Edition == edition ? 0 : 1)
            .FirstOrDefault();
        return winner is { Id: not null, Type: { } t } && HasCard(t) ? winner : null;
    }

    private static bool Matches(List<string> words, int at, string[] parts)
    {
        for (var j = 0; j < parts.Length; j++)
            if (words[at + j] != parts[j]) return false;
        return true;
    }

    private static List<Match> Words(string text) => [.. WordRx().Matches(text).Cast<Match>()];

    private static void Add(List<Entry> entries, JsonElement e, EntityType? defaultType = null)
    {
        if (e.ValueKind != JsonValueKind.Object) return;
        var name = Str(e, "name");
        if (string.IsNullOrWhiteSpace(name)) return;
        name = TagRx().Replace(name, "");
        EntityType? type = Str(e, "type") is { } t && Enum.TryParse<EntityType>(t, true, out var parsed) ? parsed : defaultType;
        var sourceBook = Str(e, "sourceBook");
        var edition = EditionOrder.Parse(Str(e, "edition")) ?? BookCatalog.EditionOf(sourceBook);
        var id = Str(e, "id");
        entries.Add(new Entry(string.IsNullOrWhiteSpace(id) ? null : id, name, type, edition));
    }

    private static string? Str(JsonElement e, string prop) =>
        e.TryGetProperty(prop, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;

    [GeneratedRegex(@"[\p{L}\p{N}]+")]
    private static partial Regex WordRx();

    [GeneratedRegex(@"^\s*\[(2014|2024)\]\s*")]
    private static partial Regex TagRx();
}