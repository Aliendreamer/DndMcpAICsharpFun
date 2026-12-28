using System.Globalization;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Dice;

namespace DndMcpAICsharpFun.Features.Encounters;

/// <summary>One hero the user may pick for the party: what the dropdown shows, from the latest sheet.</summary>
public sealed record PartyChoice(long HeroId, string Label, int Level);

/// <summary>A campaign whose heroes the user may pick all at once.</summary>
public sealed record PartyCampaign(long Id, string Name);

/// <summary>
/// A hero as the party shows it, read from the latest sheet: level, AC, hit points, the main weapon's attack and damage,
/// the spell DC and attack of a caster and the attuned items. A number the sheet cannot give is null or says "unknown"
/// (never guessed). The numeric fields (to-hit, average damage per hit and its dice text, spell DC and attack, attacks per round, initiative bonus) follow the
/// same rules as the text lines and feed the fight estimate; <see cref="AttacksPerRound"/> is 1 unless the sheet lists Extra Attack.
/// </summary>
public sealed record PartyHero(
    long HeroId,
    string Name,
    string Classes,
    int Level,
    int? Ac,
    int? MaxHp,
    string? Weapon,
    string? Caster,
    IReadOnlyList<string> Items,
    string? CampaignName,
    DndVersion Edition,
    int? WeaponToHit = null,
    double? WeaponDamageAverage = null,
    int? SpellSaveDc = null,
    int? SpellAttack = null,
    int AttacksPerRound = 1,
    string? WeaponDamageDice = null,
    int InitiativeMod = 0)
{
    /// <summary>"Aria — Fighter 5 (World)".</summary>
    public string Label => PartyRules.Label(Name, Classes, Level, CampaignName);

    /// <summary>The compact line under a picked hero.</summary>
    public string Summary
    {
        get
        {
            var parts = new List<string> { $"{Classes} {Level}" };
            parts.Add(Ac is { } ac ? $"AC {ac}" : "AC unknown");
            parts.Add(MaxHp is { } hp ? $"HP {hp}" : "HP unknown");
            parts.Add(Weapon ?? "no known weapon");
            if (Caster is not null) parts.Add(Caster);
            if (Items.Count > 0) parts.Add("attuned: " + string.Join(", ", Items));
            return string.Join(" · ", parts);
        }
    }
}

/// <summary>The party as the page hands it on: one level per hero and, for real heroes, the heroes (null for a quick party).</summary>
public sealed record PartySelection(IReadOnlyList<int> Levels, IReadOnlyList<PartyEntry>? Entries);

/// <summary>A picked hero with the page-only switches that matter for the fight (never saved to the hero).</summary>
public sealed record PartyEntry(PartyHero Hero, bool Blessed = false, string? Concentrating = null);

/// <summary>Pure helpers of the party: labels, the levels the rating uses and the lines the advisor reads.</summary>
public static class PartyRules
{
    public const int MaxHeroes = EncounterLibraryRepository.MaxPartySize;
    public const int MaxConcentrationChars = 60;

    public static string Label(string name, string classes, int level, string? campaign) =>
        $"{name} — {(classes.Length == 0 ? "no class" : classes)} {level} ({(string.IsNullOrWhiteSpace(campaign) ? "no campaign" : campaign)})";

    /// <summary>A hero's level as encounter math accepts it: a blank or hand-edited sheet can hold 0 or more than 20.</summary>
    public static int ClampLevel(int level) => Math.Clamp(level, 1, 20);

    /// <summary>The total level of each picked hero, which the XP thresholds use.</summary>
    public static IReadOnlyList<int> Levels(IEnumerable<PartyEntry> party) => [.. party.Select(p => ClampLevel(p.Hero.Level))];

    public static string? CleanConcentration(string? text)
    {
        var t = text?.Trim();
        if (string.IsNullOrEmpty(t)) return null;
        return t.Length > MaxConcentrationChars ? t[..MaxConcentrationChars] : t;
    }

