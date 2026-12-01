using System.Globalization;
using ArcDesktopExamples;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Media;
using Slider = AtomUI.Desktop.Controls.Slider;
using TextBlock = Avalonia.Controls.TextBlock;

namespace ThemeArcGallery.Features.Charts;

internal static partial class ChartShowcases
{
    internal static Control Streamgraph(GalleryPreviewContext _)
    {
        var plot = Plot("Centered editorial streams");
        var probe = Readout(plot);
        var streams = new[]
        {
            (Name: "Backlog", Values: new[] { 6, 9, 7, 8, 4, 5, 3 }),
            (Name: "Review", Values: new[] { 9, 10, 11, 12, 14, 12, 15 }),
            (Name: "Published", Values: new[] { 3, 5, 4, 7, 5, 8, 10 })
        };
        var all = Command("Show all streams");
        var onlyReview = Command("Isolate Review");
        var range = Command("Show last four days");
        var legend = new ContentControl();
        var isolated = false;
        var latest = false;
        all.Click += (_, _) => { isolated = false; Refresh(); };
        onlyReview.Click += (_, _) => { isolated = true; Refresh(); };
        range.Click += (_, _) =>
        {
            latest = !latest;
            range.Content = latest ? "Show all seven days" : "Show last four days";
            Refresh();
        };
        Refresh();
        return Column(legend, Frame(plot), Row(all, onlyReview, range), probe);

        void Refresh()
        {
            var series = isolated ? new[] { 1 } : [0, 1, 2];
            var days = Enumerable.Range(latest ? 3 : 0, latest ? 4 : 7).ToArray();
            all.IsEnabled = isolated;
            onlyReview.IsEnabled = !isolated;
            legend.Content = Legend(series.Select(index => (streams[index].Name, index)).ToArray());
            plot.Show(size =>
            {
                var area = AxesBox(size);
                const double scale = 32;
                var graph = new RectGraph(area, scale);
                var slot = area.Width / days.Length;
                var totals = days.Select(day => series.Sum(index => streams[index].Values[day])).ToArray();
                var lower = totals.Select(total => (scale - total) / 2).ToArray();
                for (var layer = 0; layer < series.Length; layer++)
                {
                    var index = series[layer];
                    var top = days.Select((day, position) => lower[position] + streams[index].Values[day]).ToArray();
                    var roof = days.Select((_, position) => new Point(X(position), graph.Y(top[position])));
                    var floor = days.Select((_, position) => new Point(X(position), graph.Y(lower[position]))).Reverse();
                    graph.Marks.Add(new ArcPlotMark(Connect(roof.Concat(floor), close: true), s_series[index].Tone, Opacity: .87));
                    lower = top;
                }
                for (var index = 0; index < days.Length; index++)
                {
                    var day = days[index];
                    var x = X(index);
                    graph.Labels.Add(new ArcPlotLabel(s_days[day], new Point(x, area.Bottom + 8), Centered: true));
                    var values = string.Join(" · ", series.Select(seriesIndex => $"{streams[seriesIndex].Name} {streams[seriesIndex].Values[day]}"));
                    var band = Rectangle(new Rect(x - slot / 2, area.Top, slot, area.Height));
                    var ruler = new LineGeometry(new Point(x, area.Top), new Point(x, area.Bottom));
                    graph.Targets.Add(new ArcPlotTarget(s_days[day], $"{s_days[day]} · {values}", band,
                        new Point(x, graph.Y(scale / 2)), ruler));
                }
                return graph.Finish();

                double X(int index) => area.Left + (index + .5) * slot;
            });
        }
    }

