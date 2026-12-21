using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Encounters;

using Microsoft.Extensions.AI;

using ZiggyCreatures.Caching.Fusion;

namespace DndMcpAICsharpFun.Tests.Encounters;

/// <summary>The manual picker's data and math, and the model advisor over a fake chat client.</summary>
public sealed class EncounterWorkbenchTests
{
    private static MonsterRef Mon(string name, double cr, int xp, params string[] env) =>
        new(name.ToLowerInvariant().Replace(' ', '-'), name, cr, xp, 0, 10, null, 12, env);

    private static readonly MonsterRef Harpy = Mon("Harpy", 1, 200, "mountain", "swamp");
    private static readonly MonsterRef Spider = Mon("Giant Wolf Spider", 0.25, 50, "forest", "underdark");
    private static readonly MonsterRef Goblin = Mon("Goblin", 0.25, 50, "forest", "hill");
    private static readonly MonsterRef Zombie = Mon("Zombie", 0.25, 50, "urban");
    private static readonly MonsterRef Ghoul = Mon("Ghoul", 1, 200, "urban", "underdark");
    private static readonly MonsterRef Troll = Mon("Troll", 5, 1800, "swamp", "mountain");
    private static readonly IReadOnlyList<MonsterRef> Pool = [Troll, Harpy, Goblin, Zombie, Spider, Ghoul];

    // ---- list filtering ----

    [Fact]
    public void The_list_is_sorted_by_cr_then_name()
    {
        MonsterFilter.Apply(Pool, null, null, null, null).Select(m => m.Name)
            .Should().Equal("Giant Wolf Spider", "Goblin", "Zombie", "Ghoul", "Harpy", "Troll");
    }

    [Fact]
    public void An_environment_keeps_only_the_monsters_that_live_there()
    {
        MonsterFilter.Apply(Pool, "Swamp", null, null, null).Select(m => m.Name).Should().Equal("Harpy", "Troll");
        MonsterFilter.Apply(Pool, "", null, null, null).Should().HaveCount(6);
    }

    [Fact]
    public void The_cr_range_is_inclusive_and_either_end_may_be_open()
    {
        MonsterFilter.Apply(Pool, null, 0.25, 1, null).Should().HaveCount(5);
        MonsterFilter.Apply(Pool, null, 1, null, null).Select(m => m.Name).Should().Equal("Ghoul", "Harpy", "Troll");
        MonsterFilter.Apply(Pool, null, null, 0.125, null).Should().BeEmpty();
    }

    [Fact]
    public void Typing_narrows_by_name_in_any_case_and_every_word_must_match()
    {
        MonsterFilter.Apply(Pool, null, null, null, "GOB").Select(m => m.Name).Should().Equal("Goblin");
        MonsterFilter.Apply(Pool, null, null, null, "wolf spi").Select(m => m.Name).Should().Equal("Giant Wolf Spider");
        MonsterFilter.Apply(Pool, null, null, null, "wolf harpy").Should().BeEmpty();
    }

    [Fact]
    public void Filters_combine()
    {
        MonsterFilter.Apply(Pool, "underdark", 1, null, "g").Select(m => m.Name).Should().Equal("Ghoul");
    }

    [Fact]
    public void The_environments_are_those_the_data_has()
    {
        MonsterFilter.Environments(Pool).Should().Equal("forest", "hill", "mountain", "swamp", "underdark", "urban");
    }

    [Fact]
    public void The_same_creature_printed_twice_is_listed_once()
    {
        MonsterFilter.Distinct([Goblin, Goblin with { Id = "other.goblin" }, Harpy]).Should().HaveCount(2);
    }

    [Fact]
    public void A_label_shows_name_cr_xp_ac_and_hp()
    {
        MonsterFilter.Label(Harpy).Should().Be("Harpy · CR 1 · XP 200 · AC 12 · HP 10");
        MonsterFilter.Label(Spider with { Ac = null, AverageHp = 0 }).Should().Be("Giant Wolf Spider · CR 1/4 · XP 50");
    }

    private sealed class ListSource(IReadOnlyList<MonsterRef> all) : IEncounterMonsterSource
    {
        public int Lists;
        public Task<IReadOnlyList<MonsterRef>> FindAsync(
            DndVersion ed, double crGte, double crLte, string? theme, bool srdOnly, int limit, CancellationToken ct, string? environment = null) =>
            Task.FromResult(all);
        public Task<IReadOnlyList<MonsterRef>> ListAllAsync(DndVersion ed, CancellationToken ct)
        {
            Lists++;
            return Task.FromResult(all);
        }
    }

