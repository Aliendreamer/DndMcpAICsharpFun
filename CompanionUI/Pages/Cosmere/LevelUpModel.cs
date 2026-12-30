using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Cosmere;
using DndMcpAICsharpFun.Features.Cosmere.Heroes;

namespace DndMcpAICsharpFun.CompanionUI.Pages.Cosmere;

/// <summary>The picks of one level, kept within what it gives. No Blazor types.</summary>
public sealed class LevelUpModel
{
    private readonly CosmereSheet _sheet;
    private readonly int? _era;
    private readonly HeroAllowance _had;
    private readonly Dictionary<CosmereAttribute, int> _attributes = [];
    private readonly Dictionary<string, int> _ranks = [];
    private readonly List<string> _talents = [];
    private readonly HashSet<string> _agreed = [];
    private readonly Dictionary<(string Talent, int Index), CosmereExpertise> _talentExpertises = [];
    private readonly List<CosmereExpertise> _expertises = [];
    private readonly List<string> _powers = [];

    public LevelUpModel(CosmereSheet sheet, HeroRulebook book, int? era)
    {
        (_sheet, Book, _era) = (sheet, book, era);
        _had = SheetCheck.Allowed(sheet, book);
        Before = CosmereSheetRules.Work(sheet, book);
        Planned = BuildPath.Of(sheet, book, era).Levels.FirstOrDefault(l => l.Level == sheet.Level + 1);
        Refresh();
    }

    public HeroRulebook Book { get; }
    public WorkedSheet Before { get; }

    /// <summary>What the player's build plan needs of this level; null when nothing.</summary>
    public PathLevel? Planned { get; }

    public IReadOnlyList<string> Marked => _sheet.Marked;
    public WorkedSheet After { get; private set; } = default!;
    public LevelPlan Plan { get; private set; } = default!;
    public IReadOnlyList<TalentExpertise> TalentExpertises { get; private set; } = [];
    public IReadOnlyList<PowerChoice> Powers { get; private set; } = [];

    /// <summary>The conditions of the chosen talents that only the GM judges.</summary>
    public IReadOnlyList<(string Talent, string Name, IReadOnlyList<string> Asks, bool Agreed)> AskGm { get; private set; } = [];

    /// <summary>The skills the hero can put ranks into now, a new talent's included.</summary>
    public IReadOnlyList<WorkedSkill> Skills => After.Skills;

    public IReadOnlyList<CosmereRecord> Talents => [.. _talents.Select(id => Book.Records[id])];
    public IReadOnlyList<CosmereExpertise> Expertises => _expertises;

    public LevelPicks Picks => new(
        _attributes.ToDictionary(), _ranks.ToDictionary(), [.. _talents.Select(Taken)], [.. _expertises], [.. _powers]);

    public int PointsLeft => Allowed.AttributePoints - _had.AttributePoints - _attributes.Values.Sum();

    /// <summary>The level gives a rank or a talent: a chosen talent takes the rank's place.</summary>
    public int RanksLeft => Allowed.SkillRanks - _had.SkillRanks + (Plan.Row.RankOrTalent && _talents.Count == 0 ? 1 : 0) - _ranks.Values.Sum();

    /// <summary>The expertises this level's Intellect gives.</summary>
    public int ExpertisesLeft => Allowed.AnyExpertises - _had.AnyExpertises - _expertises.Count;

    private HeroAllowance Allowed => SheetCheck.Allowed(Plan.After, Book);

    public void SetPoints(CosmereAttribute attribute, int points)
    {
        var had = _sheet.Attributes.GetValueOrDefault(attribute);
        var more = Math.Clamp(points - had, 0, Math.Max(0, _attributes.GetValueOrDefault(attribute) + PointsLeft));
        _attributes[attribute] = Math.Min(more, Math.Max(0, SheetCheck.Highest(Plan.After, Book, attribute) - had));
        Refresh();
    }

