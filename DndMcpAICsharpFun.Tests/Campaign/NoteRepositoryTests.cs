using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Tests.Persistence;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Campaign;

[Collection("postgres")]
public sealed class NoteRepositoryTests(PostgresFixture pg) : IAsyncLifetime
{
    private readonly NoteRepository _repo = new(new TestDb(pg), TimeProvider.System);

    public async ValueTask InitializeAsync() => await pg.ResetAsync();
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    [Fact]
    public async Task Create_then_GetByCampaign_returns_the_note()
    {
        using var _ = pg.Session.RunAsUser(1);
        var c = await pg.CampaignAsync(1);
        var id = await _repo.CreateAsync(userId: 1, campaignId: c, "Session 1", "Party met the innkeeper.");

        var notes = await _repo.GetByCampaignAsync(c, 1);

        notes.Should().ContainSingle();
        notes[0].Id.Should().Be(id);
        notes[0].Title.Should().Be("Session 1");
        notes[0].Content.Should().Be("Party met the innkeeper.");
    }

    [Fact]
    public async Task GetByCampaign_is_scoped_and_newest_first()
    {
        using var _ = pg.Session.RunAsUser(1);
        var c = await pg.CampaignAsync(1);
        var c2 = await pg.CampaignAsync(1);
        await _repo.CreateAsync(1, c, "A", "first");
        await _repo.CreateAsync(1, c, "B", "second");
        await _repo.CreateAsync(1, c2, "other", "other campaign");

        var notes = await _repo.GetByCampaignAsync(c, 1);

        notes.Should().HaveCount(2);
        notes[0].Title.Should().Be("B"); // most recent first
    }

    [Fact]
    public async Task Update_changes_title_and_content()
    {
        using var _ = pg.Session.RunAsUser(1);
        var c = await pg.CampaignAsync(1);
        var id = await _repo.CreateAsync(1, c, "t", "c");

        (await _repo.UpdateAsync(id!.Value, c, 1, "t2", "c2")).Should().BeTrue();

        var note = (await _repo.GetByCampaignAsync(c, 1)).Single();
        note.Title.Should().Be("t2");
        note.Content.Should().Be("c2");
    }

    [Fact]
    public async Task Delete_removes_the_note()
    {
        using var _ = pg.Session.RunAsUser(1);
        var c = await pg.CampaignAsync(1);
        var id = await _repo.CreateAsync(1, c, "t", "c");

        (await _repo.DeleteAsync(id!.Value, c, 1)).Should().BeTrue();

        (await _repo.GetByCampaignAsync(c, 1)).Should().BeEmpty();
    }

    [Fact]
    public async Task An_over_long_note_is_refused_on_create_and_update()
    {
        using var _ = pg.Session.RunAsUser(1);
        var c = await pg.CampaignAsync(1);
        var longest = new string('x', HistoryRepository.BodyMax);
        var tooLong = longest + "x";
        var longTitle = new string('t', HistoryRepository.TitleMax + 1);

        (await _repo.CreateAsync(1, c, "t", tooLong)).Should().BeNull();
        (await _repo.CreateAsync(1, c, longTitle, "c")).Should().BeNull();
        var id = await _repo.CreateAsync(1, c, "t", longest);
        id.Should().NotBeNull();
        (await _repo.UpdateAsync(id!.Value, c, 1, "t", tooLong)).Should().BeFalse();
        (await _repo.UpdateAsync(id.Value, c, 1, longTitle, "c")).Should().BeFalse();

        (await _repo.GetByCampaignAsync(c, 1)).Should().ContainSingle().Which.Content.Should().Be(longest);
    }

    [Fact]
    public async Task Deleting_the_campaign_removes_its_notes()
    {
        using var _ = pg.Session.RunAsUser(1);
        var campaigns = new CampaignRepository(new TestDb(pg), TimeProvider.System, pg.Gate);
        var campaignId = await campaigns.CreateAsync(userId: 1, "C", "");
        await _repo.CreateAsync(1, campaignId, "n", "note");

        (await campaigns.DeleteAsync(campaignId, 1)).Should().BeTrue();

        (await _repo.GetByCampaignAsync(campaignId, 1)).Should().BeEmpty();
    }

