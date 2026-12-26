using System.Globalization;

using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Campaigns.Access;
using DndMcpAICsharpFun.Features.Campaigns.Rests;
using DndMcpAICsharpFun.Features.Campaigns.State;
using DndMcpAICsharpFun.Features.Combat;

namespace DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;

/// <summary>
/// A hero's current state: read, one step at a time, and its counters. The hero page and the Game table share it. What
/// is typed lives here, so a live reload, which replaces <see cref="Now"/>, leaves it alone. Its methods run only from
/// component callbacks: the database user exists only there.
/// </summary>
public abstract partial class HeroNowModel(IHeroNowSource source, long userId, ILogger log)
{
    protected long _heroId = -1;
    protected long _opens; // moves when another hero is taken: what ran for the one before changes nothing
    protected UiAction _now = new();
    protected CampaignAccessInfo? _rights; // the reader's, in the hero's campaign
    private readonly LatestRead _nowReads = new();
    private UiAction _counter = new();
    private readonly Dictionary<string, string> _useAmounts = [];
    private readonly Dictionary<(string, bool, int), string> _chargeAmounts = [];

    /// <summary>The hero whose state this is; null until it is known.</summary>
    protected abstract Hero? Shown { get; }

    /// <summary>The hero's hit points, slots, Hit Dice and exhaustion; null while unread or after a failed read.</summary>
    public HeroNowRead? Now { get; private set; }

    public bool NowFailed { get; private set; }

    /// <summary>Told when <see cref="Now"/> was read again, so the parts of the page outside the panel redraw.</summary>
    public Action? NowRead { get; set; }

    /// <summary>What is typed in the field of Damage, Heal and Temp HP.</summary>
    public string Amount { get; set; } = "";

    public UiAction NowAction => _now;

    // The database's rule (app_hero_state_writable): the hero's owner, or the Owner or a Co-DM of its campaign, and
    // nobody in an archived one. This only hides the buttons.
    // Nothing of a dead hero is changed, and nothing of a fighting one from outside the fight.
    public bool CanChangeNow => (AtTable || !InFight)
        && Shown is { } hero && hero.Standing != HeroStanding.Dead && (hero.CampaignId is null
        ? hero.UserId == userId
        : _rights is { IsArchived: false } rights && (hero.UserId == userId || rights.CanRunSessionPrep));

    /// <summary>The hero is a fighter in a running fight.</summary>
    public bool InFight => Now?.InFight == true;

    /// <summary>The Game table is part of the fight: what a fight uses up is spent there.</summary>
    protected virtual bool AtTable => false;

    /// <summary>Coins and own counters wait for the end of a fight everywhere.</summary>
    public bool CanChangeBelongings => CanChangeNow && !InFight;

    /// <summary>The Game table of the hero's campaign, for who can open it; else null.</summary>
    public string? GameTableHref =>
        Shown?.CampaignId is long id && _rights?.CanSee == true ? $"/campaigns/{id}/table" : null;

    // ----- dead or alive ----------------------------------------------------------------------------------------

    private UiAction _mark = new();

    public UiAction MarkAction => _mark;

    public bool IsDead => Shown?.Standing == HeroStanding.Dead;

    /// <summary>A fight of the hero's campaign is running.</summary>
    public bool FightRuns { get; private set; }

    // The Owner and Co-DMs of a live campaign; the database decides.
    public bool CanMark =>
        Shown?.CampaignId is not null && _rights is { IsArchived: false, CanRunSessionPrep: true };

    /// <summary>Why nobody is marked now; null when they can be.</summary>
    public string? MarkBlocked => !(FightRuns || Now?.InFight == true) ? null
        : IsDead ? HeroPlaceTexts.AliveInFightText : HeroPlaceTexts.DeadInFightText;

    /// <summary>"Mark dead" was pressed and waits for the yes.</summary>
    public bool MarkAsked { get; private set; }

    public void AskMarkDead()
    {
        if (!CanMark || IsDead || MarkBlocked is not null || _mark.Busy) return;
        _mark.Clear();
        MarkAsked = true;
    }

    public void CancelMark() => MarkAsked = false;

