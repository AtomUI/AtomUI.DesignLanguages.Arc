using AtomUI;
using AtomUI.Desktop.Controls;
using AtomUI.Desktop.Controls.Themes.Arc;
using AtomUI.Theme.Resources;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Media;
using Button = AtomUI.Desktop.Controls.Button;
using Expander = AtomUI.Desktop.Controls.Expander;
using ScrollViewer = AtomUI.Desktop.Controls.ScrollViewer;
using TabControl = AtomUI.Desktop.Controls.TabControl;
using TabItem = AtomUI.Desktop.Controls.TabItem;
using TextBlock = Avalonia.Controls.TextBlock;

namespace ThemeArcGallery.Features.Layout;

internal static class LayoutShowcases
{
    internal static Control Accordion(GalleryPreviewContext _)
    {
        var items = new[]
        {
            new Expander { Header = "Where are drafts stored?", Content = Paragraph("Drafts stay in the current workspace until you send them.") },
            new Expander { Header = "Who can review a draft?", Content = Paragraph("Editors can invite reviewers. Reviewers can comment and suggest changes.") },
            new Expander { Header = "When is a draft published?", Content = Paragraph("Publish is available after the review checklist is complete.") }
        };
        foreach (var item in items)
        {
            item.GetObservable(Expander.IsExpandedProperty).Subscribe(expanded =>
            {
                if (expanded)
                {
                    foreach (var other in items)
                    {
                        if (other != item)
                        {
                            other.IsExpanded = false;
                        }
                    }
                }
            });
        }
        items[0].IsExpanded = true;
        var list = new StackPanel { Spacing = 6, MaxWidth = 530, HorizontalAlignment = HorizontalAlignment.Left };
        list.Children.AddRange(items);
        return list;
    }

    internal static Control Tabs(GalleryPreviewContext _)
    {
        var tabs = new TabControl { Name = "DraftTabs", MaxWidth = 530, HorizontalAlignment = HorizontalAlignment.Left };
        foreach (var (title, body) in new[]
        {
            ("Overview", "Draft overview"), ("Notes", "Review notes"), ("History", "Publication history")
        })
        {
            tabs.Items.Add(new TabItem { Header = title, Content = Paragraph(body) });
        }
        tabs.SelectedIndex = 0;
        return tabs;
    }

    internal static Control Breadcrumb(GalleryPreviewContext _)
    {
        var path = new[] { "Workspace", "Design", "Release draft" };
        var current = new TextBlock();
        var trail = new Breadcrumb { HorizontalAlignment = HorizontalAlignment.Left };
        var advance = new Button { Content = "Open next level", HorizontalAlignment = HorizontalAlignment.Left };
        var depth = 2;
        trail.NavigateRequest += (_, args) =>
        {
            if (args.BreadcrumbItem.NavigateContext is int level)
            {
                depth = level;
                Refresh();
            }
        };
        advance.Click += (_, _) =>
        {
            if (depth < path.Length - 1)
            {
                depth++;
                Refresh();
            }
        };
        Refresh();
        return new StackPanel { Spacing = 9, Children = { trail, current, advance } };

        void Refresh()
        {
            trail.Items.Clear();
            for (var index = 0; index <= depth; index++)
            {
                var item = new BreadcrumbItem { Content = path[index], NavigateContext = index < depth ? index : null };
                AutomationProperties.SetName(item, index == depth ? $"{path[index]}, current location" : path[index]);
                trail.Items.Add(item);
            }
            current.Text = $"Current location · {path[depth]}";
            advance.IsEnabled = depth < path.Length - 1;
        }
    }

