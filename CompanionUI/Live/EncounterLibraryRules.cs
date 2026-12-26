using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Encounters;
using DndMcpAICsharpFun.Features.Encounters.Treasure;

namespace DndMcpAICsharpFun.CompanionUI.Live;

/// <summary>What the encounter panel shows right now, handed to the actions the page puts under the result.</summary>
public sealed record EncounterPanelState(
    BuiltEncounter Built, Difficulty Target, DndVersion Edition, string? Theme, IReadOnlyList<long>? PartyHeroIds = null,
    EncounterReward? Reward = null, bool RewardPending = false)
{
    /// <summary>The encounter as the library keeps it.</summary>
    public EncounterDraft ToDraft(string name) => new(
        name, Edition, EncounterMonster.From(Built.Assessment.Monsters), Target, Built.Assessment.Difficulty,
        Built.Assessment.TotalMonsterXp, Built.Assessment.AdjustedXp, Built.Environment, Theme, Built.PartyLevels, PartyHeroIds,
        Reward);
}

/// <summary>The words and one-line summaries of the encounter library panels.</summary>
public static class EncounterLibraryRules
{
    /// <summary>"21–40 of 57" for the page that starts after <paramref name="skipped"/> rows and shows <paramref name="shown"/>.</summary>
    public static string PageRange(int skipped, int shown, int total) =>
        shown == 0 ? $"0 of {total}" : $"{skipped + 1}–{skipped + shown} of {total}";

    public const string LibraryTitle = "My encounters";
    public const string LibraryEmpty = "Nothing saved yet. Build an encounter, then use Save.";
    public const string SearchLabel = "Search by name or theme";
    public const string EnvironmentLabel = "Environment";
    public const string AnyEnvironmentText = "Any environment";
    public const string NoMatch = "No encounter matches that.";
    public const string PickerTitle = "Add from my encounters";
    public const string DoneText = "Done";
    public const string AddedText = "Added";
    public const string AddAgainText = "Add again";
    public const string PreviousText = "Previous";
    public const string NextText = "Next";
    public const string SaveText = "Save…";
    public const string SaveConfirmText = "Save";
    public const string CancelText = "Cancel";
    public const string NameLabel = "Encounter name";
    public const string SavedText = "Saved. Find it under My encounters.";
    public const string SaveAsNewText = "Save as new…";
    public const string StopEditingText = "Stop editing";
    public const string EditingText = "Editing";
    public const string UpdatedText = "Updated.";
    public const string EditText = "Edit";
    public const string RenameText = "Rename";
    public const string DeleteText = "Delete";
    public const string DeleteConfirmText = "Delete this encounter? Copies kept in campaigns stay.";
    public const string UseText = "Use in campaign…";
    public const string UseConfirmText = "Add";
    public const string CampaignLabel = "Campaign";
    public const string NoCampaigns = "You do not run a live campaign yet.";
    public const string NotUsed = "Not used yet";
    public const string FailedText = "The encounter could not be changed. Try again.";
    public const string ReadFailedText = "The encounters couldn't be read just now. Reload the page to try again.";

    public const string CampaignEmpty = "None kept in this campaign yet.";
    public const string NotUsedBadge = "Not used";
    public const string DefeatedBadge = "Defeated";
    public const string SetNotUsedText = "Set to not used";
    public const string StartText = "Start fight";
    public const string NoneToStart = "No encounter to start.";
    public const string OpenEncountersText = "Open the Encounters tab";
    public const string RemoveText = "Remove";
    public const string FromMineText = "Add from my encounters…";
    public const string FromDeleted = "from a deleted encounter";
    public const string HiddenText = "Hidden";
    public const string NameSeenText = "Players see the encounter's name unless Hidden is ticked.";

    public static string UpdateText(string name) => $"Update “{name}”";

    public static string UsedIn(IReadOnlyList<EncounterUse> uses) =>
        uses.Count == 0 ? NotUsed : "Used in: " + string.Join(", ", uses.Select(u => u.CampaignName));

    public static string FromSource(string? sourceName) => sourceName is null ? FromDeleted : $"from encounter {sourceName}";

    /// <summary>"Hard · 3× Goblin, 1× Wolf" ("High · …" for a 2024 encounter).</summary>
    public static string Summary(DndVersion edition, Difficulty rated, IReadOnlyList<EncounterMonster> monsters) =>
        $"{DifficultyNames.Of(rated, edition)} · " + string.Join(", ", monsters.Select(m => $"{m.Count}× {m.Name}"));

    /// <summary>"Hard · 3× Goblin · 4 × level 3 · 2014 · Forest · beasts": also what the search looks at besides the name.</summary>
    public static string Details(SavedEncounterView e) => string.Join(" · ", new[]
    {
        Summary(e.Edition, e.Rated, e.Monsters),
        PartyText(e.PartyLevels),
        e.Edition == DndVersion.Edition2024 ? "2024" : "2014",
        EnvironmentTitle(e.Environment ?? ""),
        e.Theme,
    }.Where(t => !string.IsNullOrEmpty(t)));

    // 5etools' lowercase environment names; used until the monsters name their own.
    private static readonly string[] UsualEnvironments =
        ["arctic", "coastal", "desert", "forest", "grassland", "hill", "mountain", "swamp", "underdark", "underwater", "urban"];

    /// <summary>The environments to choose from: those the monsters live in, and always the one chosen now.</summary>
    public static IReadOnlyList<string> EnvironmentChoices(IReadOnlyList<MonsterRef> monsters, string chosen)
    {
        var fromData = MonsterFilter.Environments(monsters);
        var names = fromData.Count > 0 ? fromData : UsualEnvironments;
        return chosen.Length > 0 && !names.Contains(chosen) ? [.. names, chosen] : names;
    }

    public static string EnvironmentTitle(string environment) =>
        environment.Length == 0 ? "" : char.ToUpperInvariant(environment[0]) + environment[1..];

    public static string PartyText(IReadOnlyList<int> levels) =>
        levels.Count == 0 ? "" : levels.Distinct().Count() == 1
            ? $"{levels.Count} × level {levels[0]}"
            : $"{levels.Count} heroes, levels {string.Join("/", levels)}";
}
