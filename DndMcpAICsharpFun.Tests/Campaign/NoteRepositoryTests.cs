using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Tests.Persistence;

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

        var notes = await _repo.GetByCampaignAsync(c);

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

        var notes = await _repo.GetByCampaignAsync(c);

        notes.Should().HaveCount(2);
        notes[0].Title.Should().Be("B"); // most recent first
    }

    [Fact]
    public async Task Update_changes_title_and_content()
    {
        using var _ = pg.Session.RunAsUser(1);
        var c = await pg.CampaignAsync(1);
        var id = await _repo.CreateAsync(1, c, "t", "c");

        await _repo.UpdateAsync(id, c, "t2", "c2");

        var note = (await _repo.GetByCampaignAsync(c)).Single();
        note.Title.Should().Be("t2");
        note.Content.Should().Be("c2");
    }

    [Fact]
    public async Task Delete_removes_the_note()
    {
        using var _ = pg.Session.RunAsUser(1);
        var c = await pg.CampaignAsync(1);
        var id = await _repo.CreateAsync(1, c, "t", "c");

        await _repo.DeleteAsync(id, c);

        (await _repo.GetByCampaignAsync(c)).Should().BeEmpty();
    }

    [Fact]
    public async Task Deleting_the_campaign_removes_its_notes()
    {
        using var _ = pg.Session.RunAsUser(1);
        var campaigns = new CampaignRepository(new TestDb(pg), TimeProvider.System);
        var campaignId = await campaigns.CreateAsync(userId: 1, "C", "");
        await _repo.CreateAsync(1, campaignId, "n", "note");

        await campaigns.DeleteAsync(campaignId, 1);

        (await _repo.GetByCampaignAsync(campaignId)).Should().BeEmpty();
    }
}