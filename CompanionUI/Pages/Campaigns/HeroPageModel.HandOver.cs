using System.Globalization;

using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Gifts;

namespace DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;

/// <summary>A hero hands an item or coins to another of the campaign.</summary>
public sealed partial class HeroPageModel
{
    private UiAction _handOver = new();
    private IReadOnlyList<HandOverTaker> _takers = [];

    public UiAction HandOverAction => _handOver;

    /// <summary>The open form, or null. One at a time.</summary>
    public HandOverForm? HandOverForm { get; private set; }

    /// <summary>The line about what was just given, or about the form that closed.</summary>
    public string? HandOverDone { get; private set; }

    /// <summary>That line is about coins, so it shows beside them.</summary>
    public bool HandOverDoneOfCoins { get; private set; }

    // A player gives from their own active hero, whoever runs the campaign from any of its heroes.
    private bool MayGiveFrom =>
        Hero is { CampaignId: not null } hero && _rights is { IsArchived: false } rights
        && (rights.CanRunSessionPrep
            || rights.Role == CampaignRole.Player && hero.UserId == userId && hero.Standing == HeroStanding.Active);

    // The buttons only: an open form stays when this turns false, and the database says why it refuses.
    public bool CanHandOver =>
        MayGiveFrom && _takers.Count > 0 && !Editing && ViewingSnapshot is null && !InFight && !SheetUnreadable
        && Hero?.LatestSnapshot is not null;

    /// <summary>A player who gives a secret item loses sight of it.</summary>
    public bool WarnsOfSecret => HandOverForm?.Line is { Secret: true } && _rights?.CanRunSessionPrep != true;

    public async Task StartHandOverAsync(EquipmentLine? line)
    {
        if (!CanHandOver || _handOver.Busy) return;
        var open = _opens;
        var heroId = _heroId;
        HandOverForm = null;
        HandOverDone = null;
        _handOver.Clear();
        await _handOver.RunAsync(async () =>
        {
            var takers = await source.TakersAsync(heroId, Hero!.CampaignId!.Value, userId, CancellationToken.None);
            if (open != _opens) return null;
            _takers = takers;
            if (takers.Count > 0) HandOverForm = new HandOverForm(line, takers);
            return null;
        }, new UiActionOptions(HandOverForm.ListFailedText,
            ex => log.LogWarning(ex, "Hero page: reading who hero {HeroId} may give to failed", heroId)));
    }

    public void CancelHandOver()
    {
        if (_handOver.Busy) return;
        _handOver.Clear();
        HandOverForm = null;
    }

    public async Task HandOverAsync()
    {
        if (_handOver.Busy || Editing) return;
        KeepHandOver();
        if (HandOverForm is not { Taker: { } taker } form || Hero is not { LatestSnapshot: { } shown } hero) return;
        var open = _opens;
        var line = form.Line;
        var coin = form.Coin;
        var typed = form.Quantity.Trim();
        await _handOver.RunAsync(async () =>
        {
            if (!int.TryParse(typed, NumberStyles.None, CultureInfo.InvariantCulture, out var number) || number < 1)
                return HandOverForm.NumberText;
            if (line is not null && number > line.Quantity) return HandOverForm.NotEnoughText;

            IReadOnlyList<int>? copies = null;
            if (form.CopyChoices(Now?.Now.Items, number) is { Count: > 0 } choices)
            {
                copies = form.Positions(choices, number);
                if (copies is null) return HandOverForm.ChooseCopiesText(number);
            }

            var result = line is null
                ? await source.HandOverCoinsAsync(hero.Id, taker.Id, coin, number, CancellationToken.None)
                : await source.HandOverItemAsync(
                    hero.Id, taker.Id, shown.Id, line, number, copies, CancellationToken.None);
            if (open != _opens) return null;
            if (result == HandOverResult.Changed)
                await SafeLive.TryAsync(() => ReloadSameHeroAsync(), log, "read the hero again after a refused hand-over");
            if (HandOverForm.Refusal(result, taker.Name) is { } refusal) return refusal;

            HandOverForm = null;
            HandOverDoneOfCoins = line is null;
            HandOverDone = line is null
                ? HandOverForm.CoinDoneText(coin, number, taker.Name)
                : HandOverForm.ItemDoneText(line.Name, number, taker.Name);
            await SafeLive.TryAsync(() => ReloadSameHeroAsync(), log, "read the hero again after a hand-over");
            await ReadNowAsync();
            return null;
        }, new UiActionOptions(HandOverForm.FailedText,
            ex => log.LogWarning(ex, "Hero page: giving from hero {HeroId} failed", hero.Id)));
        if (open == _opens) KeepHandOver();
    }

    // The form follows its line in the sheet of now, and closes when the line is gone. A running call decides itself.
    private void KeepHandOver()
    {
        if (_handOver.Busy || HandOverForm is not { Line: not null } form) return;
        if (Hero?.LatestSnapshot?.Sheet.Equipment.FirstOrDefault(form.Shows) is { } line)
        {
            form.Line = line;
            return;
        }
        _handOver.Clear();
        HandOverForm = null;
        HandOverDoneOfCoins = false;
        HandOverDone = HandOverForm.GoneText;
    }

    // Who there is to give to decides whether the buttons show. The page works without them.
    private async Task ReadTakersAsync()
    {
        if (!MayGiveFrom)
        {
            _takers = [];
            return;
        }

        var open = _opens;
        var heroId = _heroId;
        var campaignId = Hero!.CampaignId!.Value;
        await SafeLive.TryAsync(async () =>
        {
            var takers = await source.TakersAsync(heroId, campaignId, userId, CancellationToken.None);
            if (open != _opens) return;
            _takers = takers;
            if (HandOverForm is { } form) form.Takers = takers;
        }, log, "list the heroes to give to");
    }

    private void ForgetHandOver()
    {
        _handOver = new();
        _takers = [];
        HandOverForm = null;
        HandOverDone = null;
    }
}