    [Fact]
    public async Task The_catalog_lists_once_per_edition_and_keeps_the_answer()
    {
        var source = new ListSource(Pool);
        var catalog = new MonsterCatalog(source, new FusionCache(new FusionCacheOptions()));

        var first = await catalog.GetAsync(DndVersion.Edition2014, TestContext.Current.CancellationToken);
        await catalog.GetAsync(DndVersion.Edition2014, TestContext.Current.CancellationToken);
        await catalog.GetAsync(DndVersion.Edition2024, TestContext.Current.CancellationToken);

        first.Select(m => m.Name).Should().StartWith(["Giant Wolf Spider"]);
        source.Lists.Should().Be(2);
    }

    // ---- live math ----

    private static readonly IReadOnlyList<int> FourFirstLevel = [1, 1, 1, 1];

    [Fact]
    public void Harpy_and_giant_wolf_spider_for_four_first_level_heroes_is_hard_2014()
    {
        var r = LiveRating.Compute(FourFirstLevel, [Harpy, Spider], DndVersion.Edition2014, Difficulty.Deadly);

        r.TotalXp.Should().Be(250);
        r.Multiplier.Should().Be(1.5);
        r.AdjustedXp.Should().Be(375);
        r.Band.Should().Be(Difficulty.Hard);
        r.Boundaries.Select(b => b.MinXp).Should().Equal(100, 200, 300, 400);
        r.XpToTarget.Should().Be(25);
        r.RoomText.Should().Be("+25 XP to Deadly");
    }

    [Fact]
    public void Adding_a_monster_changes_the_multiplier_and_the_room()
    {
        var r = LiveRating.Compute(FourFirstLevel, [Harpy, Spider, Goblin], DndVersion.Edition2014, Difficulty.Deadly);

        r.Multiplier.Should().Be(2.0); // three to six monsters
        r.AdjustedXp.Should().Be(600); // 300 x 2
    }

    [Fact]
    public void A_2024_encounter_has_no_multiplier_and_no_deadly_band()
    {
        var party = new[] { 5, 5, 5, 5 };

        var r = LiveRating.Compute(party, [Troll, Mon("Ogre", 2, 450)], DndVersion.Edition2024, Difficulty.Deadly);

        r.Multiplier.Should().Be(1.0);
        r.AdjustedXp.Should().Be(2250);
        r.Boundaries.Select(b => b.MinXp).Should().Equal(2000, 3000, 4400);
        r.Band.Should().Be(Difficulty.Easy);
        r.Target.Should().Be(Difficulty.Hard);
        r.RoomText.Should().Be("+2150 XP to Hard");
    }

    [Fact]
    public void Room_text_says_when_the_target_is_reached_or_passed()
    {
        LiveRating.Compute(FourFirstLevel, [Harpy, Spider], DndVersion.Edition2014, Difficulty.Hard).RoomText.Should().Be("Hard reached");
        LiveRating.Compute(FourFirstLevel, [Harpy, Spider], DndVersion.Edition2014, Difficulty.Medium).RoomText
            .Should().Be("Above Medium: already Hard");
        LiveRating.Compute(FourFirstLevel, [], DndVersion.Edition2014, Difficulty.Hard).RoomText.Should().Contain("Add a monster");
    }

    // ---- proposals ----

    private static EncounterMonster Line(MonsterRef m, int count) =>
        new(m.Id, m.Name, count, m.Cr, m.Xp, 0, m.AverageHp, null, m.Ac);

    private static IReadOnlyList<EncounterProposal> Resolve(IReadOnlyList<RawProposal> raw, params EncounterMonster[] current) =>
        ProposalResolver.Resolve(raw, current, Pool, FourFirstLevel, DndVersion.Edition2014, Difficulty.Deadly);

    [Fact]
    public void A_proposal_is_applied_and_rated_by_code()
    {
        var raw = new RawProposal("More", "Adds a ghoul.", [new ProposedChange("add", "ghoul", 2)]);

        var p = Resolve([raw], Line(Harpy, 1)).Single();

        p.Monsters.Select(m => (m.Name, m.Count)).Should().Equal(("Harpy", 1), ("Ghoul", 2));
        p.ChangeTexts.Should().Equal("+2 Ghoul");
        p.Rating.TotalXp.Should().Be(600);
        p.Rating.AdjustedXp.Should().Be(1200); // three monsters: x2 for a party of four
    }

