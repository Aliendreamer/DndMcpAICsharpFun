using System.Text.Json;

using DndMcpAICsharpFun.Domain.Entities.Fields;
using DndMcpAICsharpFun.Features.Entities.CanonicalText;

namespace DndMcpAICsharpFun.Features.Chat;

public static partial class EntryCardBuilder
{
    private static readonly JsonSerializerOptions MonsterJson = new(JsonSerializerDefaults.Web);

    private static Parts MonsterParts(JsonElement fields)
    {
        var parts = new Parts("Monster");
        MonsterFields? m = null;
        if (fields.ValueKind == JsonValueKind.Object)
        {
            try { m = fields.Deserialize<MonsterFields>(MonsterJson); }
            catch (JsonException) { /* a shape the stat block does not take: the card keeps just the name */ }
        }
        if (m is null) return parts;

        var size = m.Size is { Count: > 0 } sizes ? string.Join(" or ", sizes.Select(RendererHelpers.MapSize)) : null;
        var type = MonsterCanonicalTextRenderer.ExtractTypeName(m.Type) is { } t && t != "unknown" ? t : null;
        var tags = m.Type is { } typeElement ? Strings(typeElement, "tags").Select(g => g.ToLowerInvariant()).ToList() : [];
        if (type is not null && tags.Count > 0) type += $" ({string.Join(", ", tags)})";
        parts.Kind = size is not null ? $"{size} {type}".TrimEnd() : type is not null ? Capital(type) : "Monster";

        parts.Fact("AC", m.Ac is { Count: > 0 } ac ? ArmorClasses(ac) : null);
        parts.Fact("HP", m.Hp is { } hp ? HitPoints(hp) : null);
        parts.Fact("Speed", Speed(m.Speed));

        var scores = new (string Label, int? Score)[]
            { ("STR", m.Str), ("DEX", m.Dex), ("CON", m.Con), ("INT", m.Int), ("WIS", m.Wis), ("CHA", m.Cha) };
        foreach (var (label, score) in scores)
            if (score is { } s) parts.Abilities.Add(new CardAbility(label, s, Signed((s - 10) >> 1)));

        parts.Detail("Alignment", m.Alignment is { Count: > 0 } al
            ? string.Join(' ', al.Select(a => MonsterCanonicalTextRenderer.AlignMap.TryGetValue(a, out var n) ? n : a)) : null);
        parts.Detail("Saving throws", string.Join(", ", NonBlank(MonsterCanonicalTextRenderer.KeyValues(m.Save)).Select(Capital)));
        parts.Detail("Skills", string.Join(", ", NonBlank(MonsterCanonicalTextRenderer.KeyValues(m.Skill)).Select(Capital)));
        parts.Detail("Vulnerabilities", string.Join("; ", NonBlank(MonsterCanonicalTextRenderer.DamageGroups(m.Vulnerable)).Select(Capital)));
        parts.Detail("Resistances", string.Join("; ", NonBlank(MonsterCanonicalTextRenderer.DamageGroups(m.Resist)).Select(Capital)));
        parts.Detail("Immunities", string.Join("; ", NonBlank(MonsterCanonicalTextRenderer.DamageGroups(m.Immune)).Select(Capital)));
        parts.Detail("Condition immunities", string.Join(", ", NonBlank(MonsterCanonicalTextRenderer.DamageGroups(m.ConditionImmune)).Select(Capital)));
        var senses = NonBlank(m.Senses ?? []).ToList();
        if (m.Passive is { } passive) senses.Add($"passive Perception {passive.ToString(Inv)}");
        parts.Detail("Senses", string.Join(", ", senses));
        parts.Detail("Languages", string.Join(", ", NonBlank(m.Languages ?? [])));
        parts.Detail("CR", ChallengeRating(m.Cr));

        parts.Section("Traits", MonsterBlocks(m.Trait));
        parts.Section("Actions", MonsterBlocks(m.Action));
        parts.Section("Bonus actions", MonsterBlocks(m.Bonus));
        parts.Section("Reactions", MonsterBlocks(m.Reaction));
        parts.Section("Legendary actions", HeaderBlocks(m.LegendaryHeader).Concat(MonsterBlocks(m.Legendary)));
        parts.Section("Spellcasting", MonsterCanonicalTextRenderer.SpellcastingBlocks(m).Select(s => new CardBlock(s.Name, s.Text)));
        parts.Section("Lair actions", HeaderBlocks(m.LairHeader).Concat(ListBlocks(m.Lair)));
        parts.Section("Variants", ListBlocks(m.Variant));
        return parts;
    }

