using System;
using System.Collections.Generic;
using System.Linq;
using AtomUI;
using AtomUI.Desktop.Controls;
using AtomUI.Desktop.Controls.Themes.Arc;
using AtomUI.Theme.Resources;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.VisualTree;
using Button = AtomUI.Desktop.Controls.Button;
using Flyout = AtomUI.Desktop.Controls.Flyout;
using ScrollViewer = AtomUI.Desktop.Controls.ScrollViewer;
using TextBlock = Avalonia.Controls.TextBlock;

namespace ArcDesktopExamples;

/// <summary>Shows keyboard-accessible row actions shared with the swipe surfaces.</summary>
public static class SwipeActionsExample
{
    public static Control Create()
    {
        var status = new TextBlock();
        AutomationProperties.SetLiveSetting(status, AutomationLiveSetting.Polite);
        var rows = new StackPanel { Spacing = 6 };
        var active = new List<ArcSwipeRow>();
        var restore = new Button { Content = "Undo row action", IsEnabled = false, HorizontalAlignment = HorizontalAlignment.Left };
        Action? undo = null;
        restore.Click += (_, _) =>
        {
            undo?.Invoke();
            undo = null;
            restore.IsEnabled = false;
        };

        foreach (var title in new[] { "Design notes", "Launch checklist", "Release draft", "Theme examples", "Review feedback", "Planning notes" })
        {
            var label = new TextBlock { Text = title, VerticalAlignment = VerticalAlignment.Center };
            var more = new Button { Content = "More", Variant = ButtonVariant.Text };
            AutomationProperties.SetName(more, $"More actions for {title}");
            var menu = new Flyout { ShouldUseOverlayPopup = true };
            more.Flyout = menu;
            var content = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto"), Children = { label, more }, Margin = new Thickness(10, 0, 6, 0) };
            Grid.SetColumn(more, 1);
            var foreground = new Border { Name = "SwipeRowContent", Child = content };
            foreground.Bind(Border.BackgroundProperty, new DynamicResourceExtension(SharedTokenKind.ColorBgContainer));
            var archive = ActionButton("Archive");
            AutomationProperties.SetAccessibilityView(archive, AccessibilityView.Raw);
            archive.HorizontalAlignment = HorizontalAlignment.Left;
            var unread = ActionButton("Unread");
            AutomationProperties.SetAccessibilityView(unread, AccessibilityView.Raw);
            unread.HorizontalAlignment = HorizontalAlignment.Right;
            var row = new Grid
            {
                Name = "SwipeRow",
                Height = 52,
                ClipToBounds = true,
                Children = { archive, unread, foreground }
            };
            rows.Children.Add(row);
            ArcSwipeRow? gesture = null;
            gesture = new ArcSwipeRow(row, foreground, archive.Width, unread.Width, _ =>
            {
                foreach (var other in active)
                {
                    if (!ReferenceEquals(other, gesture))
                    {
                        other.Close();
                    }
                }
            });
            active.Add(gesture);
            var archiveMenu = new Button { Content = "Archive", Variant = ButtonVariant.Text };
            var unreadMenu = new Button { Content = "Mark unread", Variant = ButtonVariant.Text };
            menu.Content = new StackPanel { Children = { archiveMenu, unreadMenu } };
            archive.Click += (_, _) => Act(true);
            unread.Click += (_, _) => Act(false);
            archiveMenu.Click += (_, _) => Act(true);
            unreadMenu.Click += (_, _) => Act(false);

            void Act(bool archiving)
            {
                menu.Hide();
                gesture.Close();
                if (archiving)
                {
                    row.IsVisible = false;
                    var next = rows.Children.OfType<Grid>().FirstOrDefault(candidate => candidate.IsVisible);
                    next?.GetVisualDescendants().OfType<Button>().FirstOrDefault(button => Equals(button.Content, "More"))?.Focus();
                    status.Text = $"{title} archived";
                    undo = () =>
                    {
                        row.IsVisible = true;
                        status.Text = $"{title} restored";
                    };
                }
                else
                {
                    var previous = label.Text;
                    label.Text = $"{title} · Unread";
                    status.Text = $"{title} marked unread";
                    more.Focus();
                    undo = () =>
                    {
                        label.Text = previous;
                        status.Text = $"{title} restored";
                    };
                }
                restore.IsEnabled = true;
            }
        }

        var scroll = new ScrollViewer
        {
            Name = "SwipeActionScroll",
            Height = 202,
            Content = rows,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto
        };
        return new StackPanel { Spacing = 8, Width = 420, HorizontalAlignment = HorizontalAlignment.Left,
            Children = { scroll, restore, status } };
    }

    private static Button ActionButton(string label) => new()
    {
        Content = label,
        Width = 96,
        Variant = ButtonVariant.Filled,
        Color = ButtonColor.Default,
        Focusable = false,
        VerticalAlignment = VerticalAlignment.Stretch
    };
}
