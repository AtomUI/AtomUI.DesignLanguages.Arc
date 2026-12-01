using System.Globalization;
using AtomUI.Controls;
using AtomUI.Desktop.Controls;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Button = AtomUI.Desktop.Controls.Button;
using ComboBox = AtomUI.Desktop.Controls.ComboBox;
using TextBlock = Avalonia.Controls.TextBlock;

namespace ThemeArcGallery.Features.Editing;

internal static class FormatShowcases
{
    internal static Control Phone(GalleryPreviewContext _)
    {
        var picker = new ComboBox { Width = 210, ItemsSource = PhoneFormats.Countries, SelectedIndex = 0 };
        var editor = new LineEdit { Width = 240, IsAllowClear = true, MaxLength = 32 };
        var status = Status();
        var updating = false;
        AutomationProperties.SetName(picker, "Calling country");
        AutomationProperties.SetName(editor, "Phone number");
        editor.TextChanged += (_, _) => Reformat();
        picker.SelectionChanged += (_, _) => Reformat();
        Reformat();
        return Column(new WrapPanel { ItemSpacing = 8, LineSpacing = 8, Children = { picker, editor } }, status);

        void Reformat()
        {
            if (updating || editor.IsComposing || picker.SelectedItem is not PhoneCountry country)
            {
                return;
            }
            var text = editor.Text ?? string.Empty;
            var digits = PhoneFormats.Digits(text);
            var cursorDigits = PhoneFormats.Digits(text[..Math.Clamp(editor.CaretIndex, 0, text.Length)]).Length;
            var international = text.TrimStart().StartsWith('+') || text.TrimStart().StartsWith("00", StringComparison.Ordinal);
            updating = true;
            try
            {
                if (international)
                {
                    if (!PhoneFormats.TryInternational(text.TrimStart(), out country, out var national) || national.Length == 0)
                    {
                        status.Text = "Enter the rest of the international number";
                        return;
                    }
                    digits = national;
                    cursorDigits = digits.Length;
                    picker.SelectedItem = country;
                }
                digits = PhoneFormats.Limit(country, digits);
                var formatted = PhoneFormats.Format(country, digits);
                editor.PlaceholderText = PhoneFormats.Format(country, country.Example);
                if (text != formatted)
                {
                    editor.Text = formatted;
                    editor.CaretIndex = PhoneFormats.CaretAfterDigits(formatted, cursorDigits);
                }
                var e164 = PhoneFormats.ToInternational(country, digits);
                status.Text = e164 is not null ? $"E.164 · {e164}" :
                    digits.Length == 0 ? "Enter a national or international number" : "Number incomplete";
                editor.Status = InputControlStatus.Default;
            }
            finally
            {
                updating = false;
            }
        }
    }

    internal static Control Money(GalleryPreviewContext _)
    {
        var entries = new[]
        {
            new Currency("USD", "$", 2), new Currency("EUR", "€", 2), new Currency("JPY", "¥", 0),
            new Currency("KWD", "KWD", 3)
        };
        var amount = new LineEdit { Width = 205, PlaceholderText = "1,234.50", IsAllowClear = true, MaxLength = 24 };
        var currency = new ComboBox { Width = 105, ItemsSource = entries, SelectedIndex = 0 };
        var readout = Status();
        var format = CultureInfo.GetCultureInfo("en-US");
        AutomationProperties.SetName(amount, "Major currency amount");
        AutomationProperties.SetName(currency, "Currency");
        amount.EnterPressed += (_, args) =>
        {
            Commit();
            args.Handled = true;
        };
        amount.LostFocus += (_, _) => Commit();
        currency.SelectionChanged += (_, _) => Commit();
        amount.Cleared += (_, _) => Commit();
        return Column(new WrapPanel { ItemSpacing = 8, LineSpacing = 8, Children = { currency, amount } }, readout);

        void Commit()
        {
            if (currency.SelectedItem is not Currency unit || amount.IsComposing)
            {
                return;
            }
            var text = (amount.Text ?? string.Empty).Trim();
            if (text.Length == 0)
            {
                amount.Status = InputControlStatus.Default;
                readout.Text = null;
                return;
            }
            foreach (var entry in entries)
            {
                text = text.Replace(entry.Symbol, string.Empty, StringComparison.Ordinal);
            }
            if (!decimal.TryParse(text, NumberStyles.Number, format, out var value) || value < 0 || value > 99999999999m)
            {
                amount.Status = InputControlStatus.Error;
                readout.Text = "Enter a nonnegative amount";
                return;
            }

            var rounded = decimal.Round(value, unit.Decimals, MidpointRounding.AwayFromZero);
            amount.Status = InputControlStatus.Default;
            amount.Text = rounded.ToString($"N{unit.Decimals}", format);
            var multiplier = unit.Decimals switch { 0 => 1m, 2 => 100m, _ => 1000m };
            readout.Text = $"{unit.Code} · {rounded * multiplier:0} minor units";
        }
    }

