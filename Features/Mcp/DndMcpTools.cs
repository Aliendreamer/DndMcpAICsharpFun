using System.ComponentModel;
using System.Text.Json;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Chat;
using DndMcpAICsharpFun.Features.Entities.CanonicalText;
using DndMcpAICsharpFun.Features.Retrieval;
using DndMcpAICsharpFun.Features.Retrieval.Entities;

using ModelContextProtocol.Server;

namespace DndMcpAICsharpFun.Features.Mcp;

[McpServerToolType]
public sealed class DndMcpTools(
    IRagRetrievalService ragService,
    IEntityRetrievalService entityService,
    IFusedRetrievalService fusedService,
    NamedEntityLookup? lookup = null)
{
    // A model reads this, not a browser: "1d6 + 4" must not arrive as "1d6 + 4".
    private static readonly JsonSerializerOptions _json = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    [McpServerTool, Description(
        "Search D&D rules, lore, and narrative text using semantic similarity. " +
        "Use for rules lookups, how-does-X-work questions, and prose descriptions.")]
    public async Task<string> search_lore(
        [Description("Natural language question or keyword")] string query,
        [Description("Maximum number of results (default 5)")] int topK = 5,
        [Description("Set by the app; leave empty.")] string? edition = null,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(query))
            return "Error: query must not be empty.";

        var preferred = EditionOrder.Parse(edition);
        var fetched = await ragService.SearchAsync(
            new RetrievalQuery(query, TopK: preferred is null ? topK : topK + ExtraCandidates), ct);
        IReadOnlyList<RetrievalResult> results = fetched.ToList();
        if (preferred is { } want)
            results = EditionOrder.Prefer(results, want, r => BookCatalog.EditionOf(r.Metadata.SourceBook), _ => false, topK);

        return results.Count == 0
            ? "No lore results found."
            : JsonSerializer.Serialize(results.Select(r => new
            {
                title = r.Metadata.SectionTitle ?? r.Metadata.Chapter,
                text = EditionOrder.Tag(BookCatalog.EditionOf(r.Metadata.SourceBook), r.Text),
                sourceBook = r.Metadata.SourceBook,
                book = BookCatalog.Title(r.Metadata.SourceBook),
                page = BookCatalog.PrintedPage(r.Metadata.SourceBook, r.Metadata.PageNumber),
                category = r.Metadata.Category.ToString(),
                score = r.Score
            }), _json);
    }

    [McpServerTool, Description(
        "Search structured D&D entities: spells, monsters, classes, subclasses, items, feats, races, and more. " +
        "Use for stat lookups, finding entities by type, or filtering by CR, spell level, or keywords. " +
        "The first results carry their text; a text ending in … is cut — get_entity returns it whole. " +
        "A long text may list its numbered parts; get_entity with that part number returns the part.")]
    public async Task<string> search_entities(
        [Description("Search text — entity name or description")] string query,
        [Description("Entity type: Spell, Monster, Class, Subclass, Race, Subrace, Background, Feat, " +
                     "Weapon, Armor, Item (any item, magic items too), MagicItem, Trap, God, Plane, Faction, Location, " +
                     "Condition, Lore, Rule, DiseasePoison, VehicleMount, BastionFacility")]
        string? type = null,
        [Description("Trait tag keyword e.g. Amphibious, Pack Tactics, Undead Fortitude")] string? keyword = null,
        [Description("Maximum challenge rating inclusive (for monsters)")] double? crMax = null,
        [Description("Spell level 0–9 (for spells)")] int? spellLevel = null,
        [Description("Number of results (default 6)")] int topK = 6,
        [Description("Only this book, when the question names one: a key (MM, MTF) or the book's name")]
        string? sourceBook = null,
        [Description("Set by the app; leave empty.")] string? edition = null,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(query))
            return "Error: query must not be empty.";

        var preferred = EditionOrder.Parse(edition);
        var entityType = Enum.TryParse<EntityType>(type, out var t) ? t : (EntityType?)null;
        var bookKey = BookCatalog.ResolveKey(sourceBook);

        // One result is too few: the model asked topK 1 for Niv-Mizzet and got his lore entry, not the stat block.
        topK = Math.Max(topK, MinEntityResults);
        var fetch = preferred is null ? topK : topK + ExtraCandidates;

        // Class and Subclass entries are long texts with the features as headed sections: fetched once each, only
        // when the query has a phrase that could be a feature name.
        // A fragment that starts or ends on a small word ("flurry of") is no feature name.
        var phrases = NamedEntityLookup.Phrases(query).Where(FeatureSections.IsFeaturePhrase).ToList();
        var entries = new Dictionary<string, string?>(StringComparer.Ordinal);
        async Task<string?> EntryText(EntitySearchResult r)
        {
            if (r.Type is not (EntityType.Class or EntityType.Subclass) || phrases.Count == 0) return null;
            if (!entries.TryGetValue(r.Id, out var text))
                entries[r.Id] = text = (await entityService.GetByIdAsync(r.Id, ct))?.Envelope.CanonicalText;
            return text;
        }
        // The section of the longest query phrase the entry heads, with that phrase's length.
        async Task<(string Section, int Length)?> FeatureOf(EntitySearchResult r)
        {
            var text = await EntryText(r);
            if (text is null) return null;
            foreach (var p in phrases)
                if (FeatureSections.Section(text, p) is { } section) return (section, p.Length);
            return null;
        }
        async Task<bool> HasNamed(IList<EntitySearchResult> hits)
        {
            foreach (var r in hits)
                if (NamedIn(query, r.Name) || await FeatureOf(r) is not null) return true;
            return false;
        }

        var results = await SearchEntitiesAsync(entityType, bookKey, keyword, crMax, spellLevel);
        // The type, book, keyword, CR and level are the model's guesses (Disintegrate as 7th level, the Samurai in
        // SCAG, Aura of Protection as a Spell): when they hide the entity or feature the query names, search without them.
        var guessed = entityType is not null || bookKey is not null || keyword is not null || crMax is not null || spellLevel is not null;
        if (guessed && !await HasNamed(results))
        {
            var open = await SearchEntitiesAsync(null, null, null, null, null);
            if (results.Count == 0 || await HasNamed(open))
                results = open;
        }

        if (results.Count == 0)
            return "No entities found.";

        if (preferred is { } want)
            results = EditionOrder.Prefer(results.ToList(), want, EditionOfHit, r => r.Type == EntityType.Lore, topK).ToList();

        // The class or subclass that heads a feature the query names may be missing from the search (the vector
        // search read "Divine Smite" as the spell, or found only the other edition's paladin): the lookup knows
        // every entry, so the best one (the chat's edition first, the longest phrase first) is fetched and joins.
        var added = false;
        if (lookup is not null && phrases.Count > 0)
        {
            var heads = (await lookup.FindMatchesAsync(query, null, ct, oneWordHeadings: false))
                .Where(m => m.Heading is not null && m.Id.Split('.') is [_, "class" or "subclass", ..]).ToList();
            var best = heads
                .OrderByDescending(m => m.Rank)
                .ThenBy(m => preferred is { } p && NamedEntityBackstopChatClient.EditionOfId(m.Id) is { } e && e != p ? 1 : 0)
                .FirstOrDefault();
            if (best is not null && results.All(r => r.Id != best.Id)
                && (await entityService.GetByIdAsync(best.Id, ct))?.Envelope is { } env)
            {
                entries[env.Id] = env.CanonicalText;
                results = [new EntitySearchResult(env.Id, env.Type, env.Name, env.SourceBook, env.Edition, env.Page,
                    env.SettingTags, "", 1f), .. results];
                added = true;
            }
        }

        // A Class or Subclass that heads a feature the query names goes first with that feature's section as its
        // text: the longest phrase it heads first, then the chat's edition, then the search's order.
        var sections = new Dictionary<string, (string Text, int Length)>(StringComparer.Ordinal);
        foreach (var r in results)
            if (await FeatureOf(r) is { } feature)
                sections[r.Id] = (r.Type == EntityType.Class ? WithOpening(await EntryText(r), feature.Section) : feature.Section, feature.Length);
        if (sections.Count > 0)
            results = results.Where(r => sections.ContainsKey(r.Id))
                .OrderByDescending(r => sections[r.Id].Length)
                .ThenBy(r => preferred is { } p && EditionOfHit(r) is { } e && e != p ? 1 : 0)
                .Concat(results.Where(r => !sections.ContainsKey(r.Id))).ToList();
        if (added && results.Count > topK) results = results.Take(topK).ToList();

        return SerializeEntityHits(results, sections.ToDictionary(kv => kv.Key, kv => kv.Value.Text, StringComparer.Ordinal));

        Task<IList<EntitySearchResult>> SearchEntitiesAsync(EntityType? kind, string? book, string? tag, double? cr, int? level) =>
            entityService.SearchAsync(
                new EntitySearchQuery(
                    QueryText: query,
                    Type: kind,
                    SourceBook: book,
                    Edition: null,
                    BookType: null,
                    SettingTag: null,
                    Keyword: tag,
                    CrNumericLte: cr,
                    CrNumericGte: null,
                    SpellLevel: level,
                    DamageType: null,
                    TopK: fetch), ct);
    }

    /// <summary>
    /// A class's feature section behind the entry's opening part: the header and level table hold the per-level numbers
    /// (the Sneak Attack dice) the section only names. A section that starts within the opening part extends it instead.
    /// </summary>
    private static string WithOpening(string? entry, string section)
    {
        if (entry is null) return section;
        var at = entry.IndexOf(section, StringComparison.Ordinal);
        if (at < 0 || LevelTable(entry) is not { } table) return section;
        var (ts, te) = table;
        var end = at + section.Length;
        if (at < te && end > ts) return entry[Math.Min(at, ts)..Math.Max(end, te)];
        return at >= te ? $"{entry[ts..te].TrimEnd()}\n…\n{section}" : $"{section}\n…\n{entry[ts..te].TrimEnd()}";
    }

    // The class level table: from its header ("Proficiency [Sneak] Level Bonus …", on lines or run together) through the
    // 20th-level row, else 2000 characters. It holds the per-level numbers (the Sneak Attack dice) a feature section only names.
    private static readonly System.Text.RegularExpressions.Regex TableHeader = new(
        @"\bProficiency\b(?:\s+\p{L}+){0,4}?\s+Level\s+Bonus\b", System.Text.RegularExpressions.RegexOptions.CultureInvariant);
    private static readonly System.Text.RegularExpressions.Regex LastRow = new(
        @"(?<=^|\s)20(?:th)?\s+\+\d+\b", System.Text.RegularExpressions.RegexOptions.CultureInvariant | System.Text.RegularExpressions.RegexOptions.Multiline);

    private static (int Start, int End)? LevelTable(string entry)
    {
        var header = TableHeader.Match(entry);
        if (!header.Success) return null;
        var start = header.Index;
        var cap = Math.Min(entry.Length, start + 2000);
        var last = LastRow.Match(entry, header.Index + header.Length);
        if (!last.Success || last.Index >= start + 2500) return (start, cap);
        // The row runs to its line end; with the line breaks lost, to the next sentence end or 60 characters.
        var nl = entry.IndexOf('\n', last.Index + last.Length);
        var row = last.Index + last.Length;
        var stop = Math.Min(entry.Length, row + 150);
        var end = nl >= 0 && nl < stop ? nl : entry.IndexOf(". ", row, stop - row, StringComparison.Ordinal) is var dot and >= 0 ? dot + 1 : Math.Min(entry.Length, row + 60);
        return (start, end);
    }

    private const int MinEntityResults = 3;
    private const int ExtraCandidates = 6;

    private static DndVersion? EditionOfHit(EntitySearchResult r) =>
        EditionOrder.Parse(r.Edition) ?? BookCatalog.EditionOf(r.SourceBook);

    /// <summary>Whether the query names the entity, as whole words whatever the case or punctuation.</summary>
    private static bool NamedIn(string query, string name) =>
        $" {NamedEntityLookup.Normal(query)} ".Contains($" {NamedEntityLookup.Normal(name)} ", StringComparison.Ordinal);

    private static string SerializeEntityHits(IList<EntitySearchResult> results, IReadOnlyDictionary<string, string> sections) =>
        JsonSerializer.Serialize(results.Select(r => new
        {
            id = r.Id,
            name = r.Name,
            type = r.Type.ToString(),
            sourceBook = r.SourceBook,
            book = BookCatalog.Title(r.SourceBook),
            page = BookCatalog.PrintedPage(r.SourceBook, r.Page),
            edition = r.Edition,
            text = EditionOrder.Tag(EditionOfHit(r), sections.TryGetValue(r.Id, out var section) ? section : r.Snippet),
            parts = sections.ContainsKey(r.Id) ? null : r.Parts,
            score = r.Score
        }), _json);

    [McpServerTool, Description(
        "List the COMPLETE set of structured D&D entities matching filters — deterministic, not " +
        "similarity-ranked. Use for \"all/every/how many\" questions (e.g. all CR-5 monsters, all " +
        "level-3 fire spells). Returns compact rows {id,name,type,...} and the TRUE total (rows are " +
        "capped, with a truncation notice when there are more). For a semantic \"find me a ...\" use " +
        "search_entities; drill into any row's full detail with get_entity.")]
    public async Task<string> list_entities(
        [Description("Entity type: Spell, Monster, Class, Subclass, Race, Background, Feat, Item, " +
                     "MagicItem, Condition, God, and more")] string? type = null,
        [Description("Minimum challenge rating inclusive (for monsters)")] double? crMin = null,
        [Description("Maximum challenge rating inclusive (for monsters)")] double? crMax = null,
        [Description("Spell level 0–9 (for spells)")] int? spellLevel = null,
        [Description("Damage type e.g. fire, cold, acid")] string? damageType = null,
        [Description("Trait tag keyword e.g. Amphibious, Flying, Pack Tactics")] string? keyword = null,
        [Description("Source book key e.g. PHB, MM, XGE")] string? sourceBook = null,
        [Description("Only spells this class can learn, e.g. Wizard (forces type=Spell; combine with spellLevel)")]
        string? castableByClass = null,
        [Description("Max rows to return (default 50)")] int limit = 50,
        CancellationToken ct = default)
    {
        var entityType = Enum.TryParse<EntityType>(type, out var t) ? t : (EntityType?)null;
        var result = await entityService.ListAsync(
            new EntitySearchQuery(
                QueryText: string.Empty,
                Type: entityType,
                SourceBook: sourceBook,
                Edition: null,
                BookType: null,
                SettingTag: null,
                Keyword: keyword,
                CrNumericLte: crMax,
                CrNumericGte: crMin,
                SpellLevel: spellLevel,
                DamageType: damageType,
                TopK: limit,
                CastableByClass: castableByClass), limit, ct);

        return JsonSerializer.Serialize(new
        {
            total = result.Total,
            returned = result.Returned,
            truncated = result.Total > result.Returned,
            note = result.Total > result.Returned
                ? $"{result.Total} match; showing {result.Returned}. Add filters to narrow the set."
                : null,
            rows = result.Rows.Select(r => new
            {
                id = r.Id,
                name = EditionOrder.Tag(BookCatalog.EditionOf(r.SourceBook), r.Name),
                type = r.Type.ToString(),
                sourceBook = r.SourceBook,
                book = BookCatalog.Title(r.SourceBook),
                page = BookCatalog.PrintedPage(r.SourceBook, r.Page),
                cr = r.Cr,
                spellLevel = r.SpellLevel,
                damageType = r.DamageType,
            }),
        }, _json);
    }

    [McpServerTool, Description(
        "Fetch a single D&D entity by its canonical ID (e.g. 'phb.spell.fireball', " +
        "'tce.subclass.circle-of-spores'). Use after search_entities to get full details.")]
    public async Task<string> get_entity(
        [Description("Canonical entity ID from a previous search_entities result")] string id,
        [Description("Only this numbered part of a long text, from the result's parts list")] int? part = null,
        [Description("Only this named feature of a class or subclass text (e.g. 'Flurry of Blows'); the whole entry when it does not head it")] string? section = null,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(id))
            return "Error: id must not be empty.";

        var result = await entityService.GetByIdAsync(id, ct);
        if (result is null)
            return $"Entity not found: {id}";

        var e = result.Envelope;
        var tag = EditionOrder.Parse(e.Edition) ?? BookCatalog.EditionOf(e.SourceBook);
        // A blank or punctuation-only section names nothing; Section returns null for it too.
        if (!string.IsNullOrWhiteSpace(section) && section.Any(char.IsLetterOrDigit)
            && FeatureSections.Section(e.CanonicalText, section) is { } featureText)
            return JsonSerializer.Serialize(new
            {
                id = e.Id,
                name = e.Name,
                type = e.Type.ToString(),
                sourceBook = e.SourceBook,
                book = BookCatalog.Title(e.SourceBook),
                page = BookCatalog.PrintedPage(e.SourceBook, e.Page),
                edition = e.Edition,
                section,
                canonicalText = EditionOrder.Tag(tag, featureText),
            }, _json);
        if (part is { } n)
        {
            var text = EntityTextPieces.Part(e.CanonicalText, n);
            if (text is not null)
                return JsonSerializer.Serialize(new
                {
                    id = e.Id,
                    name = e.Name,
                    sourceBook = e.SourceBook,
                    book = BookCatalog.Title(e.SourceBook),
                    page = BookCatalog.PrintedPage(e.SourceBook, e.Page),
                    part = n,
                    canonicalText = EditionOrder.Tag(tag, text),
                }, _json);
        }
        return JsonSerializer.Serialize(new
        {
            id = e.Id,
            name = e.Name,
            type = e.Type.ToString(),
            sourceBook = e.SourceBook,
            book = BookCatalog.Title(e.SourceBook),
            page = BookCatalog.PrintedPage(e.SourceBook, e.Page),
            edition = e.Edition,
            canonicalText = EditionOrder.Tag(tag, e.CanonicalText),
            keywords = e.Keywords,
            srd = e.Srd,
            srd52 = e.Srd52,
            fields = e.Fields.ValueKind == JsonValueKind.Undefined ? (object?)null : e.Fields
        }, _json);
    }

    [McpServerTool, Description(
        "Fused cross-channel D&D search: embeds the query once, fetches candidate pools from both " +
        "prose passages (dnd_blocks) and structured entities (dnd_entities), reranks the combined " +
        "set with a cross-encoder, and returns the single best-ranked list across both sources. " +
        "Each result includes a 'source' field ('prose' or 'entity') so the caller knows its origin. " +
        "Prefer this tool when you need the most relevant context regardless of whether it is " +
        "rules-text or a structured entity.")]
    public async Task<string> search_dnd(
        [Description("Natural language question or keyword")] string query,
        [Description("Maximum number of results (default 5)")] int topK = 5,
        [Description("Set by the app; leave empty.")] string? edition = null,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(query))
            return "Error: query must not be empty.";

        var preferred = EditionOrder.Parse(edition);
        IReadOnlyList<FusedCandidate> results = await fusedService.SearchAsync(
            query, preferred is null ? topK : topK + ExtraCandidates, ct);
        if (preferred is { } want)
            results = EditionOrder.Prefer(results, want, r => BookCatalog.EditionOf(r.SourceBook), IsFusedLore, topK);

        return results.Count == 0
            ? "No results found."
            : JsonSerializer.Serialize(results.Select(r => new
            {
                source = r.Source,
                id = r.Id,
                title = r.Title,
                sourceBook = r.SourceBook,
                book = BookCatalog.Title(r.SourceBook),
                page = r.SourceBook is null ? null : BookCatalog.PrintedPage(r.SourceBook, r.Page),
                text = EditionOrder.Tag(BookCatalog.EditionOf(r.SourceBook), r.Text),
                score = r.Score
            }), _json);
    }

    /// <summary>A fused entity hit whose id's second segment is "lore" (e.g. xphb.lore.thay).</summary>
    internal static bool IsFusedLore(FusedCandidate r) =>
        r.Source == "entity" && r.Id.Split('.') is [_, var kind, ..] && kind == "lore";
}