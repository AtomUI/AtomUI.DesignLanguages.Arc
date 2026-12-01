using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.VisualTree;
using Xunit;
using ScrollViewer = AtomUI.Desktop.Controls.ScrollViewer;
using Slider = AtomUI.Desktop.Controls.Slider;
using SliderThumb = AtomUI.Desktop.Controls.SliderThumb;

namespace ThemeArcGallery.Tests;

public sealed class ArcSliderShowcaseTests
{
    [AvaloniaFact]
    public void SliderStepsAndTheRangeKeepsItsTwoEndsOrdered()
    {
        using var scene = new GalleryScenario("slider");
        var controls = scene.Controls<Slider>().ToArray();
        Assert.Equal(2, controls.Length);
        var one = controls[0];
        Assert.True(Assert.Single(Thumbs(one)).Focus(NavigationMethod.Tab));
        scene.Press(PhysicalKey.ArrowRight);
        Assert.Equal(50, one.Value);
        Assert.True(scene.Shows("Opacity · 50%"));
        var range = controls[1];
        var thumbs = Thumbs(range);
        Assert.All(thumbs, thumb => Assert.True(thumb.BorderThickness.Left >= 1,
            "Each unfocused endpoint needs a visible outline against the workspace surface."));
        Drag(scene, thumbs[0], 400);
        Assert.Equal(2, range.RangeValues!.Count);
        Assert.True(range.RangeValues[0] <= range.RangeValues[1]);
        Assert.All(range.RangeValues, value => Assert.Equal(0, value % 5));
    }

    [AvaloniaFact]
    public async Task ElasticSliderStretchesBeyondTheEdgeAndReleasesAtTheClampedValue()
    {
        using var scene = new GalleryScenario("elastic-slider");
        var slider = Assert.Single(scene.Controls<Slider>());
        var stretch = Assert.IsType<ScaleTransform>(slider.RenderTransform);
        var thumb = Assert.Single(Thumbs(slider));
        var center = scene.Center(thumb);
        var outside = center + new Vector(365, 0);
        scene.Window.MouseDown(center, MouseButton.Left);
        scene.Window.MouseMove(outside, RawInputModifiers.LeftMouseButton);
        await scene.Until(() => stretch.ScaleX > 1.04 && slider.Value == slider.Maximum);
        scene.Window.MouseUp(outside, MouseButton.Left);
        await scene.Until(() => Math.Abs(stretch.ScaleX - 1) < .01);
        Assert.Equal(100, slider.Value);
        Assert.True(scene.Shows("Volume · 100%"));
    }

    [AvaloniaFact]
    public void HistogramMarksOnlyTheBinsInsideBothActualHandles()
    {
        using var scene = new GalleryScenario("range-histogram-slider");
        var slider = Assert.Single(scene.Controls<Slider>());
        var bars = scene.Controls<Border>().Where(control => control.Name?.StartsWith("ReviewBucket") == true).ToArray();
        Assert.Equal(20, bars.Length);
        CheckBins();
        var original = slider.RangeValues!.ToArray();
        Drag(scene, Thumbs(slider)[0], -37);
        Drag(scene, Thumbs(slider)[1], 37);
        Assert.True(slider.RangeValues![0] < original[0]);
        Assert.True(slider.RangeValues[1] > original[1]);
        Assert.All(slider.RangeValues, endpoint => Assert.Equal(0, endpoint % 5));
        CheckBins();

        void CheckBins()
        {
            var range = slider.RangeValues!;
            for (var index = 0; index < bars.Length; index++)
            {
                var center = (index + .5) * 5;
                Assert.Equal(center >= range[0] && center <= range[1], bars[index].Classes.Contains("in-range"));
            }
        }
    }

    [AvaloniaFact]
    public async Task RulerSnapsTheActualOffsetAfterAReversalAndFollowsKeyboard()
    {
        using var scene = new GalleryScenario("ruler-slider");
        var scroll = Assert.Single(scene.Controls<ScrollViewer>(), item => item.Name == "RulerScroll");
        await scene.Until(() => scroll.Offset.X == 144);
        var center = scene.Center(scroll);
        scene.Window.MouseDown(center, MouseButton.Left);
        scene.Window.MouseMove(center - new Vector(36, 0), RawInputModifiers.LeftMouseButton);
        scene.Window.MouseMove(center + new Vector(22, 0), RawInputModifiers.LeftMouseButton);
        scene.Window.MouseUp(center + new Vector(22, 0), MouseButton.Left);
        scene.Flush();
        await scene.Until(() => scroll.Offset.X == 120 && scene.Shows("Font size · 10"));
        Assert.True(scroll.IsFocused);
        scene.Press(PhysicalKey.ArrowRight);
        Assert.Equal(132, scroll.Offset.X);
        Assert.True(scene.Shows("Font size · 11"));
    }

    private static SliderThumb[] Thumbs(Slider slider) =>
        slider.GetVisualDescendants().OfType<SliderThumb>()
            .Where(thumb => thumb.IsEffectivelyVisible).OrderBy(thumb => thumb.TranslatePoint(default, slider)!.Value.X).ToArray();

    private static void Drag(GalleryScenario scene, Control thumb, double change)
    {
        var start = scene.Center(thumb);
        var finish = start + new Vector(change, 0);
        scene.Window.MouseDown(start, MouseButton.Left);
        scene.Window.MouseMove(finish, RawInputModifiers.LeftMouseButton);
        scene.Window.MouseUp(finish, MouseButton.Left);
        scene.Flush();
    }
}
