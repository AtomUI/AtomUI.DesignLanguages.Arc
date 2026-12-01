using System.Diagnostics;
using System.Runtime.InteropServices;
using AtomUI.Animations;
using AtomUI.DesignLanguages.Arc;
using AtomUI.Desktop.Controls.Themes.Arc;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Input.Raw;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Rendering.Composition;
using Avalonia.VisualTree;
using Xunit;
using Button = AtomUI.Desktop.Controls.Button;
using Flyout = AtomUI.Desktop.Controls.Flyout;
using SplitButton = AtomUI.Desktop.Controls.SplitButton;

namespace ThemeArcGallery.Tests;

public sealed class ArcButtonPressTests
{
    [AvaloniaFact]
    public async Task ButtonPressSizesAndInputInterruptionUseRealSurfaces()
    {
        var cancellation = TestContext.Current.CancellationToken;
        var toolbar = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
        foreach (var width in new[] { 48d, 110d, 240d })
        {
            toolbar.Children.Add(new Button { Content = "Save", Width = width });
        }

        using var host = new ArcTestWindow(toolbar, 1, new AtomUI.Desktop.Controls.Window());
        var buttons = toolbar.Children.Cast<Button>().ToArray();
        var expectedScales = new[] { 0.96, 0.97, 0.985 };
        for (var i = 0; i < buttons.Length; i++)
        {
            var action = buttons[i];
            var count = 0;
            action.Click += (_, _) => count++;
            var point = host.Sample(action).Bounds.Center;
            host.Window.MouseDown(point, MouseButton.Left);
            await WaitForScale(host, action, expectedScales[i], cancellation);
            host.Window.MouseUp(point, MouseButton.Left);
            await WaitForScale(host, action, 1, cancellation);
            Assert.Equal(1, count);
        }

        var keyboard = buttons[1];
        var keyboardClicks = 0;
        keyboard.Click += (_, _) => keyboardClicks++;
        Assert.True(keyboard.Focus());
        host.Window.KeyPressQwerty(PhysicalKey.Space, RawInputModifiers.None);
        await WaitForScale(host, keyboard, 0.97, cancellation);
        host.Window.KeyReleaseQwerty(PhysicalKey.Space, RawInputModifiers.None);
        await WaitForScale(host, keyboard, 1, cancellation);
        Assert.Equal(1, keyboardClicks);

        host.Window.KeyPressQwerty(PhysicalKey.Space, RawInputModifiers.None);
        await WaitForScale(host, keyboard, 0.97, cancellation);
        Assert.True(buttons[0].Focus());
        await WaitForScale(host, keyboard, 1, cancellation);
        host.Window.KeyReleaseQwerty(PhysicalKey.Space, RawInputModifiers.None);
        Assert.Equal(1, keyboardClicks);

        IPointer? pointer = null;
        keyboard.AddHandler(InputElement.PointerPressedEvent, (_, args) => pointer = args.Pointer,
            RoutingStrategies.Tunnel, handledEventsToo: true);
        var origin = host.Sample(keyboard).Bounds.Center;
        host.Window.MouseDown(origin, MouseButton.Left);
        await WaitForScale(host, keyboard, 0.97, cancellation);
        Assert.NotNull(pointer);
        pointer.Capture(null);
        await WaitForScale(host, keyboard, 1, cancellation);
        host.Window.MouseUp(origin, MouseButton.Left);
        Assert.Equal(1, keyboardClicks);
    }

    [AvaloniaFact]
    public async Task SplitButtonArrowKeepsItsAnchorThroughPressAndRelease()
    {
        var cancellation = TestContext.Current.CancellationToken;
        var flyout = new Flyout { Content = new TextBlock { Text = "Actions" } };
        var control = new SplitButton { Content = "Save", Width = 180, Flyout = flyout };
        control.Styles.Add(ArcSplitButtonStyles.CreateAnchorStyle());
        using var host = new ArcTestWindow(new StackPanel { Children = { control } }, 1,
            new AtomUI.Desktop.Controls.Window());
        var secondary = Assert.Single(control.GetVisualDescendants().OfType<Button>(),
            button => button.Classes.Contains("semantic-secondary"));
        Assert.Same(InteractionEffect.None, InteractionEffect.GetEffect(secondary));
        var anchor = host.Sample(secondary).Bounds;
        host.Window.MouseDown(anchor.Center, MouseButton.Left);
        await Task.Delay(TimeSpan.FromMilliseconds(155), cancellation);
        host.FlushLayout();
        Assert.Equal(1d, ReadScale(control));
        Assert.Equal(1d, ReadScale(secondary));
        Assert.Equal(anchor, host.Sample(secondary).Bounds);
        host.Window.MouseUp(anchor.Center, MouseButton.Left);
        host.FlushLayout();
        Assert.True(flyout.IsOpen);
        Assert.Equal(1d, ReadScale(control));
        Assert.Equal(anchor, host.Sample(secondary).Bounds);
        flyout.Hide();
    }

