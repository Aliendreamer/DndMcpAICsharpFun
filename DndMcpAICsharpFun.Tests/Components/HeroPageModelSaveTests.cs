using AwesomeAssertions;

using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.CharacterAdvice;
using DndMcpAICsharpFun.Features.Equipment;
using DndMcpAICsharpFun.Features.LevelUp;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Features.Resolution;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;

using Microsoft.Extensions.Logging;

using static DndMcpAICsharpFun.Tests.Components.HeroPageData;

namespace DndMcpAICsharpFun.Tests.Components;

/// <summary>The hero page's editor and saving, over a fake source and fake panels.</summary>
public sealed class HeroPageModelSaveTests
{
    private static CancellationToken Ct => Xunit.TestContext.Current.CancellationToken;

    private static readonly HeroPageStep Stay = new HeroPageStep.Stay();

    private readonly FakeHeroPageSource _source = new();
    private readonly FakeHeroPagePanels _panels = new();
    private readonly ListLogger _log = new();

    // The page on the owner's hero, whose saved sheet (id 1) is this one.
    private async Task<HeroPageModel> OpenedAsync(CharacterSheet? sheet = null)
    {
        _source.Access = AccessFor(Owner);
        var read = Read(HeroId, Owner, AccessFor(Owner), sheet: 1);
        if (sheet is not null)
            read = read with { Hero = read.Hero with { LatestSnapshot = read.Hero.LatestSnapshot! with { Sheet = sheet } } };
        _source.Reads[HeroId] = Task.FromResult<HeroRead?>(read);
        _source.HeroesNow[HeroId] = Task.FromResult<Hero?>(HeroOf(HeroId, Owner, CampaignId, sheet: 2));
        var model = new HeroPageModel(_source, _panels, Owner, _log);
        await model.OpenAsync(HeroId, Ct);
        _source.Calls.Clear();
        return model;
    }

    private async Task<HeroPageModel> EditingAsync(CharacterSheet? sheet = null)
    {
        var model = await OpenedAsync(sheet);
        await model.SyncEditorAsync(true);
        model.Editor.ShowPrompt();
        return model;
    }

    private Task OpenOtherHeroAsync(HeroPageModel model)
    {
        _source.Reads[OtherHeroId] = Task.FromResult<HeroRead?>(Read(OtherHeroId, Owner, AccessFor(Owner)));
        return model.OpenAsync(OtherHeroId, Ct);
    }

    private static CharacterSheet Sheet(Action<CharacterSheet> set)
    {
        var sheet = new CharacterSheet();
        set(sheet);
        return sheet;
    }

    // A hero with a level history: one Rogue level.
    private static CharacterSheet Managed(HeroOrigin? origin = null) => Sheet(s =>
    {
        s.SetSingleClass("Rogue", "", 1);
        s.LevelHistory.Add(new LevelStep());
        s.Origin = origin;
    });

    [Fact]
    public async Task The_editor_works_on_a_copy_of_the_saved_sheet()
    {
        var model = await OpenedAsync(Sheet(s => s.CurrentHitPoints = 9));

        await model.SyncEditorAsync(true);
        model.Editor.Sheet.CurrentHitPoints = 3;

        model.Editing.Should().BeTrue();
        model.EditBase.Should().Be(1);
        model.Hero!.LatestSnapshot!.Sheet.CurrentHitPoints.Should().Be(9);
    }

    [Fact]
    public async Task A_reader_who_may_not_edit_gets_no_editor()
    {
        _source.Reads[HeroId] = Task.FromResult<HeroRead?>(Read(HeroId, Owner, AccessFor(Viewer)));
        var model = new HeroPageModel(_source, _panels, Viewer, _log);
        await model.OpenAsync(HeroId, Ct);

        await model.SyncEditorAsync(true);

        model.Editing.Should().BeFalse();
    }

    [Fact]
    public async Task A_save_recomputes_saves_reads_again_and_leads_to_the_heros_own_page()
    {
        var model = await EditingAsync(Managed(new HeroOrigin()));
        model.Editor.SessionNumber = 3;
        model.Editor.SessionLabel = "  After session 3 ";
        _source.History = [new HeroSnapshotMeta(2, HeroId, 3, "After session 3", 1, DateTime.UnixEpoch)];
        _source.Calls.Clear();
        _source.Save = Task.CompletedTask;

        var step = await model.SaveAsync();

        step.Should().Be(new HeroPageStep.OwnPage());
        _source.Calls.Should().Equal("recompute", "save", "reread", "snapshots");
        _source.Saves.Should().ContainSingle().Which.Should().Match<(long HeroId, int Session, string Label, CharacterSheet)>(
            s => s.HeroId == HeroId && s.Session == 3 && s.Label == "After session 3");
        model.Editing.Should().BeFalse();
        model.Editor.PromptOpen.Should().BeFalse();
        model.Editor.SessionLabel.Should().BeEmpty();
        model.Editor.SessionNumber.Should().Be(3);
        model.EditBase.Should().Be(2);
        model.Hero!.LatestSnapshot!.Id.Should().Be(2);
        model.Snapshots.Should().ContainSingle();
    }

