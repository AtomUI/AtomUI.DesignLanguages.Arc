using System.Globalization;
using ArcDesktopExamples;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Media;
using TextBlock = Avalonia.Controls.TextBlock;

namespace ThemeArcGallery.Features.Charts;

internal static partial class ChartShowcases
{
    internal static Control Treemap(GalleryPreviewContext _)
    {
        var root = new TreeNode("Workspace", 85, 310,
            new TreeNode("Editorial", 40, 92, new("Briefs", 28, 48), new("Stories", 12, 44)),
            new TreeNode("Design", 30, 128, new("Layout", 18, 83), new("Illustration", 12, 45)),
            new TreeNode("Publishing", 15, 90, new("Release", 10, 56), new("Archive", 5, 34)));
        var plot = Plot("Work grouped by section");
        var output = Readout(plot);
        var path = new TextBlock();
        AutomationProperties.SetLiveSetting(path, AutomationLiveSetting.Polite);
        var back = Command("Back to parent");
        var metric = Command("Use revision minutes");
        var parents = new Stack<TreeNode>();
        var current = root;
        var minutes = false;
        metric.Click += (_, _) =>
        {
            minutes = !minutes;
            metric.Content = minutes ? "Use draft count" : "Use revision minutes";
            Refresh();
        };
        back.Click += (_, _) =>
        {
            if (parents.TryPop(out var parent))
            {
                current = parent;
                Refresh();
            }
        };
        plot.TargetActivated += (_, _) =>
        {
            var item = current.Children.FirstOrDefault(node => node.Name == plot.ActiveTarget?.Key);
            if (item is { Children.Length: > 0 })
            {
                parents.Push(current);
                current = item;
                Refresh();
            }
        };
        Refresh();
        return Column(path, Frame(plot), Row(back, metric), output);

        void Refresh()
        {
            path.Text = string.Join(" / ", parents.Reverse().Select(node => node.Name).Append(current.Name));
            back.IsEnabled = parents.Count > 0;
            var children = current.Children;
            var total = children.Sum(Value);
            var unit = minutes ? "min" : "drafts";
            plot.Show(size =>
            {
                var area = new Rect(4, 4, Math.Max(1, size.Width - 8), Math.Max(1, size.Height - 8));
                var marks = new List<ArcPlotMark>();
                var labels = new List<ArcPlotLabel>();
                var targets = new List<ArcPlotTarget>();
                var x = area.Left;
                for (var index = 0; index < children.Length; index++)
                {
                    var node = children[index];
                    var weight = Value(node);
                    var width = area.Width * weight / total;
                    var bounds = new Rect(x, area.Top, width, area.Height);
                    var block = Rectangle(bounds);
                    marks.Add(new ArcPlotMark(block, s_series[index % s_series.Length].Tone));
                    marks.Add(new ArcPlotMark(block, ArcPlotTone.Surface, 1.5));
                    labels.Add(new ArcPlotLabel(node.Name, new Point(bounds.Center.X, bounds.Center.Y - 17),
                        ArcPlotTone.Surface, Centered: true));
                    labels.Add(new ArcPlotLabel($"{weight} {unit}", new Point(bounds.Center.X, bounds.Center.Y + 2),
                        ArcPlotTone.Surface, Centered: true));
                    targets.Add(new ArcPlotTarget(node.Name, $"{node.Name} · {weight} {unit}", block, bounds.Center, block));
                    x += width;
                }
                return new ArcPlotLayout(marks, labels, targets);
            });

            int Value(TreeNode node) => minutes ? node.Minutes : node.Drafts;
        }
    }

