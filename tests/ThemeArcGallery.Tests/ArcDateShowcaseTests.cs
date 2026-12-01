using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Automation.Provider;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.VisualTree;
using ThemeArcGallery.Features.Dates;
using Xunit;
using Button = AtomUI.Desktop.Controls.Button;
using Calendar = AtomUI.Desktop.Controls.Calendar;
using ComboBox = AtomUI.Desktop.Controls.ComboBox;
using DatePicker = AtomUI.Desktop.Controls.DatePicker;
using RangeDatePicker = AtomUI.Desktop.Controls.RangeDatePicker;
using TimePicker = AtomUI.Desktop.Controls.TimePicker;

namespace ThemeArcGallery.Tests;

public sealed class ArcDateShowcaseTests
{
    [AvaloniaFact]
    public async Task CalendarChangesMonthAndSkipsDisabledDates()
    {
        using var scene = new GalleryScenario("calendar");
        var calendar = Assert.Single(scene.Controls<Calendar>());
        var month = Assert.Single(calendar.GetVisualDescendants().OfType<ComboBox>(), box => box.Name == "PART_MonthSelect");
        Assert.Equal(10, month.SelectedIndex);
        month.SelectedIndex = 11;
        scene.Flush();
        var day = new DateTime(2026, 12, 8);
        await scene.Until(() => Cell(scene.Window, day) is not null);
        scene.Click(Cell(scene.Window, day)!);
        Assert.Equal(day, calendar.Value);
        var sunday = Cell(scene.Window, new DateTime(2026, 12, 6))!;
        Assert.False(sunday.IsEffectivelyEnabled);
        scene.Click(sunday);
        Assert.Equal(day, calendar.Value);
        Assert.True(scene.Shows("Selected · 2026-12-08"));
    }

    [AvaloniaFact]
    public async Task DatePickerOpensOnItsValueCancelsAndCommitsTheNextChoice()
    {
        using var scene = new GalleryScenario("date-picker");
        var picker = Assert.Single(scene.Controls<DatePicker>());
        var initial = DateShowcases.DraftDate;
        OpenWithKeyboard(scene, picker);
        await scene.Until(() => picker.IsPickerOpen && Cell(scene.Window, initial) is not null);
        Assert.True(Assert.IsAssignableFrom<ISelectionItemProvider>(
            ControlAutomationPeer.CreatePeerForElement(Cell(scene.Window, initial)!)).IsSelected);
        scene.Click(Cell(scene.Window, initial.AddDays(1))!);
        scene.Press(PhysicalKey.Escape);
        await scene.Until(() => !picker.IsPickerOpen);
        Assert.Equal(initial, picker.SelectedDateTime);
        OpenWithKeyboard(scene, picker);
        await scene.Until(() => Cell(scene.Window, initial.AddDays(2)) is not null);
        scene.Click(Cell(scene.Window, initial.AddDays(2))!);
        scene.Click(Confirm(scene.Window));
        await scene.Until(() => !picker.IsPickerOpen && picker.SelectedDateTime == initial.AddDays(2));
        Assert.True(scene.Shows("Selected · 2026-11-20"));
    }

