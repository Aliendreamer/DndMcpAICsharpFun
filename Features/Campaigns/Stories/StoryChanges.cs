using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.State;
using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Features.Encounters.Treasure;

namespace DndMcpAICsharpFun.Features.Campaigns.Stories;

/// <summary>What one hero is before the story. <paramref name="ChangedOn"/>: the browser's day of State.UpdatedAt.</summary>
public sealed record StoryHeroNow(long Id, string Name, CharacterSheet Sheet, HeroState State, HeroBooks Books,
    HeroStanding Standing, bool InFight, DateOnly ChangedOn);

/// <summary>One change of one hero. <paramref name="Key"/> is stable for the text (line and hero).</summary>
public sealed record StoryHeroChange(string Key, int Line, long HeroId, StoryChange Change);

public sealed record StoryChangeRow(StoryHeroChange Of, string Before, string After, bool Ticked, string? Problem, string? Notice);

public sealed record StoryHeroResult(long HeroId, DateTime Stamp, HeroState Next, IReadOnlyList<StoryItem> Items, int Xp, Coins Coins);

/// <summary>
/// Applies a story's changes to the heroes as they are, one after the other, by the rules of the hero page. Pure: a change
/// that can't be made is named and left out, and so is one that is not ticked.
/// </summary>
public static class StoryChanges
{
    private const string Former = "This hero is a former one.";
    private const string Dead = "This hero is dead.";
    private const string InFight = "This hero is in a fight.";
    private const string Unreadable = "This hero's sheet can't be read.";
    private const string ChangedSince = "Changed since the story's day.";
    private const string BadAmount = "That amount can't be used.";
    private const string AlreadyFull = "Already at full hit points.";
    private const string PurseFull = "The purse can't hold that many coins.";
    private const string NoExperience = "That is less than 1 experience point.";
    private const string TooMuchExperience = "One story gives at most 1,000,000 experience points.";
    private const string TooManyItems = "One story gives a hero at most 50 item lines.";

    /// <summary>The order money is written in.</summary>
    private static readonly (Coin Coin, string Word)[] Money =
        [(Coin.Platinum, "pp"), (Coin.Gold, "gp"), (Coin.Electrum, "ep"), (Coin.Silver, "sp"), (Coin.Copper, "cp")];

    public static (IReadOnlyList<StoryChangeRow> Rows, IReadOnlyList<StoryHeroResult> Results) Work(
        IReadOnlyList<StoryHeroChange> changes, IReadOnlyList<StoryHeroNow> heroes, DateOnly storyDay,
        IReadOnlyDictionary<string, bool> ticks, ItemNames names)
    {
        var byId = heroes.ToDictionary(h => h.Id);
        var made = new Dictionary<long, Running>();
        var rows = new List<StoryChangeRow>(changes.Count);
        foreach (var of in changes.OrderBy(c => c.Line))
        {
            var hero = byId[of.HeroId];
            if (Refused(hero) is { } refused)
            {
                rows.Add(new StoryChangeRow(of, "", "", false, refused, null));
                continue;
            }

            var now = made.GetValueOrDefault(hero.Id) ?? new Running(hero.State, [], 0, new Coins());
            var step = Make(hero, now, of.Change, names);
            var changed = hero.ChangedOn >= storyDay;
            var ticked = step.Next is not null
                && (ticks.TryGetValue(of.Key, out var tick) ? tick : !changed && step.Unknown is null);
            if (ticked) made[hero.Id] = step.Next!;

            var notice = string.Join(" ", new[] { changed ? ChangedSince : null, step.Unknown }.OfType<string>());
            rows.Add(new StoryChangeRow(
                of, step.Before, step.After, ticked, step.Problem, notice.Length > 0 ? notice : null));
        }

        var results = made.Select(m => new StoryHeroResult(
            m.Key, byId[m.Key].State.UpdatedAt, m.Value.State, m.Value.Items, m.Value.Xp, m.Value.Coins)).ToList();
        return (rows, results);
    }

    /// <summary>What each hero gets of a shared amount, rounded down.</summary>
    public static int Share(int total, int heroes) => heroes > 0 ? total / heroes : 0;

    /// <summary>A written item name as the books write it. <c>Problem</c>: the books leave it open ("+1 Weapon"), so the
    /// exact item is asked for; <c>Known</c> false without a problem is kept as written.</summary>
    internal static (string Name, bool Known, string? Problem) Named(string written, ItemNames names)
    {
        var item = TreasureRules.Item(written, names);
        if (item.Known) return (item.Name, true, null);
        if (TreasureRules.Open(written, names) is not null)
            return (written, false, $"Name the exact item instead of {written}.");
        return names.Catalog.TryGetValue(written, out var book) ? (book, true, null) : (written, false, null);
    }

    /// <summary>What a hero has and gets after the changes taken so far.</summary>
    private sealed record Running(HeroState State, IReadOnlyList<StoryItem> Items, int Xp, Coins Coins);

