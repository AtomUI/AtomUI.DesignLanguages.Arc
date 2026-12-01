using System.Diagnostics;
using AtomUI.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Input.Platform;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Xunit;
using Button = AtomUI.Desktop.Controls.Button;
using LineEdit = AtomUI.Desktop.Controls.LineEdit;
using ListBox = AtomUI.Desktop.Controls.ListBox;
using NumericUpDown = AtomUI.Desktop.Controls.NumericUpDown;
using ProgressBar = AtomUI.Desktop.Controls.ProgressBar;
using SearchEdit = AtomUI.Desktop.Controls.SearchEdit;
using Tag = AtomUI.Desktop.Controls.Tag;
using TextArea = AtomUI.Desktop.Controls.TextArea;

namespace ThemeArcGallery.Tests;

public sealed class ArcEditingShowcaseTests
{
    [AvaloniaFact]
    public void InputReportsTheErrorWithoutChangingTheEditBounds()
    {
        using var host = new Host("input");
        var window = host.Window;
        var input = Assert.Single(window.GetVisualDescendants().OfType<LineEdit>(), editor => editor.PlaceholderText == "Release draft");
        var bounds = input.Bounds.Size;
        Assert.True(input.Focus());
        Type(window, "abc");
        Assert.Equal(InputControlStatus.Error, input.Status);
        Assert.True(Shows(window, "Use at least four characters"));
        Type(window, "d");
        Assert.Equal(InputControlStatus.Default, input.Status);
        Assert.Equal(bounds, input.Bounds.Size);
        Assert.Contains(window.GetVisualDescendants().OfType<LineEdit>(), editor =>
            editor.Text == "Workspace title" && !editor.IsEnabled);
    }

    [AvaloniaFact]
    public async Task TextAreaPastesMultilineTextAndClearKeepsTheEditorFocused()
    {
        using var host = new Host("textarea");
        var window = host.Window;
        var input = Assert.Single(window.GetVisualDescendants().OfType<TextArea>());
        Assert.True(input.Focus());
        var clipboard = Assert.IsAssignableFrom<IClipboard>(window.Clipboard);
        await clipboard.SetTextAsync("First note\nSecond note");
        input.Paste();
        await WaitUntil(window, () => input.Text == "First note\nSecond note");
        Press(window, PhysicalKey.Enter);
        Type(window, "Third note");
        Assert.Equal("First note\nSecond note\nThird note", input.Text);
        Clear(window, input);
        Assert.True(string.IsNullOrEmpty(input.Text));
        Assert.True(input.IsKeyboardFocusWithin);
    }

    [AvaloniaFact]
    public async Task NumberFieldAppliesRealStepAndTypedLimits()
    {
        using var host = new Host("number-field");
        var window = host.Window;
        var box = Assert.Single(window.GetVisualDescendants().OfType<NumericUpDown>());
        var editor = Assert.Single(box.GetVisualDescendants().OfType<TextBox>(), item => item.Classes.Contains("semantic-input"));
        Assert.True(editor.Focus());
        for (var index = 0; index < 9; index++)
        {
            Press(window, PhysicalKey.ArrowUp);
        }
        await WaitUntil(window, () => box.Value == 8);
        editor.SelectAll();
        Type(window, "0");
        Press(window, PhysicalKey.Enter);
        await WaitUntil(window, () => box.Value == 1);
        Assert.Equal("1", editor.Text);
        Assert.True(Shows(window, "1 reviewer"));
    }

    [AvaloniaFact]
    public void PasswordVisibilityKeepsTheValueSelectionAndFocus()
    {
        using var host = new Host("password-field");
        var window = host.Window;
        var input = Assert.Single(window.GetVisualDescendants().OfType<LineEdit>(), editor => editor.PasswordChar != default);
        Assert.True(input.Focus());
        Type(window, "Sample12?");
        input.SelectionStart = 1;
        input.SelectionEnd = 4;
        var toggle = Assert.Single(input.GetVisualDescendants().OfType<Control>(), part => part.Name == "PART_RevealButton");
        Click(window, toggle);
        Assert.True(input.RevealPassword);
        Assert.True(input.IsFocused);
        Assert.Equal((1, 4), (input.SelectionStart, input.SelectionEnd));
        Click(window, toggle);
        Assert.False(input.RevealPassword);
        Assert.Equal("Sample12?", input.Text);
        Assert.Equal((1, 4), (input.SelectionStart, input.SelectionEnd));
    }

    [AvaloniaFact]
    public async Task SearchSubmitsClearsAndAllowsImmediateTyping()
    {
        using var host = new Host("search-field");
        var window = host.Window;
        var input = Assert.Single(window.GetVisualDescendants().OfType<SearchEdit>());
        Assert.True(input.Focus());
        Type(window, "review");
        Press(window, PhysicalKey.Enter);
        await WaitUntil(window, () => Shows(window, "2 matching drafts"));
        Clear(window, input);
        Assert.True(string.IsNullOrEmpty(input.Text));
        Assert.True(input.IsFocused);
        Type(window, "release");
        Press(window, PhysicalKey.Enter);
        Assert.True(Shows(window, "1 matching drafts"));
    }

