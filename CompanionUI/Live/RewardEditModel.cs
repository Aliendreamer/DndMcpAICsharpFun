using DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Dice;
using DndMcpAICsharpFun.Features.Encounters;
using DndMcpAICsharpFun.Features.Encounters.Treasure;
using DndMcpAICsharpFun.Features.Equipment;

namespace DndMcpAICsharpFun.CompanionUI.Live;

/// <summary>
/// One encounter's reward while the DM looks at it and changes it. It is told the monsters and the edition, and knows
/// nothing of where they come from. A reward the DM didn't change is rolled again when they change.
/// </summary>
public sealed class RewardEditModel(
    ITreasureSource treasure, IEquipmentCatalog catalog, IRandomSource random, ILogger log)
{
    public const string RollFailedText = "The reward couldn't be rolled. Try again.";
    public const string KeptText = "No new reward could be rolled. The saved one is kept.";

    private readonly RewardItemPicker _picker = new(treasure, catalog, log);
    // The encounter loaded has a stored reward, which a save without one leaves in place.
    private bool _stored;

    private IReadOnlyList<EncounterMonster> _monsters = [];
    private DndVersion _edition = DndVersion.Edition2014;
    private string? _key;
    // False after loading an encounter that has no reward: then only a press rolls one.
    private bool _auto = true;
    // Bumped by every change that makes an older roll or item list useless.
    private int _version;
    private int _rolling = -1;

    /// <summary>Null when nothing is rolled: no monsters, no tables, or a saved encounter that never had one.</summary>
    public EncounterReward? Reward { get; private set; }
    public RewardKind Kind { get; private set; } = RewardKind.Individual;
    /// <summary>The theme of a 2024 hoard's items; null is any.</summary>
    public TreasureTheme? Theme { get; private set; }
    public DndVersion Edition => _edition;
    public bool HasMonsters => _monsters.Count > 0;
    public bool Pending => _rolling == _version;
    /// <summary>Why nothing was rolled, or why the items couldn't be read.</summary>
    public string? Problem { get; private set; }
    public bool ForOtherMonsters => !Pending && Reward is { ForMonsters: { } rolled } && _key is not null && rolled != _key;
    /// <summary>Nothing new could be rolled, so a save leaves the stored reward as it was.</summary>
    public bool SavedOneKept => _stored && ToSave is null && !Pending && Problem is not null;

    /// <summary>What a save should carry; null keeps what is stored.</summary>
    public EncounterReward? ToSave => Reward is { IsUnreadable: false } ? Reward : null;

    /// <summary>The item list while the DM picks one.</summary>
    public HeroGiftForm? Picker => _picker.Form;
    public RewardItemPicker ItemPicker => _picker;

    public Task SetMonstersAsync(DndVersion edition, IReadOnlyList<EncounterMonster> monsters, CancellationToken ct)
    {
        var key = TreasureRules.Key(edition, monsters);
        if (edition != _edition) ClosePicker();
        _edition = edition;
        _monsters = [.. monsters];
        if (key == _key) return Task.CompletedTask;
        _key = key;
        // An edit stays; but a roll still running was asked for other monsters.
        return !_auto || Kind == RewardKind.None || (Reward is { Edited: true } && !Pending)
            ? Task.CompletedTask
            : RollAsync(ct);
    }

    /// <summary>A saved encounter's reward, shown as it is.</summary>
    public void Load(EncounterReward? reward, DndVersion edition, IReadOnlyList<EncounterMonster> monsters)
    {
        Reset();
        _edition = edition;
        _monsters = [.. monsters];
        _key = TreasureRules.Key(edition, monsters);
        Reward = reward;
        _stored = reward is not null;
        _auto = reward is { IsUnreadable: false };
        if (reward is { IsUnreadable: false }) Kind = reward.Kind;
    }

    /// <summary>The builder is no longer tied to a saved encounter, so a save keeps no stored reward.</summary>
    public void Detach() => _stored = false;

    /// <summary>The builder is emptied: nothing of the reward on the page is left. A saved encounter stays tied to it
    /// (Update still works after Clear and Fill), and so does its stored reward.</summary>
    public void Reset()
    {
        _version++;
        _monsters = [];
        _key = null;
        _auto = true;
        Reward = null;
        Kind = RewardKind.Individual;
        Theme = null;
        Problem = null;
        ClosePicker();
    }

    public Task SetKindAsync(RewardKind kind, CancellationToken ct)
    {
        Kind = kind;
        return RollAsync(ct);
    }

    public Task SetThemeAsync(TreasureTheme? theme, CancellationToken ct)
    {
        Theme = theme;
        return RollAsync(ct);
    }

    /// <summary>Rolls anew, over any edit.</summary>
    public async Task RollAsync(CancellationToken ct)
    {
        var version = ++_version;
        _auto = true;
        Problem = null;
        ClosePicker();
        if (Kind == RewardKind.None || _monsters.Count == 0)
        {
            Reward = Kind == RewardKind.None ? EncounterReward.Empty : null;
            return;
        }

        var (edition, kind, theme, monsters) = (_edition, Kind, Theme, _monsters);
        _rolling = version;
        try
        {
            var book = await treasure.GetAsync(ct);
            var names = ItemNames.Of(await catalog.GetAsync(edition, ct), book, edition);
            if (version != _version) return;
            (Reward, Problem) = TreasureRules.Roll(book, edition, kind, theme, monsters, names, random);
        }
        // Only the page's own cancellation is silent; a store that timed out is a failure like any other.
        catch (Exception ex) when (ex is not OperationCanceledException || !ct.IsCancellationRequested)
        {
            log.LogWarning(ex, "Rolling an encounter's reward failed");
            if (version != _version) return;
            Reward = null;
            Problem = RollFailedText;
        }
        finally
        {
            if (_rolling == version) _rolling = -1;
        }
    }

    public void SetCoins(Coin coin, int number) =>
        Edit(r => r with { Coins = r.Coins.With(coin, Math.Clamp(number, 0, Coins.Max)) });

    public void RemoveValuable(int at) => Edit(r => r with { Valuables = [.. r.Valuables.Where((_, i) => i != at)] });

    public void RemoveItem(int at)
    {
        ClosePicker(); // the lines move
        Edit(r => r with { Items = [.. r.Items.Where((_, i) => i != at)] });
    }

    public async Task OpenPickerAsync(int? at, CancellationToken ct)
    {
        Problem = null;
        var line = at is { } index ? Reward?.Items.ElementAtOrDefault(index) : null;
        if (await _picker.OpenAsync(at, line?.Name, _edition, ct) is { } problem) Problem = problem;
    }

    public void TakePicked()
    {
        if (_picker.Form?.Item is not { } name) return;
        var item = new RewardItem(name, true);
        var at = _picker.At;
        Edit(r => r with
        {
            Items = at is null ? [.. r.Items, item] : [.. r.Items.Select((old, i) => i == at ? item : old)],
        });
        ClosePicker();
    }

    public void ClosePicker() => _picker.Close();

    private void Edit(Func<EncounterReward, EncounterReward> change)
    {
        if (Reward is not { IsUnreadable: false } reward || Pending) return;
        Reward = change(reward) with { Edited = true };
    }
}