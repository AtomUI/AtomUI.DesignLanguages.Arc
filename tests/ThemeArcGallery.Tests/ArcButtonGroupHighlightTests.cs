using System.Diagnostics;
using AtomUI.DesignLanguages.Arc;
using AtomUI.Desktop.Controls.Themes.Arc;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Layout;
using Avalonia.Media;
using Xunit;
using Button = AtomUI.Desktop.Controls.Button;

namespace ThemeArcGallery.Tests;

public sealed class ArcButtonGroupHighlightTests(ITestOutputHelper output)
{
    [AvaloniaFact]
    public async Task ReplaysTheFixedPointerRouteThroughOneDecorativeHighlight()
    {
        var cancellation = TestContext.Current.CancellationToken;
        var toolbar = new StackPanel { Orientation = Orientation.Horizontal };
        var buttons = new[] { "A", "B", "C" }.Select(label => new Button { Content = label, Width = 80 }).ToArray();
        foreach (var button in buttons)
        {
            toolbar.Children.Add(button);
        }

        var overlay = new Canvas();
        var visual = new Border { Background = Brushes.Violet, CornerRadius = new CornerRadius(18) };
        using var highlight = new ArcButtonGroupHighlight(overlay, visual);
        foreach (var button in buttons)
        {
            button.PointerEntered += (_, _) => highlight.SetTarget(button);
        }
        var group = new Grid { Children = { toolbar, overlay } };
        using var host = new ArcTestWindow(group, 1, new AtomUI.Desktop.Controls.Window());
        var timestamp = Stopwatch.StartNew();
        var samples = new List<(TimeSpan Time, double X)>();
        Assert.False(visual.IsVisible);
        Assert.False(overlay.IsHitTestVisible);
        Assert.False(visual.Focusable);

        Move(0);
        Assert.Equal(0d, highlight.PresentedBounds.X);
        Assert.Equal(80d, highlight.PresentedBounds.Width);
        Move(1);
        await RenderFor(120);
        var towardB = highlight.PresentedBounds.X;
        Assert.InRange(towardB, 1, 79);
        Move(2);
        await RenderFor(120);
        var beforeTurn = highlight.PresentedBounds.X;
        Assert.InRange(beforeTurn, 81, 159);
        var beforeTurnTime = timestamp.Elapsed;
        var previousFrame = samples.Last(sample => sample.X < beforeTurn - 0.01);

        Move(1);
        var handedOff = highlight.PresentedBounds.X;
        var handoffTime = timestamp.Elapsed;
        Assert.InRange(handedOff, beforeTurn - 1, beforeTurn + 25);
        await RenderFor(100);
        var firstMovingFrame = samples.First(sample => sample.Time > handoffTime && Math.Abs(sample.X - handedOff) > 0.01);
        Assert.True(firstMovingFrame.X > handedOff,
            "The reversing highlight must carry its incoming direction into the next visible frame.");
        var afterTurn = highlight.PresentedBounds.X;
        var afterTurnTime = timestamp.Elapsed;
        Assert.InRange(afterTurn, 81, handedOff);
        await RenderFor(440);
        Assert.Equal(80d, highlight.PresentedBounds.X);
        output.WriteLine($"Before C→B: {beforeTurn:F2}; handoff: {handedOff:F2}; " +
            $"next: {afterTurn:F2} DIP, {(afterTurn - handedOff) / (afterTurnTime - beforeTurnTime).TotalSeconds:F1} DIP/s.");
        output.WriteLine($"Adjacent sampled speeds before/after handoff: " +
            $"{(beforeTurn - previousFrame.X) / (beforeTurnTime - previousFrame.Time).TotalSeconds:F1} / " +
            $"{(firstMovingFrame.X - handedOff) / (firstMovingFrame.Time - handoffTime).TotalSeconds:F1} DIP/s.");

        ArcMotion.SetMode(overlay, ArcMotionMode.Reduced);
        Move(2);
        Assert.Equal(160d, highlight.PresentedBounds.X);
        ArcMotion.SetMode(overlay, ArcMotionMode.Off);
        Move(0);
        Assert.Equal(0d, highlight.PresentedBounds.X);
        highlight.SetTarget(null);
        Assert.False(visual.IsVisible);
        highlight.Dispose();
        Assert.Empty(overlay.Children);

        void Move(int index)
        {
            host.MoveTo(buttons[index]);
            Assert.Same(buttons[index], Assert.Single(buttons, button => button.IsPointerOver));
            Assert.Same(buttons[index], highlight.ActiveItem);
            Assert.Same(visual, Assert.Single(overlay.Children));
            output.WriteLine($"{timestamp.Elapsed.TotalMilliseconds:F1} ms: {buttons[index].Content}, X={highlight.PresentedBounds.X:F2} DIP");
        }

        async Task RenderFor(int milliseconds)
        {
            var period = Stopwatch.StartNew();
            do
            {
                await Task.Delay(TimeSpan.FromMilliseconds(16), cancellation);
                host.FlushLayout();
                using var frame = host.Window.CaptureRenderedFrame();
                Assert.NotNull(frame);
                samples.Add((timestamp.Elapsed, highlight.PresentedBounds.X));
            } while (period.ElapsedMilliseconds < milliseconds);
        }
    }
}
