using ArcDesktopExamples;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Input.Raw;
using Avalonia.Media;
using Avalonia.VisualTree;
using Xunit;
using Button = AtomUI.Desktop.Controls.Button;
using Slider = AtomUI.Desktop.Controls.Slider;
using SliderThumb = AtomUI.Desktop.Controls.SliderThumb;

namespace ThemeArcGallery.Tests;

public sealed class ArcAdvancedChartShowcaseTests
{
    [AvaloniaFact]
    public void StreamgraphUsesTheSameValuesForTheSectionAndIsolatedLayer()
    {
        using var scene = new GalleryScenario("streamgraph");
        var plot = Assert.Single(scene.Controls<ArcPlot>());
        Assert.Equal(3, plot.Layout.Marks.Count);
        var thursday = Assert.Single(plot.Layout.Targets, item => item.Key == "Thu");
        Probe(scene, plot, thursday.Anchor);
        Assert.True(scene.Shows("Thu · Backlog 8 · Review 12 · Published 7"));
        var height = thursday.Region.Bounds.Height;
        var baseline = (32d - 27) / 2 + 8;
        Assert.True(plot.Layout.Marks[1].Shape.FillContains(new Point(thursday.Anchor.X,
            thursday.Region.Bounds.Bottom - (baseline + 6) * height / 32)));

        scene.Click(Command(scene, "Isolate Review"));
        var isolated = Assert.Single(plot.Layout.Marks);
        thursday = Assert.Single(plot.Layout.Targets, item => item.Key == "Thu");
        Probe(scene, plot, thursday.Anchor);
        Assert.True(isolated.Shape.FillContains(thursday.Anchor));
        Assert.True(scene.Shows("Thu · Review 12"));
        scene.Click(Command(scene, "Show last four days"));
        Assert.Equal(["Thu", "Fri", "Sat", "Sun"], plot.Layout.Targets.Select(item => item.Key));
        scene.Click(Command(scene, "Show all streams"));
        Assert.Equal(3, plot.Layout.Marks.Count);
    }

    [AvaloniaFact]
    public void BrushDragsBothActualHandlesAndKeepsTheOverviewAndMainDomainInSync()
    {
        using var scene = new GalleryScenario("brush-chart");
        var main = Assert.Single(scene.Controls<ArcPlot>(), item => AutomationProperties.GetName(item) == "Selected days");
        var overview = Assert.Single(scene.Controls<ArcPlot>(), item => AutomationProperties.GetName(item) == "Full range overview");
        var range = Assert.Single(scene.Controls<Slider>());
        Assert.Equal([2d, 6d], range.RangeValues);
        Assert.Equal(5, main.Layout.Targets.Count);
        var thumbs = range.GetVisualDescendants().OfType<SliderThumb>().Where(thumb => thumb.IsEffectivelyVisible)
            .OrderBy(thumb => scene.Center(thumb).X).ToArray();
        Assert.Equal(2, thumbs.Length);
        Drag(scene, thumbs[0], -48);
        Drag(scene, thumbs[1], 52);
        var lower = (int)range.RangeValues![0];
        var upper = (int)range.RangeValues[1];
        Assert.True(lower < 2 && upper > 6);
        Assert.Equal($"D{lower + 1:00}", main.Layout.Targets[0].Key);
        Assert.Equal($"D{upper + 1:00}", main.Layout.Targets[^1].Key);
        var shaded = Assert.Single(overview.Layout.Marks, mark => mark.Opacity < 1);
        Assert.Equal((overview.Bounds.Width - 24) * (upper - lower + 1) / 10, shaded.Shape.Bounds.Width, 1);
        Assert.True(scene.Shows($"Visible days · {lower + 1}–{upper + 1} of 10"));
        var last = main.Layout.Targets[^1];
        Probe(scene, main, last.Anchor);
        Assert.True(scene.Shows(last.Description));
        scene.Click(Command(scene, "Show all ten days"));
        Assert.Equal(10, main.Layout.Targets.Count);
    }

    [AvaloniaFact]
    public void RidgelineQuantilesLocateTheSameRecordSetAsTheCurve()
    {
        using var scene = new GalleryScenario("ridgeline");
        var plot = Assert.Single(scene.Controls<ArcPlot>());
        var design = Assert.Single(plot.Layout.Targets, row => row.Key == "Design");
        Probe(scene, plot, design.Anchor);
        Assert.True(scene.Shows("Design · median 15 min · p90 21.8 min"));
        var curve = design.Highlight;
        scene.Click(Command(scene, "Show updated timings"));
        var newer = Assert.Single(plot.Layout.Targets, row => row.Key == "Design");
        Assert.True(newer.Anchor.X < design.Anchor.X);
        Assert.NotSame(curve, newer.Highlight);
        Assert.True(plot.Focus());
        scene.Press(PhysicalKey.Home);
        scene.Press(PhysicalKey.ArrowRight);
        Assert.True(scene.Shows("Design · median 10 min · p90 16.2 min"));
    }

