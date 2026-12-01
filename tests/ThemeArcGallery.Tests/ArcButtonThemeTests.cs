using System.Diagnostics;
using AtomUI;
using AtomUI.Controls;
using AtomUI.Controls.Themes.Arc;
using AtomUI.Desktop.Controls;
using AtomUI.Theme;
using AtomUI.Theme.Configuration;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Styling;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Input.Raw;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Xunit;
using Button = AtomUI.Desktop.Controls.Button;
using ListBox = AtomUI.Desktop.Controls.ListBox;

namespace ThemeArcGallery.Tests;

public sealed class ArcButtonThemeTests
{
    [AvaloniaFact]
    public void StandardArcButtonLoadsItsExportedThemeAndKeepsTheLoadingGeometry()
    {
        var buttons = new[] { CustomizableSizeType.Small, CustomizableSizeType.Middle, CustomizableSizeType.Large }
            .Select(size => new Button
            {
                Content = "Save draft", SizeType = size, Icon = ArcIcons.Add(),
                Color = ButtonColor.Default, Variant = ButtonVariant.Solid
            }).ToArray();
        var toolbar = new StackPanel { Orientation = Orientation.Horizontal };
        foreach (var button in buttons)
        {
            toolbar.Children.Add(button);
        }
        var middle = buttons[1];
        middle.Styles.Add(new Style(selector => selector.OfType<Button>())
        {
            Children =
            {
                new ButtonContentStyle { Setters = { new Setter(Visual.OpacityProperty, 0.8d) } },
                new ButtonIconStyle { Setters = { new Setter(Visual.OpacityProperty, 0.75d) } }
            }
        });
        using var host = new ArcTestWindow(new ThemeConfigProvider
        {
            Config = new ThemeConfigBuilder().WithLanguage("Arc").WithAppearance(ThemeAppearance.Light)
                .WithToken(nameof(DesignToken.EnableMotion), "false").Build(),
            Child = toolbar
        }, 1, new AtomUI.Desktop.Controls.Window());

        Assert.Equal([36d, 44d, 50d], buttons.Select(button => button.Bounds.Height));
        var root = Assert.Single(middle.GetVisualDescendants().OfType<Panel>(), panel => panel.Name == "ArcButtonRoot");
        var label = Assert.Single(root.GetVisualDescendants().OfType<ContentPresenter>(),
            part => part.Classes.Contains("semantic-content"));
        var icon = Assert.Single(root.GetVisualDescendants().OfType<IconPresenter>(), part => part.Name == "PART_ButtonIcon");
        var spinner = Assert.Single(root.GetVisualDescendants().OfType<ContentPresenter>(), part => part.Name == "PART_LoadingIcon");
        Assert.Equal(0.8d, label.Opacity);
        Assert.Equal(0.75d, icon.Opacity);
        Assert.True(icon.IsVisible);
        Assert.False(spinner.IsVisible);

        var width = middle.Bounds.Width;
        var nextX = host.Sample(buttons[2]).Bounds.X;
        middle.IsLoading = true;
        middle.Content = "Saved";
        host.FlushLayout();
        Assert.Equal(width, middle.Bounds.Width);
        Assert.Equal(nextX, host.Sample(buttons[2]).Bounds.X);
        Assert.True(spinner.IsVisible);
        Assert.True(icon.IsVisible);
        Assert.Equal(0d, Assert.IsType<Border>(icon.GetVisualParent()).Opacity);
        var center = spinner.TranslatePoint(new Rect(spinner.Bounds.Size).Center, middle);
        Assert.NotNull(center);
        Assert.Equal(middle.Bounds.Width / 2, center.Value.X, precision: 0);
        middle.IsLoading = false;
        host.FlushLayout();
        Assert.Equal("Saved", label.Content);
        Assert.False(spinner.IsVisible);
        Assert.True(middle.Bounds.Width < width);
    }

    [AvaloniaFact]
    public async Task GallerySaveSubmitsOnceWithKeyboardAndShowsTheResult()
    {
        var cancellation = TestContext.Current.CancellationToken;
        var window = new GalleryWindow();
        window.Show();
        try
        {
            window.NavigateToPage("button");
            Flush(window);
            var save = Assert.Single(window.GetVisualDescendants().OfType<Button>(), button => Equals(button.Content, "Save draft"));
            var before = save.Bounds.Width;
            var loadStarts = 0;
            save.PropertyChanged += (_, change) =>
            {
                if (change.Property == Button.IsLoadingProperty && save.IsLoading)
                {
                    loadStarts++;
                }
            };
            save.BringIntoView();
            Assert.True(save.Focus());
            Enter(window);
            Assert.True(save.IsLoading);
            Enter(window);
            Assert.Equal(1, loadStarts);
            Assert.Equal(before, save.Bounds.Width);
            var timer = Stopwatch.StartNew();
            while ((!Equals(save.Content, "Saved") || save.IsLoading) && timer.Elapsed < TimeSpan.FromSeconds(2))
            {
                await Task.Delay(TimeSpan.FromMilliseconds(16), cancellation);
                Flush(window);
            }
            Assert.False(save.IsLoading);
            Assert.Equal("Saved", save.Content);
            Assert.True(save.IsFocused);
            Assert.Equal(1, loadStarts);
        }
        finally
        {
            window.Close();
        }
    }

    private static void Enter(Avalonia.Controls.Window window)
    {
        window.KeyPressQwerty(PhysicalKey.Enter, RawInputModifiers.None);
        window.KeyReleaseQwerty(PhysicalKey.Enter, RawInputModifiers.None);
        Flush(window);
    }

    private static void Flush(Avalonia.Controls.Window window)
    {
        Dispatcher.UIThread.RunJobs();
        window.UpdateLayout();
        Dispatcher.UIThread.RunJobs();
    }
}
