using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Chat;
using DndMcpAICsharpFun.Features.Embedding;
using DndMcpAICsharpFun.Features.Entities.CanonicalText;
using DndMcpAICsharpFun.Features.Retrieval;
using DndMcpAICsharpFun.Features.Retrieval.Entities;
using DndMcpAICsharpFun.Features.VectorStore.Entities;

using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Time.Testing;

namespace DndMcpAICsharpFun.Tests.Entities.Retrieval;

public sealed class NamedEntityLookupTests
{
    private static EntitySearchHit Hit(string id, string name, EntityType type, string text, string book = "PHB") =>
        new(new EntityEnvelope(id, type, name, book, "Edition2014",
            null, new FirstAppearance(book, "Edition2014"), [], [], text, default), 0f, id);

    private const string MonkText =
        "Monk — d8 hit die.\nKi save DC = 8 + your proficiency bonus + your Wisdom modifier Flurry of Blows " +
        "Immediately after you take the Attack action on your turn, you can spend 1 ki point to make two unarmed strikes.";

    private static readonly EntitySearchHit[] Corpus =
    [
        Hit("phb14.class.monk", "Monk", EntityType.Class, MonkText),
        Hit("xge.subclass.gloom-stalker", "Gloom Stalker", EntityType.Subclass,
            "Gloom Stalker (Ranger subclass).\nDread Ambusher. You can give yourself a bonus to your initiative rolls equal to your Wisdom modifier.", "XGE"),
        Hit("egw.monster.gloomstalker", "Gloomstalker", EntityType.Monster, "A shadowy bird.", "EGW"),
        Hit("mm14.monster.elder-tempest", "Elder Tempest", EntityType.Monster, "A storm. Flurry of wind."),
    ];

    private static IEntityVectorStore Store(params EntitySearchHit[] hits)
    {
        var store = Substitute.For<IEntityVectorStore>();
        store.ScrollAllAsync(Arg.Any<CancellationToken>()).Returns(Task.FromResult<IReadOnlyList<EntitySearchHit>>(hits));
        store.GetByIdsAsync(Arg.Any<IReadOnlyList<string>>(), Arg.Any<CancellationToken>())
            .Returns(ci => Task.FromResult<IReadOnlyDictionary<string, EntityEnvelope>>(
                hits.Where(h => ci.Arg<IReadOnlyList<string>>().Contains(h.Envelope.Id))
                    .ToDictionary(h => h.Envelope.Id, h => h.Envelope)));
        return store;
    }

    private static NamedEntityLookup Index(params EntitySearchHit[] hits) =>
        new(Store(hits), NullLogger<NamedEntityLookup>.Instance, TimeProvider.System);