    [AvaloniaFact]
    public void TagDelimitersAndBackspaceEditTheSameCollection()
    {
        using var host = new Host("tag-input");
        var window = host.Window;
        var input = Edit(window);
        Assert.True(input.Focus());
        Type(window, "review,final,");
        Assert.Equal(new[] { "design", "review", "final" }, Tags(window));
        Press(window, PhysicalKey.Backspace);
        Assert.Equal(new[] { "design", "review" }, Tags(window));
        Type(window, "ready");
        Press(window, PhysicalKey.Enter);
        Assert.Equal(new[] { "design", "review", "ready" }, Tags(window));
        Assert.True(input.IsFocused);
    }

    [AvaloniaFact]
    public void InlineEditCancelsThenCommitsAtTheSameFocusLocation()
    {
        using var host = new Host("inline-edit");
        var window = host.Window;
        Activate(window, Command(window, "Release draft"));
        var editor = Edit(window);
        Assert.True(editor.IsFocused);
        Type(window, "Discarded title");
        Press(window, PhysicalKey.Escape);
        Assert.True(Command(window, "Release draft").IsFocused);
        Activate(window, Command(window, "Release draft"));
        Type(window, "Approved draft");
        Press(window, PhysicalKey.Enter);
        Assert.True(Command(window, "Approved draft").IsFocused);
    }

    [AvaloniaFact]
    public void ExpandingSearchSelectsTheFilteredItemAndEscapeRestoresTheButton()
    {
        using var host = new Host("expanding-search");
        var window = host.Window;
        var opener = Command(window, "Find a draft");
        Activate(window, opener);
        var input = Assert.Single(window.GetVisualDescendants().OfType<SearchEdit>());
        Assert.True(input.IsFocused);
        Type(window, "release");
        Press(window, PhysicalKey.Enter);
        Assert.True(opener.IsFocused);
        Assert.True(Shows(window, "Opened Release notes"));
        Activate(window, opener);
        Press(window, PhysicalKey.Escape);
        Assert.True(opener.IsFocused);
        Assert.True(Shows(window, "Search cancelled"));
    }

    [AvaloniaFact]
    public void PasswordStrengthChangesWhenARequirementIsRemoved()
    {
        using var host = new Host("password-strength");
        var window = host.Window;
        var meter = Assert.Single(window.GetVisualDescendants().OfType<ProgressBar>());
        var input = Edit(window);
        Assert.True(input.Focus());
        Type(window, "SamplePass29!");
        Assert.Equal(4, meter.Value);
        Assert.True(Shows(window, "Strong"));
        Press(window, PhysicalKey.Backspace);
        Assert.Equal(3, meter.Value);
        Assert.True(Shows(window, "Fair"));
        Assert.True(Shows(window, "Missing · A symbol"));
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

    private static bool Shows(GalleryWindow window, string value) =>
        window.GetVisualDescendants().OfType<TextBlock>().Any(item => item.IsEffectivelyVisible && item.Text == value);

    private static string?[] Tags(GalleryWindow window) =>
        window.ActivePage!.FindControl<ContentControl>("PagePreview")!.GetVisualDescendants()
            .OfType<Tag>().Select(tag => tag.Text).ToArray();

    private static LineEdit Edit(GalleryWindow window) =>
        Assert.Single(window.GetVisualDescendants().OfType<LineEdit>(), editor => editor.IsEffectivelyVisible);

    private static Button Command(GalleryWindow window, string text) =>
        Assert.Single(window.GetVisualDescendants().OfType<Button>(), button => Equals(button.Content, text));

    private static void Clear(GalleryWindow window, Control input)
    {
        var clear = Assert.Single(input.GetVisualDescendants().OfType<Control>(),
            control => control.Classes.Contains("semantic-clear") && control.IsEffectivelyVisible);
        Click(window, clear);
    }

    private static void Click(GalleryWindow window, Control control)
    {
        var point = control.TranslatePoint(new Rect(control.Bounds.Size).Center, window)!.Value;
        window.MouseDown(point, MouseButton.Left);
        window.MouseUp(point, MouseButton.Left);
        Flush(window);
    }

    private static void Activate(GalleryWindow window, Button button)
    {
        Assert.True(button.Focus());
        Press(window, PhysicalKey.Enter);
    }

    private static void Press(GalleryWindow window, PhysicalKey key)
    {
        window.KeyPressQwerty(key, RawInputModifiers.None);
        window.KeyReleaseQwerty(key, RawInputModifiers.None);
        Flush(window);
    }

    private static void Type(GalleryWindow window, string text)
    {
        window.KeyTextInput(text);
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
        var timeout = Stopwatch.StartNew();
        while (!predicate() && timeout.Elapsed < TimeSpan.FromSeconds(2))
        {
            await Task.Delay(16, TestContext.Current.CancellationToken);
            Flush(window);
            using var frame = window.CaptureRenderedFrame();
            Assert.NotNull(frame);
        }
        Assert.True(predicate());
    }
}
