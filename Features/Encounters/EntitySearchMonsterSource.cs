using System.Globalization;
using System.Text.Json;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Retrieval.Entities;

namespace DndMcpAICsharpFun.Features.Encounters;

/// <summary>
/// Production <see cref="IEncounterMonsterSource"/>: retrieves monster candidates from the
/// structured entity store via <see cref="IEntityRetrievalService"/>.
/// </summary>
/// <remarks>
/// Uses <see cref="IEntityRetrievalService.SearchDiagnosticAsync"/> rather than
/// <c>SearchAsync</c>: <see cref="EntitySearchResult"/> (the plain search result) carries no CR —
/// only <see cref="EntityDiagnosticResult"/> exposes the entity's raw <c>Fields</c> JSON, which is
/// where CR lives. Results with no usable CR (missing/unparseable) are skipped rather than thrown.
/// </remarks>
public sealed class EntitySearchMonsterSource(IEntityRetrievalService search) : IEncounterMonsterSource
{
    /// <summary>Every monster of the edition (the structured filter lists them all, no semantic top-K), CR 0 to 30.</summary>
    public async Task<IReadOnlyList<MonsterRef>> ListAllAsync(DndVersion ed, CancellationToken ct)
    {
        var query = new EntitySearchQuery(
            QueryText: "monster", Type: EntityType.Monster, SourceBook: null, Edition: ed.ToString(), BookType: null,
            SettingTag: null, Keyword: null, CrNumericLte: 30, CrNumericGte: 0, SpellLevel: null, DamageType: null, TopK: 5000);
        var monsters = new List<MonsterRef>();
        foreach (var e in await search.ListFullAsync(query, ct))
        {
            if (!MonsterCr.TryRead(e.Fields, out var cr)) continue;
            int xp;
            try { xp = EncounterMath.CrToXp(cr); }
            catch (ArgumentOutOfRangeException) { continue; }
            var initMod = MonsterDex.TryReadModifier(e.Fields, out var m) ? m : 0;
            MonsterHp.TryRead(e.Fields, out var avgHp, out var hpFormula);
            int? ac = MonsterAc.TryRead(e.Fields, out var acValue) ? acValue : null;
            monsters.Add(new MonsterRef(e.Id, e.Name, cr, xp, initMod, avgHp, hpFormula, ac, MonsterEnvironments.Read(e.Fields), MonsterTypes.Read(e.Fields)));
        }
        return monsters;
    }

    public async Task<IReadOnlyList<MonsterRef>> FindAsync(
        DndVersion ed,
        double crGte,
        double crLte,
        string? theme,
        bool srdOnly,
        int limit,
        CancellationToken ct,
        string? environment = null)
    {
        var withEnvironment = !string.IsNullOrWhiteSpace(environment);
        var themed = !string.IsNullOrWhiteSpace(theme);
        var query = new EntitySearchQuery(
            QueryText: themed ? theme!.Trim() : "monster",
            Type: EntityType.Monster,
            SourceBook: null,
            Edition: ed.ToString(),
            BookType: null,
            SettingTag: null,
            Keyword: null,
            CrNumericLte: crLte,
            CrNumericGte: crGte,
            SpellLevel: null,
            DamageType: null,
            TopK: limit,
            Srd: srdOnly ? true : null);

        // A themed search lists every monster in the CR band by payload filter (no embedding, so no semantic
        // TopK cap) and matches the theme app-side; the unthemed search stays a semantic top-K.
        // An asked environment is matched app-side too, so the whole CR band is listed (not a semantic top-K) and
        // the filter runs before the limit.
        IEnumerable<(string Id, string Name, JsonElement Fields)> candidates = themed || withEnvironment
            ? (await search.ListFullAsync(query, ct)).Select(e => (e.Id, e.Name, e.Fields))
            : (await search.SearchDiagnosticAsync(query, ct)).Select(h => (h.Id, h.Name, h.Fields));

        var monsters = new List<MonsterRef>();
        foreach (var (id, name, fields) in candidates)
        {
            if (themed && !MonsterTheme.ThemeMatches(theme!, name, fields))
                continue; // theme is matched app-side: monsters carry no keywords to filter on

            if (withEnvironment
                && !MonsterEnvironments.Read(fields).Any(e => e.Equals(environment!.Trim(), StringComparison.OrdinalIgnoreCase)))
                continue; // not in the asked environment: dropped before the limit counts it

            if (monsters.Count >= limit)
                break;

            if (!MonsterCr.TryRead(fields, out var cr))
                continue; // no usable CR on this entity — skip rather than fail the whole search

            int xp;
            try
            {
                xp = EncounterMath.CrToXp(cr);
            }
            catch (ArgumentOutOfRangeException)
            {
                continue; // CR outside the standard 0..30 table — skip rather than throw mid-search
            }

            var initMod = MonsterDex.TryReadModifier(fields, out var m) ? m : 0;
            MonsterHp.TryRead(fields, out var avgHp, out var hpFormula);
            int? ac = MonsterAc.TryRead(fields, out var acValue) ? acValue : null;
            monsters.Add(new MonsterRef(id, name, cr, xp, initMod, avgHp, hpFormula, ac, MonsterEnvironments.Read(fields), MonsterTypes.Read(fields)));
        }

        return monsters;
    }
}

