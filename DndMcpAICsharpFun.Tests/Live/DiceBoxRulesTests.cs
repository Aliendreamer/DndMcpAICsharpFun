using System.Text.Json;

using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.State;
using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Features.Cosmere.Play;
using DndMcpAICsharpFun.Features.Dice;

namespace DndMcpAICsharpFun.Tests.Live;

public sealed class DiceBoxRulesTests
{
    private static CampaignLogEntry Entry(
        long id, long userId, RollLogPayload? payload = null, string? label = "Stealth") =>
        new() { Id = id, UserId = userId, Kind = CampaignLogKind.Roll, Label = label, PayloadJson = JsonSerializer.Serialize(payload ?? Payload()) };

    private static RollLogPayload Payload(
        string? roller = "Mira", int total = 17, int? bonus = 5, bool unknown = false, bool rerolled = false,
        params RolledDieLog[] pool) =>
        new("d20+5", "d20+5 → [12]+5 = 17", total, [12], [12], "Normal", roller, "Stealth",
            pool.Length == 0 ? [new RolledDieLog(20, 12, true)] : pool, bonus, unknown, rerolled, 4);

    [Fact]
    public void Only_owner_codm_and_player_can_roll()
    {
        (CampaignRole? Role, bool Expected)[] rows =
        [
            (CampaignRole.Owner, true), (CampaignRole.CoDm, true), (CampaignRole.Player, true),
            (CampaignRole.Viewer, false), (null, false),
        ];

        using var _ = new AssertionScope();
        foreach (var (role, expected) in rows)
            DiceBoxRules.CanRoll(role).Should().Be(expected, $"role {role}");
    }

    [Fact]
    public void Only_the_dms_roll_as_dm()
    {
        (CampaignRole Role, bool Expected)[] rows =
        [
            (CampaignRole.Owner, true), (CampaignRole.CoDm, true),
            (CampaignRole.Player, false), (CampaignRole.Viewer, false),
        ];

        using var _ = new AssertionScope();
        foreach (var (role, expected) in rows)
            DiceBoxRules.IsDm(role).Should().Be(expected, $"role {role}");
    }

    [Fact]
    public void Allow_reroll_is_for_the_dms_on_the_rolls_the_actor_still_tracks_that_have_no_allowance()
    {
        var older = Entry(1, 10);
        var latest = Entry(2, 10);
        var other = Entry(3, 11);
        var dmRoll = Entry(4, 1, Payload(roller: RollService.DmName) with { HeroId = null });
        var forgotten = Entry(5, 12);
        var latestIds = (IReadOnlySet<long>)new HashSet<long> { 2, 3 };
        DiceBoxRules.CanAllow(CampaignRole.Owner, forgotten, latestIds, new HashSet<long>()).Should().BeFalse();

        DiceBoxRules.CanAllow(CampaignRole.Owner, latest, latestIds, new HashSet<long>()).Should().BeTrue();
        DiceBoxRules.CanAllow(CampaignRole.CoDm, other, latestIds, new HashSet<long>()).Should().BeTrue();
        DiceBoxRules.CanAllow(CampaignRole.Owner, older, latestIds, new HashSet<long>()).Should().BeFalse();
        DiceBoxRules.CanAllow(CampaignRole.Owner, dmRoll, latestIds, new HashSet<long>()).Should().BeFalse();
        DiceBoxRules.CanAllow(CampaignRole.Player, latest, latestIds, new HashSet<long>()).Should().BeFalse();
        DiceBoxRules.CanAllow(CampaignRole.Owner, latest, latestIds, new HashSet<long> { 2 }).Should().BeFalse();

        var entry = Entry(2, 10);
        DiceBoxRules.CanReroll(10, entry, new HashSet<long> { 2 }).Should().BeTrue();
        DiceBoxRules.CanReroll(11, entry, new HashSet<long> { 2 }).Should().BeFalse();
        DiceBoxRules.CanReroll(10, entry, new HashSet<long>()).Should().BeFalse();
    }

    [Fact]
    public void The_badge_shows_for_a_newer_roll_only_while_another_tab_is_open()
    {
        DiceBoxRules.ShowsBadge("Log", 5, 4).Should().BeTrue();
        DiceBoxRules.ShowsBadge("Fight", 5, null).Should().BeTrue();
        DiceBoxRules.ShowsBadge("Log", 5, 5).Should().BeFalse();
        DiceBoxRules.ShowsBadge("Log", null, null).Should().BeFalse();
        DiceBoxRules.ShowsBadge(CampaignTableModel.DiceTab, 5, 4).Should().BeFalse();
    }

