using System.Security.Claims;

using Bunit;
using Bunit.TestDoubles;

using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.CompanionUI.Pages;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Chat;
using DndMcpAICsharpFun.Features.Dice;
using DndMcpAICsharpFun.Features.Encounters;
using DndMcpAICsharpFun.Features.Retrieval.Entities;
using DndMcpAICsharpFun.Tests.Combat.Live;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

using NSubstitute;

using ZiggyCreatures.Caching.Fusion;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Components;

/// <summary>The Encounter builder page as a whole: its parts get only parameters they have.</summary>
[Collection("postgres")]
public sealed class ScratchPageTests(PostgresFixture pg) : IAsyncLifetime
{
    private readonly BunitContext _ctx = new();
    private readonly FusionCache _cache = new(new FusionCacheOptions());
    private FightHarness? _fight;

    public async ValueTask InitializeAsync() => await pg.ResetAsync();

    public async ValueTask DisposeAsync()
    {
        _ctx.Dispose();
        if (_fight is not null) await _fight.DisposeAsync();
        _cache.Dispose();
    }

    [Fact]
    public async Task The_page_opens_for_a_signed_in_user_with_the_builder_and_the_dice_box()
    {
        var campaign = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        var fight = _fight = await FightHarness.StartAsync(pg, campaign);
        using var user = pg.Session.RunAsUser(OwnerId);
        var auth = _ctx.AddAuthorization();
        auth.SetAuthorized("owner");
        auth.SetClaims(new Claim(ClaimTypes.NameIdentifier, OwnerId.ToString()));
        _ctx.JSInterop.Mode = JSRuntimeMode.Loose;

        var db = new TestDb(pg);
        var source = Substitute.For<IEncounterMonsterSource>();
        var store = Substitute.For<IEntityRetrievalService>();
        var heroes = new HeroRepository(db, TimeProvider.System, pg.Gate);
        var weapons = new WeaponLookup(null!, null!);
        var assessor = new EncounterAssessor();
        var services = _ctx.Services;
        services.AddLogging();
        services.AddSingleton(new ScratchEditionMemory());
        services.AddSingleton(fight.Rolls);
        services.AddSingleton(heroes);
        services.AddSingleton(weapons);
        services.AddSingleton(new PartyService(heroes, new CampaignRepository(db, TimeProvider.System, pg.Gate), weapons));
        services.AddSingleton(new EncounterDesignService(assessor, new EncounterGenerator(source, assessor), null!, null!, store));
        services.AddSingleton(new MonsterCatalog(source, _cache));
        services.AddSingleton(new EncounterAdvisor(Substitute.For<IChatClient>()));
        services.AddSingleton(new ChatCardLoader(store, NullLogger<ChatCardLoader>.Instance));
        services.AddSingleton(new MonsterOffenceLoader(store, NullLogger<MonsterOffenceLoader>.Instance));
        services.AddSingleton<IRandomSource>(new CryptoRandomSource());
        services.AddSingleton(new EncounterLibraryRepository(db, TimeProvider.System));
        services.AddSingleton(pg.Session);

        var cut = _ctx.Render<Scratch>();

        cut.WaitForAssertion(() =>
        {
            cut.Find(".scratch-encounter button.encounter-fill");
            cut.Find(".scratch-dice .dice-box");
        }, TimeSpan.FromSeconds(10));
    }
}