    [Fact]
    public void An_unknown_monster_is_dropped_never_invented()
    {
        var raw = new RawProposal("Odd", "", [new ProposedChange("add", "Dragonborn Wizard of Doom", 3), new ProposedChange("add", "Zombie", 4)]);

        var p = Resolve([raw], Line(Harpy, 1)).Single();

        p.Dropped.Should().Be(1);
        p.Monsters.Select(m => m.Name).Should().Equal("Harpy", "Zombie");
    }

    [Fact]
    public void A_proposal_of_only_unknown_monsters_is_left_out()
    {
        Resolve([new RawProposal("x", "", [new ProposedChange("add", "Nothing Real", 1)])], Line(Harpy, 1)).Should().BeEmpty();
    }

    [Fact]
    public void Counts_are_clamped_and_set_zero_removes()
    {
        var raw = new RawProposal("Clamp", "", [new ProposedChange("add", "Goblin", 9999), new ProposedChange("set", "Harpy", 0)]);

        var p = Resolve([raw], Line(Harpy, 2), Line(Zombie, 1)).Single();

        p.Monsters.Single(m => m.Name == "Goblin").Count.Should().Be(ProposalResolver.MaxCount);
        p.Monsters.Should().NotContain(m => m.Name == "Harpy");
    }

    [Fact]
    public void Remove_takes_some_copies_or_the_whole_line()
    {
        var some = Resolve([new RawProposal("a", "", [new ProposedChange("remove", "Zombie", 1)])], Line(Zombie, 3), Line(Harpy, 1)).Single();
        some.Monsters.Single(m => m.Name == "Zombie").Count.Should().Be(2);

        var all = Resolve([new RawProposal("b", "", [new ProposedChange("remove", "Zombie", null)])], Line(Zombie, 3), Line(Harpy, 1)).Single();
        all.Monsters.Select(m => m.Name).Should().Equal("Harpy");
    }

    [Fact]
    public void A_proposal_that_changes_nothing_or_repeats_another_is_left_out_and_three_is_the_most()
    {
        var same = new RawProposal("same", "", [new ProposedChange("set", "Harpy", 1)]);
        var one = new RawProposal("1", "", [new ProposedChange("add", "Zombie", 1)]);
        var dup = new RawProposal("dup", "", [new ProposedChange("add", "zombie", 1)]);
        var two = new RawProposal("2", "", [new ProposedChange("add", "Zombie", 2)]);
        var three = new RawProposal("3", "", [new ProposedChange("add", "Zombie", 3)]);
        var four = new RawProposal("4", "", [new ProposedChange("add", "Zombie", 4)]);

        var result = Resolve([same, one, dup, two, three, four], Line(Harpy, 1));

        result.Select(p => p.Title).Should().Equal("1", "2", "3");
    }

    // ---- advisor ----

    private sealed class FakeChat(Func<IList<ChatMessage>, Task<string>> answer) : IChatClient
    {
        public List<string> Prompts { get; } = [];
        public ChatOptions? LastOptions { get; private set; }
        public TimeSpan Delay { get; init; }

        public async Task<ChatResponse> GetResponseAsync(
            IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
        {
            var list = messages.ToList();
            Prompts.Add(string.Join("\n", list.Select(m => m.Text)));
            LastOptions = options;
            if (Delay > TimeSpan.Zero) await Task.Delay(Delay, cancellationToken);
            return new ChatResponse(new ChatMessage(ChatRole.Assistant, await answer(list)));
        }

        public IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
            IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();

        public object? GetService(Type serviceType, object? serviceKey = null) => null;
        public void Dispose() { }
    }

    private static AdvisorContext Ctx() => new(
        FourFirstLevel, DndVersion.Edition2014, "swamp", "harpies", Difficulty.Deadly,
        [Line(Harpy, 1), Line(Spider, 1)],
        LiveRating.Compute(FourFirstLevel, [Harpy, Spider], DndVersion.Edition2014, Difficulty.Deadly));

