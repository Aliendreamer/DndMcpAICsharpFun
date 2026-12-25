using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.Gifts;

namespace DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;

/// <summary>"Give magic item", for the Owner and Co-DMs.</summary>
public sealed partial class HeroPageModel
{
    private UiAction _give = new();

    public UiAction GiveAction => _give;

    /// <summary>The open form, or null.</summary>
    public HeroGiftForm? GiftForm { get; private set; }

    /// <summary>The line about the gift just made.</summary>
    public string? GiftDone { get; private set; }

    // Whoever may mark the hero may give to it. A fight, or a sheet to repair first, has its own line on the page.
    public bool CanGive => CanMark && Hero?.Standing == HeroStanding.Active && !InFight && !SheetUnreadable;

    public async Task StartGiftAsync()
    {
        if (!CanGive || GiftForm is not null || Hero?.LatestSnapshot is not { } sheet) return;
        var open = _opens;
        var heroId = _heroId;
        GiftDone = null;
        await _give.RunAsync(async () =>
        {
            var read = await source.GiftsAsync(Edition, sheet.Level, CancellationToken.None);
            if (open == _opens) GiftForm = new HeroGiftForm(read);
            return null;
        }, new UiActionOptions(HeroGiftForm.ListFailedText,
            ex => log.LogWarning(ex, "Hero page: reading the magic items for hero {HeroId} failed", heroId)));
    }

    public void CancelGift()
    {
        if (_give.Busy) return;
        _give.Clear();
        GiftForm = null;
    }

    public async Task GiveAsync()
    {
        if (!CanGive || GiftForm is not { Item: { } item } || Hero is not { } hero) return;
        var open = _opens;
        await _give.RunAsync(async () =>
        {
            var result = await source.GiveAsync(hero.Id, item, CancellationToken.None);
            if (open != _opens) return null;
            if (HeroGiftForm.Refusal(result) is { } refusal) return refusal;
            GiftForm = null;
            GiftDone = HeroGiftForm.DoneText(item, hero.Name);
            await SafeLive.TryAsync(() => ReloadSameHeroAsync(), log, "read the hero again after a gift");
            return null;
        }, new UiActionOptions(HeroGiftForm.FailedText,
            ex => log.LogWarning(ex, "Hero page: giving an item to hero {HeroId} failed", hero.Id)));
    }

    private void ForgetGift()
    {
        _give = new();
        GiftForm = null;
        GiftDone = null;
    }
}