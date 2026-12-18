using System.Security.Cryptography;

namespace DndMcpAICsharpFun.Features.Dice;

public interface IRandomSource
{
    int Next(int minInclusive, int maxExclusive);
}

public sealed class CryptoRandomSource : IRandomSource
{
    public int Next(int minInclusive, int maxExclusive) => RandomNumberGenerator.GetInt32(minInclusive, maxExclusive);
}