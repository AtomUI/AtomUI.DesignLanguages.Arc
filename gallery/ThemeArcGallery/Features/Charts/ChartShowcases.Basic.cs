using System.Globalization;
using ArcDesktopExamples;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Media;
using CheckBox = AtomUI.Desktop.Controls.CheckBox;
using Slider = AtomUI.Desktop.Controls.Slider;
using TextBlock = Avalonia.Controls.TextBlock;

namespace ThemeArcGallery.Features.Charts;

internal static partial class ChartShowcases
{
    private static readonly string[] s_days = ["Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun"];
    private static readonly string[] s_weeks = ["Week 1", "Week 2", "Week 3", "Week 4"];

    internal static Control Sparkline(GalleryPreviewContext _)
    {
        var plot = Plot("Review activity sparkline", width: 306, height: 100);
        var output = Readout(plot);
        var summary = new TextBlock();
        var change = Command("Show prior week");
        var previous = false;
        change.Click += (_, _) =>
        {
            previous = !previous;
            change.Content = previous ? "Show current week" : "Show prior week";
            Update();
        };
        Update();
        return Column(Frame(plot), summary, change, output);

        void Update()
        {
            int[] values = previous ? [7, 12, 11, 8, 16, 10, 14] : [12, 16, 14, 18, 22, 19, 28];
            summary.Text = $"{(previous ? "Prior" : "Current")} week · {values[^1]} on Sunday";
            plot.Show(size =>
            {
                var area = new Rect(8, 9, Math.Max(1, size.Width - 16), size.Height - 28);
                var points = values.Select((value, index) =>
                    new Point(area.Left + index * area.Width / (values.Length - 1), area.Bottom - area.Height * value / 30)).ToArray();
                var line = Connect(points);
                var end = Dot(points[^1], 4);
                var targets = points.Select((point, index) => new ArcPlotTarget(s_days[index], $"{s_days[index]} · {values[index]} reviews",
                    Rectangle(new Rect(point.X - area.Width / 12, area.Top, area.Width / 6, area.Height)), point)).ToArray();
                return new ArcPlotLayout(
                    [new ArcPlotMark(line, ArcPlotTone.Primary, 2.5), new ArcPlotMark(end, ArcPlotTone.Primary)],
                    [new ArcPlotLabel("Mon", new Point(area.Left, area.Bottom + 8)),
                     new ArcPlotLabel("Sun", new Point(area.Right - 18, area.Bottom + 8))], targets);
            });
        }
    }

    internal static Control Gauge(GalleryPreviewContext _)
    {
        var plot = Plot("Review readiness gauge", width: 305, height: 205);
        var set = new Slider { Minimum = 0, Maximum = 100, Value = 65, SmallChange = 5, Width = 280 };
        AutomationProperties.SetName(set, "Review readiness");
        var output = Readout(plot);
        set.GetObservable(Slider.ValueProperty).Subscribe(value => plot.Show(size =>
        {
            var center = new Point(size.Width / 2, size.Height * .53);
            const double radius = 75;
            const double start = 135;
            var end = start + 270 * value / 100;
            var marks = new List<ArcPlotMark> { new(Arc(center, radius, start, start + 270), ArcPlotTone.Muted, 12) };
            if (value > 0)
            {
                marks.Add(new ArcPlotMark(Arc(center, radius, start, end), ArcPlotTone.Positive, 12));
                marks.Add(new ArcPlotMark(Dot(Polar(center, radius, end), 4), ArcPlotTone.Text));
            }
            var labels = new List<ArcPlotLabel>
            {
                new($"{value:0}%", center + new Vector(0, -17), FontSize: 27, Centered: true)
            };
            var targets = new List<ArcPlotTarget>();
            for (var index = 0; index <= 4; index++)
            {
                var tick = index * 25;
                var angle = start + index * 270d / 4;
                var point = Polar(center, radius, angle);
                var label = Polar(center, radius + 24, angle);
                labels.Add(new ArcPlotLabel(tick.ToString(CultureInfo.InvariantCulture), label - new Vector(0, 8), Centered: true));
                targets.Add(new ArcPlotTarget(tick.ToString(CultureInfo.InvariantCulture),
                    $"{tick}% review readiness", Dot(point, 10), point));
            }
            return new ArcPlotLayout(marks, labels, targets);
        }));
        plot.TargetActivated += (_, _) =>
        {
            if (int.TryParse(plot.ActiveTarget?.Key, CultureInfo.InvariantCulture, out var value))
            {
                set.Value = value;
            }
        };
        return Column(Frame(plot), set, output);
    }

