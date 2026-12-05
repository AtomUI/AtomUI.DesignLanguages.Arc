using AtomUI.Animations;
using AtomUI.Desktop.Controls.Themes.Arc;
using Avalonia;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Media.Imaging;
using Avalonia.Rendering.Composition;
using Avalonia.VisualTree;
using Xunit;
using Button = AtomUI.Desktop.Controls.Button;
using SplitButton = AtomUI.Desktop.Controls.SplitButton;

namespace ThemeArcGallery.Tests;

public sealed class SplitButtonPressVisualAcceptance(ITestOutputHelper output)
{
    [AvaloniaFact]
    public async Task CaptureSaveDraftWholeGroupPress()
    {
        using var scene = new GalleryScenario("split-button");
        scene.Window.SetRenderScaling(2);
        scene.Flush();
        var split = Assert.Single(scene.Controls<SplitButton>(), item => item.Name == "BasicSplitButton");
        var primary = Assert.Single(split.GetVisualDescendants().OfType<Button>(), item => item.Classes.Contains("semantic-primary"));
        var secondary = Assert.Single(split.GetVisualDescendants().OfType<Button>(), item => item.Classes.Contains("semantic-secondary"));
        var baseline = Environment.GetEnvironmentVariable("ARC_GROUP_PRESS_BASELINE") == "1";
        if (baseline)
        {
            var behavior = typeof(ArcSplitButtonStyles).Assembly.GetType(
                "AtomUI.Desktop.Controls.Themes.Arc.ArcSplitButtonPress", throwOnError: true);
            behavior!.GetMethod("SetIsEnabled")!.Invoke(null, [split, false]);
            InteractionEffect.SetEffect(primary, null);
        }

        for (var count = 0; count < 3; count++)
        {
            scene.Click(primary);
        }
        Assert.True(scene.Shows("Draft saves: 3"));
        var press = scene.Center(primary);
        await scene.Until(() => ChildScale() == 1 && GroupScale() == 1);
        var anchor = scene.Center(secondary);
        var original = split.Bounds.Size;
        Capture("rest");
        scene.Window.MouseMove(press);
        scene.Window.MouseDown(press, MouseButton.Left);
        await scene.Until(() => Math.Abs((baseline ? ChildScale() : GroupScale()) - 0.97) < 0.001);
        Capture("press");
        var outer = ElementComposition.GetElementVisual(split)!;
        output.WriteLine($"Group bounds {original.Width:F2} × {original.Height:F2} DIP, main {ChildScale():F3}, group {GroupScale():F3}, secondary {Scale(secondary):F3}, center {outer.CenterPoint}");
        Assert.Equal(1, Scale(secondary));
        if (baseline)
        {
            Assert.Equal(1, GroupScale());
        }
        else
        {
            Assert.Equal(1, ChildScale());
            Assert.Equal(outer.Scale.X, outer.Scale.Y);
            Assert.InRange(Math.Abs(outer.CenterPoint.X - original.Width / 2), 0, 0.5);
            Assert.Equal(original, split.Bounds.Size);
        }

        scene.Window.MouseUp(press, MouseButton.Left);
        // Aim at the measured resting anchor during the return from the main press.
        scene.Window.MouseMove(anchor);
        scene.Window.MouseDown(anchor, MouseButton.Left);
        scene.Flush();
        Assert.Equal(1, GroupScale());
        Assert.Equal(anchor, scene.Center(secondary));
        scene.Window.MouseUp(anchor, MouseButton.Left);
        await scene.Until(() => split.Flyout!.IsOpen);
        Assert.Equal(anchor, scene.Center(secondary));
        Assert.True(scene.Shows("Draft saves: 4"));
        Capture("menu");

        double ChildScale() => Scale(primary);
        double GroupScale() => Scale(split);
        static double Scale(Avalonia.Controls.Control control) => ElementComposition.GetElementVisual(control)!.Scale.X;

        void Capture(string name)
        {
            using var frame = scene.Window.CaptureRenderedFrame();
            Assert.NotNull(frame);
            var evidenceDirectory = Environment.GetEnvironmentVariable("ARC_GROUP_PRESS_EVIDENCE");
            if (string.IsNullOrWhiteSpace(evidenceDirectory))
            {
                return;
            }

            var namePrefix = baseline ? "before-" : "after-";
            using var stream = File.Create(Path.Combine(evidenceDirectory, namePrefix + name + ".png"));
            frame.Save(stream, PngBitmapEncoderOptions.Default);
        }
    }
}
