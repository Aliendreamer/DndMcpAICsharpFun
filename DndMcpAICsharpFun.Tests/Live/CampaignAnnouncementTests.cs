using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Members;
using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Tests.Persistence;
using DndMcpAICsharpFun.Tests.TestDoubles;

using Microsoft.EntityFrameworkCore;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Live;

/// <summary>
/// What each campaign, member, hero, note and log save tells open pages: the exact messages after a commit, and nothing
/// for a refused save. Row-level security is real (the repositories run as the runtime login).
/// </summary>
[Collection("postgres")]
public sealed class CampaignAnnouncementTests(PostgresFixture pg) : IAsyncLifetime
{
    private const long InviteeId = 7;
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private readonly RecordingAnnouncer _live = new();

    public async ValueTask InitializeAsync()
    {
        await pg.ResetAsync();
        await using var db = pg.NewContext();
        foreach (var id in new[] { OwnerId, CoDmId, PlayerId, ViewerId, StrangerId, AdminId, InviteeId })
            db.Users.Add(new User(id, $"user{id}")
            {
                KeycloakSubject = $"sub-{id}", Email = $"user{id}@example.com", CreatedAt = DateTimeOffset.UtcNow,
            });
        await db.SaveChangesAsync(Ct);
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private CampaignRepository Campaigns(TimeProvider? clock = null) =>
        new(new TestDb(pg), clock ?? TimeProvider.System, pg.Gate, pg.Session, null, _live);

    private CampaignMemberService Members() => new(new TestDb(pg), pg.Gate, _live);

    private HeroRepository Heroes() => new(new TestDb(pg), TimeProvider.System, pg.Gate, _live);

    private NoteRepository Notes() => new(new TestDb(pg), TimeProvider.System, _live);

    private HistoryRepository History() => new(new TestDb(pg), TimeProvider.System, _live);

    private CampaignLogRepository Log() => new(new TestDb(pg), TimeProvider.System, pg.Gate, _live);

    private static (long, CampaignPart, long?) Msg(long campaign, CampaignPart part, long? item = null) => (campaign, part, item);

    private async Task<long> HeroAsync(long? campaign, long user, DndVersion? practice = null)
    {
        await using var db = pg.NewContext();
        var hero = new Hero(0, campaign, "Pip", DateTime.UtcNow) { UserId = user, PracticeEdition = practice };
        db.Heroes.Add(hero);
        await db.SaveChangesAsync(Ct);
        db.HeroSnapshots.Add(new HeroSnapshot(0, hero.Id, 1, "s1", 1, DateTime.UtcNow, new CharacterSheet()));
        await db.SaveChangesAsync(Ct);
        return hero.Id;
    }

    // ---- Settings ----

    [Fact]
    public async Task Books_edition_and_books_save_announces_Settings()
    {
        var c = await pg.CampaignAsync(OwnerId);
        using (pg.Session.RunAsUser(OwnerId))
        {
            (await Campaigns().SetBooksAsync(c, OwnerId, DndVersion.Edition2014, CampaignScopeResolver.CoreBooksFor(DndVersion.Edition2014)))
                .Should().BeTrue();
            (await Campaigns().TrySetBooksAsync(c, OwnerId, DndVersion.Edition2014, CampaignScopeResolver.CoreBooksFor(DndVersion.Edition2014)))
                .Should().Be(OwnerEditResult.Ok);
        }

        _live.Campaigns.Should().Equal(Msg(c, CampaignPart.Settings), Msg(c, CampaignPart.Settings));
        _live.Invites.Should().BeEmpty();
    }

    [Fact]
    public async Task Setting_text_save_announces_Settings()
    {
        var c = await pg.CampaignAsync(OwnerId);
        using (pg.Session.RunAsUser(OwnerId))
            (await Campaigns().SetSettingAsync(c, OwnerId, "Eberron")).Should().BeTrue();

        _live.Campaigns.Should().Equal(Msg(c, CampaignPart.Settings));
    }

    [Fact]
    public async Task Uses_bastions_save_announces_Settings()
    {
        var c = await pg.CampaignAsync(OwnerId, edition: DndVersion.Edition2024);
        using (pg.Session.RunAsUser(OwnerId))
        {
            (await Campaigns().SetUsesBastionsAsync(c, OwnerId, true)).Should().BeTrue();
            (await Campaigns().TrySetUsesBastionsAsync(c, OwnerId, false)).Should().Be(OwnerEditResult.Ok);
        }

        _live.Campaigns.Should().Equal(Msg(c, CampaignPart.Settings), Msg(c, CampaignPart.Settings));
    }

    [Fact]
    public async Task Public_flag_save_announces_Settings()
    {
        var c = await pg.CampaignAsync(OwnerId);
        using (pg.Session.RunAsUser(OwnerId))
            (await Campaigns().SetPublicAsync(c, OwnerId, true)).Should().BeTrue();

        _live.Campaigns.Should().Equal(Msg(c, CampaignPart.Settings));
    }

    [Fact]
    public async Task Refused_settings_saves_announce_nothing()
    {
        var live = await pg.CampaignAsync(OwnerId);
        var archived = await pg.CampaignAsync(OwnerId, archivedAt: DateTime.UtcNow);
        await pg.MemberAsync(live, PlayerId, CampaignRole.Player);
        var books = CampaignScopeResolver.CoreBooksFor(DndVersion.Edition2014);

        using (pg.Session.RunAsUser(PlayerId))
        {
            (await Campaigns().SetSettingAsync(live, PlayerId, "x")).Should().BeFalse();
            (await Campaigns().SetPublicAsync(live, PlayerId, true)).Should().BeFalse();
            (await Campaigns().SetBooksAsync(live, PlayerId, DndVersion.Edition2014, books)).Should().BeFalse();
        }
        using (pg.Session.RunAsUser(OwnerId))
        {
            (await Campaigns().SetSettingAsync(archived, OwnerId, "x")).Should().BeFalse();
            (await Campaigns().SetPublicAsync(archived, OwnerId, true)).Should().BeFalse();
            (await Campaigns().SetUsesBastionsAsync(live, OwnerId, true)).Should().BeFalse("a 2014 campaign has no Bastions");
            (await Campaigns().DeleteAsync(archived, OwnerId)).Should().BeFalse();
        }
        using (pg.Session.RunAsUser(PlayerId))
            (await Campaigns().DeleteAsync(live, PlayerId)).Should().BeFalse();

        _live.Campaigns.Should().BeEmpty();
        _live.Invites.Should().BeEmpty();
    }

    // ---- Deleted ----

    [Fact]
    public async Task Delete_announces_Deleted_and_tells_each_pending_invitee()
    {
        var c = await pg.CampaignAsync(OwnerId);
        await pg.MemberAsync(c, PlayerId, CampaignRole.Player);
        await pg.MemberAsync(c, InviteeId, CampaignRole.Player, MembershipStatus.Invited);

        using (pg.Session.RunAsUser(OwnerId))
            (await Campaigns().DeleteAsync(c, OwnerId)).Should().BeTrue();

        _live.Campaigns.Should().Equal(Msg(c, CampaignPart.Deleted));
        _live.Invites.Should().Equal(InviteeId);
    }

    [Fact]
    public async Task Admin_delete_of_an_old_archived_campaign_announces_Deleted_and_tells_pending_invitees()
    {
        var c = await pg.CampaignAsync(OwnerId, archivedAt: DateTime.UtcNow.AddDays(-400));
        await pg.MemberAsync(c, InviteeId, CampaignRole.Player, MembershipStatus.Invited);

        using (pg.Session.RunAsUser(OwnerId))
            (await Campaigns().AdminDeleteArchivedAsync(c, OwnerId)).Should().BeFalse();
        _live.Campaigns.Should().BeEmpty("not an admin");

        using (pg.Session.RunAsUser(AdminId, isAdmin: true))
            (await Campaigns().AdminDeleteArchivedAsync(c, AdminId)).Should().BeTrue();

        _live.Campaigns.Should().Equal(Msg(c, CampaignPart.Deleted));
        _live.Invites.Should().Equal(InviteeId);
    }

    [Fact]
    public async Task Admin_delete_of_a_young_archived_campaign_announces_nothing()
    {
        var c = await pg.CampaignAsync(OwnerId, archivedAt: DateTime.UtcNow.AddDays(-30));
        using (pg.Session.RunAsUser(AdminId, isAdmin: true))
            (await Campaigns().AdminDeleteArchivedAsync(c, AdminId)).Should().BeFalse();

        _live.Campaigns.Should().BeEmpty();
        _live.Invites.Should().BeEmpty();
    }

    // ---- Members ----

    [Fact]
    public async Task Invite_announces_Members_and_tells_pending_members()
    {
        var c = await pg.CampaignAsync(OwnerId);
        using (pg.Session.RunAsUser(OwnerId))
            (await Members().InviteAsync(c, OwnerId, "user7@example.com", CampaignRole.Player, Ct)).Should().Be(InviteResult.Invited);

        _live.Campaigns.Should().Equal(Msg(c, CampaignPart.Members));
        _live.Invites.Should().Equal(InviteeId);
    }

    [Fact]
    public async Task Invite_that_updates_a_role_announces_too()
    {
        var c = await pg.CampaignAsync(OwnerId);
        await pg.MemberAsync(c, InviteeId, CampaignRole.Viewer, MembershipStatus.Invited);
        using (pg.Session.RunAsUser(OwnerId))
            (await Members().InviteAsync(c, OwnerId, "user7@example.com", CampaignRole.Player, Ct)).Should().Be(InviteResult.RoleUpdated);

        _live.Campaigns.Should().Equal(Msg(c, CampaignPart.Members));
        _live.Invites.Should().Equal(InviteeId);
    }

    [Fact]
    public async Task Refused_invites_announce_nothing()
    {
        var c = await pg.CampaignAsync(OwnerId);
        await pg.MemberAsync(c, PlayerId, CampaignRole.Player);
        using (pg.Session.RunAsUser(OwnerId))
        {
            (await Members().InviteAsync(c, OwnerId, "nobody@example.com", CampaignRole.Player, Ct)).Should().Be(InviteResult.NoSuchAccount);
            (await Members().InviteAsync(c, OwnerId, "user7@example.com", CampaignRole.Owner, Ct)).Should().Be(InviteResult.NotAllowed);
        }
        using (pg.Session.RunAsUser(PlayerId))
            (await Members().InviteAsync(c, PlayerId, "user7@example.com", CampaignRole.Player, Ct)).Should().Be(InviteResult.NotAllowed);

        _live.Campaigns.Should().BeEmpty();
        _live.Invites.Should().BeEmpty();
    }

    [Fact]
    public async Task Answering_an_invite_announces_Members_and_tells_the_invitee()
    {
        var c = await pg.CampaignAsync(OwnerId);
        await pg.MemberAsync(c, InviteeId, CampaignRole.Player, MembershipStatus.Invited);
        using (pg.Session.RunAsUser(InviteeId))
            (await Members().RespondAsync(c, InviteeId, accept: true, Ct)).Should().BeTrue();

        _live.Campaigns.Should().Equal(Msg(c, CampaignPart.Members));
        _live.Invites.Should().Equal(InviteeId);
    }

    [Fact]
    public async Task Answering_without_an_invite_announces_nothing()
    {
        var c = await pg.CampaignAsync(OwnerId);
        using (pg.Session.RunAsUser(InviteeId))
            (await Members().RespondAsync(c, InviteeId, accept: true, Ct)).Should().BeFalse();

        _live.Campaigns.Should().BeEmpty();
        _live.Invites.Should().BeEmpty();
    }

    [Fact]
    public async Task Leaving_announces_Members_Party_Bastions_and_tells_the_member()
    {
        var c = await pg.CampaignAsync(OwnerId);
        await pg.MemberAsync(c, PlayerId, CampaignRole.Player);
        using (pg.Session.RunAsUser(PlayerId))
            (await Members().LeaveAsync(c, PlayerId, Ct)).Should().BeTrue();

        _live.Campaigns.Should().BeEquivalentTo([
            Msg(c, CampaignPart.Members), Msg(c, CampaignPart.Party), Msg(c, CampaignPart.Bastions)]);
        _live.Invites.Should().Equal(PlayerId);
    }

    [Fact]
    public async Task Removing_a_member_announces_the_same_and_tells_the_member()
    {
        var c = await pg.CampaignAsync(OwnerId);
        await pg.MemberAsync(c, PlayerId, CampaignRole.Player);
        using (pg.Session.RunAsUser(OwnerId))
            (await Members().RemoveAsync(c, OwnerId, PlayerId, Ct)).Should().BeTrue();

        _live.Campaigns.Should().BeEquivalentTo([
            Msg(c, CampaignPart.Members), Msg(c, CampaignPart.Party), Msg(c, CampaignPart.Bastions)]);
        _live.Invites.Should().Equal(PlayerId);
    }

    [Fact]
    public async Task Changing_a_role_announces_the_same_and_tells_the_member()
    {
        var c = await pg.CampaignAsync(OwnerId);
        await pg.MemberAsync(c, PlayerId, CampaignRole.Player);
        using (pg.Session.RunAsUser(OwnerId))
            (await Members().ChangeRoleAsync(c, OwnerId, PlayerId, CampaignRole.Viewer, Ct)).Should().BeTrue();

        _live.Campaigns.Should().BeEquivalentTo([
            Msg(c, CampaignPart.Members), Msg(c, CampaignPart.Party), Msg(c, CampaignPart.Bastions)]);
        _live.Invites.Should().Equal(PlayerId);
    }

    [Fact]
    public async Task Refused_member_changes_announce_nothing()
    {
        var c = await pg.CampaignAsync(OwnerId);
        await pg.MemberAsync(c, PlayerId, CampaignRole.Player);
        await pg.MemberAsync(c, ViewerId, CampaignRole.Viewer);

        using (pg.Session.RunAsUser(OwnerId))
        {
            (await Members().LeaveAsync(c, OwnerId, Ct)).Should().BeFalse("the Owner cannot leave");
            (await Members().RemoveAsync(c, OwnerId, OwnerId, Ct)).Should().BeFalse();
            (await Members().ChangeRoleAsync(c, OwnerId, PlayerId, CampaignRole.Owner, Ct)).Should().BeFalse();
        }
        using (pg.Session.RunAsUser(PlayerId))
        {
            (await Members().RemoveAsync(c, PlayerId, ViewerId, Ct)).Should().BeFalse();
            (await Members().ChangeRoleAsync(c, PlayerId, ViewerId, CampaignRole.CoDm, Ct)).Should().BeFalse();
        }

        _live.Campaigns.Should().BeEmpty();
        _live.Invites.Should().BeEmpty();
    }

    // ---- Heroes (Party) ----

    [Fact]
    public async Task Creating_a_hero_in_a_campaign_announces_Party_with_the_hero()
    {
        var c = await pg.CampaignAsync(OwnerId);
#pragma warning disable CS0618 // test-setup helper, the one way besides moving that adds a hero straight to a campaign
        long hero;
        using (pg.Session.RunAsUser(OwnerId))
            hero = await Heroes().CreateAsync(c, "Pip");
#pragma warning restore CS0618

        _live.Campaigns.Should().Equal(Msg(c, CampaignPart.Party, hero));
    }

    [Fact]
    public async Task A_practice_hero_announces_nothing()
    {
        using (pg.Session.RunAsUser(PlayerId))
        {
            var hero = await Heroes().CreatePracticeAsync(PlayerId, "Solo", DndVersion.Edition2014, new CharacterSheet());
            (await Heroes().SetBuildAsync(hero, PlayerId, null)).Should().BeTrue();
            await Heroes().SaveSnapshotAsync(PlayerId, hero, 2, "s2", new CharacterSheet());
            await Heroes().DeleteAsync(hero, PlayerId);
        }

        _live.Campaigns.Should().BeEmpty();
    }

    [Fact]
    public async Task Moving_a_hero_in_and_out_announces_Party_for_that_campaign()
    {
        var c = await pg.CampaignAsync(OwnerId);
        await pg.MemberAsync(c, PlayerId, CampaignRole.Player);
        var hero = await HeroAsync(null, PlayerId, DndVersion.Edition2014);

        using (pg.Session.RunAsUser(PlayerId))
        {
            (await Heroes().MoveToCampaignAsync(hero, c, PlayerId)).Should().Be(MoveResult.Moved);
            (await Heroes().MoveOutAsync(hero, PlayerId)).Should().Be(MoveResult.Moved);
        }

        // Moving out also drops the hero's Bastion links, so the Bastions of the campaign it left are told too.
        _live.Campaigns.Should().Equal(
            Msg(c, CampaignPart.Party, hero), Msg(c, CampaignPart.Party, hero), Msg(c, CampaignPart.Bastions));
    }

    [Fact]
    public async Task A_copied_hero_announces_Party_for_the_campaign_it_comes_into_only()
    {
        var from = await pg.CampaignAsync(OwnerId);
        var to = await pg.CampaignAsync(OwnerId);
        var hero = await HeroAsync(from, OwnerId);

        using (pg.Session.RunAsUser(OwnerId))
        {
            var version = (await Heroes().GetSnapshotsAsync(OwnerId, hero))[0].Id;
            (await Heroes().CopyToCampaignAsync(version, from + to + 1000, "X", OwnerId)).HeroId.Should().BeNull();
            var copy = await Heroes().CopyToCampaignAsync(version, to, "Copy", OwnerId);

            _live.Campaigns.Should().Equal(Msg(to, CampaignPart.Party, copy.HeroId));
        }
    }

    [Fact]
    public async Task Refused_hero_moves_announce_nothing()
    {
        var c = await pg.CampaignAsync(OwnerId);
        await pg.MemberAsync(c, ViewerId, CampaignRole.Viewer);
        var practice = await HeroAsync(null, ViewerId, DndVersion.Edition2014);
        var inCampaign = await HeroAsync(c, PlayerId);

        using (pg.Session.RunAsUser(ViewerId))
        {
            (await Heroes().MoveToCampaignAsync(practice, c, ViewerId)).Should().Be(MoveResult.NotFound);
            (await Heroes().MoveOutAsync(practice, ViewerId)).Should().Be(MoveResult.NotFound);
        }
        using (pg.Session.RunAsUser(StrangerId))
            (await Heroes().MoveOutAsync(inCampaign, StrangerId)).Should().Be(MoveResult.NotFound);

        _live.Campaigns.Should().BeEmpty();
    }

    [Fact]
    public async Task Linking_a_build_announces_Party_for_a_campaign_hero()
    {
        var c = await pg.CampaignAsync(OwnerId);
        await pg.MemberAsync(c, PlayerId, CampaignRole.Player);
        var hero = await HeroAsync(c, PlayerId);
        using (pg.Session.RunAsUser(PlayerId))
            (await Heroes().SetBuildAsync(hero, PlayerId, null)).Should().BeTrue();

        _live.Campaigns.Should().Equal(Msg(c, CampaignPart.Party, hero));
    }

    [Fact]
    public async Task Saving_a_snapshot_announces_Party_and_a_refused_one_nothing()
    {
        var c = await pg.CampaignAsync(OwnerId);
        await pg.MemberAsync(c, PlayerId, CampaignRole.Player);
        var hero = await HeroAsync(c, PlayerId);

        using (pg.Session.RunAsUser(StrangerId))
        {
            var refused = async () => await Heroes().SaveSnapshotAsync(StrangerId, hero, 2, "x", new CharacterSheet());
            await refused.Should().ThrowAsync<UnauthorizedAccessException>();
        }
        using (pg.Session.RunAsUser(OwnerId))
            (await Heroes().SetBuildAsync(hero, OwnerId, null)).Should().BeFalse("not the Owner's hero");
        _live.Campaigns.Should().BeEmpty();

        using (pg.Session.RunAsUser(PlayerId))
            await Heroes().SaveSnapshotAsync(PlayerId, hero, 2, "s2", new CharacterSheet());

        _live.Campaigns.Should().Equal(Msg(c, CampaignPart.Party, hero));
    }

    [Fact]
    public async Task Deleting_a_hero_announces_Party_and_someone_elses_hero_nothing()
    {
        var c = await pg.CampaignAsync(OwnerId);
        await pg.MemberAsync(c, PlayerId, CampaignRole.Player);
        var hero = await HeroAsync(c, PlayerId);

        using (pg.Session.RunAsUser(StrangerId))
            await Heroes().DeleteAsync(hero, StrangerId);
        _live.Campaigns.Should().BeEmpty();

        using (pg.Session.RunAsUser(PlayerId))
        {
            await Heroes().DeleteAsync(hero, PlayerId);
            _live.Campaigns.Should().Equal(Msg(c, CampaignPart.Party, hero), Msg(c, CampaignPart.Bastions));

            _live.Campaigns.Clear();
            await Heroes().DeleteAsync(hero, PlayerId);
            _live.Campaigns.Should().BeEmpty("the hero is already gone");
        }
    }

    private async Task<(long campaign, long hero, long combatant)> FightWithHeroAsync()
    {
        var c = await pg.CampaignAsync(OwnerId);
        await pg.MemberAsync(c, CoDmId, CampaignRole.CoDm);
        await pg.MemberAsync(c, PlayerId, CampaignRole.Player);
        var hero = await HeroAsync(c, PlayerId);
        await using var db = pg.NewContext();
        var combat = new DndMcpAICsharpFun.Features.Combat.Combat
        {
            CampaignId = c, UserId = OwnerId, Name = "Ambush", Edition = DndVersion.Edition2014,
            Status = CombatStatus.Active, Round = 1, CreatedAt = DateTime.UtcNow,
        };
        db.Combats.Add(combat);
        await db.SaveChangesAsync(Ct);
        var combatant = new Combatant { CombatId = combat.Id, HeroId = hero, Name = "Pip", IsPlayer = true, MaxHp = 10, CurrentHp = 10 };
        db.Combatants.Add(combatant);
        await db.SaveChangesAsync(Ct);
        return (c, hero, combatant.Id);
    }

    [Fact]
    public async Task Saving_fight_hp_announces_Party_with_the_hero_and_a_refused_save_nothing()
    {
        var (c, hero, combatant) = await FightWithHeroAsync();

        using (pg.Session.RunAsUser(PlayerId))
            (await Heroes().SaveFightHpAsync(combatant, 4, 0)).Should().BeFalse("only the Owner or Co-DM writes it");
        _live.Campaigns.Should().BeEmpty();

        using (pg.Session.RunAsUser(CoDmId))
            (await Heroes().SaveFightHpAsync(combatant, 4, 0)).Should().BeTrue();

        _live.Campaigns.Should().Equal(Msg(c, CampaignPart.Party, hero));
    }

    // ---- Notes ----

    [Fact]
    public async Task Note_create_update_delete_announce_Notes()
    {
        var c = await pg.CampaignAsync(OwnerId);
        await pg.MemberAsync(c, PlayerId, CampaignRole.Player);
        long note;
        using (pg.Session.RunAsUser(PlayerId))
        {
            note = (await Notes().CreateAsync(PlayerId, c, "t", "body"))!.Value;
            (await Notes().UpdateAsync(note, c, PlayerId, "t2", "body")).Should().BeTrue();
            (await Notes().DeleteAsync(note, c, PlayerId)).Should().BeTrue();
        }

        _live.Campaigns.Should().Equal(Msg(c, CampaignPart.Notes), Msg(c, CampaignPart.Notes), Msg(c, CampaignPart.Notes));
    }

    [Fact]
    public async Task Refused_note_saves_announce_nothing()
    {
        var c = await pg.CampaignAsync(OwnerId);
        await pg.MemberAsync(c, PlayerId, CampaignRole.Player);
        await pg.MemberAsync(c, ViewerId, CampaignRole.Viewer);
        long note;
        using (pg.Session.RunAsUser(PlayerId))
            note = (await Notes().CreateAsync(PlayerId, c, "t", "b"))!.Value;
        _live.Campaigns.Clear();

        using (pg.Session.RunAsUser(ViewerId))
        {
            (await Notes().CreateAsync(ViewerId, c, "t", "b")).Should().BeNull();
            (await Notes().UpdateAsync(note, c, ViewerId, "x", "x")).Should().BeFalse();
            (await Notes().DeleteAsync(note, c, ViewerId)).Should().BeFalse();
        }

        _live.Campaigns.Should().BeEmpty();
    }

    // ---- History ----

    [Fact]
    public async Task History_add_update_delete_announce_History_once_each()
    {
        var c = await pg.CampaignAsync(OwnerId);
        var day = new DateOnly(2026, 3, 1);
        using (pg.Session.RunAsUser(OwnerId))
        {
            var id = (await History().AddAsync(OwnerId, c, "t", day, "b"))!.Value;
            (await History().UpdateAsync(id, c, "t2", day, "b")).Should().BeTrue();
            (await History().DeleteAsync(id, c)).Should().BeTrue();
        }

        _live.Campaigns.Should().Equal(Msg(c, CampaignPart.History), Msg(c, CampaignPart.History), Msg(c, CampaignPart.History));
    }

    [Fact]
    public async Task Refused_history_writes_announce_nothing()
    {
        var c = await pg.CampaignAsync(OwnerId);
        await pg.MemberAsync(c, PlayerId, CampaignRole.Player);
        var day = new DateOnly(2026, 3, 1);
        long id;
        using (pg.Session.RunAsUser(OwnerId))
            id = (await History().AddAsync(OwnerId, c, "t", day, "b"))!.Value;
        _live.Campaigns.Clear();

        using (pg.Session.RunAsUser(PlayerId))
        {
            (await History().AddAsync(PlayerId, c, "t", day, "b")).Should().BeNull();
            (await History().UpdateAsync(id, c, "x", day, "x")).Should().BeFalse();
            (await History().DeleteAsync(id, c)).Should().BeFalse();
        }
        using (pg.Session.RunAsUser(OwnerId))
            (await History().AddAsync(OwnerId, c, "", day, "b")).Should().BeNull();

        _live.Campaigns.Should().BeEmpty();
    }

    // ---- Log ----

    private static readonly EncounterLogPayload Encounter = new("Deadly", 500, 750, new[] { 3, 3 }, [], true, null);

    private static readonly CombatLogPayload Fight = new("Ambush", "2014", 3, []);

    [Fact]
    public async Task Log_entries_reveal_and_delete_announce_Log()
    {
        var c = await pg.CampaignAsync(OwnerId);
        long entry;
        using (pg.Session.RunAsUser(OwnerId))
        {
            entry = await Log().AddEncounterAsync(OwnerId, c, Encounter, "r", hidden: false);
            await Log().AddEncounterAsync(OwnerId, c, Encounter, "e", hidden: true);
            await Log().AddCombatAsync(OwnerId, c, Fight, "f");
            await Log().RevealAsync(entry + 1, c, OwnerId);
            await Log().DeleteAsync(entry, c, OwnerId);
        }

        _live.Campaigns.Should().HaveCount(5).And.AllSatisfy(m =>
        {
            m.CampaignId.Should().Be(c);
            m.Part.Should().Be(CampaignPart.Log);
            m.ItemId.Should().BeNull();
        });
    }

    [Fact]
    public async Task Refused_log_saves_announce_nothing()
    {
        var c = await pg.CampaignAsync(OwnerId);
        await pg.MemberAsync(c, PlayerId, CampaignRole.Player);
        await pg.MemberAsync(c, ViewerId, CampaignRole.Viewer);
        long entry;
        using (pg.Session.RunAsUser(OwnerId))
            entry = await Log().AddEncounterAsync(OwnerId, c, Encounter, "r", hidden: false);
        _live.Campaigns.Clear();

        using (pg.Session.RunAsUser(ViewerId))
            (await Log().AddEncounterAsync(ViewerId, c, Encounter, "r", hidden: false)).Should().Be(0);
        using (pg.Session.RunAsUser(PlayerId))
        {
            (await Log().AddEncounterAsync(PlayerId, c, Encounter, "e", hidden: true)).Should().Be(0);
            await Log().RevealAsync(entry, c, PlayerId);
            await Log().DeleteAsync(entry, c, PlayerId);
        }
        using (pg.Session.RunAsUser(OwnerId))
            await Log().DeleteAsync(entry + 100, c, OwnerId);

        _live.Campaigns.Should().BeEmpty();
    }

    // ---- Lookups never disturb a finished save ----

    [Fact]
    public async Task An_invite_whose_token_is_cancelled_right_after_the_commit_still_returns_Invited()
    {
        var c = await pg.CampaignAsync(OwnerId);
        using var cts = new CancellationTokenSource();
        // The write opens context 1; the invitee lookup that follows the commit opens context 2: cancel as it opens.
        var factory = new HookedDbFactory(new TestDb(pg), n => { if (n == 2) cts.Cancel(); });
        var service = new CampaignMemberService(factory, pg.Gate, _live);

        InviteResult result;
        using (pg.Session.RunAsUser(OwnerId))
            result = await service.InviteAsync(c, OwnerId, "user7@example.com", CampaignRole.Player, cts.Token);

        result.Should().Be(InviteResult.Invited);
        _live.Campaigns.Should().Equal(Msg(c, CampaignPart.Members));
        _live.Invites.Should().Equal(InviteeId);
        _live.LookupFailures.Should().BeEmpty();
    }

    [Fact]
    public async Task A_failed_invitee_read_after_an_invite_is_logged_and_the_invite_still_answers()
    {
        var c = await pg.CampaignAsync(OwnerId);
        var factory = new HookedDbFactory(new TestDb(pg), n => { if (n == 2) throw new InvalidOperationException("boom"); });
        var service = new CampaignMemberService(factory, pg.Gate, _live);

        using (pg.Session.RunAsUser(OwnerId))
            (await service.InviteAsync(c, OwnerId, "user7@example.com", CampaignRole.Player, Ct)).Should().Be(InviteResult.Invited);

        _live.Campaigns.Should().Equal(Msg(c, CampaignPart.Members));
        _live.Invites.Should().BeEmpty("the invitee could not be read");
        _live.LookupFailures.Should().ContainSingle();
    }

    [Fact]
    public async Task A_failed_invitee_read_before_a_delete_is_logged_and_the_delete_still_goes_through()
    {
        var c = await pg.CampaignAsync(OwnerId);
        await pg.MemberAsync(c, InviteeId, CampaignRole.Player, MembershipStatus.Invited);
        var factory = new HookedDbFactory(new TestDb(pg), n => { if (n == 1) throw new InvalidOperationException("boom"); });
        var campaigns = new CampaignRepository(factory, TimeProvider.System, pg.Gate, pg.Session, null, _live);

        using (pg.Session.RunAsUser(OwnerId))
            (await campaigns.DeleteAsync(c, OwnerId)).Should().BeTrue();

        _live.Campaigns.Should().Equal(Msg(c, CampaignPart.Deleted));
        _live.Invites.Should().BeEmpty();
        _live.LookupFailures.Should().ContainSingle();
    }

}
