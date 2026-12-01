using System;
using System.Linq;
using AtomUI;
using AtomUI.Controls.Themes.Arc;
using AtomUI.Desktop.Controls;
using AtomUI.Desktop.Controls.Themes.Arc;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Layout;
using Button = AtomUI.Desktop.Controls.Button;
using Flyout = AtomUI.Desktop.Controls.Flyout;
using TextBlock = Avalonia.Controls.TextBlock;

namespace ArcDesktopExamples;

/// <summary>Composes a reaction picker and per-reaction counters from Arc buttons.</summary>
public static class ReactToCommentExample
{
    public static Control Create(Action<string, int, bool>? changed = null)
    {
        var options = new[]
        {
            (Label: "Like", Others: 3, Icon: ArcIconMorphKind.Heart),
            (Label: "Celebrate", Others: 2, Icon: ArcIconMorphKind.Theme),
            (Label: "Helpful", Others: 0, Icon: ArcIconMorphKind.Plus)
        };
        var entries = options.Select(option => new Entry(option.Label, option.Others, new ArcIconMorph(option.Icon))).ToArray();
        var status = new TextBlock();
        AutomationProperties.SetLiveSetting(status, AutomationLiveSetting.Polite);
        var addGlyph = new ArcIconMorph(ArcIconMorphKind.Plus);
        var add = new Button { Content = "Add reaction", Icon = addGlyph.Icon, Variant = ButtonVariant.Text };
        var buttons = new WrapPanel { ItemSpacing = 8, LineSpacing = 8 };
        var pickerButtons = entries.Select(entry => new Button { Content = entry.Label, Variant = ButtonVariant.Text }).ToArray();
        var flyout = new Flyout { Content = ArcCommandGroup.Create(pickerButtons), ShouldUseOverlayPopup = true };
        add.Flyout = flyout;
        for (var index = 0; index < entries.Length; index++)
        {
            var entry = entries[index];
            entry.Pill.Click += (_, _) => Toggle(entry);
            pickerButtons[index].Click += (_, _) =>
            {
                flyout.Hide();
                add.Focus();
                Toggle(entry);
            };
            Update(entry);
            buttons.Children.Add(entry.Pill);
        }
        buttons.Children.Add(add);

        return new StackPanel { Spacing = 10, Children = { buttons, status } };

        void Toggle(Entry entry)
        {
            var restoreFocus = entry.Pill.IsFocused;
            entry.Reacted = !entry.Reacted;
            Update(entry);
            if (restoreFocus && !entry.Pill.IsVisible)
            {
                buttons.UpdateLayout();
                var replacement = entries.SkipWhile(candidate => candidate != entry).Skip(1)
                    .FirstOrDefault(candidate => candidate.Pill.IsVisible)
                    ?? entries.TakeWhile(candidate => candidate != entry).LastOrDefault(candidate => candidate.Pill.IsVisible);
                (replacement?.Pill ?? add).Focus();
            }
            status.Text = entry.Reacted ? $"Added {entry.Label}" : $"Removed {entry.Label}";
            changed?.Invoke(entry.Label, entry.Count, entry.Reacted);
        }

        static void Update(Entry entry)
        {
            entry.Pill.Content = entry.Count.ToString();
            entry.Pill.IsVisible = entry.Count != 0;
            entry.Pill.Variant = entry.Reacted ? ButtonVariant.Filled : ButtonVariant.Outlined;
            entry.Pill.Color = entry.Reacted ? ButtonColor.Primary : ButtonColor.Default;
            entry.Glyph.IsActive = entry.Reacted;
            var noun = entry.Count == 1 ? "reaction" : "reactions";
            var description = $"{entry.Label}, {entry.Count} {noun}";
            AutomationProperties.SetName(entry.Pill, entry.Reacted ? $"{description}, including yours" : description);
            Avalonia.Controls.ToolTip.SetTip(entry.Pill, entry.Label);
        }
    }

    private sealed class Entry(string label, int others, ArcIconMorph glyph)
    {
        public string Label { get; } = label;
        public ArcIconMorph Glyph { get; } = glyph;
        public Button Pill { get; } = new() { Icon = glyph.Icon };
        public bool Reacted { get; set; }
        public int Count => others + (Reacted ? 1 : 0);
    }
}
