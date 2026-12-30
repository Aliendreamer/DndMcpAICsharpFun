using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Cosmere;
using DndMcpAICsharpFun.Features.Cosmere.Heroes;

namespace DndMcpAICsharpFun.CompanionUI.Pages.Cosmere;

/// <param name="Closed">Why it can't be chosen; empty when it can.</param>
public sealed record HeroChoice(string Id, string Name, string Group, IReadOnlyList<string> Closed);

/// <summary>An expertise a talent lets the player choose.</summary>
public sealed record TalentExpertise(string Talent, string TalentName, int Index, ExpertiseGain Gain, CosmereExpertise? Chosen);

/// <summary>A power a talent lets the player choose.</summary>
public sealed record PowerChoice(IReadOnlyList<string> From, int Slot, string? Chosen);

/// <summary>The choices of a new hero, kept so that each change leaves only what still fits. No Blazor types.</summary>
public sealed class NewHeroModel
{
    private readonly int? _era;
    private readonly Dictionary<(string Talent, int Index), CosmereExpertise> _talentExpertises = [];
    private readonly List<string> _powers = [];
    private string? _bonus;
    private bool _agreed;

    public NewHeroModel(HeroRulebook book, int? era)
    {
        (Book, _era) = (book, era);
        Ancestries = [.. book.Rules.Ancestries.Select(a => book.Records[a.Record]).Where(InEra)];
        Kits = Of(HeroRecords.Kit);
        Weapons = Of(HeroRecords.Weapon);
        Cultures = [.. Of(HeroRecords.Culture).Select(r => r.Name)];
        Refresh();
    }

    public HeroRulebook Book { get; }
    public CosmereSheet Sheet { get; private set; } = new();
    public WorkedSheet Worked { get; private set; } = default!;
    public HeroAllowance Allowed { get; private set; } = default!;
    public SheetAnswer Answer { get; private set; } = default!;

    public IReadOnlyList<CosmereRecord> Ancestries { get; }
    public IReadOnlyList<CosmereRecord> Kits { get; }
    public IReadOnlyList<CosmereRecord> Weapons { get; }
    public IReadOnlyList<string> Cultures { get; }
    public IReadOnlyList<HeroChoice> Paths { get; private set; } = [];
    public IReadOnlyList<HeroChoice> BonusTalents { get; private set; } = [];
    public IReadOnlyList<TalentExpertise> TalentExpertises { get; private set; } = [];
    public IReadOnlyList<PowerChoice> Powers { get; private set; } = [];
    public KitContent? Kit { get; private set; }

    public HeroAncestry? Ancestry => Book.Rules.Ancestries.FirstOrDefault(a => a.Record == Sheet.Ancestry);
    public CosmereRecord? Bonus => Book.Records.GetValueOrDefault(_bonus ?? "");
    public HeroPath? Path => Book.Rules.Paths.FirstOrDefault(p => p.Name == Sheet.StartingPath);
    public IReadOnlyList<string> AskGm { get; private set; } = [];
    public bool Agreed => _agreed;

    public int PointsLeft => Allowed.AttributePoints - Sheet.Attributes.Values.Sum();
    public int RanksLeft => Allowed.SkillRanks - Sheet.SkillRanks.Values.Sum();

    public int Points(CosmereAttribute attribute) => Sheet.Attributes.GetValueOrDefault(attribute);
    public int Ranks(string skill) => Sheet.SkillRanks.GetValueOrDefault(skill);

    public void SetAncestry(string? id)
    {
        if (id != Sheet.Ancestry) _bonus = null;
        Change(Sheet with { Ancestry = Ancestries.Any(a => a.Id == id) ? id! : "", Gifts = [] });
        // Another ancestry may have fewer points or lower limits.
        foreach (var attribute in Enum.GetValues<CosmereAttribute>()) SetPoints(attribute, Points(attribute));
    }

    public void SetGift(string? id) => Change(Sheet with { Gifts = string.IsNullOrEmpty(id) ? [] : [id] });

    public void SetPath(string? name)
    {
        var ranks = Sheet.SkillRanks.ToDictionary();
        if (Path?.StartingSkill is { } old && ranks.TryGetValue(old, out var had)) Put(ranks, old, had - 1);
        _powers.Clear();
        Change(Sheet with { StartingPath = Paths.Any(p => p.Id == name && p.Closed.Count == 0) ? name! : "" });
        if (Path?.StartingSkill is { } skill)
        {
            var highest = Book.Levels[1].HighestRank;
            Put(ranks, skill, Math.Min(highest, ranks.GetValueOrDefault(skill) + 1));
        }

        Change(Sheet with { SkillRanks = ranks });
    }

