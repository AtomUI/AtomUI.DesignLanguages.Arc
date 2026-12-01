using Avalonia;
using AtomUI.Desktop.Controls;
using AtomUI.Desktop.Controls.Primitives;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.VisualTree;
using Button = AtomUI.Desktop.Controls.Button;
using Calendar = AtomUI.Desktop.Controls.Calendar;
using DatePicker = AtomUI.Desktop.Controls.DatePicker;
using TextBlock = Avalonia.Controls.TextBlock;
using TextBox = Avalonia.Controls.TextBox;
using TimePicker = AtomUI.Desktop.Controls.TimePicker;

namespace ThemeArcGallery.Features.Dates;

internal static class DateShowcases
{
    internal static readonly DateTime DraftDate = new(2026, 11, 18);

    internal static Control Calendar(GalleryPreviewContext _)
    {
        var calendar = new Calendar
        {
            Fullscreen = false,
            Width = 325,
            Value = DraftDate,
            DisabledDate = day => day.DayOfWeek == DayOfWeek.Sunday
        };
        var status = Status();
        status.Text = FormatDate(calendar.Value);
        calendar.ValueChanged += (_, _) => status.Text = FormatDate(calendar.Value);
        return Column(calendar, status);
    }

    internal static Control Date(GalleryPreviewContext context)
    {
        var picker = new DatePicker
        {
            Width = 210, Format = "yyyy-MM-dd", SelectedDateTime = DraftDate, IsNeedConfirm = true, IsShowNow = false
        };
        AutomationProperties.SetName(picker, "Review date");
        CloseFromPopupOnEscape(context, picker);
        var status = Status();
        picker.GetObservable(DatePicker.SelectedDateTimeProperty).Subscribe(value =>
            status.Text = value is { } day ? FormatDate(day) : "No review date");
        return Column(new TextBlock { Text = "Review date" }, picker, status);
    }

    internal static Control Time(GalleryPreviewContext context)
    {
        var picker = new TimePicker
        {
            Width = 190, SelectedTime = new TimeSpan(9, 15, 0), MinuteIncrement = 15,
            IsNeedConfirm = true, IsShowNow = false
        };
        var status = Status();
        AutomationProperties.SetName(picker, "Review time");
        CloseFromPopupOnEscape(context, picker);
        picker.GetObservable(TimePicker.SelectedTimeProperty).Subscribe(value =>
            status.Text = value is { } selected ? $"Review time · {selected:hh\\:mm}" : "No review time");
        return Column(picker, status);
    }

    internal static Control Range(GalleryPreviewContext context)
    {
        var period = new RangeDatePicker
        {
            Width = 345, Format = "yyyy-MM-dd", IsNeedConfirm = true,
            RangeStartSelectedDate = new DateTime(2026, 11, 26),
            RangeEndSelectedDate = new DateTime(2026, 12, 2)
        };
        AutomationProperties.SetName(period, "Review date range");
        CloseFromPopupOnEscape(context, period);
        var status = Status();
        var week = new Button { Content = "Review week" };
        var monthly = new Button { Content = "Month boundary" };
        week.Click += (_, _) => Select(DraftDate, DraftDate.AddDays(6));
        monthly.Click += (_, _) => Select(new DateTime(2026, 11, 27), new DateTime(2026, 12, 4));
        period.GetObservable(RangeDatePicker.RangeStartSelectedDateProperty).Subscribe(_ => Report());
        period.GetObservable(RangeDatePicker.RangeEndSelectedDateProperty).Subscribe(_ => Report());

        return Column(period, new WrapPanel { ItemSpacing = 9, LineSpacing = 8, Children = { week, monthly } }, status);

        void Select(DateTime from, DateTime to)
        {
            period.RangeStartSelectedDate = from;
            period.RangeEndSelectedDate = to;
        }

        void Report() => status.Text = period.RangeStartSelectedDate is { } start && period.RangeEndSelectedDate is { } end
            ? $"{start:yyyy-MM-dd} – {end:yyyy-MM-dd}" : "Choose the start and end";
    }

    private static string FormatDate(DateTime day) => $"Selected · {day:yyyy-MM-dd}";

    private static void CloseFromPopupOnEscape(GalleryPreviewContext context, InfoPickerInput picker)
    {
        picker.AttachedToVisualTree += (_, _) => context.Window.AddHandler(InputElement.KeyDownEvent, Escape,
            RoutingStrategies.Tunnel);
        picker.DetachedFromVisualTree += (_, _) => context.Window.RemoveHandler(InputElement.KeyDownEvent, Escape);

        void Escape(object? sender, KeyEventArgs args)
        {
            if (args.Key != Key.Escape || !picker.IsPickerOpen || args.Source is not Visual focused)
            {
                return;
            }
            var inputs = picker.GetVisualDescendants().OfType<TextBox>().Where(input =>
                input.Classes.Contains("semantic-input") || input.Classes.Contains("semantic-secondary-input")).ToArray();
            if (inputs.Any(input => input == focused || input.IsVisualAncestorOf(focused)))
            {
                return;
            }
            // The workspace owns the panel focus. Its confirmation session can close without committing the draft.
            picker.IsPickerOpen = false;
            inputs.FirstOrDefault()?.Focus();
            args.Handled = true;
        }
    }

    private static TextBlock Status()
    {
        var status = new TextBlock();
        AutomationProperties.SetLiveSetting(status, AutomationLiveSetting.Polite);
        return status;
    }

    private static StackPanel Column(params Control[] controls)
    {
        var panel = new StackPanel { Spacing = 9, HorizontalAlignment = HorizontalAlignment.Left };
        panel.Children.AddRange(controls);
        return panel;
    }
}
