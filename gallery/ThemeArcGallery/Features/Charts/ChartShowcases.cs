using System.Globalization;
using ArcDesktopExamples;
using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Resources;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Media;
using Button = AtomUI.Desktop.Controls.Button;
using TextBlock = Avalonia.Controls.TextBlock;

namespace ThemeArcGallery.Features.Charts;

internal static partial class ChartShowcases
{
    private static readonly (ArcPlotTone Tone, SharedTokenKind Token)[] s_series =
    [
        (ArcPlotTone.Primary, SharedTokenKind.ColorInfo),
        (ArcPlotTone.Alternate, SharedTokenKind.ColorLink),
        (ArcPlotTone.Positive, SharedTokenKind.ColorSuccess),
        (ArcPlotTone.Warning, SharedTokenKind.ColorWarning)
    ];

    internal static ArcPlot Plot(string name, double width = 470, double height = 215, bool keepProbe = false)
    {
        var plot = new ArcPlot
        {
            PreferredWidth = width, Height = height, FontFamily = ArcTypography.Body,
            KeepProbe = keepProbe
        };
        AutomationProperties.SetName(plot, name);
        plot.Bind(ArcPlot.ForegroundProperty, new DynamicResourceExtension(SharedTokenKind.ColorText));
        plot.Bind(ArcPlot.BackgroundProperty, new DynamicResourceExtension(SharedTokenKind.ColorBgContainer));
        plot.Bind(ArcPlot.BorderBrushProperty, new DynamicResourceExtension(SharedTokenKind.ColorBorderSecondary));
        plot.Bind(ArcPlot.PrimaryBrushProperty, new DynamicResourceExtension(s_series[0].Token));
        plot.Bind(ArcPlot.AlternateBrushProperty, new DynamicResourceExtension(s_series[1].Token));
        plot.Bind(ArcPlot.PositiveBrushProperty, new DynamicResourceExtension(s_series[2].Token));
        plot.Bind(ArcPlot.WarningBrushProperty, new DynamicResourceExtension(s_series[3].Token));
        plot.Bind(ArcPlot.MutedBrushProperty, new DynamicResourceExtension(SharedTokenKind.ColorFillSecondary));
        return plot;
    }

    private static Control Frame(ArcPlot plot)
    {
        var frame = new Border
        {
            Child = plot, Padding = new Thickness(12), ClipToBounds = true,
            CornerRadius = new CornerRadius(14), BorderThickness = new Thickness(1)
        };
        frame.Bind(Border.BorderBrushProperty, new DynamicResourceExtension(SharedTokenKind.ColorBorderSecondary));
        return frame;
    }

    private static TextBlock Readout(ArcPlot plot, string? resting = null)
    {
        var output = new TextBlock { Text = resting, MinHeight = 18 };
        AutomationProperties.SetLiveSetting(output, AutomationLiveSetting.Polite);
        plot.ProbeChanged += (_, _) => output.Text = plot.ActiveTarget?.Description ?? resting;
        return output;
    }

    private static Button Command(string caption) => new() { Content = caption, HorizontalAlignment = HorizontalAlignment.Left };

    private static WrapPanel Row(params Control[] children)
    {
        var row = new WrapPanel { ItemSpacing = 9 };
        row.Children.AddRange(children);
        return row;
    }

    private static StackPanel Column(params Control[] children)
    {
        var column = new StackPanel { Spacing = 10, HorizontalAlignment = HorizontalAlignment.Left };
        column.Children.AddRange(children);
        return column;
    }

    private static WrapPanel Legend(params (string Label, int Series)[] entries)
    {
        var row = new WrapPanel { ItemSpacing = 16, Background = Brushes.Transparent };
        foreach (var (label, series) in entries)
        {
            var dot = new Border
            {
                Width = 9, Height = 9, CornerRadius = new CornerRadius(10), VerticalAlignment = VerticalAlignment.Center
            };
            dot.Bind(Border.BackgroundProperty, new DynamicResourceExtension(s_series[series % s_series.Length].Token));
            row.Children.Add(Row(dot, new TextBlock { Text = label, VerticalAlignment = VerticalAlignment.Center }));
        }
        return row;
    }

    private static Rect AxesBox(Size size) => new(37, 12, Math.Max(1, size.Width - 47), Math.Max(1, size.Height - 43));

    private static RectGraph Axes(Rect area, double top)
    {
        var graph = new RectGraph(area, top);
        for (var index = 0; index <= 4; index++)
        {
            var value = top * index / 4;
            var y = graph.Y(value);
            graph.Marks.Add(new ArcPlotMark(new LineGeometry(new Point(area.Left, y), new Point(area.Right, y)), ArcPlotTone.Axis, 1));
            graph.Labels.Add(new ArcPlotLabel(value.ToString("0.#", CultureInfo.InvariantCulture), new Point(3, y - 8)));
        }
        return graph;
    }

    private static ArcPlotLayout Empty(Size size) => new([], [
        new ArcPlotLabel("No data for this range", new Point(size.Width / 2, size.Height / 2 - 9), Centered: true)
    ], []);

    internal static StreamGeometry Connect(IEnumerable<Point> points, bool close = false)
    {
        var shape = new StreamGeometry();
        using var context = shape.Open();
        using var iterator = points.GetEnumerator();
        if (iterator.MoveNext())
        {
            context.BeginFigure(iterator.Current, isFilled: close);
            while (iterator.MoveNext())
            {
                context.LineTo(iterator.Current);
            }
            context.EndFigure(close);
        }
        return shape;
    }

    private static Point Polar(Point center, double radius, double degrees)
    {
        var radians = degrees * Math.PI / 180;
        return new Point(center.X + radius * Math.Cos(radians), center.Y + radius * Math.Sin(radians));
    }

    private static StreamGeometry Arc(Point center, double radius, double start, double end)
    {
        var shape = new StreamGeometry();
        using var context = shape.Open();
        context.BeginFigure(Polar(center, radius, start), isFilled: false);
        context.ArcTo(Polar(center, radius, end), new Size(radius, radius), 0, end - start > 180, SweepDirection.Clockwise);
        context.EndFigure(false);
        return shape;
    }

    private static StreamGeometry RingSlice(Point center, double outer, double inner, double start, double end)
    {
        var shape = new StreamGeometry();
        using var context = shape.Open();
        var large = end - start > 180;
        context.BeginFigure(Polar(center, outer, start), isFilled: true);
        context.ArcTo(Polar(center, outer, end), new Size(outer, outer), 0, large, SweepDirection.Clockwise);
        context.LineTo(Polar(center, inner, end));
        context.ArcTo(Polar(center, inner, start), new Size(inner, inner), 0, large, SweepDirection.CounterClockwise);
        context.EndFigure(true);
        return shape;
    }

    private static RectangleGeometry Rectangle(Rect rect, double radius = 0) => new(rect, radius, radius);
    private static EllipseGeometry Dot(Point point, double radius) =>
        new(new Rect(point.X - radius, point.Y - radius, 2 * radius, 2 * radius));

    private sealed class RectGraph(Rect area, double maximum)
    {
        internal List<ArcPlotMark> Marks { get; } = [];
        internal List<ArcPlotLabel> Labels { get; } = [];
        internal List<ArcPlotTarget> Targets { get; } = [];

        internal double Y(double value) => area.Bottom - Math.Clamp(value / maximum, 0, 1) * area.Height;

        internal ArcPlotLayout Finish() => new(Marks, Labels, Targets);
    }
}