    [AvaloniaFact]
    public void TreemapDrillsIntoTheHitCellAndRescalesToTheNewMetric()
    {
        using var scene = new GalleryScenario("treemap");
        var plot = Assert.Single(scene.Controls<ArcPlot>());
        var area = (plot.Bounds.Width - 8) * (plot.Bounds.Height - 8);
        var editorial = Assert.Single(plot.Layout.Targets, item => item.Key == "Editorial");
        Assert.Equal(40d / 85, Area(editorial) / area, 4);
        Click(scene, plot, editorial.Anchor);
        Assert.True(scene.Shows("Workspace / Editorial"));
        Assert.Equal(["Briefs", "Stories"], plot.Layout.Targets.Select(item => item.Key));
        var briefs = plot.Layout.Targets[0];
        Assert.Equal(.7, Area(briefs) / area, 4);
        scene.Click(Command(scene, "Use revision minutes"));
        briefs = plot.Layout.Targets[0];
        Assert.Equal(48d / 92, Area(briefs) / area, 4);
        Probe(scene, plot, briefs.Anchor);
        Assert.True(scene.Shows("Briefs · 48 min"));
        scene.Click(Command(scene, "Back to parent"));
        Assert.True(scene.Shows("Workspace"));
        Assert.Contains(plot.Layout.Targets, item => item.Description == "Design · 128 min");

        static double Area(ArcPlotTarget item) => item.Region.Bounds.Width * item.Region.Bounds.Height;
    }

    [AvaloniaFact]
    public void WaffleAllocatesExactlyOneHundredCellsWithStableRemainderTies()
    {
        using var scene = new GalleryScenario("waffle-chart");
        var plot = Assert.Single(scene.Controls<ArcPlot>());
        Assert.Equal([34, 34, 32], Counts());
        var pending = Assert.Single(plot.Layout.Targets, item => item.Key == "Pending");
        Probe(scene, plot, pending.Anchor);
        Assert.True(scene.Shows("Pending · 28 of 86 · 32 cells"));
        scene.Click(Command(scene, "Show second distribution"));
        var next = Counts();
        Assert.Equal([54, 28, 18], next);
        Assert.Equal(100, next.Sum());
        Assert.True(scene.Shows("Pending · 5 of 28 · 18 cells"));

        int[] Counts() => plot.Layout.Marks.Select(item => Assert.IsType<GeometryGroup>(item.Shape).Children.Count).ToArray();
    }

    [AvaloniaFact]
    public void SlopeEndsStayWithTheirGroupWhenEitherRankingChanges()
    {
        using var scene = new GalleryScenario("slope-chart");
        var plot = Assert.Single(scene.Controls<ArcPlot>());
        Assert.Equal(["Release", "Design", "Articles"], Ordered(false));
        Assert.Equal(["Design", "Articles", "Release"], Ordered(true));
        var initial = Assert.Single(plot.Layout.Targets, item => item.Key == "Design");
        Probe(scene, plot, initial.Anchor);
        Assert.True(scene.Shows("Design · 25 → 35"));
        scene.Click(Command(scene, "Show follow-up comparison"));
        Assert.Equal(["Design", "Articles", "Release"], Ordered(false));
        Assert.Equal(["Articles", "Release", "Design"], Ordered(true));
        var updated = Assert.Single(plot.Layout.Targets, item => item.Key == "Design");
        Assert.Equal(updated.Anchor, Assert.IsType<LineGeometry>(updated.Highlight).EndPoint);
        Probe(scene, plot, updated.Anchor);
        Assert.True(scene.Shows("Design · 30 → 15"));

        string[] Ordered(bool ending) => plot.Layout.Targets.OrderBy(item =>
        {
            var line = Assert.IsType<LineGeometry>(item.Highlight);
            return (ending ? line.EndPoint : line.StartPoint).Y;
        }).Select(item => item.Key).ToArray();
    }

    private static Button Command(GalleryScenario scene, string text) =>
        Assert.Single(scene.Controls<Button>(), item => Equals(item.Content, text));

    private static void Probe(GalleryScenario scene, ArcPlot plot, Point point)
    {
        scene.Window.MouseMove(plot.TranslatePoint(point, scene.Window)!.Value);
        scene.Flush();
    }

    private static void Click(GalleryScenario scene, ArcPlot plot, Point point)
    {
        var actual = plot.TranslatePoint(point, scene.Window)!.Value;
        scene.Window.MouseMove(actual);
        scene.Window.MouseDown(actual, MouseButton.Left);
        scene.Window.MouseUp(actual, MouseButton.Left);
        scene.Flush();
    }

    private static void Drag(GalleryScenario scene, SliderThumb thumb, double delta)
    {
        var point = scene.Center(thumb);
        var target = point + new Vector(delta, 0);
        scene.Window.MouseDown(point, MouseButton.Left);
        scene.Window.MouseMove(target, RawInputModifiers.LeftMouseButton);
        scene.Window.MouseUp(target, MouseButton.Left);
        scene.Flush();
    }
}