/// <summary>
/// App-side encounter theme match: any theme word (3+ letters, singular or as typed) that starts a word in the
/// monster's name, creature type or type tags, case-insensitive. <c>Fields.type</c> is either a plain string or <c>{"type":..., "tags":[...]}</c>.
/// </summary>
internal static class MonsterTheme
{
    public static bool ThemeMatches(string theme, string name, JsonElement fields)
    {
        var words = ThemeWords(theme);
        if (words.Count == 0)
            return true; // no word of 3+ letters: counts as no theme

        foreach (var text in Texts(name, fields))
            if (words.Any(w => StartsAWord(text, w)))
                return true;
        return false;
    }

    /// <summary>Words of 3+ letters, each in its singular form and unchanged ("wolves" gives wolf and wolves).</summary>
    private static List<string> ThemeWords(string theme)
    {
        var words = new List<string>();
        foreach (var raw in theme.Split(
                     [.. theme.Where(c => !char.IsLetter(c)).Distinct()], StringSplitOptions.RemoveEmptyEntries))
        {
            if (raw.Length < 3)
                continue;
            words.Add(raw);
            var singular = Singular(raw);
            if (!string.Equals(singular, raw, StringComparison.OrdinalIgnoreCase))
                words.Add(singular);
        }
        return words;
    }

    private static string Singular(string w)
    {
        if (w.EndsWith("ies", StringComparison.OrdinalIgnoreCase) && w.Length > 3)
            return w[..^3] + "y";
        if (w.EndsWith("ves", StringComparison.OrdinalIgnoreCase) && w.Length > 3)
            return w[..^3] + "f";
        if (w.Length > 3 && w.EndsWith('s'))
            return w[..^1];
        return w;
    }

    /// <summary>True when <paramref name="word"/> occurs at the start of a word in <paramref name="text"/>.</summary>
    private static bool StartsAWord(string text, string word)
    {
        var from = 0;
        while (from <= text.Length - word.Length)
        {
            var i = text.IndexOf(word, from, StringComparison.OrdinalIgnoreCase);
            if (i < 0)
                return false;
            if (i == 0 || !char.IsLetter(text[i - 1]))
                return true;
            from = i + 1;
        }
        return false;
    }

    private static IEnumerable<string> Texts(string name, JsonElement fields)
    {
        yield return name;
        if (fields.ValueKind != JsonValueKind.Object || !fields.TryGetProperty("type", out var type))
            yield break;

        if (type.ValueKind == JsonValueKind.String)
        {
            yield return type.GetString() ?? "";
        }
        else if (type.ValueKind == JsonValueKind.Object)
        {
            if (type.TryGetProperty("type", out var inner) && inner.ValueKind == JsonValueKind.String)
                yield return inner.GetString() ?? "";
            if (type.TryGetProperty("tags", out var tags) && tags.ValueKind == JsonValueKind.Array)
                foreach (var tag in tags.EnumerateArray())
                    if (tag.ValueKind == JsonValueKind.String)
                        yield return tag.GetString() ?? "";
        }
    }
}

/// <summary>
/// Shared CR-from-entity-fields parsing, mirroring how <c>QdrantEntityVectorStore</c> flattens the
/// same "cr" field into the indexed <c>cr_numeric</c> payload at ingestion time, so the encounter
/// surface reads CR the same way the index itself does.
/// </summary>
internal static class MonsterCr
{
    public static bool TryRead(JsonElement fields, out double cr)
    {
        cr = 0;
        if (fields.ValueKind != JsonValueKind.Object || !fields.TryGetProperty("cr", out var crEl))
            return false;

        if (crEl.ValueKind == JsonValueKind.String)
            return TryParse(crEl.GetString(), out cr);

        if (crEl.ValueKind == JsonValueKind.Object && crEl.TryGetProperty("cr", out var inner))
            return TryParse(inner.GetString(), out cr);

        return false;
    }

