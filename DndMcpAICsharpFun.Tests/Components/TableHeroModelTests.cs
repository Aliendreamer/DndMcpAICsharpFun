using AwesomeAssertions;

using DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.Access;
using DndMcpAICsharpFun.Features.Campaigns.State;

namespace DndMcpAICsharpFun.Tests.Components;

/// <summary>The Game table's hero: what a late answer does once another hero was picked.</summary>
public sealed class TableHeroModelTests
{
    private const long UserId = 5;
    private const long CampaignId = 9;

    private static readonly CampaignAccessInfo Dm = new(CampaignId, UserId, CampaignRole.Owner, false, false, false, DndVersion.Edition2014, false, true);

    private static Hero Hero(long id) => new(id, CampaignId, $"Hero {id}", DateTime.UtcNow) { UserId = UserId };

    private static HeroNowRead Read(int hp) =>
        new(new HeroNow(hp, 30, 0, [], null, [], [], 0, new HeroFeatures([], [])), false, CampaignId);

    private sealed class Source : IHeroNowSource
    {
        public Dictionary<long, HeroNowRead> Nows { get; } = new() { [1] = Read(11), [2] = Read(22) };

        public Task<HeroStepResult> Step { get; set; } = Task.FromResult(new HeroStepResult(null, StepRefusal.None));

        public Task<HeroNowRead?> NowAsync(long heroId, long userId, CancellationToken ct) =>
            Task.FromResult<HeroNowRead?>(Nows[heroId]);

        public Task<HeroStepResult> StepAsync(long heroId, HeroStep step, CancellationToken ct) => Step;

        public Task<DndMcpAICsharpFun.Features.LevelUp.SpellInfo?> SpellAsync(
            string name, DndVersion edition, CancellationToken ct) =>
            Task.FromResult<DndMcpAICsharpFun.Features.LevelUp.SpellInfo?>(null);

        public Task<bool> FightRunsAsync(long campaignId, long userId) => Task.FromResult(false);

        public Task<DndMcpAICsharpFun.Features.Campaigns.HeroChangeResult> MarkAsync(
            long campaignId, long heroId, bool alive, CancellationToken ct) =>
            Task.FromResult(DndMcpAICsharpFun.Features.Campaigns.HeroChangeResult.Changed);
    }

    [Fact]
    public async Task A_step_answered_after_another_hero_was_picked_is_dropped()
    {
        var source = new Source();
        var model = new TableHeroModel(source, UserId, new ListLogger());
        await model.TakeAsync([Hero(1), Hero(2)], Dm);
        var held = new TaskCompletionSource<HeroStepResult>();
        source.Step = held.Task;
        var step = model.StepAsync(new HeroStep.SpendSlot(1));

        await model.PickAsync(2);
        held.SetResult(new HeroStepResult(null, StepRefusal.NothingLeft));
        await step;

        model.Chosen!.Id.Should().Be(2);
        model.Now!.Now.CurrentHp.Should().Be(22);
        model.NowAction.Message.Should().BeNull();
        model.NowAction.Busy.Should().BeFalse();
    }

    [Fact]
    public async Task In_a_fight_the_table_spends_what_the_fight_uses_up_and_leaves_the_coins()
    {
        var source = new Source();
        source.Nows[1] = Read(11) with { InFight = true };
        var model = new TableHeroModel(source, UserId, new ListLogger());

        await model.TakeAsync([Hero(1)], Dm);

        model.CanChangeNow.Should().BeTrue();
        model.CanChangeBelongings.Should().BeFalse();
    }

    [Fact]
    public async Task Reading_the_heroes_again_keeps_the_picked_one()
    {
        var model = new TableHeroModel(new Source(), UserId, new ListLogger());
        await model.TakeAsync([Hero(1), Hero(2)], Dm);
        await model.PickAsync(2);

        await model.TakeAsync([Hero(1), Hero(2)], Dm);

        model.Chosen!.Id.Should().Be(2);
    }

    [Fact]
    public async Task A_dead_hero_marked_alive_as_former_stays_shown_and_a_replaced_one_leaves()
    {
        var model = new TableHeroModel(new Source(), UserId, new ListLogger());
        await model.TakeAsync([Hero(1), Hero(2) with { Standing = HeroStanding.Dead }], Dm);
        await model.PickAsync(2);

        // marked alive while its player has an active hero; then another live reload
        await model.TakeAsync([Hero(1), Hero(2) with { Standing = HeroStanding.Former }], Dm);
        await model.TakeAsync([Hero(1), Hero(2) with { Standing = HeroStanding.Former }], Dm);
        model.Chosen!.Id.Should().Be(2);

        await model.PickAsync(1);
        await model.TakeAsync([Hero(1) with { Standing = HeroStanding.Former }, Hero(2)], Dm);
        model.Chosen!.Id.Should().Be(2);
        model.Heroes.Select(h => h.Id).Should().Equal(2);
    }
}