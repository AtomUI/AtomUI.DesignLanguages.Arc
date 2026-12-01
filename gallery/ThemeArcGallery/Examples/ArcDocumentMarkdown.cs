using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using Avalonia.Media;
using AvaloniaRichEditor.Documents;
using AvaloniaRichEditor.Formatters;

namespace ArcDesktopExamples;

/// <summary>Markdown interchange for the paragraph, heading, list, and inline marks in the Arc editor sample.</summary>
public static partial class ArcDocumentMarkdown
{
    /// <summary>Serializes the editor's live document.</summary>
    public static string Write(FlowDocument document)
    {
        var output = new StringBuilder();
        var previousList = ListKind.None;
        foreach (var block in document.Blocks)
        {
            if (block is DividerBlock)
            {
                if (output.Length > 0)
                {
                    output.Append("\n\n");
                }
                output.Append("---");
                previousList = ListKind.None;
                continue;
            }
            if (block is not Paragraph paragraph)
            {
                continue;
            }
            if (output.Length > 0)
            {
                output.Append(paragraph.ListType != ListKind.None && paragraph.ListType == previousList ? "\n" : "\n\n");
            }
            if (paragraph.HeadingLevel > 0)
            {
                output.Append('#', Math.Clamp(paragraph.HeadingLevel, 1, 6)).Append(' ');
            }
            else if (paragraph.ListType != ListKind.None)
            {
                output.Append(paragraph.ListType == ListKind.Ordered ? "1. " : "- ");
            }
            else if (paragraph.IsQuote)
            {
                output.Append("> ");
            }
            foreach (var run in paragraph.Inlines.OfType<Run>())
            {
                AppendRun(output, run);
            }
            previousList = paragraph.ListType;
        }
        return output.ToString();
    }

    /// <summary>Reads the supported Markdown structures into the same editor document model.</summary>
    public static FlowDocument Read(string markdown)
    {
        var html = new StringBuilder();
        string? list = null;
        foreach (var line in markdown.ReplaceLineEndings("\n").Split('\n'))
        {
            if (line.Length == 0)
            {
                EndList();
                continue;
            }
            var block = BlockMarker().Match(line);
            var marker = block.Groups[1].Value;
            var content = InlineHtml(line[block.Length..]);
            if (marker == "-" || marker.EndsWith('.'))
            {
                var expected = marker == "-" ? "ul" : "ol";
                if (list != expected)
                {
                    EndList();
                    html.Append('<').Append(expected).Append('>');
                    list = expected;
                }
                html.Append("<li>").Append(content).Append("</li>");
                continue;
            }
            EndList();
            if (line == "---")
            {
                html.Append("<hr>");
                continue;
            }
            var tag = marker.StartsWith('#') ? $"h{marker.Length}" : marker == ">" ? "blockquote" : "p";
            html.Append('<').Append(tag).Append('>').Append(content).Append("</").Append(tag).Append('>');
        }
        EndList();
        return HtmlDocumentFormatter.ParseHtml(html.ToString(), allowLocalFileImages: false, allowRemoteImages: false);

        void EndList()
        {
            if (list is not null)
            {
                html.Append("</").Append(list).Append('>');
                list = null;
            }
        }
    }

    private static void AppendRun(StringBuilder output, Run run)
    {
        var raw = run.Text;
        if (string.IsNullOrWhiteSpace(raw))
        {
            output.Append(raw);
            return;
        }
        var text = raw.Trim();
        var leading = raw.Length - raw.TrimStart().Length;
        var marks = run.FontWeight >= FontWeight.SemiBold
            ? run.FontStyle == FontStyle.Italic ? "***" : "**"
            : run.FontStyle == FontStyle.Italic ? "_" : string.Empty;
        var strike = run.TextDecorations?.Any(item => item.Location == TextDecorationLocation.Strikethrough) == true
            ? "~~" : string.Empty;
        output.Append(raw.AsSpan(0, leading)).Append(strike).Append(marks)
            .Append(EscapeMarkdown().Replace(text, @"\$0")).Append(marks).Append(strike)
            .Append(raw.AsSpan(leading + text.Length));
    }

    private static string InlineHtml(string source)
    {
        var html = new StringBuilder();
        var offset = 0;
        foreach (Match match in InlineMarker().Matches(source))
        {
            html.Append(HtmlLiteral(source[offset..match.Index]));
            var (start, end) = match.Groups["marker"].Value switch
            {
                "***" => ("<strong><em>", "</em></strong>"),
                "**" => ("<strong>", "</strong>"),
                "_" => ("<em>", "</em>"),
                _ => ("<s>", "</s>")
            };
            html.Append(start).Append(InlineHtml(match.Groups["body"].Value)).Append(end);
            offset = match.Index + match.Length;
        }
        return html.Append(HtmlLiteral(source[offset..])).ToString();
    }

    private static string HtmlLiteral(string text) => WebUtility.HtmlEncode(EscapedMarkdown().Replace(text, "$1"));

    [GeneratedRegex(@"^(#{1,6}|>|-|[0-9]+\.) ")]
    private static partial Regex BlockMarker();

    [GeneratedRegex(@"(?<!\\)(?<marker>\*\*\*|\*\*|_|~~)(?<body>(?:\\.|[^\\])+?)\k<marker>")]
    private static partial Regex InlineMarker();

    [GeneratedRegex(@"[-.>\\*_~#\[\]\x60]")]
    private static partial Regex EscapeMarkdown();

    [GeneratedRegex(@"\\([-.>\\*_~#\[\]\x60])")]
    private static partial Regex EscapedMarkdown();
}
