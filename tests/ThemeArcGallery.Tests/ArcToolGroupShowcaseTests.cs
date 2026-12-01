using System.Diagnostics;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Xunit;
using Button = AtomUI.Desktop.Controls.Button;
using MenuItem = AtomUI.Desktop.Controls.MenuItem;
using ListBox = AtomUI.Desktop.Controls.ListBox;
using SplitButton = AtomUI.Desktop.Controls.SplitButton;

namespace ThemeArcGallery.Tests;

public sealed class ArcToolGroupShowcaseTests
{
    [AvaloniaFact]
    public async Task SplitButtonSeparatesItsCommandsAndKeepsTheArrowAnchor()
    {
        var window = Open("split-button");
        try
        {
            var split = Assert.Single(window.GetVisualDescendants().OfType<SplitButton>(),
                control => control.Name == "BasicSplitButton");
            var primary = Part(split, "semantic-primary");
            var arrow = Part(split, "semantic-secondary");
            var before = arrow.TranslatePoint(default, window);
            Click(window, primary);
            Assert.True(Shows(window, "Draft saves: 1"));
            Assert.False(split.Flyout!.IsOpen);
            Click(window, arrow);
            await WaitUntil(window, () => split.Flyout.IsOpen);
            Assert.Equal(before, arrow.TranslatePoint(default, window));
            Assert.True(Shows(window, "Draft saves: 1"));
            Press(window, PhysicalKey.Escape);
            await WaitUntil(window, () => !split.Flyout.IsOpen && arrow.IsFocused);
            Click(window, arrow);
            await WaitUntil(window, () => window.GetVisualDescendants().OfType<MenuItem>()
                .Any(item => Equals(item.Header, "Export draft")));
            Click(window, Assert.Single(window.GetVisualDescendants().OfType<MenuItem>(),
                item => Equals(item.Header, "Export draft")));
            await WaitUntil(window, () => Shows(window, "Draft exported"));
            Assert.False(Shows(window, "Draft saves: 2"));
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public async Task FloatingGroupMovesOneHighlightAndKeyboardExecutesOnlyItsCurrentAction()
    {
        var window = Open("floating-button-group");
        try
        {
            var first = Named(window, "Move up");
            var middle = Named(window, "Duplicate");
            var last = Named(window, "Add below");
            var group = first.GetVisualAncestors().OfType<Grid>().First(grid => grid.Children.OfType<Canvas>().Any());
            var canvas = Assert.Single(group.Children.OfType<Canvas>());
            window.MouseMove(Center(first, window));
            await WaitUntil(window, () => canvas.Children.OfType<Border>().Any(item => item.IsVisible));
            var highlight = Assert.Single(canvas.Children.OfType<Border>());
            var start = Canvas.GetTop(highlight);
            window.MouseMove(Center(last, window));
            await WaitUntil(window, () => Canvas.GetTop(highlight) > start + 30);
            Assert.Same(highlight, Assert.Single(canvas.Children.OfType<Border>()));
            Assert.True(middle.Focus());
            window.MouseMove(new Point(150, 40));
            Press(window, PhysicalKey.End);
            Assert.True(last.IsFocused);
            Press(window, PhysicalKey.Home);
            Assert.True(first.IsFocused);
            Press(window, PhysicalKey.ArrowDown);
            Assert.True(middle.IsFocused);
            Press(window, PhysicalKey.Space);
            Assert.True(Shows(window, "Duplicate: 1"));
            Assert.False(Shows(window, "Move up: 1"));
            Assert.False(Shows(window, "Add below: 1"));
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public async Task ExpandingGroupReflowsItsNeighborsAndResetsTheReceipt()
    {
        var window = Open("expanding-button-group");
        try
        {
            var save = Named(window, "Save");
            var duplicate = Named(window, "Duplicate draft");
            var note = Named(window, "Add note");
            Assert.Equal("Save", save.Content);
            var width = duplicate.Bounds.Width;
            var noteStart = note.TranslatePoint(default, window)!.Value.X;
            window.MouseMove(Center(duplicate, window));
            await WaitUntil(window, () => duplicate.Bounds.Width > width + 15 &&
                note.TranslatePoint(default, window)!.Value.X > noteStart + 10);
            Assert.Equal("Duplicate draft", duplicate.Content);
            Assert.Equal(string.Empty, save.Content);
            window.MouseMove(new Point(120, 44));
            Assert.True(save.Focus(NavigationMethod.Tab));
            Press(window, PhysicalKey.ArrowRight);
            Assert.True(duplicate.IsFocused);
            Press(window, PhysicalKey.Enter);
            await WaitUntil(window, () => Equals(duplicate.Content, "Duplicated"));
            Assert.True(Shows(window, "Duplicated"));
            await WaitUntil(window, () => Equals(duplicate.Content, "Duplicate draft"));
            Assert.True(duplicate.IsFocused);
        }
        finally
        {
            window.Close();
        }
    }

    private static GalleryWindow Open(string slug)
    {
        var window = new GalleryWindow();
        window.Show();
        window.NavigateToPage(slug);
        Flush(window);
        return window;
    }

    private static bool Shows(GalleryWindow window, string text) =>
        window.GetVisualDescendants().OfType<TextBlock>().Any(item => item.Text == text);

    private static Button Part(SplitButton split, string part) =>
        Assert.Single(split.GetVisualDescendants().OfType<Button>(), button => button.Classes.Contains(part));

    private static Button Named(GalleryWindow window, string name) =>
        Assert.Single(window.GetVisualDescendants().OfType<Button>(), button => AutomationProperties.GetName(button) == name);

    private static Point Center(Control control, GalleryWindow window) =>
        control.TranslatePoint(new Rect(control.Bounds.Size).Center, window)!.Value;

    private static void Click(GalleryWindow window, Control button)
    {
        var center = Center(button, window);
        window.MouseDown(center, MouseButton.Left);
        window.MouseUp(center, MouseButton.Left);
        Flush(window);
    }

    private static void Press(GalleryWindow window, PhysicalKey key)
    {
        window.KeyPressQwerty(key, RawInputModifiers.None);
        window.KeyReleaseQwerty(key, RawInputModifiers.None);
        Flush(window);
    }

    private static void Flush(GalleryWindow window)
    {
        Dispatcher.UIThread.RunJobs();
        window.UpdateLayout();
        Dispatcher.UIThread.RunJobs();
    }

    private static async Task WaitUntil(GalleryWindow window, Func<bool> predicate)
    {
        var clock = Stopwatch.StartNew();
        while (!predicate() && clock.Elapsed < TimeSpan.FromSeconds(2.5))
        {
            await Task.Delay(16, TestContext.Current.CancellationToken);
            Flush(window);
            using var frame = window.CaptureRenderedFrame();
            Assert.NotNull(frame);
        }
        Assert.True(predicate());
    }
}
