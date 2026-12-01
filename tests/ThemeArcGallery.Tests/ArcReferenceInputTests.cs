using AtomUI.DesignLanguages.Arc;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Layout;
using Xunit;
using Button = AtomUI.Desktop.Controls.Button;

namespace ThemeArcGallery.Tests;

public sealed class ArcReferenceInputTests(ITestOutputHelper output)
{
    [AvaloniaTheory]
    [InlineData(1, false)]
    [InlineData(2, true)]
    public async Task ReplayDraftSaveWithKeyboardAndObserveLayout(double scale, bool fixedWidth)
    {
        var input = new TextBox { Text = "Draft title" };
        var save = new Button { Content = "Save the current draft", FontFamily = ArcTypography.Body };
        var cancel = new Button { Content = "Cancel", FontFamily = ArcTypography.Body };
        if (fixedWidth)
        {
            save.Width = 180;
        }

        var submissions = 0;
        save.Click += (_, _) =>
        {
            submissions++;
            save.Content = "Saved";
        };
        var actions = new StackPanel { Orientation = Orientation.Horizontal, Children = { save, cancel } };
        var content = new StackPanel { Children = { input, actions } };
        using var host = new ArcTestWindow(content, scale);
        Assert.Equal(scale, host.Window.RenderScaling);
        Assert.True(input.Focus());
        host.PressKey(PhysicalKey.Tab);
        var before = host.Sample(save);
        var beforeCancel = host.Sample(cancel);
        Assert.True(before.IsFocused);
        host.PressKey(PhysicalKey.Enter);
        Assert.Equal(1, submissions);
        Assert.Equal("Saved", save.Content);
        Assert.True(host.Sample(save).IsFocused);
        await Task.Delay(ArcMotionPresets.MorphVisualDuration, TestContext.Current.CancellationToken);
        host.FlushLayout();
        using var rendered = host.Window.CaptureRenderedFrame();
        Assert.NotNull(rendered);
        var after = host.Sample(save);
        var afterCancel = host.Sample(cancel);

        Assert.Equal(1, submissions);
        Assert.Equal("Saved", save.Content);
        Assert.True(after.IsFocused);
        Assert.True(after.Time >= before.Time);
        Assert.Equal(fixedWidth, before.Bounds.Width == after.Bounds.Width);
        if (!fixedWidth)
        {
            Assert.True(after.Bounds.Width < before.Bounds.Width);
            Assert.True(afterCancel.Bounds.Left < beforeCancel.Bounds.Left);
        }

        output.WriteLine($"{scale}×, {(fixedWidth ? "fixed" : "natural")}: save width {before.Bounds.Width:F2} → {after.Bounds.Width:F2} DIP, cancel X {beforeCancel.Bounds.X:F2} → {afterCancel.Bounds.X:F2} DIP, enter interval {(after.Time - before.Time).TotalMilliseconds:F2} ms");
    }

    [AvaloniaFact]
    public void ReplayPointerReversalAndDetectAShiftInTheGroup()
    {
        var buttons = new[] { "A", "B", "C" }.Select(label => new Button { Content = label, Width = 80 }).ToArray();
        var group = new StackPanel { Orientation = Orientation.Horizontal };
        foreach (var button in buttons)
        {
            group.Children.Add(button);
        }

        using var host = new ArcTestWindow(group, 1);
        var reported = new List<ArcTestWindow.LayoutSample>();
        foreach (var step in new[] { 0, 1, 2, 1 })
        {
            host.MoveTo(buttons[step]);
            var hit = Assert.Single(buttons, button => button.IsPointerOver);
            Assert.Same(buttons[step], hit);
            reported.Add(host.Sample(hit));
        }

        for (var index = 1; index < reported.Count; index++)
        {
            Assert.True(reported[index].Time >= reported[index - 1].Time);
        }

        Assert.Equal(reported[1].Bounds, reported[3].Bounds);
        buttons[0].Width += 12;
        host.FlushLayout();
        var shifted = host.Sample(buttons[1]);
        Assert.Equal(12, shifted.Bounds.X - reported[1].Bounds.X);
        Assert.NotEqual(reported[1].Bounds, shifted.Bounds);
        output.WriteLine($"A→B→C→B X positions: {string.Join(", ", reported.Select(sample => sample.Bounds.X))} DIP; B shifts by 12 DIP after widening A");
    }
}
