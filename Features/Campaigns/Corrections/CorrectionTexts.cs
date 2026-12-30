using DndMcpAICsharpFun.Domain;

namespace DndMcpAICsharpFun.Features.Campaigns.Corrections;

/// <summary>The hit points before and after a correction, as the page shows them.</summary>
public sealed record HpChange(int Hp, int NewHp, int TempHp, int NewTempHp, bool HpTyped = false, bool TempTyped = false);

/// <summary>The text everyone reads and the one only the hero's owner and the DMs read; null: no such entry.</summary>
public sealed record CorrectionText(string? Open, string? Secret);

/// <summary>
/// Writes a correction's entries for the History. Pure. When either sheet has a secret item, the text everyone reads is
/// the difference of <see cref="Open"/> values only, what no item can move; all else, and the reason, goes to the secret
/// text. Who moved a number can't be told reliably, so it is never asked.
/// </summary>
public static class CorrectionTexts
{
    public const int ReasonMax = 500;

    private const string CurrentHp = "Current hit points";
    private const string TempHp = "Temporary hit points";

    public static CorrectionText Of(CharacterSheet before, CharacterSheet after, HpChange hp, string reason)
    {
        var hidden = before.Equipment.Concat(after.Equipment).Any(l => l.Secret);
        var all = SheetChanges.Between(before, after).ToList();
        var open = hidden ? SheetChanges.Between(Open(before), Open(after)).ToList() : [.. all];

        void Points(string label, int was, int now)
        {
            if (was == now) return;
            var line = SheetChanges.Line(label, was, now);
            all.Add(line);
            if (!hidden) open.Add(line);
        }

        Points(CurrentHp, hp.Hp, hp.NewHp);
        Points(TempHp, hp.TempHp, hp.NewTempHp);
        return Split(all, open, hidden, reason);
    }

    /// <summary>The two texts of these changes.</summary>
    /// <param name="open">Those of <paramref name="all"/> that everyone may read.</param>
    /// <param name="hidden">There is a secret item, so the reason is not for everyone either.</param>
    internal static CorrectionText Split(IReadOnlyList<string> all, IReadOnlyList<string> open, bool hidden, string reason)
    {
        if (all.Count == 0) return new CorrectionText(null, null);
        var secret = all.ToList();
        foreach (var line in open) secret.Remove(line);

        // A reason may name or describe a secret item, so with one only the DMs and the player read it.
        var why = reason.Trim();
        if (why.Length > ReasonMax) why = why[..ReasonMax];
        return new CorrectionText(Text(open, hidden ? "" : why), Text(secret, hidden ? why : "", alone: hidden));
    }

    // What no item can move, and the open items. A property added to the sheet is not copied here, so it is secret until
    // someone lists it.
    private static CharacterSheet Open(CharacterSheet sheet) => new()
    {
        Race = sheet.Race,
        Classes = sheet.Classes,
        Background = sheet.Background,
        Alignment = sheet.Alignment,
        ExperiencePoints = sheet.ExperiencePoints,
        SpellcastingAbility = sheet.SpellcastingAbility,
        SpellSlots = sheet.SpellSlots,
        SpellsKnown = sheet.SpellsKnown,
        ArmorProficiencies = sheet.ArmorProficiencies,
        WeaponProficiencies = sheet.WeaponProficiencies,
        ToolProficiencies = sheet.ToolProficiencies,
        Languages = sheet.Languages,
        SkillProficiencies = sheet.SkillProficiencies,
        Features = sheet.Features,
        ResolvedChoices = sheet.ResolvedChoices,
        Equipment = [.. sheet.Equipment.Where(l => !l.Secret)],
    };

    // Null: no entry. With <paramref name="alone"/>, a reason makes an entry also without a line.
    private static string? Text(IReadOnlyList<string> lines, string reason, bool alone = false)
    {
        if (lines.Count == 0) return alone && reason.Length > 0 ? $"Reason: {reason}" : null;
        var end = reason.Length == 0 ? "" : $"\nReason: {reason}";
        var text = string.Join('\n', lines) + end;
        if (text.Length <= HistoryRepository.BodyMax) return text;

        // Room for the reason and the line that says how much was cut.
        var room = HistoryRepository.BodyMax - end.Length - 40;
        var kept = 0;
        for (var length = 0; kept < lines.Count && length + lines[kept].Length + 1 <= room; kept++)
            length += lines[kept].Length + 1;
        return string.Join('\n', lines.Take(kept).Append($"… and {lines.Count - kept} more lines")) + end;
    }
}