    internal static Control Bars(GalleryPreviewContext _)
    {
        var plot = Plot("Drafts by group");
        var output = Readout(plot);
        var update = Command("Show previous group totals");
        var previous = false;
        update.Click += (_, _) =>
        {
            previous = !previous;
            update.Content = previous ? "Show current group totals" : "Show previous group totals";
            Refresh();
        };
        Refresh();
        return Column(Frame(plot), update, output);

        void Refresh()
        {
            string[] names = ["Design", "QA", "Docs", "Release"];
            int[] values = previous ? [25, 9, 12, 19] : [18, 12, 8, 24];
            plot.Show(size =>
            {
                var area = AxesBox(size);
                var graph = Axes(area, 32);
                var band = area.Width / values.Length;
                for (var index = 0; index < values.Length; index++)
                {
                    var x = area.Left + (index + .5) * band;
                    var y = graph.Y(values[index]);
                    var bar = Rectangle(new Rect(x - band * .28, y, band * .56, area.Bottom - y), 4);
                    graph.Marks.Add(new ArcPlotMark(bar, s_series[index].Tone));
                    graph.Labels.Add(new ArcPlotLabel(names[index], new Point(x, area.Bottom + 7), Centered: true));
                    graph.Targets.Add(new ArcPlotTarget(names[index], $"{names[index]} · {values[index]} drafts", bar,
                        new Point(x, y), bar));
                }
                return graph.Finish();
            });
        }
    }

    internal static Control Heatmap(GalleryPreviewContext _)
    {
        var plot = Plot("Daily editorial activity", height: 226);
        var output = Readout(plot);
        var period = Command("Show October and November");
        var earlier = false;
        period.Click += (_, _) =>
        {
            earlier = !earlier;
            period.Content = earlier ? "Show November and December" : "Show October and November";
            Refresh();
        };
        Refresh();
        return Column(Frame(plot), Row(new TextBlock { Text = "Lighter cells show fewer revisions." }, period), output);

        void Refresh()
        {
            var first = earlier ? new DateOnly(2026, 10, 5) : new DateOnly(2026, 11, 2);
            plot.Show(size =>
            {
                const int weeks = 8;
                var spacing = Math.Max(8, Math.Min(27, (size.Width - 45) / weeks));
                var cell = spacing - 4;
                const double left = 40;
                const double top = 25;
                var marks = new List<ArcPlotMark>();
                var targets = new List<ArcPlotTarget>();
                var labels = new List<ArcPlotLabel>
                {
                    new("Mon", new Point(3, top + 3)), new("Wed", new Point(3, top + 2 * spacing + 3)),
                    new("Fri", new Point(3, top + 4 * spacing + 3)), new("Sun", new Point(3, top + 6 * spacing + 3))
                };
                for (var index = 0; index < weeks * 7; index++)
                {
                    var date = first.AddDays(index);
                    var x = left + index / 7 * spacing;
                    var y = top + index % 7 * spacing;
                    var key = date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                    int? value = index % 11 == 0 ? null : (index * 5 + (earlier ? 3 : 7)) % 16;
                    var current = Rectangle(new Rect(x, y, cell, cell), 3);
                    var strength = value.HasValue ? .16 + .84 * value.Value / 15 : 1;
                    marks.Add(new ArcPlotMark(current, value.HasValue ? ArcPlotTone.Positive : ArcPlotTone.Muted, Opacity: strength));
                    targets.Add(new ArcPlotTarget(key, value.HasValue ? $"{key} · {value} revisions" : $"{key} · No activity data",
                        current, new Point(x + cell / 2, y + cell / 2), current));
                    if (index == 0 || date.Day == 1)
                    {
                        labels.Add(new ArcPlotLabel(date.ToString("MMM", CultureInfo.InvariantCulture), new Point(x, 4)));
                    }
                }
                return new ArcPlotLayout(marks, labels, targets);
            });
        }
    }