    [Fact]
    public async Task A_language_that_is_not_in_the_book_is_refused_and_nothing_is_saved()
    {
        var model = await EditingAsync(Sheet(s => s.Languages = ["Old Thing"]));
        model.Editor.Sheet.Languages.Add("Gibberish");

        var step = await model.SaveAsync();

        step.Should().Be(Stay);
        model.SaveError.Should().Be("Gibberish is not a book language; pick languages from the list.");
        _source.Saves.Should().BeEmpty();
        model.Editing.Should().BeTrue();
        model.Saving.Should().BeFalse();
    }

    [Fact]
    public async Task A_save_refused_for_items_that_changed_hands_keeps_the_edit_open()
    {
        var model = await EditingAsync(Sheet(s => s.Equipment = ["Rope"]));
        model.Editor.Sheet.Equipment.Add(new EquipmentLine("Bow"));
        _source.Save = Task.FromException(new HeroItemsChangedException());

        var step = await model.SaveAsync();

        step.Should().Be(Stay);
        _source.EditedFrom.Should().Equal(1L);
        model.SaveError.Should().Be(HeroItemsChangedException.Text);
        model.Editing.Should().BeTrue();
        model.Editor.Sheet.EquipmentNames.Should().Equal("Rope", "Bow");
    }

    [Fact]
    public async Task A_managed_heros_classes_stay_and_its_magic_bonus_comes_from_its_items()
    {
        var model = await EditingAsync(Recorded(armorClass: 10, speed: 30, movement: 0));
        model.Editor.Sheet.Classes[0].Level = 12;
        model.Editor.Sheet.WornArmor.MagicBonus = 4;
        var recomputed = Sheet(s => s.MaxHitPoints = 77);
        CharacterSheet? given = null;
        _source.Recompute = sheet =>
        {
            given = sheet;
            return recomputed;
        };

        await model.SaveAsync();

        given!.Classes[0].Level.Should().Be(1, "the level history decides the classes");
        given.WornArmor.MagicBonus.Should().Be(0);
        given.ArmorClass.Should().Be(10, "the typed magic bonus is not the worn armour of this hero");
        _source.Saves.Should().ContainSingle().Which.Sheet.Should().BeSameAs(recomputed);
    }

    // A practice hero whose numbers the engine recorded: Dexterity 10, no armour.
    private static CharacterSheet Recorded(int armorClass, int speed, int movement)
    {
        var sheet = Managed(new HeroOrigin());
        (sheet.Dexterity, sheet.ArmorClass, sheet.Speed) = (10, armorClass, speed);
        sheet.Derived = new() { ArmorClass = armorClass, Speed = speed, Initiative = 0, UnarmoredMovement = movement };
        return sheet;
    }

    [Fact]
    public async Task A_change_of_armour_moves_the_numbers_and_keeps_only_what_was_typed_as_the_difference()
    {
        var model = await EditingAsync(Recorded(armorClass: 10, speed: 40, movement: 10));
        var sheet = model.Editor.Sheet;

        sheet.ArmorClass = 11; // typed, then the armour is changed in the same edit
        sheet.WornArmor.ArmorName = "Chain Mail";
        model.Editor.FollowArmor();

        (sheet.ArmorClass, sheet.Speed).Should().Be((17, 30));
        (sheet.ArmorClass - sheet.Derived!.ArmorClass, sheet.Speed - sheet.Derived.Speed)
            .Should().Be((1, 0), "the difference the replay keeps is the typed one only");

        sheet.WornArmor.ArmorName = ""; // and a save without the page having followed the change
        await model.SaveAsync();

        var saved = _source.Saves.Should().ContainSingle().Which.Sheet;
        (saved.ArmorClass, saved.Speed, saved.Derived!.ArmorClass, saved.Derived.Speed).Should().Be((11, 40, 10, 40));
    }

