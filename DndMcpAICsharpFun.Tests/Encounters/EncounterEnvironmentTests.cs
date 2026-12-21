using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Dice;
using DndMcpAICsharpFun.Features.Encounters;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Encounters;

public sealed class EncounterEnvironmentTests
{
    private static readonly IReadOnlyList<int> Party = [5, 5, 5, 5];

    /// <summary>Like the real source: filters by environment first, then cuts to the limit; records what it was asked.</summary>
    private sealed class FakeSource(IReadOnlyList<MonsterRef> pool) : IEncounterMonsterSource
    {
        public int? LastLimit { get; private set; }
        public string? LastEnvironment { get; private set; }

        public Task<IReadOnlyList<MonsterRef>> FindAsync(
            DndVersion ed, double crGte, double crLte, string? theme, bool srdOnly, int limit, CancellationToken ct, string? environment = null)
        {
            LastLimit = limit;
            LastEnvironment = environment;
            IReadOnlyList<MonsterRef> found = [.. pool
                .Where(m => environment is null
                    || m.Environments!.Any(e => e.Equals(environment, StringComparison.OrdinalIgnoreCase)))
                .Take(limit)];
            return Task.FromResult(found);
        }
    }

    /// <summary>Always answers the same slot: <c>Min</c> picks the first item/slot, otherwise the last.</summary>
    private sealed class FixedRandom(bool last) : IRandomSource
    {
        public int Next(int minInclusive, int maxExclusive) => last ? maxExclusive - 1 : minInclusive;
    }

    private static MonsterRef M(string name, params string[] environments) =>
        new($"mm.monster.{name.ToLowerInvariant()}", name, 1, EncounterMath.CrToXp(1), Environments: environments);

    private static EncounterGenerator Generator(IReadOnlyList<MonsterRef> pool, bool lastSlot = false) =>
        new(new FakeSource(pool), new EncounterAssessor(), new FixedRandom(lastSlot));

    private static Task<BuiltEncounter> Build(
        EncounterGenerator g, string? environment = null, string? theme = null, bool variety = true) =>
        g.BuildAsync(Party, Difficulty.Medium, DndVersion.Edition2014, theme, null, null,
            TestContext.Current.CancellationToken, environment, variety);

    private static IReadOnlyList<MonsterRef> Filler(int count) =>
        [.. Enumerable.Range(0, count).Select(i => M($"Filler{i}", "desert"))];

    [Fact]
    public async Task Without_variety_there_is_no_automatic_environment_no_shuffle_and_the_original_cut()
    {
        var source = new FakeSource(Mixed);

        var result = await Build(new EncounterGenerator(source, new EncounterAssessor(), new FixedRandom(true)), variety: false);

        result.Environment.Should().BeNull();
        source.LastLimit.Should().Be(50);
        source.LastEnvironment.Should().BeNull();
        // Original order, last-slot random never consulted: the first candidate is the anchor.
        result.Assessment.Monsters[0].Name.Should().Be("Wolf");
    }

    [Fact]
    public async Task Without_variety_an_asked_environment_still_filters()
    {
        var result = await Build(Generator(Mixed), environment: "desert", variety: false);

        result.Environment.Should().Be("desert");
        result.Assessment.Monsters.Should().OnlyContain(m => m.Environments!.Contains("desert"));
    }

    [Fact]
    public async Task An_asked_environment_is_passed_to_the_source_so_candidates_past_the_cut_are_found()
    {
        IReadOnlyList<MonsterRef> pool = [.. Filler(80), M("Polar1", "arctic"), M("Polar2", "arctic")];
        var source = new FakeSource(pool);

        var result = await Build(new EncounterGenerator(source, new EncounterAssessor(), new FixedRandom(false)), environment: "arctic");

        source.LastEnvironment.Should().Be("arctic");
        result.Assessment.Monsters.Should().NotBeEmpty();
        result.Assessment.Monsters.Should().OnlyContain(m => m.Name.StartsWith("Polar"));
    }

    [Fact]
    public async Task The_automatic_pick_looks_past_the_first_fifty_candidates_then_cuts_back()
    {
        IReadOnlyList<MonsterRef> pool = [.. Filler(2), .. Enumerable.Range(0, 60).Select(i => M($"Mid{i}")),
            M("Polar1", "arctic"), M("Polar2", "arctic"), M("Polar3", "arctic")];
        var source = new FakeSource(pool);

        var result = await Build(new EncounterGenerator(source, new EncounterAssessor(), new FixedRandom(true)));

        source.LastLimit.Should().Be(200);
        result.Environment.Should().Be("arctic"); // only arctic has 3; desert has 2 (past-50 candidates counted)
        result.Assessment.Monsters.Should().OnlyContain(m => m.Name.StartsWith("Polar"));
    }