    internal static Control Panels(GalleryPreviewContext _)
    {
        var left = new Border { Name = "NavigationPane", Padding = new Thickness(14), Child = Paragraph("Draft list") };
        var right = new Border { Name = "EditorPane", Padding = new Thickness(14), Child = Paragraph("Editor") };
        left.Bind(Border.BackgroundProperty, new DynamicResourceExtension(SharedTokenKind.ColorFillTertiary));
        right.Bind(Border.BackgroundProperty, new DynamicResourceExtension(SharedTokenKind.ColorBgContainer));
        const int min = 96;
        Splitter.SetMinSize(left, new Dimension(min));
        Splitter.SetMinSize(right, new Dimension(min));
        Splitter.SetSize(left, new Dimension(165));
        var splitter = new Splitter
        {
            Height = 164, MaxWidth = 500, Focusable = true, Children = { left, right }
        };
        AutomationProperties.SetName(splitter, "Resize draft list and editor panes");
        AutomationProperties.SetHelpText(splitter, "Use Left and Right, or Home and End");
        splitter.KeyDown += (_, args) =>
        {
            if (args.Key is Key.Left or Key.Right or Key.Home or Key.End && splitter.IsFocused)
            {
                var maximum = Math.Max(min, left.Bounds.Width + right.Bounds.Width - min);
                var desired = args.Key switch
                {
                    Key.Left => left.Bounds.Width - 16,
                    Key.Right => left.Bounds.Width + 16,
                    Key.Home => min,
                    _ => maximum
                };
                Splitter.SetSize(left, new Dimension(Math.Clamp(desired, min, maximum)));
                args.Handled = true;
            }
        };
        return splitter;
    }

    internal static Control ScrollArea(GalleryPreviewContext _)
    {
        var content = new StackPanel { Spacing = 13, Margin = new Thickness(10, 6, 14, 8) };
        foreach (var index in Enumerable.Range(1, 20))
        {
            content.Children.Add(Paragraph($"Draft revision {index:D2}"));
        }
        var viewer = new ScrollViewer
        {
            Name = "RevisionScroll", Content = content,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto
        };
        AutomationProperties.SetName(viewer, "Draft revisions");
        var top = Edge(VerticalAlignment.Top, "TopFade");
        var bottom = Edge(VerticalAlignment.Bottom, "BottomFade");
        var body = new Grid { Height = 250, MaxWidth = 465, Children = { viewer, top, bottom } };
        viewer.GetObservable(ScrollViewer.OffsetProperty).Subscribe(_ => Update());
        viewer.GetObservable(ScrollViewer.ExtentProperty).Subscribe(_ => Update());
        viewer.GetObservable(ScrollViewer.ViewportProperty).Subscribe(_ => Update());
        body.ResourcesChanged += (_, _) => Update();
        return body;

        void Update()
        {
            var color = body.TryFindResource(SharedTokenKind.ColorBgLayout, body.ActualThemeVariant, out var value) &&
                value is ISolidColorBrush brush ? brush.Color : body.ActualThemeVariant == Avalonia.Styling.ThemeVariant.Dark
                    ? Color.Parse("#151515") : Color.Parse("#FDFDFD");
            var transparent = Color.FromArgb(0, color.R, color.G, color.B);
            top.Height = Math.Clamp(viewer.Offset.Y, 0, 24);
            bottom.Height = Math.Clamp(viewer.Extent.Height - viewer.Viewport.Height - viewer.Offset.Y, 0, 24);
            top.Background = Fade(color, transparent);
            bottom.Background = Fade(transparent, color);
        }
    }

    internal static Control ExpandableText(GalleryPreviewContext _)
    {
        const string longText = "A release draft brings publishing decisions into one place. Review the title, confirm the public summary, and ask another editor to check the details. Keep unresolved notes close to the part of the draft that needs work. Once the checklist is clear, send the draft to reviewers so they can follow the same sequence. You can return to the full text later without losing the current context.";
        var longSample = ArcExpandableText.Create(longText, 3);
        var shortSample = ArcExpandableText.Create("This note fits on one line.", 3);
        return new StackPanel
        {
            MaxWidth = 430, HorizontalAlignment = HorizontalAlignment.Left, Spacing = 16,
            Children = { longSample, shortSample }
        };
    }

    private static Border Edge(VerticalAlignment alignment, string name) => new()
    {
        Name = name, VerticalAlignment = alignment, Margin = new Thickness(0, 0, 14, 0), IsHitTestVisible = false
    };

    private static LinearGradientBrush Fade(Color start, Color end) => new()
    {
        StartPoint = new RelativePoint(.5, 0, RelativeUnit.Relative),
        EndPoint = new RelativePoint(.5, 1, RelativeUnit.Relative),
        GradientStops = { new GradientStop(start, 0), new GradientStop(end, 1) }
    };

    private static TextBlock Paragraph(string value) => new()
    {
        Text = value, TextWrapping = TextWrapping.Wrap
    };
}
