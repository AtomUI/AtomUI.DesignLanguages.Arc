using AtomUI.Controls;
using AtomUI.Desktop.Controls;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.VisualTree;
using Button = AtomUI.Desktop.Controls.Button;
using ListBox = AtomUI.Desktop.Controls.ListBox;
using NumericUpDown = AtomUI.Desktop.Controls.NumericUpDown;
using ProgressBar = AtomUI.Desktop.Controls.ProgressBar;
using TextBlock = Avalonia.Controls.TextBlock;

namespace ThemeArcGallery.Features.Editing;

internal static class EditingShowcases
{
    private static readonly string[] Drafts = ["Design review", "Release notes", "Review checklist"];

    internal static Control Input(GalleryPreviewContext _)
    {
        var title = new LineEdit { PlaceholderText = "Release draft", IsAllowClear = true, Width = 280 };
        var disabled = new LineEdit { Text = "Workspace title", IsEnabled = false, Width = 280 };
        var feedback = Status();
        title.TextChanged += (_, _) =>
        {
            var length = title.Text?.Trim().Length ?? 0;
            title.Status = length is > 0 and < 4 ? InputControlStatus.Error : InputControlStatus.Default;
            feedback.Text = length is > 0 and < 4 ? "Use at least four characters" : null;
        };
        return Column(Labeled("Draft title", title), feedback, Labeled("Inherited title", disabled));
    }

    internal static Control TextArea(GalleryPreviewContext _)
    {
        var editor = new TextArea
        {
            Width = 340, Height = 115, MaxLength = 160, IsShowCount = true, IsAllowClear = true,
            PlaceholderText = "Add review notes", TextWrapping = Avalonia.Media.TextWrapping.Wrap
        };
        return Labeled("Review notes", editor);
    }

    internal static Control Number(GalleryPreviewContext _)
    {
        var box = new NumericUpDown
        {
            Minimum = 1, Maximum = 8, Increment = 1, Value = 3, Width = 155,
            ClipValueToMinMax = true, Mode = NumericUpDownMode.Spinner, ShowButtonSpinner = true
        };
        var status = Status();
        box.GetObservable(NumericUpDown.ValueProperty).Subscribe(value =>
            status.Text = value == 1 ? "1 reviewer" : $"{value} reviewers");
        box.AddHandler(InputElement.KeyUpEvent, (_, args) =>
        {
            if (args.Key == Key.Enter && box.Value is { } value)
            {
                box.Text = value.ToString(System.Globalization.CultureInfo.CurrentCulture);
            }
        }, RoutingStrategies.Bubble, handledEventsToo: true);
        return Column(Labeled("Reviewer count", box), status);
    }

    internal static Control Password(GalleryPreviewContext _)
    {
        var input = PasswordBox();
        input.IsEnableRevealButton = true;
        IPointer? press = null;
        Control? pressedButton = null;
        input.AddHandler(InputElement.PointerPressedEvent, (_, args) =>
        {
            if (args.Source is Control source && args.GetCurrentPoint(input).Properties.IsLeftButtonPressed &&
                source.GetVisualAncestors().Prepend(source).OfType<Control>()
                    .FirstOrDefault(part => part.Name == "PART_RevealButton") is { } button)
            {
                args.Handled = true;
                pressedButton = button;
                press = args.Pointer;
                press.Capture(button);
            }
        }, RoutingStrategies.Tunnel);
        input.AddHandler(InputElement.PointerReleasedEvent, (_, args) =>
        {
            if (ReferenceEquals(press, args.Pointer) && pressedButton is { } button)
            {
                pressedButton = null;
                press = null;
                args.Pointer.Capture(null);
                args.Handled = true;
                if (new Rect(button.Bounds.Size).Contains(args.GetPosition(button)))
                {
                    input.RevealPassword = !input.RevealPassword;
                }
            }
        }, RoutingStrategies.Tunnel, handledEventsToo: true);
        input.AddHandler(InputElement.PointerCaptureLostEvent, (_, args) =>
        {
            if (ReferenceEquals(press, args.Pointer))
            {
                press = null;
                pressedButton = null;
            }
        }, RoutingStrategies.Bubble, handledEventsToo: true);
        AutomationProperties.SetHelpText(input, "Press Control+Shift+H to show or hide the password");
        input.AddHandler(InputElement.KeyDownEvent, (_, args) =>
        {
            if (args.Key == Key.H && args.KeyModifiers == (KeyModifiers.Control | KeyModifiers.Shift))
            {
                args.Handled = true;
                input.RevealPassword = !input.RevealPassword;
            }
        }, RoutingStrategies.Tunnel);
        return Labeled("Sample password", input);
    }

