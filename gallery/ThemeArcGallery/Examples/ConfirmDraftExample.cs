using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using AtomUI;
using AtomUI.DesignLanguages.Arc;
using AtomUI.Desktop.Controls;
using AtomUI.Desktop.Controls.Themes.Arc;
using AtomUI.Theme.Resources;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Button = AtomUI.Desktop.Controls.Button;
using ProgressBar = AtomUI.Desktop.Controls.ProgressBar;
using TextBlock = Avalonia.Controls.TextBlock;

namespace ArcDesktopExamples;

/// <summary>Chooses how the inline confirmation accepts the discard action.</summary>
public enum ArcConfirmationMethod
{
    Press,
    Hold,
    Countdown
}

/// <summary>Composes standard Arc buttons around asynchronous discard and undo commands.</summary>
public static class ConfirmDraftExample
{
    private static readonly TimeSpan HoldTime = TimeSpan.FromSeconds(1);
    private static readonly TimeSpan CountdownTime = TimeSpan.FromSeconds(3);

    public static Control Create(Func<ArcConfirmationMethod> method,
        Func<CancellationToken, Task<bool>> discard, Func<CancellationToken, Task<bool>> restore)
    {
        ArgumentNullException.ThrowIfNull(method);
        ArgumentNullException.ThrowIfNull(discard);
        ArgumentNullException.ThrowIfNull(restore);
        var status = new TextBlock();
        AutomationProperties.SetLiveSetting(status, AutomationLiveSetting.Polite);
        var progress = new ProgressBar { Minimum = 0, Maximum = 1, Width = 144, Height = 8, Opacity = 0, IsProgressInfoVisible = false, IsMotionEnabled = false };
        var faces = new ContentControl { MinHeight = 32 };
        var faceEntry = new Transitions
        {
            new DoubleTransition
            {
                Property = Visual.OpacityProperty,
                Duration = ArcMotionPresets.Standard,
                Easing = ArcMotionPresets.CreateEnterEasing()
            }
        };
        var opening = new Button { Content = "Discard draft", Variant = ButtonVariant.Outlined };
        var confirm = new Button { Content = "Discard", Color = ButtonColor.Danger, Variant = ButtonVariant.Solid };
        var cancel = new Button { Content = "Cancel", Variant = ButtonVariant.Text };
        var undo = new Button { Content = "Undo", Variant = ButtonVariant.Outlined };
        var question = new WrapPanel { ItemSpacing = 8, Children = { confirm, cancel } };
        var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(25) };
        var counting = false;
        var confirmMode = ArcConfirmationMethod.Press;
        var started = 0L;
        var seconds = 0;
        var working = false;
        var retrying = false;
        faces.Content = opening;

        var discardAction = new ArcButtonAction(confirm, discard, state =>
        {
            switch (state)
            {
                case ArcButtonActionState.Working:
                    working = true;
                    confirm.Content = "Discarding";
                    cancel.IsEnabled = false;
                    status.Text = "Discarding draft";
                    break;
                case ArcButtonActionState.Succeeded:
                    working = false;
                    cancel.IsEnabled = true;
                    undo.Content = "Undo";
                    Switch(undo, undo, "Draft discarded");
                    break;
                case ArcButtonActionState.Failed:
                    working = false;
                    retrying = true;
                    confirm.Content = "Retry";
                    cancel.IsEnabled = true;
                    status.Text = "Could not discard the draft";
                    break;
                case ArcButtonActionState.Cancelled:
                    working = false;
                    cancel.IsEnabled = true;
                    confirm.Content = retrying ? "Retry" : ConfirmationLabel();
                    status.Text = "Discard cancelled";
                    break;
            }
        }, activateOnClick: false);
        _ = new ArcButtonAction(undo, restore, state =>
        {
            switch (state)
            {
                case ArcButtonActionState.Working:
                    working = true;
                    status.Text = "Restoring draft";
                    break;
                case ArcButtonActionState.Succeeded:
                    working = false;
                    Switch(opening, opening, "Draft restored");
                    break;
                case ArcButtonActionState.Failed:
                    working = false;
                    undo.Content = "Retry undo";
                    status.Text = "Could not restore the draft";
                    break;
                case ArcButtonActionState.Cancelled:
                    working = false;
                    status.Text = "Draft still discarded";
                    break;
            }
        });
        var hold = new ArcButtonHold(confirm, HoldTime, value =>
        {
            progress.Value = value;
            progress.Opacity = AllowsMovement() && value is > 0 and < 1 ? 1 : 0;
            if (value == 0 && ReferenceEquals(faces.Content, question))
            {
                status.Text = "Keep holding to discard";
            }
        }, () => _ = discardAction.ActivateAsync(),
            () => confirmMode == ArcConfirmationMethod.Hold && !working && !retrying);
        opening.Click += (_, _) =>
        {
            hold.Reset();
            confirmMode = method();
            retrying = false;
            confirm.Content = ConfirmationLabel();
            Switch(question, confirm, "Discard this draft?");
        };
        cancel.Click += (_, _) => Cancel();
        faces.KeyDown += (_, args) =>
        {
            if (args.Key != Key.Escape || working || ReferenceEquals(faces.Content, opening))
            {
                return;
            }

            args.Handled = true;
            if (ReferenceEquals(faces.Content, undo))
            {
                Switch(opening, opening, "Draft discarded");
                return;
            }
            Cancel();
        };

