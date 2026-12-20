using System.Text.Json;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Domain.Entities.Fields;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.LevelUp;
using DndMcpAICsharpFun.Features.Resolution;
using DndMcpAICsharpFun.Features.Retrieval.Entities;

namespace DndMcpAICsharpFun.Features.CharacterAdvice;

/// <summary>
/// Ownership-gated orchestrator for level-up advice: resolves the caller-owned snapshot, builds the
/// candidate class list (existing classes to advance, plus — when requested — legal multiclass dips),
/// grounds each candidate against the typed <c>dnd_entities</c> store, runs the deterministic
/// <see cref="LevelUpPlanner"/>, and fills every open choice with real cited options. A candidate whose
/// class entity cannot be found in the typed store is skipped rather than fabricated — the grounding
/// contract. An illegal multiclass dip (failing <see cref="MulticlassRules.CanMulticlassInto"/>) is
/// simply never added as a candidate; it is neither recommended nor silently invented.
/// </summary>
public sealed class LevelUpAdviceService(
    HeroRepository heroes,
    IEntityRetrievalService retrieval,
    LevelUpPlanner planner,
    EntityOptionProvider options,
    DndMcpAICsharpFun.Features.LevelUp.IClassDataSource? classData = null)
{
    private static readonly JsonSerializerOptions JsonOpts = new(JsonSerializerDefaults.Web);

    public async Task<LevelUpAdvice> PlanForUserAsync(
        long heroSnapshotId, long userId, string? targetClass, bool considerDip, CancellationToken ct)
    {
        var owned = await heroes.GetSnapshotWithEditionForUserAsync(heroSnapshotId, userId);
        if (owned is null)
            throw new UnauthorizedAccessException("Hero snapshot not found or not owned by the caller.");
        var (snapshot, campaignEdition) = owned.Value;

        var hero = await heroes.GetByIdAsync(snapshot.HeroId);
        var heroName = hero?.Name ?? "";

        return await PlanCoreAsync(
            heroSnapshotId, heroName, snapshot.Sheet, campaignEdition, targetClass, considerDip, [], ct);
    }

    public const string HerolessHpNote = "HP gain shown without your Constitution modifier: add it.";
    public const string HerolessDipNote = "Multiclass options need your ability scores: save a hero to see them";

    /// <summary>
    /// Plans from a class and level when the caller has no saved hero: a synthetic one-class sheet (every
    /// ability score 10) goes through the same grounded path as a hero's sheet. No dips are offered.
    /// </summary>
    public async Task<LevelUpAdvice> PlanForClassAsync(
        string className, int currentLevel, string? subclass, DndVersion edition,
        string? targetClass, bool considerDip, CancellationToken ct, string? extraNote = null)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(currentLevel, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(currentLevel, 19);
        var sheet = new CharacterSheet
        {
            Strength = 10, Dexterity = 10, Constitution = 10, Intelligence = 10, Wisdom = 10, Charisma = 10,
        };
        sheet.SetSingleClass(className.Trim(), subclass?.Trim() ?? "", currentLevel);
        var notes = new List<string> { HerolessHpNote };
        if (considerDip) notes.Add(HerolessDipNote);
        if (extraNote is not null) notes.Add(extraNote);
        // considerDip is deliberately false: dips need real ability scores, so the note above says so instead.
        var advice = await PlanCoreAsync(null, "", sheet, edition, targetClass, considerDip: false, notes, ct);
        if (advice.Candidates.Count == 0 && !notes.Any(n => n.Contains("is not in the")))
        {
            var named = string.IsNullOrWhiteSpace(targetClass) ? className.Trim() : targetClass.Trim();
            notes.Add($"{named} is not in the {EditionLabel(edition)} books in the corpus, so no level-up advice can be grounded for it.");
            advice = advice with { Notes = notes };
        }
        return advice;
    }

    private async Task<LevelUpAdvice> PlanCoreAsync(
        long? heroSnapshotId, string heroName, CharacterSheet sheet, DndVersion campaignEdition,
        string? targetClass, bool considerDip, List<string> notes, CancellationToken ct)
    {
        var levelUpEdition = campaignEdition.ToString();   // the campaign's edition: class/subclass data, slot tables and multiclass rules all agree

        var existingClassNames = sheet.Classes.Select(c => c.Class).ToList();

        var candidateClasses = new List<(string ClassName, bool IsDip)>();
        foreach (var existing in existingClassNames)
        {
            if (targetClass is null || string.Equals(existing, targetClass, StringComparison.OrdinalIgnoreCase))
                candidateClasses.Add((existing, false));
        }

        if (considerDip)
        {
            // The multiclass rules come from the class data; a class without them is never offered as a dip.
            var rules = await MulticlassRules.LoadAsync(
                classData, [.. MulticlassRules.KnownClassesFor(campaignEdition), .. existingClassNames], campaignEdition, ct);
            foreach (var known in MulticlassRules.KnownClassesFor(campaignEdition))
            {
                if (targetClass is not null && !string.Equals(known, targetClass, StringComparison.OrdinalIgnoreCase))
                    continue; // targetClass scopes dip candidates too — no whole-roster ballooning
                if (existingClassNames.Any(c => string.Equals(c, known, StringComparison.OrdinalIgnoreCase)))
                    continue;
                if (!MulticlassRules.CanMulticlassInto(known, sheet, rules).Allowed)
                    continue; // ineligible dips are excluded — never recommended, never fabricated
                candidateClasses.Add((known, true));
            }
        }

        var candidates = new List<AdvancementCandidate>();
        var edition = "";

        foreach (var (className, isDip) in candidateClasses)
        {
            var classResults = await retrieval.SearchDiagnosticAsync(
                new EntitySearchQuery(
                    QueryText: className,
                    Type: EntityType.Class,
                    SourceBook: null,
                    Edition: levelUpEdition,
                    BookType: null,
                    SettingTag: null,
                    Keyword: null,
                    CrNumericLte: null,
                    CrNumericGte: null,
                    SpellLevel: null,
                    DamageType: null,
                    TopK: 5),
                ct);
            var classEntity = classResults.FirstOrDefault(
                r => string.Equals(r.Name, className, StringComparison.OrdinalIgnoreCase)
                    && string.Equals(r.Edition, levelUpEdition, StringComparison.OrdinalIgnoreCase));
            if (classEntity is null)
            {
                if (!isDip && campaignEdition == DndVersion.Edition2024)   // 2014 keeps its silent skip
                    notes.Add($"{className} is not in the {EditionLabel(campaignEdition)} books in the corpus, so no level-up advice can be grounded for it.");
                continue; // exact class not in corpus — skip rather than ground on a wrong class (grounding contract)
            }
            var classFields = classEntity.Fields.Deserialize<ClassFields>(JsonOpts);
            if (classFields is null)
                continue;
            if (classFields.Hd is null)
                continue; // no hit die in the entity — can't ground HP; skip rather than fabricate a die (grounding contract)
            var candidateEdition = classEntity.Edition;

            SubclassFields? currentSubclassFields = null;
            if (!isDip)
            {
                var currentSubclass = sheet.Classes
                    .FirstOrDefault(c => string.Equals(c.Class, className, StringComparison.OrdinalIgnoreCase))
                    ?.Subclass;
                if (!string.IsNullOrWhiteSpace(currentSubclass))
                {
                    var subclassResults = await retrieval.SearchDiagnosticAsync(
                        new EntitySearchQuery(
                            QueryText: currentSubclass,
                            Type: EntityType.Subclass,
                            SourceBook: null,
                            Edition: levelUpEdition,
                            BookType: null,
                            SettingTag: null,
                            Keyword: null,
                            CrNumericLte: null,
                            CrNumericGte: null,
                            SpellLevel: null,
                            DamageType: null,
                            TopK: 5),
                        ct);
                    var subclassEntity = subclassResults.FirstOrDefault(
                        r => string.Equals(r.Name, currentSubclass, StringComparison.OrdinalIgnoreCase)
                            && string.Equals(r.Edition, levelUpEdition, StringComparison.OrdinalIgnoreCase));
                    currentSubclassFields = subclassEntity?.Fields.Deserialize<SubclassFields>(JsonOpts);
                }
            }

            var delta = planner.Plan(sheet, className, classFields, currentSubclassFields, campaignEdition);

            var filledChoices = new List<OpenChoice>();
            foreach (var choice in delta.OpenChoices)
            {
                IReadOnlyList<CitedOption> filledOptions = choice.Kind switch
                {
                    OpenChoiceKind.Subclass => await options.SubclassOptions(className, candidateEdition, ct),
                    OpenChoiceKind.AbilityScoreOrFeat => await options.FeatOptions(candidateEdition, ct),
                    OpenChoiceKind.Spells when choice.Key == MysticArcanum.ChoiceKey
                        && MysticArcanum.SpellLevelAt(className, delta.NewClassLevel) is { } arcanumLevel =>
                        await options.SpellOptions(className, arcanumLevel, candidateEdition, ct),
                    OpenChoiceKind.Spells => await SpellChoiceOptions(sheet, className, delta, candidateEdition, campaignEdition, ct),
                    _ => choice.Options, // ClassSpecific — surfaced, not optimized
                };
                filledChoices.Add(choice with { Options = filledOptions });
            }

            var filledDelta = delta with { OpenChoices = filledChoices };
            var dipValidity = isDip ? new DipValidity(true, "met") : null;
            candidates.Add(new AdvancementCandidate(className, isDip, filledDelta, dipValidity));

            if (edition.Length == 0)
                edition = candidateEdition;
        }

        return new LevelUpAdvice(heroSnapshotId, heroName, edition, candidates, notes.Count > 0 ? notes : null);
    }

    private async Task<IReadOnlyList<CitedOption>> SpellChoiceOptions(
        CharacterSheet sheet, string className, LevelUpDelta delta, string candidateEdition, DndVersion campaignEdition, CancellationToken ct)
    {
        var subclass = sheet.Classes
            .FirstOrDefault(c => string.Equals(c.Class, className, StringComparison.OrdinalIgnoreCase))?.Subclass ?? "";
        var access = SpellAccess.For(
            new ClassLevel { Class = className, Subclass = subclass, Level = delta.NewClassLevel }, campaignEdition);
        return access.SpellList is null
            ? []
            : await options.SpellOptions(access.SpellList, access.HighestLevel, candidateEdition, ct);
    }

    private static string EditionLabel(DndVersion edition) => edition == DndVersion.Edition2024 ? "2024" : "2014";
}