    internal static Control Search(GalleryPreviewContext _)
    {
        var input = new SearchEdit { PlaceholderText = "Search drafts", IsAllowClear = true, Width = 288 };
        var status = Status();
        input.SearchRequested += (_, _) => status.Text = string.IsNullOrWhiteSpace(input.Text)
            ? "Enter a search term" : $"{Find(input.Text).Length} matching drafts";
        input.Cleared += (_, _) => status.Text = "Search cleared";
        return Column(Labeled("Search drafts", input), status);
    }

    internal static Control TagInput(GalleryPreviewContext _)
    {
        var input = new LineEdit { PlaceholderText = "Type a tag, then Enter or comma", Width = 300 };
        var tags = new WrapPanel { ItemSpacing = 6, LineSpacing = 6 };
        var unique = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var feedback = Status();
        var changing = false;
        input.TextChanged += (_, _) =>
        {
            if (changing || input.IsComposing || input.Text is not { } value || !value.Contains(','))
            {
                return;
            }
            var parts = value.Split(',');
            foreach (var part in parts.AsSpan(0, parts.Length - 1))
            {
                Add(part);
            }
            changing = true;
            input.Text = parts[^1];
            input.CaretIndex = input.Text.Length;
            changing = false;
        };
        input.EnterPressed += (_, args) =>
        {
            if (!string.IsNullOrWhiteSpace(input.Text))
            {
                Add(input.Text);
                input.Clear();
                args.Handled = true;
            }
        };
        input.AddHandler(InputElement.KeyDownEvent, (_, args) =>
        {
            if (args.Key == Key.Back && !input.IsComposing && string.IsNullOrEmpty(input.Text) &&
                tags.Children.LastOrDefault() is Tag tag)
            {
                Remove(tag);
                args.Handled = true;
            }
        }, RoutingStrategies.Tunnel);
        Add("design");
        feedback.Text = null;
        return Column(tags, Labeled("Draft tags", input), feedback);

        void Add(string entered)
        {
            var value = entered.Trim();
            if (value.Length == 0 || !unique.Add(value))
            {
                return;
            }
            var tag = new Tag { Text = value, IsClosable = true };
            tag.Closed += (_, _) => Remove(tag);
            AutomationProperties.SetName(tag, $"Tag {value}");
            tags.Children.Add(tag);
            feedback.Text = $"Added {value}";
        }

        void Remove(Tag tag)
        {
            if (tag.Text is string value && unique.Remove(value))
            {
                tags.Children.Remove(tag);
                feedback.Text = $"Removed {value}";
                input.Focus();
            }
        }
    }

    internal static Control Inline(GalleryPreviewContext _)
    {
        var value = "Release draft";
        var display = Command(value);
        var editor = new LineEdit { Width = 280 };
        AutomationProperties.SetName(editor, "Edit draft title");
        var slot = new ContentControl { Content = display };
        var feedback = Status();
        display.Click += (_, _) =>
        {
            feedback.Text = null;
            editor.Text = value;
            editor.Status = InputControlStatus.Default;
            slot.Content = editor;
            slot.UpdateLayout();
            editor.Focus();
            editor.SelectAll();
        };
        editor.KeyDown += (_, args) =>
        {
            if (args.Key is not (Key.Enter or Key.Escape) || args.Handled)
            {
                return;
            }
            args.Handled = true;
            if (args.Key == Key.Enter)
            {
                if (string.IsNullOrWhiteSpace(editor.Text))
                {
                    editor.Status = InputControlStatus.Error;
                    feedback.Text = "A title is required";
                    return;
                }
                value = editor.Text.Trim();
                feedback.Text = "Title updated";
            }
            else
            {
                feedback.Text = "Edit cancelled";
            }
            display.Content = value;
            slot.Content = display;
            slot.UpdateLayout();
            display.Focus();
        };
        return Column(slot, feedback);
    }