    [AvaloniaFact]
    public async Task SplitButtonPrimaryPressScalesWholePillByFullWidthWithoutMisaligningSegments()
    {
        var cancellation = TestContext.Current.CancellationToken;
        var medium = new SplitButton { Content = "Save draft", Width = 180 };
        var wide = new SplitButton { Content = "Publish document", Width = 240, IsPrimaryButtonType = true };
        var other = new Button { Content = "Other", Width = 80 };
        var column = new StackPanel { Spacing = 12, Margin = new Thickness(16), Children = { medium, wide, other } };
        using var host = new ArcTestWindow(column, 1, new AtomUI.Desktop.Controls.Window());

        var mediumPrimary = Part(medium, "semantic-primary");
        var mediumSecondary = Part(medium, "semantic-secondary");
        var widePrimary = Part(wide, "semantic-primary");
        var wideSecondary = Part(wide, "semantic-secondary");
        Assert.True(widePrimary.Bounds.Width <= 220, $"Expected primary segment <= 220 to verify full-pill width tiering, got {widePrimary.Bounds.Width:F1}.");
        Assert.True(wide.Bounds.Width > 220);

        foreach (var (split, primary, secondary, expectedScale) in new[]
                 {
                     (medium, mediumPrimary, mediumSecondary, 0.97),
                     (wide, widePrimary, wideSecondary, 0.985)
                 })
        {
            var clicks = 0;
            split.Click += (_, _) => clicks++;
            var point = host.Sample(primary).Bounds.Center;
            host.Window.MouseDown(point, MouseButton.Left);
            await WaitForScale(host, split, expectedScale, cancellation);
            var visual = ElementComposition.GetElementVisual(split)!;
            Assert.Equal(visual.Scale.X, visual.Scale.Y, precision: 6);
            Assert.InRange(Math.Abs(visual.CenterPoint.X - split.Bounds.Width / 2), 0, 0.5);
            Assert.Equal(1d, ReadScale(primary));
            Assert.Equal(1d, ReadScale(secondary));
            host.Window.MouseUp(point, MouseButton.Left);
            await WaitForScale(host, split, 1, cancellation);
            Assert.Equal(1, clicks);
        }

        // Verify keyboard Space press/release and focus-loss cancellation on the primary segment.
        var keyboardClicks = 0;
        medium.Click += (_, _) => keyboardClicks++;
        Assert.True(mediumPrimary.Focus());
        host.Window.KeyPressQwerty(PhysicalKey.Space, RawInputModifiers.None);
        await WaitForScale(host, medium, 0.97, cancellation);
        Assert.Equal(1d, ReadScale(mediumPrimary));
        Assert.Equal(1d, ReadScale(mediumSecondary));
        host.Window.KeyReleaseQwerty(PhysicalKey.Space, RawInputModifiers.None);
        await WaitForScale(host, medium, 1, cancellation);
        Assert.Equal(1, keyboardClicks);

        host.Window.KeyPressQwerty(PhysicalKey.Space, RawInputModifiers.None);
        await WaitForScale(host, medium, 0.97, cancellation);
        Assert.True(other.Focus());
        await WaitForScale(host, medium, 1, cancellation);
        host.Window.KeyReleaseQwerty(PhysicalKey.Space, RawInputModifiers.None);
        Assert.Equal(1, keyboardClicks);

        // Verify pointer capture loss cancels the whole-pill press cleanly.
        IPointer? pointer = null;
        mediumPrimary.AddHandler(InputElement.PointerPressedEvent, (_, args) => pointer = args.Pointer,
            RoutingStrategies.Tunnel, handledEventsToo: true);
        var origin = host.Sample(mediumPrimary).Bounds.Center;
        host.Window.MouseDown(origin, MouseButton.Left);
        await WaitForScale(host, medium, 0.97, cancellation);
        Assert.NotNull(pointer);
        pointer.Capture(null);
        await WaitForScale(host, medium, 1, cancellation);
        host.Window.MouseUp(origin, MouseButton.Left);
        Assert.Equal(1, keyboardClicks);

        // Verify reduced motion and interaction-effect opt-outs suppress whole-pill press scaling.
        ArcMotion.SetMode(medium, ArcMotionMode.Reduced);
        host.Window.MouseDown(origin, MouseButton.Left);
        await Task.Delay(TimeSpan.FromMilliseconds(155), cancellation);
        host.FlushLayout();
        Assert.Equal(1d, ReadScale(medium));
        host.Window.MouseUp(origin, MouseButton.Left);
        ArcMotion.SetMode(medium, ArcMotionMode.Standard);

        medium.IsInteractionEffectEnabled = false;
        host.Window.MouseDown(origin, MouseButton.Left);
        await Task.Delay(TimeSpan.FromMilliseconds(155), cancellation);
        host.FlushLayout();
        Assert.Equal(1d, ReadScale(medium));
        host.Window.MouseUp(origin, MouseButton.Left);
        medium.IsInteractionEffectEnabled = true;

        InteractionEffect.SetEffect(medium, InteractionEffect.None);
        host.Window.MouseDown(origin, MouseButton.Left);
        await Task.Delay(TimeSpan.FromMilliseconds(155), cancellation);
        host.FlushLayout();
        Assert.Equal(1d, ReadScale(medium));
        host.Window.MouseUp(origin, MouseButton.Left);
        medium.ClearValue(InteractionEffect.EffectProperty);
    }

