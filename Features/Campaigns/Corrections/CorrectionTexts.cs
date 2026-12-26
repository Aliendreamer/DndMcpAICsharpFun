using System.Text.Json;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.Gifts;

namespace DndMcpAICsharpFun.Features.Campaigns.Corrections;

/// <summary>The hit points before and after a correction. The "typed" marks say which the DM typed; the other one only
/// followed the new maximum.</summary>
public sealed record HpChange(int Hp, int NewHp, int TempHp, int NewTempHp, bool HpTyped = false, bool TempTyped = false);

/// <summary>The text everyone reads and the one only the hero's owner and the DMs read; null: no such entry.</summary>
public sealed record CorrectionText(string? Open, string? Secret);

/// <summary>
/// Writes a correction's entries for the History. Pure. The open text is the difference of the two sheets as other players
/// see them (<see cref="SecretItems"/>); what only the whole sheets differ in goes to the secret text, and so does a number
/// that moved while a secret item changed and whose breakdown names one.
/// </summary>
public static class CorrectionTexts
{
    private const string CurrentHp = "Current hit points";
    private const string TempHp = "Temporary hit points";

    public static CorrectionText Of(CharacterSheet before, CharacterSheet after, HpChange hp, string reason)
    {
        var secretNames = before.Equipment.Concat(after.Equipment).Where(l => l.Secret).Select(l => l.Name.Trim())
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
        var moved = SecretPart(before, secretNames).SequenceEqual(SecretPart(after, secretNames), StringComparer.Ordinal)
            ? new HashSet<string>()
            : Explained(before, after, secretNames);

        var all = SheetChanges.Between(before, after).ToList();
        var open = SheetChanges.Between(AsOthersSee(before, secretNames), AsOthersSee(after, secretNames))
            .Where(line => all.Contains(line) && !moved.Any(label => line.StartsWith(label + ":", StringComparison.Ordinal)))
            .ToList();

        void Points(string label, int was, int now, bool hidden)
        {
            if (was == now) return;
            var line = SheetChanges.Line(label, was, now);
            all.Add(line);
            if (!hidden) open.Add(line);
        }

        Points(CurrentHp, hp.Hp, hp.NewHp, !hp.HpTyped && moved.Contains(SheetChanges.MaxHitPoints));
        Points(TempHp, hp.TempHp, hp.NewTempHp, false);

        var secret = all.ToList();
        foreach (var line in open) secret.Remove(line);

        // A reason may name the item, so it goes where nobody else reads it.
        var why = reason.Trim();
        return new CorrectionText(
            Text(open, secret.Count == 0 ? why : ""), Text(secret, secret.Count == 0 ? "" : why));
    }

    private static string? Text(List<string> lines, string reason)
    {
        if (lines.Count == 0) return null;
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

    // What of a sheet only the hero's owner and the DMs see: the secret lines, and where their names are used.
    private static IEnumerable<string> SecretPart(CharacterSheet sheet, HashSet<string> secretNames)
    {
        var open = OpenNames(sheet);
        bool Hidden(string name) => secretNames.Contains(name.Trim()) && !open.Contains(name.Trim());

        return sheet.Equipment.Where(l => l.Secret).Select(l => l.ToString())
            .Concat(sheet.AttunedItems.Where(Hidden).Select(a => "attuned " + a.Trim()))
            .Concat(Hidden(sheet.WornArmor?.ArmorName ?? "") ? ["worn " + sheet.WornArmor!.ArmorName.Trim()] : [])
            .Order(StringComparer.Ordinal);
    }

    private static HashSet<string> OpenNames(CharacterSheet sheet) =>
        sheet.Equipment.Where(l => !l.Secret).Select(l => l.Name.Trim()).ToHashSet(StringComparer.OrdinalIgnoreCase);

    // The labels of the numbers that move with a secret item, from the engine's texts of how each is worked out.
    private static HashSet<string> Explained(CharacterSheet before, CharacterSheet after, HashSet<string> secretNames)
    {
        var keys = new[] { before, after }
            .SelectMany(s => s.Derived?.Breakdowns ?? [])
            .Where(b => secretNames.Any(n => b.Value.Contains(n, StringComparison.OrdinalIgnoreCase)))
            .Select(b => b.Key)
            .ToHashSet(StringComparer.Ordinal);
        var moved = new HashSet<string>();
        void Add(bool when, params string[] labels)
        {
            if (when) moved.UnionWith(labels);
        }

        Add(keys.Contains("STR"), SheetChanges.Strength);
        Add(keys.Contains("DEX"), SheetChanges.Dexterity, SheetChanges.ArmorClass, SheetChanges.Initiative);
        Add(keys.Contains("CON"), SheetChanges.Constitution, SheetChanges.MaxHitPoints);
        foreach (var (key, label) in new[]
                 { ("INT", SheetChanges.Intelligence), ("WIS", SheetChanges.Wisdom), ("CHA", SheetChanges.Charisma) })
            Add(keys.Contains(key), label, SheetChanges.SpellSaveDc, SheetChanges.SpellAttack);
        Add(keys.Contains("maxHp"), SheetChanges.MaxHitPoints);
        Add(keys.Contains("ac") || before.Derived?.ItemArmorClass != after.Derived?.ItemArmorClass, SheetChanges.ArmorClass);
        Add(keys.Contains("speed"), SheetChanges.Speed);
        Add(keys.Contains("initiative"), SheetChanges.Initiative);
        Add(keys.Contains("saveDc"), SheetChanges.SpellSaveDc);
        Add(keys.Contains("spellAttack"), SheetChanges.SpellAttack);
        Add(before.ItemProficiencyBonus != after.ItemProficiencyBonus,
            SheetChanges.ItemProficiency, SheetChanges.SpellSaveDc, SheetChanges.SpellAttack);
        // A shield or a +N armour that is secret by name.
        Add(secretNames.Any(n => n.Contains("Shield", StringComparison.OrdinalIgnoreCase)), SheetChanges.Shield);
        Add(secretNames.Any(n => n.Contains('+')), SheetChanges.ArmorMagicBonus);
        return moved;
    }

    // As SecretItems shows it, and without the names that are secret on the other side only: an editor may leave the
    // attunement or the worn armour of an item it removed.
    private static CharacterSheet AsOthersSee(CharacterSheet sheet, HashSet<string> secretNames)
    {
        if (secretNames.Count == 0) return sheet;
        var open = OpenNames(sheet);
        var seen = JsonSerializer.Deserialize<CharacterSheet>(
            JsonSerializer.Serialize(SecretItems.For(sheet, seesSecrets: false)))!;
        seen.AttunedItems.RemoveAll(a => secretNames.Contains(a.Trim()) && !open.Contains(a.Trim()));
        var worn = seen.WornArmor?.ArmorName.Trim() ?? "";
        if (secretNames.Contains(worn) && !open.Contains(worn)) seen.WornArmor!.ArmorName = "";
        return seen;
    }
}
