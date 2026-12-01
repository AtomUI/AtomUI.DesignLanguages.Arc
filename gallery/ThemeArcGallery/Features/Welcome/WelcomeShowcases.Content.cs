using System.Globalization;
using ArcDesktopExamples;
using AtomUI.DesignLanguages.Arc;
using AtomUI.Desktop.Controls;
using AtomUI.Theme.Resources;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Media;
using ThemeArcGallery.Features.Charts;
using ScrollViewer = AtomUI.Desktop.Controls.ScrollViewer;
using TextBlock = Avalonia.Controls.TextBlock;
using ToggleSwitch = AtomUI.Desktop.Controls.ToggleSwitch;

namespace ThemeArcGallery.Features.Welcome;

internal static partial class WelcomeShowcases
{
    internal static Control Hero(GalleryPreviewContext context)
    {
        var choose = Variants("Dashboard", "Workflow", "Typography");
        var host = new ContentControl();
        var receipt = Status();
        var trend = ChartShowcases.Plot("Reviews over the last week", width: 365, height: 85);
        var count = Number();
        var record = Command("Record a review");
        var values = new List<int> { 12, 16, 14, 18, 21, 22, 28 };
        var dashboard = Column(Heading("Review dashboard"), Row(count, new TextBlock
        {
            Text = "reviews today", VerticalAlignment = VerticalAlignment.Center
        }), trend, record);
        record.Click += (_, _) =>
        {
            values[^1]++;
            Refresh();
            receipt.Text = "Review recorded";
        };
        var steps = new Steps { Width = 450, Current = 0 };
        var labels = new[] { "Draft", "Review", "Publish" };
        foreach (var title in labels)
        {
            steps.Items.Add(new StepsItem { Header = title });
        }
        var next = Command("Advance workflow");
        var workflow = Column(Heading("Draft to publish"), steps, next);
        next.Click += (_, _) =>
        {
            steps.Current = Math.Min(labels.Length - 1, steps.Current + 1);
            next.IsEnabled = steps.Current < labels.Length - 1;
            receipt.Text = $"{labels[steps.Current]} stage opened";
        };
        const string quote = "Write the headline first.";
        var copy = Command("Copy the typography sample");
        var typography = Column(Heading("Editorial typography"),
            new TextBlock { Text = quote, FontFamily = ArcTypography.Display, FontSize = 25 },
            new TextBlock { Text = "Lead with the action the reader can take.", FontFamily = ArcTypography.Body },
            new TextBlock { Text = "Draft note", FontFamily = ArcTypography.Code }, copy);
        copy.Click += async (_, _) =>
        {
            try
            {
                var done = await context.Services.CopyTextAsync(context.Window, quote, context.Cancellation);
                if (!context.Cancellation.IsCancellationRequested && choose.SelectedIndex == 2)
                {
                    receipt.Text = done ? "Typography sample copied" : "Clipboard unavailable";
                }
            }
            catch (OperationCanceledException) when (context.Cancellation.IsCancellationRequested)
            {
            }
        };
        var variants = new Control[] { dashboard, workflow, typography };
        choose.SelectionChanged += (_, _) =>
        {
            host.Content = variants[Math.Clamp(choose.SelectedIndex, 0, variants.Length - 1)];
            receipt.Text = null;
        };
        host.Content = dashboard;
        Refresh();
        return Column(choose, host, receipt);

        void Refresh()
        {
            var previous = count.DisplayText.Length == 0 ? 0 : 1;
            count.Show(values[^1].ToString(CultureInfo.InvariantCulture), previous);
            Trend(trend, values.ToArray());
        }
    }

    internal static Control Stats(GalleryPreviewContext _)
    {
        var probe = Status();
        var band = new WrapPanel { Name = "WelcomeStatsBand", ItemSpacing = 8, Margin = new Thickness(6, 10) };
        var input = new (string Label, int Value, int[] History)[]
        {
            ("Drafts approved", 28, [11, 15, 14, 20, 17, 28]),
            ("Open reviews", 14, [6, 8, 7, 10, 13, 14]),
            ("Weekly revisions", 86, [12, 32, 29, 65, 64, 86])
        };
        var counters = new List<ArcRollingNumber>();
        foreach (var item in input)
        {
            var counter = Number();
            counter.Show("0");
            counters.Add(counter);
            var chart = ChartShowcases.Plot(item.Label + " trend", width: 114, height: 43);
            Trend(chart, item.History);
            var tile = new Border
            {
                Width = 137, Padding = new Thickness(8), CornerRadius = new CornerRadius(9),
                Child = Column(new TextBlock { Text = item.Label }, counter, chart)
            };
            tile.Bind(Border.BackgroundProperty, new DynamicResourceExtension(SharedTokenKind.ColorFillSecondary));
            tile.PointerEntered += (_, _) => probe.Text = $"{item.Label} · {item.Value} in the current period";
            band.Children.Add(tile);
        }
        var feed = new StackPanel { Spacing = 6 };
        for (var index = 1; index <= 8; index++)
        {
            feed.Children.Add(new Border { Child = new TextBlock { Text = $"Editorial update {index:00}" }, Padding = new Thickness(11) });
        }
        feed.Children.Add(band);
        var viewport = new ScrollViewer
        {
            Name = "StatsBandViewport", Width = 452, Height = 247, Content = feed,
            VerticalScrollBarVisibility = ScrollBarVisibility.Visible, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled
        };
        var started = false;
        band.EffectiveViewportChanged += (_, args) =>
        {
            var overlap = args.EffectiveViewport.Intersect(new Rect(band.Bounds.Size));
            if (started || band.Bounds.Height <= 0 || overlap.Height < band.Bounds.Height * .6)
            {
                return;
            }
            started = true;
            for (var index = 0; index < counters.Count; index++)
            {
                counters[index].Show(input[index].Value.ToString(CultureInfo.InvariantCulture), 1);
            }
        };
        return Column(viewport, probe);
    }