    /// <summary>One change tried on what the hero has: <paramref name="Next"/> null when it can't be made.
    /// <paramref name="Unknown"/> names items the books don't know.</summary>
    private sealed record Step(string Before, string After, Running? Next, string? Problem, string? Unknown = null);

    private static string? Refused(StoryHeroNow hero) => hero.Standing switch
    {
        HeroStanding.Former => Former,
        HeroStanding.Dead => Dead,
        HeroStanding.Active when hero.InFight => InFight,
        HeroStanding.Active => hero.Sheet.Unreadable ? Unreadable : null,
        _ => throw new ArgumentOutOfRangeException(nameof(hero), hero.Standing, "Unknown standing."),
    };

    private static Step Make(StoryHeroNow hero, Running now, StoryChange change, ItemNames names) => change switch
    {
        StoryChange.Hp c => Hp(hero, now, c),
        StoryChange.Slots c => Repeat(
            hero, now, new HeroStep.SpendSlot(c.SlotLevel), c.Count, read => Slots(read, c.SlotLevel),
            $"Not enough level {c.SlotLevel} slots left."),
        StoryChange.PactSlots c => Repeat(
            hero, now, new HeroStep.SpendPactSlot(), c.Count,
            read => $"{read.Pact?.Left ?? 0} of {read.Pact?.Total ?? 0} Pact Magic slots",
            "Not enough Pact Magic slots left."),
        StoryChange.HitDice c => Repeat(
            hero, now, new HeroStep.SpendHitDie(c.Size), c.Count, read => HitDice(read, c.Size),
            $"Not enough d{c.Size} Hit Dice left."),
        StoryChange.Uses c => Uses(hero, now, c),
        StoryChange.Experience c => Experience(hero, now, c.Amount),
        StoryChange.Treasure c => Treasure(hero, now, c, names),
        StoryChange.Fight c => Fight(hero, now, c),
    };

    /// <summary>The steps one after the other, as one change; a heal at full hit points changes nothing.</summary>
    private static Step Fight(StoryHeroNow hero, Running now, StoryChange.Fight change)
    {
        var before = HitPoints(Read(hero, now.State));
        var run = now;
        foreach (var step in change.Steps)
        {
            var made = Hp(hero, run, step.Kind switch
            {
                FightLineKind.Hurt => new StoryChange.Hp(-step.Amount, Sets: false),
                FightLineKind.Healed => new StoryChange.Hp(step.Amount, Sets: false),
                // A fall takes the temporary hit points too.
                FightLineKind.Down => new StoryChange.Hp(0, Sets: true),
                _ => throw new ArgumentOutOfRangeException(nameof(change), step.Kind, "Not a change of hit points."),
            });
            if (made.Next is { } next) run = next;
            else if (made.Problem != AlreadyFull) return new(before, "", null, made.Problem);
        }

        return new(before, HitPoints(Read(hero, run.State)), run, null);
    }

    private static HeroNow Read(StoryHeroNow hero, HeroState state) => HeroStateRules.Read(hero.Sheet, state, hero.Books);

    private static (HeroState Next, StepRefusal Refusal) Apply(StoryHeroNow hero, HeroState state, HeroStep step) =>
        HeroStateRules.Apply(hero.Sheet, state, step, hero.Books);

    private static Step Hp(StoryHeroNow hero, Running now, StoryChange.Hp change)
    {
        var read = Read(hero, now.State);
        var before = HitPoints(read);
        var state = now.State;
        var refusal = StepRefusal.None;
        if (!change.Sets)
        {
            (state, refusal) = Apply(
                hero, state, change.Amount < 0 ? new HeroStep.Damage(-change.Amount) : new HeroStep.Heal(change.Amount));
        }
        else
        {
            if (change.Amount > read.MaxHp) return new(before, "", null, $"The maximum is {read.MaxHp} hit points.");
            // Damage as large as the temporary hit points takes just them.
            if (read.TempHp > 0) (state, refusal) = Apply(hero, state, new HeroStep.Damage(read.TempHp));
            var more = change.Amount - Read(hero, state).CurrentHp;
            if (refusal == StepRefusal.None && more != 0)
                (state, refusal) = Apply(hero, state, more < 0 ? new HeroStep.Damage(-more) : new HeroStep.Heal(more));
        }

        return refusal == StepRefusal.None
            ? new(before, HitPoints(Read(hero, state)), now with { State = state }, null)
            : new(before, "", null, refusal == StepRefusal.AlreadyFull ? AlreadyFull : BadAmount);
    }

