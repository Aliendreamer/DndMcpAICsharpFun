using System.Net;

using Markdig;
using Markdig.Extensions.Tables;
using Markdig.Renderers;
using Markdig.Renderers.Html;
using Markdig.Syntax;
using Markdig.Syntax.Inlines;

namespace DndMcpAICsharpFun.Features.Chat;

/// <summary>
/// Turns an AI answer into safe HTML. The answer may quote web pages, so raw HTML is shown as text, images are
/// never loaded and only http(s) and in-app links stay active.
/// </summary>
public static class ChatMarkdown
{
    private const int MaxBlockNesting = 64;
    private const int MaxChars = 20_000;
    private const int MaxPipesPerLine = 50;
    private const int MaxTableCells = 5_000;

    private static readonly MarkdownPipeline Pipeline = new MarkdownPipelineBuilder()
        .DisableHtml()
        .UsePipeTables()
        .UseSoftlineBreakAsHardlineBreak()
        .Build();

    public static string ToHtml(string? markdown)
    {
        if (string.IsNullOrEmpty(markdown))
            return "";
        try
        {
            if (markdown.Length > MaxChars || HasTooManyPipes(markdown))
                return Encode(markdown);

            var document = Markdown.Parse(markdown, Pipeline);
            if (IsTooDeep(document) || document.Descendants<TableCell>().Count() > MaxTableCells)
                return Encode(markdown);

            Sanitize(document);

            using var writer = new StringWriter();
            var renderer = new HtmlRenderer(writer) { ImplicitParagraph = false };
            Pipeline.Setup(renderer);
            renderer.Render(document);
            writer.Flush();
            return writer.ToString();
        }
        catch (Exception)
        {
            return Encode(markdown);
        }
    }

    // The bubble collapses white space, so the plain-text fallback keeps its line breaks in its own wrapper.
    private static string Encode(string text) => $"<div class=\"md-plain\">{WebUtility.HtmlEncode(text)}</div>";

    private static bool HasTooManyPipes(string text)
    {
        var pipes = 0;
        foreach (var c in text)
        {
            if (c == '\n')
                pipes = 0;
            else if (c == '|' && ++pipes > MaxPipesPerLine)
                return true;
        }
        return false;
    }

    private static bool IsTooDeep(MarkdownDocument document)
    {
        var stack = new Stack<(Block Block, int Depth)>();
        stack.Push((document, 0));
        while (stack.Count > 0)
        {
            var (block, depth) = stack.Pop();
            if (depth > MaxBlockNesting)
                return true;
            if (block is ContainerBlock container)
                foreach (var child in container)
                    stack.Push((child, depth + 1));
        }
        return false;
    }

    private static void Sanitize(MarkdownDocument document)
    {
        foreach (var autolink in document.Descendants<AutolinkInline>().ToList())
        {
            if (autolink.Parent is null)
                continue;
            if (!autolink.IsEmail && !IsInsideLink(autolink) && IsAllowed(autolink.Url))
            {
                var link = new LinkInline(autolink.Url, "");
                link.AppendChild(new LiteralInline(autolink.Url));
                autolink.ReplaceBy(link);
            }
            else
            {
                autolink.ReplaceBy(new LiteralInline(autolink.Url));
            }
        }

        foreach (var link in document.Descendants<LinkInline>().ToList())
        {
            if (link.Parent is null)
                continue;
            var url = link.GetDynamicUrl?.Invoke() ?? link.Url;
            if (link.IsImage || !IsAllowed(url))
            {
                Unwrap(link);
                continue;
            }
            if (!url!.StartsWith('/'))
            {
                var attributes = link.GetAttributes();
                attributes.AddProperty("target", "_blank");
                attributes.AddProperty("rel", "noopener noreferrer");
            }
        }
    }

    private static bool IsInsideLink(Inline inline)
    {
        for (var parent = inline.Parent; parent is not null; parent = parent.Parent)
            if (parent is LinkInline)
                return true;
        return false;
    }

    private static void Unwrap(LinkInline link)
    {
        while (link.FirstChild is { } child)
        {
            child.Remove();
            link.InsertBefore(child);
        }
        link.Remove();
    }

    private static bool IsAllowed(string? url)
    {
        if (string.IsNullOrEmpty(url))
            return false;
        foreach (var c in url)
            if (c <= ' ' || c == '\\' || c == '\u007f')
                return false;

        if (url[0] == '/')
            return url.Length == 1 || url[1] != '/';

        return Uri.TryCreate(url, UriKind.Absolute, out var uri)
            && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps)
            && url.StartsWith(uri.Scheme + ":", StringComparison.OrdinalIgnoreCase);
    }
}