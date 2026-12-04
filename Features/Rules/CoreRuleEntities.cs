using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Retrieval.Entities;

namespace DndMcpAICsharpFun.Features.Rules;

/// <summary>
/// The best-scoring entities a question finds in the chat edition's core rulebooks. Headings the question names join
/// the entity search first, unscored ("attack rolls" in an exhaustion question), and the other edition's version often
/// ranks above the chat's own ("Two-Weapon Fighting": the 2024 feat over the 2014 rule): the best-SCORING hits from
/// the chat edition's core books are the rules the question is about. A runner-up within <see cref="NearTie"/> comes
/// too: the two rules a question touches score alike ("Modifiers to the Roll" 0.815 and "Two-Weapon Fighting" 0.81).
/// </summary>
public static class CoreRuleEntities
{
    /// <summary>A runner-up this close to the best entity's score is picked too.</summary>
    public const float NearTie = 0.02f;

    /// <summary>How many entity hits the best core-rulebook entity is chosen from (ask_rules).</summary>
    public const int Candidates = 10;

    /// <summary>
    /// The general search's pool: its short queries ("ritual casting time") draw unscored name matches (classes that
    /// list rituals) first, and the rule ranked 8th of 20 ("Rituals").
    /// </summary>
    public const int WideCandidates = 20;

    /// <summary>How many top entity hits carry their wide text (the entity search's own wide count).</summary>
    public const int WideHits = 3;

    /// <summary>Rules and conditions: what a rules question that went to the general search is about.</summary>
    public static bool IsRule(EntitySearchResult hit) => hit.Type is EntityType.Rule or EntityType.Condition;

    /// <summary>The best one or two hits, each with its wide, question-matched text.</summary>
    public static async Task<IReadOnlyList<EntitySearchResult>> BestAsync(
        IEntityRetrievalService entities, string question, DndVersion edition,
        Func<EntitySearchResult, bool>? keep, CancellationToken ct, int candidates = Candidates)
    {
        var hits = await entities.SearchAsync(Query(question, null, null, candidates), ct);
        var keys = RuleSources.KeysFor(edition);
        var ranked = hits.Select((h, i) => (Hit: h, At: i))
            .Where(x => keys.Contains(x.Hit.SourceBook) && (keep is null || keep(x.Hit)))
            .OrderByDescending(x => x.Hit.Score).ToList();
        if (ranked.Count == 0) return [];
        var picked = ranked.Take(2).Where((x, k) => k == 0 || ranked[0].Hit.Score - x.Hit.Score <= NearTie).ToList();
        var result = new List<EntitySearchResult>(picked.Count);
        foreach (var (pick, at) in picked)
        {
            // Only the top hits carry their wide, question-matched text; a lower one is searched again in its own book,
            // and when name matches fill the top there too, its stored text stands in for the 240-character snippet.
            var hit = at < WideHits
                ? pick
                : (await entities.SearchAsync(Query(question, pick.Type, pick.SourceBook, WideHits), ct))
                    .Take(WideHits).FirstOrDefault(h => h.Id == pick.Id)
                  ?? (await entities.GetByIdAsync(pick.Id, ct) is { } full
                      ? pick with { Snippet = Capped(full.Envelope.CanonicalText) }
                      : pick);
            result.Add(hit);
        }
        return result;
    }


    /// <summary>A rule's stored text stands in for its snippet up to this length (as ask_rules shows a whole rule).</summary>
    public const int WholeChars = 4000;

    private static string Capped(string text)
    {
        if (text.Length <= WholeChars) return text;
        var cut = text.LastIndexOfAny(['.', '!', '?'], WholeChars - 1);
        return cut >= WholeChars / 2 ? text[..(cut + 1)] : text[..WholeChars];
    }

    private static EntitySearchQuery Query(string question, EntityType? type, string? sourceBook, int topK) =>
        new(question, type, sourceBook, null, null, null, null, null, null, null, null, TopK: topK);
}
