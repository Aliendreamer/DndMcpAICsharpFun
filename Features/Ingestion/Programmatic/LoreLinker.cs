using System.Text.Json;

using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Retrieval.Entities;

namespace DndMcpAICsharpFun.Features.Ingestion.Programmatic;

/// <summary>
/// Derives <see cref="EntityEnvelope.RelatedLore"/>: for each non-Lore entity, the ids of its own book's Lore entries
/// that describe it (openspec entity-related-lore, decisions D2 and D3). Evidence tiers, strongest first:
/// <list type="number">
/// <item>Exact name: the Lore name equals the entity name (a plural Lore name such as "Beholders" counts). Every type.</item>
/// <item>Creatures only (<see cref="EntityType.Monster"/>): a Lore name of two or more words inside the entity name as
/// whole words ("Black Dragon" in "Adult Black Dragon"); and family, a one-word Lore name that is one of the entity's
/// type words ("Demons" for a fiend tagged demon), with the Lore page not after the entity's page and the entity before
/// the next family-level Lore.</item>
/// <item>Follow-on: Lore entries directly after an exact-name link in book order, on the same page as it, or on the next
/// page when a generic creature subsection ("Lair Actions", "Regional Effects", "Lair Traits") or sharing a significant
/// word with the entity name. A follow-on that crosses a page adds the failing check <see cref="ByPageCheck"/>. The walk
/// stops at the first entry that fails, at a non-Lore entity, and at Lore that another entity owns.</item>
/// </list>
/// At most <see cref="MaxLinks"/> links per entity, in page order.
/// Links stay within one book (the list given, and the entities' <c>SourceBook</c>). Declined Lore is never linked.
/// </summary>
public static class LoreLinker
{
    public const string ByPageCheck = "lore-link-by-page";
    public const int MaxLinks = 6;

    private static readonly HashSet<string> GenericSubsections =
        new(StringComparer.Ordinal) { "lair action", "regional effect", "lair trait" }; // singularised, as WordsOf yields

    private static readonly HashSet<string> Filler =
        new(StringComparer.Ordinal) { "a", "an", "the", "of", "and", "s", "to", "in" };

    private sealed record LoreRef(int Index, EntityEnvelope Entity, string[] Words, string Key);

    /// <summary>The entity without a previously derived <see cref="ByPageCheck"/> (it is recomputed on every run).</summary>
    public static EntityEnvelope WithoutCheck(EntityEnvelope e) =>
        e.Checks.Any(c => c.Name == ByPageCheck)
            ? e with { Checks = e.Checks.Where(c => c.Name != ByPageCheck).ToList() }
            : e;

