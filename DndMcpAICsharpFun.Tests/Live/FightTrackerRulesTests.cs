using AwesomeAssertions;

using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Features.Combat.Live;

namespace DndMcpAICsharpFun.Tests.Live;

public sealed class FightTrackerRulesTests
{
    // ----- I7: only a write, the end review or a new fight's name holds a reload back ----------------------------------

    [Fact]
    public void An_open_panel_or_add_form_no_longer_holds_the_tracker_back()
    {
        FightTrackerRules.LiveBlocked(busy: false, ending: false, noFight: false, newNameLength: 0).Should().BeFalse();
    }

    [Theory]
    [InlineData(true, false, false, 0)]
    [InlineData(false, true, false, 0)]
    [InlineData(false, false, true, 3)]
    public void A_write_the_end_review_or_a_typed_fight_name_holds_it_back(bool busy, bool ending, bool noFight, int nameLength) =>
        FightTrackerRules.LiveBlocked(busy, ending, noFight, nameLength).Should().BeTrue();

    [Fact]
    public void A_half_typed_number_holds_it_back()
    {
        // A reload that moves the row takes the focus, and the browser then saves the unfinished number.
        FightTrackerRules.LiveBlocked(false, false, noFight: false, newNameLength: 0, typingNumber: true).Should().BeTrue();
    }

    [Fact]
    public void A_name_left_in_the_box_while_a_fight_runs_does_not_hold_it_back()
    {
        FightTrackerRules.LiveBlocked(false, false, noFight: false, newNameLength: 5).Should().BeFalse();
        FightTrackerRules.LiveBlocked(false, false, noFight: true, newNameLength: 0).Should().BeFalse();
    }

    // ----- C1: players see the fight's name, so a hidden encounter's theme must never become it ------------------------

    [Fact]
    public void A_hidden_encounter_starts_a_fight_with_the_plain_name()
    {
        FightNames.ForEncounter("doppelganger", hidden: true).Should().Be(FightTrackerRules.DefaultFightName);
    }

