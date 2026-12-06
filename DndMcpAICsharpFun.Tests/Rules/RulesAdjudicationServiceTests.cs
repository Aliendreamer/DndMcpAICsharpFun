using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Retrieval;
using DndMcpAICsharpFun.Features.Retrieval.Entities;
using DndMcpAICsharpFun.Features.Rules;
using DndMcpAICsharpFun.Features.VectorStore.Entities;

using NSubstitute;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Rules;

public sealed class RulesAdjudicationServiceTests
{
    private static List<RetrievalResult> Results(params (string text, string book)[] rows) =>
        rows.Select(r => new RetrievalResult(
            r.text,
            new ChunkMetadata(
                SourceBook: r.book,
                Version: DndVersion.Edition2014,
                Category: ContentCategory.Rule,
                EntityName: null,
                Chapter: "Combat",
                PageNumber: 0,
                ChunkIndex: 0,
                SectionTitle: "Grappling"),
            Score: 0.9f)).ToList();

    [Fact]
    public async Task Scopes_retrieval_to_the_core_rulebooks_at_higher_topK()
    {
        var rag = Substitute.For<IRagRetrievalService>();
        rag.SearchAsync(Arg.Any<RetrievalQuery>(), Arg.Any<CancellationToken>())
            .Returns(Results(("Grappling: ...", "PlayerHandbook 2014")));
        var svc = new RulesAdjudicationService(rag);

        await svc.AskAsync("grapple while prone", ruleTopics: null, edition: null, CancellationToken.None);

        await rag.Received().SearchAsync(
            Arg.Is<RetrievalQuery>(q =>
                q.SourceKeys != null
                && q.SourceKeys!.Contains("PHB")
                && q.SourceKeys!.Contains("DMG")
                && q.TopK == RuleSources.TopK),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Projects_results_to_cited_passages()
    {
        var rag = Substitute.For<IRagRetrievalService>();
        rag.SearchAsync(Arg.Any<RetrievalQuery>(), Arg.Any<CancellationToken>())
            .Returns(Results(("Grappling rule text", "PlayerHandbook 2014")));
        var svc = new RulesAdjudicationService(rag);

        var result = await svc.AskAsync("grappling", ruleTopics: null, edition: null, CancellationToken.None);

        result.Passages.Should().ContainSingle();
        result.Passages[0].SourceBook.Should().Be("PlayerHandbook 2014");
    }


    [Fact]
    public async Task Passages_carry_the_printed_page()
    {
        var found = Results(("Grappling rule text", "PlayerHandbook 2014"))[0];
        var rag = Substitute.For<IRagRetrievalService>();
        rag.SearchAsync(Arg.Any<RetrievalQuery>(), Arg.Any<CancellationToken>())
            .Returns(new List<RetrievalResult> { found with { Metadata = found.Metadata with { PageNumber = 196 } } });

        var result = await new RulesAdjudicationService(rag)
            .AskAsync("grappling", ruleTopics: null, edition: null, CancellationToken.None);

        result.Passages[0].Page.Should().Be(195);
    }


    private static IEntityRetrievalService Entities(params (string Name, string Book, string Text)[] rows)
    {
        var entities = Substitute.For<IEntityRetrievalService>();
        entities.SearchAsync(Arg.Any<EntitySearchQuery>(), Arg.Any<CancellationToken>())
            .Returns(rows.Select((r, i) => new EntitySearchResult(   // scores well apart: no near tie
                $"x.{r.Name}", EntityType.Rule, r.Name, r.Book, "Edition2014", 182, [], r.Text, 0.9f - 0.1f * i)).ToList());
        return entities;
    }

    [Fact]
    public async Task Ask_2024_SearchesXphbAndXdmg()
    {
        var rag = Substitute.For<IRagRetrievalService>();
        rag.SearchAsync(Arg.Any<RetrievalQuery>(), Arg.Any<CancellationToken>())
            .Returns(Results(("Grapple rule", "XPHB")));
        var svc = new RulesAdjudicationService(rag);

        var result = await svc.AskAsync("grapple", null, DndVersion.Edition2024, CancellationToken.None);

        await rag.Received().SearchAsync(
            Arg.Is<RetrievalQuery>(q => q.SourceKeys!.Contains("XPHB") && q.SourceKeys!.Contains("XDMG")
                && !q.SourceKeys!.Contains("PHB")),
            Arg.Any<CancellationToken>());
        result.Passages.Should().OnlyContain(p => p.Text.StartsWith("[2024] "));
    }

    [Fact]
    public async Task Ask_2014_Unchanged()
    {
        var rag = Substitute.For<IRagRetrievalService>();
        rag.SearchAsync(Arg.Any<RetrievalQuery>(), Arg.Any<CancellationToken>())
            .Returns(Results(("Grapple rule", "PHB")));
        var svc = new RulesAdjudicationService(rag);

        var result = await svc.AskAsync("grapple", null, DndVersion.Edition2014, CancellationToken.None);

        await rag.Received().SearchAsync(
            Arg.Is<RetrievalQuery>(q => q.SourceKeys!.Contains("PHB") && q.SourceKeys!.Contains("DMG")),
            Arg.Any<CancellationToken>());
        result.Passages.Should().OnlyContain(p => p.Text.StartsWith("[2014] "));
    }

    [Fact]
    public async Task The_best_core_rulebook_entity_comes_first_with_its_whole_text()
    {
        // Prose blocks lose tables and headings (the Travel Pace table, a class table, "Quickened Spell");
        // the entity holds them.
        var rag = Substitute.For<IRagRetrievalService>();
        rag.SearchAsync(Arg.Any<RetrievalQuery>(), Arg.Any<CancellationToken>())
            .Returns(Results(("Travel pace prose", "PlayerHandbook 2014")));
        var svc = new RulesAdjudicationService(rag, Entities(
            ("Travel Pace", "PHB", "Fast 30 miles"), ("Owlbear", "MM", "Monster text"), ("Other", "DMG", "x")));

        var result = await svc.AskAsync("how far at a fast pace", ruleTopics: null, edition: null, CancellationToken.None);

        result.Passages.Select(p => p.Text).Should().Equal("[2014] Fast 30 miles", "[2014] Travel pace prose");
        result.Passages[0].Section.Should().Be("Travel Pace");
        result.Passages[0].SourceBook.Should().Be(BookCatalog.ToDisplayNames(["PHB"]).Single());
        result.Passages[0].Page.Should().Be(181);
    }

    [Fact]
    public async Task No_core_rulebook_entity_leaves_the_passages_alone()
    {
        var rag = Substitute.For<IRagRetrievalService>();
        rag.SearchAsync(Arg.Any<RetrievalQuery>(), Arg.Any<CancellationToken>())
            .Returns(Results(("Grappling rule text", "PlayerHandbook 2014")));
        var svc = new RulesAdjudicationService(rag, Entities(("Owlbear", "MM", "Monster text"), ("Grappling", "XPHB", "x")));

        (await svc.AskAsync("grappling", ruleTopics: null, edition: null, CancellationToken.None))
            .Passages.Select(p => p.Text).Should().Equal("[2014] Grappling rule text");
    }

    [Fact]
    public async Task A_2014_chat_takes_the_2014_rule_when_the_2024_feat_ranks_first()
    {
        // Live 2026-12-04: "Two-Weapon Fighting" ranks the 2024 feat (0.816) above the 2014 rule (0.809), whose
        // "unless that modifier is negative" the answer needs.
        var rag = Substitute.For<IRagRetrievalService>();
        rag.SearchAsync(Arg.Any<RetrievalQuery>(), Arg.Any<CancellationToken>())
            .Returns(Results(("Fighting style prose", "PlayerHandbook 2014")));
        var svc = new RulesAdjudicationService(rag, Entities(
            ("Two-Weapon Fighting feat", "XPHB", "feat text"), ("Two-Weapon Fighting", "PHB", "unless that modifier is negative")));

        var result = await svc.AskAsync("two-weapon fighting modifier", null, DndVersion.Edition2014, CancellationToken.None);

        result.Passages[0].Text.Should().Be("[2014] unless that modifier is negative");
        result.Passages.Should().NotContain(p => p.Text.Contains("feat text"));
    }

    private static EntitySearchResult Hit(string name, string book, string text, float score) =>
        new($"x.{name}", EntityType.Rule, name, book, "Edition2014", 182, [], text, score);

    [Fact]
    public async Task An_unscored_heading_match_gives_way_to_the_best_scoring_rule()
    {
        // Live 2026-12-04: "attack rolls" in an exhaustion question joins the Attack Rolls rules first, unscored;
        // the Exhaustion condition is the best-scoring hit.
        var rag = Substitute.For<IRagRetrievalService>();
        rag.SearchAsync(Arg.Any<RetrievalQuery>(), Arg.Any<CancellationToken>()).Returns(Results(("prose", "XPHB")));
        var entities = Substitute.For<IEntityRetrievalService>();
        entities.SearchAsync(Arg.Any<EntitySearchQuery>(), Arg.Any<CancellationToken>()).Returns(
            [Hit("Attack Rolls", "XPHB", "attack rolls text", 0f), Hit("Exhaustion", "XPHB", "Speed Reduced", 0.7f)]);
        var svc = new RulesAdjudicationService(rag, entities);

        var result = await svc.AskAsync("exhaustion attack rolls and speed", null, DndVersion.Edition2024, CancellationToken.None);

        result.Passages[0].Text.Should().Be("[2024] Speed Reduced");
    }

    [Fact]
    public async Task A_near_tied_runner_up_rule_comes_too()
    {
        // Live 2026-12-04: "Modifiers to the Roll" 0.815 just above "Two-Weapon Fighting", whose "unless that
        // modifier is negative" the answer needs.
        var rag = Substitute.For<IRagRetrievalService>();
        rag.SearchAsync(Arg.Any<RetrievalQuery>(), Arg.Any<CancellationToken>()).Returns(Results(("prose", "PHB")));
        var entities = Substitute.For<IEntityRetrievalService>();
        entities.SearchAsync(Arg.Any<EntitySearchQuery>(), Arg.Any<CancellationToken>()).Returns(
            [Hit("Modifiers to the Roll", "PHB", "modifiers", 0.815f), Hit("Two-Weapon Fighting", "PHB", "unless negative", 0.81f),
             Hit("Fighter", "PHB", "fighter", 0.78f)]);
        var svc = new RulesAdjudicationService(rag, entities);

        var result = await svc.AskAsync("two-weapon damage modifier", null, DndVersion.Edition2014, CancellationToken.None);

        result.Passages.Select(p => p.Text).Should().Equal("[2014] modifiers", "[2014] unless negative", "[2014] prose");
    }

    [Fact]
    public async Task A_lower_pick_is_searched_again_in_its_book_for_its_wide_text()
    {
        var rag = Substitute.For<IRagRetrievalService>();
        rag.SearchAsync(Arg.Any<RetrievalQuery>(), Arg.Any<CancellationToken>()).Returns(Results(("prose", "PHB")));
        var entities = Substitute.For<IEntityRetrievalService>();
        entities.SearchAsync(Arg.Is<EntitySearchQuery>(q => q.SourceBook == null), Arg.Any<CancellationToken>()).Returns(
            [Hit("A", "MM", "a", 0.9f), Hit("B", "MM", "b", 0.9f), Hit("C", "MM", "c", 0.9f), Hit("Grappling", "PHB", "cut", 0.8f)]);
        entities.SearchAsync(Arg.Is<EntitySearchQuery>(q => q.SourceBook == "PHB" && q.Type == EntityType.Rule), Arg.Any<CancellationToken>())
            .Returns([Hit("Grappling", "PHB", "wide grappling text", 0.8f)]);
        var svc = new RulesAdjudicationService(rag, entities);

        var result = await svc.AskAsync("grappling", null, DndVersion.Edition2014, CancellationToken.None);

        result.Passages[0].Text.Should().Be("[2014] wide grappling text");
    }

    [Fact]
    public async Task A_2024_chat_takes_the_2024_entity_when_the_2014_one_ranks_first()
    {
        var rag = Substitute.For<IRagRetrievalService>();
        rag.SearchAsync(Arg.Any<RetrievalQuery>(), Arg.Any<CancellationToken>())
            .Returns(Results(("Glossary prose", "XPHB")));
        var svc = new RulesAdjudicationService(rag, Entities(
            ("Exhaustion", "PHB", "2014 levels"), ("Exhaustion [condition]", "XPHB", "Speed Reduced")));

        var result = await svc.AskAsync("exhaustion", null, DndVersion.Edition2024, CancellationToken.None);

        result.Passages[0].Text.Should().Be("[2024] Speed Reduced");
        result.Passages.Should().NotContain(p => p.Text.Contains("2014 levels"));
    }


    private static NamedEntityLookup Holders(params (string Id, string Book, string Text)[] rows)
    {
        var store = Substitute.For<IEntityVectorStore>();
        IReadOnlyList<EntitySearchHit> hits = [.. rows.Select(r => new EntitySearchHit(new EntityEnvelope(
            r.Id, EntityType.Rule, r.Id, r.Book, "Edition2014", null, new FirstAppearance(r.Book, "Edition2014"),
            [], [], r.Text, default), 0f, r.Id))];
        store.ScrollAllAsync(Arg.Any<CancellationToken>()).Returns(Task.FromResult(hits));
        return new NamedEntityLookup(store, Microsoft.Extensions.Logging.Abstractions.NullLogger<NamedEntityLookup>.Instance, TimeProvider.System);
    }

    [Fact]
    public async Task A_top_prose_excerpt_gives_way_to_the_whole_rule_that_holds_it()
    {
        // The prose block opens the Travel Pace section but lost its table; the rule entity holds both.
        const string opening = "While traveling, a group of adventurers can move at a normal, fast, or slow pace, as shown on the table.";
        const string forced = "The Travel Pace table assumes that characters travel for 8 hours in day, at the risk of exhaustion.";
        const string whole = "Travel Pace\n" + opening + "\n" + forced + "\nFast 30 miles -5 penalty to passive Wisdom (Perception) scores";
        var rag = Substitute.For<IRagRetrievalService>();
        rag.SearchAsync(Arg.Any<RetrievalQuery>(), Arg.Any<CancellationToken>())
            .Returns(Results((opening, "PlayerHandbook 2014"), (forced, "PlayerHandbook 2014"), ("Grappling rule text", "PlayerHandbook 2014"),
                ("Fast 30 miles -5 penalty to passive Wisdom (Perception) scores", "PlayerHandbook 2014")));
        var svc = new RulesAdjudicationService(rag, holders: Holders(("phb14.rule.travel-pace", "PHB", whole)));

        var result = await svc.AskAsync("fast pace for a day", ruleTopics: null, edition: null, CancellationToken.None);

        // Both top excerpts came from the one rule: it is shown once, where the first stood; a later excerpt
        // of it adds nothing.
        result.Passages.Select(p => p.Text).Should().Equal("[2014] " + whole, "[2014] Grappling rule text");
        result.Passages[0].SourceBook.Should().Be("PlayerHandbook 2014");
    }

    [Fact]
    public async Task Empty_retrieval_returns_explicit_empty()
    {
        var rag = Substitute.For<IRagRetrievalService>();
        rag.SearchAsync(Arg.Any<RetrievalQuery>(), Arg.Any<CancellationToken>())
            .Returns(new List<RetrievalResult>());
        var svc = new RulesAdjudicationService(rag);

        (await svc.AskAsync("nonsense", ruleTopics: null, edition: null, CancellationToken.None)).Passages.Should().BeEmpty();
    }

    [Fact]
    public async Task Multihop_runs_one_scoped_retrieval_per_topic_and_groups_them()
    {
        var rag = Substitute.For<IRagRetrievalService>();
        rag.SearchAsync(Arg.Any<RetrievalQuery>(), Arg.Any<CancellationToken>())
            .Returns(ci =>
            {
                var q = ci.Arg<RetrievalQuery>();
                // return one passage naming the topic's book, so we can see per-topic grouping
                return (IList<RetrievalResult>)Results((q.QueryText + " rule", "PlayerHandbook 2014"));
            });
        var svc = new RulesAdjudicationService(rag);

        var result = await svc.AskAsync("grapple while prone",
            ruleTopics: ["grappling", "prone condition"], edition: null, CancellationToken.None);

        // exactly one retrieval per topic, each scoped to the rulebooks at TopicTopK
        await rag.Received(1).SearchAsync(
            Arg.Is<RetrievalQuery>(q => q.QueryText == "grappling"
                && q.SourceKeys!.Contains("PHB") && q.TopK == RuleSources.TopicTopK),
            Arg.Any<CancellationToken>());
        await rag.Received(1).SearchAsync(
            Arg.Is<RetrievalQuery>(q => q.QueryText == "prone condition" && q.TopK == RuleSources.TopicTopK),
            Arg.Any<CancellationToken>());
        result.Topics.Select(t => t.Topic).Should().Equal("grappling", "prone condition");
        result.Topics.Should().OnlyContain(t => t.Passages.Count > 0);
    }

    [Fact]
    public async Task Multihop_dedupes_the_flat_passage_union()
    {
        var rag = Substitute.For<IRagRetrievalService>();
        // same passage returned for BOTH topics
        rag.SearchAsync(Arg.Any<RetrievalQuery>(), Arg.Any<CancellationToken>())
            .Returns(Results(("shared rule text", "PlayerHandbook 2014")));
        var svc = new RulesAdjudicationService(rag);

        var result = await svc.AskAsync("q", ruleTopics: ["a", "b"], edition: null, CancellationToken.None);

        result.Passages.Should().ContainSingle();              // deduped flat union
        result.Topics.Should().HaveCount(2);                   // but retained under each topic
        result.Topics.Should().OnlyContain(t => t.Passages.Count == 1);
    }

    [Fact]
    public async Task No_topics_is_single_shot_with_empty_grouping()
    {
        var rag = Substitute.For<IRagRetrievalService>();
        rag.SearchAsync(Arg.Any<RetrievalQuery>(), Arg.Any<CancellationToken>())
            .Returns(Results(("Grappling", "PlayerHandbook 2014")));
        var svc = new RulesAdjudicationService(rag);

        var result = await svc.AskAsync("grappling", ruleTopics: null, edition: null, CancellationToken.None);

        result.Topics.Should().BeEmpty();
        result.Passages.Should().ContainSingle();
        await rag.Received(1).SearchAsync(
            Arg.Is<RetrievalQuery>(q => q.QueryText == "grappling" && q.TopK == RuleSources.TopK),
            Arg.Any<CancellationToken>());
    }


    [Fact]
    public async Task Multihop_includes_whole_question_retrieval_as_deterministic_safety_net()
    {
        var rag = Substitute.For<IRagRetrievalService>();
        rag.SearchAsync(Arg.Any<RetrievalQuery>(), Arg.Any<CancellationToken>())
            .Returns(ci =>
            {
                var q = ci.Arg<RetrievalQuery>();
                return q.QueryText switch
                {
                    "grapple while prone" => (IList<RetrievalResult>)Results(
                        ("whole-question-only rule", "DungeonMastersGuide 2014"),
                        ("grappling rule", "PlayerHandbook 2014")), // also returned by the "grappling" topic query
                    "grappling" => (IList<RetrievalResult>)Results(("grappling rule", "PlayerHandbook 2014")),
                    "prone condition" => (IList<RetrievalResult>)Results(("prone condition rule", "PlayerHandbook 2014")),
                    _ => (IList<RetrievalResult>)new List<RetrievalResult>(),
                };
            });
        var svc = new RulesAdjudicationService(rag);

        var result = await svc.AskAsync("grapple while prone",
            ruleTopics: ["grappling", "prone condition"], edition: null, CancellationToken.None);

        // the whole-question-only passage (not returned by any topic query) surfaces in the combined list
        result.Passages.Should().Contain(p =>
            p.Text == "whole-question-only rule" && p.SourceBook == "DungeonMastersGuide 2014");

        // per-topic groups are unaffected by the whole-question retrieval
        result.Topics.Should().OnlyContain(t => t.Passages.All(p => p.Text != "whole-question-only rule"));
        result.Topics.Single(t => t.Topic == "grappling").Passages
            .Should().OnlyContain(p => p.Text == "[2014] grappling rule");
        result.Topics.Single(t => t.Topic == "prone condition").Passages
            .Should().OnlyContain(p => p.Text == "[2014] prone condition rule");

        // dedup holds: the passage returned by both the "grappling" topic query and the whole-question
        // query appears exactly once in the combined list
        result.Passages.Count(p => p.Text == "[2014] grappling rule" && p.SourceBook == "PlayerHandbook 2014")
            .Should().Be(1);
    }
}