    private static readonly IReadOnlyList<MonsterRef> Mixed =
    [
        M("Wolf", "forest"), M("Bear", "forest", "hill"), M("Owlbear", "forest"), M("Elk", "forest", "grassland"),
        M("Camel", "desert"), M("Scorpion", "desert"),
        M("Kraken", "underwater"), M("Eel", "underwater"), M("Shark", "underwater"), M("Crab", "underwater"),
        M("Imp", "planar, nine hells"), M("Devil", "planar, nine hells"), M("Fiend", "planar, nine hells"),
        M("Drifter"),
    ];

    [Fact]
    public async Task No_environment_picks_one_shared_terrain_and_keeps_every_monster_to_it()
    {
        var result = await Build(Generator(Mixed));

        result.Environment.Should().Be("forest"); // the only non-underwater, non-planar one with 3+ candidates
        result.Assessment.Monsters.Should().NotBeEmpty();
        result.Assessment.Monsters.Should().OnlyContain(m => m.Environments!.Contains("forest"));
    }

    [Fact]
    public async Task Underwater_and_planar_are_never_picked_automatically()
    {
        var onlyOddOnes = Mixed.Where(m => m.Environments!.Any(e => e == "underwater" || e.StartsWith("planar"))).ToList();

        var result = await Build(Generator(onlyOddOnes));

        result.Environment.Should().BeNull();
        result.Assessment.Monsters.Should().NotBeEmpty(); // today's behaviour: any monster
    }

    [Fact]
    public async Task Fewer_than_three_in_every_environment_falls_back_to_unrestricted()
    {
        var result = await Build(Generator([M("Wolf", "forest"), M("Camel", "desert"), M("Drifter")]));

        result.Environment.Should().BeNull();
        result.Assessment.Monsters.Should().NotBeEmpty();
    }

    [Fact]
    public async Task Monsters_that_do_not_fit_the_budget_do_not_count_toward_an_environment()
    {
        var huge = new MonsterRef("mm.monster.dragon", "Dragon", 20, EncounterMath.CrToXp(20), Environments: ["arctic"]);
        MonsterRef[] pool = [huge with { Id = "d1" }, huge with { Id = "d2" }, huge with { Id = "d3" }, M("Wolf", "forest")];

        var result = await Build(Generator(pool));

        result.Environment.Should().BeNull(); // arctic has 3 but none fits Medium
    }

    [Fact]
    public async Task The_random_source_picks_among_qualifying_environments()
    {
        MonsterRef[] pool =
        [
            M("A1", "arctic"), M("A2", "arctic"), M("A3", "arctic"),
            M("F1", "forest"), M("F2", "forest"), M("F3", "forest"),
        ];

        (await Build(Generator(pool, lastSlot: false))).Environment.Should().Be("arctic");
        (await Build(Generator(pool, lastSlot: true))).Environment.Should().Be("forest");
    }

    [Fact]
    public async Task Asked_environment_keeps_only_monsters_listing_it_case_insensitively()
    {
        var result = await Build(Generator(Mixed), environment: "UnderWater");

        result.Environment.Should().Be("UnderWater");
        result.Assessment.Monsters.Should().NotBeEmpty();
        result.Assessment.Monsters.Should().OnlyContain(
            m => m.Environments!.Any(e => e.Equals("underwater", StringComparison.OrdinalIgnoreCase)));
    }

    [Fact]
    public async Task Asked_environment_with_no_monsters_says_so()
    {
        var result = await Build(Generator(Mixed), environment: "swamp");

        result.Assessment.Monsters.Should().BeEmpty();
        result.FullyMatched.Should().BeFalse();
        result.Environment.Should().Be("swamp");
        result.Note.Should().Be("No monsters live in the swamp environment at this level.");
    }

    [Fact]
    public async Task Asked_environment_and_theme_both_apply_and_the_note_names_both()
    {
        var result = await Build(Generator([]), environment: "swamp", theme: " ghoul ");

        result.Note.Should().Be("No monsters match \"ghoul\" in the swamp environment at this level.");
    }

    [Fact]
    public async Task Monsters_without_environment_data_are_ignored_when_one_is_asked_for()
    {
        var result = await Build(Generator([M("Drifter"), M("Wolf", "forest")]), environment: "forest");

        result.Assessment.Monsters.Should().OnlyContain(m => m.Name == "Wolf");
    }

    [Fact]
    public async Task Candidates_are_shuffled_per_build_so_a_reroll_differs()
    {
        // Same XP everywhere, so the greedy loop takes the first candidate it sees: the shuffle decides the anchor.
        MonsterRef[] pool = [M("One"), M("Two"), M("Three"), M("Four"), M("Five")];

        var first = await Build(Generator(pool, lastSlot: false));
        var second = await Build(Generator(pool, lastSlot: true));

        first.Assessment.Monsters[0].Name.Should().NotBe(second.Assessment.Monsters[0].Name);
    }

    [Fact]
    public async Task The_same_random_source_gives_the_same_build()
    {
        MonsterRef[] pool = [M("One"), M("Two"), M("Three"), M("Four"), M("Five")];

        var a = await Build(Generator(pool));
        var b = await Build(Generator(pool));

        a.Assessment.Monsters.Select(m => m.Id).Should().Equal(b.Assessment.Monsters.Select(m => m.Id));
    }
}
