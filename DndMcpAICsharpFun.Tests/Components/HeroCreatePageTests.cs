using System.Security.Claims;

using AwesomeAssertions;

using Bunit;
using Bunit.TestDoubles;

using DndMcpAICsharpFun.CompanionUI.Pages;
using DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Access;
using DndMcpAICsharpFun.Features.LevelUp;
using DndMcpAICsharpFun.Features.PopularBuilds;
using DndMcpAICsharpFun.Tests.Persistence;
using DndMcpAICsharpFun.Tests.TestDoubles;

using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

using NSubstitute;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Components;

/// <summary>The new-hero page while it is still finding out about the campaign.</summary>
[Collection("postgres")]
public sealed class HeroCreatePageTests(PostgresFixture pg) : IAsyncLifetime
{
    private readonly BunitContext _ctx = new();

    public async ValueTask InitializeAsync() => await pg.ResetAsync();

    public ValueTask DisposeAsync()
    {
        _ctx.Dispose();
        return ValueTask.CompletedTask;
    }

    [Fact]
    public async Task The_campaign_is_not_refused_before_it_has_been_checked()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        using var user = pg.Session.RunAsUser(PlayerId);
        var auth = _ctx.AddAuthorization();
        auth.SetAuthorized("player");
        auth.SetClaims(new Claim(ClaimTypes.NameIdentifier, PlayerId.ToString()));
        _ctx.JSInterop.Mode = JSRuntimeMode.Loose;
        var db = new GatedDbFactory(new TestDb(pg));
        var heroes = new HeroRepository(db, TimeProvider.System, pg.Gate);
        _ctx.Services.AddLogging();
        _ctx.Services.AddSingleton(new HeroCreationService(null!, null!, null!, null!, null!, null!, null!, null!, null!));
        _ctx.Services.AddSingleton<DndMcpAICsharpFun.Features.StartingGear.IStartingGearSource>(new DndMcpAICsharpFun.Tests.StartingGear.FixedStartingGear());
        _ctx.Services.AddSingleton<DndMcpAICsharpFun.Features.Dice.IRandomSource>(new DndMcpAICsharpFun.Features.Dice.CryptoRandomSource());
        _ctx.Services.AddSingleton(new PopularBuildRepository(db));
        _ctx.Services.AddSingleton(new BuildRequirementService(null!));
        _ctx.Services.AddSingleton(new LevelUpEngine(null!, null!));
        _ctx.Services.AddSingleton(Substitute.For<IClassDataSource>());
        _ctx.Services.AddSingleton(Substitute.For<IOriginData>());
        _ctx.Services.AddSingleton(Substitute.For<DndMcpAICsharpFun.Features.Equipment.IEquipmentCatalog>());
        _ctx.Services.AddSingleton(Substitute.For<ILanguageCatalog>());
        _ctx.Services.AddSingleton(new CampaignAccess(db, pg.Session, NullLogger<CampaignAccess>.Instance));
        _ctx.Services.AddSingleton(new CampaignRepository(db, TimeProvider.System, pg.Gate, pg.Session));
        _ctx.Services.AddSingleton(heroes);
        _ctx.Services.AddSingleton(new HeroPlaceRepository(db));
        _ctx.Services.AddSingleton(Substitute.For<DndMcpAICsharpFun.Features.Combat.Live.IFightHeroHp>());
        _ctx.Services.GetRequiredService<NavigationManager>().NavigateTo($"/heroes/new?campaign={c}");

        db.Hold();
        var cut = _ctx.Render<HeroCreate>();

        cut.Markup.Should().NotContain("can't take a new hero").And.NotContain("New practice hero");
        cut.Markup.Should().NotContain(HeroNotices.CampaignIgnoredText);
    }
}