using System.Security.Cryptography;
using System.Text;

namespace DndMcpAICsharpFun.Features.Eval.Runner;

internal static class CaseSetHasher
{
    public static string Hash(IEnumerable<EvalCase> cases, IReadOnlyList<string> books)
    {
        var lines = cases.Select(c => $"{c.Id}|{c.Prompt}").OrderBy(s => s, StringComparer.Ordinal)
            .Concat(books.OrderBy(b => b, StringComparer.Ordinal));
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(string.Join("\n", lines)));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }
}