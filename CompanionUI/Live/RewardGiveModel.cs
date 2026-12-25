using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Encounters.Treasure;

namespace DndMcpAICsharpFun.CompanionUI.Live;

/// <summary>Who gets what of one reward while the DM decides. The database judges the give again.</summary>
public sealed class RewardGiveModel
{
    private readonly Dictionary<(long Hero, Coin Coin), int> _coins = [];
    // By the item's position in the reward; an item without an entry goes to nobody.
    private readonly Dictionary<int, long> _holders = [];
    private readonly HashSet<int> _secret = [];
    private readonly HashSet<Coin> _typed = [];

    public RewardGiveModel(RewardOffer offer)
    {
        Offer = offer;
        Propose();
    }

    public RewardOffer Offer { get; private set; }

    /// <summary>The kinds of coin the reward has or a hero still gets, the most worth first.</summary>
    public IReadOnlyList<Coin> Kinds =>
        [.. Enum.GetValues<Coin>().Reverse()
            .Where(c => Offer.Reward.Coins.Of(c) > 0 || Offer.Heroes.Any(h => CoinsOf(h.HeroId, c) > 0))];

    /// <summary>A reload of the reward. What was typed and ticked stays, unless what it was typed about changed.</summary>
    /// <summary>
    /// The reward or its heroes as they are now; what the DM decided stays. A kind of coin the DM typed keeps its numbers,
    /// also when the reward holds less of it now (<see cref="Problem"/> says so); an untouched kind is split anew. A hero
    /// chosen for an item stays with that item, wherever it moved.
    /// </summary>
    public void Update(RewardOffer offer)
    {
        var old = Offer.Reward.Items;
        Offer = offer;
        var here = offer.Heroes.Select(h => h.HeroId).ToHashSet();
        foreach (var key in _coins.Keys.Where(k => !here.Contains(k.Hero)).ToList()) _coins.Remove(key);
        Propose();

        var holders = new Dictionary<int, long>(_holders);
        var secret = _secret.ToHashSet();
        _holders.Clear();
        _secret.Clear();
        foreach (var (now, before) in SameItems(old, offer.Reward.Items))
        {
            if (!holders.TryGetValue(before, out var hero)) continue;
            Give(now, hero);
            SetSecret(now, secret.Contains(before));
        }
    }

    public int CoinsOf(long heroId, Coin coin) => _coins.GetValueOrDefault((heroId, coin));

    public void SetCoins(long heroId, Coin coin, int number)
    {
        _typed.Add(coin);
        _coins[(heroId, coin)] = Math.Clamp(number, 0, Coins.Max);
    }

    /// <summary>What no hero has of the kind; negative when more is handed out than there is.</summary>
    public int Left(Coin coin) => (int)Math.Clamp(
        Offer.Reward.Coins.Of(coin) - Offer.Heroes.Sum(h => (long)CoinsOf(h.HeroId, coin)), int.MinValue, int.MaxValue);

    public string? Problem => Kinds.Any(c => Left(c) < 0)
        ? RewardRefusalText.Of(new RewardGiveResult(RewardRefusal.TooManyCoins))
        : null;

    public long? HolderOf(int item) => _holders.TryGetValue(item, out var hero) ? hero : null;

    /// <summary>Null gives the item to nobody. An open item can't be given: the exact one is picked first.</summary>
    public void Give(int item, long? heroId)
    {
        if (heroId is { } hero && Offer.Reward.Items[item].Known && Offer.Heroes.Any(h => h.HeroId == hero))
        {
            _holders[item] = hero;
            return;
        }

        _holders.Remove(item);
        _secret.Remove(item);
    }

    public bool IsSecret(int item) => _secret.Contains(item);

    public void SetSecret(int item, bool secret)
    {
        if (secret && _holders.ContainsKey(item)) _secret.Add(item);
        else _secret.Remove(item);
    }

    /// <summary>What to ask before the give: what no hero gets, or that nobody gets anything. Null when all is handed out.</summary>
    public string? Confirmation
    {
        get
        {
            if (_holders.Count == 0 && Kinds.All(c => Left(c) == Offer.Reward.Coins.Of(c)))
                return "Nothing is given to anyone. The reward is still marked as given.";

            var left = new Coins();
            foreach (var coin in Kinds) left = left.With(coin, Math.Max(0, Left(coin)));
            var names = Offer.Reward.Items.Where((_, i) => !_holders.ContainsKey(i)).Select(i => i.Name).ToList();
            if (left != new Coins()) names.Insert(0, RewardLog.Text(left));
            return names.Count == 0 ? null : $"Nobody gets {string.Join(", ", names)}.";
        }
    }

    public IReadOnlyList<HeroShare> Shares() =>
    [
        .. Offer.Heroes.Select(h => new HeroShare(
            h.HeroId,
            Kinds.Aggregate(new Coins(), (sum, c) => sum.With(c, CoinsOf(h.HeroId, c))),
            [.. _holders.Where(x => x.Value == h.HeroId).Select(x => x.Key).Order()],
            [.. _holders.Where(x => x.Value == h.HeroId && _secret.Contains(x.Key)).Select(x => x.Key).Order()])),
    ];

    // The proposed split, for the kinds the DM hasn't typed.
    private void Propose()
    {
        foreach (var (hero, share) in Offer.Heroes.Zip(Offer.Split))
        {
            foreach (var coin in Enum.GetValues<Coin>().Where(c => !_typed.Contains(c)))
                _coins[(hero.HeroId, coin)] = share.Of(coin);
        }
    }

    /// <summary>
    /// Which item of the new list is which of the old: first the longest run of names in the same order (so equal items
    /// keep their order), then those that moved. An item without a pair is new.
    /// </summary>
    private static IEnumerable<(int Now, int Before)> SameItems(
        IReadOnlyList<RewardItem> before, IReadOnlyList<RewardItem> now)
    {
        var run = new int[before.Count + 1, now.Count + 1];
        for (var i = 1; i <= before.Count; i++)
        {
            for (var j = 1; j <= now.Count; j++)
            {
                run[i, j] = before[i - 1].Name == now[j - 1].Name
                    ? run[i - 1, j - 1] + 1
                    : Math.Max(run[i - 1, j], run[i, j - 1]);
            }
        }

        var pairs = new Dictionary<int, int>(); // new position to old
        for (int i = before.Count, j = now.Count; i > 0 && j > 0;)
        {
            if (before[i - 1].Name == now[j - 1].Name) pairs[--j] = --i;
            else if (run[i - 1, j] >= run[i, j - 1]) i--;
            else j--;
        }

        var free = Enumerable.Range(0, before.Count).Except(pairs.Values).ToList();
        for (var j = 0; j < now.Count; j++)
        {
            if (pairs.ContainsKey(j)) continue;
            var at = free.FindIndex(i => before[i].Name == now[j].Name);
            if (at < 0) continue;
            pairs[j] = free[at];
            free.RemoveAt(at);
        }

        return pairs.Select(p => (p.Key, p.Value));
    }
}