    internal static Control Brush(GalleryPreviewContext _)
    {
        var main = Plot("Selected days", height: 200);
        var overview = Plot("Full range overview", height: 80);
        var probe = Readout(main);
        var selection = new TextBlock();
        AutomationProperties.SetLiveSetting(selection, AutomationLiveSetting.Polite);
        int[] values = [9, 13, 11, 18, 23, 19, 26, 17, 24, 29];
        var range = new Slider
        {
            Minimum = 0, Maximum = values.Length - 1, SmallChange = 1, TickFrequency = 1,
            IsSnapToTickEnabled = true, IsRangeMode = true, RangeValues = [2, 6], Width = 445
        };
        AutomationProperties.SetName(range, "Choose the visible day range");
        var reset = Command("Show all ten days");
        reset.Click += (_, _) => range.RangeValues = [0, values.Length - 1];
        range.GetObservable(Slider.RangeValuesProperty).Subscribe(positions =>
        {
            if (positions is not { Count: 2 })
            {
                return;
            }
            var first = Math.Clamp((int)Math.Round(positions[0]), 0, values.Length - 1);
            var last = Math.Clamp((int)Math.Round(positions[1]), first, values.Length - 1);
            selection.Text = $"Visible days · {first + 1}–{last + 1} of {values.Length}";
            main.Show(size => Build(size, first, last, false));
            overview.Show(size => Build(size, first, last, true));
        });
        return Column(Frame(main), new TextBlock { Text = "Overview" }, Frame(overview), range, selection, Row(reset), probe);

        ArcPlotLayout Build(Size size, int start, int end, bool showOverview)
        {
            var first = showOverview ? 0 : start;
            var last = showOverview ? values.Length - 1 : end;
            var area = showOverview
                ? new Rect(12, 9, Math.Max(1, size.Width - 24), Math.Max(1, size.Height - 31))
                : AxesBox(size);
            var graph = showOverview ? new RectGraph(area, 32) : Axes(area, 32);
            var slot = area.Width / (last - first + 1);
            var points = Enumerable.Range(first, last - first + 1)
                .Select(day => new Point(area.Left + (day - first + .5) * slot, graph.Y(values[day]))).ToArray();
            if (showOverview)
            {
                var shown = Rectangle(new Rect(area.Left + start * slot, area.Top, (end - start + 1) * slot, area.Height), 3);
                graph.Marks.Add(new ArcPlotMark(shown, ArcPlotTone.Primary, Opacity: .17));
            }
            if (points.Length > 1)
            {
                graph.Marks.Add(new ArcPlotMark(Connect(points), ArcPlotTone.Primary, showOverview ? 1.8 : 2.8));
            }
            else
            {
                graph.Marks.Add(new ArcPlotMark(Dot(points[0], 4), ArcPlotTone.Primary));
            }
            for (var day = first; day <= last; day++)
            {
                var point = points[day - first];
                var key = $"D{day + 1:00}";
                if (!showOverview || day is 0 || day == last)
                {
                    graph.Labels.Add(new ArcPlotLabel(key, new Point(point.X, area.Bottom + 6), Centered: true));
                }
                var target = Rectangle(new Rect(point.X - slot / 2, area.Top, slot, area.Height));
                graph.Targets.Add(new ArcPlotTarget(key, $"Day {day + 1} · {values[day]} reviews", target, point,
                    new LineGeometry(new Point(point.X, area.Top), new Point(point.X, area.Bottom))));
            }
            return graph.Finish();
        }
    }

    internal static Control Ridgeline(GalleryPreviewContext _)
    {
        var plot = Plot("Distribution of review times", height: 240);
        var probe = Readout(plot);
        var change = Command("Show updated timings");
        var after = false;
        change.Click += (_, _) =>
        {
            after = !after;
            change.Content = after ? "Show initial timings" : "Show updated timings";
            Refresh();
        };
        Refresh();
        return Column(Frame(plot), change, probe);

        void Refresh()
        {
            var names = new[] { "Copy", "Design", "Publish" };
            int[][] records = after
                ? [[9, 11, 12, 14, 15, 18, 22], [4, 7, 8, 10, 11, 15, 18], [15, 17, 18, 22, 27, 30, 32]]
                : [[11, 14, 17, 19, 21, 25, 29], [9, 12, 14, 15, 18, 21, 23], [19, 22, 24, 28, 30, 33, 35]];
            plot.Show(size =>
            {
                var area = new Rect(65, 18, Math.Max(1, size.Width - 82), size.Height - 46);
                var marks = new List<ArcPlotMark>();
                var labels = new List<ArcPlotLabel>();
                var targets = new List<ArcPlotTarget>();
                var spacing = area.Height / names.Length;
                for (var series = 0; series < names.Length; series++)
                {
                    var samples = records[series];
                    var baseline = area.Top + (series + 1) * spacing - 5;
                    var density = Enumerable.Range(0, 41)
                        .Select(minute => samples.Sum(value => Math.Exp(-Math.Pow((minute - value) / 3.3, 2) / 2))).ToArray();
                    var peak = density.Max();
                    var points = density.Select((value, minute) => new Point(area.Left + minute * area.Width / 40,
                        baseline - value / peak * Math.Min(43, spacing * .8))).ToArray();
                    var fill = Connect(points.Prepend(new Point(area.Left, baseline)).Append(new Point(area.Right, baseline)), close: true);
                    marks.Add(new ArcPlotMark(fill, s_series[series].Tone, Opacity: .20));
                    var ridge = Connect(points);
                    marks.Add(new ArcPlotMark(ridge, s_series[series].Tone, 2));
                    labels.Add(new ArcPlotLabel(names[series], new Point(3, baseline - 13)));
                    var median = Quantile(samples, .5);
                    var upper = Quantile(samples, .9);
                    var band = Rectangle(new Rect(area.Left, baseline - spacing, area.Width, spacing));
                    var anchor = points[(int)Math.Round(median)];
                    targets.Add(new ArcPlotTarget(names[series],
                        FormattableString.Invariant($"{names[series]} · median {median:0.#} min · p90 {upper:0.#} min"),
                        band, anchor, ridge));
                }
                for (var value = 0; value <= 40; value += 10)
                {
                    labels.Add(new ArcPlotLabel(value.ToString(CultureInfo.InvariantCulture),
                        new Point(area.Left + value * area.Width / 40, area.Bottom + 6), Centered: true));
                }
                return new ArcPlotLayout(marks, labels, targets);
            });
        }
    }

    private static double Quantile(IReadOnlyList<int> sorted, double probability)
    {
        var rank = probability * (sorted.Count - 1);
        var start = (int)Math.Floor(rank);
        return sorted[start] + (sorted[(int)Math.Ceiling(rank)] - sorted[start]) * (rank - start);
    }
}
