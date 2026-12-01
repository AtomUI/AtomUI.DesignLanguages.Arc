using AtomUI.Controls.Themes.Arc;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Input.Platform;

namespace AtomUI.Desktop.Controls.Themes.Arc;

/// <summary>Creates Arc actions from standard AtomUI desktop buttons.</summary>
public static class ArcActionButtons
{
    /// <summary>Creates an action with a spinner, success feedback, and a retryable failure.</summary>
    public static Button Create(string label, Func<CancellationToken, Task> action, string workingLabel = "Saving",
        string successLabel = "Saved", Action<string>? announce = null)
    {
        ArgumentNullException.ThrowIfNull(action);
        var button = new Button
        {
            Content = label, Color = ButtonColor.Default, Variant = ButtonVariant.Solid,
            IconPlacement = ButtonIconPlacement.End
        };
        var arrow = ArcIcons.Forward();
        var check = ArcIcons.Success();
        _ = new ArcButtonAction(button, async token =>
        {
            await action(token);
            return true;
        }, state =>
        {
            // The action remains the same while the presentation reports progress and outcome.
            AutomationProperties.SetName(button, label);
            button.Content = state switch
            {
                ArcButtonActionState.Working => workingLabel,
                ArcButtonActionState.Succeeded => successLabel,
                _ => label
            };
            button.Icon = state == ArcButtonActionState.Succeeded ? check : arrow;
            announce?.Invoke(state switch
            {
                ArcButtonActionState.Working => workingLabel,
                ArcButtonActionState.Succeeded => successLabel,
                ArcButtonActionState.Failed => "Action failed. Try again.",
                ArcButtonActionState.Cancelled => "Cancelled",
                _ => string.Empty
            });
        }, TimeSpan.FromMilliseconds(2400));
        return button;
    }

    /// <summary>Creates a clipboard action. The default writer uses the button's active desktop window.</summary>
    public static Button CreateCopy(string text, string label = "Copy",
        Func<string, CancellationToken, Task<bool>>? write = null, Action<string>? announce = null)
    {
        ArgumentNullException.ThrowIfNull(text);
        var button = new Button { Color = ButtonColor.Default, Variant = ButtonVariant.Outlined };
        var glyph = new ArcIconMorph(ArcIconMorphKind.Copy);
        button.Icon = glyph.Icon;
        _ = new ArcButtonAction(button, token => write is null ? CopyFromWindowAsync(button, text, token) : write(text, token),
            state =>
            {
                AutomationProperties.SetName(button, label);
                button.Content = state switch
                {
                    ArcButtonActionState.Working => "Copying",
                    ArcButtonActionState.Succeeded => "Copied",
                    ArcButtonActionState.Failed => "Try again",
                    _ => label
                };
                glyph.IsActive = state == ArcButtonActionState.Succeeded;
                announce?.Invoke(state switch
                {
                    ArcButtonActionState.Working => "Copying",
                    ArcButtonActionState.Succeeded => "Copied",
                    ArcButtonActionState.Failed => "Clipboard unavailable",
                    ArcButtonActionState.Cancelled => "Cancelled",
                    _ => string.Empty
                });
            }, TimeSpan.FromMilliseconds(1900));
        return button;
    }

    private static async Task<bool> CopyFromWindowAsync(Button button, string text, CancellationToken cancellation)
    {
        cancellation.ThrowIfCancellationRequested();
        if (TopLevel.GetTopLevel(button)?.Clipboard is not { } clipboard)
        {
            return false;
        }

        await clipboard.SetTextAsync(text);
        cancellation.ThrowIfCancellationRequested();
        return true;
    }
}
