using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Chat;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Tests.Campaign;

[Collection("postgres")]
public sealed class CampaignRepositoryTests(PostgresFixture pg) : IAsyncLifetime
{
    private readonly CampaignRepository _repo = new(new TestDb(pg), TimeProvider.System);
    private readonly HeroRepository _heroes = new(new TestDb(pg), TimeProvider.System);
    private readonly ChatRepository _chat = new(new TestDb(pg), TimeProvider.System);

    public async ValueTask InitializeAsync() => await pg.ResetAsync();
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    [Fact]
    public async Task CreateAndGetAll_ReturnsOnlyUserCampaigns()
    {
        using var _ = pg.Session.RunAsUser(1);
        await _repo.CreateAsync(1, "Campaign A", "desc");
        await _repo.CreateAsync(1, "Campaign B", "");
        using (pg.Session.RunAsUser(2))
            await _repo.CreateAsync(2, "Other User", "");

        var campaigns = await _repo.GetAllAsync(1);

        campaigns.Should().HaveCount(2);
        campaigns.Select(c => c.Name).Should().BeEquivalentTo(["Campaign A", "Campaign B"]);
    }

    [Fact]
    public async Task CreateAsync_adds_the_owner_membership()
    {
        using var _ = pg.Session.RunAsUser(5);
        var id = await _repo.CreateAsync(5, "Owned", "");

        await using var db = pg.NewContext();
        var members = await db.CampaignMembers.Where(m => m.CampaignId == id).ToListAsync(TestContext.Current.CancellationToken);
        var member = members.Should().ContainSingle().Subject;
        member.UserId.Should().Be(5);
        member.Role.Should().Be(CampaignRole.Owner);
        member.Status.Should().Be(MembershipStatus.Accepted);
        member.RespondedAt.Should().NotBeNull();
        var campaign = await db.Campaigns.SingleAsync(c => c.Id == id, TestContext.Current.CancellationToken);
        campaign.IsPublic.Should().BeFalse();
        campaign.ArchivedAt.Should().BeNull();
    }

    [Fact]
    public async Task GetById_ReturnsNull_ForWrongUser()
    {
        using var _ = pg.Session.RunAsUser(1);
        var id = await _repo.CreateAsync(1, "Secret", "");

        var result = await _repo.GetByIdAsync(id, 2);

        result.Should().BeNull();
    }

    [Fact]
    public async Task GetById_ReturnsCorrectFields()
    {
        using var _ = pg.Session.RunAsUser(1);
        var id = await _repo.CreateAsync(1, "My Campaign", "D&D adventure");

        var result = await _repo.GetByIdAsync(id, 1);

        result.Should().NotBeNull();
        result!.Name.Should().Be("My Campaign");
        result.Description.Should().Be("D&D adventure");
    }

    [Fact]
    public async Task Delete_RemovesCampaignAndHeroes()
    {
        using var _ = pg.Session.RunAsUser(1);
        var id = await _repo.CreateAsync(1, "ToDelete", "");
        await _heroes.CreateAsync(id, "Hero");

        await _repo.DeleteAsync(id, 1);

        (await _repo.GetAllAsync(1)).Should().BeEmpty();
        (await _heroes.GetByCampaignAsync(id)).Should().BeEmpty();
    }

    [Fact]
    public async Task GetAll_IncludesHeroCount()
    {
        using var _ = pg.Session.RunAsUser(1);
        var id = await _repo.CreateAsync(1, "Party", "");
        await _heroes.CreateAsync(id, "A");
        await _heroes.CreateAsync(id, "B");

        var campaigns = await _repo.GetAllAsync(1);

        campaigns.Single().HeroCount.Should().Be(2);
    }


    // Task 4.3 (audit P3): campaign delete must also clean up its ChatTurns, without touching
    // other campaigns' (or the user's campaign-less) chat turns.
    [Fact]
    public async Task Delete_RemovesOnlyItsOwnChatTurns()
    {
        using var _ = pg.Session.RunAsUser(1);
        var deletedCampaignId = await _repo.CreateAsync(1, "ToDelete", "");
        var keptCampaignId = await _repo.CreateAsync(1, "Kept", "");

        await _chat.AddAsync(new ChatTurn { UserId = 1, CampaignId = deletedCampaignId, Role = "user", Content = "gone" });
        await _chat.AddAsync(new ChatTurn { UserId = 1, CampaignId = keptCampaignId, Role = "user", Content = "stays" });
        await _chat.AddAsync(new ChatTurn { UserId = 1, CampaignId = null, Role = "user", Content = "general chat, no campaign" });

        await _repo.DeleteAsync(deletedCampaignId, 1);

        (await _chat.GetHistoryAsync(1, deletedCampaignId)).Should().BeEmpty();
        (await _chat.GetHistoryAsync(1, keptCampaignId)).Should().ContainSingle(t => t.Content == "stays");
        (await _chat.GetHistoryAsync(1, null)).Should().ContainSingle(t => t.Content == "general chat, no campaign");
    }

    [Fact]
    public async Task SetUsesBastions_Own2024Ok_2014AndOtherUserRefused()
    {
        using var _ = pg.Session.RunAsUser(1);
        var c2024 = await _repo.CreateAsync(1, "New", "", null, DndVersion.Edition2024);
        var c2014 = await _repo.CreateAsync(1, "Old", "", null, DndVersion.Edition2014);

        (await _repo.SetUsesBastionsAsync(c2024, 1, true)).Should().BeTrue();
        (await _repo.GetByIdAsync(c2024, 1))!.UsesBastions.Should().BeTrue();

        (await _repo.SetUsesBastionsAsync(c2014, 1, true)).Should().BeFalse();
        (await _repo.GetByIdAsync(c2014, 1))!.UsesBastions.Should().BeFalse();

        (await _repo.SetUsesBastionsAsync(c2024, 2, false)).Should().BeFalse();
        (await _repo.GetByIdAsync(c2024, 1))!.UsesBastions.Should().BeTrue();

        // Moving the campaign to 2014 clears the tick.
        await _repo.SetBooksAsync(c2024, 1, DndVersion.Edition2014, []);
        (await _repo.GetByIdAsync(c2024, 1))!.UsesBastions.Should().BeFalse();
    }
}