    [AvaloniaFact]
    public async Task SplitButtonPressedFrameScalesPrimaryAndSecondaryEdgesTogether()
    {
        var cancellation = TestContext.Current.CancellationToken;
        var solid = new SplitButton { Content = "Publish", Width = 180, IsPrimaryButtonType = true };
        var outlined = new SplitButton { Content = "Save draft", Width = 180, IsPrimaryButtonType = false };
        var stage = new Border
        {
            Background = Brushes.White,
            Padding = new Thickness(24),
            Child = new StackPanel { Spacing = 16, Children = { solid, outlined } }
        };
        using var host = new ArcTestWindow(stage, 2, new AtomUI.Desktop.Controls.Window());

        foreach (var (split, threshold) in new[] { (solid, (byte)160), (outlined, (byte)245) })
        {
            var primary = Part(split, "semantic-primary");
            var secondary = Part(split, "semantic-secondary");
            var primaryRect = host.Sample(primary).Bounds;
            var secondaryRect = host.Sample(secondary).Bounds;
            var splitRect = host.Sample(split).Bounds;

            using var restFrame = host.Window.CaptureRenderedFrame();
            Assert.NotNull(restFrame);
            var restBounds = MeasureVisibleBounds(restFrame, splitRect, 2, threshold);

            host.Window.MouseDown(primaryRect.Center, MouseButton.Left);
            await WaitForScale(host, split, 0.97, cancellation);
            using var pressedFrame = host.Window.CaptureRenderedFrame();
            Assert.NotNull(pressedFrame);

            var pressedBounds = MeasureVisibleBounds(pressedFrame, splitRect, 2, threshold);
            var primaryVertical = MeasureVisibleVerticalSpan(pressedFrame, (int)Math.Round((primaryRect.Right - 8) * 2), splitRect, 2, threshold);
            var secondaryVertical = MeasureVisibleVerticalSpan(pressedFrame, (int)Math.Round((secondaryRect.Left + 8) * 2), splitRect, 2, threshold);

            Assert.True(pressedBounds.Width < restBounds.Width - 6,
                $"Expected whole pressed pill width ({pressedBounds.Width}px) to shrink below rest width ({restBounds.Width}px).");
            Assert.True(pressedBounds.Left > restBounds.Left && pressedBounds.Right < restBounds.Right,
                $"Expected both outer pill edges to inset on press: rest=[{restBounds.Left},{restBounds.Right}], pressed=[{pressedBounds.Left},{pressedBounds.Right}].");
            Assert.Equal(primaryVertical.Top, secondaryVertical.Top);
            Assert.Equal(primaryVertical.Bottom, secondaryVertical.Bottom);

            if (split.IsPrimaryButtonType)
            {
                var seamX = (int)Math.Round(primaryRect.Right * 2);
                var midY = (int)Math.Round(splitRect.Center.Y * 2);
                var maxSeam = MeasureMaxRedChannel(pressedFrame, seamX - 4, seamX + 4, midY);
                Assert.True(maxSeam <= 56,
                    $"Expected solid separator to stay muted without brightening on press, got max channel {maxSeam}.");
            }

            host.Window.MouseUp(primaryRect.Center, MouseButton.Left);
            await WaitForScale(host, split, 1, cancellation);
        }
    }