    /// <summary>One line per hero for the advisor's prompt: level, AC, HP, weapon attack, caster numbers, items, Bless and concentration.</summary>
    public static IReadOnlyList<string> AdvisorLines(IEnumerable<PartyEntry> party) =>
        [.. party.Select(p =>
        {
            var line = $"{p.Hero.Name}: {p.Hero.Summary}";
            if (p.Blessed) line += " · blessed (+1d4 to attacks and saves)";
            if (CleanConcentration(p.Concentrating) is { } c) line += $" · concentrating on {c}";
            return line;
        })];

    internal static string Signed(int value) => value >= 0 ? $"+{value.ToString(CultureInfo.InvariantCulture)}" : $"\u2212{Math.Abs(value).ToString(CultureInfo.InvariantCulture)}";
}

/// <summary>
/// The heroes a user may put in the party of the Encounter builder, read as the signed-in user: row-level security
/// decides what is readable, so a hero the user may not see is simply not offered (and falls away when a saved
/// encounter is loaded).
/// </summary>
public sealed class PartyService(HeroRepository heroes, CampaignRepository campaigns, WeaponLookup weapons)
{
    /// <summary>All of the user's own heroes, by campaign then name.</summary>
    public async Task<IReadOnlyList<PartyChoice>> MyHeroesAsync(long userId)
    {
        var mine = await heroes.GetAllByUserAsync(userId);
        return [.. mine.Select(h =>
        {
            var sheet = h.Hero.LatestSnapshot?.Sheet;
            var level = PartyRules.ClampLevel(sheet is { Level: > 0 } ? sheet.Level : h.Hero.LatestSnapshot?.Level ?? 1);
            return new PartyChoice(h.Hero.Id, PartyRules.Label(h.Hero.Name, ClassText(sheet), level, h.CampaignName), level);
        })];
    }

    /// <summary>The campaigns the user is an accepted member of.</summary>
    public async Task<IReadOnlyList<PartyCampaign>> CampaignsAsync(long userId) =>
        [.. (await campaigns.GetMineWithRoleAsync(userId, GameSystem.Dnd)).Select(c => new PartyCampaign(c.Campaign.Id, c.Campaign.Name))];

    /// <summary>The party of a campaign the user may see (empty without a role in it).</summary>
    public async Task<IReadOnlyList<PartyHero>> CampaignHeroesAsync(long campaignId, long userId, CancellationToken ct)
    {
        var list = await heroes.GetPartyAsync(campaignId, userId);
        var campaign = await campaigns.GetByIdAsync(campaignId, userId);
        var edition = campaign?.Edition ?? DndVersion.Edition2014;
        var result = new List<PartyHero>();
        foreach (var h in list) result.Add(await BuildAsync(h, campaign?.Name, edition, ct));
        return result;
    }

    /// <summary>The named heroes the user may read now, in the order asked; the others are left out.</summary>
    public async Task<IReadOnlyList<PartyHero>> ByIdsAsync(long userId, IEnumerable<long> heroIds, CancellationToken ct)
    {
        var result = new List<PartyHero>();
        foreach (var id in heroIds.Distinct().Take(PartyRules.MaxHeroes))
        {
            if (await heroes.GetVisibleAsync(id, userId) is not { } found) continue;
            string? campaignName = null;
            if (found.Hero.CampaignId is { } cid) campaignName = (await campaigns.GetByIdAsync(cid, userId))?.Name;
            result.Add(await BuildAsync(found.Hero, campaignName, found.Edition, ct));
        }
        return result;
    }

