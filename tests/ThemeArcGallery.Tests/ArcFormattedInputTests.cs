using System.Diagnostics;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Input.Platform;
using Avalonia.Threading;
using Avalonia.VisualTree;
using ThemeArcGallery.Features.Editing;
using Xunit;
using Button = AtomUI.Desktop.Controls.Button;
using ComboBox = AtomUI.Desktop.Controls.ComboBox;
using LineEdit = AtomUI.Desktop.Controls.LineEdit;

namespace ThemeArcGallery.Tests;

public sealed class ArcFormattedInputTests
{
    [AvaloniaFact]
    public async Task PhonePastesAnInternationalNumberAndEditsNationalDigitsAtTheCaret()
    {
        using var host = new Host("phone-input");
        var window = host.Window;
        var editor = Editor(window);
        var countries = Assert.Single(window.ActivePage!.GetVisualDescendants().OfType<ComboBox>());
        Assert.Equal(49, countries.Items.Count);
        Assert.True(editor.Focus());
        await Assert.IsAssignableFrom<IClipboard>(window.Clipboard).SetTextAsync("+44 (0)7911 123456");
        editor.Paste();
        await WaitUntil(window, () => Shows(window, "E.164 · +447911123456"));
        Assert.Equal("GB", Assert.IsType<PhoneCountry>(countries.SelectedItem).Iso);
        Assert.Equal("7911 123456", editor.Text);
        Assert.True(editor.IsFocused);

        countries.SelectedItem = PhoneFormats.Countries[0];
        editor.SelectAll();
        Type(window, "201555123");
        editor.CaretIndex = PhoneFormats.CaretAfterDigits(editor.Text!, 6);
        Type(window, "0");
        await WaitUntil(window, () => Shows(window, "E.164 · +12015550123"));
        Assert.Equal("(201) 555-0123", editor.Text);
        Assert.Equal(7, PhoneFormats.Digits(editor.Text![..editor.CaretIndex]).Length);
    }

    [AvaloniaFact]
    public async Task MoneyPastesGroupsRoundsAndChangesItsMinorUnitPrecision()
    {
        using var host = new Host("money-input");
        var window = host.Window;
        var input = Editor(window);
        var currency = Assert.Single(window.ActivePage!.GetVisualDescendants().OfType<ComboBox>());
        Assert.True(input.Focus());
        await Assert.IsAssignableFrom<IClipboard>(window.Clipboard).SetTextAsync("$1,234.567");
        input.Paste();
        await WaitUntil(window, () => input.Text == "$1,234.567");
        Press(window, PhysicalKey.Enter);
        Assert.Equal("1,234.57", input.Text);
        Assert.True(Shows(window, "USD · 123457 minor units"));
        currency.SelectedIndex = 2;
        Flush(window);
        Assert.Equal("1,235", input.Text);
        Assert.True(Shows(window, "JPY · 1235 minor units"));
    }

    [AvaloniaFact]
    public void ScrubUsesPointerCaptureAndTheSameValueAfterAnExpressionOrCancellation()
    {
        using var host = new Host("scrub-input");
        var window = host.Window;
        var input = Editor(window);
        var label = FindButton(window, "Width");
        var origin = label.TranslatePoint(new Rect(label.Bounds.Size).Center, window)!.Value;
        window.MouseDown(origin, MouseButton.Left);
        window.MouseMove(origin + new Vector(32, 0), RawInputModifiers.LeftMouseButton);
        window.MouseUp(origin + new Vector(32, 0), MouseButton.Left);
        Flush(window);
        Assert.Equal("80 px", input.Text);
        Assert.True(input.Focus());
        input.SelectAll();
        Type(window, "(6 + 3) * 4 px");
        Press(window, PhysicalKey.Enter);
        Assert.Equal("36 px", input.Text);
        input.SelectAll();
        Type(window, "12 / 0 px");
        Press(window, PhysicalKey.Enter);
        Assert.True(Shows(window, "Use a number or an expression with px, %, or deg"));
        Press(window, PhysicalKey.Escape);
        Assert.Equal("36 px", input.Text);
        Assert.True(input.IsFocused);
    }

    [AvaloniaFact]
    public void ShortcutReportsConflictsRecordsSearchesAndClears()
    {
        using var host = new Host("shortcut-recorder");
        var window = host.Window;
        var platform = OperatingSystem.IsMacOS() ? RawInputModifiers.Meta : RawInputModifiers.Control;
        var button = FindButton(window, "Record shortcut");
        Assert.True(button.Focus());
        Press(window, PhysicalKey.Enter);
        Press(window, PhysicalKey.S, platform);
        Assert.True(Shows(window, "Already used by Save draft"));
        Press(window, PhysicalKey.X, platform | RawInputModifiers.Shift);
        var expected = OperatingSystem.IsMacOS() ? "⌘+Shift+X" : "Ctrl+Shift+X";
        Assert.Equal(expected, button.Content);
        var search = Editor(window);
        Assert.True(search.Focus());
        Type(window, "Publish");
        var result = OperatingSystem.IsMacOS() ? "⌘+Enter  Publish" : "Ctrl+Enter  Publish";
        Assert.True(Shows(window, result));
        var clear = FindButton(window, "Clear shortcut");
        Assert.True(clear.Focus());
        Press(window, PhysicalKey.Enter);
        Assert.Equal("Record shortcut", button.Content);
        Assert.True(button.IsFocused);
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

    private static LineEdit Editor(GalleryWindow window) =>
        Assert.Single(window.ActivePage!.GetVisualDescendants().OfType<LineEdit>());

    private static Button FindButton(GalleryWindow window, string text) =>
        Assert.Single(window.ActivePage!.GetVisualDescendants().OfType<Button>(), button => Equals(button.Content, text));

    private static bool Shows(GalleryWindow window, string text) =>
        window.ActivePage!.GetVisualDescendants().OfType<TextBlock>().Any(item => item.IsEffectivelyVisible && item.Text == text);

    private static void Type(GalleryWindow window, string text)
    {
        window.KeyTextInput(text);
        Flush(window);
    }

    private static void Press(GalleryWindow window, PhysicalKey key, RawInputModifiers modifiers = RawInputModifiers.None)
    {
        window.KeyPressQwerty(key, modifiers);
        window.KeyReleaseQwerty(key, modifiers);
        Flush(window);
    }

    private static void Flush(GalleryWindow window)
    {
        Dispatcher.UIThread.RunJobs();
        window.UpdateLayout();
        Dispatcher.UIThread.RunJobs();
    }

    private static async Task WaitUntil(GalleryWindow window, Func<bool> condition)
    {
        var timeout = Stopwatch.StartNew();
        while (!condition() && timeout.Elapsed < TimeSpan.FromSeconds(2))
        {
            await Task.Delay(16, TestContext.Current.CancellationToken);
            Flush(window);
            using var frame = window.CaptureRenderedFrame();
            Assert.NotNull(frame);
        }
        Assert.True(condition());
    }
}
