using AwesomeAssertions;

using DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Corrections;
using DndMcpAICsharpFun.Features.Campaigns.Sessions;

using static DndMcpAICsharpFun.Tests.Components.HeroPageData;

namespace DndMcpAICsharpFun.Tests.Components;

/// <summary>"Correct hero" on the hero page, over a fake source.</summary>
public sealed class HeroPageModelCorrectTests
{
    private static CancellationToken Ct => Xunit.TestContext.Current.CancellationToken;

    private readonly FakeHeroPageSource _source = new();

    private async Task<HeroPageModel> OpenAsync(long reader)
    {
        _source.Reads[HeroId] = Task.FromResult<HeroRead?>(Read(HeroId, Player, AccessFor(reader)));
        var model = new HeroPageModel(_source, new FakeHeroPagePanels(), reader, new ListLogger());
        await model.OpenAsync(HeroId, Ct);
        return model;
    }

    [Fact]
    public async Task A_correction_waits_until_the_session_is_ended_and_saves_what_was_typed()
    {
        _source.Session = new SessionView(5, 3, "", DateTime.UtcNow, null, false);
        var model = await OpenAsync(CoDm);

        await model.SyncEditorAsync(true);
        model.CorrectionBlocked.Should().NotBeNull();
        model.Editing.Should().BeFalse();

        await model.AskEndSessionAsync();
        await model.EndSessionAsync();
        await model.SyncEditorAsync(true);
        model.Correcting.Should().BeTrue();
        (model.CorrectedHp, model.Reason) = (7, "typo");
        var step = await model.SaveCorrectionAsync(new DateOnly(2026, 12, 26));

        step.Should().BeOfType<HeroPageStep.OwnPage>();
        model.Editing.Should().BeFalse();
        var sent = _source.Corrections.Should().ContainSingle().Subject;
        (sent.Hp.Hp, sent.Reason).Should().Be((7, "typo"));
    }

    [Fact]
    public async Task A_players_edit_stays_when_the_dm_corrected_the_hero_meanwhile()
    {
        var model = await OpenAsync(Player);
        await model.SyncEditorAsync(true);
        model.Editor.Sheet.Strength = 18;
        _source.Save = Task.FromException(new HeroCorrectedException());

        await model.SaveAsync();

        (model.Editing, model.Editor.Sheet.Strength, model.SaveError).Should().Be((true, 18, HeroCorrectedException.Text));
    }

    [Fact]
    public async Task What_the_dm_typed_stays_after_a_refusal()
    {
        var model = await OpenAsync(Owner);
        await model.SyncEditorAsync(true);
        (model.CorrectedHp, model.Reason) = (7, "typo");
        model.Editor.Sheet.Strength = 18;
        _source.CorrectResult = CorrectionResult.InSession;
        _source.Session = new SessionView(5, 3, "", DateTime.UtcNow, null, false);

        await model.SaveCorrectionAsync(new DateOnly(2026, 12, 26));

        model.Editing.Should().BeTrue();
        model.SaveError.Should().Be(CorrectionMessages.Of(CorrectionResult.InSession));
        model.CorrectionBlocked.Should().NotBeNull();
        (model.CorrectedHp, model.Reason, model.Editor.Sheet.Strength).Should().Be((7, "typo", 18));

        // Ended from the save question: the correction goes on where it was.
        await model.AskEndSessionAsync();
        await model.EndSessionAsync();

        model.CorrectionBlocked.Should().BeNull();
        (model.Editing, model.CorrectedHp, model.Reason, model.Editor.Sheet.Strength).Should().Be((true, 7, "typo", 18));
    }
}