    [AvaloniaFact]
    public async Task TimePickerCancelsAChangedPanelValueAndCommitsByKeyboard()
    {
        using var scene = new GalleryScenario("time-picker");
        var picker = Assert.Single(scene.Controls<TimePicker>());
        var original = new TimeSpan(9, 15, 0);
        OpenWithKeyboard(scene, picker);
        await scene.Until(() => picker.IsPickerOpen && Columns(scene.Window).Length >= 2);
        var columns = Columns(scene.Window);
        Assert.True(columns.Length >= 2, $"Found {columns.Length} time columns in the picker.");
        var minutes = columns[1];
        var halfHour = minutes.GetVisualDescendants().OfType<TextBlock>()
            .Where(text => text.IsEffectivelyVisible && text.Text == "30")
            .OrderBy(text => Math.Abs(scene.Center(text).Y - scene.Center(minutes).Y)).First();
        scene.Click(halfHour);
        scene.Press(PhysicalKey.Escape);
        await scene.Until(() => !picker.IsPickerOpen);
        Assert.Equal(original, picker.SelectedTime);
        var editor = Assert.Single(picker.GetVisualDescendants().OfType<TextBox>(),
            item => item.Classes.Contains("semantic-input"));
        Assert.True(editor.Focus());
        editor.SelectAll();
        scene.Type("14:30:00");
        scene.Press(PhysicalKey.Enter);
        await scene.Until(() => picker.SelectedTime == new TimeSpan(14, 30, 0));
        Assert.True(scene.Shows("Review time · 14:30"));
    }

    [AvaloniaFact]
    public async Task RangePickerKeepsBothMonthsAndUpdatesThePresetAndEditedEndpoints()
    {
        using var scene = new GalleryScenario("date-range-picker");
        var picker = Assert.Single(scene.Controls<RangeDatePicker>());
        scene.Click(Assert.Single(scene.Controls<Button>(), item => Equals(item.Content, "Month boundary")));
        Assert.Equal(new DateTime(2026, 11, 27), picker.RangeStartSelectedDate);
        Assert.Equal(new DateTime(2026, 12, 4), picker.RangeEndSelectedDate);
        OpenWithKeyboard(scene, picker);
        var start = new DateTime(2026, 11, 28);
        var end = new DateTime(2026, 12, 5);
        await scene.Until(() => picker.IsPickerOpen && Cell(scene.Window, start) is not null && Cell(scene.Window, end) is not null);
        Assert.Contains(":range-start", Cell(scene.Window, new DateTime(2026, 11, 27))!.Classes);
        Assert.Contains(":range-end", Cell(scene.Window, new DateTime(2026, 12, 4))!.Classes);
        scene.Click(Cell(scene.Window, start)!);
        scene.Click(Confirm(scene.Window));
        await scene.Until(() => picker.IsPickerOpen && picker.RangeStartSelectedDate == start && Cell(scene.Window, end) is not null);
        scene.Click(Cell(scene.Window, end)!);
        scene.Click(Confirm(scene.Window));
        await scene.Until(() => !picker.IsPickerOpen && picker.RangeStartSelectedDate == start && picker.RangeEndSelectedDate == end);
        Assert.True(scene.Shows("2026-11-28 – 2026-12-05"));
    }

    private static Control? Cell(GalleryWindow window, DateTime date) =>
        window.GetVisualDescendants().OfType<Control>().FirstOrDefault(item =>
            item.IsEffectivelyVisible && !item.Classes.Contains(":outside") && item.GetType().Name == "DateViewerCell" &&
            DateTime.TryParse(ControlAutomationPeer.CreatePeerForElement(item)?.GetName(),
                System.Globalization.CultureInfo.GetCultureInfo("en-US"), out var value) && value.Date == date.Date);

    private static Control[] Columns(GalleryWindow window) =>
        window.GetVisualDescendants().OfType<Control>()
            .Where(item => item.IsEffectivelyVisible && item.Classes.Contains("semantic-time-column")).ToArray();

    private static void OpenWithKeyboard(GalleryScenario scene, Control picker)
    {
        var input = Assert.Single(picker.GetVisualDescendants().OfType<TextBox>(),
            item => item.Classes.Contains("semantic-input"));
        Assert.True(input.Focus());
        scene.Press(PhysicalKey.Enter);
    }

    private static Button Confirm(GalleryWindow window) =>
        Assert.Single(window.GetVisualDescendants().OfType<Button>(), item =>
            item.Name == "PART_ConfirmButton" && item.IsEffectivelyVisible && item.GetVisualAncestors().OfType<Control>().Any(owner =>
                owner.Classes.Contains("semantic-popup-footer")));
}