    [Fact]
    public async Task A_hero_saved_before_the_numbers_were_recorded_opens_with_the_ones_worked_out_now()
    {
        var old = Managed(new HeroOrigin());
        old.Speed = 30;
        old.Derived = new();
        _source.Recompute = s => Sheet(w =>
        {
            (w.ArmorClass, w.Speed, w.Initiative) = (13, 40, 5);
            w.Derived = new() { ArmorClass = 13, Speed = 40, Initiative = 5 };
        });

        var sheet = (await EditingAsync(old)).Editor.Sheet;

        (sheet.ArmorClass, sheet.Speed, sheet.Initiative).Should().Be((13, 40, 5));
        (sheet.Derived!.ArmorClass, sheet.Derived.Speed, sheet.Derived.Initiative).Should().Be((13, 40, 5), "nothing typed yet");
    }

    [Fact]
    public async Task A_hero_the_engine_does_not_manage_is_saved_as_typed()
    {
        var model = await EditingAsync();
        model.Editor.Sheet.WornArmor.MagicBonus = 4;

        await model.SaveAsync();

        _source.Calls.Should().NotContain("recompute");
        _source.Saves.Should().ContainSingle().Which.Sheet.WornArmor.MagicBonus.Should().Be(4);
    }

    [Fact]
    public async Task A_failed_save_keeps_the_edits_and_the_prompt_and_says_so()
    {
        var model = await EditingAsync();
        model.Editor.Sheet.CurrentHitPoints = 5;
        model.Editor.SessionLabel = "Camp";
        var failure = new InvalidOperationException("down");
        _source.Save = Task.FromException(failure);

        var step = await model.SaveAsync();

        step.Should().Be(Stay);
        model.SaveError.Should().Be(SafeLive.SaveFailedText);
        model.Editing.Should().BeTrue();
        model.Editor.PromptOpen.Should().BeTrue();
        model.Editor.Sheet.CurrentHitPoints.Should().Be(5);
        model.Editor.SessionLabel.Should().Be("Camp");
        model.Saving.Should().BeFalse();
        _log.Entries.Should().ContainSingle(e => e.Level == LogLevel.Warning && e.Error == failure)
            .Which.Text.Should().Contain($"hero {HeroId}");

        await model.SyncEditorAsync(false);
        model.SaveError.Should().BeEmpty("the error goes with the editor");
    }

    [Fact]
    public async Task A_class_that_is_not_on_file_says_so_itself_and_is_not_logged()
    {
        var model = await EditingAsync();
        _source.Save = Task.FromException(new ClassNotOnFileException("Rogue"));

        await model.SaveAsync();

        model.SaveError.Should().Be(new ClassNotOnFileException("Rogue").Message);
        _log.Entries.Should().BeEmpty();
    }

    [Fact]
    public async Task A_hero_that_left_its_campaign_saves_to_its_practice_page()
    {
        var model = await EditingAsync();
        _source.Access = null;
        _source.Reads[HeroId] = Task.FromResult<HeroRead?>(Practice(HeroId, Owner) with { Edition = DndVersion.Edition2014 });
        _source.HeroesNow[HeroId] = Task.FromResult<Hero?>(HeroOf(HeroId, Owner, null, sheet: 2));
        await model.OnLiveAsync(new LiveChange(CampaignPart.Members, null));

        var step = await model.SaveAsync();

        step.Should().Be(new HeroPageStep.GoTo($"/heroes/{HeroId}", Replace: true));
        model.LeftCampaign.Should().BeFalse();
    }

    [Fact]
    public async Task A_save_that_ends_after_another_hero_was_opened_changes_nothing_there()
    {
        var model = await EditingAsync();
        var held = new TaskCompletionSource();
        _source.Save = held.Task;
        var save = model.SaveAsync();

        await OpenOtherHeroAsync(model);
        model.Saving.Should().BeFalse("the other hero is not locked");
        await model.SyncEditorAsync(true);
        model.Editor.ShowPrompt();
        model.Editor.SessionLabel = "Mine";
        _source.Calls.Clear();
        held.SetResult();

        (await save).Should().Be(Stay);
        model.Hero!.Id.Should().Be(OtherHeroId);
        model.Editing.Should().BeTrue();
        model.Editor.PromptOpen.Should().BeTrue();
        model.Editor.SessionLabel.Should().Be("Mine");
        model.SaveError.Should().BeEmpty();
        _source.Saves.Should().ContainSingle().Which.HeroId.Should().Be(HeroId);
        _source.Calls.Should().BeEmpty();
    }

