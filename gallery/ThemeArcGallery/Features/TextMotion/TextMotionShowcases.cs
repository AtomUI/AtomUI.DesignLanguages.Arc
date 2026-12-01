using ArcDesktopExamples;
using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Resources;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Media;
using Button = AtomUI.Desktop.Controls.Button;
using ScrollViewer = AtomUI.Desktop.Controls.ScrollViewer;
using TextBlock = Avalonia.Controls.TextBlock;

namespace ThemeArcGallery.Features.TextMotion;

internal static class TextMotionShowcases
{
    internal static Control Reveal(GalleryPreviewContext _)
    {
        var text = Text(ArcMotionTextEffect.Reveal, revealOnEntry: true);
        text.MaxWidth = 430;
        text.Show("Make room for the ideas taking shape.");
        var replay = Command("Replay reveal");
        var language = Command("Show Chinese");
        var width = Command("Use narrow width");
        var chinese = false;
        replay.Click += (_, _) => text.Replay();
        language.Click += (_, _) =>
        {
            chinese = !chinese;
            text.Show(chinese ? "让每一个想法都有生长的空间。" : "Make room for the ideas taking shape.");
            language.Content = chinese ? "Show English" : "Show Chinese";
        };
        width.Click += (_, _) =>
        {
            var narrow = text.MaxWidth > 240;
            text.MaxWidth = narrow ? 235 : 430;
            width.Content = narrow ? "Use wide width" : "Use narrow width";
        };
        return Column(text, Row(replay, language, width));
    }

    internal static Control InView(GalleryPreviewContext _)
    {
        var title = Text(ArcMotionTextEffect.Reveal, revealOnEntry: true);
        title.Show("Ready for editorial review");
        var content = new StackPanel { Spacing = 10, Margin = new Thickness(12, 10, 16, 15) };
        var draftNames = new[]
        {
            "Draft intake", "Audience notes", "Outline review", "Image shortlist", "Link audit",
            "Accessibility pass", "Revision summary", "Proofread"
        };
        foreach (var name in draftNames)
        {
            var draft = new Border { Child = new TextBlock { Text = name }, Padding = new Thickness(10), CornerRadius = new CornerRadius(5) };
            draft.Bind(Border.BackgroundProperty, new DynamicResourceExtension(SharedTokenKind.ColorFillSecondary));
            content.Children.Add(draft);
        }
        content.Children.Add(title);
        content.Children.Add(new TextBlock { Text = "All eight checks are complete." });
        var scroll = new ScrollViewer
        {
            Name = "TitleViewport", Width = 395, Height = 210, Content = content,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
            VerticalScrollBarVisibility = ScrollBarVisibility.Visible
        };
        return Column(scroll);
    }

    internal static Control Morph(GalleryPreviewContext _)
    {
        var text = Text(ArcMotionTextEffect.Morph);
        text.MaxWidth = 510;
        text.Show("Draft");
        var preview = new Border
        {
            HorizontalAlignment = HorizontalAlignment.Left,
            CornerRadius = new CornerRadius(9), Padding = new Thickness(12, 0), Child = text
        };
        preview.Bind(Border.BackgroundProperty, new DynamicResourceExtension(SharedTokenKind.ColorFillSecondary));
        var draft = Command("Back to draft");
        var review = Command("Send to review");
        var translated = Command("Show publish status in Chinese");
        draft.Click += (_, _) => text.Show("Draft");
        review.Click += (_, _) => text.Show("Ready for editorial review");
        translated.Click += (_, _) => text.Show("待发布");
        return Column(preview, Row(draft, review, translated));
    }

    internal static Control Shimmer(GalleryPreviewContext _)
    {
        var text = Text(ArcMotionTextEffect.Shimmer);
        text.Bind(ArcMotionText.HighlightBrushProperty, new DynamicResourceExtension(SharedTokenKind.ColorTextSecondary));
        text.Show("Checking draft accessibility");
        var toggle = Command("Stop shimmer");
        var active = true;
        text.SetShimmering(active);
        toggle.Click += (_, _) =>
        {
            active = !active;
            text.SetShimmering(active);
            toggle.Content = active ? "Stop shimmer" : "Resume shimmer";
        };
        return Column(text, toggle);
    }

    internal static Control Slot(GalleryPreviewContext _)
    {
        var words = Rolling(true);
        words.Show("DRAFT");
        var total = Rolling(false);
        total.Show("999");
        var current = 999;
        var draft = Command("Show Draft");
        var review = Command("Show Ready");
        var live = Command("Show Live");
        var positive = Command("Show 1,200");
        var negative = Command("Show −23");
        draft.Click += (_, _) => words.Show("DRAFT", -1);
        review.Click += (_, _) => words.Show("READY", 1);
        live.Click += (_, _) => words.Show("LIVE", 1);
        positive.Click += (_, _) => Update(1200);
        negative.Click += (_, _) => Update(-23);
        return Column(words, Row(draft, review, live), total, Row(positive, negative));

        void Update(int value)
        {
            total.Show(value.ToString("N0", System.Globalization.CultureInfo.GetCultureInfo("en-US")), value.CompareTo(current));
            current = value;
        }
    }

    private static ArcMotionText Text(ArcMotionTextEffect effect, bool revealOnEntry = false)
    {
        var text = new ArcMotionText
        {
            MotionEffect = effect, RevealOnEntry = revealOnEntry, HorizontalAlignment = HorizontalAlignment.Left,
            FontSize = 28, FontWeight = FontWeight.SemiBold, FontFamily = ArcTypography.Display
        };
        text.Bind(ArcMotionText.ForegroundProperty, new DynamicResourceExtension(SharedTokenKind.ColorText));
        return text;
    }

    private static ArcRollingNumber Rolling(bool letters)
    {
        var reels = new ArcRollingNumber
        {
            RollLetters = letters, MatchFromRight = !letters, HorizontalAlignment = HorizontalAlignment.Left,
            FontSize = 30, FontWeight = FontWeight.SemiBold, FontFamily = ArcTypography.Display
        };
        reels.Bind(ArcRollingNumber.ForegroundProperty, new DynamicResourceExtension(SharedTokenKind.ColorText));
        return reels;
    }

    private static Button Command(string caption) => new() { Content = caption, HorizontalAlignment = HorizontalAlignment.Left };

    private static WrapPanel Row(params Control[] controls)
    {
        var row = new WrapPanel { ItemSpacing = 8 };
        row.Children.AddRange(controls);
        return row;
    }

    private static StackPanel Column(params Control[] controls)
    {
        var column = new StackPanel { Spacing = 10, HorizontalAlignment = HorizontalAlignment.Left };
        column.Children.AddRange(controls);
        return column;
    }
}
