using System.Globalization;

using DndMcpAICsharpFun.Domain;

namespace DndMcpAICsharpFun.Features.Bastions;

/// <summary>Special facility slots of one contributor.</summary>
public sealed record ContributorSlots(long? HeroId, string Label, int Level, int Total, int Used);

/// <summary>Whether one contributor may take one special facility, and why not.</summary>
public sealed record FacilityOption(long? HeroId, string Facility, bool Qualifies, string? Reason);

/// <summary>State of one pick in the layout; an unqualified pick is kept and flagged.</summary>
public sealed record PickStatus(string Facility, long? HeroId, bool Special, bool Unqualified, string? Reason);

/// <summary>The engine's answer for a layout: slots, options, pick flags, build totals and how they add up.</summary>
public sealed record BastionPlan(
    IReadOnlyList<ContributorSlots> Slots,
    IReadOnlyList<FacilityOption> Options,
    IReadOnlyList<PickStatus> Picks,
    int TotalGp,
    int TotalDays,
    string GpBreakdown,
    string DaysBreakdown,
    IReadOnlyList<string> Warnings);

/// <summary>Pure planning for a Bastion: slots, qualification and build prices, all from the book data passed in.</summary>
public static class BastionEngine
{
    public static BastionPlan Plan(
        BastionLayout layout,
        IReadOnlyList<ContributorFacts> contributors,
        IReadOnlyList<FacilityData> facilities,
        BastionRules rules)
    {
        var warnings = new List<string>();
        if (rules.SlotsByLevel.Count == 0 && contributors.Count > 0)
            warnings.Add("The Special Facility Acquisition table is missing; no special facility slots are known.");

        var byName = facilities.GroupBy(f => f.Name, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

        var options = new List<FacilityOption>();
        foreach (var c in contributors)
        {
            foreach (var f in facilities.Where(f => IsSpecial(f)))
            {
                var reason = Reason(c, f, warnings, quiet: true);
                if (reason is null && Taken(layout, facilities, f.Name))
                    reason = AlreadyIn;
                options.Add(new FacilityOption(c.HeroId, f.Name, reason is null, reason));
            }
        }

        var picks = new List<PickStatus>();
        var counted = new Dictionary<long, int>();
        var unknownIdx = -1;
        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var p in layout.Special)
        {
            var key = p.HeroId ?? unknownIdx;
            var duplicate = !names.Add(p.Facility)
                && !(byName.TryGetValue(p.Facility, out var dup) && dup.AllowMultiple);
            var contributor = contributors.FirstOrDefault(c => c.HeroId == p.HeroId);
            string? reason = null;
            if (contributor is null)
                reason = "Its contributor is no longer linked to this Bastion";
            else if (!byName.TryGetValue(p.Facility, out var data))
                reason = "Facility not found in the book data";
            else
            {
                reason = Reason(contributor, data, warnings, quiet: false);
                if (reason is null && duplicate)
                    reason = AlreadyIn;
                if (reason is null)
                {
                    // Only picks that qualify use a slot, so an unqualified earlier pick never pushes a later one over.
                    counted[key] = counted.GetValueOrDefault(key) + 1;
                    if (counted[key] > SlotsFor(contributor, rules))
                        reason = $"Over the {SlotsFor(contributor, rules)} special facility slot(s) of {contributor.Label}";
                }
            }
            picks.Add(new PickStatus(p.Facility, p.HeroId, true, reason is not null, reason));
        }

        foreach (var b in layout.Basic)
            picks.Add(new PickStatus(b.Facility, null, false, false, null));

        // Only qualifying picks use a slot; flagged ones are shown beside the count, never in it.
        var slots = contributors
            .Select(c => new ContributorSlots(
                c.HeroId, c.Label, c.Level, SlotsFor(c, rules),
                picks.Count(p => p.Special && !p.Unqualified && p.HeroId == c.HeroId)))
            .ToList();

        var freeProblem = FreeBasicsProblem(layout.Basic);
        if (freeProblem is not null)
            warnings.Add(freeProblem);

        var (gp, days, gpText, daysText) = Price(layout, rules, warnings);
        return new BastionPlan(slots, options, picks, gp, days, gpText, daysText, warnings.Distinct().ToList());
    }

