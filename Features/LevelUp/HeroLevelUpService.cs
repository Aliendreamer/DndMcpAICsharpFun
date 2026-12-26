using System.Text.Json;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Dice;

namespace DndMcpAICsharpFun.Features.LevelUp;

/// <summary>Runs the level-up wizard against a saved hero: plans the next step and commits one level at a time,
/// each as its own snapshot. Every call is scoped by the owner; another user's hero id behaves as unauthorized.
/// Nothing is saved unless the engine accepts the step.</summary>
public sealed class HeroLevelUpService(
    LevelUpEngine engine, IClassDataSource classes, HeroRepository heroes, IRandomSource? random = null)
{
    private readonly IRandomSource _random = random ?? new CryptoRandomSource();

    /// <summary>The plan for the hero's next level in <paramref name="className"/> (default: the class last taken);
    /// null when the hero is already level 20.</summary>
    public async Task<StepPlan?> NextAsync(
        long heroId, long userId, CancellationToken ct, string? className = null, string? subclass = null)
    {
        var (sheet, edition, _) = await LoadAsync(heroId, userId);
        if (sheet.Level >= LevelUpEngine.MaxLevel) return null;
        var cls = string.IsNullOrWhiteSpace(className) ? sheet.Classes.LastOrDefault()?.Class ?? "" : className.Trim();
        return await engine.PlanStepAsync(await PrepareAsync(sheet, edition, ct), cls, edition, ct, subclass);
    }

    /// <summary>The hero as a level is planned from it, to work levels out on; nothing is saved.</summary>
    public async Task<(CharacterSheet Sheet, DndVersion Edition)> CopyAsync(long heroId, long userId, CancellationToken ct)
    {
        var (sheet, edition, _) = await LoadAsync(heroId, userId);
        return (await PrepareAsync(sheet, edition, ct), edition);
    }

    /// <summary>What each level up to <paramref name="target"/> asks, in the class last taken: "level 5 (Fighter 5):
    /// Subclass". Worked out on a copy with nothing answered.</summary>
    public async Task<IReadOnlyList<string>> OutlineAsync(long heroId, long userId, int target, CancellationToken ct)
    {
        var (sheet, edition) = await CopyAsync(heroId, userId, ct);
        var cls = sheet.Classes.LastOrDefault()?.Class;
        var lines = new List<string>();
        while (cls is not null && sheet.Level < Math.Min(target, LevelUpEngine.MaxLevel))
        {
            var plan = await engine.PlanStepAsync(sheet, cls, edition, ct);
            if (LevelUpFlow.Decide(plan, target) == FlowAction.ClassMissing) break;
            var asks = plan.Choices.Count == 0 ? "no choice" : string.Join(", ", plan.Choices.Select(c => c.Label));
            lines.Add($"level {plan.Level} ({cls} {plan.ClassLevel}): {asks}");
            sheet = (await engine.PreviewStepAsync(sheet, new LevelStep { Class = cls }, [], edition, ct)).Sheet;
        }

        return lines;
    }

    /// <summary>Applies one step through the engine, then saves one snapshot labelled "Level N (Class M)". The engine
    /// throws <see cref="ArgumentException"/> for a refused pick; in that case nothing is saved.</summary>
    /// <param name="expectedLevel">The hero's level the player planned from; a different saved level (another tab
    /// took a level meanwhile) is refused.</param>
    public async Task<ReplayResult> CommitStepAsync(
        long heroId, long userId, int expectedLevel, LevelStep step, CancellationToken ct)
    {
        var (sheet, edition, version) = await LoadAsync(heroId, userId);
        if (sheet.Level != expectedLevel)
            throw new ArgumentException(
                $"The hero is now level {sheet.Level}, not {expectedLevel} (it changed in another tab). Reload the page to continue.");
        if (sheet.Classes.Count == 0 && sheet.Origin is null && sheet.BaseScores is null)
            throw new ArgumentException("This hero has no class yet. Set its class on the Sheet tab first.");
        if (await classes.GetClassAsync(step.Class, edition, ct) is null)
            throw new ArgumentException("This class isn't in the books on file.");

        // A feat pick with no feat list loaded (a store outage) would be saved without its ability increases.
        foreach (var (key, kind) in new[] { (ChoiceKeys.Asi, ChoiceListKind.Feat), (ChoiceKeys.EpicBoon, ChoiceListKind.EpicBoon) })
            if (step.Choices.TryGetValue(key, out var pick) && pick.TrimStart().StartsWith("feat:", StringComparison.OrdinalIgnoreCase)
                && (await classes.OptionsAsync(kind, "", 0, edition, ct)).Count == 0)
                throw new ArgumentException("Feat data isn't loaded yet — try again in a moment");

        var result = Complete(await engine.ApplyStepAsync(await PrepareAsync(sheet, edition, ct), step, edition, ct));
        var taken = result.Sheet.LevelHistory.LastOrDefault();
        var classLevel = result.Sheet.Classes
            .FirstOrDefault(c => string.Equals(c.Class, taken?.Class, StringComparison.OrdinalIgnoreCase))?.Level ?? taken?.ClassLevel ?? 0;
        await heroes.SaveSnapshotAsync(userId, heroId, 0, $"Level {result.Sheet.Level} ({taken?.Class} {classLevel})", result.Sheet, version);
        return result;
    }

    /// <summary>A practice hero's edited sheet (its equipment or attunement changed) replayed, so every value the engine works
    /// out, magic item bonuses included, is current. Hand edits the sheet carries are kept. Nothing is saved.</summary>
    public async Task<CharacterSheet> RecomputeAsync(CharacterSheet edited, DndVersion edition, CancellationToken ct) =>
        Complete(await engine.ReplayAsync(await PrepareAsync(Copy(edited), edition, ct), edition, ct)).Sheet;

    /// <summary>The classes the hero may take its next level in, with the reason a closed one is closed.</summary>
    public async Task<IReadOnlyList<ClassOption>> ClassOptionsAsync(long heroId, long userId, CancellationToken ct)
    {
        var (sheet, edition, _) = await LoadAsync(heroId, userId);
        return await engine.ClassOptionsAsync(sheet, edition, ct);
    }

    /// <summary>Makes the step at <paramref name="level"/> a level of <paramref name="newClass"/>, replays, and saves one
    /// snapshot labelled "Edited classes". An edit the engine refuses throws <see cref="ArgumentException"/> and saves nothing.</summary>
    public async Task<ReplayResult> ChangeStepClassAsync(
        long heroId, long userId, int level, string newClass, int expectedLevel, CancellationToken ct)
    {
        var (sheet, edition, version) = await LoadAsync(heroId, userId);
        EnsureCurrent(sheet, expectedLevel);
        var result = await engine.ChangeStepClassAsync(await PrepareAsync(sheet, edition, ct), level, newClass, edition, ct);
        await SaveEditedAsync(heroId, userId, version, result);
        return result;
    }

    /// <summary>One roll of a hit die, for a level that is being planned.</summary>
    public int RollHitDie(int faces) => _random.Next(1, faces + 1);

    /// <summary>Uses the app's hit die roll for the step at <paramref name="level"/> (rolled once and kept) or the fixed value,
    /// replays, and saves one snapshot labelled "Edited HP roll". A level the engine refuses throws
    /// <see cref="ArgumentException"/> and saves nothing.</summary>
    public async Task<ReplayResult> SetHpRollAsync(
        long heroId, long userId, int level, bool rolled, int expectedLevel, CancellationToken ct)
    {
        var (sheet, edition, version) = await LoadAsync(heroId, userId);
        EnsureCurrent(sheet, expectedLevel);
        var result = await engine.SetHpRollAsync(
            await PrepareAsync(sheet, edition, ct), level, rolled ? RollHitDie : null, edition, ct);
        await SaveEditedAsync(heroId, userId, version, result, "Edited HP roll");
        return result;
    }

    /// <summary>Gives the levels of <paramref name="removed"/> to <paramref name="reassignTo"/>, replays, and saves one
    /// snapshot labelled "Edited classes".</summary>
    public async Task<ReplayResult> RemoveClassAsync(
        long heroId, long userId, string removed, string reassignTo, int expectedLevel, CancellationToken ct)
    {
        var (sheet, edition, version) = await LoadAsync(heroId, userId);
        EnsureCurrent(sheet, expectedLevel);
        var result = await engine.RemoveClassAsync(await PrepareAsync(sheet, edition, ct), removed, reassignTo, edition, ct);
        await SaveEditedAsync(heroId, userId, version, result);
        return result;
    }

    /// <summary>The choices the hero's saved steps still owe an answer for (after a class edit, for instance).</summary>
    public async Task<IReadOnlyList<PendingChoice>> PendingAsync(long heroId, long userId, CancellationToken ct)
    {
        var (sheet, edition, _) = await LoadAsync(heroId, userId);
        if (sheet.LevelHistory.Count == 0) return [];
        var prepared = await PrepareAsync(sheet, edition, ct);
        var pending = (await engine.ReplayAsync(prepared, edition, ct)).Pending;
        // Only choices the page can actually ask for: an entry the planner can't list would be a dead end.
        var listed = new List<PendingChoice>();
        foreach (var level in pending.Select(p => p.Level).Distinct())
        {
            var plan = await engine.PlanExistingStepAsync(prepared, level, edition, ct);
            listed.AddRange(pending.Where(p => p.Level == level && plan.Choices.Any(c => c.Key == p.Key)));
        }
        return listed;
    }

    /// <summary>The classes the step at <paramref name="level"/> could be taken in, judged on the hero as it stood just
    /// before that level (not the next-level reasons of <see cref="ClassOptionsAsync"/>).</summary>
    public async Task<IReadOnlyList<ClassOption>> ClassOptionsAtAsync(long heroId, long userId, int level, CancellationToken ct)
    {
        var (sheet, edition, _) = await LoadAsync(heroId, userId);
        return await engine.ClassOptionsAtAsync(await PrepareAsync(sheet, edition, ct), level, edition, ct);
    }

    /// <summary>A page that planned from another level of the hero (another tab took one meanwhile) is refused.</summary>
    private static void EnsureCurrent(CharacterSheet sheet, int expectedLevel)
    {
        if (sheet.Level != expectedLevel)
            throw new ArgumentException("This hero changed in another tab — reload the page to continue.");
    }

    /// <summary>The unanswered choices of the saved step at <paramref name="level"/>, with their options.</summary>
    public async Task<StepPlan> PlanPendingAsync(
        long heroId, long userId, int level, CancellationToken ct, string? subclass = null)
    {
        var (sheet, edition, _) = await LoadAsync(heroId, userId);
        return await engine.PlanExistingStepAsync(await PrepareAsync(sheet, edition, ct), level, edition, ct, subclass);
    }

    /// <summary>Answers the owed choices of the saved step at <paramref name="level"/>, replays, and saves one snapshot
    /// labelled "Answered level N". A refused answer throws <see cref="ArgumentException"/> and saves nothing.</summary>
    public async Task<ReplayResult> AnswerStepAsync(
        long heroId, long userId, int level, IReadOnlyDictionary<string, string> answers, int expectedLevel, CancellationToken ct)
    {
        var (sheet, edition, version) = await LoadAsync(heroId, userId);
        EnsureCurrent(sheet, expectedLevel);
        var result = await engine.AnswerStepAsync(await PrepareAsync(sheet, edition, ct), level, answers, edition, ct);
        await SaveEditedAsync(heroId, userId, version, result, $"Answered level {level}");
        return result;
    }

    private async Task SaveEditedAsync(
        long heroId, long userId, long version, ReplayResult result, string label = "Edited classes")
    {
        Complete(result);
        await heroes.SaveSnapshotAsync(userId, heroId, 0, label, result.Sheet, version);
    }

    /// <summary>A replay that skipped the levels of a class is refused before anything is saved.</summary>
    private static ReplayResult Complete(ReplayResult result) =>
        result.MissingClasses is [var missing, ..] ? throw new ClassNotOnFileException(missing) : result;

    /// <summary>The newest sheet with its version's id (0: none yet), so a save can tell that nothing came in between.</summary>
    private async Task<(CharacterSheet Sheet, DndVersion Edition, long Version)> LoadAsync(long heroId, long userId)
    {
        var found = await heroes.GetVisibleAsync(heroId, userId)
            ?? throw new UnauthorizedAccessException("Hero not found");
        var latest = found.Hero.LatestSnapshot;
        if (latest?.Sheet.Unreadable == true) throw new UnreadableSheetException();
        // A level is worked out on the whole sheet; who was given less than that changes nothing.
        if (latest?.Sheet.Filtered == true) throw new UnauthorizedAccessException("Hero not found");
        return (latest?.Sheet ?? new CharacterSheet(), found.Edition, latest?.Id ?? 0);
    }

    private async Task<CharacterSheet> PrepareAsync(CharacterSheet sheet, DndVersion edition, CancellationToken ct) =>
        await CarryHandEditsAsync(WithBaseline(sheet), edition, ct);

    /// <summary>A hero the engine did not build (no origin, no history) levels up from a copy of its current sheet,
    /// which the replay keeps as its starting point. A hero with no classes yet has nothing to keep.</summary>
    private static CharacterSheet WithBaseline(CharacterSheet sheet)
    {
        if (sheet.Baseline is not null || sheet.Origin is not null || sheet.BaseScores is not null
            || sheet.LevelHistory.Count > 0 || sheet.Classes.Count == 0)
            return sheet;
        var current = Copy(sheet);
        current.Baseline = Copy(sheet);
        return current;
    }

    /// <summary>The replay rebuilds ability totals and hit points from the starting point and the recorded levels, so
    /// a value changed by hand on the Sheet tab since the last level would be overwritten. Hand-editable engine-owned
    /// values are the six ability scores and MaxHitPoints. The saved sheet is compared with <see cref="CharacterSheet.Derived"/>,
    /// what the engine wrote last time, never with a fresh replay (book data may have changed since); a save without it
    /// is assumed to hold no hand edits. A difference moves into the starting point so the next replay reproduces it: an ability difference is
    /// added to the campaign hero's Baseline scores (practice hero: BaseScores), a hit point difference goes to
    /// <see cref="CharacterSheet.MaxHpAdjustment"/>. List items (features, proficiencies, languages, spells known) the
    /// saved sheet has and the engine's last output lacks are recorded as additions, ones it had and the saved sheet lacks
    /// as removals, in <see cref="CharacterSheet.HandEdits"/>, which the replay lays over its rebuilt lists. Classes and
    /// levels are the history itself and are never carried.</summary>
    private async Task<CharacterSheet> CarryHandEditsAsync(CharacterSheet saved, DndVersion edition, CancellationToken ct)
    {
        // Without a record of the engine's last output (older saves) no hand edit is assumed.
        if (saved.LevelHistory.Count == 0 || saved.Derived is not { } was) return saved;
        var d = new[]
        {
            saved.Strength - was.Str, saved.Dexterity - was.Dex, saved.Constitution - was.Con,
            saved.Intelligence - was.Int, saved.Wisdom - was.Wis, saved.Charisma - was.Cha,
        };
        var handHp = saved.MaxHitPoints - was.MaxHitPoints;
        var adjusted = Copy(saved);
        // Items typed in or deleted from the lists by hand: kept in HandEdits, which every replay lays over its lists.
        adjusted.HandEdits = HandEditSync.Capture(saved, was);
        // A typed spell save DC, attack bonus or slot count moves into stored adjustments the replay adds back.
        HandEditSync.CaptureSpellStats(adjusted, saved, was);
        HandEditSync.CaptureBasics(adjusted, saved, was);
        if (d.All(x => x == 0))
        {
            adjusted.MaxHpAdjustment += handHp;
            return adjusted;
        }

        {
            if (adjusted.Baseline is { } b)
            {
                b.Strength += d[0]; b.Dexterity += d[1]; b.Constitution += d[2];
                b.Intelligence += d[3]; b.Wisdom += d[4]; b.Charisma += d[5];
            }
            else if (adjusted.BaseScores is { } s)
            {
                adjusted.BaseScores = new AbilityScores(
                    s.Str + d[0], s.Dex + d[1], s.Con + d[2], s.Int + d[3], s.Wis + d[4], s.Cha + d[5]);
            }
            // A changed CON moves the hit points the replay computes; the player's own hit point edit is what remains.
            var before = (await engine.ReplayAsync(saved, edition, ct)).Sheet.MaxHitPoints;
            var after = (await engine.ReplayAsync(adjusted, edition, ct)).Sheet.MaxHitPoints;
            adjusted.MaxHpAdjustment += handHp - (after - before);
        }
        return adjusted;
    }

    private static CharacterSheet Copy(CharacterSheet sheet) =>
        JsonSerializer.Deserialize<CharacterSheet>(JsonSerializer.Serialize(sheet))!;
}