    public void SetRanks(string skill, int ranks)
    {
        var had = _sheet.SkillRanks.GetValueOrDefault(skill);
        var more = Math.Clamp(ranks - had, 0, Math.Max(0, _ranks.GetValueOrDefault(skill) + RanksLeft));
        _ranks[skill] = Math.Min(more, Math.Max(0, Plan.Row.HighestRank - had));
        Refresh();
    }

    public bool Has(string talent) => _talents.Contains(talent);

    /// <summary>What stands between the hero and the talent now, this level's picks counted.</summary>
    public TalentAnswer Judge(CosmereRecord talent) => new TalentRules(Plan.After, Book, _era).Judge(talent);

    /// <summary>Chooses the talent, or takes the choice back.</summary>
    public void Toggle(string talent)
    {
        if (!_talents.Remove(talent))
        {
            if (!Book.Records.TryGetValue(talent, out var record) || !Judge(record).Free) return;
            _talents.Add(talent);
        }

        _agreed.Remove(talent);
        Refresh();
    }

    public void SetAgreed(string talent, bool agreed)
    {
        if (agreed) _agreed.Add(talent);
        else _agreed.Remove(talent);
        Refresh();
    }

    public void SetTalentExpertise(TalentExpertise choice, ExpertiseKind kind, string? name)
    {
        if (string.IsNullOrWhiteSpace(name)) _talentExpertises.Remove((choice.Talent, choice.Index));
        else _talentExpertises[(choice.Talent, choice.Index)] = new CosmereExpertise(kind, name.Trim());
        Refresh();
    }

    public void SetPower(PowerChoice choice, string? name)
    {
        if (choice.Chosen is { } old) _powers.Remove(old);
        if (!string.IsNullOrEmpty(name) && choice.From.Contains(name) && !_powers.Contains(name)) _powers.Add(name);
        Refresh();
    }

    /// <summary>False when it has no name, is there already or none is left.</summary>
    public bool AddExpertise(ExpertiseKind kind, string? name)
    {
        name = name?.Trim() ?? "";
        if (name.Length == 0 || ExpertisesLeft <= 0
            || After.Expertises.Any(e => string.Equals(e.Name, name, StringComparison.OrdinalIgnoreCase))) return false;
        _expertises.Add(new(kind, name));
        Refresh();
        return true;
    }

    public void RemoveExpertise(CosmereExpertise expertise)
    {
        _expertises.Remove(expertise);
        Refresh();
    }

    private void Refresh()
    {
        Plan = HeroLevels.Plan(_sheet, Picks, Book, _era);
        var gains = _talents.SelectMany(id => Book.Rules.Effects.Where(e => !e.Conditional && e.Records.Contains(id)))
            .SelectMany(e => e.Powers ?? []).Where(g => g.Choose is not null).ToList();
        if (_powers.RemoveAll(p => !gains.Any(g => g.Of.Contains(p))) > 0) Plan = HeroLevels.Plan(_sheet, Picks, Book, _era);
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
            .. _talents.SelectMany(t => SheetCheck.Choices(Book, t).Select((gain, i) =>
                new TalentExpertise(t, Book.Records[t].Name, i, gain, _talentExpertises.GetValueOrDefault((t, i))))),
        ];
        AskGm = [.. _talents.Select(t => (t, Book.Records[t].Name, Judge(Book.Records[t]).AskGm, _agreed.Contains(t))).Where(t => t.AskGm.Count > 0)];
        After = CosmereSheetRules.Work(Plan.After, Book);
    }

    private TakenTalent Taken(string id)
    {
        var chosen = SheetCheck.Choices(Book, id).Select((_, i) => _talentExpertises.GetValueOrDefault((id, i))).OfType<CosmereExpertise>().ToList();
        return new TakenTalent(id, 0, chosen.Count > 0 ? chosen : null, _agreed.Contains(id));
    }
}