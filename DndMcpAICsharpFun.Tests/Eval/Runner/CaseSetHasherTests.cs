using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Eval.Runner;
using DndMcpAICsharpFun.Tools.ModelEval.Full;

namespace DndMcpAICsharpFun.Tests.ModelEval;

public class CaseSetHasherTests
{
    private static EvalCase Case(string id, string prompt) => new(
        id, "spell", "manual", prompt, new[] { "t" }, null, new[] { new Fact(new[] { "ok" }) });

    [Fact]
    public void Hash_matches_CaseGenerator_CaseSetHash_for_the_same_input()
    {
        var a = new[] { Case("c1", "p1"), Case("c2", "p2") };
        var b = new[] { Case("c2", "p2"), Case("c1", "p1") };

        var hash = CaseSetHasher.Hash(a, ["phb14", "dmg14"]);

        hash.Should().Be(CaseGenerator.CaseSetHash(a, ["phb14", "dmg14"]));
        hash.Should().Be(CaseSetHasher.Hash(b, ["dmg14", "phb14"]));
    }
}