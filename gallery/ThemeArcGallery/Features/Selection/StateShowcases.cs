using AtomUI.Desktop.Controls;
using AtomUI.Desktop.Controls.Themes.Arc;
using AtomUI.Theme.Resources;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Media;
using Button = AtomUI.Desktop.Controls.Button;
using CheckBox = AtomUI.Desktop.Controls.CheckBox;
using RadioButton = AtomUI.Desktop.Controls.RadioButton;
using TextBlock = Avalonia.Controls.TextBlock;
using ToggleSwitch = AtomUI.Desktop.Controls.ToggleSwitch;

namespace ThemeArcGallery.Features.Selection;

internal static class StateShowcases
{
    internal static Control Check(GalleryPreviewContext _)
    {
        var enabled = new CheckBox { Content = "Include archived drafts" };
        var locked = new CheckBox { Content = "Inherited from workspace", IsChecked = true, IsEnabled = false };
        var status = Status();
        enabled.GetObservable(CheckBox.IsCheckedProperty).Subscribe(value => status.Text = value == true
            ? "Archived drafts included" : "Active drafts only");
        return Column(enabled, locked, status);
    }

    internal static Control Switch(GalleryPreviewContext _)
    {
        var control = new ToggleSwitch { HorizontalAlignment = HorizontalAlignment.Left };
        var button = new Button { Content = "Toggle from code", HorizontalAlignment = HorizontalAlignment.Left };
        var status = Status();
        AutomationProperties.SetName(control, "Enable draft alerts");
        button.Click += (_, _) => control.IsChecked = control.IsChecked != true;
        control.GetObservable(ToggleSwitch.IsCheckedProperty).Subscribe(value =>
            status.Text = value == true ? "Draft alerts enabled" : "Draft alerts disabled");
        return Column(new TextBlock { Text = "Draft alerts" }, control, button, status);
    }

    internal static Control Radios(GalleryPreviewContext _)
    {
        var options = new[] { "Private", "Workspace", "Public" }.Select(value => new RadioButton { Content = value }).ToArray();
        return RadioPanel(options);
    }

    internal static Control Segments(GalleryPreviewContext _)
    {
        var segments = new Segmented { ItemsSource = new[] { "Daily", "Weekly", "Monthly" }, SelectedIndex = 0 };
        var status = Status();
        segments.SelectionChanged += (_, _) => status.Text = segments.SelectedItem is string period ? $"{period} summary" : null;
        status.Text = "Daily summary";
        return Column(segments, status);
    }

    internal static Control Rating(GalleryPreviewContext _)
    {
        var rate = new Rate { Count = 5, Value = 3, Focusable = true };
        var status = Status();
        AutomationProperties.SetName(rate, "Rate the review");
        rate.GetObservable(Rate.ValueProperty).Subscribe(value => status.Text = $"{value:0.#} of 5 stars");
        return Column(rate, status);
    }

    internal static Control RadioCards(GalleryPreviewContext _)
    {
        var radios = new List<RadioButton>();
        foreach (var (name, price, description) in new[]
        {
            ("Starter", "$0", "One workspace for personal drafts."),
            ("Team", "$12", "Shared review and activity history."),
            ("Studio", "$24", "More workspaces and review options.")
        })
        {
            var card = new Border
            {
                Width = 242, Padding = new Thickness(10), CornerRadius = new CornerRadius(10),
                BorderThickness = new Thickness(1),
                Child = Column(new TextBlock { Text = name, FontWeight = FontWeight.SemiBold },
                    new TextBlock { Text = price, FontSize = 18 }, new TextBlock { Text = description, TextWrapping = TextWrapping.Wrap })
            };
            var radio = new RadioButton { Content = card, Tag = name };
            AutomationProperties.SetName(radio, $"{name}, {price}");
            IDisposable? border = null;
            radio.GetObservable(RadioButton.IsCheckedProperty).Subscribe(checkedValue =>
            {
                border?.Dispose();
                border = card.Bind(Border.BorderBrushProperty, new DynamicResourceExtension(checkedValue == true
                    ? SharedTokenKind.ColorText : SharedTokenKind.ColorBorder));
            });
            radios.Add(radio);
        }
        return RadioPanel(radios.ToArray());
    }

    internal static Control Toggles(GalleryPreviewContext _)
    {
        var single = new OptionButtonGroup { ItemsSource = new[] { "Left", "Center", "Right" }, SelectedIndex = 0 };
        var independent = new[] { "Bold", "Italic", "Underline" }.Select(name =>
            new CheckableTag { Content = name, VerticalAlignment = VerticalAlignment.Center }).ToArray();
        var multi = ArcCommandGroup.Create(independent);
        multi.HorizontalAlignment = HorizontalAlignment.Left;
        var status = Status();
        single.SelectionChanged += (_, _) => Report();
        foreach (var item in independent)
        {
            item.GetObservable(CheckableTag.IsCheckedProperty).Subscribe(_ => Report());
        }
        Report();
        return Column(single, multi, status);

        void Report()
        {
            var choice = string.Join(", ", independent.Where(item => item.IsChecked == true).Select(item => item.Content));
            status.Text = choice.Length == 0 ? $"{single.SelectedItem} aligned" : $"{single.SelectedItem} aligned · {choice}";
        }
    }

    private static Control RadioPanel(RadioButton[] options)
    {
        var group = new RadioButtonGroup { Orientation = Orientation.Vertical };
        foreach (var option in options)
        {
            group.Items.Add(option);
        }
        group.CheckedItem = options[0];
        group.AddHandler(InputElement.KeyDownEvent, (_, args) =>
        {
            if (args.Key is not (Key.Up or Key.Down or Key.Left or Key.Right))
            {
                return;
            }
            var current = Array.FindIndex(options, radio => radio.IsKeyboardFocusWithin);
            if (current >= 0)
            {
                var move = args.Key is Key.Down or Key.Right ? 1 : -1;
                var target = options[(current + options.Length + move) % options.Length];
                group.CheckedItem = target;
                target.Focus(NavigationMethod.Directional);
                args.Handled = true;
            }
        }, RoutingStrategies.Tunnel);
        var status = Status();
        group.GetObservable(RadioButtonGroup.CheckedItemProperty).Subscribe(item =>
            status.Text = item is RadioButton radio ? $"Selected · {radio.Tag ?? radio.Content}" : null);
        return Column(group, status);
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
