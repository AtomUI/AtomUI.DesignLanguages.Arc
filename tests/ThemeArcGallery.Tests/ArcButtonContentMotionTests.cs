using System.Diagnostics;
using AtomUI.Controls;
using AtomUI.Controls.Themes.Arc;
using AtomUI.Desktop.Controls.Themes.Arc;
using AtomUI.Theme.Styling;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Templates;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Layout;
using Avalonia.Styling;
using Avalonia.VisualTree;
using Xunit;
using Button = AtomUI.Desktop.Controls.Button;

namespace ThemeArcGallery.Tests;

public sealed class ArcButtonContentMotionTests
{
    [AvaloniaFact]
    public async Task LoadingHoldsNaturalWidthAndTheLatestLabelMovesItsNeighbor()
    {
        var cancellation = TestContext.Current.CancellationToken;
        var template = new LabelTemplate();
        var save = new Button { Content = "Save the current draft", Template = template.Create() };
        var cancel = new Button { Content = "Cancel" };
        var row = new StackPanel { Orientation = Orientation.Horizontal, Children = { save, cancel } };
        using var host = new ArcTestWindow(row, 1, new AtomUI.Desktop.Controls.Window());
        var before = host.Sample(save).Bounds.Width;
        var beforeNeighbor = host.Sample(cancel).Bounds.X;
        Assert.True(before > 90);
        Assert.True(double.IsNaN(template.Slot.Width));

        save.IsLoading = true;
        save.Content = "Saved";
        host.FlushLayout();
        Assert.Equal(before, host.Sample(save).Bounds.Width);
        Assert.Equal(beforeNeighbor, host.Sample(cancel).Bounds.X);
        Assert.Equal(0d, template.ActiveLayer.Opacity);
        Assert.Equal("Saved", template.Active.Content);

        save.IsLoading = false;
        await RenderFor(host, 90, cancellation);
        var during = host.Sample(save).Bounds.Width;
        Assert.InRange(during, 30, before - 1);
        Assert.Equal(during, host.Sample(cancel).Bounds.X);
        save.Content = "Saving changes again";
        await RenderFor(host, 35, cancellation);
        save.Content = "Saved";
        Assert.Equal(AccessibilityView.Raw, AutomationProperties.GetAccessibilityView(template.Exit));
        await RenderFor(host, 470, cancellation);
        Assert.True(host.Sample(save).Bounds.Width < before);
        Assert.Equal(host.Sample(save).Bounds.Width, host.Sample(cancel).Bounds.X);
        Assert.Equal("Saved", template.Active.Content);
        Assert.Null(template.Exit.Content);
        Assert.True(double.IsNaN(template.Slot.Width));
    }

    [AvaloniaFact]
    public async Task AppWidthAndCustomVisualSurviveResizeAndTemplateReplacement()
    {
        var cancellation = TestContext.Current.CancellationToken;
        var initial = new LabelTemplate();
        var save = new Button { Content = "Save draft", Width = 180, Template = initial.Create(), Icon = ArcIcons.Add() };
        save.Styles.Add(new Style(selector => selector.OfType<Button>())
        {
            Children =
            {
                new ButtonContentStyle { Setters = { new Setter(Visual.OpacityProperty, 0.8d) } },
                new ButtonIconStyle { Setters = { new Setter(Visual.OpacityProperty, 0.7d) } }
            }
        });
        var panel = new StackPanel { Children = { save } };
        using var host = new ArcTestWindow(panel, 1, new AtomUI.Desktop.Controls.Window());
        Assert.Equal(0.7d, initial.Icon.Opacity);
        Assert.Equal(0.8d, initial.Active.Opacity);
        save.Content = "Saved";
        host.Window.Width = 530;
        host.FlushLayout();
        Assert.Equal(180d, host.Sample(save).Bounds.Width);
        Assert.True(double.IsNaN(initial.Slot.Width));

        var content = new Border { Width = 64, Height = 18 };
        save.Content = content;
        host.FlushLayout();
        Assert.Same(content, initial.Active.Child);
        Assert.Null(initial.Exit.Content);

        var replacement = new LabelTemplate();
        save.Template = replacement.Create();
        host.FlushLayout();
        await RenderFor(host, 270, cancellation);
        Assert.Same(content, replacement.Active.Child);
        Assert.Single(save.GetVisualDescendants(), visual => ReferenceEquals(visual, content));
        Assert.Null(initial.Active.Content);
        Assert.Null(initial.Exit.Content);
        Assert.Equal(180d, host.Sample(save).Bounds.Width);
        Assert.Equal(0.7d, replacement.Icon.Opacity);
        Assert.Equal(0.8d, replacement.Active.Opacity);
        panel.Children.Remove(save);
        save.Content = "Resume";
        panel.Children.Add(save);
        host.FlushLayout();
        Assert.Equal("Resume", replacement.Active.Content);
    }

    private static async Task RenderFor(ArcTestWindow host, int duration, CancellationToken cancellation)
    {
        var time = Stopwatch.StartNew();
        do
        {
            await Task.Delay(TimeSpan.FromMilliseconds(16), cancellation);
            host.FlushLayout();
            using var frame = host.Window.CaptureRenderedFrame();
            Assert.NotNull(frame);
        } while (time.ElapsedMilliseconds < duration);
    }

    private sealed class LabelTemplate
    {
        public Grid Slot { get; private set; } = null!;

        public ContentPresenter Active { get; private set; } = null!;

        public ContentPresenter Exit { get; private set; } = null!;

        public IconPresenter Icon { get; private set; } = null!;

        public Border ActiveLayer { get; private set; } = null!;

        public FuncControlTemplate<Button> Create() => new((button, _) =>
        {
            Active = new ContentPresenter { HorizontalAlignment = HorizontalAlignment.Center };
            Active.Classes.Add("semantic-content");
            Exit = new ContentPresenter();
            ActiveLayer = new Border { Child = Active };
            Slot = new Grid { Children = { ActiveLayer, new Canvas { Children = { Exit } } } };
            new ArcButtonContentMotion(button, Slot, ActiveLayer, Active, Exit);
            var content = new StackPanel { Orientation = Orientation.Horizontal };
            if (button.Icon is { } icon)
            {
                Icon = new IconPresenter { Icon = icon, Width = 16, Height = 16 };
                Icon.Classes.Add("semantic-icon");
                content.Children.Add(Icon);
            }
            content.Children.Add(Slot);
            return new Border { Padding = new Thickness(16, 0), Child = content };
        });
    }
}
