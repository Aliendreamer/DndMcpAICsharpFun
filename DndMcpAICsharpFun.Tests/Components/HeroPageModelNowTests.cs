using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Access;
using DndMcpAICsharpFun.Features.Campaigns.State;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

using Microsoft.Extensions.Logging;

using static DndMcpAICsharpFun.Tests.Components.HeroPageData;

namespace DndMcpAICsharpFun.Tests.Components;

/// <summary>The hero page's "Now" part: reading the state, one press, and who may press.</summary>
public sealed class HeroPageModelNowTests
{
    private static CancellationToken Ct => Xunit.TestContext.Current.CancellationToken;

    private static readonly LiveChange Party = new(CampaignPart.Party, HeroId);
    private static readonly LiveChange Combat = new(CampaignPart.Combat, null);

    private readonly FakeHeroPageSource _source = new();
    private readonly FakeHeroPagePanels _panels = new();
    private readonly ListLogger _log = new();

    private async Task<HeroPageModel> OpenedAsync(long reader = Owner, long heroOwner = Owner, bool archived = false)
    {
        _source.Access = AccessFor(reader, archived);
        _source.Reads[HeroId] = Task.FromResult<HeroRead?>(Read(HeroId, heroOwner, AccessFor(reader, archived), sheet: 1));
        Answer(Now());
        var model = new HeroPageModel(_source, _panels, reader, _log);
        await model.OpenAsync(HeroId, Ct);
        return model;
    }

    private void Answer(HeroNowRead? now) => _source.Nows[HeroId] = Task.FromResult(now);

    [Fact]
    public async Task A_state_that_cannot_be_read_leaves_the_hero_page_working()
    {
        _source.Access = AccessFor(Owner);
        _source.Reads[HeroId] = Task.FromResult<HeroRead?>(Read(HeroId, Owner, AccessFor(Owner)));
        _source.Nows[HeroId] = Task.FromException<HeroNowRead?>(new InvalidOperationException("down"));
        var model = new HeroPageModel(_source, _panels, Owner, _log);

        await model.OpenAsync(HeroId, Ct);

        model.Hero.Should().NotBeNull();
        model.Now.Should().BeNull();
        model.NowFailed.Should().BeTrue();
        _log.Entries.Should().ContainSingle(e => e.Level == LogLevel.Warning)
            .Which.Text.Should().Be($"Hero page: reading the current state of hero {HeroId} failed");
    }

    // The empty sheet that stands in for a broken one must never become the hero's next version.
    [Fact]
    public async Task A_hero_whose_newest_sheet_cannot_be_read_is_not_edited_or_levelled()
    {
        _source.Access = AccessFor(Owner);
        var read = Read(HeroId, Owner, AccessFor(Owner), sheet: 1);
        read.Hero.LatestSnapshot = Sheet(1) with { Sheet = new CharacterSheet { Unreadable = true } };
        _source.Reads[HeroId] = Task.FromResult<HeroRead?>(read);
        Answer(Now());
        var model = new HeroPageModel(_source, _panels, Owner, _log);
        await model.OpenAsync(HeroId, Ct);

        await model.SyncEditorAsync(true);

        model.SheetUnreadable.Should().BeTrue();
        model.Editing.Should().BeFalse();
        model.Tabs.Should().NotContain(HeroPageModel.LevelUpTab).And.Contain(HeroPageModel.VersionsTab);
    }

    [Fact]
    public async Task Repairing_shows_the_older_version_and_the_hero_can_be_edited_again()
    {
        _source.Access = AccessFor(Owner);
        var broken = Read(HeroId, Owner, AccessFor(Owner), sheet: 1);
        broken.Hero.LatestSnapshot = Sheet(1) with { Sheet = new CharacterSheet { Unreadable = true } };
        _source.Reads[HeroId] = Task.FromResult<HeroRead?>(broken);
        Answer(Now());
        var model = new HeroPageModel(_source, _panels, Owner, _log);
        await model.OpenAsync(HeroId, Ct);
        _source.Repair = Task.FromResult<SheetRepair?>(new SheetRepair(new DateTime(2026, 12, 20), 5));
        _source.Reads[HeroId] = Task.FromResult<HeroRead?>(Read(HeroId, Owner, AccessFor(Owner), sheet: 2));

        model.CanRepair.Should().BeTrue();
        await model.RepairAsync();
        var done = model.RepairDone;
        await model.SyncEditorAsync(true);

        _source.Repairs.Should().Equal(HeroId);
        done.Should().Contain("2026-12-20");
        model.SheetUnreadable.Should().BeFalse();
        model.Editing.Should().BeTrue();

        // A sheet that can be read is never replaced by a repair.
        await model.RepairAsync();
        _source.Repairs.Should().ContainSingle();
    }