    /// <summary>Keeps within what is left and the most one attribute gets.</summary>
    public void SetPoints(CosmereAttribute attribute, int points)
    {
        points = Math.Clamp(points, 0, Math.Max(0, Math.Min(SheetCheck.Highest(Sheet, Book, attribute), Points(attribute) + PointsLeft)));
        var all = Sheet.Attributes.ToDictionary();
        Put(all, attribute, points);
        Change(Sheet with { Attributes = all });
    }

    /// <summary>Keeps within what is left, the highest rank, and the path's own rank.</summary>
    public void SetRanks(string skill, int ranks)
    {
        var lowest = Path?.StartingSkill == skill ? 1 : 0;
        ranks = Math.Clamp(ranks, lowest, Math.Max(lowest, Math.Min(Book.Levels[1].HighestRank, Ranks(skill) + RanksLeft)));
        var all = Sheet.SkillRanks.ToDictionary();
        Put(all, skill, ranks);
        Change(Sheet with { SkillRanks = all });
    }

    public void SetBonus(string? id)
    {
        (_bonus, _agreed) = (string.IsNullOrEmpty(id) ? null : id, false);
        Change(Sheet);
    }

    public void SetAgreed(bool agreed)
    {
        _agreed = agreed;
        Change(Sheet);
    }

    public void SetTalentExpertise(TalentExpertise choice, ExpertiseKind kind, string? name)
    {
        if (string.IsNullOrWhiteSpace(name)) _talentExpertises.Remove((choice.Talent, choice.Index));
        else _talentExpertises[(choice.Talent, choice.Index)] = new CosmereExpertise(kind, name.Trim());
        Change(Sheet);
    }

    public void SetPower(PowerChoice choice, string? name)
    {
        if (choice.Chosen is { } old) _powers.Remove(old);
        if (!string.IsNullOrEmpty(name) && choice.From.Contains(name) && !_powers.Contains(name)) _powers.Add(name);
        Change(Sheet);
    }

    /// <summary>False when it has no name or is there already.</summary>
    public bool AddExpertise(ExpertiseKind kind, string? name)
    {
        name = name?.Trim() ?? "";
        if (name.Length == 0 || Worked.Expertises.Any(e => string.Equals(e.Name, name, StringComparison.OrdinalIgnoreCase))) return false;
        Change(Sheet with { Expertises = [.. Sheet.Expertises, new(kind, name)] });
        return true;
    }

    public void RemoveExpertise(CosmereExpertise expertise) =>
        Change(Sheet with { Expertises = [.. Sheet.Expertises.Where(e => e != expertise)] });

    public void SetKit(string? id)
    {
        // What the last kit gave goes with it.
        if (Kit?.Expertise is { } given) Sheet = Sheet with { Expertises = [.. Sheet.Expertises.Where(e => e.Name != given)] };
        var kit = Kits.FirstOrDefault(k => k.Id == id);
        Kit = kit is null ? null : StartingKits.Read(kit, Book, _era);
        Change(Sheet with { Kit = kit?.Id, Equipment = [] });
        if (Kit?.Expertise is { } gives) AddExpertise(ExpertiseKind.Utility, gives);
    }

    public void AddWeapon(string? id)
    {
        if (Weapons.FirstOrDefault(w => w.Id == id) is { } weapon)
            Change(Sheet with { Equipment = [.. Sheet.Equipment, new CosmereItem(weapon.Name, RecordId: weapon.Id)] });
    }

    public void RemoveWeapon(int index) => Change(Sheet with { Equipment = [.. Sheet.Equipment.Where((_, i) => i != index)] });

    public void SetStory(string purpose, string obstacle, string goals, string connections) => Sheet = Sheet with
    {
        Purpose = purpose.Trim(),
        Obstacle = obstacle.Trim(),
        Connections = connections.Trim(),
        Goals = [.. goals.Split('\n', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries).Select(g => new CosmereGoal(g, 0))],
    };

    private void Change(CosmereSheet sheet)
    {
        Sheet = sheet;
        Refresh();
    }

