using System.Text.Json;

using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Members;
using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Features.Cosmere;
using DndMcpAICsharpFun.Features.Cosmere.Search;
using DndMcpAICsharpFun.Features.Encounters;
using DndMcpAICsharpFun.Features.Mcp;
using DndMcpAICsharpFun.Infrastructure.Persistence;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.EntityFrameworkCore;

using Npgsql;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;
using static DndMcpAICsharpFun.Tests.Cosmere.FakeCosmereCatalog;

namespace DndMcpAICsharpFun.Tests.Cosmere;

/// <summary>A Cosmere campaign beside the D&amp;D ones: its own lists and rules, and nothing of D&amp;D in it.</summary>
[Collection("postgres")]
public sealed class CosmereCampaignTests(PostgresFixture pg) : IAsyncLifetime
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private readonly CampaignRepository _repo = new(new TestDb(pg), TimeProvider.System, pg.Gate);

    public async ValueTask InitializeAsync() => await pg.ResetAsync();
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private CosmereCampaigns Service() => new(_repo, new FakeCosmereCatalog(pg.Session));

    private async Task<long> CampaignAsync(long owner = OwnerId, bool admin = false, params string[] books)
    {
        using var _ = pg.Session.RunAsUser(owner, isAdmin: admin);
        return await Service().CreateAsync(
            owner, "Roads", "", CosmereWorld.Stormlight, null, books.Length > 0 ? books : [Handbook, Guide], Ct);
    }

    private async Task<CosmereRules> RulesAsync(long campaign)
    {
        await using var db = pg.NewContext();
        return (await db.Campaigns.AsNoTracking().SingleAsync(c => c.Id == campaign, Ct)).Rules is CosmereRules rules
            ? rules
            : throw new InvalidOperationException("No Cosmere campaign.");
    }

    [Fact]
    public async Task Each_game_lists_only_its_own_campaigns_and_invites()
    {
        var dnd = await pg.CampaignAsync(OwnerId, "Keep", isPublic: true);
        var cosmere = await CampaignAsync();
        await using (var db = pg.NewContext())
        {
            db.Users.Add(new User(OwnerId, "dm")
            {
                KeycloakSubject = "sub-dm",
                Email = "dm@example.com",
                CreatedAt = DateTimeOffset.UtcNow,
            });
            await db.SaveChangesAsync(Ct);
            await db.Campaigns.Where(c => c.Id == cosmere).ExecuteUpdateAsync(s => s.SetProperty(c => c.IsPublic, true), Ct);
        }
        await pg.MemberAsync(dnd, PlayerId, CampaignRole.Player, MembershipStatus.Invited);
        await pg.MemberAsync(cosmere, PlayerId, CampaignRole.Player, MembershipStatus.Invited);

        using var scope = new AssertionScope();
        foreach (var (game, own) in new[] { (GameSystem.Dnd, dnd), (GameSystem.Cosmere, cosmere) })
        {
            using (pg.Session.RunAsUser(OwnerId))
                (await _repo.GetMineWithRoleAsync(OwnerId, game)).Select(c => c.Campaign.Id).Should().Equal([own], "{0}", game);
            using (pg.Session.RunAsUser(StrangerId))
                (await _repo.GetPublicAsync(StrangerId, game, 0, 10)).Select(c => c.Campaign.Id).Should().Equal([own], "{0}", game);
            using (pg.Session.RunAsUser(PlayerId))
                (await new CampaignMemberService(new TestDb(pg), pg.Gate).PendingAsync(PlayerId, Ct))
                    .Where(i => i.Game == game).Select(i => i.CampaignId).Should().Equal([own], "{0}", game);
        }
    }

    [Fact]
    public async Task The_database_keeps_the_game_and_refuses_what_is_DnD_only()
    {
        var cosmere = await CampaignAsync();
        var now = DateTime.UtcNow;

        async Task<string?> RefusedByAsync(Func<AppDbContext, Task> write)
        {
            await using var db = pg.NewContext();
            try
            {
                await write(db);
                return null;
            }
            catch (Exception ex) when ((ex as PostgresException ?? ex.InnerException) is PostgresException refusal)
            {
                return refusal.ConstraintName;
            }
        }

        Func<AppDbContext, Task> Adding(object row) => async db =>
        {
            db.Add(row);
            await db.SaveChangesAsync(Ct);
        };

        using var scope = new AssertionScope();
        (await RefusedByAsync(db => db.Campaigns.Where(c => c.Id == cosmere).ExecuteUpdateAsync(
            s => s.SetProperty(c => c.Game, GameSystem.Dnd).SetProperty(c => c.Edition, DndVersion.Edition2024)
                .SetProperty(c => c.World, (CosmereWorld?)null).SetProperty(c => c.CosmereBookSlugs, Array.Empty<string>()), Ct)))
            .Should().Be("Campaign_game");
        (await RefusedByAsync(db => db.Campaigns.Where(c => c.Id == cosmere).ExecuteUpdateAsync(
            s => s.SetProperty(c => c.Edition, DndVersion.Edition2024), Ct))).Should().Be("CK_Campaigns_Game");
        (await RefusedByAsync(Adding(new Hero(0, cosmere, "Pip", now) { UserId = OwnerId }))).Should().Be("Campaign_game");
        (await RefusedByAsync(Adding(new DndMcpAICsharpFun.Features.Combat.Combat { CampaignId = cosmere, UserId = OwnerId, Name = "Ambush", CreatedAt = now })))
            .Should().Be("Campaign_game");
        (await RefusedByAsync(Adding(new CampaignEncounter { CampaignId = cosmere, Name = "Ambush", AddedAt = now })))
            .Should().Be("Campaign_game");
        (await RefusedByAsync(Adding(new Bastion { CampaignId = cosmere, UserId = OwnerId, Name = "Keep" })))
            .Should().Be("Campaign_game");
    }

    [Fact]
    public async Task A_DM_who_is_no_admin_saves_the_books_without_losing_an_adventure_they_cannot_see()
    {
        var campaign = await CampaignAsync(admin: true, books: [Handbook, Adventure]);

        using (pg.Session.RunAsUser(OwnerId))
        {
            var offered = (await Service().BooksAsync(Ct)).Select(b => b.Slug);
            offered.Should().BeEquivalentTo([Handbook, Guide, OtherWorld]);
            (await Service().SetAsync(campaign, OwnerId, CosmereWorld.Stormlight, null, [OtherWorld], [Handbook], Ct))
                .Should().Be(OwnerEditResult.Ok);
            // Nor can it be ticked by its name.
            var hidden = () => Service().SetAsync(campaign, OwnerId, CosmereWorld.Stormlight, null, [Adventure], [], Ct);
            await hidden.Should().ThrowAsync<ArgumentException>();
        }

        (await RulesAsync(campaign)).Books.Should().BeEquivalentTo([Adventure, OtherWorld]);
    }

    [Fact]
    public async Task Only_the_owner_changes_the_world_and_the_era_fits_it()
    {
        var campaign = await CampaignAsync();
        await pg.MemberAsync(campaign, CoDmId, CampaignRole.CoDm);

        using (pg.Session.RunAsUser(CoDmId))
            (await Service().SetAsync(campaign, CoDmId, CosmereWorld.Mistborn, 1, [], [], Ct)).Should().Be(OwnerEditResult.NotAllowed);

        using (pg.Session.RunAsUser(OwnerId))
        {
            foreach (var (world, era) in new (CosmereWorld, int?)[]
                     { (CosmereWorld.Mistborn, null), (CosmereWorld.Mistborn, 3), (CosmereWorld.Stormlight, 1), (CosmereWorld.Several, null) })
            {
                var wrong = () => Service().SetAsync(campaign, OwnerId, world, era, [], [], Ct);
                await wrong.Should().ThrowAsync<ArgumentException>($"{world} has no era {era}");
            }

            (await Service().SetAsync(campaign, OwnerId, CosmereWorld.Mistborn, 2, [], [], Ct)).Should().Be(OwnerEditResult.Ok);
            // D&D's own settings do not reach it.
            (await _repo.TrySetBooksAsync(campaign, OwnerId, DndVersion.Edition2024, [])).Should().Be(OwnerEditResult.NotAllowed);
        }

        var rules = await RulesAsync(campaign);
        (rules.World, rules.Era).Should().Be((CosmereWorld.Mistborn, 2));
    }

    [Fact]
    public async Task A_DnD_tool_given_a_Cosmere_campaign_says_so_and_takes_no_edition()
    {
        var campaign = await CampaignAsync();
        using var _ = pg.Session.RunAsUser(OwnerId);
        var editions = new McpEditionRules(_repo, new HeroRepository(new TestDb(pg), TimeProvider.System, pg.Gate));

        var answer = await editions.ResolveAsync("ask_setting_lore",
            new Dictionary<string, JsonElement> { ["campaignId"] = JsonSerializer.SerializeToElement(campaign) }, OwnerId, Ct);

        (answer is EditionError error ? error.Message : null).Should().Contain("Cosmere");
        var prep = () => _repo.GetForSessionPrepAsync(campaign, OwnerId);
        await prep.Should().ThrowAsync<OtherGameException>();
    }
}