    [Fact]
    public void The_summary_and_history_lines_say_what_was_rolled()
    {
        DiceBoxRules.Summary(Entry(1, 10)).Should().Be("d20 12 + 5 = 17");

        var pool = new[]
        {
            new RolledDieLog(20, 14, true), new RolledDieLog(20, 3, false),
            new RolledDieLog(6, 2, true), new RolledDieLog(6, 5, true),
        };
        // advantage is not allowed with two d20, but a stored payload may show a dropped die from an advantage roll
        var payload = Payload(total: 20, bonus: -1, pool: pool);
        DiceBoxRules.Summary(Entry(1, 10, payload)).Should().Be("2d20 14 (3 dropped) + 2d6 2, 5 - 1 = 20");

        var unknown = Entry(1, 10, Payload(total: 12, bonus: 0, unknown: true));
        DiceBoxRules.Summary(unknown).Should().Be("d20 12 = 12, bonus unknown");

        var rerolled = Entry(2, 10, Payload(rerolled: true));
        DiceBoxRules.HistoryLine(rerolled).Should().Be("Mira · Stealth · d20 12 + 5 = 17, rerolled");

        var dm = Entry(1, 1, Payload(roller: RollService.DmName, bonus: 0, total: 12) with { HeroId = null, Purpose = "Wandering monster" }, "Wandering monster");
        DiceBoxRules.HistoryLine(dm).Should().Be("DM · Wandering monster · d20 12 = 12");
        dm.Label = RollService.DmName; // a DM's roll without a text is labelled "DM" too: said once
        DiceBoxRules.HistoryLine(dm).Should().Be("DM · d20 12 = 12");

        var free = Entry(2, 10, Payload(roller: null, bonus: 0, total: 12) with { HeroId = null, Purpose = null }, RollService.FreeRollLabel);
        DiceBoxRules.HistoryLine(free).Should().Be("A player · Free roll · d20 12 = 12");

        var old = new RollLogPayload("2d6+1", "2d6+1 → [3,4]+1 = 8", 8, [3, 4], [3, 4], "Normal");
        var entry = Entry(1, 10, old, "Attack");
        DiceBoxRules.Summary(entry).Should().Be("2d6+1 → [3,4]+1 = 8");
        DiceBoxRules.HistoryLine(entry).Should().Be("A player · Attack · 2d6+1 → [3,4]+1 = 8");
        DiceBoxRules.DrawnDice(entry).Should().BeEmpty();

        // Typed into a pasted story: no dice and no breakdown, so the total is what there is.
        var typed = new RollLogPayload("", "", 17, [], [], "Normal", Roller: "Mira", FromStory: true);
        DiceBoxRules.HistoryLine(Entry(1, 10, typed, "Perception")).Should().Be("Mira · Perception · 17");
    }

    [Fact]
    public void A_broken_payload_renders_as_nothing_instead_of_throwing()
    {
        var entry = new CampaignLogEntry { Id = 1, UserId = 1, Kind = CampaignLogKind.Roll, PayloadJson = "{nope" };
        DiceBoxRules.Summary(entry).Should().BeEmpty();
        DiceBoxRules.DrawnDice(entry).Should().BeEmpty();
    }

    [Fact]
    public void The_box_draws_forty_dice_and_says_how_many_more()
    {
        var pool = Enumerable.Range(0, 100).Select(i => new RolledDieLog(100, i + 1, true)).ToArray();
        var entry = Entry(1, 10, Payload(total: 5050, bonus: 0, pool: pool));

        DiceBoxRules.DrawnDice(entry).Should().HaveCount(40);
        DiceBoxRules.DrawnDice(entry)[0].Should().Be(new DrawnDie(100, 1));
        DiceBoxRules.MoreText(entry).Should().Be("+60 more");
        DiceBoxRules.TotalOf(entry).Should().Be(5050);
    }

    [Fact]
    public void A_Cosmere_test_draws_both_dice_and_marks_the_faces_that_do_not_count()
    {
        static CampaignLogEntry Of(int? plot) => Entry(1, 10, Payload() with
        {
            Pool = null,
            Test = new TestRoll("Climbing", 4, 0, 0, 20, 1, new([5, 19], Edge.Advantage, 1),
                new([new(PlotKind.Complication, 3), new(PlotKind.Blank)], Edge.Advantage, plot)),
        });

        using var _ = new AssertionScope();
        DiceBoxRules.DrawnDice(Of(1)).Should().Equal(
            new DrawnDie(20, 5, Out: true), new DrawnDie(20, 19),
            new DrawnDie(6, 3, PlotKind.Complication, Out: true), new DrawnDie(6, 0, PlotKind.Blank));
        DiceBoxRules.DrawnDice(Of(null)).Count(d => d.Out).Should().Be(1, "nobody has chosen the plot die's face yet");
        DiceBoxRules.Signature(Of(1)).Should().NotBe(DiceBoxRules.Signature(Of(null)), "the dice are drawn again after a choice");
    }

