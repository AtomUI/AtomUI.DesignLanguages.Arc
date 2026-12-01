using System.Diagnostics;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Xunit;
using AutoCompleteSearchEdit = AtomUI.Desktop.Controls.AutoCompleteSearchEdit;
using Button = AtomUI.Desktop.Controls.Button;
using CheckableTag = AtomUI.Desktop.Controls.CheckableTag;
using Select = AtomUI.Desktop.Controls.Select;
using Tag = AtomUI.Desktop.Controls.Tag;

namespace ThemeArcGallery.Tests;

public sealed class ArcSelectionShowcaseTests
{
    [AvaloniaFact]
    public async Task SelectOpensMovesSelectsAndClosesThroughItsNormalKeys()
    {
        using var host = new Host("select");
        var window = host.Window;
        var select = Selector(window);
        Assert.True(select.Focus());
        Press(window, PhysicalKey.ArrowDown);
        await WaitFor(window, () => select.IsDropDownOpen && Label(window, "Atlas") is not null);
        Press(window, PhysicalKey.ArrowDown);
        Press(window, PhysicalKey.Enter);
        await WaitFor(window, () => !select.IsDropDownOpen && select.SelectedOption is not null);
        Assert.True(Shows(window, $"Project · {select.SelectedOption!.Header}"));
        var selected = select.SelectedOption;
        Press(window, PhysicalKey.ArrowDown);
        Assert.True(select.IsDropDownOpen);
        Press(window, PhysicalKey.Escape);
        Assert.False(select.IsDropDownOpen);
        Assert.Same(selected, select.SelectedOption);
    }

    [AvaloniaFact]
    public async Task SearchableComboFiltersConfirmsAndReportsNoMatch()
    {
        using var host = new Host("combobox");
        var window = host.Window;
        var auto = Assert.Single(window.ActivePage!.GetVisualDescendants().OfType<AutoCompleteSearchEdit>());
        var input = Assert.Single(auto.GetVisualDescendants().OfType<TextBox>());
        Assert.True(input.Focus());
        Type(window, "zzzz");
        await WaitFor(window, () => Shows(window, "No matching projects"));
        input.SelectAll();
        Type(window, "ced");
        await WaitFor(window, () => auto.IsDropDownOpen && Label(window, "Cedar") is not null);
        Press(window, PhysicalKey.ArrowDown);
        Press(window, PhysicalKey.Enter);
        await WaitFor(window, () => auto.Value == "Cedar" && Shows(window, "Project · Cedar"));
    }

    [AvaloniaFact]
    public async Task MultipleSelectPersistsRemovesAndClearsTheBoundOptions()
    {
        using var host = new Host("multi-select");
        var window = host.Window;
        var select = Selector(window);
        Click(window, select);
        await ClickOption(window, "Ada");
        await ClickOption(window, "Morgan");
        Assert.Equal(new[] { "Ada", "Morgan" }, select.SelectedOptions!.Select(option => option.Header as string));
        Press(window, PhysicalKey.Escape);
        Assert.False(select.IsDropDownOpen);
        Click(window, select);
        await WaitFor(window, () => select.IsDropDownOpen);
        Assert.Equal(2, select.SelectedOptions!.Count);
        Press(window, PhysicalKey.Escape);
        var tag = Assert.Single(select.GetVisualDescendants().OfType<Tag>(), item => item.Text == "Ada");
        var remove = Assert.Single(tag.GetVisualDescendants().OfType<Control>(), item => item.Classes.Contains("semantic-item-remove"));
        Click(window, remove);
        Assert.Equal("Morgan", Assert.Single(select.SelectedOptions!).Header);
        window.MouseMove(Center(select, window));
        var clear = Assert.Single(select.GetVisualDescendants().OfType<Control>(),
            item => item.Classes.Contains("semantic-clear") && item.IsEffectivelyVisible);
        Click(window, clear);
        Assert.Empty(select.SelectedOptions ?? []);
    }

