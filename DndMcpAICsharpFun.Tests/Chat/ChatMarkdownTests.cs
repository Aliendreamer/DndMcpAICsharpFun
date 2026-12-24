using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Features.Chat;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Chat;

public class ChatMarkdownTests
{
    [Fact]
    public void Markdown_is_formatted_and_a_single_newline_stays_a_line_break()
    {
        var html = ChatMarkdown.ToHtml("**Goblin**\n\n- a\n- b");
        html.Should().Contain("<strong>Goblin</strong>").And.Contain("<li>a</li>").And.NotContain("**");

        ChatMarkdown.ToHtml("a\nb").Should().Contain("<br");
        ChatMarkdown.ToHtml(null).Should().BeEmpty();
    }

    [Fact]
    public void Raw_html_is_text()
    {
        using var _ = new AssertionScope();
        foreach (var input in new[] { "<script>alert(1)</script>", "x <img src=x onerror=y> z" })
        {
            var html = ChatMarkdown.ToHtml(input);
            html.Should().NotContain("<script", input).And.NotContain("<img", input).And.Contain("&lt;", input);
        }
    }

    [Fact]
    public void Image_is_not_loaded()
    {
        using var _ = new AssertionScope();
        foreach (var input in new[] { "![a map](https://x.test/i.png)", "![a map][r]\n\n[r]: https://x.test/i.png" })
        {
            var html = ChatMarkdown.ToHtml(input);
            html.Should().NotContain("<img", input).And.NotContain("x.test", input).And.Contain("a map", input);
        }
    }

    [Fact]
    public void Unsafe_link_is_inactive()
    {
        using var _ = new AssertionScope();
        foreach (var (input, text) in new[]
        {
            ("[t](javascript:alert(1))", "t"),
            ("[t](JaVaScRiPt:alert(1))", "t"),
            ("[t](javascript&#58;alert(1))", "t"),
            ("[t](java&#10;script:x)", "t"),
            ("[t](data:text/html,x)", "t"),
            ("[t](vbscript:x)", "t"),
            ("[t](//evil.test)", "t"),
            ("[t](/\\evil.test)", "t"),
            ("[t](/&#9;/evil.test)", "t"),
            ("[t](mailto:a@b.c)", "t"),
            ("<javascript:alert(1)>", "javascript"),
            ("<a@b.c>", "a@b.c"),
            ("[t][r]\n\n[r]: javascript:x", "t"),
        })
        {
            var html = ChatMarkdown.ToHtml(input);
            html.Should().NotContain("<a ", $"input {input}").And.Contain(text, $"input {input}");
        }
    }

    [Fact]
    public void Outside_link_opens_in_new_tab()
    {
        using var _ = new AssertionScope();
        foreach (var input in new[] { "[t](https://x.test/a)", "<https://x.test>" })
        {
            var html = ChatMarkdown.ToHtml(input);
            html.Should().Contain("href=\"https://x.test", input).And.Contain("target=\"_blank\"", input)
                .And.Contain("rel=\"noopener noreferrer\"", input);
        }
    }

    [Fact]
    public void In_app_link()
    {
        var html = ChatMarkdown.ToHtml("[t](/library)");
        html.Should().Contain("href=\"/library\"").And.NotContain("target");
    }

    [Fact]
    public void Too_deep_is_plain_text()
    {
        string html = null!;
        var act = () => html = ChatMarkdown.ToHtml(new string('>', 2000) + "<b>x");
        act.Should().NotThrow();
        html.Should().Contain("&lt;b&gt;x");
    }

    private static string Grid(int columns, int rows)
    {
        var header = string.Join(" | ", Enumerable.Range(0, columns).Select(i => "h" + i));
        var divider = string.Join(" | ", Enumerable.Repeat("---", columns));
        var row = string.Join(" | ", Enumerable.Repeat("**x**", columns));
        return header + "\n" + divider + "\n" + string.Join("\n", Enumerable.Repeat(row, rows));
    }

    [Fact]
    public void Up_to_50_pipes_on_a_line_are_formatted_and_51_are_plain_text()
    {
        var line = string.Join("|", Enumerable.Repeat("a", 52)); // 51 '|'
        line.Count(c => c == '|').Should().Be(51);
        ChatMarkdown.ToHtml("**x**\n" + line).Should().NotContain("<strong>");

        var allowed = string.Join("|", Enumerable.Repeat("a", 51)); // 50 '|'
        ChatMarkdown.ToHtml("**x**\n\n" + allowed).Should().Contain("<strong>");
    }

    [Fact]
    public void Plain_text_fallback_keeps_line_breaks_in_a_pre_wrap_wrapper()
    {
        var html = ChatMarkdown.ToHtml("**a**\nline one\nline <two>\n" + new string('x', 20_001));
        html.Should().NotContain("<strong>", "an over-long answer is not formatted").And.Contain("**a**");
        html.Should().StartWith("<div class=\"md-plain\">").And.EndWith("</div>")
            .And.Contain("line one\nline &lt;two&gt;\n");
    }

    [Fact]
    public void Too_many_cells_is_plain_text()
        => ChatMarkdown.ToHtml(Grid(50, 200)).Should().NotContain("<table").And.NotContain("<strong>");

    [Fact]
    public void Autolink_inside_link_text_is_text()
    {
        var html = ChatMarkdown.ToHtml("[a <https://x.test>](https://y.test)");
        html.Split("<a ").Length.Should().Be(2);
    }
}