    internal static Control Cta(GalleryPreviewContext context)
    {
        var choose = Variants("Review", "Settings", "Banner");
        var host = new ContentControl();
        var result = Status();
        var start = Command("Prepare a review");
        var review = Column(Heading("Ready for final review?"), start);
        var reminders = new ToggleSwitch();
        AutomationProperties.SetName(reminders, "Review reminders");
        var save = Command("Save review settings");
        var settings = Column(Heading("Make room for review"),
            Row(reminders, new TextBlock { Text = "Review reminders", VerticalAlignment = VerticalAlignment.Center }), save);
        var dismiss = Command("Dismiss notice");
        var restore = Command("Restore notice");
        var notice = Column(new TextBlock { Text = "The editorial handoff is available.", FontWeight = FontWeight.SemiBold }, dismiss);
        var bannerBody = new Border { Child = notice, CornerRadius = new CornerRadius(9), Padding = new Thickness(12) };
        bannerBody.Bind(Border.BackgroundProperty, new DynamicResourceExtension(SharedTokenKind.ColorFillSecondary));
        var banner = Column(bannerBody, restore);
        restore.IsVisible = false;
        var variants = new Control[] { review, settings, banner };
        CancellationTokenSource? work = null;
        choose.SelectionChanged += (_, _) =>
        {
            work?.Cancel();
            host.Content = variants[Math.Clamp(choose.SelectedIndex, 0, variants.Length - 1)];
            result.Text = null;
        };
        host.Content = review;
        start.Click += async (_, _) =>
        {
            using var operation = CancellationTokenSource.CreateLinkedTokenSource(context.Cancellation);
            work = operation;
            start.IsEnabled = false;
            result.Text = "Preparing review…";
            try
            {
                await Task.Delay(630, operation.Token);
                result.Text = "Review ready";
            }
            catch (OperationCanceledException) when (operation.IsCancellationRequested)
            {
            }
            finally
            {
                if (ReferenceEquals(work, operation))
                {
                    work = null;
                    start.IsEnabled = true;
                }
            }
        };
        save.Click += (_, _) => result.Text = reminders.IsChecked == true ? "Review reminders enabled" : "Review reminders paused";
        dismiss.Click += (_, _) =>
        {
            bannerBody.IsVisible = false;
            restore.IsVisible = true;
            restore.Focus();
            result.Text = "Notice dismissed";
        };
        restore.Click += (_, _) =>
        {
            bannerBody.IsVisible = true;
            restore.IsVisible = false;
            dismiss.Focus();
            result.Text = "Notice restored";
        };
        return Column(choose, host, result);
    }

    private static TextBlock Heading(string title) => new()
    {
        Text = title, FontFamily = ArcTypography.Display, FontWeight = FontWeight.SemiBold, FontSize = 24
    };

    private static ArcRollingNumber Number()
    {
        var counter = new ArcRollingNumber { FontSize = 26, FontFamily = ArcTypography.Display, FontWeight = FontWeight.SemiBold };
        counter.Bind(ArcRollingNumber.ForegroundProperty, new DynamicResourceExtension(SharedTokenKind.ColorText));
        return counter;
    }

    private static void Trend(ArcPlot plot, IReadOnlyList<int> values)
    {
        plot.Show(size =>
        {
            var maximum = values.Max();
            var points = values.Select((value, index) => new Point(4 + index * (size.Width - 8) / (values.Count - 1),
                size.Height - 4 - (size.Height - 8) * value / (maximum * 1.1))).ToArray();
            return new ArcPlotLayout([new(ChartShowcases.Connect(points), ArcPlotTone.Primary, 2)], [], []);
        });
    }
}
