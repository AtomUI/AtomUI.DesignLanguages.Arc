using System.Globalization;
using System.Xml.Linq;
using ArcDesktopExamples;
using AtomUI.Desktop.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Input.Platform;
using Avalonia.Input.Raw;
using Avalonia.Input.TextInput;
using Avalonia.Media;
using Avalonia.VisualTree;
using AvaloniaRichEditor.Controls;
using AvaloniaRichEditor.Documents;
using SkiaSharp;
using ThemeArcGallery.Features.Documents;
using Xunit;
using Button = AtomUI.Desktop.Controls.Button;
using TextBox = Avalonia.Controls.TextBox;
using TreeView = AtomUI.Desktop.Controls.TreeView;
using TreeViewItem = AtomUI.Desktop.Controls.TreeViewItem;

namespace ThemeArcGallery.Tests;

public sealed class ArcDocumentShowcaseTests
{
    [AvaloniaFact]
    public async Task CodeBlockCopiesTheDisplayedIndentationAndLines()
    {
        using var scene = new GalleryScenario("code-block");
        var code = Assert.Single(scene.Controls<TextBox>(), input => input.Text == DocumentShowcases.CodeSample);
        Assert.True(code.IsReadOnly);
        Assert.Contains(code.GetVisualDescendants().OfType<TextPresenter>(), item =>
            item.IsEffectivelyVisible && item.Bounds.Height >= 60 && item.Bounds.Width > 120);
        Assert.Equal(WidthOf("WWWW"), WidthOf("iiii"), 2);
        Assert.Contains("\n    Console.WriteLine", code.Text);
        scene.Click(Command(scene, "Copy snippet"));
        await scene.Until(() => scene.Shows("Snippet copied"));
        Assert.Equal(code.Text, await scene.Window.Clipboard!.TryGetTextAsync());

        double WidthOf(string text) => new FormattedText(text, CultureInfo.InvariantCulture,
            Avalonia.Media.FlowDirection.LeftToRight, new Typeface(code.FontFamily), code.FontSize, Brushes.Black).Width;
    }

    [AvaloniaFact]
    public async Task JsonSearchExpandsThePathAndFindsAnEntryOnItsActualPage()
    {
        using var scene = new GalleryScenario("json-viewer");
        var input = Assert.Single(scene.Controls<LineEdit>());
        var tree = Assert.Single(scene.Controls<TreeView>());
        Assert.True(scene.Shows("Changes 1–6 of 16"));
        scene.Click(Command(scene, "Next JSON page"));
        Assert.True(scene.Shows("Changes 7–12 of 16"));
        scene.Click(input);
        scene.Type("archive");
        scene.Press(PhysicalKey.Enter);
        await scene.Until(() => scene.Shows("Selected · /workspace/changes/15"));
        Assert.True(scene.Shows("Changes 13–16 of 16"));
        var match = Assert.IsType<TreeViewItem>(tree.SelectedItem);
        Assert.Equal("/workspace/changes/15", match.ItemKey);
        Assert.Contains(tree.GetVisualDescendants().OfType<TreeViewItem>(), item => ReferenceEquals(item, match) && item.IsEffectivelyVisible);
        scene.Click(Command(scene, "Copy JSON value"));
        await scene.Until(() => scene.Shows("Value copied"));
        Assert.Equal("\"archive\"", await scene.Window.Clipboard!.TryGetTextAsync());
        scene.Click(Command(scene, "Copy JSON path"));
        await scene.Until(() => scene.Shows("Path copied"));
        Assert.Equal("/workspace/changes/15", await scene.Window.Clipboard!.TryGetTextAsync());
    }