    [Fact]
    public async Task Someone_who_may_not_edit_the_hero_is_not_offered_the_repair()
    {
        _source.Access = AccessFor(Player);
        var read = Read(HeroId, Owner, AccessFor(Player), sheet: 1);
        read.Hero.LatestSnapshot = Sheet(1) with { Sheet = new CharacterSheet { Unreadable = true } };
        _source.Reads[HeroId] = Task.FromResult<HeroRead?>(read);
        Answer(Now());
        var model = new HeroPageModel(_source, _panels, Player, _log);
        await model.OpenAsync(HeroId, Ct);

        await model.RepairAsync();

        model.CanRepair.Should().BeFalse();
        _source.Repairs.Should().BeEmpty();
    }

    [Fact]
    public async Task The_buttons_are_offered_to_who_the_database_lets_change_the_state()
    {
        var rows = new (long Reader, long HeroOwner, bool Archived, bool May)[]
        {
            (Owner, Player, false, true), // the campaign's Owner
            (CoDm, Player, false, true),
            (Player, Player, false, true), // the hero's owner
            (Viewer, Viewer, false, true), // the database allows the hero's owner whatever the role
            (Player, Owner, false, false),
            (Viewer, Owner, false, false),
            (Owner, Owner, true, false),
        };

        using var _ = new AssertionScope();
        foreach (var (reader, heroOwner, archived, may) in rows)
        {
            var model = await OpenedAsync(reader, heroOwner, archived);

            model.CanChangeNow.Should().Be(may, $"reader {reader}, hero of {heroOwner}, archived {archived}");
        }
    }

    [Fact]
    public async Task A_role_change_takes_the_buttons_away()
    {
        var model = await OpenedAsync(CoDm, Player);
        _source.Access = AccessFor(Viewer);

        await model.OnLiveAsync(new LiveChange(CampaignPart.Members, null));

        model.CanChangeNow.Should().BeFalse();
    }

    [Fact]
    public async Task A_press_takes_one_step_and_shows_what_the_state_is_then()
    {
        var model = await OpenedAsync();
        Answer(Now(hp: 12));

        await model.StepAsync(new HeroStep.SpendSlot(1));

        _source.Steps.Should().Equal((HeroId, new HeroStep.SpendSlot(1)));
        model.Now!.Now.CurrentHp.Should().Be(12);
        model.NowAction.Message.Should().BeNull();
    }

    [Fact]
    public async Task A_refused_amount_stays_in_the_field()
    {
        var model = await OpenedAsync();
        _source.Step = Task.FromResult(new HeroStepResult(null, StepRefusal.AlreadyFull));
        model.Amount = "8";

        await model.ChangeHpAsync(a => new HeroStep.Heal(a));

        model.Amount.Should().Be("8");
    }

    [Fact]
    public async Task Anything_but_a_whole_number_is_not_sent()
    {
        using var _ = new AssertionScope();
        foreach (var typed in new[] { "1.5", "-3" })
        {
            var model = await OpenedAsync();
            model.Amount = typed;

            await model.ChangeHpAsync(a => new HeroStep.GainTempHp(a));

            _source.Steps.Should().BeEmpty($"\"{typed}\" was typed");
            model.NowAction.Message.Should().Be("Enter a number from 1 to 9999.", $"\"{typed}\" was typed");
            model.Amount.Should().Be(typed, $"\"{typed}\" was typed");
        }
    }

    [Fact]
    public async Task A_number_typed_while_a_save_runs_is_not_lost()
    {
        var model = await OpenedAsync();
        var held = new TaskCompletionSource<HeroStepResult>();
        _source.Step = held.Task;
        model.Amount = "8";

        var press = model.ChangeHpAsync(a => new HeroStep.Damage(a));
        model.Amount = "3";
        held.SetResult(new HeroStepResult(null, StepRefusal.None));
        await press;

        model.Amount.Should().Be("3");
    }

    [Fact]
    public async Task A_step_that_ends_after_another_hero_was_opened_says_nothing_about_it()
    {
        var model = await OpenedAsync();
        var held = new TaskCompletionSource<HeroStepResult>();
        _source.Step = held.Task;
        var press = model.StepAsync(new HeroStep.SpendSlot(1));

        _source.Reads[OtherHeroId] = Task.FromResult<HeroRead?>(Read(OtherHeroId, Owner, AccessFor(Owner)));
        _source.Nows[OtherHeroId] = Task.FromResult<HeroNowRead?>(Now(hp: 5));
        await model.OpenAsync(OtherHeroId, Ct);
        var reads = _source.NowReads;
        held.SetResult(new HeroStepResult(null, StepRefusal.NothingLeft));
        await press;

        model.NowAction.Message.Should().BeNull();
        model.Now!.Now.CurrentHp.Should().Be(5);
        _source.NowReads.Should().Be(reads);
    }