    [Fact]
    public async Task Lookup_BeforeMaxAge_ReusesSnapshot()
    {
        var clock = new FakeTimeProvider(DateTimeOffset.Parse("2026-01-02T03:04:05Z"));
        var store = Store(Corpus);
        var lookup = new NamedEntityLookup(store, NullLogger<NamedEntityLookup>.Instance, clock);

        await lookup.ByNameAsync("monk", CancellationToken.None);
        clock.Advance(TimeSpan.FromMinutes(30) - TimeSpan.FromTicks(1));
        await lookup.ByNameAsync("monk", CancellationToken.None);

        await store.Received(1).ScrollAllAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Lookup_AfterMaxAge_Rebuilds()
    {
        var clock = new FakeTimeProvider(DateTimeOffset.Parse("2026-01-02T03:04:05Z"));
        var store = Store(Corpus);
        var lookup = new NamedEntityLookup(store, NullLogger<NamedEntityLookup>.Instance, clock);

        await lookup.ByNameAsync("monk", CancellationToken.None);
        clock.Advance(TimeSpan.FromMinutes(30) + TimeSpan.FromTicks(1));
        await lookup.ByNameAsync("monk", CancellationToken.None);

        await store.Received(2).ScrollAllAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ByNameAsync_FindsTheSameNameInEveryBook_InNormalForm()
    {
        var lookup = Index(
            Hit("phb14.class.sorcerer", "Sorcerer", EntityType.Class, "a"),
            Hit("xphb.class.sorcerer", "Sorcerer", EntityType.Class, "b", "XPHB"),
            Hit("phb14.class.monk", "Monk", EntityType.Class, "c"));

        var found = await lookup.ByNameAsync("  sorcerer ", CancellationToken.None);

        found.Should().BeEquivalentTo([("phb14.class.sorcerer", "PHB"), ("xphb.class.sorcerer", "XPHB")]);
    }

    [Fact]
    public void Printed_names_are_capitalised_runs_and_their_capitalised_parts()
    {
        NamedEntityLookup.PrintedNames("your Wisdom modifier Flurry of Blows Immediately after you attack")
            .Should().Contain(["flurry of blows", "flurry of blows immediately", "blows immediately"])
            .And.NotContain(["of blows", "flurry of"]);
        NamedEntityLookup.PrintedNames("TwInned SPEll When you cast").Should().Contain("twinned spell");
    }

    [Theory]
    [InlineData("What does Flurry of Blows cost a monk?")]
    [InlineData("what does flurry of blows cost a monk?")]
    [InlineData("WHAT DOES FLURRY OF BLOWS COST A MONK?")]
    [InlineData("what does flurry-of-blows cost")]
    public async Task The_question_finds_the_same_whatever_its_case_or_punctuation(string query)
    {
        var found = await Index(Corpus).FindAsync(query, null, CancellationToken.None);
        found.Select(f => f.Id).Should().Equal("phb14.class.monk");
    }

    [Fact]
    public async Task A_lowercase_question_finds_a_subclass_by_its_name()
    {
        var found = await Index(Corpus).FindAsync("what does dread ambusher add to a gloom stalker's initiative",
            null, CancellationToken.None);
        found[0].Id.Should().Be("xge.subclass.gloom-stalker");
        found[0].NameLength.Should().BeGreaterThan(1000);
    }

    [Fact]
    public async Task A_feature_named_in_the_query_finds_the_entity_whose_text_holds_it()
    {
        var found = await Index(Corpus).FindAsync("Flurry of Blows", null, CancellationToken.None);
        found.Select(f => f.Id).Should().Equal("phb14.class.monk");
    }

    [Fact]
    public async Task The_entry_that_introduces_a_feature_comes_before_those_that_refer_back_to_it()
    {
        var found = await Index(
            Hit("xge.subclass.drunken-master", "Way of the Drunken Master", EntityType.Subclass,
                "When you use your Flurry of Blows, you gain more. Whenever you use Flurry of Blows, you move."),
            Corpus[0]).FindAsync("Flurry of Blows", null, CancellationToken.None);
        found.Select(f => f.Id).Should().Equal("phb14.class.monk", "xge.subclass.drunken-master");
    }

    [Fact]
    public async Task FindMatches_MonkHeadsFlurry_OutranksOpenHand()
    {
        var found = await Index(
            Hit("phb14.subclass.way-of-the-open-hand", "Way of the Open Hand", EntityType.Subclass,
                "Wholeness of Body\nYou can heal.\nIf you hit a creature with one of the\nattacks granted by your Flurry of Blows, you can impose\nan effect."),
            Hit("phb14.class.monk", "Monk", EntityType.Class,
                "Ki save DC = 8 + your Wisdom modifier\nFlurry of Blows\nImmediately after you take the Attack action on your\nturn, you can spend 1 ki point to make two unarmed\nstrikes as a bonus action.\nPatient Defense\nYou can spend 1 ki point.")
        ).FindMatchesAsync("Flurry of Blows", null, CancellationToken.None);
        found.Select(f => f.Id).Should().Equal("phb14.class.monk", "phb14.subclass.way-of-the-open-hand");
        found[0].Heading.Should().Be("flurry of blows");
        found[1].Heading.Should().BeNull();
    }

    [Fact]
    public async Task A_mere_mention_is_flagged_and_left_out_without_mentions()
    {
        var index = Index(
            Hit("xge.subclass.drunken-master", "Way of the Drunken Master", EntityType.Subclass,
                "When you use your Flurry of Blows, you gain more. Whenever you use Flurry of Blows, you move."),
            Corpus[0]);
        var found = await index.FindMatchesAsync("Flurry of Blows", null, CancellationToken.None);
        found.Single(f => f.Id == "xge.subclass.drunken-master").Mention.Should().BeTrue();
        found.Single(f => f.Id == "phb14.class.monk").Mention.Should().BeFalse();

        (await index.FindAsync("Flurry of Blows", null, CancellationToken.None, mentions: false))
            .Select(f => f.Id).Should().Equal("phb14.class.monk");
    }

    [Fact]
    public async Task A_rules_term_is_no_feature_heading()
    {
        // Live 2026-12-04: "drops to 0 hit points" added the Sorcerer's Hit Points section to a Disintegrate answer.
        var found = await Index(
            Hit("phb14.rule.hit-points", "Hit Points", EntityType.Rule, "Hit Points\nHit points represent durability."),
            Hit("phb14.class.sorcerer", "Sorcerer", EntityType.Class,
                "Class Features\nHit Points\nHit Dice: 1d6 per sorcerer level\nProficiencies\nArmor: None")
        ).FindMatchesAsync("what happens when it drops to 0 hit points", null, CancellationToken.None);
        found.Should().NotContain(f => f.Id == "phb14.class.sorcerer");
    }

    [Fact]
    public async Task FindMatches_a_name_match_has_no_heading()
    {
        var found = await Index(Corpus).FindMatchesAsync("Gloom Stalker", null, CancellationToken.None);
        found[0].Id.Should().Be("xge.subclass.gloom-stalker");
        found[0].Heading.Should().BeNull();
    }

    [Fact]
    public async Task An_entity_name_match_comes_before_a_feature_match()
    {
        var found = await Index(Corpus).FindAsync(
            "What does Dread Ambusher add to a Gloom Stalker's initiative?", null, CancellationToken.None);
        found[0].Id.Should().Be("xge.subclass.gloom-stalker");
        found[0].NameLength.Should().BeGreaterThan(1000);
        found.Select(f => f.Id).Should().NotContain("egw.monster.gloomstalker");
    }

    [Fact]
    public async Task A_phrase_in_many_entities_names_none()
    {
        var many = Enumerable.Range(0, 7).Select(i => Hit($"x{i}", $"X{i}", EntityType.Rule, "you take the Attack Action here")).ToArray();
        (await Index(many).FindAsync("the Attack Action", null, CancellationToken.None)).Should().BeEmpty();
    }

    [Fact]
    public async Task The_book_filter_holds_for_a_name_the_book_has_and_yields_for_one_it_lacks()
    {
        var corpus = Corpus.Append(Hit("mpmm.monster.juiblex", "Juiblex", EntityType.Monster, "Ooze lord.", "MPMM"))
            .Append(Hit("mtf.monster.juiblex", "Juiblex", EntityType.Monster, "Ooze lord.", "MTF")).ToArray();
        (await Index(corpus).FindAsync("Juiblex lair", "MTF", CancellationToken.None))
            .Select(f => f.Id).Should().Equal("mtf.monster.juiblex");
        // The model guessed the PHB; the subclass is in Xanathar's.
        (await Index(corpus).FindAsync("Gloom Stalker subclass", "PHB", CancellationToken.None))
            .Select(f => f.Id).Should().Equal("xge.subclass.gloom-stalker");
    }

    [Fact]
    public async Task A_capitalised_one_word_name_or_heading_names_its_entity()
    {
        var corpus = Corpus
            .Append(Hit("xge.subclass.samurai", "Samurai", EntityType.Subclass, "Samurai (Fighter subclass).", "XGE"))
            .Append(Hit("phb14.class.fighter", "Fighter", EntityType.Class,
                "Fighter — d10 hit die. Second Wind. You heal. Indomitable. Beginning at 9th level, you can reroll a saving throw."))
            .Append(Hit("phb14.rule.fire", "Fire", EntityType.Rule, "Fire burns."))
            .ToArray();
        var index = Index(corpus);

        (await index.FindAsync("Samurai subclass", "PHB", CancellationToken.None))
            .Select(f => f.Id).Should().Equal("xge.subclass.samurai");
        (await index.FindAsync("Indomitable", null, CancellationToken.None))
            .Select(f => f.Id).Should().Equal("phb14.class.fighter");
        // Lower case, or a one-word Rule title, names nothing.
        (await index.FindAsync("indomitable samurai", null, CancellationToken.None)).Should().BeEmpty();
        (await index.FindAsync("Fire damage", null, CancellationToken.None)).Should().BeEmpty();
    }

    [Fact]
    public void Heading_words_are_one_word_paragraph_openers()
    {
        NamedEntityLookup.HeadingWords("Second Wind. You heal. Indomitable. Beginning at 9th level. Evasion (Rogue). When")
            .Should().Equal("indomitable", "evasion");
        NamedEntityLookup.CapitalisedWords("How often can I use Indomitable at 13th level?")
            .Should().Equal("indomitable");
    }

    private const string BansheeText =
        "Banshee — Medium undead\nSaving Throws: wis +2\nActions:\n" +
        "  Horrifying Visage: Each creature must succeed on a DC 13 Wisdom saving throw.\n" +
        "  Wail (1/Day): The banshee releases a mournful wail.";

    [Fact]
    public void A_stored_one_word_feature_line_is_a_heading_word()
    {
        NamedEntityLookup.HeadingWords(BansheeText).Should().Equal("wail");
    }

    [Fact]
    public async Task A_one_word_stat_block_feature_names_its_monster_whatever_type_was_guessed()
    {
        var corpus = Corpus.Append(Hit("mm14.monster.banshee", "Banshee", EntityType.Monster, BansheeText, "MM")).ToArray();
        (await Index(corpus).FindAsync("Wail", null, CancellationToken.None))
            .Select(f => f.Id).Should().Equal("mm14.monster.banshee");
    }

    [Fact]
    public async Task Without_one_word_headings_a_word_that_only_heads_a_paragraph_finds_nothing_but_phrases_still_hold()
    {
        var corpus = Corpus
            .Append(Hit("mm14.monster.banshee", "Banshee", EntityType.Monster, BansheeText, "MM"))
            .Append(Hit("mm14.monster.intellect-devourer", "Intellect Devourer", EntityType.Monster,
                "Intellect Devourer — Tiny aberration\nActions:\n  Devour Intellect: The intellect devourer targets one creature.", "MM"))
            .Append(Hit("xge.subclass.samurai", "Samurai", EntityType.Subclass, "Samurai (Fighter subclass).", "XGE"))
            .ToArray();
        var index = Index(corpus);

        (await index.FindAsync("Wail", null, CancellationToken.None, oneWordHeadings: false)).Should().BeEmpty();
        (await index.FindAsync("Devour Intellect", null, CancellationToken.None, oneWordHeadings: false))
            .Select(f => f.Id).Should().Equal("mm14.monster.intellect-devourer");
        (await index.FindAsync("Samurai", null, CancellationToken.None, oneWordHeadings: false))
            .Select(f => f.Id).Should().Equal("xge.subclass.samurai");
    }

    [Fact]
    public async Task A_feature_the_guessed_book_lacks_is_found_in_the_book_that_holds_it()
    {
        var corpus = Corpus
            .Append(Hit("mm14.monster.intellect-devourer", "Intellect Devourer", EntityType.Monster,
                "Intellect Devourer — Tiny aberration\nActions:\n  Devour Intellect: The intellect devourer targets one creature.", "MM"))
            .Append(Hit("xge.monster.shadow-mastiff", "Shadow Mastiff", EntityType.Monster,
                "Shadow Mastiff. Ethereal Awareness. It sees.", "XGE"))
            .ToArray();
        var index = Index(corpus);
        // The model guessed the PHB, which holds no Devour Intellect.
        (await index.FindAsync("Devour Intellect", "PHB", CancellationToken.None))
            .Select(f => f.Id).Should().Equal("mm14.monster.intellect-devourer");
        (await index.FindAsync("Ethereal Awareness", "PHB", CancellationToken.None))
            .Select(f => f.Id).Should().Equal("xge.monster.shadow-mastiff");
        // A book that holds the feature still narrows to itself.
        (await index.FindAsync("Flurry of Blows", "PHB", CancellationToken.None))
            .Select(f => f.Id).Should().Equal("phb14.class.monk");
    }

    [Fact]
    public async Task A_named_feature_the_vectors_missed_joins_the_results_first()
    {
        var store = Store(Corpus);
        // The vectors bring only the monster.
        store.SearchAsync(Arg.Any<float[]>(), Arg.Any<EntityFilters>(), Arg.Any<int>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<IList<EntitySearchHit>>([Corpus[3]]));
        var emb = Substitute.For<IEmbeddingService>();
        emb.EmbedAsync(Arg.Any<IList<string>>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<IList<float[]>>([new[] { 0.1f, 0.2f }]));
        var rerankOpts = new RerankerOptions { Enabled = false };
        var sut = new EntityRetrievalService(emb, store, Options.Create(new RetrievalOptions()),
            new RerankingService(Substitute.For<IReranker>(), Options.Create(rerankOpts)), Options.Create(rerankOpts),
            new SpellClassIndex("__no_5etools_dir__"), new NamedEntityLookup(store, NullLogger<NamedEntityLookup>.Instance, TimeProvider.System));

        var results = await sut.SearchAsync(
            new EntitySearchQuery("Flurry of Blows", null, null, null, null, null, null, null, null, null, null, TopK: 5),
            CancellationToken.None);

        results.Select(r => r.Id).Should().Equal("phb14.class.monk", "mm14.monster.elder-tempest");
        results[0].Snippet.Should().Contain("two unarmed strikes");
    }

    [Fact]
    public async Task On_a_name_tie_the_asked_type_comes_first()
    {
        EntitySearchHit[] corpus =
        [
            Hit("mm14.lore.banshee", "Banshee", EntityType.Lore, "Banshee. The banshee is a spiteful undead."),
            Hit("mm14.monster.banshee", "Banshee", EntityType.Monster, "Wail. Each creature must make a DC 13 save."),
        ];
        var store = Store(corpus);
        store.SearchAsync(Arg.Any<float[]>(), Arg.Any<EntityFilters>(), Arg.Any<int>(), Arg.Any<CancellationToken>())
            .Returns(ci => Task.FromResult<IList<EntitySearchHit>>(ci.Arg<EntityFilters>().Type is null
                ? [corpus[0], corpus[1]] : [corpus[1]]));
        var emb = Substitute.For<IEmbeddingService>();
        emb.EmbedAsync(Arg.Any<IList<string>>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<IList<float[]>>([new[] { 0.1f, 0.2f }]));
        var rerankOpts = new RerankerOptions { Enabled = false };
        var sut = new EntityRetrievalService(emb, store, Options.Create(new RetrievalOptions()),
            new RerankingService(Substitute.For<IReranker>(), Options.Create(rerankOpts)), Options.Create(rerankOpts),
            new SpellClassIndex("__no_5etools_dir__"), new NamedEntityLookup(store, NullLogger<NamedEntityLookup>.Instance, TimeProvider.System));

        var results = await sut.SearchAsync(
            new EntitySearchQuery("banshee", EntityType.Monster, null, null, null, null, null, null, null, null, null, TopK: 1),
            CancellationToken.None);

        results.Select(r => r.Id).Should().Equal("mm14.monster.banshee");
    }


    private const string OozeOld = "Juiblex — Huge fiend. Armor Class 18. Hit Points 350. Corrupt Water. The ooze lord taints the water around it.";
    private const string OozeNew = "Juiblex — Large demon. Armor Class 15. Hit Points 200. Slime Spray. The faceless lord spits acid at a creature within 30 feet.";

    [Fact]
    public async Task Versions_of_a_name_in_two_books_with_different_text()
    {
        var index = Index(
            Hit("mtf.monster.juiblex", "Juiblex", EntityType.Monster, OozeOld, "MTF"),
            Hit("mpmm.monster.juiblex", "Juiblex", EntityType.Monster, OozeNew, "MPMM"));

        var versions = await index.VersionsAsync("Tell me about Juiblex", CancellationToken.None);

        versions.Select(v => v.SourceBook).Should().Equal("MTF", "MPMM");
        versions.Select(v => v.Name).Distinct().Should().Equal("Juiblex");
        versions.Select(v => v.Id).Should().Equal("mtf.monster.juiblex", "mpmm.monster.juiblex");
    }

    [Fact]
    public async Task Reprint_with_the_same_text_has_no_versions()
    {
        var index = Index(
            Hit("mtf.monster.juiblex", "Juiblex", EntityType.Monster, OozeOld, "MTF"),
            Hit("mpmm.monster.juiblex", "Juiblex", EntityType.Monster, OozeOld, "MPMM"));

        (await index.VersionsAsync("Tell me about Juiblex", CancellationToken.None)).Should().BeEmpty();
    }

    [Fact]
    public async Task Rule_and_lore_matches_have_no_versions()
    {
        var index = Index(
            Hit("phb14.rule.cover", "Cover", EntityType.Rule, "Cover. Walls give half cover to a creature behind them.", "PHB"),
            Hit("xge.lore.cover", "Cover", EntityType.Lore, "Cover. A wholly different account of hiding behind a thing.", "XGE"));

        (await index.VersionsAsync("How does Cover work", CancellationToken.None)).Should().BeEmpty();
    }

    [Fact]
    public async Task Different_things_sharing_a_name_have_no_versions()
    {
        var index = Index(
            Hit("phb14.class.druid", "Druid", EntityType.Class, "Druid. Priests of the old faith wield the elemental forces of nature itself.", "PHB"),
            Hit("mm.monster.druid", "Druid", EntityType.Monster, "Druid — Medium humanoid. Armor Class 11. Hit Points 27. Spellcasting. The druid is a 4th-level spellcaster.", "MM"));

        (await index.VersionsAsync("What does the Druid do?", CancellationToken.None)).Should().BeEmpty();
    }

    [Fact]
    public async Task A_subrace_in_one_book_and_a_race_in_another_are_versions()
    {
        var index = Index(
            Hit("mtf.subrace.shadar-kai", "Shadar-kai", EntityType.Subrace, "Shadar-kai. Elf subrace of the Shadowfell. Blessing of the Raven Queen teleports you.", "MTF"),
            Hit("mpmm.race.shadar-kai", "Shadar-kai", EntityType.Race, "Shadar-kai. Creature type Humanoid. Necrotic Resistance and a fey step from the Shadowfell.", "MPMM"));

        var versions = await index.VersionsAsync("What traits do shadar-kai have?", CancellationToken.None);

        versions.Select(v => v.SourceBook).Should().Equal("MTF", "MPMM");
    }

    [Fact]
    public async Task A_rule_name_outranking_mention_holders_has_no_versions()
    {
        var index = Index(
            Hit("phb14.rule.travel-pace", "Travel Pace", EntityType.Rule, "Travel Pace. Fast 30 miles per day.", "PHB"),
            Hit("mtf.monster.pacer", "Pacer", EntityType.Monster, "Pacer — Large beast. It ignores the Travel Pace table and runs ahead of every caravan on the road.", "MTF"),
            Hit("mpmm.monster.pacer", "Pacer", EntityType.Monster, "Pacer — Large beast. Hit Points 90. Amid the Travel Pace of a caravan it gallops, kicking dust.", "MPMM"));

        (await index.VersionsAsync("How does Travel Pace work", CancellationToken.None)).Should().BeEmpty();
    }

    [Fact]
    public async Task A_book_outside_the_catalog_is_not_a_version()
    {
        var index = Index(
            Hit("mtf.monster.juiblex", "Juiblex", EntityType.Monster, OozeOld, "MTF"),
            Hit("srd.monster.juiblex", "Juiblex", EntityType.Monster, OozeNew, "System Reference Document"));

        (await index.VersionsAsync("Tell me about Juiblex", CancellationToken.None)).Should().BeEmpty();
    }

    [Fact]
    public async Task A_name_in_one_book_has_no_versions()
    {
        var index = Index(Hit("mtf.monster.juiblex", "Juiblex", EntityType.Monster, OozeOld, "MTF"));

        (await index.VersionsAsync("Tell me about Juiblex", CancellationToken.None)).Should().BeEmpty();
    }

    private const string TravelProse =
        "While traveling, a group of adventurers can move at a normal, fast, or slow pace, as shown on the Travel Pace table.";

    [Fact]
    public async Task A_prose_excerpt_finds_the_shortest_entity_of_the_books_that_holds_it()
    {
        var index = Index(
            Hit("phb14.rule.movement", "Movement", EntityType.Rule, "Movement. Speed. Every character and monster has a speed, the distance it can walk in 1 round. " +
                TravelProse + " Forced March. Mounts and Vehicles. Difficult Terrain. Jumping. Climbing and Swimming."),
            Hit("phb14.rule.travel-pace", "Travel Pace", EntityType.Rule,
                "Travel Pace\n" + TravelProse + "\nFast 30 miles -5 penalty to passive Wisdom (Perception) scores"),
            Hit("egw.lore.travel", "Travel", EntityType.Lore, TravelProse, "EGW"));

        // Line breaks and punctuation differ between the prose and the entity text.
        (await index.HolderTextAsync(TravelProse.Replace(", ", ",\n"), ["PHB", "DMG"], CancellationToken.None))
            .Should().Contain("-5 penalty");
    }

    [Fact]
    public async Task No_holder_for_a_short_excerpt_another_book_or_a_text_past_the_cap()
    {
        var index = Index(
            Hit("phb14.rule.short", "Short", EntityType.Rule, "You can move."),
            Hit("egw.lore.travel", "Travel", EntityType.Lore, TravelProse, "EGW"),
            Hit("phb14.rule.long", "Long", EntityType.Rule, "Long. " + new string('x', NamedEntityLookup.MaxHolderChars) + " " + TravelProse));

        (await index.HolderTextAsync("You can move.", ["PHB"], CancellationToken.None)).Should().BeNull();
        (await index.HolderTextAsync(TravelProse, ["PHB", "DMG"], CancellationToken.None)).Should().BeNull();
    }

    private static EntitySearchHit[] FlurryHolders(string monk14, string monk24)
    {
        var subclassText = (string name) => $"{name} intro.\nWhen you use your Flurry of Blows, you gain more. Whenever you use Flurry of Blows, you move.";
        return
        [
            Hit("phb24.class.monk", "Monk", EntityType.Class, monk24, "XPHB"),
            Hit("phb14.subclass.way-of-the-open-hand", "Way of the Open Hand", EntityType.Subclass, subclassText("Open Hand")),
            Hit("xge.subclass.drunken-master", "Way of the Drunken Master", EntityType.Subclass, subclassText("Drunken"), "XGE"),
            Hit("phb24.subclass.mercy", "Warrior of Mercy", EntityType.Subclass,
                "Level 3: Hand of Harm\nWhen you use your Flurry of Blows, you can replace a strike.\nLevel 11: Flurry Of Healing and Harm\nWhen you use Flurry of Blows, you heal.", "XPHB"),
            Hit("phb24.subclass.shadow", "Warrior of Shadow", EntityType.Subclass, subclassText("Shadow"), "XPHB"),
            Hit("tce.subclass.astral-self", "Way of the Astral Self", EntityType.Subclass, subclassText("Astral"), "TCE"),
            Hit("scag.subclass.sun-soul", "Way of the Sun Soul", EntityType.Subclass, subclassText("Sun"), "SCAG"),
            Hit("phb14.class.monk", "Monk", EntityType.Class, monk14),
        ];
    }

    private const string Monk2024Text = "Martial Arts\nYou are good.\nFlurry of Blows. You can expend 1 Focus Point to make two Unarmed Strikes.\nPatient Defense. You can Disengage.";

    [Fact]
    public async Task A_common_feature_held_by_many_is_still_found_by_the_entries_that_head_it()
    {
        // Both monks and five subclasses print "Flurry of Blows": over the cap of a phrase held by none in particular.
        var found = await Index(FlurryHolders(MonkText, Monk2024Text))
            .FindMatchesAsync("How does Flurry of Blows work?", null, CancellationToken.None);

        var heads = found.Where(f => f.Heading == "flurry of blows").Select(f => f.Id).ToList();
        heads.Should().BeEquivalentTo(["phb14.class.monk", "phb24.class.monk"]);
        found.Where(f => f.Heading is not null).Select(f => f.Id).Should().NotContain("phb24.subclass.mercy");
        var backstop = NamedEntityBackstopChatClient.PreferEdition(found, DndVersion.Edition2014);
        backstop[0].Id.Should().Be("phb14.class.monk");
        backstop[0].Heading.Should().Be("flurry of blows");
        FeatureSections.Section(MonkText, backstop[0].Heading!).Should().StartWith("Flurry of Blows Immediately");
    }

    [Fact]
    public async Task A_phrase_that_starts_or_ends_on_a_small_word_matches_nothing()
    {
        var found = await Index(
            Hit("phb24.subclass.mercy", "Warrior of Mercy", EntityType.Subclass,
                "Level 11: Flurry Of Healing and Harm\nWhen you use it, you heal.", "XPHB"))
            .FindMatchesAsync("flurry of", null, CancellationToken.None);
        found.Should().BeEmpty();
    }
}