    internal static Control ExpandingSearch(GalleryPreviewContext _)
    {
        var anchor = Command("Find a draft");
        var input = new SearchEdit { PlaceholderText = "Search drafts", IsAllowClear = true, Width = 275 };
        var list = new ListBox { Width = 275, MaxHeight = 170 };
        var status = Status();
        AutomationProperties.SetName(input, "Find draft");
        AutomationProperties.SetName(list, "Matching drafts");
        var details = Column(input, list);
        var host = new ContentControl { Content = anchor };
        anchor.Click += (_, _) =>
        {
            input.Text = string.Empty;
            list.ItemsSource = Drafts;
            host.Content = details;
            host.UpdateLayout();
            input.Focus();
        };
        input.TextChanged += (_, _) => list.ItemsSource = Find(input.Text);
        input.SearchRequested += (_, _) =>
        {
            if (string.IsNullOrWhiteSpace(input.Text))
            {
                return;
            }
            if (Find(input.Text).FirstOrDefault() is { } match)
            {
                Close(match);
            }
            else
            {
                status.Text = "No matching drafts";
            }
        };
        details.KeyDown += (_, args) =>
        {
            if (args.Key == Key.Escape)
            {
                args.Handled = true;
                Close(null);
            }
            else if (args.Key == Key.Down && input.IsFocused && list.Items.Count > 0)
            {
                args.Handled = true;
                list.SelectedIndex = 0;
                list.Focus();
            }
            else if (args.Key == Key.Enter && list.IsKeyboardFocusWithin && list.SelectedItem is string match)
            {
                args.Handled = true;
                Close(match);
            }
        };
        list.AddHandler(InputElement.PointerReleasedEvent, (_, args) =>
        {
            if (args.InitialPressMouseButton == MouseButton.Left && list.SelectedItem is string match)
            {
                Close(match);
            }
        }, RoutingStrategies.Bubble, handledEventsToo: true);
        return Column(host, status);

        void Close(string? item)
        {
            status.Text = item is null ? "Search cancelled" : $"Opened {item}";
            host.Content = anchor;
            host.UpdateLayout();
            anchor.Focus();
        }
    }

    internal static Control Strength(GalleryPreviewContext _)
    {
        var input = PasswordBox();
        var feedback = Status();
        var meter = new ProgressBar
        {
            Minimum = 0, Maximum = 4, Width = 280, IsProgressInfoVisible = false, IsMotionEnabled = false
        };
        var requirements = new TextBlock[4];
        for (var index = 0; index < requirements.Length; index++)
        {
            requirements[index] = new TextBlock();
        }
        var hints = Column(requirements);
        input.TextChanged += (_, _) => Update();
        Update();
        return Column(Labeled("Try a sample password", input), meter, feedback, hints);

        void Update()
        {
            var value = input.Text ?? string.Empty;
            var rules = PasswordRequirements(value);
            var count = rules.Count(rule => rule.Item1);
            meter.Value = count;
            feedback.Text = count switch
            {
                0 when value.Length == 0 => "Enter a sample password",
                0 or 1 => "Weak",
                2 or 3 => "Fair",
                _ => "Strong"
            };
            for (var index = 0; index < rules.Length; index++)
            {
                var (satisfied, title) = rules[index];
                requirements[index].Text = $"{(satisfied ? "Met" : "Missing")} · {title}";
            }
        }
    }

    private static string[] Find(string? text) => Drafts.Where(draft =>
        string.IsNullOrWhiteSpace(text) || draft.Contains(text.Trim(), StringComparison.OrdinalIgnoreCase)).ToArray();

    private static LineEdit PasswordBox() => new() { PasswordChar = '●', Width = 280 };

    internal static (bool Passed, string Label)[] PasswordRequirements(string value) =>
    [
        (value.Length >= 12, "12 or more characters"),
        (value.Any(char.IsUpper) && value.Any(char.IsLower), "Uppercase and lowercase"),
        (value.Any(char.IsDigit), "A number"),
        (value.Any(character => !char.IsLetterOrDigit(character) && !char.IsWhiteSpace(character)), "A symbol")
    ];

    private static StackPanel Labeled(string text, Control input)
    {
        var label = new TextBlock { Text = text };
        AutomationProperties.SetLabeledBy(input, label);
        return Column(label, input);
    }

    private static TextBlock Status()
    {
        var status = new TextBlock();
        AutomationProperties.SetLiveSetting(status, AutomationLiveSetting.Polite);
        return status;
    }

    private static Button Command(string label) => new() { Content = label, HorizontalAlignment = HorizontalAlignment.Left };

    private static StackPanel Column(params Control[] controls)
    {
        var panel = new StackPanel { Spacing = 8, HorizontalAlignment = HorizontalAlignment.Left };
        panel.Children.AddRange(controls);
        return panel;
    }
}