        confirm.Click += async (_, _) =>
        {
            if (retrying || confirmMode == ArcConfirmationMethod.Press)
            {
                await discardAction.ActivateAsync();
            }
            else if (confirmMode == ArcConfirmationMethod.Countdown && !counting && !working)
            {
                seconds = (int)CountdownTime.TotalSeconds;
                counting = true;
                started = Stopwatch.GetTimestamp();
                progress.Value = 1;
                status.Text = $"Discarding in {seconds} seconds";
                timer.Start();
                confirm.IsVisible = false;
                cancel.Focus();
            }
        };
        timer.Tick += async (_, _) =>
        {
            var elapsed = Stopwatch.GetElapsedTime(started);
            var remaining = CountdownTime - elapsed;
            if (remaining <= TimeSpan.Zero)
            {
                StopCountdown();
                confirm.IsVisible = true;
                confirm.Focus();
                await discardAction.ActivateAsync();
                return;
            }

            var displayed = (int)Math.Ceiling(remaining.TotalSeconds);
            if (seconds != displayed)
            {
                seconds = displayed;
                status.Text = $"Discarding in {seconds} seconds";
            }
            var animate = AllowsMovement();
            progress.Opacity = animate ? 1 : 0;
            if (animate)
            {
                progress.Value = remaining / CountdownTime;
            }
        };

        var preview = new StackPanel
        {
            Spacing = 10,
            Children = { faces, status, progress }
        };
        progress.HorizontalAlignment = HorizontalAlignment.Left;
        TopLevel? root = null;
        preview.AttachedToVisualTree += (_, _) =>
        {
            root = TopLevel.GetTopLevel(preview);
            root?.AddHandler(InputElement.PointerPressedEvent, OutsidePress, RoutingStrategies.Tunnel,
                handledEventsToo: true);
        };
        preview.DetachedFromVisualTree += (_, _) =>
        {
            root?.RemoveHandler(InputElement.PointerPressedEvent, OutsidePress);
            root = null;
            StopCountdown();
            hold.Cancel();
        };
        faces.GetObservable(ArcMotion.ModeProperty).Subscribe(_ => ApplyMotionPolicy());
        faces.ResourcesChanged += (_, _) => ApplyMotionPolicy();
        return preview;

        string ConfirmationLabel() => confirmMode == ArcConfirmationMethod.Hold ? "Hold to discard" : "Discard";

        void StopCountdown()
        {
            counting = false;
            timer.Stop();
            progress.Opacity = 0;
        }

        void OutsidePress(object? sender, PointerPressedEventArgs args)
        {
            if (!working && ReferenceEquals(faces.Content, question) && args.Source is Visual hit &&
                hit != faces && !faces.IsVisualAncestorOf(hit))
            {
                Cancel();
            }
        }

        void Cancel()
        {
            StopCountdown();
            hold.Cancel();
            confirm.IsVisible = true;
            Switch(opening, opening, "Cancelled");
        }

        void Switch(Control face, Button focus, string announcement)
        {
            faces.Transitions = null;
            var animate = AllowsMovement();
            faces.Opacity = animate ? 0 : 1;
            faces.Content = face;
            status.Text = announcement;
            faces.UpdateLayout();
            focus.Focus();
            if (animate)
            {
                faces.Transitions = faceEntry;
                faces.Opacity = 1;
            }
        }

        bool AllowsMovement()
        {
            var enabled = !faces.TryFindResource(SharedTokenKind.EnableMotion, faces.ActualThemeVariant, out var value)
                          || value is not false;
            return ArcMotion.ResolveMode(faces, enabled) == ArcMotionMode.Standard;
        }

        void ApplyMotionPolicy()
        {
            if (!AllowsMovement())
            {
                faces.Transitions = null;
                faces.Opacity = 1;
                progress.Opacity = 0;
            }
        }
    }
}