    private void Refresh()
    {
        Sheet = Sheet with { Talents = [.. Fixed().Select(id => Taken(id, agreed: false))], Powers = [] };
        var rules = new TalentRules(Sheet, Book, _era);
        Paths = [.. Book.Rules.Paths.Where(p => p.CanStart && InEra(Book.Records[p.KeyTalent])).Select(p =>
            new HeroChoice(p.Name, p.Name, p.Kind.ToString(), WithoutPath().Judge(Book.Records[p.KeyTalent]).Missing))];
        // The ancestry can close the path that was chosen before it.
        if (Paths.All(p => p.Id != Sheet.StartingPath || p.Closed.Count > 0) && Sheet.StartingPath.Length > 0)
        {
            SetPath(null);
            return;
        }

        var from = BonusTrees();
        BonusTalents =
        [
            .. Book.Records.Values.Where(r => r.Kind == HeroRecords.Talent && from.Contains(r.Tree()) && InEra(r))
                .Select(r => (Record: r, Answer: rules.Judge(r))).Where(x => x.Answer.Free)
                .Select(x => new HeroChoice(x.Record.Id, x.Record.Name, x.Record.Tree(), [])),
        ];
        if (BonusTalents.All(t => t.Id != _bonus)) (_bonus, _agreed) = (null, false);
        AskGm = Bonus is { } bonus ? rules.Judge(bonus).AskGm : [];
        if (_bonus is { } id) Sheet = Sheet with { Talents = [.. Sheet.Talents, Taken(id, _agreed)] };

        var gains = CosmereSheetRules.Active(Sheet, Book.Rules).SelectMany(e => e.Powers ?? []).Where(g => g.Choose is not null).ToList();
        _powers.RemoveAll(p => !gains.Any(g => g.Of.Contains(p)));
        Sheet = Sheet with { Powers = [.. _powers.Select(p => new CosmerePower(p))] };
        Powers =
        [
            .. gains.SelectMany(g =>
            {
                List<string> chosen = [.. _powers.Where(g.Of.Contains)];
                List<string> open = [.. g.Of.Where(p => SheetCheck.InEra(Book, p, _era))];
                return Enumerable.Range(0, g.Choose!.Value).Select(i => new PowerChoice(open, i, chosen.ElementAtOrDefault(i)));
            }),
        ];

        TalentExpertises =
        [
            .. Sheet.Talents.SelectMany(t => SheetCheck.Choices(Book, t.Id).Select((gain, i) =>
                new TalentExpertise(t.Id, Book.Records[t.Id].Name, i, gain, _talentExpertises.GetValueOrDefault((t.Id, i))))),
        ];
        (Worked, Allowed, Answer) = (CosmereSheetRules.Work(Sheet, Book), SheetCheck.Allowed(Sheet, Book), SheetCheck.Of(Sheet, Book, _era));
    }

    // The first talent of the path and those every hero of the ancestry has.
    private IEnumerable<string> Fixed() => [.. Path is { } path ? [path.KeyTalent] : Array.Empty<string>(), .. Ancestry?.Talents ?? []];

    private TalentRules WithoutPath() => new(Sheet with { Talents = [.. (Ancestry?.Talents ?? []).Select(id => Taken(id, false))] }, Book, _era);

    private TakenTalent Taken(string id, bool agreed)
    {
        var chosen = SheetCheck.Choices(Book, id).Select((_, i) => _talentExpertises.GetValueOrDefault((id, i))).OfType<CosmereExpertise>().ToList();
        return new TakenTalent(id, 1, chosen.Count > 0 ? chosen : null, agreed);
    }

    private HashSet<string> BonusTrees()
    {
        var bonus = (Ancestry?.Bonus ?? []).Where(b => b.Levels.Contains(1)).ToList();
        var trees = new HashSet<string>(StringComparer.Ordinal);
        if (bonus.Any(b => b.FromOwnTree) && Ancestry?.Tree is { } own) trees.Add(own);
        if (bonus.Any(b => b.FromHeroicPaths))
            trees.UnionWith(Book.Rules.Paths.Where(p => p.Kind == PathKind.Heroic).SelectMany(p => p.Trees));
        return trees;
    }

    private bool InEra(CosmereRecord record) => _era is null || record.Era() is not { } era || era == _era;

    private IReadOnlyList<CosmereRecord> Of(string kind) =>
        [.. Book.Records.Values.Where(r => r.Kind == kind && InEra(r)).OrderBy(r => r.Name, StringComparer.OrdinalIgnoreCase)];

    private static void Put<T>(Dictionary<T, int> all, T what, int count) where T : notnull
    {
        if (count > 0) all[what] = count;
        else all.Remove(what);
    }
}