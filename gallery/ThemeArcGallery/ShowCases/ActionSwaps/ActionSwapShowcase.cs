using AtomUI;
using AtomUI.Controls.Arc;
using AtomUI.Controls.Themes.Arc;
using AtomUI.Desktop.Controls.Arc;
using AtomUI.Theme.Resources;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Media;
using ToggleSwitch = AtomUI.Desktop.Controls.ToggleSwitch;

namespace ThemeArcGallery.ShowCases.ActionSwaps;

internal static class ActionSwapShowcase
{
    internal static Control Create(GalleryPreviewContext context)
    {
        const string offlineLabel = "Simulate a lost connection";
        var status = new TextBlock
        {
            Name = "ActionSwapStatus",
            MinHeight = 18,
            TextAlignment = TextAlignment.Center,
            TextWrapping = TextWrapping.Wrap,
            FontSize = 12
        };
        status.Bind(TextBlock.ForegroundProperty, new DynamicResourceExtension(SharedTokenKind.ColorTextTertiary));
        AutomationProperties.SetLiveSetting(status, AutomationLiveSetting.Polite);
        var offline = new ToggleSwitch { Name = "ActionSwapOffline" };
        AutomationProperties.SetName(offline, offlineLabel);
        var offlineText = Text(offlineLabel);
        offlineText.TextWrapping = TextWrapping.Wrap;
        offlineText.TextTrimming = TextTrimming.None;
        Grid.SetColumn(offlineText, 1);
        offlineText.Tapped += (_, _) =>
        {
            offline.Focus(NavigationMethod.Pointer);
            offline.IsChecked = offline.IsChecked != true;
        };
        offline.PropertyChanged += (_, change) =>
        {
            if (change.Property == ToggleSwitch.IsCheckedProperty)
            {
                status.Text = offline.IsChecked == true ? "Connection lost: the next request will fail" : "Connection restored";
            }
        };

        var follow = CreateButton("FollowSwap",
            new() { Id = "follow", Label = "Follow", Icon = ArcIcons.UserPlus() },
            new() { Id = "following", Label = "Following", Icon = ArcIcons.Success(), Tone = ActionSwapTone.Quiet });
        follow.ValueChanged += (_, state) => status.Text = state.Id == "following"
            ? "You’re following Emma Collins" : "You unfollowed Emma Collins";

        var library = CreateButton("LibrarySwap",
            new() { Id = "add", Label = "Add to library", Icon = ArcIcons.Add(), Tone = ActionSwapTone.Quiet },
            new() { Id = "added", Label = "Added", Icon = ArcIcons.Success(), Tone = ActionSwapTone.Success });
        library.Action = (next, _, token) => next.Id == "added"
            ? Attempt(1100, "Couldn’t save the article. Try again", token) : null;
        library.ValueChanged += (_, state) => status.Text = state.Id == "added"
            ? "Saved to your library" : "Removed from your library";

        var invite = CreateButton("InviteSwap",
            new() { Id = "send", Label = "Send invite", Icon = ArcIcons.Send(), Tone = ActionSwapTone.Accent },
            new()
            {
                Id = "sent", Label = "Sent", Icon = ArcIcons.Success(), Tone = ActionSwapTone.Success,
                PendingLabel = "Sending", HoldFor = TimeSpan.FromMilliseconds(2200)
            });
        invite.Action = (next, _, token) => next.Id == "sent"
            ? Attempt(1300, "Couldn’t send the invite. Try again", token) : null;
        invite.ValueChanged += (_, state) =>
        {
            if (state.Id == "sent")
            {
                status.Text = "Invite sent to Ava Mitchell";
            }
        };

        var rows = new StackPanel
        {
            MaxWidth = 440,
            Children =
            {
                Row("Emma Collins", "Design lead at Arc", follow),
                Row("Designing calm interfaces", "Article · 8 min read", library),
                Row("Ava Mitchell", "ava@example.com", invite),
                new Grid
                {
                    HorizontalAlignment = HorizontalAlignment.Left,
                    VerticalAlignment = VerticalAlignment.Center,
                    ColumnDefinitions = new ColumnDefinitions("Auto,*"),
                    ColumnSpacing = 8,
                    Margin = new Thickness(0, 18, 0, 0),
                    Children = { offline, offlineText }
                }
            }
        };
        var preview = new Border
        {
            Name = "ActionSwapPreview",
            MinHeight = 520,
            CornerRadius = new CornerRadius(14),
            Child = new StackPanel
            {
                VerticalAlignment = VerticalAlignment.Center,
                Spacing = 16,
                Children = { rows, status }
            }
        };
        preview.Bind(Border.BackgroundProperty, new DynamicResourceExtension(SharedTokenKind.ColorFillAlter));
        return preview;

        async Task Attempt(int duration, string error, CancellationToken token)
        {
            var fail = offline.IsChecked == true;
            using var linked = CancellationTokenSource.CreateLinkedTokenSource(token, context.Cancellation);
            await Task.Delay(duration, linked.Token);
            if (fail)
            {
                status.Text = error;
                throw new InvalidOperationException(error);
            }
        }
    }

    private static ActionSwap CreateButton(string name, params ActionSwapState[] states)
    {
        var button = new ActionSwap { Name = name, SizeType = SizeType.Small, HorizontalAlignment = HorizontalAlignment.Right };
        foreach (var state in states)
        {
            button.States.Add(state);
        }
        return button;
    }

    private static Border Row(string title, string detail, ActionSwap button)
    {
        var text = new StackPanel
        {
            Spacing = 2,
            VerticalAlignment = VerticalAlignment.Center,
            Children = { Text(title, true), Text(detail) }
        };
        Grid.SetColumn(button, 1);
        var border = new Border
        {
            MinHeight = 68,
            BorderThickness = new Thickness(0, 0, 0, 1),
            Child = new Grid
            {
                ColumnDefinitions = new ColumnDefinitions("*,Auto"),
                ColumnSpacing = 16,
                Children = { text, button }
            }
        };
        border.Bind(Border.BorderBrushProperty, new DynamicResourceExtension(SharedTokenKind.ColorBorder));
        return border;
    }

    private static TextBlock Text(string value, bool title = false)
    {
        var text = new TextBlock
        {
            Text = value,
            FontSize = 13,
            FontWeight = title ? FontWeight.Medium : FontWeight.Normal,
            TextTrimming = TextTrimming.CharacterEllipsis,
            VerticalAlignment = VerticalAlignment.Center
        };
        text.Bind(TextBlock.ForegroundProperty,
            new DynamicResourceExtension(title ? SharedTokenKind.ColorText : SharedTokenKind.ColorTextSecondary));
        return text;
    }
}
