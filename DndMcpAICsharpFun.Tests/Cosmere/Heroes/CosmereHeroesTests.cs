using System.Text.Json;

using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Cosmere;
using DndMcpAICsharpFun.Features.Cosmere.Heroes;
using DndMcpAICsharpFun.Features.Cosmere.Search;
using DndMcpAICsharpFun.Features.Dice;
using DndMcpAICsharpFun.Tests.Campaign;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Cosmere.Heroes;

public sealed class CosmereHeroLimitsTests
{
    [Fact]
    public async Task A_new_hero_keeps_the_limits_of_an_edit()
    {
        using var book = new MadeUpHandbook();
        var sheet = MadeUpRulebook.Whole() with { Goals = [new(new string('x', HeroEditRules.LongestLine + 1), 0)] };

        // Refused before anything is saved, so no database is needed.
        var made = await book.Heroes(new CosmereHeroRepository(null!, TimeProvider.System))
            .CreateAsync(1, "Tarn", CosmereWorld.Stormlight, null, sheet, Xunit.TestContext.Current.CancellationToken);

        made.HeroId.Should().BeNull();
        made.Problems.Should().Contain(p => p.Contains("goals"));
    }
}

/// <summary>The made-up handbook as the app has the real one: entries in the catalog and a rules list in a file.</summary>
public sealed class MadeUpHandbook : ICosmereCatalog, IDisposable
{
    private readonly string _directory = Directory.CreateTempSubdirectory("hero-rules").FullName;
    private readonly string _slug;
    private readonly IReadOnlyList<CosmereEntry> _entries;

    public MadeUpHandbook(CosmereWorld world = CosmereWorld.Stormlight)
    {
        _slug = world.CoreBooks()[0];
        File.WriteAllText(RulesFile, JsonSerializer.Serialize(MadeUpRulebook.Book.Rules, CosmereJson.Options));
        _entries = [.. MadeUpRulebook.Entries.Select(r => new CosmereEntry(_slug, _slug, world.ToString(), null, r, "", "", 1, false))];
    }

    public string RulesFile => Path.Combine(_directory, _slug + ".hero-rules.json");

    public CosmereHeroes Heroes(CosmereHeroRepository repository) => new(
        this, repository, new Sixes(), Options.Create(new CosmereHeroOptions { RulesDirectory = _directory }), NullLogger<CosmereHeroes>.Instance);

    public Task<IReadOnlyList<CosmereEntry>> AllAsync(CancellationToken ct) => Task.FromResult(_entries);

    public Task<IReadOnlyList<CosmereEntry>> AllForTheFillAsync(CancellationToken ct) => throw new NotSupportedException();

    public void Dispose() => Directory.Delete(_directory, recursive: true);

    private sealed class Sixes : IRandomSource
    {
        public int Next(int minInclusive, int maxExclusive) => maxExclusive - 1;
    }
}

[Collection("postgres")]
public sealed class CosmereHeroesTests(PostgresFixture pg) : IAsyncLifetime
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private readonly CosmereHeroRepository _repo = new(new TestDb(pg), TimeProvider.System);
    private readonly MadeUpHandbook _book = new();

    public async ValueTask InitializeAsync() => await pg.ResetAsync();

    public ValueTask DisposeAsync()
    {
        _book.Dispose();
        return ValueTask.CompletedTask;
    }

    private static CosmereSheet Chosen() => MadeUpRulebook.Whole() with
    {
        Kit = MadeUpRulebook.TravelKit,
        Equipment = [new("Oar", RecordId: MadeUpRulebook.Oar)],
        Expertises = [.. MadeUpRulebook.Whole().Expertises, new(ExpertiseKind.Utility, "Knots")],
    };

    private async Task<HeroMade> MakeAsync(CosmereSheet sheet, string name = "Tarn", int? era = null)
    {
        using var _ = pg.Session.RunAsUser(PlayerId);
        return await _book.Heroes(_repo).CreateAsync(PlayerId, name, CosmereWorld.Stormlight, era, sheet, Ct);
    }

    [Fact]
    public async Task A_whole_hero_is_saved_with_its_kit_and_full_values()
    {
        var made = await MakeAsync(Chosen());

        using var _ = pg.Session.RunAsUser(PlayerId);
        var hero = (await _repo.MineAsync(PlayerId, Ct)).Should().ContainSingle().Which;
        using var scope = new AssertionScope();
        made.Problems.Should().BeEmpty();
        hero.Hero.Id.Should().Be(made.HeroId);
        hero.Version.Sheet.Equipment.Select(i => i.Name).Should().StartWith(["Oar", "Plate Coat"]);
        // Level 1 gives 7 and Strength 2; focus is 3 and Willpower 2; three sixes for the money.
        (hero.State.Health, hero.State.Focus, hero.State.Investiture, hero.State.Money).Should().Be((9, 5, 0, 18m));
    }

    [Fact]
    public async Task A_hero_the_book_does_not_allow_is_not_saved()
    {
        var chosen = Chosen();
        List<HeroMade> refused =
        [
            await MakeAsync(chosen with { SkillRanks = new Dictionary<string, int> { ["Climbing"] = 3, ["Riddles"] = 2 } }),
            await MakeAsync(chosen with { Talents = [new(MadeUpRulebook.Walk, 1)] }),
            await MakeAsync(chosen with { Kit = null }),
            await MakeAsync(chosen with { Equipment = [new("Crown")] }),
            await MakeAsync(chosen, name: " "),
            await MakeAsync(chosen, era: 2),
        ];

        using var _ = pg.Session.RunAsUser(PlayerId);
        using var scope = new AssertionScope();
        refused.Should().OnlyContain(r => r.HeroId == null && r.Problems.Count > 0);
        (await _repo.MineAsync(PlayerId, Ct)).Should().BeEmpty();
    }

    [Fact]
    public async Task A_level_or_a_number_sent_with_a_new_hero_is_not_taken()
    {
        var sent = Chosen() with { Level = 1, Ideals = 1, Adjustments = new Dictionary<CosmereNumber, int> { [CosmereNumber.Health] = 50 } };
        var made = await MakeAsync(sent);

        using var _ = pg.Session.RunAsUser(PlayerId);
        var hero = (await _repo.GetAsync(made.HeroId!.Value, Ct))!;
        (hero.Version.Sheet.Ideals, hero.Version.Sheet.Adjustments.Count, hero.State.Health).Should().Be((0, 0, 9));
    }

    [Fact]
    public async Task Without_its_rules_a_world_makes_no_hero()
    {
        await File.WriteAllBytesAsync(_book.RulesFile, [0, .. "GITCRYPT\0"u8], Ct);

        (await MakeAsync(Chosen())).Should().BeEquivalentTo(new HeroMade(null, [CosmereHeroes.NoBook]));
    }
}