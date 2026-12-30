using System.Text.Json.Serialization;

using DndMcpAICsharpFun.Features.Cosmere.Heroes;

namespace DndMcpAICsharpFun.Features.Cosmere.Play;

/// <summary>What a handbook says about tests, rests and injuries: the part <c>play</c> of its rules list. Every number and
/// name of it is there, with its sentence, and none is in code.</summary>
/// <param name="PlotDie">The faces of the plot die, each as likely as the others.</param>
/// <param name="OpportunityFrom">The lowest face of the d20 that gives an Opportunity.</param>
/// <param name="ComplicationTo">The highest face of the d20 that gives a Complication.</param>
/// <param name="Exhausted">The record of the condition that takes its number off every test.</param>
/// <param name="HelpSkill">The skill that helps the others at a rest.</param>
public sealed record PlayRules(
    IReadOnlyList<PlotFace> PlotDie, int OpportunityFrom, int ComplicationTo,
    IReadOnlyList<Spending> Opportunities, IReadOnlyList<Spending> Complications,
    string Exhausted, string HelpSkill, InjuryRules Injuries, IReadOnlyList<Proof> Proofs);

[JsonConverter(typeof(JsonStringEnumConverter<PlotKind>))]
public enum PlotKind { Blank, Opportunity, Complication }

/// <param name="Bonus">What it adds to the test.</param>
public sealed record PlotFace(PlotKind Kind, int Bonus = 0);

/// <summary>One thing an Opportunity or a Complication can be spent on.</summary>
/// <param name="Id">What the log keeps, so it is never renamed.</param>
/// <param name="Focus">How the focus of the hero who rolled changes; 0 for what only the table can do.</param>
public sealed record Spending(string Id, string Name, Proof Proof, int Focus = 0);

/// <param name="PenaltyEach">What each injury the hero has takes off the roll.</param>
/// <param name="EffectDie">The die for one of the suggested effects.</param>
/// <param name="Rows">From the worst to the lightest.</param>
public sealed record InjuryRules(int PenaltyEach, int EffectDie, IReadOnlyList<InjuryRow> Rows, IReadOnlyList<InjuryEffect> Effects);

/// <summary>What ends an injury.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<InjuryEnd>))]
public enum InjuryEnd { Days, LongRest, Never, Death }

/// <param name="Id">What a hero's injury keeps, so it is never renamed.</param>
/// <param name="From">The lowest result of the row; null for the worst one.</param>
/// <param name="Dice">How many dice of <paramref name="Size"/> say the days.</param>
public sealed record InjuryRow(string Id, int? From, string Name, InjuryEnd End, Proof Proof, int Dice = 0, int Size = 0);

/// <param name="Condition">The record of the condition it gives; null when it is none.</param>
/// <param name="Amount">The condition's number, where it has one.</param>
public sealed record InjuryEffect(int From, int To, string Name, Proof Proof, string? Condition = null, int Amount = 0);