    private static IEnumerable<string> NonBlank(IEnumerable<string> values) => values.Where(v => !string.IsNullOrWhiteSpace(v));

    private static string? ArmorClasses(IReadOnlyList<JsonElement> items)
    {
        var shown = items.Select(ArmorClass).Where(s => !string.IsNullOrWhiteSpace(s)).ToList();
        return shown.Count > 0 ? string.Join(", ", shown) : null;
    }

    private static string? ArmorClass(JsonElement ac)
    {
        if (ac.ValueKind == JsonValueKind.Number) return ac.TryGetInt32(out var n) ? n.ToString(Inv) : null;
        if (ac.ValueKind != JsonValueKind.Object) return null;
        if (Int(ac, "ac") is not { } value) return Str(ac, "special") is { } special ? RendererHelpers.StripTags(special) : null;
        var notes = Strings(ac, "from").ToList();
        if (Str(ac, "condition") is { } condition) notes.Add(condition);
        return notes.Count > 0 ? $"{value.ToString(Inv)} ({RendererHelpers.StripTags(string.Join(", ", notes))})" : value.ToString(Inv);
    }

    private static string? HitPoints(MonsterHp hp)
    {
        // A printed formula ("2 + your Intelligence modifier + ...") has no average; show it as printed.
        if (hp.Average is { } avg)
            return string.IsNullOrWhiteSpace(hp.Formula) ? avg.ToString(Inv) : $"{avg.ToString(Inv)} ({hp.Formula})";
        return string.IsNullOrWhiteSpace(hp.Special) ? null : hp.Special;
    }

    /// <summary>Walk first without its word, the other modes with theirs; a mode is a number or { number, condition }.</summary>
    private static string? Speed(JsonElement? speed)
    {
        if (speed is not { ValueKind: JsonValueKind.Object } s) return null;
        var hover = Flag(s, "canHover");
        var modes = s.EnumerateObject().Where(p => p.Name != "canHover").ToList();
        var shown = new List<string>();
        foreach (var mode in modes.OrderBy(p => p.Name == "walk" ? 0 : 1))
        {
            int? feet;
            string? condition = null;
            if (mode.Value.ValueKind == JsonValueKind.Number) feet = mode.Value.TryGetInt32(out var n) ? n : null;
            else if (mode.Value.ValueKind == JsonValueKind.Object)
            {
                feet = Int(mode.Value, "number");
                condition = Str(mode.Value, "condition");
            }
            else continue;
            if (feet is not { } ft) continue;
            if (condition is null && hover && mode.Name == "fly") condition = "hover";
            var text = $"{ft.ToString(Inv)} ft.";
            if (condition is not null) text += condition.StartsWith('(') ? " " + condition : $" ({condition})";
            shown.Add(mode.Name == "walk" ? text : $"{mode.Name} {text}");
        }
        return shown.Count > 0 ? string.Join(", ", shown) : null;
    }

    private static string? ChallengeRating(JsonElement? cr)
    {
        if (cr is not { } e) return null;
        var text = e.ValueKind == JsonValueKind.Number ? e.GetRawText() : MonsterCanonicalTextRenderer.ExtractCr(e);
        return string.IsNullOrWhiteSpace(text) || text == "?" ? null : text;
    }

    private static IEnumerable<CardBlock> MonsterBlocks(IReadOnlyList<MonsterBlock>? blocks) =>
        (blocks ?? []).Select(b => new CardBlock(string.IsNullOrWhiteSpace(b.Name) ? null : b.Name,
            RendererHelpers.EntriesText(b.Entries))).Where(b => b.Name is not null || b.Text.Length > 0);

    private static IEnumerable<CardBlock> HeaderBlocks(IReadOnlyList<string>? header) =>
        (header ?? []).Select(h => RendererHelpers.StripTags(h).Trim()).Where(h => h.Length > 0).Select(h => new CardBlock(null, h));

    /// <summary>Items that are plain text lines or named blocks.</summary>
    private static IEnumerable<CardBlock> ListBlocks(IReadOnlyList<JsonElement>? items)
    {
        var blocks = new List<CardBlock>();
        foreach (var item in items ?? []) AddBlock(blocks, item);
        return blocks;
    }
}