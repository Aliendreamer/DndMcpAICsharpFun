using System.Text.Json;

using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Sessions;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.EntityFrameworkCore;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Campaign;

/// <summary>What a story stores beside the campaign's own rows: who was there for a past session, and the marks.</summary>
[Collection("postgres")]
public sealed class StoryStorageTests(PostgresFixture pg) : IAsyncLifetime
{
    private readonly SessionWorld _w = new(pg);

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    public async ValueTask InitializeAsync() => await _w.SeedUsersAsync();

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private async Task<long> SessionRowAsync(long campaign, bool ended = true, bool fromStory = false)
    {
        await using var db = pg.NewContext();
        var row = new CampaignSession
        {
            CampaignId = campaign,
            StartedAt = _w.Now,
            EndedAt = ended ? _w.Now : null,
            CreatedAt = _w.Now,
            UpdatedAt = _w.Now,
            FromStory = fromStory,
        };
        db.CampaignSessions.Add(row);
        await db.SaveChangesAsync(Ct);
        return row.Id;
    }

    private async Task<long> HeroAsync(long campaign, long user, HeroStanding standing = HeroStanding.Active)
    {
        await using var db = pg.NewContext();
        var hero = new Hero(0, campaign, $"Hero {user} {standing}", _w.Now) { UserId = user, Standing = standing };
        db.Heroes.Add(hero);
        await db.SaveChangesAsync(Ct);
        return hero.Id;
    }

    private async Task<bool> RecordAsync(long? user, long campaign, long session, long[] heroes, bool admin = false)
    {
        using var _ = user is { } id ? pg.Session.RunAsUser(id, isAdmin: admin) : null;
        await using var db = new TestDb(pg).CreateDbContext();
        return await db.Database
            .SqlQuery<bool>($"SELECT app_session_record({campaign}, {session}, {heroes}) AS \"Value\"")
            .SingleAsync(Ct);
    }

    private async Task<(List<string> Players, List<long> Heroes)> ThereAsync()
    {
        await using var db = pg.NewContext();
        var players = await db.CampaignSessionPlayers.OrderBy(p => p.SessionId).ThenBy(p => p.UserId).ToListAsync(Ct);
        var heroes = await db.CampaignSessionHeroes.OrderBy(h => h.HeroId).Select(h => h.HeroId).ToListAsync(Ct);
        return ([.. players.Select(p => $"{p.SessionId}:{p.UserId}:{p.State}")], heroes);
    }

    [Fact]
    public async Task Only_the_dms_of_a_live_campaign_record_who_was_there_and_only_for_its_own_ended_session()
    {
        var c = await _w.CampaignAsync();
        var session = await SessionRowAsync(c);
        var open = await SessionRowAsync(c, ended: false);
        var aria = await HeroAsync(c, PlayerId);
        var dead = await HeroAsync(c, PlayerId, HeroStanding.Dead);
        var dm = await HeroAsync(c, OwnerId);
        var watching = await HeroAsync(c, ViewerId);
        var other = await _w.CampaignAsync();
        var otherSession = await SessionRowAsync(other);
        var otherHero = await HeroAsync(other, PlayerId);
        var archived = await _w.CampaignAsync(archived: true);
        var archivedSession = await SessionRowAsync(archived);
        var archivedHero = await HeroAsync(archived, PlayerId);

        using (new AssertionScope())
        {
            foreach (var (name, user, campaign, sid, heroes, admin) in new (string, long?, long, long, long[], bool)[]
            {
                ("a player", PlayerId, c, session, [aria], false),
                ("a viewer", ViewerId, c, session, [aria], false),
                ("a stranger", StrangerId, c, session, [aria], false),
                ("an admin without a role", AdminId, c, session, [aria], true),
                ("nobody signed in", null, c, session, [aria], false),
                ("an archived campaign", OwnerId, archived, archivedSession, [archivedHero], false),
                ("the open session", OwnerId, c, open, [aria], false),
                ("another campaign's session", OwnerId, c, otherSession, [aria], false),
                ("a session of no campaign of the caller's", CoDmId, other, session, [aria], false),
                ("another campaign's hero", OwnerId, c, session, [aria, otherHero], false),
                ("a hero that is gone", OwnerId, c, session, [aria, long.MaxValue], false),
                ("a hero of someone who does not play", OwnerId, c, session, [aria, watching], false),
            })
                (await RecordAsync(user, campaign, sid, heroes, admin)).Should().BeFalse(name);

            var (players, there) = await ThereAsync();
            players.Should().BeEmpty("a refusal writes nothing");
            there.Should().BeEmpty("a refusal writes nothing");
        }

        using (new AssertionScope())
        {
            (await RecordAsync(OwnerId, c, session, [aria, dead])).Should().BeTrue("the Owner, with a dead hero");
            (await RecordAsync(CoDmId, c, session, [aria, dm])).Should().BeTrue("a Co-DM, naming one that is there already");

            var (players, there) = await ThereAsync();
            players.Should().Equal($"{session}:{OwnerId}:Joined", $"{session}:{PlayerId}:Joined");
            there.Should().Equal(aria, dead, dm);
        }
    }

    [Fact]
    public async Task A_viewer_sees_which_session_and_which_roll_came_from_a_story()
    {
        var c = await _w.CampaignAsync();
        var session = await SessionRowAsync(c, fromStory: true);
        await using (var db = pg.NewContext())
        {
            CampaignLogEntry Roll(RollLogPayload payload, int minute) => new()
            {
                CampaignId = c,
                UserId = OwnerId,
                Kind = CampaignLogKind.Roll,
                Label = "Perception",
                SessionId = session,
                CreatedAt = _w.Now.AddMinutes(minute),
                PayloadJson = JsonSerializer.Serialize(payload),
            };
            db.CampaignLogEntries.AddRange(
                Roll(new("", "", 17, [], [], "Normal", Roller: "Mira", FromStory: true), 1),
                Roll(new("", "d20 → [3] = 3", 3, [3], [3], "Normal", Roller: "Mira"), 2));
            await db.SaveChangesAsync(Ct);
        }

        var sessions = await _w.AsAsync(ViewerId, () => _w.Sessions.ListPageAsync(c, null, Ct));
        var items = await _w.AsAsync(
            ViewerId, () => new SessionJournal(new TestDb(pg), pg.Gate).ReadAsync(ViewerId, c, session, Ct));

        sessions.Sessions.Single().FromStory.Should().BeTrue();
        items!.Select(i => (i.Detail, i.FromStory)).Should().Equal(("Mira's roll of 17", true), ("d20 → [3] = 3", false));
    }
}