    public Task MarkDeadAsync() => MarkAsked && !IsDead ? MarkAsync(alive: false) : Task.CompletedTask;

    public Task MarkAliveAsync() => IsDead ? MarkAsync(alive: true) : Task.CompletedTask;

    /// <summary>Reads again what a mark changed.</summary>
    protected virtual Task AfterMarkAsync() => ReadNowAsync();

    private Task MarkAsync(bool alive)
    {
        if (!CanMark || MarkBlocked is not null || Shown?.CampaignId is not long campaignId) return Task.CompletedTask;
        var heroId = _heroId;
        var open = _opens;
        var options = new UiActionOptions(
            HeroPlaceTexts.FailedText, ex => log.LogWarning(ex, "Marking hero {HeroId} failed", heroId))
        {
            After = () => open == _opens ? AfterMarkAsync() : Task.CompletedTask,
        };
        return _mark.RunAsync(async () =>
        {
            var result = await source.MarkAsync(campaignId, heroId, alive, CancellationToken.None);
            if (open == _opens) MarkAsked = false;
            return HeroPlaceTexts.Refusal(result);
        }, options);
    }

    public Task ChangeHpAsync(Func<int, HeroStep> change)
    {
        var typed = Amount;
        if (!int.TryParse(typed.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out var amount))
        {
            return _now.RunAsync(() => Task.FromResult<string?>(HeroNowPanelRules.InvalidAmountText), NowOptions());
        }

        var open = _opens;
        return TakeAsync(change(amount), () =>
        {
            // A number typed while the step was saving is the next one: it stays.
            if (open == _opens && Amount == typed) Amount = "";
        });
    }

    public Task StepAsync(HeroStep step) => TakeAsync(step, null);

    // ----- item charges -----------------------------------------------------------------------------------------------

    /// <summary>What the last charge spent here did, in the book's words; a live reload leaves it.</summary>
    public string? ChargeNotice { get; private set; }

    public string ChargeAmount(ItemCounter item) => _chargeAmounts.GetValueOrDefault(Key(item), "");

    public void TypeChargeAmount(ItemCounter item, string text) => _chargeAmounts[Key(item)] = text;

    public Task SpendChargeAsync(ItemCounter item) =>
        ChargeAsync(item, n => new HeroStep.SpendCharge(item.Name, item.Secret, item.Copy, n) { Left = item.Left });

    public Task RestoreChargeAsync(ItemCounter item) =>
        ChargeAsync(item, n => new HeroStep.RestoreCharge(item.Name, item.Secret, item.Copy, n) { Left = item.Left });

    private static (string, bool, int) Key(ItemCounter item) => (item.Name, item.Secret, item.Copy);

    private Task ChargeAsync(ItemCounter item, Func<int, HeroStep> change)
    {
        if (!CanChangeNow || _now.Busy) return Task.CompletedTask;
        var key = Key(item);
        var typed = ChargeAmount(item);
        var amount = 1;
        if (typed.Trim().Length > 0 && !Number(typed, 1, HeroStateRules.MaxAmount, out amount))
        {
            return _now.RunAsync(() => Task.FromResult<string?>(HeroNowPanelRules.InvalidAmountText), NowOptions());
        }

        ChargeNotice = null;
        var open = _opens;
        return TakeAsync(
            change(amount),
            () =>
            {
                if (open == _opens && ChargeAmount(item) == typed) _chargeAmounts.Remove(key);
            },
            refusal => refusal == StepRefusal.NothingLeft && amount > 1
                ? HeroCounterTexts.NotEnoughText
                : HeroNowPanelRules.RefusalText(refusal),
            result =>
            {
                if (open == _opens && result.Charge is { } roll)
                    ChargeNotice = ItemChargeTexts.LastCharge(item.Name, roll);
            });
    }

    // ----- coins ------------------------------------------------------------------------------------------------------

    /// <summary>What a hero has in its purse is a secret from the other players: its owner, the campaign's Owner and
    /// Co-DMs and its viewers see it, also when nothing can be changed (an archived campaign, a dead hero).</summary>
    public bool CanSeeCoins => Shown is { } hero
        && (hero.UserId == userId || _rights is { CanSee: true, Role: not CampaignRole.Player });

