using System.Globalization;
using System.Text.Json;

using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Entities.CanonicalText;
using DndMcpAICsharpFun.Features.Retrieval;

namespace DndMcpAICsharpFun.Features.Chat;

/// <summary>
/// Turns a stored entry into the values a chat card shows. Every value comes from the stored fields; a missing,
/// empty or unexpectedly shaped one is left out, never guessed. The type-specific parts are in the partial files.
/// </summary>
public static partial class EntryCardBuilder
{
    private const int MaxFacts = 3;

    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    private static readonly string[] NestedKeys =
        ["headerEntries", "entry", "entries", "items", "colLabels", "rows", "footerEntries"];

    /// <summary>The card for an entry, or null when its type has no card or the entry has nothing to show.</summary>
    public static EntryCard? Build(EntityEnvelope e)
    {
        if (!ChatCards.HasCard(e.Type)) return null;
        var fields = e.Fields.ValueKind == JsonValueKind.Object ? e.Fields : default;
        var parts = e.Type switch
        {
            EntityType.Monster => MonsterParts(fields),
            EntityType.Spell => SpellParts(fields),
            EntityType.MagicItem => MagicItemParts(fields),
            EntityType.Weapon => WeaponParts(fields),
            EntityType.Armor => ArmorParts(fields),
            _ => ItemParts(fields),
        };
        if (parts.Facts.Count == 0 && parts.Abilities.Count == 0 && parts.Details.Count == 0 && parts.Sections.Count == 0)
            return null;
        var key = BookCatalog.ResolveKey(e.SourceBook);
        var page = key is null ? null : BookCatalog.PrintedPage(key, e.Page);
        var source = key is not null && page is { } p ? new ChatSource(key, p) : null;
        return new EntryCard(e.Id, e.Name, parts.Kind, [.. parts.Facts.Take(MaxFacts)], parts.Abilities, parts.Details,
            parts.Sections, source);
    }

    private sealed class Parts(string kind)
    {
        public string Kind { get; set; } = kind;
        public List<CardFact> Facts { get; } = [];
        public List<CardAbility> Abilities { get; } = [];
        public List<CardFact> Details { get; } = [];
        public List<CardSection> Sections { get; } = [];

        public void Fact(string label, string? value)
        {
            if (!string.IsNullOrWhiteSpace(value)) Facts.Add(new CardFact(label, value));
        }

        public void Detail(string label, string? value)
        {
            if (!string.IsNullOrWhiteSpace(value)) Details.Add(new CardFact(label, value));
        }

        /// <summary>Adds a section unless it is empty; a block named like its section drops the name.</summary>
        public void Section(string? title, IEnumerable<CardBlock> blocks)
        {
            var list = blocks
                .Select(b => title is not null && string.Equals(b.Name, title, StringComparison.OrdinalIgnoreCase)
                    ? b with { Name = null } : b)
                .ToList();
            if (list.Count > 0) Sections.Add(new CardSection(title, list));
        }
    }

    // ---- reading stored values; each checks the JSON kind first, since the Get/TryGet calls throw on the wrong one ----

    private static JsonElement? Prop(JsonElement o, string key) =>
        o.ValueKind == JsonValueKind.Object && o.TryGetProperty(key, out var v)
            && v.ValueKind is not (JsonValueKind.Null or JsonValueKind.Undefined) ? v : null;

    private static string? Str(JsonElement o, string key) =>
        Prop(o, key) is { ValueKind: JsonValueKind.String } v && v.GetString()?.Trim() is { Length: > 0 } s ? s : null;

    private static int? Int(JsonElement o, string key) =>
        Prop(o, key) is { ValueKind: JsonValueKind.Number } v && v.TryGetInt32(out var n) ? n : null;

    private static bool Flag(JsonElement o, string key) =>
        Prop(o, key) is { ValueKind: JsonValueKind.True };

    /// <summary>A number or string value as text ("5", "3d10"); null for anything else.</summary>
    private static string? Text(JsonElement o, string key) =>
        Prop(o, key) is { } v
            ? v.ValueKind switch
            {
                JsonValueKind.String => v.GetString()?.Trim() is { Length: > 0 } s ? s : null,
                JsonValueKind.Number => v.GetRawText(),
                _ => null,
            }
            : null;

    private static IEnumerable<JsonElement> Items(JsonElement o, string key) =>
        Prop(o, key) is { ValueKind: JsonValueKind.Array } v ? v.EnumerateArray() : [];

    private static IEnumerable<string> Strings(JsonElement o, string key) =>
        Items(o, key).Where(i => i.ValueKind == JsonValueKind.String).Select(i => i.GetString()!.Trim())
            .Where(s => s.Length > 0);

    /// <summary>Without any "|BOOK" suffix.</summary>
    private static string Code(string s) => s.Split('|')[0].Trim();

    private static string Capital(string s) => s.Length == 0 ? s : char.ToUpperInvariant(s[0]) + s[1..];

    private static string Signed(int n) => n >= 0 ? "+" + n.ToString(Inv) : n.ToString(Inv);

    // ---- cost and weight, shared by the gear ----

    /// <summary>Cost is stored in copper: whole hundreds are gp, whole tens sp, else cp.</summary>
    private static string? Cost(JsonElement f)
    {
        if (Prop(f, "value") is not { ValueKind: JsonValueKind.Number } v || !v.TryGetInt64(out var cp) || cp <= 0) return null;
        return cp % 100 == 0 ? $"{(cp / 100).ToString(Inv)} gp"
            : cp % 10 == 0 ? $"{(cp / 10).ToString(Inv)} sp"
            : $"{cp.ToString(Inv)} cp";
    }

    private static string? Weight(JsonElement f) =>
        Prop(f, "weight") is { ValueKind: JsonValueKind.Number } v && v.TryGetDouble(out var lb) && lb > 0
            ? $"{lb.ToString("0.##", Inv)} lb." : null;

    // ---- the text of an entry list ----

    /// <summary>
    /// A string is one block; an object with a name is a block of that name; a list is one block per item, each
    /// starting with a bullet. Tags are stripped. A single value stands in for a list of one.
    /// </summary>
    private static List<CardBlock> Blocks(JsonElement? entries)
    {
        var blocks = new List<CardBlock>();
        if (entries is not { } e) return blocks;
        if (e.ValueKind == JsonValueKind.Array)
            foreach (var item in e.EnumerateArray()) AddBlock(blocks, item);
        else
            AddBlock(blocks, e);
        return blocks;
    }

    private static void AddBlock(List<CardBlock> blocks, JsonElement item)
    {
        switch (item.ValueKind)
        {
            case JsonValueKind.Object when Str(item, "type") == "list" && Prop(item, "items") is { ValueKind: JsonValueKind.Array } list:
                foreach (var li in list.EnumerateArray())
                    if (RendererHelpers.EntriesText([li]) is { Length: > 0 } t) blocks.Add(new CardBlock(null, "• " + t));
                break;
            case JsonValueKind.Object when Str(item, "name") is { } name:
                blocks.Add(new CardBlock(name, NestedText(item)));
                break;
            default:
                if (RendererHelpers.EntriesText([item]) is { Length: > 0 } text) blocks.Add(new CardBlock(null, text));
                break;
        }
    }

    private static string NestedText(JsonElement obj) =>
        string.Join(' ', NestedKeys.Select(k => Prop(obj, k)).OfType<JsonElement>()
            .Select(v => RendererHelpers.EntriesText([v])).Where(t => t.Length > 0));
}