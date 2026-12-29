using System.Text.Json.Serialization;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Cosmere.Play;

namespace DndMcpAICsharpFun.Features.Cosmere.Heroes;

/// <summary>The sentence of a book that says a rule, and the entry it stands in.</summary>
public sealed record Proof(string Record, string Says);

/// <summary>
/// What a handbook says about heroes and its entries don't hold as values: <c>Config/cosmere/&lt;slug&gt;.hero-rules.json</c>,
/// written and checked by hand. No number and no name of it is in code, and each rule quotes its sentence.
/// </summary>
/// <param name="Conditions">What the talents' other conditions ask; one that is not here is the GM's.</param>
/// <param name="Ideals">The goals of speaking an Ideal, the first one first; empty where the world has none.</param>
public sealed record HeroRules(
    IReadOnlyList<TalentCondition> Conditions, IReadOnlyList<Proof> Ideals, HeroCreation Creation,
    IReadOnlyList<HeroAncestry> Ancestries, IReadOnlyList<HeroPath> Paths,
    IReadOnlyList<NumberRule> Numbers, IReadOnlyList<StepRule> Steps, IReadOnlyList<HeroEffect> Effects, PlayRules Play,
    DndMcpAICsharpFun.Features.Cosmere.Fights.FightRules Fight, DndMcpAICsharpFun.Features.Cosmere.Scenes.SceneNumbers Scenes);

/// <param name="Points">The attribute points of a new hero.</param>
/// <param name="HighestAtFirst">The most points one attribute gets then.</param>
/// <param name="Highest">The most an attribute ever has.</param>
/// <param name="ExpertisesFor">The attribute that gives one more expertise for each point.</param>
public sealed record HeroCreation(
    int Points, int HighestAtFirst, int Highest, int CulturalExpertises, CosmereAttribute ExpertisesFor,
    IReadOnlyList<Proof> Proofs);

/// <param name="Talents">The talents everyone of the ancestry starts with.</param>
/// <param name="Points">Its attribute points when they are not the usual ones.</param>
/// <param name="Limits">The attributes with a higher limit.</param>
/// <param name="Gifts">What a new hero of the ancestry chooses one of.</param>
public sealed record HeroAncestry(
    string Record, IReadOnlyList<string> Talents, IReadOnlyList<BonusTalent> Bonus, IReadOnlyList<Proof> Proofs,
    int? Points = null, IReadOnlyList<AttributeLimit>? Limits = null, string? Tree = null,
    IReadOnlyList<HeroGift>? Gifts = null);

/// <param name="Id">The ancestry's record, "#" and the name: what the effects and the sheet name it by.</param>
public sealed record HeroGift(string Id, string Name);

public sealed record AttributeLimit(CosmereAttribute Attribute, int HighestAtFirst, int Highest);

/// <param name="Levels">The levels that give one bonus talent.</param>
/// <param name="FromOwnTree">Whether it may come from the ancestry's own tree.</param>
/// <param name="FromHeroicPaths">Whether it may come from a heroic path.</param>
public sealed record BonusTalent(IReadOnlyList<int> Levels, bool FromOwnTree, bool FromHeroicPaths);

[JsonConverter(typeof(JsonStringEnumConverter<PathKind>))]
public enum PathKind { Heroic, Radiant, Metalborn }

/// <param name="Trees">The talent trees of the path, its own first.</param>
/// <param name="StartingSkill">The skill with a free rank for who starts with it; null when it gives none.</param>
/// <param name="CanStart">Whether a new hero may start with it.</param>
public sealed record HeroPath(
    string Name, PathKind Kind, string KeyTalent, IReadOnlyList<string> Trees, bool CanStart, IReadOnlyList<Proof> Proofs,
    string? StartingSkill = null);

/// <summary>A number that is a base and attributes added.</summary>
/// <param name="HigherOf">Only the highest of the attributes counts.</param>
/// <param name="Unlocked">The hero has it only once a talent gives access to it.</param>
public sealed record NumberRule(
    CosmereNumber Number, int Base, IReadOnlyList<CosmereAttribute> Attributes, Proof Proof,
    bool HigherOf = false, bool Unlocked = false);

/// <summary>A number read from a table by one attribute.</summary>
public sealed record StepRule(CosmereNumber Number, CosmereAttribute Attribute, string Record, IReadOnlyList<Step> Rows);

/// <param name="From">The lowest score of the row; it holds up to the next row's.</param>
/// <param name="Amount">The number; null for a row in words.</param>
public sealed record Step(int From, string Text, string Says, int? Amount = null);

[JsonConverter(typeof(JsonStringEnumConverter<Per>))]
public enum Per { Once, Level, Tier }

/// <param name="InsteadOfArmor">It does not add to worn armour: the higher one counts.</param>
public sealed record NumberChange(CosmereNumber Number, int By, Per Per = Per.Once, bool InsteadOfArmor = false);

public sealed record AttributeChange(CosmereAttribute Attribute, int By, int RaisesLimitBy = 0);

public sealed record SkillGain(string Name, CosmereAttribute Attribute);

/// <param name="Name">The expertise; null when the player chooses.</param>
/// <param name="Of">The choice, when it is among a few.</param>
public sealed record ExpertiseGain(IReadOnlyList<ExpertiseKind> Kinds, string? Name = null, IReadOnlyList<string>? Of = null);

/// <param name="Attributes">The attributes whose skills may be chosen from now on.</param>
public sealed record StudyGain(int Skills, int Expertises, IReadOnlyList<CosmereAttribute> Attributes);

/// <summary>Powers with a tree of their own that a talent gives.</summary>
/// <param name="Of">The trees' names.</param>
/// <param name="Choose">How many of them the player chooses; null for all.</param>
/// <param name="FullAtOnce">Those that need no goal.</param>
public sealed record PowerGain(IReadOnlyList<string> Of, int? Choose = null, IReadOnlyList<string>? FullAtOnce = null);

/// <summary>What one of the other conditions of a talent asks. One of the values says it.</summary>
/// <param name="Says">The condition in the talent's own words.</param>
/// <param name="Power">A power's tree.</param>
/// <param name="OnlyPathOf">The hero follows no other path of this kind.</param>
/// <param name="ByGm">A thing of the story: the player ticks that the GM agrees.</param>
public sealed record TalentCondition(
    string Says, int? Level = null, int? Ideals = null, IReadOnlyList<string>? Ancestries = null, string? Power = null,
    PathKind? OnlyPathOf = null, bool ByGm = false);

/// <summary>What a talent or a form does to the sheet, as far as it can be counted.</summary>
/// <param name="Records">The talents or forms with this very sentence.</param>
/// <param name="Conditional">It holds only at times: the sentence is shown and nothing is counted.</param>
/// <param name="Skills">Skills the hero gains, each starting with one rank.</param>
/// <param name="AfterIdeal">It holds once this many Ideals are spoken.</param>
public sealed record HeroEffect(
    IReadOnlyList<string> Records, string Says, bool Conditional = false,
    IReadOnlyList<NumberChange>? Numbers = null, IReadOnlyList<AttributeChange>? Attributes = null,
    IReadOnlyList<SkillGain>? Skills = null, IReadOnlyList<ExpertiseGain>? Expertises = null, StudyGain? Study = null,
    CosmereNumber? Unlocks = null, int AfterIdeal = 0, IReadOnlyList<PowerGain>? Powers = null);