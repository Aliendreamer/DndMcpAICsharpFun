using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Bastions;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Dice;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.Extensions.Time.Testing;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Bastions;

[Collection("postgres")]
public sealed class BastionCampaignTabTests(PostgresFixture pg) : IAsyncLifetime
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private sealed class FakeData : IBastionDataSource
    {
        public Task<IReadOnlyList<FacilityData>> GetFacilitiesAsync(CancellationToken ct) =>
            Task.FromResult<IReadOnlyList<FacilityData>>([]);
        public Task<BastionRules> GetRulesAsync(CancellationToken ct) =>
            Task.FromResult(new BastionRules([new SlotRow(5, 2)], new Dictionary<FacilitySpace, GpDays>(), [],
                new Dictionary<string, GpDays>(), []));
    }

    private readonly FakeTimeProvider _clock = new(new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero));

    public async ValueTask InitializeAsync() => await pg.ResetAsync();
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private BastionRepository Repo() => new(new TestDb(pg), _clock, pg.Gate);
    private HeroRepository Heroes() => new(new TestDb(pg), _clock, pg.Gate);
    private CampaignRepository Campaigns() => new(new TestDb(pg), _clock, pg.Gate);

    private BastionService Svc() => new(Repo(), Heroes(), Campaigns(), new FakeData(), _clock, new CryptoRandomSource());

    private async Task<long> Campaign(long user, DndVersion edition = DndVersion.Edition2024)
    {
        var id = await Campaigns().CreateAsync(user, "Camp", "", null, edition);
        if (edition == DndVersion.Edition2024) await Campaigns().SetUsesBastionsAsync(id, user, true);
        return id;
    }

    private async Task<long> BastionAsync(long user = 1) => (await Svc().CreateAsync(user, "Keep"))!.Id;

    [Fact]
    public async Task ListAttachable_OffersBastionsOnlyForACampaignThatUsesBastions()
    {
        using var _ = pg.Session.RunAsUser(1);
        var campaign = await Campaigns().CreateAsync(1, "Plain", "", null, DndVersion.Edition2024);
        await BastionAsync();

        (await Svc().ListAttachableAsync(campaign, 1)).Should().BeEmpty("the campaign does not use Bastions");

        await Campaigns().SetUsesBastionsAsync(campaign, 1, true);
        (await Svc().ListAttachableAsync(campaign, 1)).Should().ContainSingle();
    }

    [Fact]
    public async Task Attach_Works_AndTheCardsShowIt()
    {
        using var _ = pg.Session.RunAsUser(1);
        var campaign = await Campaign(1);
        var id = await BastionAsync();

        (await Svc().AttachToCampaignAsync(id, campaign, 1)).Should().BeNull();

        var cards = await Svc().ListForCampaignSummariesAsync(campaign, 1, Ct);
        cards.Should().ContainSingle().Which.Should().Match<BastionSummary>(b => b.Id == id && b.CampaignId == campaign);
        (await Svc().ListAttachableAsync(campaign, 1)).Should().BeEmpty();
    }

    [Fact]
    public async Task Attach_IsRefused_WhenALinkedHeroIsInAnotherCampaign_AndTheReasonIsListed()
    {
        using var _ = pg.Session.RunAsUser(1);
        var campaign = await Campaign(1);
        var other = await Campaign(1);
        var hero = await Heroes().CreateAsync(other, "Mira");
        var id = await BastionAsync();
        (await Repo().LinkHeroAsync(id, hero, 1)).Should().Be(LinkResult.Ok);

        var attachable = await Svc().ListAttachableAsync(campaign, 1);

        attachable.Should().ContainSingle().Which.Reason.Should().Be("Mira is not in this campaign");
        (await Svc().AttachToCampaignAsync(id, campaign, 1)).Should().NotBeNull();
        (await Repo().GetAsync(id, 1))!.CampaignId.Should().BeNull();
    }

    [Fact]
    public async Task Attach_IsRefused_ForAnotherUsersCampaign_OrAnotherUsersBastion()
    {
        using var _ = pg.Session.RunAsUser(1);
        long theirs;
        using (pg.Session.RunAsUser(2))
            theirs = await Campaign(2);
        var mine = await Campaign(1);
        var id = await BastionAsync(1);

        (await Svc().AttachToCampaignAsync(id, theirs, 1)).Should().NotBeNull();
        using (pg.Session.RunAsUser(2))
            (await Svc().AttachToCampaignAsync(id, mine, 2)).Should().Be(BastionRepository.NotFoundMessage);
        (await Svc().ListAttachableAsync(theirs, 1)).Should().BeEmpty();
        (await Repo().GetAsync(id, 1))!.CampaignId.Should().BeNull();
    }

    [Fact]
    public async Task Attach_IsRefused_ForA2014Campaign()
    {
        using var _ = pg.Session.RunAsUser(1);
        var campaign = await Campaign(1, DndVersion.Edition2014);
        var id = await BastionAsync();

        (await Svc().AttachToCampaignAsync(id, campaign, 1)).Should().Be("Bastions are 2024 only.");
        (await Svc().CreateForCampaignAsync(1, "New", campaign)).Error.Should().Be("Bastions are 2024 only.");
    }

    [Fact]
    public async Task Detach_KeepsHeroesStoresAndTurns_AndIsRefusedWhenStale()
    {
        using var _ = pg.Session.RunAsUser(1);
        var campaign = await Campaign(1);
        var hero = await Heroes().CreateAsync(campaign, "Mira");
        var id = await BastionAsync();
        await Repo().LinkHeroAsync(id, hero, 1);
        (await Svc().AttachToCampaignAsync(id, campaign, 1)).Should().BeNull();
        await BastionSeed.PlayStateAsync(pg, id, [new StoreItem("Potion", 2)]);
        await Repo().AddTurnAsync(id, new BastionTurn { Number = 1, Day = 7 }, 1);
        var card = (await Svc().ListForCampaignSummariesAsync(campaign, 1, Ct)).Single();
        card.StoreItems.Should().Be(2);

        // A change in another tab makes the card's version stale.
        await BastionSeed.PlayStateAsync(pg, id, gold: 5);
        (await Svc().DetachFromCampaignAsync(id, 1, card.Version)).Should().Be(BastionRepository.StaleMessage);
        (await Repo().GetAsync(id, 1))!.CampaignId.Should().Be(campaign);

        (await Svc().DetachFromCampaignAsync(id, 1)).Should().BeNull();

        var row = (await Repo().GetAsync(id, 1))!;
        row.CampaignId.Should().BeNull();
        row.Stores.Should().ContainSingle();
        (await Repo().ListHeroIdsAsync(id, 1)).Should().Equal(hero);
        (await Repo().ListTurnsAsync(id, 1)).Should().ContainSingle();
    }

    [Fact]
    public async Task CreateForCampaign_SetsTheCampaign_AndValidatesTheName()
    {
        using var _ = pg.Session.RunAsUser(1);
        var campaign = await Campaign(1);

        var (bastion, error) = await Svc().CreateForCampaignAsync(1, " Hill Keep ", campaign);

        error.Should().BeNull();
        bastion!.Name.Should().Be("Hill Keep");
        bastion.CampaignId.Should().Be(campaign);
        (await Svc().CreateForCampaignAsync(1, " ", campaign)).Bastion.Should().BeNull();
        (await Svc().CreateForCampaignAsync(2, "Theirs", campaign)).Bastion.Should().BeNull();
        (await Repo().ListAsync(2)).Should().BeEmpty();
    }
}