    internal static Control Scrub(GalleryPreviewContext _)
    {
        var label = new Button { Content = "Width", Cursor = new Cursor(StandardCursorType.SizeWestEast) };
        var input = new LineEdit { Width = 180, MaxLength = 256 };
        var status = Status();
        AutomationProperties.SetHelpText(label, "Drag the width label left or right");
        AutomationProperties.SetName(input, "Width value or expression");
        var value = 64m;
        var unit = "px";
        var saved = value;
        Point start = default;
        IPointer? active = null;
        Set(value);
        label.AddHandler(InputElement.PointerPressedEvent, (_, args) =>
        {
            if (active is null && args.GetCurrentPoint(label).Properties.IsLeftButtonPressed)
            {
                args.Handled = true;
                saved = value;
                active = args.Pointer;
                start = args.GetPosition(label);
                active.Capture(label);
            }
        }, RoutingStrategies.Tunnel);
        label.PointerMoved += (_, args) =>
        {
            if (ReferenceEquals(active, args.Pointer))
            {
                var delta = args.GetPosition(label).X - start.X;
                if (Math.Abs(delta) >= 3)
                {
                    Set(saved + decimal.Round((decimal)delta / 2, 2));
                    args.Handled = true;
                }
            }
        };
        label.AddHandler(InputElement.PointerReleasedEvent, (_, args) =>
        {
            if (ReferenceEquals(active, args.Pointer))
            {
                active = null;
                args.Pointer.Capture(null);
                args.Handled = true;
            }
        }, RoutingStrategies.Tunnel, handledEventsToo: true);
        label.PointerCaptureLost += (_, args) =>
        {
            if (ReferenceEquals(active, args.Pointer))
            {
                active = null;
                Set(saved);
            }
        };
        input.EnterPressed += (_, args) =>
        {
            args.Handled = true;
            if (ScrubExpression.TryEvaluate(input.Text, out var result, out var suffix))
            {
                unit = suffix ?? unit;
                Set(result);
            }
            else
            {
                input.Status = InputControlStatus.Error;
                status.Text = "Use a number or an expression with px, %, or deg";
            }
        };
        input.AddHandler(InputElement.KeyDownEvent, (_, args) =>
        {
            if (input.IsComposing)
            {
                return;
            }
            if (args.Key is Key.Up or Key.Down or Key.Escape)
            {
                args.Handled = true;
                Set(value + (args.Key == Key.Up ? 1 : args.Key == Key.Down ? -1 : 0));
            }
        }, RoutingStrategies.Tunnel);
        return Column(new WrapPanel { ItemSpacing = 8, LineSpacing = 8, Children = { label, input } }, status);

        void Set(decimal next)
        {
            value = Math.Clamp(next, 0, 320);
            input.Status = InputControlStatus.Default;
            input.Text = $"{value.ToString("0.##", CultureInfo.InvariantCulture)} {unit}";
            status.Text = $"Width · {input.Text}";
        }
    }

