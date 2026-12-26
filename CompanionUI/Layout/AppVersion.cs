using System.Reflection;

namespace DndMcpAICsharpFun.CompanionUI.Layout;

/// <summary>The running version, as the bottom of every page shows it.</summary>
public static class AppVersion
{
    private const int CommitLength = 8;

    /// <summary>The text of this build.</summary>
    public static string Current { get; } = Text(
        typeof(AppVersion).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion);

    /// <summary>"0.9.0+&lt;commit&gt;" as "Version 0.9.0 · &lt;8 characters&gt;"; without a commit only the number.</summary>
    public static string Text(string? informational)
    {
        var parts = (informational ?? "").Split('+', 2);
        var number = $"Version {parts[0]}";
        return parts.Length == 2 && parts[1].Length > 0
            ? $"{number} · {parts[1][..Math.Min(CommitLength, parts[1].Length)]}"
            : number;
    }
}