    [Fact]
    public async Task A_comment_is_shown_and_the_prompt_carries_the_codes_numbers()
    {
        var chat = new FakeChat(_ => Task.FromResult("<think>hm</think>The harpy's song splits the party.  "));
        var advisor = new EncounterAdvisor(chat);

        var r = await advisor.CommentAsync(Ctx(), TestContext.Current.CancellationToken);

        r.Error.Should().BeNull();
        r.Text.Should().Be("The harpy's song splits the party.");
        chat.Prompts.Single().Should().Contain("1x Harpy, CR 1, 200 XP each").And.Contain("adjusted 375 XP").And.Contain("levels 1, 1, 1, 1");
    }

    [Fact]
    public async Task A_comment_needs_a_monster()
    {
        var advisor = new EncounterAdvisor(new FakeChat(_ => Task.FromResult("x")));

        (await advisor.CommentAsync(Ctx() with { Monsters = [] }, TestContext.Current.CancellationToken)).Error.Should().Be(EncounterAdvisor.NeedMonsters);
    }

    private const string ThreeProposals = """
        Here you go:
        ```json
        {"proposals":[
          {"title":"Deadlier","note":"A troll joins.","changes":[{"op":"add","monster":"Troll","count":1}]},
          {"title":"Undead","note":"Ghouls.","changes":[{"op":"add","monster":"Ghoul","count":2},{"op":"remove","monster":"Giant Wolf Spider"}]},
          {"title":"Swarm","note":"Zombies.","changes":[{"op":"add","monster":"Zombie","count":"4"},{"op":"add","monster":"Made Up Beast","count":2}]}
        ]}
        ```
        """;

    [Fact]
    public async Task Suggest_parses_proposals_and_the_app_rates_them()
    {
        var chat = new FakeChat(_ => Task.FromResult(ThreeProposals));
        var advisor = new EncounterAdvisor(chat);

        var r = await advisor.SuggestAsync(Ctx(), "make it deadly", Pool, TestContext.Current.CancellationToken);

        r.Error.Should().BeNull();
        r.Proposals.Select(p => p.Title).Should().Equal("Deadlier", "Undead", "Swarm");
        r.Proposals[0].Rating.TotalXp.Should().Be(2050);
        r.Proposals[2].Dropped.Should().Be(1);
        r.Proposals[2].Monsters.Single(m => m.Name == "Zombie").Count.Should().Be(4);
        chat.LastOptions!.ResponseFormat.Should().Be(ChatResponseFormat.Json);
        chat.Prompts.Single().Should().Contain("make it deadly").And.Contain("Ghoul (1)");
    }

    [Theory]
    [InlineData("I cannot help with that.")]
    [InlineData("{ \"proposals\": [ { oops")]
    [InlineData("{\"something\":\"else\"}")]
    public async Task Malformed_output_gives_a_friendly_message(string answer)
    {
        var advisor = new EncounterAdvisor(new FakeChat(_ => Task.FromResult(answer)));

        var r = await advisor.SuggestAsync(Ctx(), "more undead", Pool, TestContext.Current.CancellationToken);

        r.Proposals.Should().BeEmpty();
        r.Error.Should().Be(EncounterAdvisor.Unreadable);
    }

    [Fact]
    public async Task Proposals_that_all_name_unknown_monsters_give_the_nothing_usable_message()
    {
        var advisor = new EncounterAdvisor(new FakeChat(_ => Task.FromResult(
            """{"proposals":[{"title":"x","note":"","changes":[{"op":"add","monster":"Imaginary","count":1}]}]}""")));

        (await advisor.SuggestAsync(Ctx(), "", Pool, TestContext.Current.CancellationToken)).Error.Should().Be(EncounterAdvisor.NothingUsable);
    }

    [Fact]
    public async Task A_model_failure_is_a_message_not_an_exception()
    {
        var advisor = new EncounterAdvisor(new FakeChat(_ => throw new HttpRequestException("secret prompt text")));

        var r = await advisor.CommentAsync(Ctx(), TestContext.Current.CancellationToken);

        r.Error.Should().Be(EncounterAdvisor.Unavailable).And.NotContain("secret");
    }

    [Fact]
    public async Task A_slow_model_times_out_with_a_message()
    {
        var advisor = new EncounterAdvisor(
            new FakeChat(_ => Task.FromResult("late")) { Delay = TimeSpan.FromSeconds(30) }, null, TimeSpan.FromMilliseconds(50));

        (await advisor.CommentAsync(Ctx(), TestContext.Current.CancellationToken)).Error.Should().Be(EncounterAdvisor.TooSlow);
    }
}
