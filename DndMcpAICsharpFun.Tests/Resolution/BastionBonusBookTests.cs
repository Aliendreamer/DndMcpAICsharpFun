using System.Text.Json;
using System.Text.RegularExpressions;

using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Entities;
using DndMcpAICsharpFun.Tests.PopularBuilds;

namespace DndMcpAICsharpFun.Tests.Resolution;

/// <summary>The <c>bastionBonuses</c> of the book files against the same files.</summary>
public sealed partial class BastionBonusBookTests
{
    private static readonly string[] NumberWords =
        ["zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine", "ten"];

    // The scan reads the 0 of "d10" as a letter; the list has it right.
    private static string Letters(string text) =>
        MisreadZero().Replace(string.Concat(text.Where(char.IsLetterOrDigit)), "0").ToLowerInvariant();

    [GeneratedRegex(@"(?<=d\d)O")]
    private static partial Regex MisreadZero();

    [GeneratedRegex(@"\{@\w+ ([^}|]*)[^}]*\}")]
    private static partial Regex Tag();

    private static IEnumerable<string> Strings(JsonElement e) => e.ValueKind switch
    {
        JsonValueKind.String => [Tag().Replace(e.GetString()!, "$1")],
        JsonValueKind.Array => e.EnumerateArray().SelectMany(Strings),
        JsonValueKind.Object => e.EnumerateObject().SelectMany(p => Strings(p.Value)),
        _ => [],
    };

    private static string Entries(EntityEnvelope entity) =>
        entity.Fields.TryGetProperty("entries", out var found) ? string.Join(' ', Strings(found)) : string.Empty;

    /// <summary>Whether a number stands in the text on its own, in digits or as a word.</summary>
    private static bool Says(string text, int number) => Regex.IsMatch(
        text, $@"\b({number}{(number < NumberWords.Length ? "|" + NumberWords[number] : "")})\b", RegexOptions.IgnoreCase);

    [Fact]
    public async Task Every_listed_bonus_quotes_its_book_and_every_number_is_in_a_quote()
    {
        using var _ = new AssertionScope();
        var listed = 0;
        foreach (var path in Directory.GetFiles(CanonicalBooks.Dir(), "*.json")
                     .Where(p => !Path.GetFileNameWithoutExtension(p).Contains('.')))
        {
            var file = await new CanonicalJsonLoader().LoadAsync(path, TestContext.Current.CancellationToken);
            if (file.BastionBonuses.Count == 0) continue;
            var entities = file.Entities.ToDictionary(e => e.Id, StringComparer.Ordinal);

            foreach (var bonus in file.BastionBonuses)
            {
                listed++;
                var own = Entries(entities[bonus.EntityId]);
                // A facility names a gift the book describes elsewhere (a charm of chapter 3): its words count too, also
                // when they stand in the entry of the gift before it.
                var named = file.Entities
                    .Where(e => e.Type == EntityType.Lore && own.Contains(bonus.Name, StringComparison.Ordinal))
                    .Where(e => e.Name == bonus.Name || Entries(e).Contains(bonus.Name, StringComparison.Ordinal))
                    .Select(Entries);
                var texts = named.Prepend(own).Select(Letters).ToList();
                foreach (var sentence in bonus.Sentences)
                    texts.Should().Contain(t => t.Contains(Letters(sentence)), "{0} quotes the book", bonus.Key);

                var quoted = string.Join(' ', bonus.Sentences);
                var effect = bonus.Effect;
                // One of something is often only said by "a" or "once".
                foreach (var number in new[] { bonus.Days, bonus.Uses, effect.PerLevel, effect.MaxSlotLevel, effect.Count }
                             .OfType<int>().Where(n => n > 1))
                    Says(quoted, number).Should().BeTrue("a sentence of {0} says {1}", bonus.Key, number);
                if (effect.Spell is { } spell)
                    quoted.Should().Contain(spell, "a sentence of {0} names it", bonus.Key);
                // What can be picked may stand in a table of the facility, which is not quoted.
                foreach (var pick in effect.From ?? [])
                    (quoted + " " + own).Should().Contain(pick, "{0} offers what the book offers", bonus.Key);
            }
        }

        listed.Should().BePositive("the 2024 Dungeon Master's Guide lists what its facilities give");
    }
}