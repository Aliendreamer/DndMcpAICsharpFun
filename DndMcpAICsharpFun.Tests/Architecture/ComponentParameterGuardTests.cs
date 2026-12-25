using System.Reflection;
using System.Text.RegularExpressions;

using AwesomeAssertions;

using DndMcpAICsharpFun.CompanionUI.Components;

using Microsoft.AspNetCore.Components;

namespace DndMcpAICsharpFun.Tests.Architecture;

/// <summary>Razor compiles an attribute a component has no parameter for; the page then fails when it is opened.</summary>
public sealed class ComponentParameterGuardTests
{
    [Fact]
    public void Every_attribute_given_to_a_component_is_one_of_its_parameters() =>
        ComponentParameterGuard.Check(TestPaths.RepoFile("CompanionUI"), typeof(DiceBox).Assembly).Should().BeEmpty();

    [Fact]
    public void The_guard_names_the_file_and_line_of_an_unknown_attribute_and_of_a_tag_it_cannot_read()
    {
        var root = Directory.CreateTempSubdirectory("paramguard-").FullName;
        try
        {
            File.WriteAllText(Path.Combine(root, "A.razor"),
                "@* <DiceBox Nope=\"1\" /> *@\n<DiceBox Mode=\"@(a > b ? \"x\" : \"y\")\"\n    NoSuch=\"0\" />\n<EnvironmentSelect @bind-Value=\"e\" />\nList<DiceBox> x;\n");
            File.WriteAllText(Path.Combine(root, "B.razor"), "\n<DiceBox Mode=\"open />\n");

            ComponentParameterGuard.Check(root, typeof(DiceBox).Assembly).Should().BeEquivalentTo(
                "A.razor:2: DiceBox has no parameter NoSuch",
                "B.razor:2: the DiceBox tag could not be read");
        }
        finally
        {
            Directory.Delete(root, true);
        }
    }
}

internal static class ComponentParameterGuard
{
    // A tag, not a type argument: no name stands before the "<".
    private static readonly Regex Tag = new(@"(?<![\w.])<([A-Z]\w*)(?![\w.])", RegexOptions.Compiled);
    private static readonly Regex Comment = new(@"@\*.*?\*@|<!--.*?-->", RegexOptions.Compiled | RegexOptions.Singleline);

    internal static IReadOnlyList<string> Check(string root, Assembly assembly)
    {
        var components = assembly.GetTypes().Where(t => t.IsSubclassOf(typeof(ComponentBase)))
            .ToLookup(t => t.Name.Split('`')[0], StringComparer.Ordinal);
        var problems = new List<string>();
        foreach (var file in Directory.EnumerateFiles(root, "*.razor", SearchOption.AllDirectories))
        {
            // Comments keep their line breaks, so that the line numbers stay right.
            var text = Comment.Replace(File.ReadAllText(file), m => new string('\n', m.Value.Count(c => c == '\n')));
            foreach (Match tag in Tag.Matches(text))
            {
                var name = tag.Groups[1].Value;
                if (!components.Contains(name)) continue;
                var at = $"{Path.GetFileName(file)}:{text.AsSpan(0, tag.Index).Count('\n') + 1}";
                if (Attributes(text, tag.Index + tag.Length) is not { } attributes)
                    problems.Add($"{at}: the {name} tag could not be read");
                else
                    problems.AddRange(attributes.SelectMany(Needed)
                        .Where(a => !components[name].Any(type => Accepts(type, a)))
                        .Select(a => $"{at}: {name} has no parameter {a}"));
            }
        }
        return problems;
    }

    // The parameters an attribute asks for; Razor's own directives ask for none.
    private static IEnumerable<string> Needed(string attribute)
    {
        if (!attribute.StartsWith('@')) return [attribute];
        if (!attribute.StartsWith("@bind-", StringComparison.Ordinal)) return [];
        var parts = attribute["@bind-".Length..].Split(':');
        return parts.Length == 1 || parts[1] == "get" ? [parts[0], parts[0] + "Changed"] : [];
    }

    private static bool Accepts(Type type, string attribute)
    {
        for (var t = type; t is not null; t = t.BaseType)
            foreach (var p in t.GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly))
            {
                if (p.GetCustomAttribute<ParameterAttribute>() is { CaptureUnmatchedValues: true }) return true;
                if (p.Name.Equals(attribute, StringComparison.OrdinalIgnoreCase)
                    && (p.IsDefined(typeof(ParameterAttribute)) || p.IsDefined(typeof(CascadingParameterAttribute))))
                    return true;
            }
        return false;
    }

    /// <summary>The attribute names of the tag that goes on at <paramref name="i"/>; null when it can't be read.</summary>
    private static List<string>? Attributes(string text, int i)
    {
        var names = new List<string>();
        while (true)
        {
            while (i < text.Length && (char.IsWhiteSpace(text[i]) || text[i] == '/')) i++;
            if (i >= text.Length || text[i] is '<' or '"' or '\'' or '=') return null;
            if (text[i] == '>') return names;
            var start = i;
            while (i < text.Length && !char.IsWhiteSpace(text[i]) && text[i] is not ('=' or '/' or '>')) i++;
            names.Add(text[start..i]);
            while (i < text.Length && char.IsWhiteSpace(text[i])) i++;
            if (i >= text.Length || text[i] != '=') continue;
            i++;
            while (i < text.Length && char.IsWhiteSpace(text[i])) i++;
            if (!SkipValue(text, ref i)) return null;
        }
    }

    // A quoted value ends at its quote outside any brackets (C# inside may hold quotes); a bare one at a space or ">".
    private static bool SkipValue(string text, ref int i)
    {
        var quote = i < text.Length && text[i] is '"' or '\'' ? text[i++] : '\0';
        for (var depth = 0; i < text.Length; i++)
        {
            var c = text[i];
            if (depth == 0 && quote != '\0' && c == quote) { i++; return true; }
            if (depth == 0 && quote == '\0' && (char.IsWhiteSpace(c) || c == '>')) return true;
            if (c is '(' or '{' or '[') depth++;
            else if (c is ')' or '}' or ']') depth--;
        }
        return false;
    }
}
