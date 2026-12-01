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
using Avalonia.Threading;
using Button = AtomUI.Desktop.Controls.Button;
using Card = AtomUI.Desktop.Controls.Card;
using Statistic = AtomUI.Desktop.Controls.Statistic;
using TextBlock = Avalonia.Controls.TextBlock;
using ToggleSwitch = AtomUI.Desktop.Controls.ToggleSwitch;

namespace ThemeArcGallery.Features.Metrics;

internal static class MetricShowcases
{
    internal static Control Counter(GalleryPreviewContext _)
    {
        var number = Number();
        var increase = Button("Show 1,024");
        var decrease = Button("Show 986");
        var negative = Button("Show −12");
        var current = 995;
        number.Show(Format(current));
        increase.Click += (_, _) => Display(1024);
        decrease.Click += (_, _) => Display(986);
        negative.Click += (_, _) => Display(-12);
        return Column(new TextBlock { Text = "Review requests" }, number, Row(increase, decrease, negative));

        void Display(int value)
        {
            number.Show(Format(value), value.CompareTo(current));
            current = value;
        }
    }

    internal static Control Metric(GalleryPreviewContext _)
    {
        var number = Number();
        var trend = LiveValue();
        var period = Button("Show monthly activity");
        var monthly = false;
        var current = 148;
        var metric = new Statistic { Content = number, Header = "Drafts ready for review" };
        Update();
        period.Click += (_, _) =>
        {
            monthly = !monthly;
            Update();
        };
        return Column(new Card
        {
            Header = "Review activity", Width = 340,
            Content = Column(metric, trend)
        }, period);

        void Update()
        {
            var (value, prior, unit) = monthly ? (262, 285, "month") : (148, 132, "week");
            number.Show(Format(value), value.CompareTo(current));
            current = value;
            var delta = value - prior;
            trend.Text = $"{(delta > 0 ? "+" : "−")}{Math.Abs(delta)} drafts from prior {unit}";
            period.Content = monthly ? "Show weekly activity" : "Show monthly activity";
        }
    }

    internal static Control Billing(GalleryPreviewContext _)
    {
        const decimal monthlyPrice = 12m;
        const decimal yearlyEffective = monthlyPrice * .8m;
        var annual = new ToggleSwitch();
        AutomationProperties.SetName(annual, "Annual billing");
        var number = Number();
        var detail = LiveValue();
        var discount = new TextBlock { Text = "Save 20%" };
        discount.Bind(TextBlock.ForegroundProperty, new DynamicResourceExtension(SharedTokenKind.ColorSuccess));
        var current = monthlyPrice;
        annual.GetObservable(ToggleSwitch.IsCheckedProperty).Subscribe(value =>
        {
            var yearly = value == true;
            var price = yearly ? yearlyEffective : monthlyPrice;
            number.Show(price.ToString("C2", CultureInfo.GetCultureInfo("en-US")), price.CompareTo(current));
            current = price;
            var total = (yearlyEffective * 12).ToString("C2", CultureInfo.GetCultureInfo("en-US"));
            detail.Text = yearly ? $"Billed annually · {total} total" : "Billed monthly";
            discount.IsVisible = yearly;
        });
        var perMonth = new TextBlock { Text = "per month", VerticalAlignment = VerticalAlignment.Center };
        return Column(Row(new TextBlock { Text = "Monthly", VerticalAlignment = VerticalAlignment.Center },
                annual, new TextBlock { Text = "Yearly", VerticalAlignment = VerticalAlignment.Center }, discount),
            Row(number, perMonth), detail);
    }

    internal static Control Countdown(GalleryPreviewContext _)
    {
        var time = new AdvanceableTime();
        var clock = new ArcCountdownClock(time);
        var duration = TimeSpan.FromSeconds(62);
        var number = Number();
        var start = Button("Start countdown");
        var advance = Button("Advance 3 seconds");
        var finish = Button("Finish review window");
        var status = LiveValue();
        var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(90) };
        var content = Column(number, Row(start, advance, finish), status);
        var last = 62;
        number.Show("01:02");
        SetActive(false, "Ready");
        content.DetachedFromVisualTree += (_, _) => timer.Stop();
        timer.Tick += (_, _) => Refresh();
        start.Click += (_, _) =>
        {
            clock.Start(duration);
            SetActive(true, "Review window open");
            Refresh();
            timer.Start();
        };
        advance.Click += (_, _) =>
        {
            time.Advance(TimeSpan.FromSeconds(3));
            Refresh();
        };
        finish.Click += (_, _) =>
        {
            time.Advance(duration);
            Refresh();
        };
        return content;

        void Refresh()
        {
            var remaining = clock.SecondsRemaining;
            if (remaining != last)
            {
                number.Show(FormattableString.Invariant($"{remaining / 60:00}:{remaining % 60:00}"), remaining.CompareTo(last));
                last = remaining;
            }
            if (clock.TryComplete())
            {
                timer.Stop();
                SetActive(false, "Review window closed");
                start.Content = "Start again";
            }
        }

        void SetActive(bool active, string message)
        {
            start.IsEnabled = !active;
            advance.IsEnabled = finish.IsEnabled = active;
            status.Text = message;
        }
    }

    private static string Format(int number) => number.ToString("N0", CultureInfo.GetCultureInfo("en-US"));

    private static ArcRollingNumber Number()
    {
        var display = new ArcRollingNumber
        {
            FontFamily = ArcTypography.Display, FontSize = 38, FontWeight = FontWeight.SemiBold,
            HorizontalAlignment = HorizontalAlignment.Left
        };
        display.Bind(ArcRollingNumber.ForegroundProperty, new DynamicResourceExtension(SharedTokenKind.ColorText));
        return display;
    }

    private static Button Button(string content) => new() { Content = content, HorizontalAlignment = HorizontalAlignment.Left };

    private static TextBlock LiveValue()
    {
        var text = new TextBlock { VerticalAlignment = VerticalAlignment.Center };
        AutomationProperties.SetLiveSetting(text, AutomationLiveSetting.Polite);
        return text;
    }

    private static WrapPanel Row(params Control[] controls)
    {
        var row = new WrapPanel { ItemSpacing = 9 };
        row.Children.AddRange(controls);
        return row;
    }

    private static StackPanel Column(params Control[] controls)
    {
        var column = new StackPanel { Spacing = 11, HorizontalAlignment = HorizontalAlignment.Left };
        column.Children.AddRange(controls);
        return column;
    }

    private sealed class AdvanceableTime : TimeProvider
    {
        private long _offset;

        public override long TimestampFrequency => TimeProvider.System.TimestampFrequency;

        public override long GetTimestamp() => TimeProvider.System.GetTimestamp() + _offset;

        internal void Advance(TimeSpan duration) => _offset += (long)(duration.TotalSeconds * TimestampFrequency);
    }
}
