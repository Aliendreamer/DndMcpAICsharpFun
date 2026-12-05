using System.Security.Cryptography;
using System.Text;
using DndMcpAICsharpFun.Features.Retrieval;
using Microsoft.ML.Tokenizers;

namespace DndMcpAICsharpFun.Tests.Retrieval;

/// <summary>
/// Characterization of the (query, passage) -> input_ids / token_type_ids encoding fed to the ONNX
/// cross-encoder, pinned so a tokenizer-library upgrade cannot silently change ranking. The attention
/// mask is all ones of the same length (no padding), so the length pins it. Pinned against
/// Microsoft.ML.Tokenizers 0.22.0. The long case (truncated to 512) is pinned by SHA-256 of the
/// comma-joined ids / type ids. Two vocabularies: a small synthetic one (always runs) and the real
/// ms-marco-MiniLM vocab from models/ (git-ignored; that test is a no-op when the file is absent).
/// </summary>
public sealed class CrossEncoderRerankerTokenizationTests : IDisposable
{
    private sealed record Case(string Name, int Length, string? Ids, string? Types, string? IdsSha, string? TypesSha);

    private static readonly string[] Vocab =
    [
        "[PAD]", "[UNK]", "[CLS]", "[SEP]", "[MASK]",
        "the", "dragon", "breathes", "fire", "roll", "damage", "how", "much", "does", "a",
        "2", "##d", "##6", "+", "3", "mor", "##den", "##kaine", "##n", "'", "s", ".", ",", "?", "!", "\u2019",
        "cafe", "ancient", "red", "wizard", "casts", "magic", "missile"
    ];

    private static readonly string LongPassage = string.Concat(Enumerable.Repeat("The dragon breathes fire. ", 200));

    private static readonly (string Name, string Query, string Passage)[] Inputs =
    [
        ("plain", "the dragon breathes fire", "a wizard casts magic missile"),
        ("punct", "how much damage? roll, roll!", "fire, fire. magic's missile"),
        ("dice", "roll 2d6+3", "the dragon breathes 2d6+3 fire damage"),
        ("unicode", "Mordenkain\u00e9n\u2019s cafe\u0301", "Caf\u00e9 Mordenkainen\u2019s"),
        ("mixed", "ThE DRAGON Breathes FIRE", "Ancient RED Dragon"),
        ("long", "the dragon", LongPassage),
    ];

    private static readonly Case[] Synthetic =
    [
        new("plain", 12, "2,5,6,7,8,3,14,34,35,36,37,3", "0,0,0,0,0,0,1,1,1,1,1,1", null, null),
        new("punct", 19, "2,11,12,10,28,9,27,9,29,3,8,27,8,26,36,24,25,37,3", "0,0,0,0,0,0,0,0,0,0,1,1,1,1,1,1,1,1,1", null, null),
        new("dice", 17, "2,9,15,16,17,19,3,5,6,7,15,16,17,19,8,10,3", "0,0,0,0,0,0,0,1,1,1,1,1,1,1,1,1,1", null, null),
        new("unicode", 14, "2,1,30,25,1,3,1,20,21,22,23,30,25,3", "0,0,0,0,0,0,1,1,1,1,1,1,1,1", null, null),
        new("mixed", 10, "2,5,6,7,8,3,32,33,6,3", "0,0,0,0,0,0,1,1,1,1", null, null),
        new("long", 512, null, null, "018c485c7fb7f68210fbf001c9ed72ee9da862ec2eba193539cebb92ffdc8b61", "60b6a8e821089c3fa281c25ee2dc494378d206e82d37ba63100b34ddc3135ec3"),
    ];

    private static readonly Case[] RealVocab =
    [
        new("plain", 13, "101,1996,5202,7200,2015,2543,102,1037,10276,23942,3894,7421,102", "0,0,0,0,0,0,0,1,1,1,1,1,1", null, null),
        new("punct", 19, "101,2129,2172,4053,1029,4897,1010,4897,999,102,2543,1010,2543,1012,3894,1005,1055,7421,102", "0,0,0,0,0,0,0,0,0,0,1,1,1,1,1,1,1,1,1", null, null),
        new("dice", 16, "101,4897,14134,2575,1017,102,1996,5202,7200,2015,14134,2575,1017,2543,4053,102", "0,0,0,0,0,0,1,1,1,1,1,1,1,1,1,1", null, null),
        new("unicode", 14, "101,100,1521,1055,100,102,100,22822,4181,11151,10224,1521,1055,102", "0,0,0,0,0,0,1,1,1,1,1,1,1,1", null, null),
        new("mixed", 11, "101,1996,5202,7200,2015,2543,102,3418,2417,5202,102", "0,0,0,0,0,0,0,1,1,1,1", null, null),
        new("long", 512, null, null, "90685a181a6ad43a9c7cde8685187b3f128323b3b430a240cb47e5cf5fa51d9b", "60b6a8e821089c3fa281c25ee2dc494378d206e82d37ba63100b34ddc3135ec3"),
    ];

    private readonly string _vocabPath = Path.Combine(Path.GetTempPath(), $"vocab-{Guid.NewGuid():N}.txt");

    public void Dispose() => File.Delete(_vocabPath);

    [Fact]
    public void Encode_SyntheticVocab_MatchesPinnedIds()
    {
        File.WriteAllLines(_vocabPath, Vocab);
        AssertAll(CrossEncoderReranker.CreateTokenizer(_vocabPath), Synthetic);
    }

    [Fact]
    public void Encode_RealMiniLmVocab_MatchesPinnedIds()
    {
        var real = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory,
            "../../../../models/ms-marco-MiniLM-L-6-v2/vocab.txt"));
        if (!File.Exists(real)) return; // models/ is git-ignored; only pinned where the model is downloaded
        AssertAll(CrossEncoderReranker.CreateTokenizer(real), RealVocab);
    }

    private static void AssertAll(BertTokenizer tokenizer, Case[] expected)
    {
        Assert.Equal(Inputs.Length, expected.Length);
        for (var i = 0; i < expected.Length; i++)
        {
            var (name, query, passage) = Inputs[i];
            var c = expected[i];
            Assert.Equal(name, c.Name);
            var (ids, types) = CrossEncoderReranker.Encode(tokenizer, query, passage);
            Assert.True(ids.Length == c.Length, $"{name}: length {ids.Length} != {c.Length}");
            Assert.Equal(ids.Length, types.Length);
            if (c.Ids is not null)
            {
                Assert.True(c.Ids == string.Join(",", ids), $"{name}: ids {string.Join(",", ids)}");
                Assert.True(c.Types == string.Join(",", types), $"{name}: types {string.Join(",", types)}");
            }
            else
            {
                Assert.Equal(c.IdsSha, Sha(string.Join(",", ids)));
                Assert.Equal(c.TypesSha, Sha(string.Join(",", types)));
            }
        }
    }

    private static string Sha(string s) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(s))).ToLowerInvariant();
}