    [AvaloniaFact]
    public async Task MentionsKeepCompositionPendingAndDeleteOneCompletedToken()
    {
        using var scene = new GalleryScenario("mention-input");
        var mentions = Assert.Single(scene.Controls<Mentions>());
        var input = Assert.Single(mentions.GetVisualDescendants().OfType<TextBox>(), item => item.Name == "PART_TextArea");
        scene.Click(input);
        scene.Type("Review ");
        scene.Type("@");
        scene.Type("m");
        await scene.Until(() => mentions.IsDropDownOpen);
        var composition = GetClient(input);
        composition.SetPreeditText("候选");
        scene.Flush();
        scene.Press(PhysicalKey.Enter);
        Assert.Equal("Review @m", mentions.Value);
        Assert.True(mentions.IsDropDownOpen);

        composition.SetPreeditText(null);
        scene.Press(PhysicalKey.ArrowDown);
        scene.Press(PhysicalKey.Enter);
        await scene.Until(() => mentions.Value == "Review @morgan ");
        Assert.True(input.IsFocused);
        scene.Type("#");
        scene.Type("des");
        await scene.Until(() => mentions.IsDropDownOpen);
        scene.Press(PhysicalKey.ArrowDown);
        scene.Press(PhysicalKey.Enter);
        await scene.Until(() => mentions.Value == "Review @morgan #design ");
        scene.Press(PhysicalKey.Backspace);
        Assert.Equal("Review @morgan ", mentions.Value);
        Assert.Equal(mentions.Value!.Length, input.CaretIndex);
    }

    [AvaloniaFact]
    public async Task RichEditorFormatsRealSelectionAndRoundTripsEditedHtmlAndMarkdown()
    {
        using var scene = new GalleryScenario("rich-text-editor");
        var editor = Assert.Single(scene.Controls<RichEditor>());
        scene.Click(editor);
        scene.Press(PhysicalKey.End, RawInputModifiers.Control);
        scene.Press(PhysicalKey.Enter);
        scene.Type("##");
        scene.Type(" ");
        scene.Type("Release notes");
        var heading = editor.Document!.Blocks.OfType<Paragraph>().Last();
        Assert.Equal(2, heading.HeadingLevel);
        Assert.Equal("Release notes", string.Concat(heading.Inlines.OfType<Run>().Select(run => run.Text)));

        var ime = GetClient(editor);
        Assert.True(ime.SupportsPreedit);
        ime.SetPreeditText("zhongwen");
        scene.Flush();
        Assert.DoesNotContain("zhongwen", editor.GetPlainText());
        ime.SetPreeditText(null);
        scene.Type("中文");
        Assert.Contains("Release notes中文", editor.GetPlainText());

        scene.Press(PhysicalKey.Enter);
        scene.Type("/");
        scene.Type("bullet");
        Assert.True(scene.Shows("/bullet"));
        Assert.DoesNotContain("/bullet", editor.GetPlainText());
        scene.Press(PhysicalKey.Enter);
        scene.Type("Follow up");
        var paragraph = editor.Document!.Blocks.OfType<Paragraph>().Last();
        Assert.Equal(ListKind.Bullet, paragraph.ListType);
        scene.Press(PhysicalKey.Home, RawInputModifiers.Shift);
        await scene.Until(() => Command(scene, "Italic").IsEffectivelyVisible);
        scene.Click(Command(scene, "Italic"));
        Assert.Contains(editor.Document!.Blocks.OfType<Paragraph>().Last().Inlines.OfType<Run>(),
            run => run.Text == "Follow up" && run.FontStyle == FontStyle.Italic);

        scene.Click(Command(scene, "Undo edit"));
        Assert.DoesNotContain(editor.Document!.Blocks.OfType<Paragraph>().Last().Inlines.OfType<Run>(), run => run.FontStyle == FontStyle.Italic);
        scene.Click(Command(scene, "Redo edit"));
        Assert.Contains(editor.Document!.Blocks.OfType<Paragraph>().Last().Inlines.OfType<Run>(), run => run.FontStyle == FontStyle.Italic);

        scene.Click(Command(scene, "Copy HTML"));
        await scene.Until(() => scene.Shows("HTML copied"));
        var html = Assert.IsType<string>(await scene.Window.Clipboard!.TryGetTextAsync());
        var htmlReader = new RichEditor();
        htmlReader.LoadHtml(html);
        Assert.Equal(editor.GetPlainText(), htmlReader.GetPlainText());

        scene.Click(Command(scene, "Copy Markdown"));
        await scene.Until(() => scene.Shows("Markdown copied"));
        var markdown = Assert.IsType<string>(await scene.Window.Clipboard!.TryGetTextAsync());
        Assert.Contains("## ", markdown);
        Assert.Contains("- _Follow up_", markdown);
        var markdownReader = new RichEditor { Document = ArcDocumentMarkdown.Read(markdown) };
        Assert.Equal(editor.GetPlainText(), markdownReader.GetPlainText());
        Assert.Equal(ListKind.Bullet, markdownReader.Document!.Blocks.OfType<Paragraph>().Last().ListType);
        Assert.Contains(markdownReader.Document!.Blocks.OfType<Paragraph>().Last().Inlines.OfType<Run>(), run => run.FontStyle == FontStyle.Italic);
    }

