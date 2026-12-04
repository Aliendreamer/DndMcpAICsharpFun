using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Lore;      // CitedPassage
using DndMcpAICsharpFun.Features.Retrieval;
using DndMcpAICsharpFun.Features.Retrieval.Entities;

namespace DndMcpAICsharpFun.Features.Rules;

/// <summary>
/// Retrieves rule prose for a universal (non-campaign, non-user) rules question, scoped to the core
/// rulebooks so monster/lore prose is excluded, and returns cited passages for the chat persona to
/// frame into a ruling. Not ownership-gated. Does NOT call an LLM.
/// </summary>
public sealed class RulesAdjudicationService(
    IRagRetrievalService rag, IEntityRetrievalService? entities = null, NamedEntityLookup? holders = null)
{
    /// <summary>How many of the top prose passages may give way to the whole rule entity they were cut from.</summary>
    private const int WholeRulePassages = 2;

    public async Task<RulesRulingResult> AskAsync(
        string question, IReadOnlyList<string>? ruleTopics, DndVersion? edition, CancellationToken ct)
    {
        var ruling = await AskProseAsync(question, ruleTopics, edition, ct);
        ruling = ruling with { Passages = await WholeRulesAsync(ruling.Passages, edition, ct) };
        if (await BestEntityAsync(question, edition, ct) is { } entity)
            ruling = ruling with { Passages = [entity, .. ruling.Passages.Where(p => p.Text != entity.Text)] };
        return ruling with
        {
            Passages = Tagged(ruling.Passages),
            Topics = [.. ruling.Topics.Select(t => t with { Passages = Tagged(t.Passages) })],
        };
    }

    /// <summary>Each passage's text starts with the edition of the book it comes from.</summary>
    private static List<CitedPassage> Tagged(IEnumerable<CitedPassage> passages) =>
        [.. passages.Select(p => p with { Text = EditionOrder.Tag(BookCatalog.EditionOf(p.SourceBook), p.Text) })];

    /// <summary>
    /// A top prose passage is a cut of its section, and the cut loses tables ("Fast 30 miles -5 penalty to passive
    /// Wisdom (Perception)" on Travel Pace); the core-rulebook entity that holds it, when short, stands in for it.
    /// Passages that come from the same entity show it once, where the first stood.
    /// </summary>
    private async Task<IReadOnlyList<CitedPassage>> WholeRulesAsync(
        IReadOnlyList<CitedPassage> passages, DndVersion? edition, CancellationToken ct)
    {
        if (holders is null) return passages;
        var result = new List<CitedPassage>(passages.Count);
        var wholes = new List<string>();   // in normal form
        for (var i = 0; i < passages.Count; i++)
        {
            var p = passages[i];
            if (i < WholeRulePassages && await holders.HolderTextAsync(p.Text, RuleSources.KeysFor(edition ?? DndVersion.Edition2014), ct) is { } whole)
            {
                var normal = NamedEntityLookup.Normal(whole);
                if (wholes.Contains(normal)) continue;
                wholes.Add(normal);
                result.Add(p with { Text = whole });
                continue;
            }
            // A later excerpt of a rule already shown whole adds nothing.
            var text = NamedEntityLookup.Normal(p.Text);
            if (!wholes.Exists(w => w.Contains(text, StringComparison.Ordinal))) result.Add(p);
        }
        return result;
    }

    /// <summary>
    /// The best-matching core-rulebook entity, as a passage: prose blocks lose tables and headings (the Travel Pace
    /// table, a class table, "Quickened Spell"), the entity's text holds them.
    /// </summary>
    private async Task<CitedPassage?> BestEntityAsync(string question, DndVersion? edition, CancellationToken ct)
    {
        if (entities is null) return null;
        var hits = await entities.SearchAsync(Query(question, null, null, Candidates), ct);
        // Headings the question names join the list first, unscored ("attack rolls" in an exhaustion question), and
        // the other edition's version often ranks above the chat's own ("Two-Weapon Fighting": the 2024 feat over the
        // 2014 rule): the best-scoring hit from the chat edition's core rulebooks is the rule the question is about.
        var keys = RuleSources.KeysFor(edition ?? DndVersion.Edition2014);
        var (best, at) = hits.Select((h, i) => (h, i)).Where(x => keys.Contains(x.h.SourceBook))
            .OrderByDescending(x => x.h.Score).FirstOrDefault();
        if (best is null) return null;
        // Only the top hits carry their wide, question-matched text; a lower one is searched again in its own book.
        if (at >= WideHits)
            best = (await entities.SearchAsync(Query(question, best.Type, best.SourceBook, WideHits), ct))
                .FirstOrDefault(h => h.Id == best.Id) ?? best;
        return new CitedPassage(best.Snippet, BookCatalog.ToDisplayNames([best.SourceBook]).Single(), best.Name, best.Score,
            BookCatalog.PrintedPage(best.SourceBook, best.Page));
    }

    /// <summary>How many entity hits the best core-rulebook rule is chosen from.</summary>
    private const int Candidates = 10;

    /// <summary>How many top entity hits carry their wide text (the entity search's own wide count).</summary>
    private const int WideHits = 3;

    private static EntitySearchQuery Query(string question, EntityType? type, string? sourceBook, int topK) =>
        new(question, type, sourceBook, null, null, null, null, null, null, null, null, TopK: topK);

    private async Task<RulesRulingResult> AskProseAsync(
        string question, IReadOnlyList<string>? ruleTopics, DndVersion? edition, CancellationToken ct)
    {
        // Single-shot (v1) when the caller didn't decompose the question.
        if (ruleTopics is not { Count: > 0 })
        {
            var single = await RetrieveAsync(question, edition, RuleSources.TopK, ct);
            return new RulesRulingResult(single, BookCatalog.ToDisplayNames(RuleSources.KeysFor(edition ?? DndVersion.Edition2014)), []);
        }

        // Multi-hop: ground each named rule with its own scoped retrieval.
        var topicGroups = new List<RuleTopicPassages>(ruleTopics.Count);
        foreach (var topic in ruleTopics)
        {
            var topicPassages = await RetrieveAsync(topic, edition, RuleSources.TopicTopK, ct);
            topicGroups.Add(new RuleTopicPassages(topic, topicPassages));
        }

        // Deterministic safety net: `ruleTopics` decomposition is only ~80% reliable (the model can
        // drop a topic), so also retrieve on the whole question and fold it into the combined list
        // (not into topicGroups) so a dropped topic's rule can still surface.
        var whole = await RetrieveAsync(question, edition, RuleSources.TopK, ct);

        // Flat union de-duped by citation identity, keeping the highest-scoring copy; the per-topic
        // groups above still retain each passage under every rule it grounded.
        var merged = topicGroups
            .SelectMany(g => g.Passages)
            .Concat(whole)
            .GroupBy(p => (p.Text, p.SourceBook, p.Section))
            .Select(grp => grp.OrderByDescending(p => p.Score).First())
            .ToList();

        return new RulesRulingResult(merged, BookCatalog.ToDisplayNames(RuleSources.KeysFor(edition ?? DndVersion.Edition2014)), topicGroups);
    }

    private async Task<IReadOnlyList<CitedPassage>> RetrieveAsync(
        string query, DndVersion? edition, int topK, CancellationToken ct)
    {
        var q = new RetrievalQuery(query, Version: edition, TopK: topK, SourceKeys: RuleSources.KeysFor(edition ?? DndVersion.Edition2014));
        var results = await rag.SearchAsync(q, ct);
        return results.Select(CitedPassage.From).ToList();
    }
}