    [Fact]
    public async Task Writing_to_a_campaign_that_was_deleted_is_refused()
    {
        using var _ = pg.Session.RunAsUser(1);
        var campaigns = new CampaignRepository(new TestDb(pg), TimeProvider.System, pg.Gate);
        var campaignId = await campaigns.CreateAsync(userId: 1, "C", "");
        (await campaigns.DeleteAsync(campaignId, 1)).Should().BeTrue();

        (await _repo.CreateAsync(1, campaignId, "n", "note")).Should().BeNull();
    }

    private async Task<long> NoteAsAsync(long user, long campaign, string title)
    {
        using var _ = pg.Session.RunAsUser(user);
        return (await _repo.CreateAsync(user, campaign, title, "x")).Should().NotBeNull().And.Subject!.Value;
    }

    private async Task<string[]> TitlesSeenByAsync(long user, long campaign)
    {
        using var _ = pg.Session.RunAsUser(user);
        return (await _repo.GetByCampaignAsync(campaign, user)).Select(n => n.Title).Order().ToArray();
    }

    [Fact]
    public async Task A_players_note_is_invisible_to_owner_codm_other_player_viewer_and_admin()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        await NoteAsAsync(PlayerId, c, "mine");

        (await TitlesSeenByAsync(PlayerId, c)).Should().Equal("mine");
        (await TitlesSeenByAsync(OwnerId, c)).Should().BeEmpty();
        (await TitlesSeenByAsync(CoDmId, c)).Should().BeEmpty();
        (await TitlesSeenByAsync(ViewerId, c)).Should().BeEmpty();

        // Even a repository call asking for the writer's own id returns nothing to anyone else.
        foreach (var other in new[] { OwnerId, CoDmId, ViewerId })
        {
            using var _ = pg.Session.RunAsUser(other);
            (await _repo.GetByCampaignAsync(c, PlayerId)).Should().BeEmpty();
        }
        using (pg.Session.RunAsUser(AdminId, isAdmin: true))
            (await _repo.GetByCampaignAsync(c, PlayerId)).Should().BeEmpty();
    }

    [Fact]
    public async Task Owner_and_codm_notes_are_private_to_each_writer()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        await NoteAsAsync(OwnerId, c, "owner note");
        await NoteAsAsync(CoDmId, c, "codm note");

        (await TitlesSeenByAsync(OwnerId, c)).Should().Equal("owner note");
        (await TitlesSeenByAsync(CoDmId, c)).Should().Equal("codm note");
        (await TitlesSeenByAsync(PlayerId, c)).Should().BeEmpty();
    }

    [Fact]
    public async Task Only_author_edits_note()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        var id = await NoteAsAsync(PlayerId, c, "mine");

        using (pg.Session.RunAsUser(OwnerId))
        {
            (await _repo.UpdateAsync(id, c, OwnerId, "hijack", "x")).Should().BeFalse();
            (await _repo.DeleteAsync(id, c, OwnerId)).Should().BeFalse();
        }

        (await TitlesSeenByAsync(PlayerId, c)).Should().Equal("mine");
        using (pg.Session.RunAsUser(PlayerId))
            (await _repo.UpdateAsync(id, c, PlayerId, "edited", "x")).Should().BeTrue();
        (await TitlesSeenByAsync(PlayerId, c)).Should().Equal("edited");
    }

    [Fact]
    public async Task Viewer_and_archived_campaign_cannot_write_notes()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        using (pg.Session.RunAsUser(ViewerId))
            (await _repo.CreateAsync(ViewerId, c, "t", "x")).Should().BeNull();

        var frozen = await SeedCampaignAsync(pg, isPublic: false, archived: true);
        using (pg.Session.RunAsUser(OwnerId))
            (await _repo.CreateAsync(OwnerId, frozen, "t", "x")).Should().BeNull();
    }
}