    [AvaloniaFact]
    public async Task MorphSelectReopensAtItsAnchorAndUsesTypedFiltering()
    {
        using var host = new Host("morph-select");
        var window = host.Window;
        var select = Selector(window);
        var before = select.TranslatePoint(default, window);
        Click(window, select);
        await WaitFor(window, () => select.IsDropDownOpen && Label(window, "Spacious") is not null);
        Press(window, PhysicalKey.Escape);
        Click(window, select);
        await WaitFor(window, () => select.IsDropDownOpen);
        var input = Assert.Single(select.GetVisualDescendants().OfType<TextBox>(), item => item.Classes.Contains("semantic-input"));
        Assert.True(input.Focus());
        Type(window, "spac");
        Assert.Equal("spac", input.Text);
        await WaitFor(window, () => Label(window, "Spacious") is not null && Label(window, "Compact") is null);
        Press(window, PhysicalKey.ArrowDown);
        Press(window, PhysicalKey.Enter);
        await WaitFor(window, () => !select.IsDropDownOpen && Shows(window, "Density · Spacious"));
        Assert.Equal(before, select.TranslatePoint(default, window));
    }

    [AvaloniaFact]
    public async Task ChipsCombineFiltersAndPreserveAnOptionAcrossOverflow()
    {
        using var host = new Host("chip-group");
        var window = host.Window;
        var first = Assert.Single(window.ActivePage!.GetVisualDescendants().OfType<CheckableTag>(), item => Equals(item.Content, "Design"));
        var review = Assert.Single(window.ActivePage!.GetVisualDescendants().OfType<CheckableTag>(), item => Equals(item.Content, "Review"));
        Assert.True(first.Focus());
        Press(window, PhysicalKey.Space);
        Press(window, PhysicalKey.ArrowRight);
        Assert.True(review.IsFocused);
        Press(window, PhysicalKey.Space);
        Assert.True(Shows(window, "Design + Review"));
        var more = Assert.Single(window.ActivePage!.GetVisualDescendants().OfType<Button>(), item => Equals(item.Content, "More filters"));
        Click(window, more);
        var archive = Assert.Single(window.ActivePage!.GetVisualDescendants().OfType<CheckableTag>(), item => Equals(item.Content, "Archived"));
        await WaitFor(window, () => archive.IsEffectivelyVisible && archive.Bounds.Width > 0);
        Click(window, archive);
        Assert.True(Shows(window, "Design + Review + Archived"));
        Click(window, more);
        Assert.False(archive.IsVisible);
        Assert.True(archive.IsChecked);
        Click(window, first);
        Assert.True(Shows(window, "Review + Archived"));
    }

    private sealed class Host : IDisposable
    {
        public readonly GalleryWindow Window = new();
        public Host(string slug)
        {
            Window.Show();
            Window.NavigateToPage(slug);
            Flush(Window);
        }

        public void Dispose() => Window.Close();
    }

    private static Select Selector(GalleryWindow window) =>
        Assert.Single(window.ActivePage!.GetVisualDescendants().OfType<Select>());

    private static TextBlock? Label(GalleryWindow window, string text) =>
        window.GetVisualDescendants().OfType<TextBlock>().FirstOrDefault(item => item.IsEffectivelyVisible && item.Text == text);

    private static bool Shows(GalleryWindow window, string text) => Label(window, text) is not null;

    private static async Task ClickOption(GalleryWindow window, string text)
    {
        await WaitFor(window, () => Label(window, text) is { Bounds.Height: > 0 });
        Click(window, Label(window, text)!);
    }

    private static Point Center(Control control, GalleryWindow window) =>
        control.TranslatePoint(new Rect(control.Bounds.Size).Center, window)!.Value;

    private static void Click(GalleryWindow window, Control control)
    {
        var point = Center(control, window);
        window.MouseMove(point);
        window.MouseDown(point, MouseButton.Left);
        window.MouseUp(point, MouseButton.Left);
        Flush(window);
    }

    private static void Type(GalleryWindow window, string text)
    {
        window.KeyTextInput(text);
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

    private static async Task WaitFor(GalleryWindow window, Func<bool> condition)
    {
        var time = Stopwatch.StartNew();
        while (!condition() && time.Elapsed < TimeSpan.FromSeconds(2))
        {
            await Task.Delay(16, TestContext.Current.CancellationToken);
            Flush(window);
            using var frame = window.CaptureRenderedFrame();
            Assert.NotNull(frame);
        }
        Assert.True(condition());
    }
}
