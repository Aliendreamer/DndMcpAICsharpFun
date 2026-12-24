using System.Text.Json.Nodes;

using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Features.Ingestion.Programmatic;

namespace DndMcpAICsharpFun.Tests.Programmatic;

public class TextMatchTests
{
    private static JsonNode? N(string json) => JsonNode.Parse(json);

    [Fact]
    public void Text_matching_scoring_and_flattening()
    {
        // Normalize matches python
        {
            using var _ = new AssertionScope();
            foreach (var (input, expected) in new (string, string)[]
            {
                ("well-known", "well-known"),
                ("a- \n b", "ab"), // Python normalize_text gives "ab" (verified); the brief's "a b" was wrong
                ("ob-\r\nject", "ob- ject"), // \r is not in [ \t], so \r\n is not joined (same as Python)
                ("ob-\nject", "object"),
                ("  a \t b\n\nc  ", "a b c"),
            })
                TextMatch.Normalize(input).Should().Be(expected, "{0}", input);
        }

        // Matches strings after normalisation but case sensitive
        {
            TextMatch.Matches(N("\"ob-\\nject  x\""), N("\"object x\"")).Should().BeTrue();
            TextMatch.Matches(N("\"Abc\""), N("\"abc\"")).Should().BeFalse();
        }

        // Matches dicts by key set and recursively
        {
            TextMatch.Matches(N("""{"a":1,"b":"x  y"}"""), N("""{"b":"x y","a":1}""")).Should().BeTrue();
            TextMatch.Matches(N("""{"a":1}"""), N("""{"a":1,"b":2}""")).Should().BeFalse();
            TextMatch.Matches(N("""{"a":1}"""), N("""{"c":1}""")).Should().BeFalse();
            TextMatch.Matches(N("""{"a":{"b":1}}"""), N("""{"a":{"b":2}}""")).Should().BeFalse();
        }

        // Matches lists elementwise with same length
        {
            TextMatch.Matches(N("""["a","b"]"""), N("""["a","b"]""")).Should().BeTrue();
            TextMatch.Matches(N("""["a","b"]"""), N("""["a"]""")).Should().BeFalse();
            TextMatch.Matches(N("""["a","b"]"""), N("""["b","a"]""")).Should().BeFalse();
        }

        // Matches scalars and mismatched kinds
        {
            TextMatch.Matches(null, null).Should().BeTrue();
            TextMatch.Matches(N("null"), N("null")).Should().BeTrue();
            TextMatch.Matches(N("true"), N("true")).Should().BeTrue();
            TextMatch.Matches(N("true"), N("false")).Should().BeFalse();
            TextMatch.Matches(N("true"), N("1")).Should().BeFalse();
            TextMatch.Matches(N("1"), N("1.0")).Should().BeTrue();
            TextMatch.Matches(N("1"), N("2")).Should().BeFalse();
            TextMatch.Matches(N("\"1\""), N("1")).Should().BeFalse();
            TextMatch.Matches(N("[]"), N("{}")).Should().BeFalse();
            TextMatch.Matches(null, N("1")).Should().BeFalse();
        }

        // TokenF1 cases
        {
            TextMatch.TokenF1("a b c", "a b c").Should().Be(1);
            TextMatch.TokenF1("a b", "c d").Should().Be(0);
            TextMatch.TokenF1("", "a").Should().Be(0);
            TextMatch.TokenF1("A b", "a B").Should().Be(1);
            // multiset: common=2, p=2/3, r=2/2 -> f1=0.8
            TextMatch.TokenF1("a a", "a a b").Should().BeApproximately(0.8, 1e-9);
            TextMatch.TokenF1("a", "a a").Should().BeApproximately(2.0 / 3, 1e-9);
        }

        // FlattenText joins string leaves in document order
        {
            TextMatch.FlattenText(N("""{"a":"x","b":[ "y", 3, {"c":"z"} ],"d":null}""")).Should().Be("x y z");
            TextMatch.FlattenText(null).Should().Be("");
            TextMatch.FlattenText(N("\"solo\"")).Should().Be("solo");
        }
    }
}