    /// <summary>What is typed beside the coins, and the kind picked.</summary>
    public string CoinAmount { get; set; } = "";

    public Coin CoinKind { get; set; } = Coin.Gold;

    public Task AddCoinsAsync() => CoinsAsync((coin, amount) => new HeroStep.AddCoins(coin, amount));

    public Task TakeCoinsAsync() => CoinsAsync((coin, amount) => new HeroStep.TakeCoins(coin, amount));

    private Task CoinsAsync(Func<Coin, int, HeroStep> change)
    {
        var typed = CoinAmount;
        if (!Number(typed, 1, Coins.Max, out var amount))
            return _now.RunAsync(() => Task.FromResult<string?>(HeroNowPanelRules.InvalidCoinAmountText), NowOptions());

        var open = _opens;
        return TakeAsync(
            change(CoinKind, amount),
            () =>
            {
                if (open == _opens && CoinAmount == typed) CoinAmount = "";
            },
            refusal => refusal == StepRefusal.InvalidAmount
                ? HeroNowPanelRules.InvalidCoinAmountText
                : HeroNowPanelRules.RefusalText(refusal));
    }

    // ----- conditions -----------------------------------------------------------------------------------------------

    /// <summary>The Owner and Co-DMs set the conditions of an active hero of a live campaign, outside a fight; a
    /// running fight holds them. The database decides, this only hides the buttons.</summary>
    public bool CanSetConditions =>
        Shown is { Standing: HeroStanding.Active, CampaignId: not null }
        && _rights is { IsArchived: false, CanRunSessionPrep: true }
        && Now is { InFight: false };

    /// <summary>The list of conditions to tick is open; a live reload leaves it so.</summary>
    public bool ConditionMenuOpen { get; private set; }

    public void ToggleConditionMenu() => ConditionMenuOpen = !ConditionMenuOpen;

    /// <summary>Sets or clears one condition; the others stay as the database holds them.</summary>
    public Task ToggleConditionAsync(Condition condition)
    {
        if (!CanSetConditions || Now is not { Now.Conditions: var on } || _now.Busy) return Task.CompletedTask;
        return StepAsync(new HeroStep.SetCondition(condition, !on.Contains(condition)));
    }

    private async Task TakeAsync(
        HeroStep step, Action? saved, Func<StepRefusal, string?>? words = null, Action<HeroStepResult>? answered = null)
    {
        var heroId = _heroId;
        var options = NowOptions();
        if (await _now.RunAsync(async () =>
            {
                var result = await source.StepAsync(heroId, step, CancellationToken.None);
                answered?.Invoke(result);
                return (words ?? HeroNowPanelRules.RefusalText)(result.Refusal)
                       ?? (result.FightNotTold ? HeroNowPanelRules.FightNotToldText : null);
            }, options))
        {
            saved?.Invoke();
        }
    }

    // The state is read again after every press, saved or not: a refusal means the page showed something old.
    private UiActionOptions NowOptions()
    {
        var open = _opens;
        var heroId = _heroId;
        return new UiActionOptions(
            HeroNowPanelRules.FailedText, ex => log.LogWarning(ex, "Changing the state of hero {HeroId} failed", heroId))
        {
            After = () => open == _opens ? ReadNowAsync() : Task.CompletedTask,
        };
    }

    /// <summary>The rest without food and drink, for who shows rests; read along with the state.</summary>
    protected virtual Task<HeroRestRead?> ReadUnfedAsync(long heroId, HeroNowRead? read, CancellationToken ct) =>
        Task.FromResult<HeroRestRead?>(null);

    /// <summary>The state was read; <paramref name="fightOver"/> says the hero's fight has just ended.</summary>
    protected virtual void NowTaken(bool fightOver, HeroRestRead? unfed)
    {
    }

