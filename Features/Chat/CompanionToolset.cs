using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.CharacterAdvice;
using DndMcpAICsharpFun.Features.Chat.Tools;
using DndMcpAICsharpFun.Features.Downtime;
using DndMcpAICsharpFun.Features.Encounters;
using DndMcpAICsharpFun.Features.Resolution;

using Microsoft.Extensions.AI;

namespace DndMcpAICsharpFun.Features.Chat;

/// <summary>
/// The per-user companion tools (character resolution, encounters, build advice, lore, rules, downtime,
/// NPCs, session prep, crafting), built once here so the chat and the MCP server offer the same tools.
/// Scoped: several of the services it uses are scoped.
/// </summary>
public sealed class CompanionToolset(
    CharacterResolutionService resolutionService,
    EncounterDesignService encounterService,
    LevelUpAdviceService levelUpService,
    BuildRecommenderService buildRecommender,
    BuildCritiqueService critiqueService,
    DndMcpAICsharpFun.Features.Lore.SettingLoreService settingLoreService,
    DndMcpAICsharpFun.Features.Rules.RulesAdjudicationService rulesAdjudicationService,
    DowntimeService downtimeService,
    DndMcpAICsharpFun.Features.Npc.NpcGenerationService npcGenerationService,
    DndMcpAICsharpFun.Features.SessionPrep.SessionPrepService sessionPrepService,
    ToolEditions editions,
    CraftingTool craftingTool,
    DndMcpAICsharpFun.Features.LevelUp.IClassDataSource? classData = null)
    : DndMcpAICsharpFun.Features.Mcp.ICompanionTools
{
    /// <summary>
    /// The lookup tools (minus search_lore, and search_web unless allowed) followed, for a signed-in
    /// caller, by the companion tools. Unauthenticated callers get no companion tool.
    /// </summary>
    public Task<List<AITool>> BuildAsync(
        IReadOnlyList<AITool> lookupTools, long? userId, bool allowWebSearch, DndVersion edition, CancellationToken ct)
    {
        // search_lore reads prose only; search_dnd covers prose and entities together, and the model
        // picks search_lore over it whenever both are offered.
        var toolList = lookupTools.Where(t => t is not AIFunction fn
            || (fn.Name != "search_lore" && (allowWebSearch || fn.Name != "search_web"))).ToList();

        // Character-scoped resolution and per-user encounter design are NOT exposed on the
        // shared-key MCP surface (SEC-08). They are per-user in-process tools that close over the
        // signed-in user's id, so the ownership check in *ForUserAsync is always applied.
        if (userId is { } uid)
            toolList.AddRange(CompanionTools(uid, edition));

        return Task.FromResult(toolList);
    }

    /// <summary>Only the 14 companion functions, bound to <paramref name="uid"/> and <paramref name="edition"/>.</summary>
    public IReadOnlyList<AITool> CompanionTools(long uid, DndVersion edition, bool explicitEdition = false)
    {
        var ctx = new CompanionToolContext(uid, edition, explicitEdition);
        var toolList = new List<AITool>();

        toolList.Add(AIFunctionFactory.Create(
            (long heroSnapshotId, string feature, CancellationToken toolCt) =>
                resolutionService.ResolveForUserAsync(heroSnapshotId, uid, feature, toolCt),
            name: "resolve_character_feature",
            description: "Compute a character-specific, cited rule fact for a hero snapshot the " +
                "signed-in user owns. Supported features: \"breath weapon\", \"spell slots\" " +
                "(multiclass-aware combined caster level; Warlock pact reported separately), " +
                "\"spell save dc\" (one value per caster class), \"spell attack\" (spell attack " +
                "bonus per caster class), \"class features\" (base-class features by level + " +
                "proficiency bonus, per class), \"subclass spells\" (spells a spellcasting " +
                "subclass grants, up to the character's level). Returns the value plus the rule " +
                "components and their source provenance."));

        toolList.Add(AIFunctionFactory.Create(
            (long heroSnapshotId, string targetClass, CancellationToken toolCt) =>
                resolutionService.ResolveMulticlassValidityForUserAsync(
                    heroSnapshotId, uid, targetClass, edition, classData, toolCt),
            name: "multiclass_prerequisites",
            description: "Check whether the signed-in user's hero snapshot may multiclass into a " +
                "given class (targetClass, e.g. \"Rogue\"). Returns allowed/not-allowed with the " +
                "failed ability-score prerequisite and the reduced proficiency subset the class " +
                "grants. Works for any combination, caster or not. With heroSnapshotId 0 (no saved hero) it " +
                "gives the class's general ability-score prerequisite."));

        toolList.Add(AIFunctionFactory.Create(
            async (MonsterQuantity[] monsters, long? campaignId = null, int[]? partyLevels = null,
                CancellationToken toolCt = default) =>
                await encounterService.RateForUserAsync(
                    uid, campaignId, partyLevels, monsters,
                    await editions.ForAsync(ctx, campaignId), toolCt),
            name: "rate_encounter",
            description: "Rate a combat encounter's difficulty (Trivial/Easy/Medium/Hard/Deadly) " +
                "for the signed-in user's party. The party comes from a campaign the user runs or plays in " +
                "(campaignId) or an explicit partyLevels list (one level per party member); " +
                "partyLevels overrides campaignId when supplied. " +
                "monsters is a list of {name, quantity} pairs — name is an entity id or free-text " +
                "name to look up, quantity is how many of it (e.g. eight goblins is one pair " +
                "{name:\"goblin\", quantity:8})."));

        toolList.Add(AIFunctionFactory.Create(
            async (string difficulty, long? campaignId = null, string? theme = null,
                double? maxCr = null, double? minCr = null, CancellationToken toolCt = default) =>
            {
                var built = await encounterService.BuildForUserAsync(
                    uid, campaignId, partyLevels: null, ToolDifficulty.Parse(difficulty),
                    await editions.ForAsync(ctx, campaignId),
                    theme, crLte: maxCr, crGte: minCr, toolCt);
                var a = built.Assessment;
                return new BuiltEncounterView(
                    a.Difficulty, a.TotalMonsterXp, a.AdjustedXp, built.FullyMatched, built.Note,
                    built.PartyLevels, MonsterGrouping.Group(a.Monsters));
            },
            name: "build_encounter",
            description: "Build a combat encounter for a target difficulty " +
                "(Trivial/Easy/Medium/Hard/Deadly) and optional theme, for the signed-in user's " +
                "party (from campaignId, a campaign the user runs or plays in). Builds swarms — a strong anchor plus " +
                "multiples of cheaper monsters — returned grouped as {monster, count} (e.g. one " +
                "hobgoblin leading eight goblins). Rated by the same math as rate_encounter, so a " +
                "built encounter and a subsequent rate_encounter call agree on its difficulty. " +
                "Optional maxCr/minCr constrain the candidate " +
                "monsters' CR range; when omitted, a sensible CR ceiling/floor is derived from the " +
                "target difficulty band."));

        toolList.Add(AIFunctionFactory.Create(
            async (long? heroSnapshotId = null, string? className = null, int? currentLevel = null,
                string? subclass = null, string? targetClass = null, bool? considerDip = null,
                CancellationToken toolCt = default) =>
            {
                string? notFoundNote = null;
                // Without a hero, the class the model names as targetClass IS the class being levelled
                // (the 8B model sends "level 2 rogue" as targetClass instead of className).
                if (string.IsNullOrWhiteSpace(className) && !string.IsNullOrWhiteSpace(targetClass))
                    className = targetClass;
                if (heroSnapshotId is { } hid)
                {
                    try
                    {
                        return (object)await levelUpService.PlanForUserAsync(
                            hid, uid, targetClass, considerDip ?? false, toolCt);
                    }
                    catch (UnauthorizedAccessException)
                    {
                        // Not found or not owned (the model often invents an id). Nothing of that hero was read;
                        // fall back to the class/level plan, announced, or guide the model to supply them.
                        if (string.IsNullOrWhiteSpace(className) || currentLevel is null)
                            return $"No saved hero with id {hid}. Call plan_level_up again with className and currentLevel (and subclass if known), without heroSnapshotId.";
                        notFoundNote = $"Hero snapshot {hid} was not found among your heroes, so this plan uses only the class and level.";
                    }
                }

                var missing = new List<string>();
                if (string.IsNullOrWhiteSpace(className)) missing.Add("className");
                if (currentLevel is null) missing.Add("currentLevel");
                if (missing.Count > 0)
                    return $"plan_level_up needs a heroSnapshotId, or both className and currentLevel. Missing: {string.Join(", ", missing)}.";
                if (currentLevel is < 1 or > 19)
                    return "currentLevel must be between 1 and 19.";
                return await levelUpService.PlanForClassAsync(
                    className!, currentLevel!.Value, subclass, edition, targetClass, considerDip ?? false, toolCt,
                    notFoundNote);
            },
            name: "plan_level_up",
            description: "Plan the next level-up for a hero snapshot the signed-in user owns. " +
                "Omit heroSnapshotId unless the user's own saved hero id is known; for a level/class the " +
                "user just told you, pass className and currentLevel (1-19). Returns, " +
                "for each way to advance (each existing class, plus legal new-class dips when considerDip " +
                "is true), the rule-grounded delta (HP, proficiency bonus, spell-slot change, features " +
                "gained) and the real cited options for each open choice (ability-score-or-feat, subclass, " +
                "new spells). RECOMMEND a specific pick with reasons that reference the character's own " +
                "sheet, but ONLY from the options returned here — never invent a feat, subclass, or spell. " +
                "targetClass (optional) limits advice to one class."));

        toolList.Add(AIFunctionFactory.Create(
            (string className, string concept, int? targetLevel = null, CancellationToken toolCt = default) =>
                buildRecommender.RecommendBuildOptionsAsync(className, concept, targetLevel, edition, toolCt),
            name: "recommend_build",
            description: "Recommend a single-class D&D character build for a text concept (e.g. 'a tanky " +
                "dwarf who controls the battlefield'). YOU pick the class that best fits the concept and " +
                "pass it as className plus the concept; if the result says the class is not in the corpus " +
                "(ClassInCorpus false), pick a different class from its availableClasses list and call again. " +
                "Then recommend a subclass, key feats, and signature spells STRICTLY from the returned cited " +
                "options, plus ability-score priorities from the returned save proficiencies / spellcasting " +
                "ability, and explain why it fits the concept. Never invent a subclass, feat, or spell. " +
                "Single-class only — if the concept implies multiclassing, recommend the primary class and " +
                "note a dip direction."));

        toolList.Add(AIFunctionFactory.Create(
            (long heroSnapshotId, CancellationToken toolCt) =>
                critiqueService.CritiqueForUserAsync(heroSnapshotId, uid, toolCt),
            name: "critique_build",
            description: "Review a hero snapshot the signed-in user owns and critique the build. Returns " +
                "grounded findings — untaken choices (a subclass not chosen, class features not recorded), " +
                "stat inconsistencies (recorded save DC/attack/slots vs computed), and ability misalignment. " +
                "Frame these into a critique anchored to the findings; do NOT invent problems or free-judge. " +
                "Where a finding suggests it, hand off: an untaken subclass/feature → suggest plan_level_up; " +
                "an ability misalignment → suggest recommend_build."));

        toolList.Add(AIFunctionFactory.Create(
            async (string question, string? setting = null, long? campaignId = null,
                CancellationToken toolCt = default) =>
            {
                if (campaignId is not { } id)
                    return await settingLoreService.AskAsync(setting, question, toolCt);
                try
                {
                    return await settingLoreService.AskForUserAsync(uid, id, question, version: null, toolCt);
                }
                catch (UnauthorizedAccessException)
                {
                    // Not the caller's campaign (the model often makes an id up): answer from the books
                    // alone. Nothing of any campaign is read.
                    return await settingLoreService.AskAsync(setting, question, toolCt);
                }
            },
            name: "ask_setting_lore",
            description: "Answer a lore/worldbuilding question about a SETTING (e.g. Eberron, Ravenloft) " +
                "from its source books. Pass the question, and the setting name if the question names " +
                "one. Pass campaignId ONLY when the user gave you the id of a campaign they run or play in — never " +
                "make one up. Returns cited passages. Compose your answer STRICTLY from the returned " +
                "passages and CITE each (source book + section); if no passages are returned, say the " +
                "sources don't cover it — never invent world lore."));

        toolList.Add(AIFunctionFactory.Create(
            async (string question, string[]? ruleTopics = null, CancellationToken toolCt = default) =>
                // Every topic's passages are in Passages too; sending both doubled the text in the 8k context.
                (await rulesAdjudicationService.AskAsync(question, ruleTopics, edition, toolCt)) with { Topics = [] },
            name: "ask_rules",
            description: "Answer a D&D RULES question (including multi-rule interactions like " +
                "'can I grapple a creature that's already prone?'). Identify the DISTINCT rules the " +
                "question involves and pass them as ruleTopics (e.g. [\"grappling\", \"prone condition\"]) " +
                "so each rule is grounded on its own retrieval; omit ruleTopics for a simple single-rule " +
                "question. Returns cited rule passages retrieved ONLY from the core rulebooks, the best-matching " +
                "rule or class text first. Compose your ruling STRICTLY from the returned passages: NAME each rule you " +
                "combine and CITE it (source book + section); where the rules don't explicitly resolve an " +
                "interaction, say so and distinguish rules-as-written from a DM ruling; if no passages are " +
                "returned, say the rules don't directly cover it — never invent a rule. Not tied to any " +
                "campaign or character."));

        toolList.Add(AIFunctionFactory.Create(
            (string activity, CancellationToken toolCt = default) =>
                downtimeService.PlanAsync(activity, null, toolCt),
            name: "plan_downtime",
            description: "Plan a D&D DOWNTIME activity (crafting an item, training, carousing, running a " +
                "business, scribing a spell scroll, research, etc.). Pass the activity as free text (e.g. " +
                "'craft plate armor', 'run a tavern for a month'). Returns cited rule passages retrieved ONLY " +
                "from the downtime rulebooks (Xanathar's + DMG). Compose a downtime plan STRICTLY from the " +
                "returned passages — the activity's TIME cost, GOLD cost, and outcome — and CITE each (source " +
                "book + section); if no passages are returned, say the rules don't detail this activity — never " +
                "invent times or costs. Not tied to any campaign or character."));

        toolList.Add(craftingTool.Create(ctx));

        toolList.Add(AIFunctionFactory.Create(
            (string concept, string archetype, double? maxCr = null, string? setting = null,
                long? campaignId = null, CancellationToken toolCt = default) =>
                npcGenerationService.GenerateWithSettingAsync(
                    uid, setting, campaignId, concept, archetype, maxCr, edition, toolCt),
            name: "generate_npc",
            description: "Generate an NPC for a scene from a concept (e.g. 'a shifty Sharn dockworker'). " +
                "YOU pick the stat-block archetype that best fits the concept and pass it as archetype " +
                "(e.g. Spy, Commoner, Guard, Bandit Captain, Veteran); the tool returns that archetype's " +
                "REAL stat block (CR/HP/ability scores + the rendered block). Compose the NPC's name, " +
                "personality, appearance, and a hook to fit the concept, but take ALL mechanical stats " +
                "from the returned block and CITE it (source book) — NEVER invent stat numbers. If the " +
                "result says the archetype is not in the corpus (archetypeInCorpus false), pick a different " +
                "one from availableArchetypes and call again. Optional maxCr caps the archetype's power. " +
                "Pass setting (e.g. Eberron) or a campaignId of a campaign the user runs or plays in — never make " +
                "one up — to also get cited setting passages: take the NPC's name style, ties and hook from them " +
                "and cite each; never invent world lore. " +
                "Not tied to any campaign or character."));

        toolList.Add(AIFunctionFactory.Create(
            (string theme, string? setting = null, long? campaignId = null, CancellationToken toolCt = default) =>
                npcGenerationService.GeneratePartyWithSettingAsync(
                    uid, setting, campaignId, theme, edition, toolCt),
            name: "generate_npc_party",
            description: "Generate a themed CAST of NPCs for a scene from a single theme string (e.g. " +
                "'a Sharn heist crew', 'a temple cult', 'the city watch'). Returns an ENSEMBLE — a leader plus " +
                "supporting members — each anchored to a REAL Monster stat block (CR/HP/abilities + rendered " +
                "block). Compose each member's name, personality, and hook to fit the theme, but take ALL " +
                "mechanical stats from the returned blocks and CITE them (source book); NEVER invent stat " +
                "numbers. If a member says archetypeInCorpus false, drop or replace it. " +
                "Pass setting (e.g. Eberron) or a campaignId of a campaign the user runs or plays in — never make " +
                "one up — to also get cited setting passages: take the names, ties and hooks from them " +
                "and cite each; never invent world lore. Not tied to any " +
                "campaign or character."));

        toolList.Add(AIFunctionFactory.Create(
            async (long campaignId, string theme, string npcArchetype, string? difficulty = null,
                CancellationToken toolCt = default) =>
                await sessionPrepService.PrepForUserAsync(
                    uid, campaignId, theme, ToolDifficulty.Parse(difficulty), npcArchetype,
                    await editions.ForAsync(ctx, campaignId), toolCt),
            name: "prep_session",
            description: "Prep a game session for a campaign the user runs as DM or co-DM (campaignId). Pass a " +
                "theme (e.g. 'Sharn intrigue'), an optional difficulty (Trivial/Easy/Medium/Hard/Deadly), " +
                "and the NPC stat-block archetype you pick to fit the theme (e.g. Spy, Guard, Cult Fanatic). " +
                "Returns a cohesive packet: an encounter built for the campaign's party, a grounded NPC, and " +
                "setting lore hooks scoped to the campaign's world. The encounter is a party-appropriate " +
                "baseline (built for the party's power level, not filtered by the narrative theme) — RE-SKIN " +
                "it in your session outline to fit the theme (reflavor the monsters' names/descriptions), " +
                "but keep their real stat blocks. Compose a session outline STRICTLY from " +
                "the returned pieces — cite the encounter's monsters, the NPC's real stat block, and the " +
                "lore hooks; if the NPC archetype isn't in the corpus (npc.archetypeInCorpus false), re-pick " +
                "from npc.availableArchetypes. Never invent stat numbers or world lore."));

        return toolList;
    }
}
