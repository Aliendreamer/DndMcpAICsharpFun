using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Access;

using NSubstitute;
using NSubstitute.ExceptionExtensions;

using static DndMcpAICsharpFun.Tests.Components.HeroPageData;

namespace DndMcpAICsharpFun.Tests.Components;

/// <summary>The Party tab: what each person is offered, the requests a DM answers and the picker.</summary>
public sealed class PartyTabModelTests
{
    private static CancellationToken Ct => Xunit.TestContext.Current.CancellationToken;

    private readonly ICampaignDetailSource _source = Substitute.For<ICampaignDetailSource>();

    private static Hero InCampaign(long id, long owner, HeroStanding standing) =>
        new(id, CampaignId, $"Hero {id}", DateTime.UnixEpoch) { UserId = owner, Standing = standing };

    private static Hero PracticeHero(long id) => new(id, null, $"Hero {id}", DateTime.UnixEpoch) { UserId = Player };

    private void Practice(params long[] ids) =>
        _source.PracticeHeroesAsync(Player, DndVersion.Edition2014, Arg.Any<CancellationToken>())
            .Returns([.. ids.Select(PracticeHero)]);

    private async Task<PartyTabModel> LoadedAsync(
        long reader, HeroPlace place, IReadOnlyList<Hero>? heroes = null, OwnHeroRequest? own = null)
    {
        _source.PlaceAsync(CampaignId, Arg.Any<CancellationToken>()).Returns(place);
        _source.OwnRequestAsync(CampaignId, reader, Arg.Any<CancellationToken>()).Returns(own);
        var model = new PartyTabModel(_source, reader);
        await model.LoadAsync(AccessFor(reader), heroes ?? [], Ct);
        return model;
    }

    private static OwnHeroRequest Request(HeroRequestState state) => new(9, "Borin", state, DateTime.UnixEpoch);

    [Fact]
    public async Task What_is_offered_follows_the_role_the_place_and_the_request()
    {
        (long Reader, HeroPlace Place, HeroRequestState? Own, bool Add, bool Change, bool After)[] rows =
        [
            (Player, HeroPlace.Free, null, true, false, false),
            (Player, HeroPlace.Taken, null, false, true, false),
            (Player, HeroPlace.NeedsYes, null, false, true, false),
            (Player, HeroPlace.AfterFight, null, false, false, true),
            (CoDm, HeroPlace.Taken, null, false, true, false),
            (Viewer, HeroPlace.None, null, false, false, false),
            (Viewer, HeroPlace.Free, null, false, false, false), // the role alone says no
            (Player, HeroPlace.Taken, HeroRequestState.Open, false, false, false), // the waiting line stands for it
            (Player, HeroPlace.Free, HeroRequestState.Open, true, false, false), // the active hero died meanwhile
            (Player, HeroPlace.NeedsYes, HeroRequestState.Refused, false, true, false),
        ];
        using var scope = new AssertionScope();
        foreach (var row in rows)
        {
            var model = await LoadedAsync(row.Reader, row.Place, own: row.Own is { } s ? Request(s) : null);
            (model.ShowAdd, model.ShowChange, model.ShowAfterFight)
                .Should().Be((row.Add, row.Change, row.After), $"{row.Reader} {row.Place} {row.Own}");
            (model.Waiting is not null).Should().Be(row.Own == HeroRequestState.Open);
            (model.Refused is not null).Should().Be(row.Own == HeroRequestState.Refused);
        }
    }

