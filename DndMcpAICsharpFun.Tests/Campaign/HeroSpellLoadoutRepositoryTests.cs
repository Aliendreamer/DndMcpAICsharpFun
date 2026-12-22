using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;
using DndMcpAICsharpFun.Tests.Persistence;
using DndMcpAICsharpFun.Tests.TestDoubles;

using Microsoft.EntityFrameworkCore;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

using R = DndMcpAICsharpFun.Features.Campaigns.HeroSpellLoadoutRepository;

namespace DndMcpAICsharpFun.Tests.Campaign;

/// <summary>Spell loadouts behind row-level security: limits, spell checks, who writes, who reads.</summary>
[Collection("postgres")]
public sealed class HeroSpellLoadoutRepositoryTests(PostgresFixture pg) : IAsyncLifetime
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static readonly string[] Known = ["Fireball", "Shield", "Magic Missile", "Bless"];

    private readonly RecordingAnnouncer _live = new();

    private R Repo() => new(new TestDb(pg), TimeProvider.System, _live);

    public async ValueTask InitializeAsync() => await pg.ResetAsync();

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private async Task<long> HeroAsync(long? campaignId, long userId, IEnumerable<string>? spells = null)
    {
        await using var db = pg.NewContext();
        var hero = new Hero(0, campaignId, "Hero", DateTime.UtcNow) { UserId = userId, PracticeEdition = campaignId is null ? DndVersion.Edition2024 : null };
        db.Heroes.Add(hero);
        await db.SaveChangesAsync(Ct);
        var sheet = new CharacterSheet { SpellsKnown = (spells ?? Known).ToList() };
        db.HeroSnapshots.Add(new HeroSnapshot(0, hero.Id, 1, "L", 1, DateTime.UtcNow, sheet));
        await db.SaveChangesAsync(Ct);
        return hero.Id;
    }

    private async Task<(long Campaign, long Hero)> WorldAsync(bool archived = false)
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: archived);
        return (c, await HeroAsync(c, PlayerId));
    }

    private async Task<int> RowCountAsync()
    {
        await using var db = pg.NewContext();
        return await db.HeroSpellLoadouts.CountAsync(Ct);
    }

    [Fact]
    public async Task Owner_creates_lists_renames_sets_and_deletes()
    {
        var (_, hero) = await WorldAsync();
        using var _ = pg.Session.RunAsUser(PlayerId);

        var made = await Repo().CreateAsync(hero, "  Dungeon  ", ["fireball", "SHIELD"], Ct);
        made.Error.Should().BeNull();
        var id = made.Id!.Value;
        var list = await Repo().ListAsync(hero, Ct);
        list.Should().ContainSingle().Which.Should().Match<SpellLoadoutView>(
            v => v.Name == "Dungeon" && !v.IsActive && v.Spells.SequenceEqual(new[] { "Fireball", "Shield" }));

        (await Repo().RenameAsync(id, "Town", Ct)).Error.Should().BeNull();
        (await Repo().SetSpellsAsync(id, ["Bless"], Ct)).Error.Should().BeNull();
        (await Repo().ListAsync(hero, Ct)).Single().Should().Match<SpellLoadoutView>(
            v => v.Name == "Town" && v.Spells.SequenceEqual(new[] { "Bless" }));

        (await Repo().DeleteAsync(id, Ct)).Error.Should().BeNull();
        (await RowCountAsync()).Should().Be(0);
    }

    [Fact]
    public async Task Setting_the_same_spells_again_succeeds()
    {
        var (_, hero) = await WorldAsync();
        using var _ = pg.Session.RunAsUser(PlayerId);
        var id = (await Repo().CreateAsync(hero, "Dungeon", ["Bless"], Ct)).Id!.Value;

        _live.Campaigns.Clear();

        var again = await Repo().SetSpellsAsync(id, ["bless"], Ct);

        again.Error.Should().BeNull();
        _live.Campaigns.Should().BeEmpty("nothing changed");
    }

    [Fact]
    public async Task Name_limits()
    {
        var (_, hero) = await WorldAsync();
        using var _ = pg.Session.RunAsUser(PlayerId);

        (await Repo().CreateAsync(hero, "   ", [], Ct)).Error.Should().Be(R.NameRequired);
        (await Repo().CreateAsync(hero, new string('x', 61), [], Ct)).Error.Should().Be(R.NameTooLong);
        (await Repo().CreateAsync(hero, new string('x', 60), [], Ct)).Error.Should().BeNull();
        (await Repo().CreateAsync(hero, "A", [], Ct)).Error.Should().BeNull();
        (await Repo().CreateAsync(hero, " a ", [], Ct)).Error.Should().Be(R.NameTaken);

        var other = (await Repo().CreateAsync(hero, "B", [], Ct)).Id!.Value;
        (await Repo().RenameAsync(other, "A", Ct)).Error.Should().Be(R.NameTaken);
        (await Repo().RenameAsync(other, "B", Ct)).Error.Should().BeNull();
    }

    [Fact]
    public async Task Same_name_is_fine_on_another_hero()
    {
        var (c, hero) = await WorldAsync();
        var second = await HeroAsync(c, PlayerId);
        using var _ = pg.Session.RunAsUser(PlayerId);

        (await Repo().CreateAsync(hero, "Same", [], Ct)).Error.Should().BeNull();
        (await Repo().CreateAsync(second, "Same", [], Ct)).Error.Should().BeNull();
    }

    [Fact]
    public async Task At_most_ten_loadouts()
    {
        var (_, hero) = await WorldAsync();
        using var _ = pg.Session.RunAsUser(PlayerId);

        for (var i = 0; i < R.MaxLoadoutsPerHero; i++)
            (await Repo().CreateAsync(hero, $"L{i}", [], Ct)).Error.Should().BeNull();

        (await Repo().CreateAsync(hero, "One too many", [], Ct)).Error.Should().Be(R.TooManyLoadouts);
        (await RowCountAsync()).Should().Be(10);
    }

    [Fact]
    public async Task At_most_a_hundred_spells()
    {
        var many = Enumerable.Range(0, 101).Select(i => $"Spell {i}").ToList();
        var (c, _) = await WorldAsync();
        var hero = await HeroAsync(c, PlayerId, many);
        using var _ = pg.Session.RunAsUser(PlayerId);

        (await Repo().CreateAsync(hero, "Big", many, Ct)).Error.Should().Be(R.TooManySpells);
        (await Repo().CreateAsync(hero, "Max", many.Take(100).ToList(), Ct)).Error.Should().BeNull();
    }

    [Fact]
    public async Task Unknown_spell_is_refused_by_name()
    {
        var (_, hero) = await WorldAsync();
        using var _ = pg.Session.RunAsUser(PlayerId);

        var res = await Repo().CreateAsync(hero, "Bad", ["Fireball", "Wish"], Ct);
        res.Error.Should().Be(R.UnknownSpell("Wish"));
        res.Error.Should().Contain("Wish");
        (await RowCountAsync()).Should().Be(0);

        var ok = (await Repo().CreateAsync(hero, "Ok", ["Fireball"], Ct)).Id!.Value;
        (await Repo().SetSpellsAsync(ok, ["Wish"], Ct)).Error.Should().Contain("Wish");
    }

    [Theory]
    [InlineData(OwnerId)]
    [InlineData(CoDmId)]
    [InlineData(ViewerId)]
    [InlineData(StrangerId)]
    public async Task Others_cannot_write_even_through_the_repository(long user)
    {
        var (_, hero) = await WorldAsync();
        long id;
        using (pg.Session.RunAsUser(PlayerId))
            id = (await Repo().CreateAsync(hero, "Mine", ["Fireball"], Ct)).Id!.Value;
        _live.Campaigns.Clear();

        using var _ = pg.Session.RunAsUser(user);
        (await Repo().CreateAsync(hero, "Theirs", [], Ct)).Error.Should().NotBeNull();
        (await Repo().RenameAsync(id, "Hijack", Ct)).Error.Should().NotBeNull();
        (await Repo().SetSpellsAsync(id, ["Shield"], Ct)).Error.Should().NotBeNull();
        (await Repo().ActivateAsync(id, Ct)).Error.Should().NotBeNull();
        (await Repo().DeactivateAsync(hero, Ct)).Error.Should().BeNull();
        (await Repo().DeleteAsync(id, Ct)).Error.Should().NotBeNull();

        await using var db = pg.NewContext();
        var row = await db.HeroSpellLoadouts.SingleAsync(Ct);
        row.Should().Match<HeroSpellLoadout>(r => r.Name == "Mine" && !r.IsActive && r.Spells.SequenceEqual(new[] { "Fireball" }));
        _live.Campaigns.Should().BeEmpty();
    }

    [Fact]
    public async Task A_non_owner_cannot_deactivate_the_active_loadout()
    {
        var (_, hero) = await WorldAsync();
        using (pg.Session.RunAsUser(PlayerId))
        {
            var id = (await Repo().CreateAsync(hero, "Mine", [], Ct)).Id!.Value;
            await Repo().ActivateAsync(id, Ct);
        }

        using (pg.Session.RunAsUser(OwnerId))
            (await Repo().DeactivateAsync(hero, Ct)).Error.Should().Be(R.NotAllowed);

        (await Repo().ListAsync(hero, Ct)).Should().BeEmpty(); // runs as nobody: system default sees nothing, not an error
        await using var db = pg.NewContext();
        (await db.HeroSpellLoadouts.SingleAsync(Ct)).IsActive.Should().BeTrue();
    }

    [Theory]
    [InlineData(OwnerId)]
    [InlineData(CoDmId)]
    [InlineData(PlayerId)]
    [InlineData(ViewerId)]
    public async Task Members_list_loadouts(long user)
    {
        var (_, hero) = await WorldAsync();
        using (pg.Session.RunAsUser(PlayerId))
            await Repo().CreateAsync(hero, "Mine", ["Bless"], Ct);

        using var _ = pg.Session.RunAsUser(user);
        (await Repo().ListAsync(hero, Ct)).Should().ContainSingle().Which.Name.Should().Be("Mine");
    }

    [Fact]
    public async Task Stranger_of_a_private_campaign_sees_nothing()
    {
        var (_, hero) = await WorldAsync();
        using (pg.Session.RunAsUser(PlayerId))
            await Repo().CreateAsync(hero, "Mine", [], Ct);

        using var _ = pg.Session.RunAsUser(StrangerId);
        (await Repo().ListAsync(hero, Ct)).Should().BeEmpty();
    }

    [Fact]
    public async Task Practice_hero_is_visible_to_its_owner_only()
    {
        var hero = await HeroAsync(null, PlayerId);
        using (pg.Session.RunAsUser(PlayerId))
            (await Repo().CreateAsync(hero, "Mine", ["Bless"], Ct)).Error.Should().BeNull();

        foreach (var user in new[] { OwnerId, CoDmId, ViewerId, StrangerId })
        {
            using var _ = pg.Session.RunAsUser(user);
            (await Repo().ListAsync(hero, Ct)).Should().BeEmpty();
            (await Repo().CreateAsync(hero, "Nope", [], Ct)).Error.Should().NotBeNull();
        }

        using (pg.Session.RunAsUser(PlayerId))
            (await Repo().ListAsync(hero, Ct)).Should().ContainSingle();
        _live.Campaigns.Should().BeEmpty();
    }

    [Fact]
    public async Task Activate_switches_the_single_active_loadout()
    {
        var (_, hero) = await WorldAsync();
        using var _ = pg.Session.RunAsUser(PlayerId);
        var a = (await Repo().CreateAsync(hero, "A", [], Ct)).Id!.Value;
        var b = (await Repo().CreateAsync(hero, "B", [], Ct)).Id!.Value;

        (await Repo().ActivateAsync(a, Ct)).Error.Should().BeNull();
        (await Repo().ActivateAsync(b, Ct)).Error.Should().BeNull();
        (await Repo().ListAsync(hero, Ct)).Where(v => v.IsActive).Select(v => v.Id).Should().Equal(b);

        (await Repo().DeactivateAsync(hero, Ct)).Error.Should().BeNull();
        (await Repo().ListAsync(hero, Ct)).Should().OnlyContain(v => !v.IsActive);
    }

    [Fact]
    public async Task Database_allows_only_one_active_per_hero()
    {
        var (_, hero) = await WorldAsync();
        await using var db = pg.NewContext();
        db.HeroSpellLoadouts.Add(new HeroSpellLoadout { HeroId = hero, Name = "A", IsActive = true, CreatedAt = DateTime.UtcNow });
        db.HeroSpellLoadouts.Add(new HeroSpellLoadout { HeroId = hero, Name = "B", IsActive = true, CreatedAt = DateTime.UtcNow });

        await FluentActions.Awaiting(() => db.SaveChangesAsync(Ct)).Should().ThrowAsync<DbUpdateException>();
    }

    [Fact]
    public async Task Archived_campaign_refuses_writes_but_lists()
    {
        var (c, hero) = await WorldAsync();
        using (pg.Session.RunAsUser(PlayerId))
            await Repo().CreateAsync(hero, "Mine", [], Ct);
        await using (var db = pg.NewContext())
            await db.Campaigns.Where(x => x.Id == c).ExecuteUpdateAsync(s => s.SetProperty(x => x.ArchivedAt, DateTime.UtcNow), Ct);
        _live.Campaigns.Clear();

        using var _ = pg.Session.RunAsUser(PlayerId);
        (await Repo().CreateAsync(hero, "More", [], Ct)).Error.Should().NotBeNull();
        var id = (await Repo().ListAsync(hero, Ct)).Single().Id;
        (await Repo().RenameAsync(id, "X", Ct)).Error.Should().NotBeNull();
        (await Repo().DeleteAsync(id, Ct)).Error.Should().NotBeNull();
        (await RowCountAsync()).Should().Be(1);
        _live.Campaigns.Should().BeEmpty();
    }

    [Fact]
    public async Task Read_only_session_rethrows_look_only()
    {
        var (_, hero) = await WorldAsync();
        using var _ = pg.Session.RunAsUser(PlayerId, readOnly: true);

        await FluentActions.Awaiting(() => Repo().CreateAsync(hero, "Mine", [], Ct)).Should().ThrowAsync<LookOnlyException>();
        (await RowCountAsync()).Should().Be(0);
    }

    [Fact]
    public async Task Deleting_the_hero_removes_its_loadouts()
    {
        var (_, hero) = await WorldAsync();
        using (pg.Session.RunAsUser(PlayerId))
            await Repo().CreateAsync(hero, "Mine", [], Ct);

        await using var db = pg.NewContext();
        await db.Heroes.Where(h => h.Id == hero).ExecuteDeleteAsync(Ct);

        (await RowCountAsync()).Should().Be(0);
    }

    [Fact]
    public async Task Loadouts_follow_the_hero_to_another_campaign()
    {
        var (_, hero) = await WorldAsync();
        using (pg.Session.RunAsUser(PlayerId))
            await Repo().CreateAsync(hero, "Mine", ["Bless"], Ct);
        var next = await pg.CampaignAsync(OwnerId, "Next");
        await pg.MemberAsync(next, ViewerId, CampaignRole.Viewer);
        await pg.MemberAsync(next, PlayerId, CampaignRole.Player);
        await using (var db = pg.NewContext())
            await db.Heroes.Where(h => h.Id == hero).ExecuteUpdateAsync(s => s.SetProperty(h => h.CampaignId, next), Ct);

        using (pg.Session.RunAsUser(ViewerId))
            (await Repo().ListAsync(hero, Ct)).Should().ContainSingle();
        using (pg.Session.RunAsUser(CoDmId))
            (await Repo().ListAsync(hero, Ct)).Should().BeEmpty();
    }

    [Fact]
    public async Task A_campaign_hero_write_announces_after_commit()
    {
        var (c, hero) = await WorldAsync();
        using var _ = pg.Session.RunAsUser(PlayerId);

        var id = (await Repo().CreateAsync(hero, "Mine", [], Ct)).Id!.Value;
        await Repo().ActivateAsync(id, Ct);

        _live.Campaigns.Should().Contain((c, DndMcpAICsharpFun.Features.Live.CampaignPart.Party, hero));
        _live.Campaigns.Should().HaveCount(2);
    }

    [Fact]
    public async Task A_refused_write_does_not_announce()
    {
        var (_, hero) = await WorldAsync();
        using var _ = pg.Session.RunAsUser(ViewerId);

        await Repo().CreateAsync(hero, "Mine", [], Ct);

        _live.Campaigns.Should().BeEmpty();
    }

    [Fact]
    public async Task Each_saved_change_announces_the_party_once_and_nothing_to_switch_off_announces_nothing()
    {
        var (c, hero) = await WorldAsync();
        using var _ = pg.Session.RunAsUser(PlayerId);
        var id = (await Repo().CreateAsync(hero, "Mine", [], Ct)).Id!.Value;
        var one = (c, DndMcpAICsharpFun.Features.Live.CampaignPart.Party, (long?)hero);

        async Task AnnouncesOnce(Task<LoadoutResult> change)
        {
            (await change).Error.Should().BeNull();
            _live.Campaigns.Should().Equal(one);
            _live.Campaigns.Clear();
        }

        _live.Campaigns.Clear();
        await AnnouncesOnce(Repo().RenameAsync(id, "Town", Ct));
        await AnnouncesOnce(Repo().SetSpellsAsync(id, ["Bless"], Ct));
        await AnnouncesOnce(Repo().ActivateAsync(id, Ct));
        await AnnouncesOnce(Repo().DeactivateAsync(hero, Ct));
        (await Repo().DeactivateAsync(hero, Ct)).Should().Be(new LoadoutResult(null, null));
        _live.Campaigns.Should().BeEmpty();
        await AnnouncesOnce(Repo().DeleteAsync(id, Ct));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task A_name_taken_between_the_check_and_the_write_is_said_to_be_taken(bool creating)
    {
        var (_, hero) = await WorldAsync();
        using var _ = pg.Session.RunAsUser(PlayerId);
        var id = (await Repo().CreateAsync(hero, "Mine", [], Ct)).Id!.Value;
        _live.Campaigns.Clear();
        var racing = new RacingDbFactory(pg, creating ? "INSERT INTO" : "UPDATE", () => AddRowAsync(hero, "Town", false));
        var repo = new R(racing, TimeProvider.System, _live);

        var result = creating ? await repo.CreateAsync(hero, "Town", [], Ct) : await repo.RenameAsync(id, "Town", Ct);

        racing.Raced.Should().BeTrue();
        result.Should().Be(new LoadoutResult(null, R.NameTaken));
        _live.Campaigns.Should().BeEmpty();
    }

    [Fact]
    public async Task Another_loadout_made_active_at_the_same_time_reads_as_busy()
    {
        var (_, hero) = await WorldAsync();
        using var _ = pg.Session.RunAsUser(PlayerId);
        var id = (await Repo().CreateAsync(hero, "Mine", [], Ct)).Id!.Value;
        _live.Campaigns.Clear();
        // The second update of an activation is the one that switches the chosen loadout on.
        var racing = new RacingDbFactory(pg, "UPDATE", () => AddRowAsync(hero, "Other", true), skip: 1);

        var result = await new R(racing, TimeProvider.System, _live).ActivateAsync(id, Ct);

        racing.Raced.Should().BeTrue();
        result.Should().Be(new LoadoutResult(null, R.Busy));
        _live.Campaigns.Should().BeEmpty();
    }

    private async Task AddRowAsync(long hero, string name, bool active)
    {
        await using var db = pg.NewContext();
        db.HeroSpellLoadouts.Add(new HeroSpellLoadout { HeroId = hero, Name = name, IsActive = active, CreatedAt = DateTime.UtcNow });
        await db.SaveChangesAsync(Ct);
    }
}