    [Fact]
    public async Task A_save_whose_recompute_ends_on_another_hero_still_saves_the_hero_it_was_pressed_on()
    {
        var model = await EditingAsync(Managed(new HeroOrigin()));
        var held = new TaskCompletionSource<HeroRead?>();
        _source.Recompute = sheet =>
        {
            _source.Reads[OtherHeroId] = held.Task;
            _ = model.OpenAsync(OtherHeroId, Ct);
            return sheet;
        };

        var step = await model.SaveAsync();

        step.Should().Be(Stay);
        _source.Saves.Should().ContainSingle().Which.HeroId.Should().Be(HeroId);
    }

    [Fact]
    public async Task An_editor_still_opening_when_another_hero_is_opened_does_not_open()
    {
        var model = await OpenedAsync();
        var rules = new TaskCompletionSource<Func<string, MulticlassRules.MulticlassInfo?>>();
        var catalog = new TaskCompletionSource<IReadOnlyList<CatalogItem>>();
        _source.ClassRules = rules.Task;
        var opening = model.SyncEditorAsync(true);
        model.Editor.Opening.Should().BeTrue();

        await OpenOtherHeroAsync(model);
        model.Editor.Opening.Should().BeFalse();
        rules.SetResult(_ => null);
        catalog.SetResult([]);
        await opening;

        model.Editing.Should().BeFalse();
        model.EditBase.Should().BeNull();
    }

    [Theory]
    [InlineData("class rules")]
    [InlineData("breakdown")]
    public async Task The_editor_opens_and_logs_the_hero_when_a_side_read_fails(string side)
    {
        var sheet = Managed();
        sheet.SpellSlots[0] = 2;
        var model = await OpenedAsync(sheet);
        var failure = new InvalidOperationException("down");
        switch (side)
        {
            case "class rules":
                _source.ClassRules = Task.FromException<Func<string, MulticlassRules.MulticlassInfo?>>(failure);
                break;
            default:
                _source.Replay = Task.FromException<ReplayResult>(failure);
                break;
        }

        await model.SyncEditorAsync(true);

        model.Editing.Should().BeTrue();
        _log.Entries.Should().ContainSingle(e => e.Level == LogLevel.Warning && e.Error == failure)
            .Which.Text.Should().Contain($"hero {HeroId}");
    }

    [Fact]
    public async Task Load_the_new_version_stays_locked_until_the_editor_is_built_again()
    {
        var model = await EditingAsync();
        _source.Reads[HeroId] = Task.FromResult<HeroRead?>(Read(HeroId, Owner, AccessFor(Owner), sheet: 2));
        await model.OnLiveAsync(new LiveChange(CampaignPart.Party, HeroId));
        var catalog = new TaskCompletionSource<IReadOnlyList<CatalogItem>>();
        _source.Catalog = catalog.Task;
        model.Editor.SessionLabel = "Camp";

        var load = model.LoadNewVersionAsync();

        model.LoadingNew.Should().BeTrue();
        model.EditBase.Should().Be(1);
        catalog.SetResult([]);
        await load;
        model.LoadingNew.Should().BeFalse();
        model.EditBase.Should().Be(2);
        model.Editor.SessionLabel.Should().Be("Camp");
    }

    [Fact]
    public async Task A_failure_while_the_editor_is_built_again_keeps_the_edits_and_the_notice()
    {
        var model = await EditingAsync();
        model.Editor.Sheet.CurrentHitPoints = 5;
        _source.Reads[HeroId] = Task.FromResult<HeroRead?>(Read(HeroId, Owner, AccessFor(Owner), sheet: 2));
        await model.OnLiveAsync(new LiveChange(CampaignPart.Party, HeroId));
        _source.Catalog = Task.FromResult<IReadOnlyList<CatalogItem>>(null!); // the pick lists cannot be made from it

        await model.LoadNewVersionAsync();

        model.LiveError.Should().Be(SafeLive.LoadNewFailedText);
        model.NoticeVisible.Should().BeTrue();
        model.Editor.Sheet.CurrentHitPoints.Should().Be(5);
        model.EditBase.Should().Be(1);
        model.LoadingNew.Should().BeFalse();
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task An_attune_answer_is_taken_only_by_the_hero_it_was_asked_for(bool anotherHero)
    {
        var model = await EditingAsync();
        var held = new TaskCompletionSource<string?>();
        _source.AttuneError = held.Task;
        var toggle = model.ToggleAttuneAsync("Ring");

        if (anotherHero) await OpenOtherHeroAsync(model);
        held.SetResult("No more.");
        await toggle;

        model.Editor.AttuneError.Should().Be(anotherHero ? "" : "No more.");
    }
}