    [AvaloniaFact]
    public async Task SignatureSpeedUndoAndBothExportsUseTheSameCommittedPoints()
    {
        using var scene = new GalleryScenario("signature-pad");
        var pad = Assert.Single(scene.Controls<ArcSignaturePad>());
        Point At(double x, double y) => pad.TranslatePoint(new Point(x, y), scene.Window)!.Value;

        scene.Window.MouseDown(At(30, 42), MouseButton.Left);
        await Task.Delay(180, TestContext.Current.CancellationToken);
        scene.Window.MouseMove(At(120, 42));
        scene.Window.MouseUp(At(120, 42), MouseButton.Left);
        scene.Window.MouseDown(At(30, 95), MouseButton.Left);
        scene.Window.MouseMove(At(120, 95));
        scene.Window.MouseUp(At(120, 95), MouseButton.Left);
        scene.Flush();
        Assert.Equal(2, pad.Strokes.Count);
        Assert.True(pad.Strokes[0][1].Width > pad.Strokes[1][1].Width + .6);
        scene.Click(Command(scene, "Undo stroke"));
        var stroke = Assert.Single(pad.Strokes);

        using var svg = new MemoryStream();
        using var png = new MemoryStream();
        pad.WriteSvg(svg);
        pad.WritePng(png);
        svg.Position = png.Position = 0;
        XNamespace ns = "http://www.w3.org/2000/svg";
        var path = Assert.Single(XDocument.Load(svg).Descendants(ns + "line"));
        Assert.Equal("30", (string?)path.Attribute("x1"));
        Assert.Equal("42", (string?)path.Attribute("y1"));
        Assert.Equal("120", (string?)path.Attribute("x2"));
        Assert.Equal((stroke[0].Width + stroke[1].Width) / 2, (double)path.Attribute("stroke-width")!, 8);
        using var raster = SKBitmap.Decode(png);
        Assert.NotNull(raster);
        Assert.Equal(380, raster.Width);
        Assert.Equal(150, raster.Height);
        Assert.True(raster.GetPixel(60, 42).Alpha > 180);
        Assert.Equal(0, raster.GetPixel(60, 95).Alpha);

        scene.Window.MouseDown(At(30, 105), MouseButton.Left);
        scene.Window.MouseMove(At(100, 105));
        scene.Window.NavigateToPage("start");
        scene.Flush();
        Assert.Single(pad.Strokes);
    }

    private static Button Command(GalleryScenario scene, string caption) =>
        Assert.Single(scene.Controls<Button>(), item => Equals(item.Content, caption));

    private static TextInputMethodClient GetClient(InputElement input)
    {
        var request = new TextInputMethodClientRequestedEventArgs { RoutedEvent = InputElement.TextInputMethodClientRequestedEvent };
        input.RaiseEvent(request);
        return Assert.IsAssignableFrom<TextInputMethodClient>(request.Client);
    }
}