    private static bool TryParse(string? cr, out double value)
    {
        switch (cr)
        {
            case "1/8": value = 0.125; return true;
            case "1/4": value = 0.25; return true;
            case "1/2": value = 0.5; return true;
        }

        return double.TryParse(cr, NumberStyles.Any, CultureInfo.InvariantCulture, out value);
    }
}


/// <summary>
/// Reads a monster's Dexterity ability score from its entity fields (<c>MonsterFields.dex</c>) and
/// derives the D&D initiative modifier <c>floor((dex-10)/2)</c>. Returns false when no usable dex is
/// present (caller defaults the modifier to 0).
/// </summary>
internal static class MonsterDex
{
    public static bool TryReadModifier(JsonElement fields, out int modifier)
    {
        modifier = 0;
        if (fields.ValueKind != JsonValueKind.Object || !fields.TryGetProperty("dex", out var dexEl))
            return false;

        int dex;
        if (dexEl.ValueKind == JsonValueKind.Number && dexEl.TryGetInt32(out dex))
        {
            // ok
        }
        else if (dexEl.ValueKind == JsonValueKind.String && int.TryParse(dexEl.GetString(), out dex))
        {
            // ok
        }
        else
        {
            return false;
        }

        modifier = (int)Math.Floor((dex - 10) / 2.0);
        return true;
    }
}

/// <summary>Reads a monster's HP from its entity fields (<c>MonsterFields.hp.average</c> + optional
/// <c>hp.formula</c>). Returns false when no usable average is present (caller defaults to 0).</summary>
internal static class MonsterHp
{
    public static bool TryRead(JsonElement fields, out int average, out string? formula)
    {
        average = 0;
        formula = null;
        if (fields.ValueKind != JsonValueKind.Object
            || !fields.TryGetProperty("hp", out var hpEl) || hpEl.ValueKind != JsonValueKind.Object)
            return false;
        if (!hpEl.TryGetProperty("average", out var avgEl)
            || avgEl.ValueKind != JsonValueKind.Number || !avgEl.TryGetInt32(out average))
            return false;
        if (hpEl.TryGetProperty("formula", out var fEl) && fEl.ValueKind == JsonValueKind.String)
            formula = fEl.GetString();
        return true;
    }
}

/// <summary>Reads a monster's environments from its entity fields (<c>environment</c>, a list of strings);
/// empty when missing or not a list.</summary>
/// <summary>Reads a monster's creature type from its entity fields (<c>type</c> is a string or <c>{"type":..., "tags":[...]}</c>),
/// lowercase; null when it names none (a <c>{"choose":[...]}</c> type has no single answer).</summary>
internal static class MonsterTypes
{
    public static string? Read(JsonElement fields)
    {
        if (fields.ValueKind != JsonValueKind.Object || !fields.TryGetProperty("type", out var type)) return null;
        var text = type.ValueKind switch
        {
            JsonValueKind.String => type.GetString(),
            JsonValueKind.Object when type.TryGetProperty("type", out var inner) && inner.ValueKind == JsonValueKind.String => inner.GetString(),
            _ => null,
        };
        return string.IsNullOrWhiteSpace(text) ? null : text.Trim().ToLowerInvariant();
    }
}

internal static class MonsterEnvironments
{
    public static IReadOnlyList<string> Read(JsonElement fields)
    {
        if (fields.ValueKind != JsonValueKind.Object
            || !fields.TryGetProperty("environment", out var list) || list.ValueKind != JsonValueKind.Array)
            return [];
        return [.. list.EnumerateArray()
            .Where(e => e.ValueKind == JsonValueKind.String && !string.IsNullOrWhiteSpace(e.GetString()))
            .Select(e => e.GetString()!)];
    }
}

/// <summary>Reads a monster's armor class from its entity fields (<c>ac</c> is a list whose first entry is a
/// number or an object with an <c>ac</c> number). Returns false when none is usable.</summary>
internal static class MonsterAc
{
    public static bool TryRead(JsonElement fields, out int ac)
    {
        ac = 0;
        if (fields.ValueKind != JsonValueKind.Object
            || !fields.TryGetProperty("ac", out var list) || list.ValueKind != JsonValueKind.Array
            || list.GetArrayLength() == 0)
            return false;
        var first = list[0];
        if (first.ValueKind == JsonValueKind.Object && !first.TryGetProperty("ac", out first))
            return false;
        return first.ValueKind == JsonValueKind.Number && first.TryGetInt32(out ac);
    }
}