    [Fact]
    public async Task Only_the_DMs_read_the_requests_and_play_a_former_hero_again()
    {
        IReadOnlyList<Hero> heroes =
        [
            InCampaign(1, Player, HeroStanding.Active),
            InCampaign(2, Player, HeroStanding.Former),
            InCampaign(3, CoDm, HeroStanding.Former),
            InCampaign(4, CoDm, HeroStanding.Dead),
        ];

        var player = await LoadedAsync(Player, HeroPlace.Taken, heroes);
        await _source.DidNotReceive().RequestsAsync(CampaignId, Arg.Any<CancellationToken>());
        player.CanPlayAgain(heroes[2]).Should().BeFalse();

        var dm = await LoadedAsync(Owner, HeroPlace.Free, heroes);
        await _source.Received(1).RequestsAsync(CampaignId, Arg.Any<CancellationToken>());
        dm.CanPlayAgain(heroes[1]).Should().BeFalse("its player has an active hero");
        dm.CanPlayAgain(heroes[2]).Should().BeTrue();
        dm.CanPlayAgain(heroes[3]).Should().BeFalse("a dead hero is marked alive first");
        dm.Active.Select(h => h.Id).Should().Equal(1);
        dm.Former.Select(h => h.Id).Should().Equal(2, 3, 4);
    }

    [Fact]
    public async Task The_picker_offers_practice_heroes_and_own_living_former_ones()
    {
        Practice(11);
        var model = await LoadedAsync(Player, HeroPlace.Taken,
        [
            InCampaign(1, Player, HeroStanding.Active), InCampaign(2, Player, HeroStanding.Former),
            InCampaign(3, Player, HeroStanding.Dead), InCampaign(4, CoDm, HeroStanding.Former),
        ]);

        await model.OpenPickerAsync(Ct);

        model.PickerOpen.Should().BeTrue();
        model.Choices.Select(h => h.Id).Should().Equal(11, 2);
    }

    [Fact]
    public async Task A_live_reload_keeps_the_open_picker_and_its_choice()
    {
        Practice(11, 12);
        var model = await LoadedAsync(Player, HeroPlace.Taken);
        await model.OpenPickerAsync(Ct);
        model.Picked = 12;

        await model.LoadAsync(AccessFor(Player), [], Ct, quiet: true);
        model.PickerOpen.Should().BeTrue();
        model.Picked.Should().Be(12);

        Practice(11); // the picked hero was moved or deleted
        await model.LoadAsync(AccessFor(Player), [], Ct, quiet: true);
        model.PickerOpen.Should().BeTrue();
        model.Picked.Should().Be(0);
    }

    [Fact]
    public async Task A_quiet_reload_keeps_what_is_shown_when_a_read_fails()
    {
        Practice(11);
        var model = await LoadedAsync(Player, HeroPlace.Taken);
        await model.OpenPickerAsync(Ct);

        _source.PlaceAsync(CampaignId, Arg.Any<CancellationToken>()).ThrowsAsync(new InvalidOperationException("down"));
        _source.PracticeHeroesAsync(Player, DndVersion.Edition2014, Arg.Any<CancellationToken>())
            .ThrowsAsync(new InvalidOperationException("down"));
        await model.LoadAsync(AccessFor(Player), [], Ct, quiet: true);

        model.ShowChange.Should().BeTrue();
        model.Choices.Should().ContainSingle();
        model.Act.Message.Should().BeNull();
    }

    [Fact]
    public async Task A_click_whose_list_fails_says_so_and_opens_nothing()
    {
        _source.PracticeHeroesAsync(Player, DndVersion.Edition2014, Arg.Any<CancellationToken>())
            .ThrowsAsync(new InvalidOperationException("db down"));
        var model = await LoadedAsync(Player, HeroPlace.Taken);

        await model.OpenPickerAsync(Ct);

        model.PickerOpen.Should().BeFalse();
        model.Act.Message.Should().NotBeNull().And.NotContain("db down");
    }

    [Fact]
    public async Task A_hero_added_to_a_free_place_is_taken_at_once()
    {
        Practice(11);
        var model = await LoadedAsync(Player, HeroPlace.Free);
        await model.OpenPickerAsync(Ct);
        model.Choices.Select(h => h.Id).Should().Equal(11);
        model.Picked = 11;
        _source.ChangeHeroAsync(CampaignId, 11, Arg.Any<CancellationToken>()).Returns(HeroChangeResult.Changed);

        (await model.SubmitAsync(Ct)).Should().BeTrue();

        model.Last.Should().Be(HeroChangeResult.Changed);
    }

