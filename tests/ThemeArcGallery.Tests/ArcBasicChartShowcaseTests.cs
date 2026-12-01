using ArcDesktopExamples;
using AtomUI.DesignLanguages.Arc;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.VisualTree;
using Xunit;
using Button = AtomUI.Desktop.Controls.Button;
using CheckBox = AtomUI.Desktop.Controls.CheckBox;
using Slider = AtomUI.Desktop.Controls.Slider;

namespace ThemeArcGallery.Tests;

public sealed class ArcBasicChartShowcaseTests
{
    [AvaloniaFact]
    public void SparklinePathAndLastPointUseTheSameWeek()
    {
        using var scene = new GalleryScenario("sparkline");
        var plot = Assert.Single(scene.Controls<ArcPlot>());
        Assert.Equal(7, plot.Layout.Targets.Count);
        var end = plot.Layout.Targets[^1];
        var line = Assert.Single(plot.Layout.Marks, mark => mark.StrokeWidth > 0);
        Assert.Equal(end.Anchor.X, line.Shape.Bounds.Right, 1);
        Probe(scene, plot, end.Anchor);
        Assert.True(scene.Shows("Sun · 28 reviews"));
        scene.Click(Command(scene, "Show prior week"));
        var previousSunday = plot.Layout.Targets[^1];
        Assert.Equal(end.Anchor.X, previousSunday.Anchor.X);
        Assert.True(previousSunday.Anchor.Y > end.Anchor.Y);
        Probe(scene, plot, previousSunday.Anchor);
        Assert.True(scene.Shows("Sun · 14 reviews"));
    }

    [AvaloniaFact]
    public void GaugeSelectsBoundaryAndMatchingArcEndpointWithRealInput()
    {
        using var scene = new GalleryScenario("gauge");
        var plot = Assert.Single(scene.Controls<ArcPlot>());
        var slider = Assert.Single(scene.Controls<Slider>());
        Assert.Equal(65, slider.Value);
        var target = Assert.Single(plot.Layout.Targets, item => item.Key == "75");
        ClickPlot(scene, plot, target.Anchor);
        Assert.Equal(75, slider.Value);
        Assert.Contains(plot.Layout.Labels, label => label.Text == "75%");
        var pointer = Assert.Single(plot.Layout.Marks, mark => mark.Shape is EllipseGeometry);
        Assert.Equal(target.Anchor.X, pointer.Shape.Bounds.Center.X, 2);
        Assert.Equal(target.Anchor.Y, pointer.Shape.Bounds.Center.Y, 2);
        scene.Press(PhysicalKey.Home);
        scene.Press(PhysicalKey.Enter);
        Assert.Equal(0, slider.Value);
        Assert.DoesNotContain(plot.Layout.Marks, mark => mark.Tone == ArcPlotTone.Positive);
        scene.Press(PhysicalKey.End);
        scene.Press(PhysicalKey.Enter);
        Assert.Equal(100, slider.Value);
        Assert.Contains(plot.Layout.Labels, label => label.Text == "100%");
    }

    [AvaloniaFact]
    public void BarHitRegionsFollowEveryVisibleGroupAndChangeWithTheData()
    {
        using var scene = new GalleryScenario("bar-chart");
        var plot = Assert.Single(scene.Controls<ArcPlot>());
        string[] descriptions = ["Design · 18 drafts", "QA · 12 drafts", "Docs · 8 drafts", "Release · 24 drafts"];
        Assert.Equal(descriptions, plot.Layout.Targets.Select(target => target.Description));
        foreach (var target in plot.Layout.Targets)
        {
            Probe(scene, plot, target.Region.Bounds.Center);
            Assert.Same(target, plot.ActiveTarget);
            Assert.True(scene.Shows(target.Description));
        }
        var current = plot.Layout.Targets[0];
        scene.Click(Command(scene, "Show previous group totals"));
        var prior = plot.Layout.Targets[0];
        Assert.Equal(current.Key, prior.Key);
        Assert.True(prior.Region.Bounds.Height > current.Region.Bounds.Height);
        Probe(scene, plot, prior.Region.Bounds.Center);
        Assert.True(scene.Shows("Design · 25 drafts"));
    }

