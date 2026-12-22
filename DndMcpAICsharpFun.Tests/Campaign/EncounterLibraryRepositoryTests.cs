using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Encounters;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;
using DndMcpAICsharpFun.Tests.Persistence;
using DndMcpAICsharpFun.Tests.TestDoubles;

using Microsoft.EntityFrameworkCore;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

using R = DndMcpAICsharpFun.Features.Encounters.EncounterLibraryRepository;

namespace DndMcpAICsharpFun.Tests.Campaign;

/// <summary>The encounter library behind row-level security: limits, who reads and writes, copies kept in a campaign, links, live announcements.</summary>
[Collection("postgres")]
public sealed class EncounterLibraryRepositoryTests(PostgresFixture pg) : IAsyncLifetime
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private readonly RecordingAnnouncer _live = new();

    private R Repo() => new(new TestDb(pg), TimeProvider.System, _live);

    public async ValueTask InitializeAsync() => await pg.ResetAsync();

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private static EncounterMonster Goblins(int count = 3) => new("goblin", "Goblin", count, 0.25, 50, 2, 7, "2d6", 15);

    private static EncounterDraft Draft(string name = "Ambush", params EncounterMonster[] monsters) => new(
        name, DndVersion.Edition2014, monsters.Length == 0 ? [Goblins(), new("wolf", "Wolf", 1, 0.25, 50)] : monsters,
        Difficulty.Hard, Difficulty.Medium, 300, 600, "forest", "beasts", [3, 3, 3, 3]);

    private async Task<long> SaveAs(long user, string name = "Ambush")
    {
        using var _ = pg.Session.RunAsUser(user);
        var res = await Repo().SaveAsync(user, Draft(name), Ct);
        res.Error.Should().BeNull();
        return res.Id!.Value;
    }

    private async Task<int> RowsAsync()
    {
        await using var db = pg.NewContext();
        return await db.SavedEncounters.CountAsync(Ct);
    }

    private async Task<int> CopiesAsync()
    {
        await using var db = pg.NewContext();
        return await db.CampaignEncounters.CountAsync(Ct);
    }

    [Fact]
    public async Task Page_is_newest_change_first_with_the_total_and_an_empty_page_past_the_end()
    {
        for (var i = 1; i <= 25; i++) await SaveAs(OwnerId, $"Enc {i:00}");
        using var _ = pg.Session.RunAsUser(OwnerId);

        var first = await Repo().ListPageAsync(OwnerId, null, 1, R.PageSize, Ct);
        first.Total.Should().Be(25);
        first.Items.Should().HaveCount(20);
        first.Items[0].Name.Should().Be("Enc 25");
        first.Items[19].Name.Should().Be("Enc 06");
        var second = await Repo().ListPageAsync(OwnerId, null, 2, R.PageSize, Ct);
        second.Items.Select(e => e.Name).Should().Equal("Enc 05", "Enc 04", "Enc 03", "Enc 02", "Enc 01");
        var beyond = await Repo().ListPageAsync(OwnerId, null, 9, R.PageSize, Ct);
        beyond.Items.Should().BeEmpty();
        beyond.Total.Should().Be(25);

        await Repo().RenameAsync(first.Items[19].Id, "Enc 06 renamed", Ct);
        (await Repo().ListPageAsync(OwnerId, null, 1, R.PageSize, Ct)).Items[0].Name.Should().Be("Enc 06 renamed", "an edit moves it to the front");
    }

    [Fact]
    public async Task Page_filter_is_a_case_blind_contains_and_percent_and_underscore_are_plain()
    {
        await SaveAs(OwnerId, "Goblin Ambush");
        await SaveAs(OwnerId, "goblin lair");
        await SaveAs(OwnerId, "100% wolves");
        await SaveAs(OwnerId, "a_b");
        await SaveAs(OwnerId, "axb");
        await SaveAs(OwnerId, "back\\slash");
        using var _ = pg.Session.RunAsUser(OwnerId);

        var gob = await Repo().ListPageAsync(OwnerId, "  GOBLIN ", 1, 20, Ct);
        gob.Items.Select(e => e.Name).Should().BeEquivalentTo("Goblin Ambush", "goblin lair");
        gob.Total.Should().Be(2);
        (await Repo().ListPageAsync(OwnerId, "%", 1, 20, Ct)).Items.Select(e => e.Name).Should().Equal("100% wolves");
        (await Repo().ListPageAsync(OwnerId, "_", 1, 20, Ct)).Items.Select(e => e.Name).Should().Equal("a_b");
        (await Repo().ListPageAsync(OwnerId, "\\", 1, 20, Ct)).Items.Select(e => e.Name).Should().Equal("back\\slash");
        (await Repo().ListPageAsync(OwnerId, "zzz", 1, 20, Ct)).Total.Should().Be(0);
    }

    [Fact]
    public async Task Page_never_shows_another_users_encounters()
    {
        await SaveAs(OwnerId, "Mine");
        await SaveAs(CoDmId, "Theirs");
        using var _ = pg.Session.RunAsUser(OwnerId);

        var page = await Repo().ListPageAsync(OwnerId, null, 1, 20, Ct);
        page.Items.Select(e => e.Name).Should().Equal("Mine");
        page.Total.Should().Be(1);
        (await Repo().ListPageAsync(CoDmId, null, 1, 20, Ct)).Total.Should().Be(0, "row-level security hides rows from other users even when asked for");
    }

    [Fact]
    public async Task Page_loads_used_in_only_for_the_encounters_on_it()
    {
        var c1 = await pg.CampaignAsync(OwnerId, "Alpha");
        var old = await SaveAs(OwnerId, "Old");
        var recent = await SaveAs(OwnerId, "Recent");
        using var _ = pg.Session.RunAsUser(OwnerId);
        await Repo().UseInCampaignAsync(OwnerId, old, c1, Ct);
        await Repo().UseInCampaignAsync(OwnerId, recent, c1, Ct);

        var page = await Repo().ListPageAsync(OwnerId, null, 1, 1, Ct);
        page.Items.Should().ContainSingle().Which.Name.Should().Be("Recent");
        page.Items[0].UsedIn.Should().ContainSingle().Which.CampaignName.Should().Be("Alpha");
        page.Total.Should().Be(2);
    }

    [Fact]
    public async Task Owner_saves_lists_updates_renames_and_deletes()
    {
        using var _ = pg.Session.RunAsUser(OwnerId);

        var made = await Repo().SaveAsync(OwnerId, Draft("  Ambush  "), Ct);
        made.Error.Should().BeNull();
        var id = made.Id!.Value;
        var list = (await Repo().ListPageAsync(OwnerId, null, 1, 100, Ct)).Items;
        var view = list.Should().ContainSingle().Which;
        view.Name.Should().Be("Ambush");
        view.Edition.Should().Be(DndVersion.Edition2014);
        view.Target.Should().Be(Difficulty.Hard);
        view.Rated.Should().Be(Difficulty.Medium);
        view.TotalXp.Should().Be(300);
        view.AdjustedXp.Should().Be(600);
        view.Environment.Should().Be("forest");
        view.Theme.Should().Be("beasts");
        view.PartyLevels.Should().Equal(3, 3, 3, 3);
        view.Monsters.Should().Equal(Goblins(), new EncounterMonster("wolf", "Wolf", 1, 0.25, 50));
        view.UsedIn.Should().BeEmpty();

        (await Repo().RenameAsync(id, "Night ambush", Ct)).Error.Should().BeNull();
        var changed = Draft("Night ambush", Goblins(5));
        (await Repo().UpdateAsync(id, changed with { Rated = Difficulty.Deadly }, Ct)).Error.Should().BeNull();
        var after = (await Repo().ListPageAsync(OwnerId, null, 1, 100, Ct)).Items.Single();
        after.Name.Should().Be("Night ambush");
        after.Rated.Should().Be(Difficulty.Deadly);
        after.Monsters.Should().ContainSingle().Which.Count.Should().Be(5);
        after.UpdatedAt.Should().BeOnOrAfter(after.CreatedAt);

        (await Repo().DeleteAsync(id, Ct)).Error.Should().BeNull();
        (await RowsAsync()).Should().Be(0);
    }

    [Fact]
    public async Task Name_rules()
    {
        using var _ = pg.Session.RunAsUser(OwnerId);

        (await Repo().SaveAsync(OwnerId, Draft("   "), Ct)).Error.Should().Be(R.NameRequired);
        (await Repo().SaveAsync(OwnerId, Draft(new string('x', 81)), Ct)).Error.Should().Be(R.NameTooLong);
        (await Repo().SaveAsync(OwnerId, Draft(new string('x', 80)), Ct)).Error.Should().BeNull();
        (await Repo().SaveAsync(OwnerId, Draft("A"), Ct)).Error.Should().BeNull();
        (await Repo().SaveAsync(OwnerId, Draft(" a "), Ct)).Error.Should().Be(R.NameTaken);

        var other = (await Repo().SaveAsync(OwnerId, Draft("B"), Ct)).Id!.Value;
        (await Repo().RenameAsync(other, "A", Ct)).Error.Should().Be(R.NameTaken);
        (await Repo().RenameAsync(other, "", Ct)).Error.Should().Be(R.NameRequired);
        (await Repo().RenameAsync(other, "B", Ct)).Error.Should().BeNull();
        (await Repo().UpdateAsync(other, Draft("a"), Ct)).Error.Should().Be(R.NameTaken);
    }

    [Fact]
    public async Task Another_user_may_use_the_same_name()
    {
        await SaveAs(OwnerId, "Same");
        await SaveAs(CoDmId, "Same");
        (await RowsAsync()).Should().Be(2);
    }

    [Fact]
    public async Task Draft_limits()
    {
        using var _ = pg.Session.RunAsUser(OwnerId);

        (await Repo().SaveAsync(OwnerId, Draft("none") with { Monsters = [] }, Ct)).Error.Should().Be(R.NoMonsters);
        var thirty = Enumerable.Range(0, 30).Select(i => new EncounterMonster($"m{i}", $"M{i}", 1, 1, 200)).ToArray();
        (await Repo().SaveAsync(OwnerId, Draft("thirty", thirty), Ct)).Error.Should().BeNull();
        (await Repo().SaveAsync(OwnerId, Draft("thirty-one", [.. thirty, new("x", "X", 1, 1, 200)]), Ct)).Error.Should().Be(R.TooManyLines);
        (await Repo().SaveAsync(OwnerId, Draft("zero", Goblins(0)), Ct)).Error.Should().Be(R.BadMonster);
        (await Repo().SaveAsync(OwnerId, Draft("many", Goblins(101)), Ct)).Error.Should().Be(R.BadMonster);
        (await Repo().SaveAsync(OwnerId, Draft("hundred", Goblins(100)), Ct)).Error.Should().BeNull();
        (await Repo().SaveAsync(OwnerId, Draft("no party") with { PartyLevels = [] }, Ct)).Error.Should().Be(R.BadParty);
        (await Repo().SaveAsync(OwnerId, Draft("level 21") with { PartyLevels = [21] }, Ct)).Error.Should().Be(R.BadParty);
        (await Repo().SaveAsync(OwnerId, Draft("eleven") with { PartyLevels = Enumerable.Repeat(1, 11).ToList() }, Ct)).Error.Should().Be(R.BadParty);
    }

    [Fact]
    public async Task At_most_two_hundred_encounters_per_user()
    {
        await using (var db = pg.NewContext())
        {
            var now = DateTime.UtcNow;
            for (var i = 0; i < R.MaxEncountersPerUser; i++)
                db.SavedEncounters.Add(new SavedEncounter { UserId = OwnerId, Name = $"E{i}", Monsters = [Goblins()], PartyLevels = [1], CreatedAt = now, UpdatedAt = now });
            await db.SaveChangesAsync(Ct);
        }

        using var _ = pg.Session.RunAsUser(OwnerId);
        (await Repo().SaveAsync(OwnerId, Draft("One too many"), Ct)).Error.Should().Be(R.TooManyEncounters);
        (await RowsAsync()).Should().Be(200);

        using var __ = pg.Session.RunAsUser(CoDmId);
        (await Repo().SaveAsync(CoDmId, Draft("Mine"), Ct)).Error.Should().BeNull();
    }

    [Fact]
    public async Task Nobody_else_reads_or_writes_an_encounter()
    {
        var id = await SaveAs(OwnerId);
        using var _ = pg.Session.RunAsUser(StrangerId);

        (await Repo().ListPageAsync(OwnerId, null, 1, 100, Ct)).Items.Should().BeEmpty();
        (await Repo().RenameAsync(id, "Mine now", Ct)).Error.Should().Be(R.NotFound);
        (await Repo().UpdateAsync(id, Draft("Mine now"), Ct)).Error.Should().Be(R.NotFound);
        (await Repo().DeleteAsync(id, Ct)).Error.Should().Be(R.NotFound);
        // Writing a row under another user's id is refused by the policy.
        (await Repo().SaveAsync(OwnerId, Draft("Forged"), Ct)).Error.Should().Be(R.NotAllowed);

        (await RowsAsync()).Should().Be(1);
        await using var db = pg.NewContext();
        (await db.SavedEncounters.SingleAsync(Ct)).Name.Should().Be("Ambush");
    }

    [Theory]
    [InlineData(CampaignRole.Owner, true)]
    [InlineData(CampaignRole.CoDm, true)]
    [InlineData(CampaignRole.Player, false)]
    [InlineData(CampaignRole.Viewer, false)]
    public async Task Only_the_owner_and_co_dm_keep_an_encounter_in_a_campaign(CampaignRole role, bool allowed)
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        var user = role switch { CampaignRole.Owner => OwnerId, CampaignRole.CoDm => CoDmId, CampaignRole.Player => PlayerId, _ => ViewerId };
        var id = await SaveAs(user);
        using var _ = pg.Session.RunAsUser(user);

        var res = await Repo().UseInCampaignAsync(user, id, c, Ct);

        if (allowed)
        {
            res.Error.Should().BeNull();
            (await Repo().ListForCampaignAsync(c, Ct)).Should().ContainSingle().Which.Name.Should().Be("Ambush");
        }
        else
        {
            res.Error.Should().Be(R.CampaignNotAllowed);
            (await CopiesAsync()).Should().Be(0);
        }
    }

    [Fact]
    public async Task A_stranger_and_a_public_campaign_visitor_cannot_use_an_encounter()
    {
        var c = await SeedCampaignAsync(pg, isPublic: true, archived: false);
        var id = await SaveAs(StrangerId);
        using var _ = pg.Session.RunAsUser(StrangerId);

        (await Repo().UseInCampaignAsync(StrangerId, id, c, Ct)).Error.Should().Be(R.CampaignNotAllowed);
        (await CopiesAsync()).Should().Be(0);
    }

    [Fact]
    public async Task An_archived_campaign_refuses_new_copies_and_removals()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        var id = await SaveAs(OwnerId);
        long copy;
        using (pg.Session.RunAsUser(OwnerId))
            copy = (await Repo().UseInCampaignAsync(OwnerId, id, c, Ct)).Id!.Value;
        await using (var db = pg.NewContext())
            await db.Campaigns.Where(x => x.Id == c).ExecuteUpdateAsync(s => s.SetProperty(x => x.ArchivedAt, DateTime.UtcNow), Ct);
        _live.Campaigns.Clear();

        using var _ = pg.Session.RunAsUser(OwnerId);
        (await Repo().UseInCampaignAsync(OwnerId, id, c, Ct)).Error.Should().Be(R.CampaignNotAllowed);
        (await Repo().RemoveFromCampaignAsync(copy, Ct)).Error.Should().NotBeNull();
        (await CopiesAsync()).Should().Be(1);
        (await Repo().DmCampaignsAsync(OwnerId, Ct)).Should().BeEmpty();
        _live.Campaigns.Should().BeEmpty();
    }

    [Fact]
    public async Task Only_your_own_encounter_can_be_used()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        var ownersEncounter = await SaveAs(OwnerId);
        using var _ = pg.Session.RunAsUser(CoDmId);

        (await Repo().UseInCampaignAsync(CoDmId, ownersEncounter, c, Ct)).Error.Should().Be(R.NotFound);
        (await Repo().UseInCampaignAsync(CoDmId, 9999, c, Ct)).Error.Should().Be(R.NotFound);
        (await CopiesAsync()).Should().Be(0);
    }

    [Fact]
    public async Task A_forged_insert_cannot_name_another_users_encounter_or_adder()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        var ownersEncounter = await SaveAs(OwnerId);
        using var _ = pg.Session.RunAsUser(CoDmId);

        await using var db = new TestDb(pg).CreateDbContext();
        db.CampaignEncounters.Add(new CampaignEncounter { CampaignId = c, SourceEncounterId = ownersEncounter, AddedByUserId = CoDmId, Name = "x", Monsters = [Goblins()], PartyLevels = [1], AddedAt = DateTime.UtcNow });
        await FluentActions.Awaiting(() => db.SaveChangesAsync(Ct)).Should().ThrowAsync<DbUpdateException>();

        await using var db2 = new TestDb(pg).CreateDbContext();
        db2.CampaignEncounters.Add(new CampaignEncounter { CampaignId = c, SourceEncounterId = null, AddedByUserId = OwnerId, Name = "x", Monsters = [Goblins()], PartyLevels = [1], AddedAt = DateTime.UtcNow });
        await FluentActions.Awaiting(() => db2.SaveChangesAsync(Ct)).Should().ThrowAsync<DbUpdateException>();
        (await CopiesAsync()).Should().Be(0);
    }

    [Fact]
    public async Task A_copy_never_follows_its_source()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        var id = await SaveAs(OwnerId);
        using var _ = pg.Session.RunAsUser(OwnerId);
        await Repo().UseInCampaignAsync(OwnerId, id, c, Ct);

        await Repo().UpdateAsync(id, Draft("Renamed", Goblins(9)) with { Rated = Difficulty.Deadly, TotalXp = 9999 }, Ct);
        var edited = (await Repo().ListForCampaignAsync(c, Ct)).Single();
        edited.Name.Should().Be("Ambush");
        edited.Monsters.Should().Equal(Goblins(), new EncounterMonster("wolf", "Wolf", 1, 0.25, 50));
        edited.Rated.Should().Be(Difficulty.Medium);
        edited.TotalXp.Should().Be(300);
        edited.SourceEncounterId.Should().Be(id);
        edited.SourceName.Should().Be("Renamed");

        await Repo().DeleteAsync(id, Ct);
        var deleted = (await Repo().ListForCampaignAsync(c, Ct)).Single();
        deleted.Name.Should().Be("Ambush");
        deleted.Monsters.Should().HaveCount(2);
        deleted.SourceEncounterId.Should().BeNull();
        deleted.SourceName.Should().BeNull();
        deleted.PartyLevels.Should().Equal(3, 3, 3, 3);
        deleted.Edition.Should().Be(DndVersion.Edition2014);
    }

    [Fact]
    public async Task The_encounter_lists_the_campaigns_that_use_it_and_the_copy_names_its_source()
    {
        var c1 = await pg.CampaignAsync(OwnerId, "Zeta");
        var c2 = await pg.CampaignAsync(OwnerId, "Alpha");
        var id = await SaveAs(OwnerId);
        await SaveAs(OwnerId, "Unused");
        using var _ = pg.Session.RunAsUser(OwnerId);
        await Repo().UseInCampaignAsync(OwnerId, id, c1, Ct);
        await Repo().UseInCampaignAsync(OwnerId, id, c2, Ct);
        await Repo().UseInCampaignAsync(OwnerId, id, c2, Ct);

        var list = (await Repo().ListPageAsync(OwnerId, null, 1, 100, Ct)).Items;
        list.Single(e => e.Name == "Ambush").UsedIn.Select(u => u.CampaignName).Should().Equal("Alpha", "Zeta");
        list.Single(e => e.Name == "Unused").UsedIn.Should().BeEmpty();
        var copy = (await Repo().ListForCampaignAsync(c1, Ct)).Single();
        copy.SourceEncounterId.Should().Be(id);
        copy.SourceName.Should().Be("Ambush");

        await Repo().DeleteAsync(id, Ct);
        (await Repo().ListPageAsync(OwnerId, null, 1, 100, Ct)).Items.Single().UsedIn.Should().BeEmpty();
        (await Repo().ListForCampaignAsync(c1, Ct)).Single().SourceName.Should().BeNull();
    }

    [Fact]
    public async Task Only_dms_read_the_copies_and_a_demoted_user_loses_the_link()
    {
        var c = await SeedCampaignAsync(pg, isPublic: true, archived: false);
        var id = await SaveAs(CoDmId);
        using (pg.Session.RunAsUser(CoDmId))
            await Repo().UseInCampaignAsync(CoDmId, id, c, Ct);

        foreach (var who in new[] { OwnerId, CoDmId })
        {
            using var _ = pg.Session.RunAsUser(who);
            (await Repo().ListForCampaignAsync(c, Ct)).Should().ContainSingle();
        }

        // The Owner does not own the source: the copy shows its own name, and the adder's name is the account's.
        using (pg.Session.RunAsUser(OwnerId))
        {
            var view = (await Repo().ListForCampaignAsync(c, Ct)).Single();
            view.SourceEncounterId.Should().Be(id);
            view.SourceName.Should().Be("Ambush");
        }

        foreach (var who in new[] { PlayerId, ViewerId, StrangerId })
        {
            using var _ = pg.Session.RunAsUser(who);
            (await Repo().ListForCampaignAsync(c, Ct)).Should().BeEmpty("players, viewers and visitors do not see the DM's encounters");
        }

        await using (var db = pg.NewContext())
            await db.CampaignMembers.Where(m => m.CampaignId == c && m.UserId == CoDmId)
                .ExecuteUpdateAsync(s => s.SetProperty(m => m.Role, CampaignRole.Player), Ct);
        using var __ = pg.Session.RunAsUser(CoDmId);
        (await Repo().ListPageAsync(CoDmId, null, 1, 100, Ct)).Items.Single().UsedIn.Should().BeEmpty("a Player cannot see the campaign's copies");
        (await Repo().ListForCampaignAsync(c, Ct)).Should().BeEmpty();
    }

    [Fact]
    public async Task Dm_campaigns_are_the_ones_the_user_runs()
    {
        var run = await pg.CampaignAsync(OwnerId, "Run");
        var coRun = await pg.CampaignAsync(PlayerId, "Co-run");
        await pg.MemberAsync(coRun, OwnerId, CampaignRole.CoDm);
        var play = await pg.CampaignAsync(PlayerId, "Play");
        await pg.MemberAsync(play, OwnerId, CampaignRole.Player);
        var invited = await pg.CampaignAsync(PlayerId, "Invited");
        await pg.MemberAsync(invited, OwnerId, CampaignRole.CoDm, MembershipStatus.Invited);
        await pg.CampaignAsync(OwnerId, "Old", archivedAt: DateTime.UtcNow);
        using var _ = pg.Session.RunAsUser(OwnerId);

        (await Repo().DmCampaignsAsync(OwnerId, Ct)).Select(x => x.Id).Should().Equal(coRun, run);
    }

    [Fact]
    public async Task A_dm_removes_a_copy_and_the_source_stays()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        var id = await SaveAs(OwnerId);
        long copy;
        using (pg.Session.RunAsUser(OwnerId))
            copy = (await Repo().UseInCampaignAsync(OwnerId, id, c, Ct)).Id!.Value;

        using (pg.Session.RunAsUser(PlayerId))
            (await Repo().RemoveFromCampaignAsync(copy, Ct)).Error.Should().NotBeNull();
        (await CopiesAsync()).Should().Be(1);

        using (pg.Session.RunAsUser(CoDmId))
            (await Repo().RemoveFromCampaignAsync(copy, Ct)).Error.Should().BeNull();
        (await CopiesAsync()).Should().Be(0);
        (await RowsAsync()).Should().Be(1);
        using var _ = pg.Session.RunAsUser(OwnerId);
        (await Repo().RemoveFromCampaignAsync(copy, Ct)).Error.Should().Be(R.NotFound);
    }

    [Fact]
    public async Task At_most_a_hundred_copies_per_campaign()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        var id = await SaveAs(OwnerId);
        await using (var db = pg.NewContext())
        {
            for (var i = 0; i < R.MaxPerCampaign; i++)
                db.CampaignEncounters.Add(new CampaignEncounter { CampaignId = c, Name = $"C{i}", Monsters = [Goblins()], PartyLevels = [1], AddedAt = DateTime.UtcNow });
            await db.SaveChangesAsync(Ct);
        }

        using var _ = pg.Session.RunAsUser(OwnerId);
        (await Repo().UseInCampaignAsync(OwnerId, id, c, Ct)).Error.Should().Be(R.TooManyInCampaign);
    }

    [Fact]
    public async Task Deleting_the_campaign_removes_its_copies_but_not_the_encounter()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        var id = await SaveAs(OwnerId);
        using (pg.Session.RunAsUser(OwnerId))
            await Repo().UseInCampaignAsync(OwnerId, id, c, Ct);

        await using (var db = pg.NewContext())
            await db.Campaigns.Where(x => x.Id == c).ExecuteDeleteAsync(Ct);

        (await CopiesAsync()).Should().Be(0);
        (await RowsAsync()).Should().Be(1);
    }

    [Fact]
    public async Task Keeping_an_encounter_in_a_campaign_announces_after_commit()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        var id = await SaveAs(OwnerId);
        _live.Campaigns.Should().BeEmpty("a new encounter is in no campaign");
        using var _ = pg.Session.RunAsUser(OwnerId);

        var copy = (await Repo().UseInCampaignAsync(OwnerId, id, c, Ct)).Id!.Value;
        _live.Campaigns.Should().Equal([(c, CampaignPart.Encounters, (long?)copy)]);

        _live.Campaigns.Clear();
        await Repo().RenameAsync(id, "New name", Ct);
        await Repo().UpdateAsync(id, Draft("New name"), Ct);
        await Repo().DeleteAsync(id, Ct);
        _live.Campaigns.Should().HaveCount(3).And.OnlyContain(x => x.CampaignId == c && x.Part == CampaignPart.Encounters);

        _live.Campaigns.Clear();
        await Repo().RemoveFromCampaignAsync(copy, Ct);
        _live.Campaigns.Should().Equal([(c, CampaignPart.Encounters, (long?)copy)]);
    }

    [Fact]
    public async Task A_refused_write_does_not_announce()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        var id = await SaveAs(PlayerId);
        using var _ = pg.Session.RunAsUser(PlayerId);

        await Repo().UseInCampaignAsync(PlayerId, id, c, Ct);
        await Repo().RemoveFromCampaignAsync(12345, Ct);

        _live.Campaigns.Should().BeEmpty();
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task A_name_taken_between_the_check_and_the_write_is_said_to_be_taken(bool saving)
    {
        var id = await SaveAs(OwnerId);
        using var _ = pg.Session.RunAsUser(OwnerId);
        var racing = new RacingDbFactory(pg, saving ? "INSERT INTO" : "UPDATE", async () =>
        {
            await using var db = pg.NewContext();
            db.SavedEncounters.Add(new SavedEncounter
            {
                UserId = OwnerId, Name = "Town", Monsters = [Goblins()], PartyLevels = [1],
                CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow,
            });
            await db.SaveChangesAsync(Ct);
        });
        var repo = new R(racing, TimeProvider.System, _live);

        var result = saving ? await repo.SaveAsync(OwnerId, Draft("Town"), Ct) : await repo.RenameAsync(id, "Town", Ct);

        racing.Raced.Should().BeTrue();
        result.Should().Be(new EncounterResult(null, R.NameTaken));
        _live.Campaigns.Should().BeEmpty();
    }

    [Fact]
    public async Task A_read_only_session_throws_look_only_and_writes_nothing()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        var id = await SaveAs(OwnerId);
        long copy;
        using (pg.Session.RunAsUser(OwnerId))
            copy = (await Repo().UseInCampaignAsync(OwnerId, id, c, Ct)).Id!.Value;
        _live.Campaigns.Clear();

        using var _ = pg.Session.RunAsUser(OwnerId, readOnly: true);
        await FluentActions.Awaiting(() => Repo().SaveAsync(OwnerId, Draft("Mine"), Ct)).Should().ThrowAsync<LookOnlyException>();
        await FluentActions.Awaiting(() => Repo().RenameAsync(id, "X", Ct)).Should().ThrowAsync<LookOnlyException>();
        await FluentActions.Awaiting(() => Repo().UpdateAsync(id, Draft("X"), Ct)).Should().ThrowAsync<LookOnlyException>();
        await FluentActions.Awaiting(() => Repo().DeleteAsync(id, Ct)).Should().ThrowAsync<LookOnlyException>();
        await FluentActions.Awaiting(() => Repo().UseInCampaignAsync(OwnerId, id, c, Ct)).Should().ThrowAsync<LookOnlyException>();
        await FluentActions.Awaiting(() => Repo().RemoveFromCampaignAsync(copy, Ct)).Should().ThrowAsync<LookOnlyException>();

        (await RowsAsync()).Should().Be(1);
        (await CopiesAsync()).Should().Be(1);
        _live.Campaigns.Should().BeEmpty();
        (await Repo().ListPageAsync(OwnerId, null, 1, 100, Ct)).Items.Should().ContainSingle("reading still works");
    }
}
