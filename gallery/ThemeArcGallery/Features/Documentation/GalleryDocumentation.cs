using AtomUI.DesignLanguages.Arc;
using AtomUI.Desktop.Controls;
using AtomUI.Theme;
using AtomUI.Theme.Resources;
using AtomUI.Toolkits.GalleryBase.Shell;
using ArcDesktopExamples;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Media;
using ThemeArcGallery.Features.Workspace;
using Button = AtomUI.Desktop.Controls.Button;
using TextBlock = Avalonia.Controls.TextBlock;

namespace ThemeArcGallery.Features.Documentation;

internal static class GalleryDocumentation
{
    internal const string ReferenceRoot =
        "https://github.com/kuratlielia/arc-library/blob/8302b52ed9dc79ae7ca699b158a98dfdf09656f7/registry/";

    internal static Control Index(GalleryPreviewContext context)
    {
        var window = (GalleryWindow)context.Window;
        var trigger = Command(window.Label("Search Gallery"));
        var commands = GalleryCatalog.Find(null).Where(page => page.Slug != "start").Select(page =>
            new WorkspaceShowcases.PaletteCommand(
                ArcGalleryRoutes.CategoryLabel(page.Slug), page.Title,
                $"{page.Slug} {GalleryCatalog.SearchTerms(page)}", () => window.NavigateToPage(page.Slug)))
            .ToArray();
        var picker = WorkspaceShowcases.MakePalette(context, trigger, commands, window.Label, "Search Gallery",
            "Find a component or control", "No matching pages");
        trigger.Click += (_, _) => picker.IsOpen = true;
        var index = new Grid { Children = { trigger, picker } };
        index.AttachedToVisualTree += (_, _) =>
        {
            window.Workspace.PropertyChanged += OnLanguageChanged;
            UpdateLabels();
        };
        index.DetachedFromVisualTree += (_, _) => window.Workspace.PropertyChanged -= OnLanguageChanged;
        return index;

        void OnLanguageChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs args)
        {
            if (args.PropertyName is nameof(GalleryWorkspaceViewModel.IsZhCN) or nameof(GalleryWorkspaceViewModel.IsZhTW) or
                nameof(GalleryWorkspaceViewModel.IsPtBR) or nameof(GalleryWorkspaceViewModel.IsEnUS))
            {
                UpdateLabels();
            }
        }

        void UpdateLabels()
        {
            trigger.Content = window.Label("Search Gallery");
            picker.Title = window.Label("Search Gallery");
        }
    }

    internal static Control Foundation(GalleryPreviewContext context)
    {
        var window = (GalleryWindow)context.Window;
        var light = Command("Light");
        var dark = Command("Dark");
        var neutral = Command("Neutral");
        var violet = Command("Violet");
        light.Click += async (_, _) => await window.SelectAppearanceAsync(ThemeAppearance.Light, context.Cancellation);
        dark.Click += async (_, _) => await window.SelectAppearanceAsync(ThemeAppearance.Dark, context.Cancellation);
        neutral.Click += (_, _) => window.Workspace.SetBrandColorCommand.Execute(ArcAccents.GetSeed(ArcAccent.Neutral)).Subscribe();
        violet.Click += (_, _) => window.Workspace.SetBrandColorCommand.Execute(ArcAccents.GetSeed(ArcAccent.Violet)).Subscribe();
        var swatches = new WrapPanel { ItemWidth = 115, ItemSpacing = 12, LineSpacing = 14, MaxWidth = 620 };
        Add("Workspace", SharedTokenKind.ColorBgLayout);
        Add("Surface", SharedTokenKind.ColorBgContainer);
        Add("Primary accent", SharedTokenKind.ColorPrimary);
        Add("Info", SharedTokenKind.ColorInfo);
        Add("Text", SharedTokenKind.ColorText);
        Add("Border", SharedTokenKind.ColorBorder);
        Add("Success", SharedTokenKind.ColorSuccess);
        Add("Warning", SharedTokenKind.ColorWarning);
        return Column(Row(light, dark, neutral, violet), swatches, new Button { Content = "Save draft", HorizontalAlignment = HorizontalAlignment.Left },
            new AtomUI.Desktop.Controls.Slider { Width = 230, Minimum = 0, Maximum = 100, Value = 60 });

        void Add(string label, SharedTokenKind key)
        {
            var sample = new Border { Name = key.ToString(), Height = 40, CornerRadius = new CornerRadius(8), BorderThickness = new Thickness(1) };
            sample.Bind(Border.BackgroundProperty, new DynamicResourceExtension(key));
            sample.Bind(Border.BorderBrushProperty, new DynamicResourceExtension(SharedTokenKind.ColorBorder));
            var color = new TextBlock();
            sample.GetObservable(Border.BackgroundProperty).Subscribe(ink =>
                color.Text = (ink as ISolidColorBrush)?.Color.ToString());
            swatches.Children.Add(Column(sample, new TextBlock { Text = label }, color));
        }
    }

    internal static Control Motion(GalleryPreviewContext _)
    {
        var view = new StackPanel { Spacing = 9, HorizontalAlignment = HorizontalAlignment.Left };
        var modes = new Segmented { ItemsSource = new[] { "Standard", "Reduced", "Off" }, SelectedIndex = 0 };
        var text = new ArcMotionText { FontFamily = ArcTypography.Display, FontSize = 24, MaxWidth = 420 };
        text.Bind(ArcMotionText.ForegroundProperty, new DynamicResourceExtension(SharedTokenKind.ColorText));
        text.Show("Good motion follows the current action.");
        var replay = Command("Replay text reveal");
        replay.Click += (_, _) => text.Replay();
        modes.SelectionChanged += (_, _) =>
        {
            var mode = modes.SelectedIndex switch { 1 => ArcMotionMode.Reduced, 2 => ArcMotionMode.Off, _ => ArcMotionMode.Standard };
            ArcMotion.SetMode(view, mode);
        };
        var durations = new TextBlock
        {
            Text = FormattableString.Invariant(
                $"Instant {ArcMotionPresets.Instant.TotalMilliseconds:0} ms · Standard {ArcMotionPresets.Standard.TotalMilliseconds:0} ms · Morph {ArcMotionPresets.MorphVisualDuration.TotalMilliseconds:0} ms")
        };
        view.Children.AddRange([modes, durations, text, replay]);
        return view;
    }

    private static Button Command(string label) => new() { Content = label, HorizontalAlignment = HorizontalAlignment.Left };

    private static StackPanel Column(params Control[] children)
    {
        var panel = new StackPanel { Spacing = 7 };
        panel.Children.AddRange(children);
        return panel;
    }

    private static WrapPanel Row(params Control[] children)
    {
        var panel = new WrapPanel { ItemSpacing = 8 };
        panel.Children.AddRange(children);
        return panel;
    }
}