    /// <summary>Why <paramref name="facility"/> cannot be added for the contributor, or null when it can.</summary>
    public static string? CanAdd(
        BastionLayout layout,
        IReadOnlyList<ContributorFacts> contributors,
        IReadOnlyList<FacilityData> facilities,
        BastionRules rules,
        long? heroId,
        string facility)
    {
        var data = facilities.FirstOrDefault(f => f.Name.Equals(facility, StringComparison.OrdinalIgnoreCase));
        if (data is null)
            return "Facility not found in the book data";

        if (!IsSpecial(data))
        {
            if (!data.AllowMultiple && layout.Basic.Any(b => b.Facility.Equals(data.Name, StringComparison.OrdinalIgnoreCase)))
                return AlreadyIn;
            return null;
        }

        var contributor = contributors.FirstOrDefault(c => c.HeroId == heroId);
        if (contributor is null)
            return "That contributor is not part of this Bastion";
        if (!data.AllowMultiple && Taken(layout, facilities, data.Name))
            return AlreadyIn;
        var reason = Reason(contributor, data, [], quiet: true);
        if (reason is not null)
            return reason;
        var total = SlotsFor(contributor, rules);
        var used = Plan(layout, contributors, facilities, rules).Picks
            .Count(p => p.Special && !p.Unqualified && p.HeroId == heroId);
        return used >= total ? $"No free special facility slot for {contributor.Label} ({used} of {total} used)" : null;
    }

    /// <summary>
    /// Why a basic facility cannot be added at <paramref name="space"/> (with <paramref name="free"/> marking it as one of
    /// the two free starting ones), or null when it can. Basic facilities have no slots; only duplicates (unless
    /// AllowMultiple) and the free-starting-pair rule apply.
    /// </summary>
    public static string? CanAddBasic(
        BastionLayout layout, IReadOnlyList<FacilityData> facilities, string facility, FacilitySpace space, bool free)
    {
        var data = facilities.FirstOrDefault(f => f.Name.Equals(facility, StringComparison.OrdinalIgnoreCase));
        if (data is null || IsSpecial(data))
            return "Basic facility not found in the book data";
        if (!data.AllowMultiple && layout.Basic.Any(b => b.Facility.Equals(data.Name, StringComparison.OrdinalIgnoreCase)))
            return AlreadyIn;
        if (!free)
            return null;
        return FreeBasicsProblem([.. layout.Basic, new BasicPick(data.Name, space, true)]);
    }

    /// <summary>The two free basics must be exactly one Cramped and one Roomy (by the space they were built at).</summary>
    private static string? FreeBasicsProblem(IReadOnlyList<BasicPick> basics)
    {
        var free = basics.Where(b => b.Free).Select(b => b.BuiltAs ?? b.Space).ToList();
        if (free.Count == 0)
            return null;
        if (free.Count > 2)
            return $"Only two basic facilities are free (one Cramped, one Roomy); {free.Count} are marked free.";
        var cramped = free.Count(s => s == FacilitySpace.Cramped);
        var roomy = free.Count(s => s == FacilitySpace.Roomy);
        return cramped > 1 || roomy > 1 || cramped + roomy < free.Count
            ? "The free basic facilities must be one Cramped and one Roomy."
            : null;
    }

    private const string AlreadyIn = "Already in this Bastion";

    private static bool IsSpecial(FacilityData f) => f.Type == FacilityType.Special;