    [Fact]
    public void The_conditions_lines_follow_the_picked_roll()
    {
        static IReadOnlyList<string> Lines(RollPurpose purpose, int hp, long? hero = 1, int d20 = 1)
        {
            var picker = new DicePicker { HeroId = hero, Purpose = purpose };
            picker.Add(20, d20);
            return DiceBoxRules.ConditionLines(
                DndVersion.Edition2014, [Condition.Poisoned, Condition.Frightened], hp, 20, picker);
        }

        var skill = new RollPurpose(RollPurposeKind.Skill, "Stealth");
        var dexterity = new RollPurpose(RollPurposeKind.Save, "Dexterity");

        using var scope = new AssertionScope();
        Lines(skill, 20).Should().Equal(
            "disadvantage: Poisoned", "Frightened: disadvantage while the source of the fear is in sight.");
        Lines(dexterity, 20).Should().BeEmpty();
        Lines(dexterity, 0).Should().Equal("fails: Unconscious");
        Lines(skill, 20, hero: null).Should().BeEmpty();
        Lines(skill, 20, d20: 2).Should().BeEmpty("only a roll with one d20 takes conditions");
    }

    [Fact]
    public void With_no_dice_picked_the_picker_says_nothing_about_the_roll()
    {
        var picker = new DicePicker { HeroId = 1, Purpose = new RollPurpose(RollPurposeKind.Skill, "Stealth") };
        var heavy = new CarriedLoad(110, 150, [], LoadBand.HeavilyEncumbered, Variant: true);
        picker.Add(20, 1);
        picker.Clear(); // the purpose stays picked; the dice are what make a roll

        using var scope = new AssertionScope();
        DiceBoxRules.ConditionLines(DndVersion.Edition2014, [Condition.Poisoned], 20, 20, picker).Should().BeEmpty();
        DiceBoxRules.ExhaustionLine(DndVersion.Edition2014, 1, picker).Should().BeNull();
        DiceBoxRules.HeavyLine(heavy, Ability.Dexterity, picker).Should().BeNull();
    }

    [Fact]
    public void A_roll_without_dice_to_draw_has_no_empty_tray()
    {
        var typed = Entry(1, 10, new RollLogPayload("", "", 17, [], [], "Normal", Roller: "Mira", FromStory: true));

        using var scope = new AssertionScope();
        DiceBoxRules.ShowsTray(typed).Should().BeFalse();
        DiceBoxRules.ShowsTray(Entry(2, 10)).Should().BeTrue();
        DiceBoxRules.ShowsTray(null).Should().BeTrue("the box before the first roll stays as it was");
    }

    [Fact]
    public void Only_a_roll_newer_than_the_one_shown_is_animated()
    {
        var shown = DiceBoxRules.Signature(Entry(1, 10));
        DiceBoxRules.ShouldAnimate(null, shown).Should().BeFalse("a page opened later shows the newest roll without motion");
        DiceBoxRules.ShouldAnimate(shown, shown).Should().BeFalse();
        DiceBoxRules.ShouldAnimate(shown, DiceBoxRules.Signature(Entry(2, 10))).Should().BeTrue();
        DiceBoxRules.ShouldAnimate(shown, null).Should().BeFalse();

        var before = Entry(1, 10);
        var after = Entry(1, 10, Payload(total: 20, pool: [new RolledDieLog(20, 15, true)]) with { Rerolled = true });
        DiceBoxRules.Signature(after).Should().NotBe(DiceBoxRules.Signature(before));
        DiceBoxRules.ShouldAnimate(DiceBoxRules.Signature(before), DiceBoxRules.Signature(after)).Should().BeTrue();
    }

    [Fact]
    public void The_picker_counts_stay_between_zero_and_a_hundred_dice_in_all()
    {
        var picker = new DicePicker();
        picker.Add(6, -1);
        picker.Count(6).Should().Be(0);
        for (var i = 0; i < 150; i++) picker.Add(6, 1);
        picker.Count(6).Should().Be(100);
        picker.Add(8, 1);
        picker.Count(8).Should().Be(0, "at most 100 dice in one roll");
        picker.TotalDice.Should().Be(100);
        picker.Add(7, 1); // not a die size
        picker.TotalDice.Should().Be(100);
    }

