using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Access;

namespace DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;

/// <summary>
/// The hero on the Game table's "Hero" tab: whom the reader may pick (their own, or every hero for who runs the
/// campaign), the one picked, and its state.
/// </summary>
public sealed class TableHeroModel(IHeroNowSource source, long userId, ILogger log) : HeroNowModel(source, userId, log)
{
    private readonly long userId = userId;
    private Hero? _hero;

    protected override Hero? Shown => _hero;

    protected override bool AtTable => true;

    /// <summary>The campaign's edition, whose books a bonus's spell is read from.</summary>
    public DndVersion Edition { get; set; }

    protected override DndVersion SpellEdition => Edition;

    /// <summary>Reads the heroes again after a mark: the hero's standing is on it, not on its state.</summary>
    public Func<Task>? Marked { get; set; }

    protected override Task AfterMarkAsync() => Marked?.Invoke() ?? ReadNowAsync();

    public IReadOnlyList<Hero> Heroes { get; private set; } = [];

    public Hero? Chosen => _hero;

    /// <summary>The campaign's heroes and the reader's rights, as just read. The living are offered first, the dead
    /// after them and former ones not at all, except the picked hero that was dead: marked alive it may turn former,
    /// and it stays with what the mark said. The picked hero stays while it is offered, else the first one is taken.
    /// </summary>
    public Task TakeAsync(IReadOnlyList<Hero> campaignHeroes, CampaignAccessInfo access)
    {
        _rights = access;
        var keeps = _hero is { Standing: not HeroStanding.Active };
        Heroes = [.. campaignHeroes
            .Where(h => access.CanRunSessionPrep || h.UserId == userId)
            .Where(h => h.Standing != HeroStanding.Former || (keeps && h.Id == _heroId))
            .OrderBy(h => h.Standing == HeroStanding.Dead)];
        return ShowAsync(Heroes.FirstOrDefault(h => h.Id == _heroId) ?? (Heroes.Count > 0 ? Heroes[0] : null));
    }

    public Task PickAsync(long heroId) =>
        heroId != _heroId && Heroes.FirstOrDefault(h => h.Id == heroId) is { } hero ? ShowAsync(hero) : Task.CompletedTask;

    private Task ShowAsync(Hero? hero)
    {
        var id = hero?.Id ?? -1;
        if (id != _heroId)
        {
            _opens++;
            _heroId = id;
            ForgetNow();
        }

        _hero = hero;
        return hero is null ? Task.CompletedTask : ReadNowAsync();
    }
}