    // Never throws: the rest of the page works without the state.
    protected async Task ReadNowAsync(CancellationToken ct = default)
    {
        var heroId = _heroId;
        var open = _opens;
        var ticket = _nowReads.Begin();
        HeroNowRead? read = null;
        HeroRestRead? unfed = null;
        var failed = false;
        var fightRuns = false;
        try
        {
            read = await source.NowAsync(heroId, userId, ct);
            unfed = await ReadUnfedAsync(heroId, read, ct);
            fightRuns = read?.CampaignId is long campaignId && await source.FightRunsAsync(campaignId, userId);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            log.LogWarning(ex, "Hero page: reading the current state of hero {HeroId} failed", heroId);
            read = null; // half a read would offer rests from the wrong list
            failed = true;
        }
        if (open != _opens || !_nowReads.Accept(ticket)) return;
        // The fight is over, so what it refused no longer holds.
        var fightOver = Now?.InFight == true && read?.InFight == false;
        if (fightOver) _now.Clear();
        Now = read;
        NowFailed = failed;
        if (FightRuns && !fightRuns) _mark.Clear(); // "try after the fight" no longer holds
        FightRuns = fightRuns;
        NowTaken(fightOver, unfed);
        NowRead?.Invoke();
    }

    /// <summary>Drops everything about the hero shown before.</summary>
    protected void ForgetNow()
    {
        _now = new();
        _mark = new();
        MarkAsked = false;
        ConditionMenuOpen = false;
        FightRuns = false;
        _nowReads.Supersede();
        Now = null;
        NowFailed = false;
        Amount = "";
        CoinAmount = "";
        CoinKind = Coin.Gold;
        _counter = new();
        _useAmounts.Clear();
        _chargeAmounts.Clear();
        ChargeNotice = null;
        CounterForm = null;
        RemoveAsked = null;
        CancelBoon();
        CloseSpell();
    }

    // ----- counters -------------------------------------------------------------------------------------------------

    /// <summary>The save button of the own counter form.</summary>
    public UiAction CounterAction => _counter;

    /// <summary>The open own counter form, or null.</summary>
    public OwnCounterForm? CounterForm { get; private set; }

    public bool EditedCounterGone => CounterForm is { Id: { } id } && Now is { Now.Features.Counters: var counters }
        && counters.All(c => c.Key != id);

    /// <summary>The own counter whose removal is asked about.</summary>
    public string? RemoveAsked { get; private set; }

    public string UseAmount(string key) => _useAmounts.GetValueOrDefault(key, "");

    public void TypeUseAmount(string key, string text) => _useAmounts[key] = text;

    public Task SpendUseAsync(HeroCounter counter) => UseAsync(counter, n => new HeroStep.SpendUse(counter.Key, n));

    public Task RestoreUseAsync(HeroCounter counter) => UseAsync(counter, n => new HeroStep.RestoreUse(counter.Key, n));

    private Task UseAsync(HeroCounter counter, Func<int, HeroStep> change)
    {
        var key = counter.Key;
        var typed = HeroCounterTexts.TakesAmount(counter) ? UseAmount(key) : "";
        var amount = 1;
        if (typed.Trim().Length > 0 && !Number(typed, 1, HeroStateRules.MaxAmount, out amount))
        {
            return _now.RunAsync(() => Task.FromResult<string?>(HeroNowPanelRules.InvalidAmountText), NowOptions());
        }

        var open = _opens;
        return TakeAsync(
            change(amount),
            () =>
            {
                if (open == _opens && UseAmount(key) == typed) _useAmounts.Remove(key);
            },
            refusal => refusal == StepRefusal.NothingLeft && amount > 1
                ? HeroCounterTexts.NotEnoughText
                : HeroNowPanelRules.RefusalText(refusal));
    }

    private static bool Number(string text, int least, int most, out int number) =>
        int.TryParse(text.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out number)
        && number >= least && number <= most;

    public void OpenCounterForm(string name = "")
    {
        if (_counter.Busy) return;
        _counter.Clear();
        RemoveAsked = null;
        CounterForm = new OwnCounterForm { Name = name };
    }

