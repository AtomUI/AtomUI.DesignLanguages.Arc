using AtomUI.Controls.Themes.Arc;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;

namespace AtomUI.Desktop.Controls.Themes.Arc;

/// <summary>An action with a collapsed icon and a label revealed by the command group.</summary>
public sealed record ArcExpandingCommand(
    Button Button, string Label, string ResultLabel, Func<CancellationToken, Task<bool>> ExecuteAsync);

/// <summary>Uses the standard Arc button label slot for one expanded command and its receipt.</summary>
public static class ArcExpandingCommandGroup
{
    public static Control Create(params ArcExpandingCommand[] commands)
    {
        ArgumentNullException.ThrowIfNull(commands);
        if (commands.Length == 0 || commands.Select(item => item.Button).Distinct().Count() != commands.Length)
        {
            throw new ArgumentException("Supply at least one command and a different button for each command.", nameof(commands));
        }
        var status = new Avalonia.Controls.TextBlock { Height = 0 };
        AutomationProperties.SetLiveSetting(status, AutomationLiveSetting.Polite);
        var group = ArcCommandGroup.Create(commands.Select(item => (Control)item.Button).ToArray());
        group.HorizontalAlignment = HorizontalAlignment.Left;
        var states = new Dictionary<ArcExpandingCommand, ArcButtonActionState>();
        ArcExpandingCommand? hovered = null;
        ArcExpandingCommand? focused = null;
        ArcExpandingCommand? receipt = null;

        foreach (var command in commands)
        {
            var button = command.Button;
            var original = button.Icon;
            var success = ArcIcons.Success();
            AutomationProperties.SetName(button, command.Label);
            button.PointerEntered += (_, args) =>
            {
                if (args.Pointer.Type == PointerType.Mouse)
                {
                    hovered = command;
                    UpdateLabels();
                }
            };
            button.PointerExited += (_, _) =>
            {
                if (hovered == command)
                {
                    hovered = null;
                    UpdateLabels();
                }
            };
            button.GotFocus += (_, args) =>
            {
                if (args.NavigationMethod != NavigationMethod.Pointer)
                {
                    focused = command;
                    UpdateLabels();
                }
            };
            button.LostFocus += (_, _) =>
            {
                if (focused == command)
                {
                    focused = null;
                    UpdateLabels();
                }
            };
            _ = new ArcButtonAction(button, command.ExecuteAsync, state =>
            {
                states[command] = state;
                if (state == ArcButtonActionState.Succeeded)
                {
                    receipt = command;
                    status.Text = command.ResultLabel;
                }
                else if (state == ArcButtonActionState.Ready && receipt == command)
                {
                    receipt = null;
                    status.Text = null;
                }
                else if (state == ArcButtonActionState.Failed)
                {
                    status.Text = $"Could not complete {command.Label}";
                }
                button.Icon = state == ArcButtonActionState.Succeeded ? success : original;
                UpdateLabels();
            }, TimeSpan.FromMilliseconds(1400));
        }
        return new StackPanel { Spacing = 8, Children = { group, status } };

        void UpdateLabels()
        {
            var expanded = hovered ?? focused ?? receipt ?? commands[0];
            status.Height = string.IsNullOrEmpty(status.Text) || expanded == receipt ? 0 : double.NaN;
            foreach (var item in commands)
            {
                var label = item != expanded ? string.Empty :
                    states.TryGetValue(item, out var state) && state == ArcButtonActionState.Succeeded
                        ? item.ResultLabel : item.Label;
                if (!Equals(item.Button.Content, label))
                {
                    item.Button.Content = label;
                }
            }
        }
    }
}