    internal static Control Shortcut(GalleryPreviewContext _)
    {
        var record = new Button { Content = "Record shortcut" };
        var reset = new Button { Content = "Clear shortcut", IsEnabled = false };
        var search = new LineEdit { Width = 245, PlaceholderText = "Find reserved shortcuts", IsAllowClear = true };
        var command = OperatingSystem.IsMacOS() ? KeyModifiers.Meta : KeyModifiers.Control;
        var reserved = new[]
        {
            (Key.S, command, "Save draft"), (Key.K, command, "Find commands"), (Key.Enter, command, "Publish")
        };
        var available = new TextBlock();
        var feedback = Status();
        var listening = false;
        string? current = null;
        record.Click += (_, _) =>
        {
            listening = true;
            record.Content = "Press a shortcut";
            feedback.Text = null;
        };
        record.AddHandler(InputElement.KeyDownEvent, (_, args) =>
        {
            if (!listening)
            {
                return;
            }
            args.Handled = true;
            switch (args.Key)
            {
                case Key.Escape:
                    End();
                    feedback.Text = "Recording cancelled";
                    return;
                case Key.Back:
                case Key.Delete:
                    Clear();
                    return;
                case Key.LeftCtrl:
                case Key.RightCtrl:
                case Key.LeftShift:
                case Key.RightShift:
                case Key.LeftAlt:
                case Key.RightAlt:
                case Key.LWin:
                case Key.RWin:
                    return;
            }
            if (args.KeyModifiers == KeyModifiers.None && args.Key is not (>= Key.F1 and <= Key.F24))
            {
                feedback.Text = "Include a modifier or use a function key";
                return;
            }
            var used = reserved.FirstOrDefault(item => item.Item1 == args.Key && item.Item2 == args.KeyModifiers);
            if (used.Item3 is { } action)
            {
                feedback.Text = $"Already used by {action}";
                return;
            }
            current = FormatShortcut(args.Key, args.KeyModifiers);
            reset.IsEnabled = true;
            feedback.Text = $"Recorded {current}";
            End();
        }, RoutingStrategies.Tunnel);
        reset.Click += (_, _) => { Clear(); record.Focus(); };
        search.TextChanged += (_, _) => Filter();
        Filter();
        return Column(new WrapPanel { ItemSpacing = 8, Children = { record, reset } }, feedback, search, available);

        void Filter()
        {
            var query = search.Text ?? string.Empty;
            available.Text = string.Join(Environment.NewLine, reserved.Where(item => item.Item3.Contains(query, StringComparison.OrdinalIgnoreCase))
                .Select(item => $"{FormatShortcut(item.Item1, item.Item2)}  {item.Item3}"));
        }

        void End()
        {
            listening = false;
            record.Content = current ?? "Record shortcut";
        }

        void Clear()
        {
            current = null;
            reset.IsEnabled = false;
            feedback.Text = "Shortcut cleared";
            End();
        }
    }

    private sealed record Currency(string Code, string Symbol, int Decimals)
    {
        public override string ToString() => Code;
    }

    private static string FormatShortcut(Key key, KeyModifiers modifiers)
    {
        var parts = new List<string>(5);
        if (modifiers.HasFlag(KeyModifiers.Meta)) parts.Add(OperatingSystem.IsMacOS() ? "⌘" : "Win");
        if (modifiers.HasFlag(KeyModifiers.Control)) parts.Add("Ctrl");
        if (modifiers.HasFlag(KeyModifiers.Alt)) parts.Add(OperatingSystem.IsMacOS() ? "Option" : "Alt");
        if (modifiers.HasFlag(KeyModifiers.Shift)) parts.Add("Shift");
        parts.Add(key == Key.Enter ? "Enter" : key.ToString());
        return string.Join("+", parts);
    }

    private static TextBlock Status()
    {
        var status = new TextBlock();
        AutomationProperties.SetLiveSetting(status, AutomationLiveSetting.Polite);
        return status;
    }

    private static StackPanel Column(params Control[] controls)
    {
        var panel = new StackPanel { Spacing = 9, MaxWidth = 560, HorizontalAlignment = HorizontalAlignment.Left };
        panel.Children.AddRange(controls);
        return panel;
    }
}
