using AwesomeAssertions;

using DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Access;

using NSubstitute;

namespace DndMcpAICsharpFun.Tests.Campaign;

public sealed class CampaignLiveFixTests
{
    private const long User = 7;
    private const long CampaignId = 3;
    private static readonly CancellationToken Ct = TestContext.Current.CancellationToken;

    private readonly ICampaignDetailSource _source = Substitute.For<ICampaignDetailSource>();

    private CampaignDetailModel Model() =>
        new(new CampaignAccessInfo(CampaignId, 1, CampaignRole.Player, false, false, false, DndVersion.Edition2024, true, true), _source, User);

    [Fact]
    public async Task A_quiet_add_hero_refresh_that_fails_keeps_the_page_notice_and_the_old_choices()
    {
        var hero = new Hero(4, null, "Aria", DateTime.UnixEpoch);
        _source.PracticeHeroesAsync(User, DndVersion.Edition2024, Ct).Returns([hero]);
        var model = Model();
        await model.LoadPracticeHeroesAsync(Ct);
        model.PracticeHeroes.Should().ContainSingle();

        _source.PracticeHeroesAsync(User, DndVersion.Edition2024, Ct)
            .Returns<IReadOnlyList<Hero>>(_ => throw new InvalidOperationException("db down"));
        await model.LoadPracticeHeroesAsync(Ct, quiet: true);

        model.Notice.Should().BeNull();
        model.PracticeHeroes.Should().ContainSingle();
    }

    [Fact]
    public async Task A_failed_add_hero_list_for_a_click_still_shows_the_page_notice()
    {
        _source.PracticeHeroesAsync(User, DndVersion.Edition2024, Ct)
            .Returns<IReadOnlyList<Hero>>(_ => throw new InvalidOperationException("db down"));
        var model = Model();

        await model.LoadPracticeHeroesAsync(Ct);

        model.Notice.Should().NotBeNull().And.NotContain("db down");
    }
}