    [Fact]
    public async Task A_read_that_ends_after_another_hero_was_opened_is_dropped()
    {
        var model = await OpenedAsync();
        var held = new TaskCompletionSource<HeroNowRead?>();
        _source.Nows[HeroId] = held.Task;
        var live = model.OnLiveAsync(Combat);

        _source.Reads[OtherHeroId] = Task.FromResult<HeroRead?>(Read(OtherHeroId, Owner, AccessFor(Owner)));
        _source.Nows[OtherHeroId] = Task.FromResult<HeroNowRead?>(Now(hp: 5));
        await model.OpenAsync(OtherHeroId, Ct);
        held.SetResult(Now(hp: 1));
        await live;

        model.Now!.Now.CurrentHp.Should().Be(5);
    }

    [Fact]
    public async Task An_older_read_never_replaces_a_newer_one()
    {
        var model = await OpenedAsync();
        var held = new TaskCompletionSource<HeroNowRead?>();
        _source.Nows[HeroId] = held.Task;
        var older = model.OnLiveAsync(Combat);
        Answer(Now(hp: 7));
        await model.OnLiveAsync(Combat);

        held.SetResult(Now(hp: 1));
        await older;

        model.Now!.Now.CurrentHp.Should().Be(7);
    }

    [Fact]
    public async Task A_change_of_this_hero_reads_the_state_again_and_keeps_the_typed_number()
    {
        var model = await OpenedAsync();
        model.Amount = "6";
        Answer(Now(hp: 3));

        await model.OnLiveAsync(Party);

        model.Now!.Now.CurrentHp.Should().Be(3);
        model.Amount.Should().Be("6");
    }

    [Fact]
    public async Task A_hero_in_a_fight_cannot_be_edited_levelled_or_changed_here_and_can_again_after_it()
    {
        var model = await OpenedAsync();
        model.Tabs.Should().Contain(HeroPageModel.LevelUpTab);

        Answer(Now(inFight: true));
        await model.OnLiveAsync(Combat);
        await model.SyncEditorAsync(true);

        model.Editing.Should().BeFalse();
        model.Tabs.Should().NotContain(HeroPageModel.LevelUpTab);
        model.CanChangeNow.Should().BeFalse();

        Answer(Now());
        await model.OnLiveAsync(Combat);
        await model.SyncEditorAsync(true);

        model.Editing.Should().BeTrue();
        model.CanChangeNow.Should().BeTrue();
    }

    [Fact]
    public async Task An_editor_open_when_the_fight_begins_keeps_its_text_and_says_why_it_was_not_saved()
    {
        var model = await OpenedAsync();
        await model.SyncEditorAsync(true);
        model.Editor.Sheet.Strength = 19;
        Answer(Now(inFight: true));
        await model.OnLiveAsync(Combat);
        _source.Save = Task.FromException(new HeroInFightException());

        await model.SaveAsync();

        model.SaveError.Should().Be(HeroInFightException.Text);
        model.Editing.Should().BeTrue();
        model.Editor.Sheet.Strength.Should().Be(19);
    }

    [Fact]
    public async Task A_fight_that_starts_or_ends_locks_and_unlocks_the_hit_points()
    {
        var model = await OpenedAsync();
        var reads = _source.Calls.Count;

        Answer(Now(inFight: true));
        await model.OnLiveAsync(Combat);
        model.Now!.InFight.Should().BeTrue();
        model.GameTableHref.Should().Be($"/campaigns/{CampaignId}/table");

        Answer(Now());
        await model.OnLiveAsync(Combat);
        model.Now!.InFight.Should().BeFalse();
        _source.Calls.Count.Should().Be(reads, "a fight changes nothing else on the page");
        _panels.LoadoutReloads.Should().Be(0);
    }

    [Fact]
    public async Task A_failed_press_is_logged_with_the_hero_only()
    {
        var model = await OpenedAsync();
        _source.Step = Task.FromException<HeroStepResult>(new InvalidOperationException("down"));

        await model.StepAsync(new HeroStep.RaiseExhaustion());

        model.NowAction.Message.Should().Be("That couldn't be saved. Try again.");
        _log.Entries.Should().ContainSingle().Which.Text.Should().Be($"Changing the state of hero {HeroId} failed");
    }

    [Fact]
    public async Task The_state_is_read_again_after_the_sheet_is_saved_and_after_a_level()
    {
        var model = await OpenedAsync();
        _source.HeroesNow[HeroId] = Task.FromResult<Hero?>(HeroOf(HeroId, Owner, CampaignId, sheet: 2));
        await model.SyncEditorAsync(true);

        Answer(Now(hp: 30));
        await model.SaveAsync();
        model.Now!.Now.CurrentHp.Should().Be(30);

        Answer(Now(hp: 40));
        await model.LevelTakenAsync(HeroId);
        model.Now!.Now.CurrentHp.Should().Be(40);
    }

    internal static HeroNowRead Now(int hp = 20, bool inFight = false, long? campaign = CampaignId) =>
        new(new HeroNow(hp, 44, 0, [], null, [], [], 0, new([], [])), inFight, campaign);
}