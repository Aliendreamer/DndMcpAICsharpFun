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
        var secret = GiftForm.Secret;
        await _give.RunAsync(async () =>
        {
            var result = await source.GiveAsync(hero.Id, item, secret, CancellationToken.None);
            if (open != _opens) return null;
            if (HeroGiftForm.Refusal(result) is { } refusal) return refusal;
            GiftForm = null;
            GiftDone = HeroGiftForm.DoneText(item, hero.Name);
            await SafeLive.TryAsync(() => ReloadSameHeroAsync(), log, "read the hero again after a gift");
            return null;
        }, new UiActionOptions(HeroGiftForm.FailedText,
            ex => log.LogWarning(ex, "Hero page: giving an item to hero {HeroId} failed", hero.Id)));
    }

    private UiAction _reveal = new();

    public UiAction RevealAction => _reveal;

    // The hero's owner and the DMs, on the sheet of now; the database asks again.
    public bool CanReveal =>
        Hero is { } hero && !InFight && !SheetUnreadable && ViewingSnapshot is null
        && (hero.CampaignId is null
            ? hero.UserId == userId
            : _rights is { IsArchived: false } rights
              && (rights.CanRunSessionPrep || hero.UserId == userId && rights.CanUseInChat));

    public async Task RevealAsync(string item)
    {
        if (!CanReveal || Hero is not { } hero) return;
        var open = _opens;
        await _reveal.RunAsync(async () =>
        {
            var result = await source.RevealAsync(hero.Id, item, CancellationToken.None);
            if (open != _opens) return null;
            if (HeroGiftForm.RevealRefusal(result) is { } refusal) return refusal;
            await SafeLive.TryAsync(() => ReloadSameHeroAsync(), log, "read the hero again after a reveal");
            return null;
        }, new UiActionOptions(HeroGiftForm.RevealFailedText,
            ex => log.LogWarning(ex, "Hero page: revealing an item of hero {HeroId} failed", hero.Id)));
    }

    private void ForgetGift()
    {
        _reveal = new();
        _give = new();
        GiftForm = null;
        GiftDone = null;
    }
}