    public static IReadOnlyList<EntityEnvelope> Link(IReadOnlyList<EntityEnvelope> bookInFileOrder)
    {
        var book = bookInFileOrder;
        var lore = new List<LoreRef>();
        var byIndex = new Dictionary<int, LoreRef>();
        for (var i = 0; i < book.Count; i++)
        {
            var e = book[i];
            if (e.Type != EntityType.Lore || e.Disposition == EntityDisposition.Declined) continue;
            var words = WordsOf(e.Name);
            if (words.Length == 0) continue;
            var l = new LoreRef(i, e, words, string.Join(' ', words));
            lore.Add(l);
            byIndex[i] = l;
        }

        var byKey = lore.GroupBy(l => l.Key).ToDictionary(g => g.Key, g => g.ToList(), StringComparer.Ordinal);
        var family = book.Select(e => e.Type == EntityType.Lore ? [] : FamilyWords(e)).ToList();
        var allFamilyWords = family.SelectMany(f => f).ToHashSet(StringComparer.Ordinal);
        var familyLore = lore.Where(l => l.Words.Length == 1 && allFamilyWords.Contains(l.Key)).ToList();

        // The next family-level Lore (another family word) after this one, by page: where its section ends.
        int? SectionEnd(LoreRef l) => l.Entity.Page is not { } p
            ? null
            : familyLore.Where(o => o.Key != l.Key && o.Entity.Page > p).Select(o => o.Entity.Page).Min();

        var direct = new HashSet<int>[book.Count];
        var byName = new HashSet<int>[book.Count]; // name-tier links only: the starting points of follow-on
        var owned = new HashSet<int>();
        for (var i = 0; i < book.Count; i++)
        {
            var e = book[i];
            direct[i] = [];
            byName[i] = [];
            if (e.Type == EntityType.Lore) continue;
            var words = WordsOf(e.Name);
            var whole = string.Join(' ', words);
            void Take(IEnumerable<LoreRef> found)
            {
                foreach (var l in found)
                    if (SameBook(l.Entity, e)) direct[i].Add(l.Index);
            }

            if (byKey.TryGetValue(whole, out var exact)) Take(exact);
            byName[i] = [.. direct[i]];
            // Containment and family evidence are for creatures only; everything else links by exact name.
            if (e.Type != EntityType.Monster) { owned.UnionWith(direct[i]); continue; }
            for (var len = 2; len <= words.Length; len++)
                for (var start = 0; start + len <= words.Length; start++)
                    if (byKey.TryGetValue(string.Join(' ', words, start, len), out var inside)) Take(inside);

            if (e.Page is { } page)
                foreach (var w in family[i])
                    if (byKey.TryGetValue(w, out var fam))
                        Take(fam.Where(l => l.Words.Length == 1 && l.Entity.Page is { } lp && lp <= page
                            && (SectionEnd(l) is not { } end || page < end)));
            owned.UnionWith(direct[i]);
        }

        var result = new List<EntityEnvelope>(book.Count);
        for (var i = 0; i < book.Count; i++)
        {
            var e = WithoutCheck(book[i]);
            if (e.Type == EntityType.Lore)
            {
                result.Add(e with { RelatedLore = null });
                continue;
            }

            var linked = new HashSet<int>(direct[i]);
            var crossed = new List<LoreRef>();
            var isMonster = e.Type == EntityType.Monster;
            var entityWords = WordsOf(e.Name).Where(w => !Filler.Contains(w) && w.Length > 2).ToHashSet(StringComparer.Ordinal);
            foreach (var start in byName[i].Order())
            {
                var anchor = byIndex[start];
                for (var j = start + 1; j < book.Count; j++)
                {
                    if (book[j].Type != EntityType.Lore) break;
                    if (!byIndex.TryGetValue(j, out var next)) continue; // declined: skip over it
                    if (direct[i].Contains(j)) continue;
                    if (owned.Contains(j) || !SameBook(next.Entity, e)) break;
                    var gap = next.Entity.Page - anchor.Entity.Page;
                    var sharesWord = next.Words.Any(entityWords.Contains);
                    // A creature's same-page subsections are its own; for everything else, and across a page, evidence is needed.
                    var samePage = gap == 0 && (isMonster || sharesWord);
                    var nextPage = gap == 1 && ((isMonster && GenericSubsections.Contains(next.Key)) || sharesWord);
                    if (nextPage) crossed.Add(next);
                    else if (!samePage) break;
                    linked.Add(j);
                }
            }

            // At most MaxLinks: direct (name, family) links first, then follow-on, each in page order; output in page order.
            static int PageOf(LoreRef l) => l.Entity.Page ?? int.MaxValue;
            var kept = direct[i].OrderBy(j => PageOf(byIndex[j])).ThenBy(j => j)
                .Concat(linked.Except(direct[i]).OrderBy(j => PageOf(byIndex[j])).ThenBy(j => j))
                .Take(MaxLinks)
                .OrderBy(j => PageOf(byIndex[j])).ThenBy(j => j)
                .ToList();
            crossed = crossed.Where(c => kept.Contains(c.Index)).DistinctBy(c => c.Index).ToList();
            var ids = kept.Select(j => byIndex[j].Entity.Id).ToList();
            var checks = e.Checks;
            if (crossed.Count > 0)
                checks =
                [
                    .. checks,
                    new EntityCheck(ByPageCheck, false,
                        "linked only by page adjacency: " + string.Join(", ", crossed.Select(l => $"{l.Entity.Name} (p.{l.Entity.Page})"))),
                ];
            result.Add(e with { RelatedLore = ids, Checks = checks });
        }
        return result;
    }

    private static bool SameBook(EntityEnvelope a, EntityEnvelope b) =>
        string.Equals(a.SourceBook, b.SourceBook, StringComparison.OrdinalIgnoreCase);

    private static string[] WordsOf(string name) =>
        NamedEntityLookup.Normal(name).Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(Singular).ToArray();

    private static string Singular(string w) => w.Length > 3 && w.EndsWith('s') && !w.EndsWith("ss") ? w[..^1] : w;

    /// <summary>The entity's creature type and tags ("fiend", "demon"), as singular normalised words.</summary>
    private static HashSet<string> FamilyWords(EntityEnvelope e)
    {
        var set = new HashSet<string>(StringComparer.Ordinal);
        if (e.Fields.ValueKind == JsonValueKind.Object && e.Fields.TryGetProperty("type", out var t)) Collect(t, set);
        return set;
    }

    private static void Collect(JsonElement t, HashSet<string> set)
    {
        switch (t.ValueKind)
        {
            case JsonValueKind.String:
                var key = string.Join(' ', WordsOf(t.GetString() ?? ""));
                if (key.Length > 0) set.Add(key);
                break;
            case JsonValueKind.Array:
                foreach (var x in t.EnumerateArray()) Collect(x, set);
                break;
            case JsonValueKind.Object:
                foreach (var name in new[] { "type", "tags", "tag", "subtype" })
                    if (t.TryGetProperty(name, out var v)) Collect(v, set);
                break;
        }
    }
}
