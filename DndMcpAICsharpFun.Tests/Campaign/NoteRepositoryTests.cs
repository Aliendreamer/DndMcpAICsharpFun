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
        var id = await _repo.CreateAsync(userId: 1, campaignId: c, "Session 1", "Party met the innkeeper.", NoteVisibility.Dms);

        var notes = await _repo.GetByCampaignAsync(c, 1);

        notes.Should().ContainSingle();
        notes[0].Id.Should().Be(id);
        notes[0].Title.Should().Be("Session 1");
        notes[0].Content.Should().Be("Party met the innkeeper.");
        notes[0].Visibility.Should().Be(NoteVisibility.Dms);
    }

    [Fact]
    public async Task GetByCampaign_is_scoped_and_newest_first()
    {
        using var _ = pg.Session.RunAsUser(1);
        var c = await pg.CampaignAsync(1);
        var c2 = await pg.CampaignAsync(1);
        await _repo.CreateAsync(1, c, "A", "first", NoteVisibility.Dms);
        await _repo.CreateAsync(1, c, "B", "second", NoteVisibility.Dms);
        await _repo.CreateAsync(1, c2, "other", "other campaign", NoteVisibility.Dms);

        var notes = await _repo.GetByCampaignAsync(c, 1);

        notes.Should().HaveCount(2);
        notes[0].Title.Should().Be("B"); // most recent first
    }

    [Fact]
    public async Task Update_changes_title_content_and_visibility()
    {
        using var _ = pg.Session.RunAsUser(1);
        var c = await pg.CampaignAsync(1);
        var id = await _repo.CreateAsync(1, c, "t", "c", NoteVisibility.Dms);

        (await _repo.UpdateAsync(id!.Value, c, 1, "t2", "c2", NoteVisibility.Everyone)).Should().BeTrue();

        var note = (await _repo.GetByCampaignAsync(c, 1)).Single();
        note.Title.Should().Be("t2");
        note.Content.Should().Be("c2");
        note.Visibility.Should().Be(NoteVisibility.Everyone);
    }

    [Fact]
    public async Task Delete_removes_the_note()
    {
        using var _ = pg.Session.RunAsUser(1);
        var c = await pg.CampaignAsync(1);
        var id = await _repo.CreateAsync(1, c, "t", "c", NoteVisibility.Dms);

        (await _repo.DeleteAsync(id!.Value, c, 1)).Should().BeTrue();

        (await _repo.GetByCampaignAsync(c, 1)).Should().BeEmpty();
    }

    [Fact]
    public async Task Deleting_the_campaign_removes_its_notes()
    {
        using var _ = pg.Session.RunAsUser(1);
        var campaigns = new CampaignRepository(new TestDb(pg), TimeProvider.System, pg.Gate);
        var campaignId = await campaigns.CreateAsync(userId: 1, "C", "");
        await _repo.CreateAsync(1, campaignId, "n", "note", NoteVisibility.Dms);

        (await campaigns.DeleteAsync(campaignId, 1)).Should().BeTrue();

        (await _repo.GetByCampaignAsync(campaignId, 1)).Should().BeEmpty();
    }

    private async Task<long> NoteAsAsync(long user, long campaign, string title, NoteVisibility vis)
    {
        using var _ = pg.Session.RunAsUser(user);
        return (await _repo.CreateAsync(user, campaign, title, "x", vis)).Should().NotBeNull().And.Subject!.Value;
    }

    private async Task<string[]> TitlesSeenByAsync(long user, long campaign)
    {
        using var _ = pg.Session.RunAsUser(user);
        return (await _repo.GetByCampaignAsync(campaign, user)).Select(n => n.Title).Order().ToArray();
    }

    [Fact]
    public async Task Player_private_note_hidden_from_owner_and_codm()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        await NoteAsAsync(PlayerId, c, "mine", NoteVisibility.Private);

        (await TitlesSeenByAsync(PlayerId, c)).Should().Equal("mine");
        (await TitlesSeenByAsync(OwnerId, c)).Should().BeEmpty();
        (await TitlesSeenByAsync(CoDmId, c)).Should().BeEmpty();
    }

    [Fact]
    public async Task Viewer_sees_only_everyone_notes()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        await NoteAsAsync(OwnerId, c, "dms", NoteVisibility.Dms);
        await NoteAsAsync(OwnerId, c, "all", NoteVisibility.Everyone);
        await NoteAsAsync(PlayerId, c, "private", NoteVisibility.Private);

        (await TitlesSeenByAsync(ViewerId, c)).Should().Equal("all");
    }

    [Fact]
    public async Task Owner_does_not_see_codm_private_note()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        await NoteAsAsync(CoDmId, c, "codm secret", NoteVisibility.Private);
        await NoteAsAsync(CoDmId, c, "codm dms", NoteVisibility.Dms);

        (await TitlesSeenByAsync(OwnerId, c)).Should().Equal("codm dms");
        (await TitlesSeenByAsync(CoDmId, c)).Should().Equal("codm dms", "codm secret");
    }

    [Fact]
    public async Task Only_author_edits_note()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        var id = await NoteAsAsync(PlayerId, c, "mine", NoteVisibility.Everyone);

        using (pg.Session.RunAsUser(OwnerId))
        {
            (await _repo.UpdateAsync(id, c, OwnerId, "hijack", "x", NoteVisibility.Everyone)).Should().BeFalse();
            (await _repo.DeleteAsync(id, c, OwnerId)).Should().BeFalse();
        }

        (await TitlesSeenByAsync(PlayerId, c)).Should().Equal("mine");
        using (pg.Session.RunAsUser(PlayerId))
            (await _repo.UpdateAsync(id, c, PlayerId, "edited", "x", NoteVisibility.Everyone)).Should().BeTrue();
        (await TitlesSeenByAsync(PlayerId, c)).Should().Equal("edited");
    }

    [Fact]
    public async Task Viewer_and_archived_campaign_cannot_write_notes()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        using (pg.Session.RunAsUser(ViewerId))
            (await _repo.CreateAsync(ViewerId, c, "t", "x", NoteVisibility.Private)).Should().BeNull();

        var frozen = await SeedCampaignAsync(pg, isPublic: false, archived: true);
        using (pg.Session.RunAsUser(OwnerId))
            (await _repo.CreateAsync(OwnerId, frozen, "t", "x", NoteVisibility.Dms)).Should().BeNull();
    }

    [Fact]
    public void New_note_defaults_by_role()
    {
        NoteRepository.DefaultVisibilityFor(CampaignRole.Owner).Should().Be(NoteVisibility.Dms);
        NoteRepository.DefaultVisibilityFor(CampaignRole.CoDm).Should().Be(NoteVisibility.Dms);
        NoteRepository.DefaultVisibilityFor(CampaignRole.Player).Should().Be(NoteVisibility.Private);
        NoteRepository.DefaultVisibilityFor(CampaignRole.Viewer).Should().Be(NoteVisibility.Private);
    }
}