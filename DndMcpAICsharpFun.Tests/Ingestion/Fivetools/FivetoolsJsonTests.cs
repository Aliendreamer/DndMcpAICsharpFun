using System.Text.Json;

using AwesomeAssertions;

using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Ingestion.FivetoolsIngestion;

using Xunit;

public class FivetoolsJsonTests
{
    [Fact]
    public void StripMarkup_returns_plain_label()
    {
        using var _ = new AwesomeAssertions.Execution.AssertionScope();
        foreach (var (input, expected) in new (string, string)[]
        {
            ("{@filter 1st|spells|level=1|class=Wizard}", "1st"),
            ("{@filter Cantrips Known|spells|level=0|class=Wizard}", "Cantrips Known"),
            ("{@dice 1d6}", "1d6"),
            ("Dragon", "Dragon"),
        })
            FivetoolsJson.StripMarkup(input).Should().Be(expected, "{0}", input.Replace("{", "{{").Replace("}", "}}"));
    }
}