    private static bool Taken(BastionLayout layout, IReadOnlyList<FacilityData> facilities, string name)
    {
        var data = facilities.FirstOrDefault(f => f.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        if (data is { AllowMultiple: true })
            return false;
        return layout.Special.Any(p => p.Facility.Equals(name, StringComparison.OrdinalIgnoreCase));
    }

    private static int SlotsFor(ContributorFacts c, BastionRules rules) =>
        c.NotContributing is null ? SlotsFor(c.Level, rules) : 0;

    private static int SlotsFor(int level, BastionRules rules)
    {
        var row = rules.SlotsByLevel.Where(r => r.Level <= level).OrderBy(r => r.Level).LastOrDefault();
        return row?.Count ?? 0;
    }

    /// <summary>The first reason the contributor does not qualify (level, then prerequisites); null when it does.</summary>
    private static string? Reason(ContributorFacts c, FacilityData f, List<string> warnings, bool quiet)
    {
        if (c.NotContributing is not null)
            return c.NotContributing;
        if (c.Level < f.Level)
            return $"Needs character level {f.Level} ({c.Label} is level {c.Level})";

        foreach (var p in f.Prerequisites)
        {
            switch (p.Kind)
            {
                case PrerequisiteKind.Focus:
                    var ok = p.AnyFocus
                        ? c.HasAnyFocus
                        : c.AnyFocus || p.Foci.Any(c.Foci.Contains);
                    if (!ok)
                    {
                        var accepted = p.AnyFocus ? [BastionKindText.AnyFocusLabel] : p.Foci.Select(x => x.Label()).ToList();
                        return Wording(p, $"Needs a spellcasting focus ({string.Join(" or ", accepted)})");
                    }
                    break;
                case PrerequisiteKind.Expertise:
                    if (!c.Expertise)
                        return Wording(p, "Needs Expertise in a skill");
                    break;
                case PrerequisiteKind.FightingStyle:
                    if (!c.FightingStyle)
                        return Wording(p, "Needs a Fighting Style or Unarmored Defense feature");
                    break;
                default:
                    if (!quiet)
                        warnings.Add($"{f.Name}: a prerequisite of a kind this page does not know is not checked.");
                    break;
            }
        }

        return null;
    }

    private static string Wording(Prerequisite p, string fallback) =>
        string.IsNullOrWhiteSpace(p.Label) ? fallback : $"{fallback}: {p.Label}";

    private static (int Gp, int Days, string GpText, string DaysText) Price(
        BastionLayout layout, BastionRules rules, List<string> warnings)
    {
        var gpItems = new List<string>();
        var dayItems = new List<string>();
        var gp = 0;
        var days = 0;

        foreach (var b in layout.Basic)
        {
            var builtAs = b.BuiltAs ?? b.Space;
            if (!b.Free)
            {
                if (rules.AddCost.TryGetValue(builtAs, out var add))
                {
                    gp += add.Gp;
                    days += add.Days;
                    gpItems.Add($"{b.Facility} ({builtAs}) {N(add.Gp)}");
                    dayItems.Add($"{b.Facility} ({builtAs}) {N(add.Days)}");
                }
                else
                {
                    warnings.Add($"No add price for a {builtAs} basic facility in the data; {b.Facility} is counted as 0.");
                }
            }

            var cur = builtAs;
            for (var i = 0; i < 10 && cur != b.Space; i++)
            {
                var step = rules.Enlarge.FirstOrDefault(e => e.From == cur);
                if (step is null)
                {
                    warnings.Add($"No enlarge price from {cur} in the data; {b.Facility} enlarge step is counted as 0.");
                    break;
                }

                gp += step.Gp;
                days += step.Days;
                gpItems.Add($"{b.Facility} enlarged {step.From}→{step.To} {N(step.Gp)}");
                dayItems.Add($"{b.Facility} enlarged {step.From}→{step.To} {N(step.Days)}");
                cur = step.To;
            }
        }

        string Text(int total, string unit, List<string> items) =>
            items.Count > 0
                ? $"{N(total)} {unit} = {string.Join(" + ", items)}"
                    + (layout.Basic.Any(b => b.Free)
                        ? "; free: " + string.Join(", ", layout.Basic.Where(b => b.Free).Select(b => $"{b.Facility} ({b.BuiltAs ?? b.Space})"))
                        : "")
                : layout.Basic.Count > 0
                    ? "Free: " + string.Join(", ", layout.Basic.Select(b => $"{b.Facility} ({b.Space})"))
                    : $"0 {unit}: no basic facilities";

        return (gp, days, Text(gp, "GP", gpItems), Text(days, "days", dayItems));
    }

    private static string N(int value) => value.ToString("N0", CultureInfo.InvariantCulture);
}