    public void EditCounter(HeroCounter counter)
    {
        if (_counter.Busy) return;
        _counter.Clear();
        RemoveAsked = null;
        CounterForm = new OwnCounterForm
        {
            Id = counter.Key,
            Name = counter.Name,
            Uses = counter.Max?.ToString(CultureInfo.InvariantCulture) ?? "",
            ShortRest = OwnCounterForm.ChoiceOf(counter.ShortRest),
            ShortNumber = OwnCounterForm.NumberOf(counter.ShortRest),
            LongRest = OwnCounterForm.ChoiceOf(counter.LongRest),
            LongNumber = OwnCounterForm.NumberOf(counter.LongRest),
        };
    }

    public void CloseCounterForm()
    {
        if (_counter.Busy) return;
        _counter.Clear();
        CounterForm = null;
    }

    public async Task SaveCounterAsync()
    {
        if (CounterForm is not { } form) return;
        var heroId = _heroId;
        var open = _opens;
        var options = new UiActionOptions(
            HeroNowPanelRules.FailedText, ex => log.LogWarning(ex, "Saving a counter of hero {HeroId} failed", heroId))
        {
            After = () => open == _opens ? ReadNowAsync() : Task.CompletedTask,
        };
        await _counter.RunAsync(async () =>
        {
            var name = form.Name.Trim();
            if (name.Length is 0 or > FeatureUseRules.MaxOwnName)
                return HeroNowPanelRules.RefusalText(StepRefusal.BadName);
            if (!Number(form.Uses, 1, FeatureUseRules.MaxOwnUses, out var max)
                || Back(form.ShortRest, form.ShortNumber) is not { } shortRest
                || Back(form.LongRest, form.LongNumber) is not { } longRest)
            {
                return HeroCounterTexts.UsesText;
            }

            // A counter someone removed is added again: the form says so before the press.
            var id = EditedCounterGone ? null : form.Id;
            HeroStep step = id is null
                ? new HeroStep.AddOwnCounter(name, max, shortRest, longRest)
                : new HeroStep.ChangeOwnCounter(id, name, max, shortRest, longRest);
            var refusal = (await source.StepAsync(heroId, step, CancellationToken.None)).Refusal;
            if (refusal == StepRefusal.None)
            {
                if (ReferenceEquals(CounterForm, form)) CounterForm = null;
                return null;
            }

            return id is not null && refusal == StepRefusal.NothingLeft
                ? HeroCounterTexts.RemovedText
                : HeroNowPanelRules.RefusalText(refusal);
        }, options);
    }

    private static UsesBack? Back(BackChoice choice, string number) => choice switch
    {
        BackChoice.All => new UsesBack(All: true),
        BackChoice.Number => Number(number, 1, FeatureUseRules.MaxOwnUses, out var n) ? new UsesBack(Number: n) : null,
        _ => new UsesBack(),
    };

    public void AskRemoveCounter(string id)
    {
        _now.Clear();
        RemoveAsked = id;
    }

    public void CancelRemoveCounter() => RemoveAsked = null;

    public Task RemoveCounterAsync(string id)
    {
        if (_now.Busy) return Task.CompletedTask;
        RemoveAsked = null;
        return TakeAsync(
            new HeroStep.RemoveOwnCounter(id), null,
            refusal => refusal == StepRefusal.NothingLeft
                ? HeroCounterTexts.GoneText
                : HeroNowPanelRules.RefusalText(refusal));
    }
}

public enum BackChoice { Nothing, All, Number }

/// <summary>The own counter form as typed. By default a long rest gives all back and a short rest nothing.</summary>
public sealed class OwnCounterForm
{
    /// <summary>The counter being edited; null for a new one.</summary>
    public string? Id { get; init; }

    public string Name { get; set; } = "";
    public string Uses { get; set; } = "";
    public BackChoice ShortRest { get; set; } = BackChoice.Nothing;
    public string ShortNumber { get; set; } = "1";
    public BackChoice LongRest { get; set; } = BackChoice.All;
    public string LongNumber { get; set; } = "1";

    public static BackChoice ChoiceOf(UsesBack back) =>
        back.All ? BackChoice.All : back.Number > 0 ? BackChoice.Number : BackChoice.Nothing;

    public static string NumberOf(UsesBack back) =>
        Math.Max(1, back.Number).ToString(CultureInfo.InvariantCulture);
}