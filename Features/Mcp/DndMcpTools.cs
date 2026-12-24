using System.ComponentModel;
using System.Text.Json;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Chat;
using DndMcpAICsharpFun.Features.Entities.CanonicalText;
using DndMcpAICsharpFun.Features.Retrieval;
using DndMcpAICsharpFun.Features.Retrieval.Entities;
using DndMcpAICsharpFun.Features.Rules;

using ModelContextProtocol.Server;

namespace DndMcpAICsharpFun.Features.Mcp;

[McpServerToolType]
public sealed class DndMcpTools(
    IRagRetrievalService ragService,
    IEntityRetrievalService entityService,
    IFusedRetrievalService fusedService,
    NamedEntityLookup? lookup = null,
    McpRequestEdition? requestEdition = null,
    Microsoft.Extensions.Options.IOptions<RetrievalOptions>? retrieval = null)
{
    private int WholeMaxChars => retrieval?.Value.EntityWholeMaxChars ?? 14000;

    // A model reads this, not a browser: "1d6 + 4" must not arrive as "1d6 + 4".
    private const string UntaggedNote =
        "The entries carry no damage type or trait tags, so this list can't be filtered by them. It does NOT mean there " +
        "are none. List again without damageType and keyword, or use search_entities with the words in the query.";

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
        async Task<(string Section, int Length, string Phrase)?> FeatureOf(EntitySearchResult r)
        {
            var text = await EntryText(r);
            if (text is null) return null;
            foreach (var p in phrases)
                if (FeatureSections.Section(text, p) is { } section) return (section, p.Length, p);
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
        // The entries this search fetched by id (the vector search's own hits already carry the pieces its piece vectors chose).
        var fetchedById = new HashSet<string>(StringComparer.Ordinal);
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
                    env.SettingTags, "", 1f, RelatedLore: env.RelatedLore), .. results];
                added = true;
                fetchedById.Add(env.Id);
            }
        }

        // A Class or Subclass that heads a feature the query names goes first with that feature's section as its
        // text: the longest phrase it heads first, then the chat's edition, then the search's order.
        var sections = new Dictionary<string, (string Text, int Length)>(StringComparer.Ordinal);
        foreach (var r in results)
            if (await FeatureOf(r) is { } feature)
                sections[r.Id] = (r.Type == EntityType.Class ? WithLevelRows(await EntryText(r), feature.Phrase, feature.Section) : feature.Section, feature.Length);
        if (sections.Count > 0)
            results = results.Where(r => sections.ContainsKey(r.Id))
                .OrderByDescending(r => sections[r.Id].Length)
                .ThenBy(r => preferred is { } p && EditionOfHit(r) is { } e && e != p ? 1 : 0)
                .Concat(results.Where(r => !sections.ContainsKey(r.Id))).ToList();
        if (added && results.Count > topK) results = results.Take(topK).ToList();

        // The chat's edition answers the question: an other-edition hit whose same-named entry of the chat's edition
        // is missing from the results gets that entry placed ahead of it.
        var counterparts = new HashSet<string>(StringComparer.Ordinal);
        if (preferred is { } chat && lookup is not null)
        {
            var list = results.ToList();
            var fetches = 0;
            foreach (var hit in list.ToList())
            {
                if (fetches >= MaxCounterparts) break;
                // An earlier insertion may have dropped this hit to keep the count.
                if (!list.Contains(hit)) continue;
                if (hit.Type == EntityType.Lore || EditionOfHit(hit) is not { } e || e == chat) continue;
                var family = hit.Id.Split('.') is [_, var k, ..] ? k : "";
                var twin = (await lookup.ByNameAsync(hit.Name, ct)).FirstOrDefault(c =>
                    c.Id.Split('.') is [_, var ck, ..] && ck == family
                    && BookCatalog.EditionOf(c.SourceBook) == chat && list.All(r => r.Id != c.Id));
                if (twin.Id is null) continue;
                fetches++;
                if ((await entityService.GetByIdAsync(twin.Id, ct))?.Envelope is not { } env) continue;
                var at = list.FindIndex(r => r.Id == hit.Id);
                var snippet = env.CanonicalText.Length > CounterpartChars ? env.CanonicalText[..CounterpartChars] + "…" : env.CanonicalText;
                list.Insert(at, new EntitySearchResult(env.Id, env.Type, env.Name, env.SourceBook,
                    env.Edition, env.Page, env.SettingTags, snippet, 1f, RelatedLore: env.RelatedLore));
                // The count holds: the lowest-ranked other-edition result goes (never a Lore or chat-edition one, nor
                // another counterpart); when only the hit itself is left, the counterpart replaces it.
                if (list.Count > topK)
                {
                    var drop = list.FindLastIndex(r => r.Id != hit.Id && !counterparts.Contains(r.Id) && r.Id != env.Id
                        && r.Type != EntityType.Lore && EditionOfHit(r) is { } re && re != chat);
                    list.RemoveAt(drop >= 0 ? drop : at + 1);
                }
                entries[env.Id] = env.CanonicalText;
                counterparts.Add(env.Id);
                fetchedById.Add(env.Id);
            }
            results = list;
        }

        // The query is exactly an entry's name: that non-Lore entry comes before every same-named Lore hit (the stat
        // block before its lore), with its full entry text up to the named budget, because the search gave it a
        // snippet by its lower position.
        var named = new Dictionary<string, string>(StringComparer.Ordinal);
        {
            var wanted = NamedEntityLookup.Normal(query);
            var list = results.ToList();
            var loreAt = list.FindIndex(r => r.Type == EntityType.Lore && NamedEntityLookup.Normal(r.Name) == wanted);
            if (loreAt >= 0)
            {
                var moving = list.Select((r, i) => (r, i))
                    .Where(x => x.i > loreAt && x.r.Type != EntityType.Lore && !sections.ContainsKey(x.r.Id)
                        && NamedEntityLookup.Normal(x.r.Name) == wanted)
                    .Select(x => x.r).ToList();
                foreach (var r in moving)
                {
                    if (!entries.TryGetValue(r.Id, out var full))
                        entries[r.Id] = full = (await entityService.GetByIdAsync(r.Id, ct))?.Envelope.CanonicalText;
                    if (full is null) continue;
                    named[r.Id] = full.Length > EntityRetrievalService.NamedChars ? full[..EntityRetrievalService.NamedChars] + "…" : full;
                }
                if (moving.Count > 0)
                {
                    list.RemoveAll(moving.Contains);
                    list.InsertRange(loreAt, moving);
                    results = list;
                }
            }
        }

        // A long class or subclass that heads no feature the query names shows the piece of its text that matches
        // the most of the query's words (the metamagic options of a sorcerer asked about by name).
        var pieces = new Dictionary<string, string>(StringComparer.Ordinal);
        var queryWords = QueryWords(query);
        if (queryWords.Count > 0)
            foreach (var r in results.Where(r => r.Type is EntityType.Class or EntityType.Subclass && fetchedById.Contains(r.Id) && !sections.ContainsKey(r.Id)))
            {
                if (entries.TryGetValue(r.Id, out var full) && full is not null && BestPiece(full, queryWords) is { } piece) pieces[r.Id] = piece;
            }

        var shown = sections.ToDictionary(kv => kv.Key, kv => kv.Value.Text, StringComparer.Ordinal);
        foreach (var kv in pieces) shown[kv.Key] = kv.Value;
        foreach (var kv in named) shown[kv.Key] = kv.Value;
        var offers = new Dictionary<string, string>(StringComparer.Ordinal);
        var loreById = await FetchLoreAsync(results.SelectMany(r => r.RelatedLore ?? []), ct);
        foreach (var r in results)
            if (OfferLine(LoreFor(r.RelatedLore, loreById)) is { } offer) offers[r.Id] = offer;
        return SerializeEntityHits(results, shown, sections.Keys.ToHashSet(StringComparer.Ordinal), offers);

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
    /// A class's feature section behind the progression rows that mention the feature: the rows hold the per-level
    /// numbers (the Sneak Attack dice) the section only names. No such row: the section alone.
    /// </summary>
    private static string WithLevelRows(string? entry, string feature, string section)
    {
        if (entry is null) return section;
        var name = $" {NamedEntityLookup.Normal(feature)} ";
        var rows = entry.Split('\n').Where(l => LevelRow.IsMatch(l) && $" {NamedEntityLookup.Normal(l)} ".Contains(name, StringComparison.Ordinal)).ToList();
        return rows.Count == 0 ? section : $"{string.Join('\n', rows)}\n…\n{section}";
    }

    // The entry's rendered progression, one line per level: "Level 11: proficiency bonus +4; features: Reliable Talent; Sneak Attack 6d6".
    private static readonly System.Text.RegularExpressions.Regex LevelRow = new(
        @"^Level \d+: proficiency bonus", System.Text.RegularExpressions.RegexOptions.CultureInvariant);

    private const int MinEntityResults = 3;
    private const int ExtraCandidates = 6;

    private static DndVersion? EditionOfHit(EntitySearchResult r) =>
        EditionOrder.Parse(r.Edition) ?? BookCatalog.EditionOf(r.SourceBook);

    /// <summary>Whether the query names the entity, as whole words whatever the case or punctuation.</summary>
    private static bool NamedIn(string query, string name) =>
        $" {NamedEntityLookup.Normal(query)} ".Contains($" {NamedEntityLookup.Normal(name)} ", StringComparison.Ordinal);

    private const int MaxCounterparts = 2;
    private const int CounterpartChars = 240;
    private const int MinPieceWords = 2;

    private static readonly HashSet<string> PieceStopWords = new(StringComparer.Ordinal)
    {
        "what", "does", "cost", "that", "with", "this", "from", "have", "your", "when", "which", "much", "many",
        "they", "them", "their", "there",
    };

    /// <summary>The distinct lower-case words of the query of four letters or more, small words dropped.</summary>
    private static IReadOnlyList<string> QueryWords(string query) =>
        [.. System.Text.RegularExpressions.Regex.Matches(query, @"\p{L}{4,}").Select(m => m.Value.ToLowerInvariant())
            .Where(w => !PieceStopWords.Contains(w)).Distinct(StringComparer.Ordinal)];

    /// <summary>
    /// The piece of a long text that holds the most distinct query words (a query word matches a text word it begins,
    /// whatever the case); the earliest on a tie; null when the text is one piece or the best holds fewer than two.
    /// </summary>
    private static string? BestPiece(string text, IReadOnlyList<string> words)
    {
        var pieces = EntityTextPieces.Split(text);
        if (pieces.Count < 2) return null;
        var held = pieces.Select(p =>
        {
            var textWords = System.Text.RegularExpressions.Regex.Matches(p.Text, @"\p{L}+")
                .Select(m => m.Value.ToLowerInvariant()).Distinct(StringComparer.Ordinal).ToList();
            return words.Where(w => textWords.Any(t => t.StartsWith(w, StringComparison.Ordinal))).ToHashSet(StringComparer.Ordinal);
        }).ToList();
        // A word most pieces hold ("spell", "level") says little; a word one piece holds ("quicken") says where to look.
        var weight = words.ToDictionary(w => w, w => 1.0 / Math.Max(1, held.Count(h => h.Contains(w))), StringComparer.Ordinal);
        double Score(int i) => held[i].Sum(w => weight[w]);

        var best = -1;
        for (var i = 0; i < pieces.Count; i++)
            if (held[i].Count >= MinPieceWords && (best < 0 || Score(i) > Score(best))) best = i;
        if (best < 0) return null;

        // The words may sit in pieces apart (Quickened and Twinned Spell): the next piece with a word the first lacks joins.
        var second = -1;
        for (var i = 0; i < pieces.Count; i++)
            if (i != best && held[i].Any(w => !held[best].Contains(w)) && (second < 0 || Score(i) > Score(second))) second = i;
        return second < 0 ? pieces[best].Text : pieces[best].Text + "\n…\n" + pieces[second].Text;
    }

    private static string SerializeEntityHits(
        IList<EntitySearchResult> results, IReadOnlyDictionary<string, string> sections, ISet<string> promoted,
        IReadOnlyDictionary<string, string> offers) =>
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
            parts = promoted.Contains(r.Id) ? null : r.Parts,
            lore = offers.TryGetValue(r.Id, out var offer) ? offer : null,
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
                // A personal-key MCP call's edition (never set for the shared key or the chat); same
                // enum-name value the other edition-scoped queries use (NpcGenerationService).
                Edition: requestEdition?.Edition?.ToString(),
                BookType: null,
                SettingTag: null,
                Keyword: keyword,
                CrNumericLte: crMax,
                CrNumericGte: crMin,
                SpellLevel: spellLevel,
                DamageType: damageType,
                TopK: limit,
                CastableByClass: castableByClass), limit, ct);

        // Most entries carry no damage type or trait tag, so nothing found by them is not a count of zero.
        var unknown = result.Total == 0 && (!string.IsNullOrWhiteSpace(damageType) || !string.IsNullOrWhiteSpace(keyword));

        return JsonSerializer.Serialize(new
        {
            total = unknown ? (int?)null : result.Total,
            returned = result.Returned,
            truncated = result.Total > result.Returned,
            note = unknown ? UntaggedNote
                : result.Total > result.Returned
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
        [Description("Also return this entry's lore (behaviour, history, ecology, society) from its book")] bool includeLore = false,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(id))
            return "Error: id must not be empty.";

        var result = await entityService.GetByIdAsync(id, ct);
        if (result is null)
            return $"Entity not found: {id}";

        var e = result.Envelope;
        var tag = EditionOrder.Parse(e.Edition) ?? BookCatalog.EditionOf(e.SourceBook);
        var lore = LoreFor(e.RelatedLore, await FetchLoreAsync(e.RelatedLore ?? [], ct));
        // The lore offer (a line) or, on request, the lore itself within what is left of the whole serialized result.
        string Respond(object body, string entityText)
        {
            var node = JsonSerializer.SerializeToNode(body, _json)!.AsObject();
            if (lore.Count > 0 && includeLore)
            {
                // The stat block already travels as canonicalText: the structured copy would only eat the lore's room.
                var lean = node.DeepClone().AsObject();
                lean.Remove("fields");
                var budget = WholeMaxChars - lean.ToJsonString(_json).Length - LoreKeysSlack;
                for (var attempt = 0; attempt < 4 && budget > 0; attempt++)
                {
                    var (text, shown) = LoreText(lore, budget);
                    if (text.Length == 0) break;
                    lean["lore"] = text;
                    lean["loreSources"] = JsonSerializer.SerializeToNode(shown.Select(l => new
                    {
                        name = l.Name,
                        sourceBook = l.SourceBook,
                        page = BookCatalog.PrintedPage(l.SourceBook, l.Page),
                    }), _json);
                    var json = lean.ToJsonString(_json);
                    if (json.Length <= WholeMaxChars) return json;
                    budget -= json.Length - WholeMaxChars;
                }
                // No room: the offer line still tells the model the lore exists.
                node["lore"] = OfferLine(lore) + " (lore omitted: the entry text leaves no room)";
                return node.ToJsonString(_json);
            }
            if (OfferLine(lore) is { } offer)
                node["lore"] = offer;
            return node.ToJsonString(_json);
        }
        // A blank or punctuation-only section names nothing; Section returns null for it too.
        if (!string.IsNullOrWhiteSpace(section) && section.Any(char.IsLetterOrDigit)
            && FeatureSections.Section(e.CanonicalText, section) is { } featureText)
            return Respond(new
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
            }, featureText);
        if (part is { } n)
        {
            var text = EntityTextPieces.Part(e.CanonicalText, n);
            if (text is not null)
                return Respond(new
                {
                    id = e.Id,
                    name = e.Name,
                    sourceBook = e.SourceBook,
                    book = BookCatalog.Title(e.SourceBook),
                    page = BookCatalog.PrintedPage(e.SourceBook, e.Page),
                    part = n,
                    canonicalText = EditionOrder.Tag(tag, text),
                }, text);
        }
        return Respond(new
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
        }, e.CanonicalText);
    }

    /// <summary>Room kept for the "lore" and "loreSources" keys and their JSON escaping when sizing the lore text.</summary>
    private const int LoreKeysSlack = 400;

    /// <summary>A Lore entry linked to an entity: what the offer line names and what its text and page say.</summary>
    private sealed record LoreItem(string Name, string SourceBook, int? Page, string Text);

    /// <summary>The linked Lore entries in link (book) order; an id the index no longer holds is left out.</summary>
    private async Task<IReadOnlyDictionary<string, LoreItem>> FetchLoreAsync(IEnumerable<string> ids, CancellationToken ct)
    {
        var distinct = ids.Distinct(StringComparer.Ordinal).ToList();
        if (distinct.Count == 0) return new Dictionary<string, LoreItem>();
        var found = await entityService.GetByIdsAsync(distinct, ct);
        return found.ToDictionary(kv => kv.Key,
            kv => new LoreItem(kv.Value.Envelope.Name, kv.Value.Envelope.SourceBook, kv.Value.Envelope.Page, kv.Value.Envelope.CanonicalText),
            StringComparer.Ordinal);
    }

    /// <summary>The linked lore in link (book) order out of a batched fetch.</summary>
    private static IReadOnlyList<LoreItem> LoreFor(IReadOnlyList<string>? ids, IReadOnlyDictionary<string, LoreItem> fetched) =>
        ids is not { Count: > 0 } ? [] : [.. ids.Where(fetched.ContainsKey).Select(i => fetched[i])];

    private static string? OfferLine(IReadOnlyList<LoreItem> lore) =>
        lore.Count == 0 ? null
            : "Lore available: " + string.Join(", ", lore.Select(l =>
                BookCatalog.PrintedPage(l.SourceBook, l.Page) is { } p ? $"{l.Name} (p.{p})" : l.Name));

    /// <summary>
    /// The lore blocks (a "[Lore: Name, p.N]" header, then the text) in book order within <paramref name="budget"/>
    /// characters: the entity's own text was counted first, so the lore is what is cut.
    /// </summary>
    private static (string Text, IReadOnlyList<LoreItem> Shown) LoreText(IReadOnlyList<LoreItem> lore, int budget)
    {
        var sb = new System.Text.StringBuilder();
        var shown = new List<LoreItem>();
        foreach (var l in lore)
        {
            var header = BookCatalog.PrintedPage(l.SourceBook, l.Page) is { } p ? $"[Lore: {l.Name}, p.{p}]" : $"[Lore: {l.Name}]";
            var block = header + "\n" + l.Text;
            var room = budget - sb.Length - (sb.Length > 0 ? 2 : 0);
            // A block that would show its header and nothing else is not worth the characters.
            if (room <= header.Length + 2) break;
            if (sb.Length > 0) sb.Append("\n\n");
            sb.Append(block.Length > room ? block[..(room - 1)] + "…" : block);
            shown.Add(l);
        }
        return (sb.ToString(), shown);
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
        {
            results = EditionOrder.Prefer(results, want, r => BookCatalog.EditionOf(r.SourceBook), IsFusedLore, topK);
            // The reranker can prefer a lion's "Running Leap" to the PHB Jumping rule; the chat edition's best core
            // rule or condition for the query leads, as in ask_rules.
            var rules = await CoreRuleEntities.BestAsync(entityService, query, want, CoreRuleEntities.IsRule, ct,
                CoreRuleEntities.WideCandidates);
            var added = rules.Where(r => results.All(x => x.Id != r.Id))
                .Select(r => new FusedCandidate("entity", r.Id, r.Name, r.Snippet, r.Score, r.SourceBook, r.Page, r.RelatedLore)).ToList();
            if (added.Count > 0) results = [.. added, .. results];
        }

        if (results.Count == 0) return "No results found.";

        // Entity hits carry their RelatedLore ids; one batched fetch names the lore for every offer line.
        var loreById = await FetchLoreAsync(results.SelectMany(r => r.RelatedLore ?? []), ct);
        return JsonSerializer.Serialize(results.Select(r => new
        {
            source = r.Source,
            id = r.Id,
            title = r.Title,
            sourceBook = r.SourceBook,
            book = BookCatalog.Title(r.SourceBook),
            page = r.SourceBook is null ? null : BookCatalog.PrintedPage(r.SourceBook, r.Page),
            text = EditionOrder.Tag(BookCatalog.EditionOf(r.SourceBook), r.Text),
            score = r.Score,
            lore = OfferLine(LoreFor(r.RelatedLore, loreById))
        }), _json);
    }

    /// <summary>A fused entity hit whose id's second segment is "lore" (e.g. xphb.lore.thay).</summary>
    internal static bool IsFusedLore(FusedCandidate r) =>
        r.Source == "entity" && r.Id.Split('.') is [_, var kind, ..] && kind == "lore";
}