    internal static Control Waffle(GalleryPreviewContext _)
    {
        var plot = Plot("Review distribution in 100 cells", width: 308, height: 262, keepProbe: true);
        var probe = Readout(plot);
        var change = Command("Show second distribution");
        var names = new[] { "Approved", "Changes", "Pending" };
        var alternate = false;
        var counts = new TextBlock();
        change.Click += (_, _) =>
        {
            alternate = !alternate;
            change.Content = alternate ? "Show first distribution" : "Show second distribution";
            Refresh();
        };
        Refresh();
        return Column(Legend(("Approved", 0), ("Changes", 1), ("Pending", 2)), Frame(plot), counts, change, probe);

        void Refresh()
        {
            int[] amounts = alternate ? [15, 8, 5] : [29, 29, 28];
            var total = amounts.Sum();
            var quotas = amounts.Select(amount => amount * 100 / total).ToArray();
            var remaining = 100 - quotas.Sum();
            foreach (var index in Enumerable.Range(0, amounts.Length)
                         .OrderByDescending(index => amounts[index] * 100 % total).Take(remaining))
            {
                quotas[index]++;
            }
            counts.Text = string.Join(" · ", quotas.Select((quota, index) => $"{names[index]} {quota}%"));
            plot.Show(size =>
            {
                var cell = Math.Min((size.Width - 12) / 10, (size.Height - 12) / 10);
                var left = (size.Width - 10 * cell) / 2;
                var top = (size.Height - 10 * cell) / 2;
                var marks = new List<ArcPlotMark>();
                var targets = new List<ArcPlotTarget>();
                var ordinal = 0;
                for (var series = 0; series < quotas.Length; series++)
                {
                    var region = new GeometryGroup { FillRule = FillRule.NonZero };
                    var anchor = Cell(ordinal).Center;
                    for (var index = 0; index < quotas[series]; index++)
                    {
                        region.Children.Add(Rectangle(Cell(ordinal++), 3));
                    }
                    marks.Add(new ArcPlotMark(region, s_series[series].Tone));
                    targets.Add(new ArcPlotTarget(names[series], $"{names[series]} · {amounts[series]} of {total} · {quotas[series]} cells",
                        region, anchor, region));
                }
                return new ArcPlotLayout(marks, [], targets);

                Rect Cell(int index) => new(left + index % 10 * cell, top + index / 10 * cell, cell - 3, cell - 3);
            });
        }
    }

    internal static Control Slope(GalleryPreviewContext _)
    {
        var plot = Plot("Before and after by work group", height: 242);
        var probe = Readout(plot);
        var change = Command("Show follow-up comparison");
        var followUp = false;
        change.Click += (_, _) =>
        {
            followUp = !followUp;
            change.Content = followUp ? "Show initial comparison" : "Show follow-up comparison";
            Refresh();
        };
        Refresh();
        return Column(Frame(plot), change, probe);

        void Refresh()
        {
            var names = new[] { "Articles", "Design", "Release" };
            int[] before = followUp ? [21, 30, 12] : [12, 25, 34];
            int[] after = followUp ? [32, 15, 25] : [26, 35, 17];
            plot.Show(size =>
            {
                var x1 = Math.Min(124, size.Width * .31);
                var x2 = size.Width - x1;
                var area = new Rect(x1, 38, Math.Max(1, x2 - x1), size.Height - 58);
                var graph = new RectGraph(area, 40);
                graph.Labels.Add(new ArcPlotLabel("Before", new Point(x1, 6), Centered: true));
                graph.Labels.Add(new ArcPlotLabel("After", new Point(x2, 6), Centered: true));
                graph.Marks.Add(new ArcPlotMark(new LineGeometry(new Point(x1, area.Top), new Point(x1, area.Bottom)), ArcPlotTone.Axis, 1));
                graph.Marks.Add(new ArcPlotMark(new LineGeometry(new Point(x2, area.Top), new Point(x2, area.Bottom)), ArcPlotTone.Axis, 1));
                for (var index = 0; index < names.Length; index++)
                {
                    var first = new Point(x1, graph.Y(before[index]));
                    var last = new Point(x2, graph.Y(after[index]));
                    var line = new LineGeometry(first, last);
                    var tone = s_series[index].Tone;
                    graph.Marks.Add(new ArcPlotMark(line, tone, 2.4));
                    graph.Marks.Add(new ArcPlotMark(Dot(first, 4), tone));
                    graph.Marks.Add(new ArcPlotMark(Dot(last, 4), tone));
                    graph.Labels.Add(new ArcPlotLabel($"{names[index]}  {before[index]}", first - new Vector(112, 8)));
                    graph.Labels.Add(new ArcPlotLabel($"{after[index]}  {names[index]}", last + new Vector(9, -8)));
                    var band = Connect([
                        first + new Vector(-7, -7), last + new Vector(7, -7),
                        last + new Vector(7, 7), first + new Vector(-7, 7)
                    ], close: true);
                    graph.Targets.Add(new ArcPlotTarget(names[index], $"{names[index]} · {before[index]} → {after[index]}",
                        band, last, line));
                }
                return graph.Finish();
            });
        }
    }

    private sealed record TreeNode(string Name, int Drafts, int Minutes, params TreeNode[] Children);
}