    [Fact]
    public void Advantage_needs_exactly_one_d20_and_drops_away_without_it()
    {
        var picker = new DicePicker();
        picker.CanUseMode.Should().BeFalse();
        picker.Add(20, 1);
        picker.CanUseMode.Should().BeTrue();
        picker.SetMode(RollMode.Advantage);
        picker.Mode.Should().Be(RollMode.Advantage);
        picker.Add(6, 3);
        picker.Mode.Should().Be(RollMode.Advantage, "other dice may join one d20");
        picker.Add(20, 1);
        picker.CanUseMode.Should().BeFalse();
        picker.Mode.Should().Be(RollMode.Normal);
        picker.SetMode(RollMode.Disadvantage);
        picker.Mode.Should().Be(RollMode.Normal);
    }

    [Fact]
    public void Roll_needs_a_die_and_is_blocked_while_busy()
    {
        var picker = new DicePicker();
        picker.CanSubmit(busy: false).Should().BeFalse();
        picker.Add(8, 1);
        picker.CanSubmit(busy: false).Should().BeTrue();
        picker.CanSubmit(busy: true).Should().BeFalse();
    }

    [Fact]
    public void The_request_carries_counts_mode_hero_and_purpose_but_no_faces()
    {
        var picker = new DicePicker();
        picker.Add(20, 1);
        picker.Add(6, 2);
        picker.SetMode(RollMode.Advantage);
        picker.HeroId = 4;
        picker.Purpose = new RollPurpose(RollPurposeKind.Skill, "Stealth");

        var request = picker.ToRequest(isDm: false);
        request.Counts.Should().BeEquivalentTo(new Dictionary<int, int> { [20] = 1, [6] = 2 });
        request.Mode.Should().Be(RollMode.Advantage);
        request.HeroId.Should().Be(4);
        request.Purpose.Should().Be(new RollPurpose(RollPurposeKind.Skill, "Stealth"));
    }

    [Fact]
    public void The_dm_rolls_with_free_text_and_no_hero()
    {
        var picker = new DicePicker { HeroId = 4, Purpose = new RollPurpose(RollPurposeKind.Skill, "Stealth"), DmText = "  Ambush  " };
        picker.Add(20, 1);

        var request = picker.ToRequest(isDm: true);
        request.HeroId.Should().BeNull();
        request.Purpose.Should().Be(new RollPurpose(RollPurposeKind.Dm, "Ambush"));
    }

    [Fact]
    public void The_dm_text_is_cut_at_a_hundred_characters()
    {
        var picker = new DicePicker();
        picker.DmText = new string('x', 150);
        picker.DmText.Should().HaveLength(RollService.MaxPurposeLength);
    }

    [Fact]
    public void Without_a_hero_only_a_free_roll_is_possible()
    {
        var picker = new DicePicker { Purpose = new RollPurpose(RollPurposeKind.Skill, "Stealth") };
        picker.Add(20, 1);
        picker.ToRequest(isDm: false).Purpose.Kind.Should().Be(RollPurposeKind.Free);
    }

    [Fact]
    public void Choosing_another_hero_resets_the_purpose_to_a_free_roll()
    {
        var picker = new DicePicker { HeroId = 4, Purpose = new RollPurpose(RollPurposeKind.Skill, "Stealth") };
        picker.ChooseHero(5);
        picker.HeroId.Should().Be(5);
        picker.Purpose.Kind.Should().Be(RollPurposeKind.Free);
        picker.ChooseHero(5);
        picker.Purpose.Kind.Should().Be(RollPurposeKind.Free);
    }

    [Fact]
    public void A_hero_that_left_the_campaign_is_dropped_from_the_picker()
    {
        var picker = new DicePicker { HeroId = 4, Purpose = new RollPurpose(RollPurposeKind.Skill, "Stealth") };
        picker.KeepOnlyHeroes([5, 6]);
        picker.HeroId.Should().Be(5);
        picker.Purpose.Kind.Should().Be(RollPurposeKind.Free);

        picker.KeepOnlyHeroes([]);
        picker.HeroId.Should().BeNull();
    }