    /// <summary>One step taken <paramref name="count"/> times, all or none.</summary>
    private static Step Repeat(
        StoryHeroNow hero, Running now, HeroStep step, int count, Func<HeroNow, string> words, string notEnough)
    {
        var before = words(Read(hero, now.State));
        var state = now.State;
        // The first refusal ends it, so a huge count costs nothing.
        for (var i = 0; i < count; i++)
        {
            (state, var refusal) = Apply(hero, state, step);
            if (refusal != StepRefusal.None) return new(before, "", null, notEnough);
        }

        return new(before, words(Read(hero, state)), now with { State = state }, null);
    }

    private static Step Uses(StoryHeroNow hero, Running now, StoryChange.Uses change)
    {
        var name = change.Name.Trim();
        var read = Read(hero, now.State);
        var named = read.Features.Counters.Where(c => Same(c.Name, name)).ToList();
        if (named.Count > 1) return new("", "", null, $"More than one counter is named {name}.");
        if (named.Count == 0)
        {
            // A charged item's last charge rolls a d20 on the hero page.
            return new("", "", null, read.Items.Any(i => Same(i.Name, name))
                ? $"Count the charges of {name} on the hero page."
                : $"No counter is named {name}.");
        }

        var key = named[0].Key;
        var before = Counter(named[0]);
        var (state, refusal) = Apply(hero, now.State, new HeroStep.SpendUse(key, change.Count));
        return refusal switch
        {
            StepRefusal.None => new(
                before, Counter(Read(hero, state).Features.Counters.Single(c => c.Key == key)),
                now with { State = state }, null),
            StepRefusal.NothingLeft => new(before, "", null, $"Not enough uses of {named[0].Name} left."),
            _ => new(before, "", null, BadAmount),
        };
    }

    private static Step Experience(StoryHeroNow hero, Running now, int amount)
    {
        var before = $"{hero.Sheet.ExperiencePoints + now.Xp} XP";
        if (amount < 1) return new(before, "", null, NoExperience);
        if (amount > StoryHeads.MaxExperience - now.Xp) return new(before, "", null, TooMuchExperience);
        return new(
            before, $"{hero.Sheet.ExperiencePoints + now.Xp + amount} XP", now with { Xp = now.Xp + amount }, null);
    }

    private static Step Treasure(StoryHeroNow hero, Running now, StoryChange.Treasure change, ItemNames names)
    {
        var gold = change.Coins.Total > 0;
        var before = gold ? Purse(now.State.Coins) : "";
        var items = new List<StoryItem>(change.Items.Count);
        var unknown = new List<string>();
        foreach (var item in change.Items)
        {
            var (name, known, problem) = Named(item.Name, names);
            if (problem is not null) return new(before, "", null, problem);
            if (!known) unknown.Add(name);
            items.Add(item with { Name = name });
        }

        if (now.Items.Count + items.Count > StoryHeads.MaxItems) return new(before, "", null, TooManyItems);

        var state = now.State;
        var coins = now.Coins;
        foreach (var (coin, _) in Money)
        {
            var amount = change.Coins.Of(coin);
            if (amount == 0) continue;
            (state, var refusal) = Apply(hero, state, new HeroStep.AddCoins(coin, amount));
            if (refusal != StepRefusal.None) return new(before, "", null, PurseFull);
            coins = coins.With(coin, coins.Of(coin) + amount);
        }

        var after = string.Join(", ", items
            .Select(i => i.Name + (i.Quantity > 1 ? $" x{i.Quantity}" : "") + (i.Secret ? " (secret)" : ""))
            .Prepend(gold ? Purse(state.Coins) : "")
            .Where(part => part.Length > 0));
        return new(
            before, after, new Running(state, [.. now.Items, .. items], now.Xp, coins), null,
            unknown.Count > 0 ? $"Not in the books: {string.Join(", ", unknown)}." : null);
    }

    private static bool Same(string written, string name) =>
        string.Equals(written.Trim(), name, StringComparison.OrdinalIgnoreCase);

    private static string HitPoints(HeroNow read) =>
        $"{read.CurrentHp} of {read.MaxHp} HP" + (read.TempHp > 0 ? $", {read.TempHp} temporary" : "");

    private static string Slots(HeroNow read, int level)
    {
        var slots = read.Slots.FirstOrDefault(s => s.SlotLevel == level);
        return $"{slots?.Left ?? 0} of {slots?.Total ?? 0} level {level} slots";
    }

    private static string HitDice(HeroNow read, int size)
    {
        var dice = read.HitDice.FirstOrDefault(d => d.Size == size);
        return $"{dice?.Left ?? 0} of {dice?.Total ?? 0} d{size} Hit Dice";
    }

    private static string Counter(HeroCounter counter) =>
        counter.Max is { } max ? $"{counter.Left} of {max} {counter.Name}" : $"unlimited {counter.Name}";

    private static string Purse(Coins coins)
    {
        var words = string.Join(", ", Money.Where(m => coins.Of(m.Coin) > 0).Select(m => $"{coins.Of(m.Coin)} {m.Word}"));
        return words.Length > 0 ? words : "no coins";
    }
}