    [Fact]
    public void An_encounter_that_is_shown_keeps_its_theme_as_the_name()
    {
        FightNames.ForEncounter("  undead  ", hidden: false).Should().Be("undead");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Without_a_theme_the_name_is_the_plain_one(string? theme)
    {
        FightNames.ForEncounter(theme, hidden: false).Should().Be(FightTrackerRules.DefaultFightName);
    }

    [Fact]
    public void The_hint_tells_the_dm_that_players_see_the_name_and_the_placeholder_gives_nothing_away()
    {
        FightTrackerRules.NameHintText.Should().Contain("Players see");
        FightTrackerRules.NamePlaceholder.Should().NotContain("Goblin").And.NotContain("Ambush");
    }

    // ----- I2: a change that timed out may still have landed ------------------------------------------------------------

    [Fact]
    public void A_timeout_says_there_is_no_answer_yet_and_other_failures_keep_their_text()
    {
        FightTrackerRules.WriteFailureText(new TimeoutException()).Should()
            .Be("No answer yet. Check the fight before trying again.");
        FightTrackerRules.WriteFailureText(new InvalidOperationException()).Should().Be(FightTrackerRules.WriteFailedText);
    }

    [Fact]
    public void A_no_answer_message_goes_away_when_the_review_closed_because_the_fight_is_gone()
    {
        FightTrackerRules.ErrorAfterReviewClosed(FightTrackerRules.NoAnswerText).Should().BeNull();
        FightTrackerRules.ErrorAfterReviewClosed(FightTrackerRules.AlreadyRunningText).Should().Be(FightTrackerRules.AlreadyRunningText);
    }

    [Fact]
    public void A_read_that_finished_while_the_end_review_opened_is_not_applied()
    {
        // The gate is looked at again after the read: the review is open now.
        FightTrackerRules.LiveBlocked(busy: false, ending: true, noFight: false, newNameLength: 0).Should().BeTrue();
    }

    // ----- I7: a player who joined after the review opened ---------------------------------------------------------------

    [Fact]
    public void A_fighter_who_joined_after_the_review_opened_shows_the_current_hp_instead_of_throwing()
    {
        var review = new FightEndReview();
        var early = new Combatant { Id = 1, Name = "Aria", IsPlayer = true, HeroId = 9, CurrentHp = 12 };
        var late = new Combatant { Id = 2, Name = "Borin", IsPlayer = true, HeroId = 10, CurrentHp = 30 };
        review.Begin([early]);
        review.Set(1, 8);

        review.HpFor(early).Should().Be(8);
        review.HpFor(late).Should().Be(30);
        review.Approved.Should().ContainKey(1).And.NotContainKey(2);
        // what is saved at the end covers every player the review shows
        review.ApprovedFor([early, late]).Should().Equal(new Dictionary<long, int> { [1] = 8, [2] = 30 });
    }

    [Fact]
    public void Beginning_the_review_starts_from_the_players_with_a_hero()
    {
        var review = new FightEndReview();
        review.Begin([
            new Combatant { Id = 1, IsPlayer = true, HeroId = 9, CurrentHp = 5 },
            new Combatant { Id = 2, IsPlayer = true, HeroId = null, CurrentHp = 6 },
            new Combatant { Id = 3, IsPlayer = false, CurrentHp = 7 },
        ]);

        review.Approved.Should().Equal(new Dictionary<long, int> { [1] = 5 });
    }

    // ----- I5 ---------------------------------------------------------------------------------------------------------

    [Fact]
    public void The_messages_of_the_tracker_are_plain_sentences()
    {
        FightTrackerRules.ReadFailedText.Should().Be("The fight couldn't be read just now. What you see may be out of date.");
        FightTrackerRules.WriteFailedText.Should().Be("That didn't work. Try again.");
        FightTrackerRules.AlreadyRunningText.Should().Be("A fight is already running for this campaign.");
    }

    [Fact]
    public void A_failed_read_message_is_cleared_by_the_next_good_read_but_a_write_message_is_not()
    {
        FightTrackerRules.ClearedByGoodRead(FightTrackerRules.ReadFailedText).Should().BeTrue();
        FightTrackerRules.ClearedByGoodRead(FightTrackerRules.WriteFailedText).Should().BeFalse();
        FightTrackerRules.ClearedByGoodRead(null).Should().BeFalse();
    }

    // ----- the DM's controls over what players see ---------------------------------------------------------------------

    [Fact]
    public void A_half_typed_player_name_holds_it_back_like_a_number_does()
    {
        // A reload would replace the text the DM is typing in the "Name for players" box.
        FightTrackerRules.LiveBlocked(false, false, noFight: false, newNameLength: 0, typingText: true).Should().BeTrue();
        FightTrackerRules.LiveBlocked(false, false, noFight: false, newNameLength: 0, typingText: false).Should().BeFalse();
    }

    [Theory]
    [InlineData(FightRefusal.None, null)]
    [InlineData(FightRefusal.NoFight, null)]
    [InlineData(FightRefusal.AlreadyRunning, "A fight is already running for this campaign.")]
    [InlineData(FightRefusal.NotAllowed, "That didn't work. Try again.")]
    [InlineData(FightRefusal.Invalid, "That didn't work. Try again.")]
    [InlineData(FightRefusal.NotYourTurn, "That didn't work. Try again.")]
    public void A_refusal_says_nothing_when_the_fight_is_just_gone_and_a_plain_sentence_otherwise(FightRefusal refusal, string? text) =>
        FightTrackerRules.RefusalText(refusal).Should().Be(text);

    [Fact]
    public void Names_that_were_not_saved_at_the_end_make_the_hp_not_saved_line()
    {
        FightTrackerRules.NotSavedText([]).Should().BeNull();
        FightTrackerRules.NotSavedText(["Aria", "Borin"]).Should().Be("HP not saved (no longer in this fight): Aria, Borin");
    }

    // ----- the end review belongs to the fight it was opened on ---------------------------------------------------------

    [Fact]
    public void A_read_that_shows_no_fight_closes_the_review()
    {
        FightTrackerRules.ClosesReview(ending: true, reviewedFightId: 7, readFightId: null).Should().BeTrue();
    }

    [Fact]
    public void A_read_that_shows_another_fight_closes_the_review()
    {
        FightTrackerRules.ClosesReview(ending: true, reviewedFightId: 7, readFightId: 8).Should().BeTrue();
    }

    [Fact]
    public void A_read_of_the_same_fight_keeps_the_review_open_and_what_was_typed()
    {
        var review = new FightEndReview();
        var aria = new Combatant { Id = 1, IsPlayer = true, HeroId = 9, CurrentHp = 12 };
        review.Begin([aria]);
        review.Set(1, 5);

        FightTrackerRules.ClosesReview(ending: true, reviewedFightId: 7, readFightId: 7).Should().BeFalse();

        review.HpFor(aria).Should().Be(5);
    }

    [Fact]
    public void Without_a_review_a_read_closes_nothing()
    {
        FightTrackerRules.ClosesReview(ending: false, reviewedFightId: null, readFightId: null).Should().BeFalse();
        FightTrackerRules.ClosesReview(ending: false, reviewedFightId: null, readFightId: 3).Should().BeFalse();
    }

    [Fact]
    public void A_closed_review_forgets_its_numbers()
    {
        var review = new FightEndReview();
        review.Begin([new Combatant { Id = 1, IsPlayer = true, HeroId = 9, CurrentHp = 12 }]);
        review.Set(1, 5);

        review.Clear();

        review.Approved.Should().BeEmpty();
    }

    [Theory]
    [InlineData(7L, 7L, false)]
    [InlineData(7L, null, true)]
    [InlineData(7L, 8L, true)]
    [InlineData(null, 8L, true)]
    [InlineData(null, null, false)]
    public void Row_state_is_dropped_when_the_fight_shown_changes(long? shown, long? read, bool dropped) =>
        FightTrackerRules.ResetsRowState(shown, read).Should().Be(dropped);

    [Fact]
    public void A_failed_end_message_goes_when_the_fight_turns_out_to_be_gone_but_other_text_stays()
    {
        FightTrackerRules.ErrorAfterReviewClosed(FightTrackerRules.WriteFailedText).Should().BeNull();
        FightTrackerRules.ErrorAfterReviewClosed(FightTrackerRules.AlreadyRunningText).Should().Be(FightTrackerRules.AlreadyRunningText);
        FightTrackerRules.ErrorAfterReviewClosed(null).Should().BeNull();
    }

    // ----- M7 ---------------------------------------------------------------------------------------------------------

    [Fact]
    public void A_note_kept_only_because_it_was_being_edited_leaves_the_list_when_the_edit_is_cancelled()
    {
        var state = new NoteListState();
        var editing = new Note { Id = 5, Title = "mine" };
        state.Read([new Note { Id = 6 }], editing);
        state.Notes.Select(n => n.Id).Should().Equal(6, 5);

        state.StopEditing();

        state.Notes.Select(n => n.Id).Should().Equal(6);
    }

    [Fact]
    public void A_note_that_is_still_there_stays_after_the_edit_is_cancelled()
    {
        var state = new NoteListState();
        var editing = new Note { Id = 5 };
        state.Read([new Note { Id = 5 }, new Note { Id = 6 }], editing);

        state.StopEditing();

        state.Notes.Select(n => n.Id).Should().Equal(5, 6);
    }

    // ----- the lines: which one is open, and what they say ----------------------------------------------------------

    [Theory]
    [InlineData(null, 2L, null, 2L)]
    [InlineData(5L, 2L, null, 5L)]
    [InlineData(5L, 2L, 7L, 7L)]
    [InlineData(null, 2L, 7L, 7L)]
    public void The_open_row_is_the_one_typed_in_else_the_pressed_one_else_the_current_one(
        long? pressed, long? current, long? typingIn, long? open) =>
        FightTrackerRules.OpenRow(pressed, current, typingIn).Should().Be(open);

    [Fact]
    public void Monsters_look_defeated_when_each_one_is_at_zero_of_a_known_maximum()
    {
        var hero = new Combatant { IsPlayer = true, MaxHp = 20, CurrentHp = 20 };
        var down = new Combatant { MaxHp = 7, CurrentHp = 0 };

        FightTrackerRules.LooksDefeated([hero, down]).Should().BeTrue();
        FightTrackerRules.LooksDefeated([hero]).Should().BeTrue("every monster is gone");
        FightTrackerRules.LooksDefeated([hero, down, new Combatant { MaxHp = 7, CurrentHp = 1 }]).Should().BeFalse();
        FightTrackerRules.LooksDefeated([down, new Combatant { MaxHp = 0, CurrentHp = 0 }]).Should().BeFalse("its HP was never set");
    }

    [Theory]
    [InlineData(-7, "Ogre: Hit 7, now 34 HP")]
    [InlineData(7, "Ogre: Heal 7, now 34 HP")]
    public void The_undo_line_says_what_changed(int delta, string text) =>
        FightTrackerRules.UndoText("Ogre", delta, 34).Should().Be(text);

    [Fact]
    public void A_line_is_read_out_with_its_name_first_and_then_what_it_shows()
    {
        var fighter = new Combatant
        {
            Name = "Goblin 2", MaxHp = 7, CurrentHp = 3, Hidden = true, Concentration = "Bless",
            Conditions = [new ConditionTimer(Condition.Prone, 2)],
        };

        FightTrackerRules.LineLabel(fighter).Should().Be("Goblin 2, hidden, Prone (2 rounds), concentrating, 3 of 7 HP");
        FightTrackerRules.LineLabel(new Combatant { Name = "Guard", CurrentHp = 4 }).Should().Be("Guard, 4 HP");
        FightTrackerRules.LineLabel(new Combatant { Name = "Mira", CurrentHp = 4 }, 2).Should().Be("Mira, Exhaustion 2, 4 HP");
        FightTrackerRules.LineLabel(new Combatant { Name = "Mira", CurrentHp = 4 }, 6)
            .Should().Be("Mira, Exhaustion 6, dies at exhaustion 6, 4 HP");
    }
}
