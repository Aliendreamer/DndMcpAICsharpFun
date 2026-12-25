using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;

using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Entities;
using DndMcpAICsharpFun.Tests.PopularBuilds;

namespace DndMcpAICsharpFun.Tests.Resolution;

/// <summary>The <c>itemCharges</c> of the book files against the same files.</summary>
public sealed partial class ItemChargeBookTests
{
    private static string Letters(string text) => string.Concat(text.Where(char.IsLetterOrDigit)).ToLowerInvariant();

    // "{@dice 1d6 + 1}" reads "1d6 + 1".
    [GeneratedRegex(@"\{@\w+ ([^}|]*)[^}]*\}")]
    private static partial Regex Tag();

    [GeneratedRegex(@"\s*\+\s*")]
    private static partial Regex Plus();

    private static IEnumerable<string> Strings(JsonElement e) => e.ValueKind switch
    {
        JsonValueKind.String => [Tag().Replace(e.GetString()!, "$1")],
        JsonValueKind.Array => e.EnumerateArray().SelectMany(Strings),
        JsonValueKind.Object => e.EnumerateObject().SelectMany(p => Strings(p.Value)),
        _ => [],
    };

    /// <summary>Whether a number or a dice text stands in the text on its own, not inside a longer one.</summary>
    private static bool Says(string text, string value) =>
        Regex.IsMatch(Plus().Replace(text, "+"), $@"(?<![0-9d+]){Regex.Escape(value)}(?![0-9d+])", RegexOptions.IgnoreCase);

    private static Task<CanonicalJsonFile> LoadAsync(string path) =>
        new CanonicalJsonLoader().LoadAsync(path, TestContext.Current.CancellationToken);

    [Fact]
    public async Task Every_listed_charge_quotes_its_item_and_every_number_is_in_a_quote()
    {
        using var _ = new AssertionScope();
        // A book's file has one dot; its sidecars (.overrides, .report, ...) have two.
        foreach (var path in Directory.GetFiles(CanonicalBooks.Dir(), "*.json")
                     .Where(p => !Path.GetFileNameWithoutExtension(p).Contains('.')))
        {
            var file = await LoadAsync(path);
            if (file.ItemCharges.Count == 0) continue;
            var entities = file.Entities.ToDictionary(e => e.Id, StringComparer.Ordinal);

            foreach (var item in file.ItemCharges)
            {
                var entries = entities[item.EntityId].Fields.TryGetProperty("entries", out var found)
                    ? Letters(string.Join(' ', Strings(found)))
                    : string.Empty;
                foreach (var sentence in item.Sentences)
                    entries.Should().Contain(Letters(sentence), "{0} quotes its own text", item.EntityId);

                var quoted = string.Join(' ', item.Sentences);
                var numbers = new List<string> { item.Charges.ToString(CultureInfo.InvariantCulture) };
                // Of one charge a book says "its expended charge", not "all".
                if (item.Regain is { } regain && !(regain == CanonicalItemCharge.All && item.Charges == 1))
                    numbers.Add(regain);
                foreach (var outcome in item.LastCharge?.Outcomes ?? [])
                {
                    if (outcome.On is { } on) numbers.Add(on.ToString(CultureInfo.InvariantCulture));
                    if (outcome.Regain is { } back) numbers.Add(back);
                }

                foreach (var number in numbers)
                    Says(quoted, number).Should().BeTrue("a sentence of {0} says {1}", item.EntityId, number);
            }
        }
    }

    [Fact]
    public async Task Both_dungeon_masters_guides_count_the_wand_of_fireballs()
    {
        using var _ = new AssertionScope();
        foreach (var book in new[] { "dmg14", "dmg24" })
        {
            var file = await LoadAsync(Path.Combine(CanonicalBooks.Dir(), $"{book}.json"));
            var wand = file.ItemCharges.SingleOrDefault(c => c.EntityId == $"{book}.magicitem.wand-of-fireballs");

            wand.Should().NotBeNull("{0} lists it", book);
            if (wand is null) continue;
            (wand.Charges, wand.Regain, wand.When).Should().Be((7, "1d6+1", ChargeTime.Dawn));
            wand.LastCharge?.Outcomes.Should().ContainSingle(o => o.On == 1 && o.Result == ChargeOutcome.Destroyed);
        }
    }
}