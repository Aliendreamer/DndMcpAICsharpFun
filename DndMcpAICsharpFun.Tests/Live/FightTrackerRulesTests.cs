using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Features.Combat.Live;

namespace DndMcpAICsharpFun.Tests.Live;

public sealed class FightTrackerRulesTests
{
    // ----- I7: only a write, the end review or half-typed input holds a reload back -----------------------------------

    [Fact]
    public void Only_a_write_the_end_review_or_something_half_typed_holds_the_tracker_back()
    {
        FightTrackerRules.LiveBlocked(busy: false, ending: false, typingNumber: false, typingText: false).Should().BeFalse();
        FightTrackerRules.LiveBlocked(true, false, false, false).Should().BeTrue();
        FightTrackerRules.LiveBlocked(false, true, false, false).Should().BeTrue();
        FightTrackerRules.LiveBlocked(false, false, true, false).Should().BeTrue();
        // A reload would replace the text the DM is typing in the "Name for players" box.
        FightTrackerRules.LiveBlocked(false, false, false, true).Should().BeTrue();
    }

    // ----- C1: players see the fight's name, so a hidden encounter's theme must never become it ------------------------

    [Fact]
    public void A_hidden_encounter_starts_a_fight_with_the_plain_name()
    {
        FightNames.ForEncounter("doppelganger", hidden: true).Should().Be(FightNames.Default);

        FightNames.ForEncounter("  undead  ", hidden: false).Should().Be("undead");

        FightNames.ForEncounter("   ", hidden: false).Should().Be(FightNames.Default);
    }

    [Fact]
    public void Death_saves_are_offered_and_corrected_by_the_counts()
    {
        static Combatant Down(int successes = 0, int failures = 0, int? saved = null, int hp = 0, long? hero = 7) =>
            new()
            {
                Id = 1,
                Name = "Aria",
                HeroId = hero,
                MaxHp = 20,
                CurrentHp = hp,
                DeathSuccesses = successes,
                DeathFailures = failures,
                DeathSaveRound = saved,
            };

        using var scope = new AssertionScope();
        FightTrackerRules.ShowsDeathSaves(Down()).Should().BeTrue();
        FightTrackerRules.ShowsDeathSaves(Down(hp: 1)).Should().BeFalse();
        FightTrackerRules.ShowsDeathSaves(Down(hero: null)).Should().BeFalse("only a hero makes death saves");

        FightTrackerRules.MayRollDeathSave(Down(), currentTurnId: 1, round: 2).Should().BeTrue();
        FightTrackerRules.MayRollDeathSave(Down(saved: 1), 1, 2).Should().BeTrue("the save of an earlier round");
        FightTrackerRules.MayRollDeathSave(Down(saved: 2), 1, 2).Should().BeFalse();
        FightTrackerRules.MayRollDeathSave(Down(), 9, 2).Should().BeFalse("another fighter's turn");
        FightTrackerRules.MayRollDeathSave(Down(successes: 3), 1, 2).Should().BeFalse();
        FightTrackerRules.MayRollDeathSave(Down(failures: 3), 1, 2).Should().BeFalse();

        FightTrackerRules.PlusFailure(Down(1, 1)).Should().Be(new SetDeathSaves(1, 1, 2));
        FightTrackerRules.PlusFailure(Down(successes: 3)).Should().Be(new SetDeathSaves(1, 0, 1), "stable ends, as with damage");
        FightTrackerRules.PlusFailure(Down(failures: 3)).Should().BeNull();

        FightTrackerRules.WithSuccesses(Down(failures: 2), 3).Should().Be(new SetDeathSaves(1, 3, 0));
        FightTrackerRules.WithSuccesses(Down(1, 2), 2).Should().Be(new SetDeathSaves(1, 2, 2));
        FightTrackerRules.WithFailures(Down(successes: 3), 1).Should().Be(new SetDeathSaves(1, 0, 1));
        FightTrackerRules.WithFailures(Down(successes: 3), 0).Should().Be(new SetDeathSaves(1, 3, 0));
        FightTrackerRules.WithFailures(Down(successes: 2), 3).Should().Be(new SetDeathSaves(1, 2, 3));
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
    public void A_failed_read_message_is_cleared_by_the_next_good_read_but_a_write_message_is_not()
    {
        FightTrackerRules.ClearedByGoodRead(FightTrackerRules.ReadFailedText).Should().BeTrue();
        FightTrackerRules.ClearedByGoodRead(FightTrackerRules.WriteFailedText).Should().BeFalse();
        FightTrackerRules.ClearedByGoodRead(null).Should().BeFalse();
    }

    // ----- the DM's controls over what players see ---------------------------------------------------------------------

    [Fact]
    public void A_refusal_says_nothing_when_the_fight_is_just_gone_and_a_plain_sentence_otherwise()
    {
        (FightRefusal Refusal, string? Text)[] rows =
        [
            (FightRefusal.None, null),
            (FightRefusal.NoFight, null),
            (FightRefusal.AlreadyRunning, "A fight is already running for this campaign."),
            (FightRefusal.NotAllowed, "That didn't work. Try again."),
            (FightRefusal.Invalid, "That didn't work. Try again."),
            (FightRefusal.NotYourTurn, "That didn't work. Try again."),
        ];

        using var _ = new AssertionScope();
        foreach (var (refusal, text) in rows)
            FightTrackerRules.RefusalText(refusal).Should().Be(text, $"refusal {refusal}");
    }

    [Fact]
    public void Names_that_were_not_saved_at_the_end_make_the_hp_not_saved_line()
    {
        FightTrackerRules.NotSavedText([]).Should().BeNull();
        FightTrackerRules.NotSavedText(["Aria", "Borin"]).Should().Be("HP not saved: Aria, Borin");
    }

    // ----- the end review belongs to the fight it was opened on ---------------------------------------------------------

    [Fact]
    public void A_read_that_shows_no_fight_closes_the_review()
    {
        FightTrackerRules.ClosesReview(ending: true, reviewedFightId: 7, readFightId: null).Should().BeTrue();

        FightTrackerRules.ClosesReview(ending: true, reviewedFightId: 7, readFightId: 8).Should().BeTrue();

        var review = new FightEndReview();
        var aria = new Combatant { Id = 1, IsPlayer = true, HeroId = 9, CurrentHp = 12 };
        review.Begin([aria]);
        review.Set(1, 5);

        FightTrackerRules.ClosesReview(ending: true, reviewedFightId: 7, readFightId: 7).Should().BeFalse();

        review.HpFor(aria).Should().Be(5);

        FightTrackerRules.ClosesReview(ending: false, reviewedFightId: null, readFightId: null).Should().BeFalse();
        FightTrackerRules.ClosesReview(ending: false, reviewedFightId: null, readFightId: 3).Should().BeFalse();
    }

    [Fact]
    public void Row_state_is_dropped_when_the_fight_shown_changes()
    {
        (long? Shown, long? Read, bool Dropped)[] rows =
        [
            (7L, 7L, false), (7L, null, true), (7L, 8L, true), (null, 8L, true), (null, null, false),
        ];

        using var _ = new AssertionScope();
        foreach (var (shown, read, dropped) in rows)
            FightTrackerRules.ResetsRowState(shown, read).Should().Be(dropped, $"shown {shown}, read {read}");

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
}