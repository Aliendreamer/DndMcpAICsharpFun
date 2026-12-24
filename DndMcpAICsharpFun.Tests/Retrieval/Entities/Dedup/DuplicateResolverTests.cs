using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Retrieval.Entities.Dedup;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Retrieval.Entities.Dedup;

public sealed class DuplicateResolverTests
{
    private static readonly Dictionary<string, BookType> Books = new()
    {
        ["PHB"] = BookType.Core,
        ["XGE"] = BookType.Supplement,
        ["ADV"] = BookType.Adventure,
    };

    private static EntityEnvelope E(string id, string source = "PHB", string ds = "",
        bool needsReview = false, string text = "text") =>
        TestEnvelopes.Make(id, "Fireball", EntityType.Spell, "Edition2014",
            sourceBook: source, dataSource: ds, needsReview: needsReview, canonicalText: text);

    [Fact]
    public void The_winner_is_chosen_by_book_authority_then_datasource_review_text_length_and_id()
    {
        using var _ = new AwesomeAssertions.Execution.AssertionScope();
        foreach (var (why, loser, winner) in new (string, EntityEnvelope, EntityEnvelope)[]
        {
            ("a core book beats a supplement", E("b", "XGE"), E("a", "PHB")),
            ("authority outranks needs-review", E("b", "XGE", needsReview: false), E("a", "PHB", needsReview: true)),
            ("an authoritative datasource beats parsed within the same book", E("b", "PHB", ds: ""), E("a", "PHB", ds: "5etools-backfill")),
            ("not needing review wins when authority ties", E("b", "PHB", needsReview: true), E("a", "PHB", needsReview: false)),
            ("longer text wins when the higher tiers tie", E("a", "PHB", text: "x"), E("b", "PHB", text: "xxxxxxxxxx")),
            ("the lexicographic id is the final tiebreak", E("zzz", "PHB"), E("aaa", "PHB")),
            ("an unmapped source book has unknown authority", E("b", "MYSTERY"), E("a", "PHB")),
        })
        {
            DuplicateResolver.Winner([loser, winner], Books).Should().Be(winner, why);
            DuplicateResolver.Winner([winner, loser], Books).Should().Be(winner, why); // order-independent
        }
    }
}