    [Fact]
    public void Live_reload_keeps_the_picker()
    {
        var state = new DiceBoxState();
        state.Picker.Add(20, 1);
        state.Picker.Add(6, 2);
        state.Picker.SetMode(RollMode.Disadvantage);
        state.Picker.HeroId = 4;
        state.Picker.Purpose = new RollPurpose(RollPurposeKind.Skill, "Stealth");
        state.Picker.DmText = "typing";
        var picker = state.Picker;

        var first = Entry(1, 10);
        state.ApplyReload(new TableRolls([first], new HashSet<long> { 1 }, new HashSet<long> { 1 }));
        var second = Entry(2, 11);
        state.ApplyReload(new TableRolls([second, first], new HashSet<long>(), new HashSet<long>()));

        state.Picker.Should().BeSameAs(picker);
        state.Picker.Count(20).Should().Be(1);
        state.Picker.Count(6).Should().Be(2);
        state.Picker.Mode.Should().Be(RollMode.Disadvantage);
        state.Picker.HeroId.Should().Be(4);
        state.Picker.Purpose.Should().Be(new RollPurpose(RollPurposeKind.Skill, "Stealth"));
        state.Picker.DmText.Should().Be("typing");
        state.History.Should().HaveCount(2);
        state.Newest!.Id.Should().Be(2);
        state.Allowed.Should().BeEmpty();
    }

    [Fact]
    public void The_first_load_shows_without_animation_and_a_later_roll_animates()
    {
        var state = new DiceBoxState();
        state.ApplyReload(new TableRolls([Entry(1, 10)], new HashSet<long>(), new HashSet<long>())).Should().BeFalse();
        state.ApplyReload(new TableRolls([Entry(1, 10)], new HashSet<long>(), new HashSet<long>())).Should().BeFalse();
        state.ApplyReload(new TableRolls([Entry(2, 11), Entry(1, 10)], new HashSet<long>(), new HashSet<long>())).Should().BeTrue();
    }

    [Fact]
    public void A_roll_stored_before_exhaustion_reads_as_before()
    {
        const string old = """
            {"Expression":"d20+5","Breakdown":"d20+5 → [12]+5 = 17","Total":17,"Dice":[12],"Kept":[12],"Mode":"Normal",
             "Roller":"Mira","Purpose":"Stealth","Pool":[{"Size":20,"Face":12,"Kept":true}],"Bonus":5,"BonusUnknown":false,
             "Rerolled":false,"HeroId":4}
            """;
        var entry = new CampaignLogEntry { Id = 1, UserId = 10, Kind = CampaignLogKind.Roll, Label = "Stealth", PayloadJson = old };

        DiceBoxRules.PayloadOf(entry)!.Exhaustion.Should().BeNull();
        DiceBoxRules.HistoryLine(entry).Should().Be("Mira · Stealth · d20 12 + 5 = 17");
        CampaignLogTexts.Read(entry)!.Line.Should().Be("Stealth · d20+5 → [12]+5 = 17");
    }

    [Fact]
    public void Condition_names_in_the_log_are_written_as_names_and_unknown_ones_are_skipped()
    {
        var written = JsonSerializer.Serialize(Payload() with { DisadvantageFrom = [Condition.Poisoned] });
        var odd = """{"Total":3,"Mode":"Normal","FailsFrom":["Paralyzed","Dazed",7,"1"],"AdvantageFrom":"Invisible","DisadvantageFrom":null}""";

        var read = DiceBoxRules.PayloadOf(new CampaignLogEntry { PayloadJson = odd })!;

        written.Should().Contain("\"DisadvantageFrom\":[\"Poisoned\"]");
        read.FailsFrom.Should().Equal(Condition.Paralyzed);
        read.AdvantageFrom.Should().BeEmpty();
        read.DisadvantageFrom.Should().BeNull();
        read.Total.Should().Be(3);
    }

    [Fact]
    public void A_failed_save_has_no_total_and_no_dice_to_draw()
    {
        var failed = Entry(2, 10, Payload() with { Pool = [], Total = 0, Breakdown = "fails: Stunned", FailsFrom = [Condition.Stunned] });
        var state = new DiceBoxState();
        state.ApplyReload(new TableRolls([Entry(1, 10)], new HashSet<long>(), new HashSet<long>()));

        var played = state.ApplyReload(new TableRolls([failed, Entry(1, 10)], new HashSet<long>(), new HashSet<long>()));

        played.Should().BeTrue();
        DiceBoxRules.DrawnDice(failed).Should().BeEmpty();
        DiceBoxRules.TotalShown(failed).Should().BeNull();
        DiceBoxRules.TotalShown(Entry(1, 10)).Should().Be(17);
    }

    [Fact]
    public void No_access_clears_the_box()
    {
        var state = new DiceBoxState();
        state.ApplyReload(new TableRolls([Entry(1, 10)], new HashSet<long>(), new HashSet<long>()));
        state.ApplyReload(null).Should().BeFalse();
        state.Newest.Should().BeNull();
        state.History.Should().BeEmpty();
    }
}