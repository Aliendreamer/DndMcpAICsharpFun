using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Chat;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Chat;

public class ChatMarkdownTests
{
    [Fact]
    public void Bold_and_list()
    {
        var html = ChatMarkdown.ToHtml("**Goblin**\n\n- a\n- b");
        html.Should().Contain("<strong>Goblin</strong>").And.Contain("<li>a</li>").And.NotContain("**");
    }

    [Fact]
    public void Heading()
    {
        var html = ChatMarkdown.ToHtml("## Traits");
        html.Should().Contain("<h2").And.Contain("Traits");
    }

    [Fact]
    public void Table()
    {
        var html = ChatMarkdown.ToHtml("| A | B |\n|---|---|\n| 1 | 2 |");
        html.Should().Contain("<table>").And.Contain("<td>1</td>");
    }

    [Fact]
    public void Single_newline_stays_a_line_break()
        => ChatMarkdown.ToHtml("a\nb").Should().Contain("<br");

    [Theory]
    [InlineData("<script>alert(1)</script>")]
    [InlineData("x <img src=x onerror=y> z")]
    public void Raw_html_is_text(string input)
    {
        var html = ChatMarkdown.ToHtml(input);
        html.Should().NotContain("<script").And.NotContain("<img").And.Contain("&lt;");
    }

    [Theory]
    [InlineData("![a map](https://x.test/i.png)")]
    [InlineData("![a map][r]\n\n[r]: https://x.test/i.png")]
    public void Image_is_not_loaded(string input)
    {
        var html = ChatMarkdown.ToHtml(input);
        html.Should().NotContain("<img").And.NotContain("x.test").And.Contain("a map");
    }

    [Theory]
    [InlineData("[t](javascript:alert(1))", "t")]
    [InlineData("[t](JaVaScRiPt:alert(1))", "t")]
    [InlineData("[t](javascript&#58;alert(1))", "t")]
    [InlineData("[t](java&#10;script:x)", "t")]
    [InlineData("[t](data:text/html,x)", "t")]
    [InlineData("[t](vbscript:x)", "t")]
    [InlineData("[t](//evil.test)", "t")]
    [InlineData("[t](/\\evil.test)", "t")]
    [InlineData("[t](/&#9;/evil.test)", "t")]
    [InlineData("[t](mailto:a@b.c)", "t")]
    [InlineData("<javascript:alert(1)>", "javascript")]
    [InlineData("<a@b.c>", "a@b.c")]
    [InlineData("[t][r]\n\n[r]: javascript:x", "t")]
    public void Unsafe_link_is_inactive(string input, string text)
    {
        var html = ChatMarkdown.ToHtml(input);
        html.Should().NotContain("<a ").And.Contain(text);
    }

    [Theory]
    [InlineData("[t](https://x.test/a)")]
    [InlineData("<https://x.test>")]
    public void Outside_link_opens_in_new_tab(string input)
    {
        var html = ChatMarkdown.ToHtml(input);
        html.Should().Contain("href=\"https://x.test").And.Contain("target=\"_blank\"")
            .And.Contain("rel=\"noopener noreferrer\"");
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

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void Empty(string? input)
        => ChatMarkdown.ToHtml(input).Should().BeEmpty();
}