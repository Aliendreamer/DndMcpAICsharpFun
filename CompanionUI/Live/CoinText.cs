using System.Globalization;

using DndMcpAICsharpFun.Domain;

namespace DndMcpAICsharpFun.CompanionUI.Live;

/// <summary>What a number box of coins holds after something was typed in it.</summary>
public static class CoinText
{
    /// <summary>A number is brought into range (a part of a coin is cut off); anything else keeps the old one.</summary>
    public static int Read(string? typed, int old) =>
        double.TryParse(typed, NumberStyles.Float, CultureInfo.InvariantCulture, out var number) && !double.IsNaN(number)
            ? (int)Math.Clamp(number, 0, Coins.Max)
            : old;
}