    private static byte MeasureMaxRedChannel(WriteableBitmap frame, int x0, int x1, int y)
    {
        using var locked = frame.Lock();
        var stride = locked.RowBytes;
        var buffer = new byte[stride * locked.Size.Height];
        Marshal.Copy(locked.Address, buffer, 0, buffer.Length);
        byte max = 0;
        var rowOffset = y * stride;
        for (var x = Math.Max(0, x0); x <= Math.Min(locked.Size.Width - 1, x1); x++)
        {
            var r = buffer[rowOffset + x * 4 + 2];
            if (r > max) max = r;
        }
        return max;
    }

    private static (int Left, int Top, int Right, int Bottom, int Width) MeasureVisibleBounds(
        WriteableBitmap frame, Rect regionDip, double scaling, byte maxChannel)
    {
        using var locked = frame.Lock();
        var stride = locked.RowBytes;
        var buffer = new byte[stride * locked.Size.Height];
        Marshal.Copy(locked.Address, buffer, 0, buffer.Length);

        var x0 = Math.Max(0, (int)Math.Floor((regionDip.Left - 8) * scaling));
        var y0 = Math.Max(0, (int)Math.Floor((regionDip.Top - 8) * scaling));
        var x1 = Math.Min(locked.Size.Width - 1, (int)Math.Ceiling((regionDip.Right + 8) * scaling));
        var y1 = Math.Min(locked.Size.Height - 1, (int)Math.Ceiling((regionDip.Bottom + 8) * scaling));

        int minX = int.MaxValue, minY = int.MaxValue, maxX = -1, maxY = -1;
        for (var y = y0; y <= y1; y++)
        {
            var rowOffset = y * stride;
            for (var x = x0; x <= x1; x++)
            {
                var i = rowOffset + x * 4;
                if (buffer[i] < maxChannel || buffer[i + 1] < maxChannel || buffer[i + 2] < maxChannel)
                {
                    if (x < minX) minX = x;
                    if (x > maxX) maxX = x;
                    if (y < minY) minY = y;
                    if (y > maxY) maxY = y;
                }
            }
        }

        Assert.True(maxX >= minX && maxY >= minY, "Expected to find rendered SplitButton pixels.");
        return (minX, minY, maxX, maxY, maxX - minX + 1);
    }

    private static (int Top, int Bottom) MeasureVisibleVerticalSpan(
        WriteableBitmap frame, int sampleX, Rect regionDip, double scaling, byte maxChannel)
    {
        using var locked = frame.Lock();
        var stride = locked.RowBytes;
        var buffer = new byte[stride * locked.Size.Height];
        Marshal.Copy(locked.Address, buffer, 0, buffer.Length);

        var y0 = Math.Max(0, (int)Math.Floor((regionDip.Top - 8) * scaling));
        var y1 = Math.Min(locked.Size.Height - 1, (int)Math.Ceiling((regionDip.Bottom + 8) * scaling));

        int minY = int.MaxValue, maxY = -1;
        for (var y = y0; y <= y1; y++)
        {
            var i = y * stride + sampleX * 4;
            if (buffer[i] < maxChannel || buffer[i + 1] < maxChannel || buffer[i + 2] < maxChannel)
            {
                if (y < minY) minY = y;
                if (y > maxY) maxY = y;
            }
        }

        Assert.True(maxY >= minY, $"Expected to find rendered SplitButton pixels at x={sampleX}.");
        return (minY, maxY);
    }

    private static Button Part(SplitButton split, string marker) =>
        Assert.Single(split.GetVisualDescendants().OfType<Button>(), button => button.Classes.Contains(marker));

    private static async Task WaitForScale(ArcTestWindow host, Control target, double expected, CancellationToken cancellation)
    {
        var elapsed = Stopwatch.StartNew();
        double observed;
        do
        {
            await Task.Delay(TimeSpan.FromMilliseconds(16), cancellation);
            host.FlushLayout();
            using var frame = host.Window.CaptureRenderedFrame();
            Assert.NotNull(frame);
            observed = ReadScale(target);
            if (expected == 1 ? observed == 1 : Math.Abs(observed - expected) <= 0.001)
            {
                return;
            }
        } while (elapsed.Elapsed < TimeSpan.FromSeconds(1));

        Assert.Fail($"Expected scale {expected:F3}, got {observed:F3}.");
    }

    private static double ReadScale(Control control) => ElementComposition.GetElementVisual(control)!.Scale.X;
}
