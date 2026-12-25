using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.State;
using DndMcpAICsharpFun.Features.Live;

using NSubstitute;

using static DndMcpAICsharpFun.Tests.Components.HeroPageData;

namespace DndMcpAICsharpFun.Tests.Components;

/// <summary>Dead or alive on the hero page, and the campaigns a hero can't be brought into.</summary>
public sealed class HeroPageModelStandingTests
{
    private static CancellationToken Ct => Xunit.TestContext.Current.CancellationToken;

    private readonly FakeHeroPageSource _source = new();
    private readonly FakeHeroPagePanels _panels = new();

    private static HeroNowRead Now(bool inFight = false) =>
        new(new HeroNow(10, 30, 0, [], null, [], [], 0, new HeroFeatures([], [])), inFight, CampaignId);

    private static HeroRead Standing(HeroStanding standing, long owner, long reader, bool archived = false)
    {
        var read = Read(HeroId, owner, AccessFor(reader, archived), sheet: 1);
        return read with { Hero = read.Hero with { Standing = standing } };
    }

    private async Task<HeroPageModel> OpenedAsync(
        long reader, HeroStanding standing = HeroStanding.Active, long owner = Player, bool archived = false,
        bool inFight = false)
    {
        _source.Access = AccessFor(reader, archived);
        _source.Reads[HeroId] = Task.FromResult<HeroRead?>(Standing(standing, owner, reader, archived));
        _source.Nows[HeroId] = Task.FromResult<HeroNowRead?>(Now(inFight));
        var model = new HeroPageModel(_source, _panels, reader, new ListLogger());
        await model.OpenAsync(HeroId, Ct);
        return model;
    }

    [Fact]
    public async Task Only_the_Owner_and_Co_DMs_of_a_live_campaign_mark_a_hero()
    {
        (long Reader, bool Archived, bool Can)[] rows =
            [(Owner, false, true), (CoDm, false, true), (Player, false, false), (Viewer, false, false), (Owner, true, false)];
        using var scope = new AssertionScope();
        foreach (var row in rows)
        {
            var model = await OpenedAsync(row.Reader, archived: row.Archived);
            model.CanMark.Should().Be(row.Can, $"{row.Reader} archived {row.Archived}");
        }
    }

    [Fact]
    public async Task A_running_fight_blocks_marking_with_its_reason()
    {
        _source.FightRuns = true;
        var alive = await OpenedAsync(Owner);
        alive.MarkBlocked.Should().Be(HeroPlaceTexts.DeadInFightText);
        alive.AskMarkDead();
        await alive.MarkDeadAsync();
        _source.Marks.Should().BeEmpty();

        var dead = await OpenedAsync(Owner, HeroStanding.Dead);
        dead.MarkBlocked.Should().Be(HeroPlaceTexts.AliveInFightText);
        await dead.MarkAliveAsync();
        _source.Marks.Should().BeEmpty();
    }

    [Fact]
    public async Task Nothing_of_a_dead_hero_is_changed_or_rested()
    {
        var model = await OpenedAsync(Player, HeroStanding.Dead);

        model.IsDead.Should().BeTrue();
        model.CanChangeNow.Should().BeFalse();
        model.CanRest.Should().BeFalse();
    }

    [Fact]
    public async Task Mark_dead_asks_first_and_the_question_outlasts_a_live_reload()
    {
        var model = await OpenedAsync(Owner);
        await model.MarkDeadAsync();
        _source.Marks.Should().BeEmpty("nothing was asked yet");

        model.AskMarkDead();
        await model.OnLiveAsync(new LiveChange(CampaignPart.Party, HeroId));
        model.MarkAsked.Should().BeTrue();

        _source.Reads[HeroId] = Task.FromResult<HeroRead?>(Standing(HeroStanding.Dead, Player, Owner));
        await model.MarkDeadAsync();

        _source.Marks.Should().Equal((HeroId, false));
        model.MarkAsked.Should().BeFalse();
        model.IsDead.Should().BeTrue("the page reads the hero again");
    }

    [Fact]
    public async Task A_refused_mark_says_why()
    {
        var model = await OpenedAsync(Owner, HeroStanding.Dead);
        _source.MarkResult = HeroChangeResult.Gone;

        await model.MarkAliveAsync();

        model.MarkAction.Message.Should().Be(HeroPlaceTexts.Refusal(HeroChangeResult.Gone));
    }

    [Fact]
    public async Task A_live_change_of_standing_shows_without_a_new_version()
    {
        var model = await OpenedAsync(Player);
        _source.Reads[HeroId] = Task.FromResult<HeroRead?>(Standing(HeroStanding.Dead, Player, Player));

        await model.OnLiveAsync(new LiveChange(CampaignPart.Party, HeroId));

        model.IsDead.Should().BeTrue();
    }

    [Fact]
    public async Task Deleting_warns_only_a_player_about_their_active_hero()
    {
        (long Reader, HeroStanding Standing, bool Warns)[] rows =
        [
            (Player, HeroStanding.Active, true),
            (Player, HeroStanding.Former, false),
            (Player, HeroStanding.Dead, false),
            (Owner, HeroStanding.Active, false),
        ];
        using var scope = new AssertionScope();
        foreach (var row in rows)
        {
            var model = await OpenedAsync(row.Reader, row.Standing, owner: row.Reader);
            model.DeleteNeedsYes.Should().Be(row.Warns, $"{row.Reader} {row.Standing}");
        }
    }

    [Fact]
    public async Task Move_and_copy_list_the_campaigns_without_a_free_place_with_the_reason()
    {
        _source.Campaigns.MovableTargetsAsync(Player, DndVersion.Edition2014, Arg.Any<CancellationToken>()).Returns(
        [
            new CampaignSummary(1, Owner, "Free", "", DateTime.UnixEpoch, 0),
            new CampaignSummary(2, Owner, "Taken", "", DateTime.UnixEpoch, 0),
            new CampaignSummary(3, Owner, "Ask", "", DateTime.UnixEpoch, 0),
            new CampaignSummary(4, Owner, "Gone", "", DateTime.UnixEpoch, 0),
        ]);
        _source.Campaigns.PlaceAsync(1, Arg.Any<CancellationToken>()).Returns(HeroPlace.Free);
        _source.Campaigns.PlaceAsync(2, Arg.Any<CancellationToken>()).Returns(HeroPlace.Taken);
        _source.Campaigns.PlaceAsync(3, Arg.Any<CancellationToken>()).Returns(HeroPlace.NeedsYes);
        _source.Campaigns.PlaceAsync(4, Arg.Any<CancellationToken>()).Returns(HeroPlace.None);
        var picker = _source.MovePicker(Player, DndVersion.Edition2014);
        var copy = _source.CopyForm(Player);

        await picker.LoadAsync(Ct);
        await copy.LoadAsync(DndVersion.Edition2014, null, Ct);

        using var scope = new AssertionScope();
        foreach (var (targets, reason) in new (IReadOnlyList<CampaignSummary>, Func<long, string?>)[]
                 { (picker.Targets, picker.Reason), (copy.Targets!, copy.Reason) })
        {
            targets.Select(t => t.Id).Should().Equal(1, 2, 3);
            targets.Select(t => reason(t.Id)).Should().Equal(
                null, HeroPlaceTexts.PlaceReason(HeroPlace.Taken), HeroPlaceTexts.PlaceReason(HeroPlace.NeedsYes));
        }
        copy.SnapshotId = 1;
        copy.Name = "Mira";
        copy.CampaignId = 2;
        copy.Ready.Should().BeFalse();
    }
}