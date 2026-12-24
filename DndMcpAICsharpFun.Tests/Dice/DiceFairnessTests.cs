using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Extensions;
using DndMcpAICsharpFun.Features.Dice;

using Microsoft.Extensions.DependencyInjection;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Dice;

internal static class ChiSquare
{
    public static double Statistic(IReadOnlyList<long> counts)
    {
        var expected = counts.Sum() / (double)counts.Count;
        return counts.Sum(c => (c - expected) * (c - expected) / expected);
    }

    // Wilson-Hilferty approximation of the chi-square quantile at p = 0.001 (z = 3.0902).
    public static double Critical001(int degreesOfFreedom)
    {
        var k = 2.0 / (9.0 * degreesOfFreedom);
        var cube = 1 - k + 3.0902 * Math.Sqrt(k);
        return degreesOfFreedom * cube * cube * cube;
    }
}

public sealed class DiceFairnessTests
{
    private const int RollsPerFace = 1000;

    // One in five extra rolls lands on 1.
    private sealed class BiasedSource : IRandomSource
    {
        private int _n;

        public int Next(int minInclusive, int maxExclusive)
            => ++_n % 5 == 0 ? minInclusive : Random.Shared.Next(minInclusive, maxExclusive);
    }

    private static bool FairOnce(IRandomSource source, int die)
    {
        var counts = new long[die];
        for (var i = 0; i < die * RollsPerFace; i++) counts[source.Next(1, die + 1) - 1]++;
        return ChiSquare.Statistic(counts) <= ChiSquare.Critical001(die - 1);
    }

    [Fact]
    public void Every_face_is_equally_likely()
    {
        using var _ = new AssertionScope();
        foreach (var die in new[] { 4, 6, 8, 10, 12, 20, 100 })
        {
            // a die fails only when two independent runs both exceed the p = 0.001 critical value
            (FairOnce(new CryptoRandomSource(), die) || FairOnce(new CryptoRandomSource(), die)).Should().BeTrue($"d{die} is fair");
        }
    }

    [Fact]
    public void A_biased_source_fails()
        => FairOnce(new BiasedSource(), 6).Should().BeFalse();

    [Fact]
    public void The_app_rolls_with_the_crypto_source()
    {
        using var provider = new ServiceCollection().AddDice().BuildServiceProvider();
        provider.GetRequiredService<IRandomSource>().Should().BeOfType<CryptoRandomSource>();
    }
}