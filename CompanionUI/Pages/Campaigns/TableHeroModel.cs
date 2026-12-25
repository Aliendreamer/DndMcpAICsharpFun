using DndMcpAICsharpFun.Domain;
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

    /// <summary>Reads the heroes again after a mark: the hero's standing is on it, not on its state.</summary>
    public Func<Task>? Marked { get; set; }

    protected override Task AfterMarkAsync() => Marked?.Invoke() ?? ReadNowAsync();

    public IReadOnlyList<Hero> Heroes { get; private set; } = [];

    public Hero? Chosen => _hero;

    /// <summary>The campaign's heroes and the reader's rights, as just read. The picked hero stays while it is offered,
    /// else the first one is taken.</summary>
    public Task TakeAsync(IReadOnlyList<Hero> campaignHeroes, CampaignAccessInfo access)
    {
        _rights = access;
        Heroes = access.CanRunSessionPrep ? campaignHeroes : [.. campaignHeroes.Where(h => h.UserId == userId)];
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