    /// <summary>Builds one hero's party line from the latest sheet.</summary>
    public async Task<PartyHero> BuildAsync(Hero hero, string? campaignName, DndVersion edition, CancellationToken ct)
    {
        var sheet = hero.LatestSnapshot?.Sheet;
        var level = PartyRules.ClampLevel(sheet is { Level: > 0 } ? sheet.Level : hero.LatestSnapshot?.Level ?? 1);
        if (sheet is null)
            return new PartyHero(hero.Id, hero.Name, "", level, null, null, null, null, [], campaignName, edition);

        string? weapon = null;
        int? toHit = null;
        double? damage = null;
        string? diceText = null;
        try
        {
            var known = await weapons.ForEquipmentAsync(sheet.EquipmentNames, edition, ct);
            if (known.Count > 0)
            {
                weapon = WeaponText(sheet, edition, known[0]);
                (toHit, damage, diceText) = WeaponNumbers(sheet, edition, known[0]);
            }
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            weapon = null; // the weapon list could not be read: no weapon shown rather than a guessed one
        }

        var casts = !string.IsNullOrWhiteSpace(sheet.SpellcastingAbility);
        var caster = casts
            ? $"spell DC {sheet.SpellSaveDC}, spell attack {PartyRules.Signed(sheet.SpellAttackBonus)}"
            : null;
        return new PartyHero(
            hero.Id, hero.Name, ClassText(sheet), level,
            sheet.ArmorClass > 0 ? sheet.ArmorClass : null, sheet.MaxHitPoints > 0 ? sheet.MaxHitPoints : null,
            weapon, caster, [.. sheet.AttunedItems], campaignName, edition,
            toHit, damage, casts ? sheet.SpellSaveDC : null, casts ? sheet.SpellAttackBonus : null, AttacksFor(sheet),
            diceText, sheet.Dexterity > 0 ? CharacterSheet.Modifier(sheet.Dexterity) : 0);
    }

    private const string ExtraAttackPrefix = "Extra Attack";
    private const int FighterThirdAttackLevel = 11;
    private const int FighterFourthAttackLevel = 20;

    /// <summary>One attack, two with Extra Attack on the sheet; a Fighter has three from level 11 and four from level 20.</summary>
    internal static int AttacksFor(CharacterSheet sheet)
    {
        if (!sheet.Features.Any(f => f.Name.StartsWith(ExtraAttackPrefix, StringComparison.OrdinalIgnoreCase))) return 1;
        var fighter = sheet.Classes.FirstOrDefault(c => string.Equals(c.Class, "Fighter", StringComparison.OrdinalIgnoreCase))?.Level ?? 0;
        return fighter >= FighterFourthAttackLevel ? 4 : fighter >= FighterThirdAttackLevel ? 3 : 2;
    }

    /// <summary>The weapon's to-hit and average damage per hit (dice average plus the flat bonus); each null when the sheet cannot give it.</summary>
    internal static (int? ToHit, double? Damage, string? Dice) WeaponNumbers(CharacterSheet sheet, DndVersion edition, WeaponInfo weapon)
    {
        var attack = RollBonuses.For(sheet, edition, new RollPurpose(RollPurposeKind.WeaponAttack, weapon.Name), weapon).Value;
        var bonus = RollBonuses.For(sheet, edition, new RollPurpose(RollPurposeKind.WeaponDamage, weapon.Name), weapon, oneWeaponInHand: null).Value;
        var dice = DiceAverage.Of(weapon.DamageDice);
        var known = dice is not null && bonus is not null;
        return (attack, known ? dice!.Value + bonus!.Value : null,
            known ? weapon.DamageDice + (bonus == 0 ? "" : bonus > 0 ? $"+{bonus}" : bonus!.Value.ToString(CultureInfo.InvariantCulture)) : null);
    }

    private static string ClassText(CharacterSheet? sheet) =>
        sheet is null ? "" : string.Join(" / ", sheet.Classes.Select(c => c.Class).Where(c => c.Length > 0));

    /// <summary>"Longsword: +5 to hit, 1d8+3"; a bonus the sheet cannot give says so.</summary>
    internal static string WeaponText(CharacterSheet sheet, DndVersion edition, WeaponInfo weapon)
    {
        var attack = RollBonuses.For(sheet, edition, new RollPurpose(RollPurposeKind.WeaponAttack, weapon.Name), weapon).Value;
        var damage = RollBonuses.For(sheet, edition, new RollPurpose(RollPurposeKind.WeaponDamage, weapon.Name), weapon, oneWeaponInHand: null).Value;
        var hit = attack is { } a ? $"{PartyRules.Signed(a)} to hit" : "to-hit bonus unknown";
        var dmg = damage switch
        {
            null => $"{weapon.DamageDice} + bonus unknown",
            0 => weapon.DamageDice,
            { } d => $"{weapon.DamageDice}{PartyRules.Signed(d)}",
        };
        return $"{weapon.Name}: {hit}, {dmg}";
    }
}