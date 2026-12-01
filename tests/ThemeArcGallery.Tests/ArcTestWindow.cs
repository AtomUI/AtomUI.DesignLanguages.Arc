using System.Diagnostics;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Input.Raw;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace ThemeArcGallery.Tests;

internal sealed class ArcTestWindow : IDisposable
{
    private readonly long _start = Stopwatch.GetTimestamp();

    public ArcTestWindow(Control content, double scale, Window? window = null)
    {
        Window = window ?? new Window();
        Window.Width = 480;
        Window.Height = 240;
        Window.Content = content;
        try
        {
            Window.Show();
            Window.SetRenderScaling(scale);
            FlushLayout();
        }
        catch
        {
            Window.Close();
            throw;
        }
    }

    public Window Window { get; }

    public void PressKey(PhysicalKey physicalKey)
    {
        Window.KeyPressQwerty(physicalKey, RawInputModifiers.None);
        Window.KeyReleaseQwerty(physicalKey, RawInputModifiers.None);
        FlushLayout();
    }

    public void MoveTo(Control target)
    {
        Window.MouseMove(BoundsOf(target).Center);
    }

    public LayoutSample Sample(Control target) =>
        new(Stopwatch.GetElapsedTime(_start), BoundsOf(target), target.IsFocused, target.IsPointerOver);

    public void FlushLayout()
    {
        Dispatcher.UIThread.RunJobs();
        Window.UpdateLayout();
    }

    public void Dispose() => Window.Close();

    private Rect BoundsOf(Control target)
    {
        var origin = target.TranslatePoint(default, Window) ??
                     throw new InvalidOperationException("The observed control must be attached to the test window.");
        return new Rect(origin, target.Bounds.Size);
    }

    public readonly record struct LayoutSample(TimeSpan Time, Rect Bounds, bool IsFocused, bool IsPointerOver);
}

internal sealed class GalleryScenario : IDisposable
{
    public GalleryWindow Window { get; }

    internal GalleryScenario(string route, double width = 1300, double height = 900, IGalleryDesktopServices? services = null)
    {
        Window = new GalleryWindow(services ?? new GalleryDesktopServices());
        Window.Width = width;
        Window.Height = height;
        Window.Show();
        Window.NavigateToPage(route);
        Flush();
    }

    internal IEnumerable<T> Controls<T>() where T : Control =>
        Window.ActivePage!.GetVisualDescendants().OfType<T>();

    internal bool Shows(string value) =>
        Controls<TextBlock>().Any(item => item.IsEffectivelyVisible && item.Text == value);

    internal Point Center(Control control) => control.TranslatePoint(new Rect(control.Bounds.Size).Center, Window)!.Value;

    internal void Click(Control control)
    {
        var center = Center(control);
        Window.MouseMove(center);
        Window.MouseDown(center, MouseButton.Left);
        Window.MouseUp(center, MouseButton.Left);
        Flush();
    }

    internal void Press(PhysicalKey key, RawInputModifiers modifiers = RawInputModifiers.None)
    {
        Window.KeyPressQwerty(key, modifiers);
        Window.KeyReleaseQwerty(key, modifiers);
        Flush();
    }

    internal void Type(string text)
    {
        Window.KeyTextInput(text);
        Flush();
    }

    internal void Flush()
    {
        Dispatcher.UIThread.RunJobs();
        Window.UpdateLayout();
        Dispatcher.UIThread.RunJobs();
    }

    internal async Task Until(Func<bool> ready)
    {
        var timer = Stopwatch.StartNew();
        while (!ready() && timer.Elapsed < TimeSpan.FromSeconds(2))
        {
            await Task.Delay(16, Xunit.TestContext.Current.CancellationToken);
            Flush();
            using var frame = Window.CaptureRenderedFrame();
            Xunit.Assert.NotNull(frame);
        }
        Xunit.Assert.True(ready());
    }

    public void Dispose() => Window.Close();
}