    [AvaloniaFact]
    public void HeatmapReadsActualDatesAcrossMonthsAndDistinguishesMissingDays()
    {
        using var scene = new GalleryScenario("activity-heatmap");
        var plot = Assert.Single(scene.Controls<ArcPlot>());
        Assert.Equal(56, plot.Layout.Targets.Count);
        Assert.Equal("2026-11-02", plot.Layout.Targets[0].Key);
        var december = Assert.Single(plot.Layout.Targets, item => item.Key == "2026-12-01");
        Probe(scene, plot, december.Anchor);
        Assert.True(scene.Shows("2026-12-01 · 8 revisions"));
        Assert.True(plot.Focus());
        scene.Press(PhysicalKey.Home);
        Assert.True(scene.Shows("2026-11-02 · No activity data"));
        scene.Press(PhysicalKey.ArrowRight);
        Assert.True(scene.Shows("2026-11-03 · 12 revisions"));
        scene.Click(Command(scene, "Show October and November"));
        Assert.Equal("2026-10-05", plot.Layout.Targets[0].Key);
        Assert.Contains(plot.Layout.Labels, item => item.Text == "Nov");
    }

    [AvaloniaFact]
    public void LineChartMovesTheCrosshairAndRebuildsBothLegendAndProbesTogether()
    {
        using var scene = new GalleryScenario("line-chart");
        var plot = Assert.Single(scene.Controls<ArcPlot>());
        var friday = Assert.Single(plot.Layout.Targets, item => item.Key == "Fri");
        Probe(scene, plot, friday.Anchor);
        Assert.True(scene.Shows("Fri · Design 16 · Copy 14"));
        Assert.IsType<LineGeometry>(plot.ActiveTarget!.Highlight);

        var copy = Assert.Single(scene.Controls<CheckBox>(), item => AutomationProperties.GetName(item) == "Copy series");
        var hit = Assert.IsAssignableFrom<Visual>(scene.Window.InputHitTest(scene.Center(copy)));
        Assert.Contains(copy, hit.GetSelfAndVisualAncestors());
        scene.Click(copy);
        Assert.False(copy.IsChecked);
        Probe(scene, plot, friday.Anchor);
        Assert.True(scene.Shows("Fri · Design 16"));
        Assert.DoesNotContain(plot.Layout.Marks, mark => mark.Tone == ArcPlotTone.Positive);

        scene.Click(Command(scene, "Show monthly range"));
        Assert.Equal(4, plot.Layout.Targets.Count);
        scene.Window.SetMotionMode(ArcMotionMode.Reduced);
        scene.Flush();
        Probe(scene, plot, plot.Layout.Targets[^1].Anchor);
        Assert.True(scene.Shows("Week 4 · Design 30"));
        scene.Click(Command(scene, "Clear chart data"));
        Assert.Empty(plot.Layout.Targets);
        Assert.Null(plot.ActiveTarget);
        Assert.Contains(plot.Layout.Labels, label => label.Text == "No data for this range");
        scene.Click(Command(scene, "Restore chart data"));
        Assert.Equal(4, plot.Layout.Targets.Count);
    }

    [AvaloniaFact]
    public void DonutHitShapeAndCentreReadoutFollowTheSameSection()
    {
        using var scene = new GalleryScenario("donut-chart");
        var plot = Assert.Single(scene.Controls<ArcPlot>());
        Assert.Contains(plot.Layout.Labels, label => label.Text == "60");
        var design = Assert.Single(plot.Layout.Targets, item => item.Key == "Design");
        Assert.True(design.Region.FillContains(design.Anchor));
        ClickPlot(scene, plot, design.Anchor);
        Assert.Contains(plot.Layout.Labels, label => label.Text == "30");
        Assert.True(scene.Shows("Design · 30 of 60"));
        scene.Click(Command(scene, "Show previous section totals"));
        Assert.Equal("Design", plot.ActiveTarget!.Key);
        Assert.Contains(plot.Layout.Labels, label => label.Text == "24");
        Assert.True(scene.Shows("Design · 24 of 50"));
        var copy = Assert.Single(plot.Layout.Targets, item => item.Key == "Copy");
        ClickPlot(scene, plot, copy.Anchor);
        Assert.Contains(plot.Layout.Labels, label => label.Text == "14");
        Assert.True(scene.Shows("Copy · 14 of 50"));
    }

    private static Button Command(GalleryScenario scene, string text) =>
        Assert.Single(scene.Controls<Button>(), item => Equals(item.Content, text));

    private static void Probe(GalleryScenario scene, ArcPlot plot, Point point)
    {
        scene.Window.MouseMove(plot.TranslatePoint(point, scene.Window)!.Value);
        scene.Flush();
    }

    private static void ClickPlot(GalleryScenario scene, ArcPlot plot, Point point)
    {
        var actual = plot.TranslatePoint(point, scene.Window)!.Value;
        scene.Window.MouseMove(actual);
        scene.Window.MouseDown(actual, MouseButton.Left);
        scene.Window.MouseUp(actual, MouseButton.Left);
        scene.Flush();
    }
}