    [Fact]
    public async Task Asking_closes_the_picker_and_a_refusal_keeps_it_with_its_reason()
    {
        Practice(11);
        var model = await LoadedAsync(Player, HeroPlace.Taken);
        await model.OpenPickerAsync(Ct);
        model.Picked = 11;

        _source.ChangeHeroAsync(CampaignId, 11, Arg.Any<CancellationToken>()).Returns(HeroChangeResult.InFight);
        (await model.SubmitAsync(Ct)).Should().BeFalse();
        model.PickerOpen.Should().BeTrue();
        model.Picked.Should().Be(11);
        model.Act.Message.Should().Be(HeroPlaceTexts.Refusal(HeroChangeResult.InFight));

        _source.ChangeHeroAsync(CampaignId, 11, Arg.Any<CancellationToken>()).Returns(HeroChangeResult.Asked);
        (await model.SubmitAsync(Ct)).Should().BeTrue();
        model.PickerOpen.Should().BeFalse();
        model.Act.Message.Should().BeNull();
    }

    [Fact]
    public async Task The_answer_names_the_hero_the_DM_saw_and_a_changed_request_is_read_again()
    {
        var shown = new HeroRequestView(Player, 11, "Borin", DateTime.UnixEpoch, [], 3);
        _source.RequestsAsync(CampaignId, Arg.Any<CancellationToken>()).Returns([shown]);
        var model = await LoadedAsync(Owner, HeroPlace.Free);
        _source.AnswerRequestAsync(CampaignId, Player, 11, true, Arg.Any<CancellationToken>())
            .Returns(HeroChangeResult.Gone);
        _source.RequestsAsync(CampaignId, Arg.Any<CancellationToken>()).Returns([shown with { HeroId = 12 }]);

        await model.AnswerAsync(shown, allow: true, Ct);

        model.Act.Message.Should().Be(HeroPlaceTexts.RequestChangedText);
        model.Requests.Select(r => r.HeroId).Should().Equal(12);
    }

    [Fact]
    public async Task An_archived_campaign_offers_no_hero()
    {
        _source.PlaceAsync(CampaignId, Arg.Any<CancellationToken>()).Returns(HeroPlace.Free);
        var model = new PartyTabModel(_source, Player);

        await model.LoadAsync(AccessFor(Player) with { IsArchived = true }, [], Ct);

        model.ShowAdd.Should().BeFalse();
    }

    [Fact]
    public async Task The_fight_line_goes_when_the_fight_is_over()
    {
        Practice(11);
        var model = await LoadedAsync(Player, HeroPlace.Taken);
        await model.OpenPickerAsync(Ct);
        model.Picked = 11;
        _source.ChangeHeroAsync(CampaignId, 11, Arg.Any<CancellationToken>()).Returns(HeroChangeResult.InFight);
        model.TakeFight(true);
        await model.SubmitAsync(Ct);

        model.TakeFight(true); // another reload of the running fight
        model.Act.Message.Should().NotBeNull();
        model.TakeFight(false);

        model.Act.Message.Should().BeNull();
    }

    [Fact]
    public async Task Play_again_refused_for_a_new_active_hero_says_so()
    {
        var former = InCampaign(2, Player, HeroStanding.Former);
        var model = await LoadedAsync(Owner, HeroPlace.Free, [former]);
        _source.ActivateHeroAsync(CampaignId, 2, Arg.Any<CancellationToken>()).Returns(HeroChangeResult.NotAllowed);

        await model.PlayAgainAsync(2, Ct);

        model.Act.Message.Should().Be(HeroPlaceTexts.PlayerHasActiveText);
    }

    [Fact]
    public async Task A_right_that_is_gone_closes_the_picker()
    {
        Practice(11);
        var model = await LoadedAsync(Player, HeroPlace.Taken);
        await model.OpenPickerAsync(Ct);
        _source.PlaceAsync(CampaignId, Arg.Any<CancellationToken>()).Returns(HeroPlace.None);

        await model.LoadAsync(AccessFor(Viewer) with { CampaignId = CampaignId }, [], Ct, quiet: true);

        model.PickerOpen.Should().BeFalse();
        model.ShowChange.Should().BeFalse();
        model.Choices.Should().BeEmpty();
    }
}