    internal static Control Lines(GalleryPreviewContext _)
    {
        var plot = Plot("Review activity over time");
        var readout = Readout(plot);
        var range = Command("Show monthly range");
        var clear = Command("Clear chart data");
        var design = new CheckBox { IsChecked = true, Content = Legend(("Design", 0)) };
        var copy = new CheckBox { IsChecked = true, Content = Legend(("Copy", 2)) };
        AutomationProperties.SetName(design, "Design series");
        AutomationProperties.SetName(copy, "Copy series");
        var monthly = false;
        var hasData = true;
        range.Click += (_, _) =>
        {
            monthly = !monthly;
            range.Content = monthly ? "Show weekly range" : "Show monthly range";
            Refresh();
        };
        clear.Click += (_, _) =>
        {
            hasData = !hasData;
            clear.Content = hasData ? "Clear chart data" : "Restore chart data";
            Refresh();
        };
        design.GetObservable(CheckBox.IsCheckedProperty).Subscribe(_ => Refresh());
        copy.GetObservable(CheckBox.IsCheckedProperty).Subscribe(_ => Refresh());
        return Column(Row(design, copy), Frame(plot), Row(range, clear), readout);

        void Refresh()
        {
            var showDesign = design.IsChecked == true;
            var showCopy = copy.IsChecked == true;
            if (!hasData || !(showDesign || showCopy))
            {
                plot.Show(Empty);
                return;
            }

            var labels = monthly ? s_weeks : s_days;
            int[] draftValues = monthly ? [14, 23, 18, 30] : [9, 13, 11, 19, 16, 22, 26];
            int[] copyValues = monthly ? [7, 18, 15, 23] : [4, 8, 10, 8, 14, 16, 18];
            plot.Show(size =>
            {
                var area = AxesBox(size);
                var graph = Axes(area, 32);
                var slot = area.Width / labels.Length;
                var draftPoints = draftValues.Select((value, index) =>
                    new Point(area.Left + (index + .5) * slot, graph.Y(value))).ToArray();
                var copyPoints = copyValues.Select((value, index) =>
                    new Point(area.Left + (index + .5) * slot, graph.Y(value))).ToArray();
                if (showDesign)
                {
                    graph.Marks.Add(new ArcPlotMark(Connect(draftPoints), ArcPlotTone.Primary, 2.7));
                }
                if (showCopy)
                {
                    graph.Marks.Add(new ArcPlotMark(Connect(copyPoints), ArcPlotTone.Positive, 2.7));
                }
                for (var index = 0; index < labels.Length; index++)
                {
                    var point = showDesign ? draftPoints[index] : copyPoints[index];
                    graph.Labels.Add(new ArcPlotLabel(labels[index], new Point(point.X, area.Bottom + 7), Centered: true));
                    var value = (showDesign, showCopy) switch
                    {
                        (true, true) => $"Design {draftValues[index]} · Copy {copyValues[index]}",
                        (true, false) => $"Design {draftValues[index]}",
                        _ => $"Copy {copyValues[index]}"
                    };
                    var band = Rectangle(new Rect(point.X - slot / 2, area.Top, slot, area.Height));
                    var crosshair = new LineGeometry(new Point(point.X, area.Top), new Point(point.X, area.Bottom));
                    graph.Targets.Add(new ArcPlotTarget(labels[index], $"{labels[index]} · {value}", band, point, crosshair));
                }
                return graph.Finish();
            });
        }
    }

    internal static Control Donut(GalleryPreviewContext _)
    {
        var plot = Plot("Work by section", width: 332, height: 222, keepProbe: true);
        var readout = Readout(plot);
        var change = Command("Show previous section totals");
        var earlier = false;
        string? active = null;
        var names = new[] { "Design", "Copy", "Release" };
        change.Click += (_, _) =>
        {
            earlier = !earlier;
            change.Content = earlier ? "Show current section totals" : "Show previous section totals";
            Refresh();
        };
        plot.ProbeChanged += (_, _) =>
        {
            var key = plot.ActiveTarget?.Key;
            if (key != active)
            {
                active = key;
                Refresh();
            }
        };
        Refresh();
        return Column(Frame(plot), Legend(("Design", 0), ("Copy", 1), ("Release", 2)), change, readout);

        void Refresh()
        {
            int[] values = earlier ? [24, 14, 12] : [30, 18, 12];
            var total = values.Sum();
            plot.Show(size =>
            {
                var center = new Point(size.Width / 2, size.Height / 2);
                var marks = new List<ArcPlotMark>();
                var targets = new List<ArcPlotTarget>();
                const double outer = 92;
                const double inner = 63;
                var start = -90d;
                for (var index = 0; index < values.Length; index++)
                {
                    var sweep = 360d * values[index] / total;
                    var shape = RingSlice(center, outer, inner, start + 1.3, start + sweep - 1.3);
                    var point = Polar(center, (outer + inner) / 2, start + sweep / 2);
                    marks.Add(new ArcPlotMark(shape, s_series[index].Tone));
                    targets.Add(new ArcPlotTarget(names[index], $"{names[index]} · {values[index]} of {total}",
                        shape, point, shape));
                    start += sweep;
                }
                var activeIndex = Array.IndexOf(names, active);
                var value = activeIndex >= 0 ? values[activeIndex] : total;
                ArcPlotLabel[] labels =
                [
                    new(value.ToString(CultureInfo.InvariantCulture), center - new Vector(0, 25), FontSize: 31, Centered: true),
                    new(active ?? "Total drafts", center + new Vector(0, 10), Centered: true)
                ];
                return new ArcPlotLayout(marks, labels, targets);
            });
        }
    }
}
