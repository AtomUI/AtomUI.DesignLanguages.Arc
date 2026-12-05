using AtomUI.Animations;
using AtomUI.Controls.Arc;
using AtomUI.Desktop.Controls.Arc.DesignTokens;
using AtomUI.Theme.Resources;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Animation.Easings;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using CopyTextBlock = Avalonia.Controls.TextBlock;
using static AtomUI.Desktop.Controls.Arc.ButtonMotion;

namespace AtomUI.Desktop.Controls.Arc;

public sealed partial class CopyButton
{
    private Border? _surface;
    private Border? _idleGlyph;
    private Border? _copiedGlyph;
    private Border? _failedGlyph;
    private CopyTextBlock? _label;
    private CopyTextBlock? _previousLabel;
    private CopyTextBlock? _announcement;
    private ScaleTransform? _checkReveal;
    private IDisposable? _labelTimer;
    private IDisposable? _checkTimer;
    private ActionButtonState _presentedState;

    private void AttachPresentation(INameScope names)
    {
        _surface = names.Find<Border>("PART_Surface");
        _idleGlyph = names.Find<Border>("PART_IdleGlyph");
        _copiedGlyph = names.Find<Border>("PART_CopiedGlyph");
        _failedGlyph = names.Find<Border>("PART_FailedGlyph");
        _label = names.Find<CopyTextBlock>("PART_Label");
        _previousLabel = names.Find<CopyTextBlock>("PART_PreviousLabel");
        _announcement = names.Find<CopyTextBlock>("PART_Announcement");
        RefreshPresentation(false);
    }

    private void ReleasePresentation()
    {
        StopLabelTransition();
        ClearCheck();
        if (_surface?.RenderTransform is ScaleTransform surfaceScale)
        {
            TweenScale(surfaceScale, 1, 1, TimeSpan.Zero, null);
        }
        ApplyGlyph(_idleGlyph, false, null);
        ApplyGlyph(_copiedGlyph, false, null);
        ApplyGlyph(_failedGlyph, false, null);
        _surface = _idleGlyph = _copiedGlyph = _failedGlyph = null;
        _label = _previousLabel = _announcement = null;
    }

    private void RefreshPresentation(bool animate)
    {
        if (_surface is null)
        {
            return;
        }

        var tokens = animate && !IsReducedMotion ? CaptureMotionTokens() : null;
        RefreshLabel(tokens);
        if (!animate || State != _presentedState)
        {
            ApplyGlyph(_idleGlyph, State == ActionButtonState.Idle, tokens);
            ApplyGlyph(_copiedGlyph, State == ActionButtonState.Success, tokens);
            ApplyGlyph(_failedGlyph, State == ActionButtonState.Failure, tokens);
            _presentedState = State;
        }
        if (!animate || State != ActionButtonState.Success)
        {
            ClearCheck();
        }

        if (!animate)
        {
            RefreshPress(false);
        }
        else
        {
            AnnounceOutcome();
        }
    }

    private void RefreshLabel(ControlTokenAccessor? tokens)
    {
        if (_label is not { } label)
        {
            return;
        }
        var text = DisplayLabel;
        if (tokens.HasValue && label.Text == text)
        {
            return;
        }

        var previous = label.Text;
        var opacity = label.Opacity;
        var position = label.Bounds.Position;
        StopLabelTransition();
        label.Text = text;
        if (IsIconOnly || !tokens.HasValue || string.IsNullOrEmpty(previous) || previous == text || label.Bounds.Width <= 0)
        {
            return;
        }

        var easing = Global<Easing>(tokens.Value, SharedTokenKind.StateTransitionEasing);
        var exit = Own<TimeSpan>(tokens.Value, CopyButtonTokenKind.ExitDuration);
        var enter = Own<TimeSpan>(tokens.Value, CopyButtonTokenKind.LabelEnterDuration);
        var slide = Own<double>(tokens.Value, CopyButtonTokenKind.LabelSlide);
        var delay = Own<TimeSpan>(tokens.Value, CopyButtonTokenKind.LabelEnterDelay);
        if (_previousLabel is { } outgoing && exit > TimeSpan.Zero)
        {
            outgoing.Text = previous;
            Canvas.SetLeft(outgoing, position.X);
            Canvas.SetTop(outgoing, position.Y);
            outgoing.IsVisible = true;
            Tween(outgoing, OpacityProperty, opacity, 0, exit, easing);
            if (outgoing.RenderTransform is TranslateTransform exiting)
            {
                Tween(exiting, TranslateTransform.YProperty, 0, -slide, exit, easing);
            }
            _labelTimer = DispatcherTimer.RunOnce(ClearPreviousLabel, exit);
        }
        Tween(label, OpacityProperty, 0, 1, enter, easing, delay);
        if (label.RenderTransform is TranslateTransform entering)
        {
            Tween(entering, TranslateTransform.YProperty, slide, 0, enter, easing, delay);
        }
    }

    private void StopLabelTransition()
    {
        _labelTimer?.Dispose();
        _labelTimer = null;
        if (_label is { } label)
        {
            ResetLabelLayer(label);
            label.SetCurrentValue(OpacityProperty, 1d);
        }
        ClearPreviousLabel();
    }

    private void ClearPreviousLabel()
    {
        _labelTimer = null;
        if (_previousLabel is { } label)
        {
            ResetLabelLayer(label);
            label.IsVisible = false;
            label.Text = null;
        }
    }

    private static void ResetLabelLayer(CopyTextBlock label)
    {
        label.Transitions = null;
        if (label.RenderTransform is TranslateTransform translation)
        {
            translation.Transitions = null;
            translation.Y = 0;
        }
    }

    private static void ApplyGlyph(Border? glyph, bool active, ControlTokenAccessor? tokens)
    {
        if (glyph is null)
        {
            return;
        }

        var opacity = glyph.Opacity;
        var hiddenScale = tokens.HasValue ? Own<double>(tokens.Value, CopyButtonTokenKind.HiddenGlyphScale) : 1;
        var duration = tokens.HasValue ? Own<TimeSpan>(tokens.Value, CopyButtonTokenKind.ExitDuration) : TimeSpan.Zero;
        var easing = tokens.HasValue ? Global<Easing>(tokens.Value, SharedTokenKind.StateTransitionEasing) : null;
        glyph.Transitions = duration > TimeSpan.Zero
            ? [new DoubleTransition { Property = OpacityProperty, Duration = duration, Easing = easing ?? new LinearEasing() }]
            : null;
        glyph.Classes.Set("active-glyph", active);
        if (glyph.RenderTransform is ScaleTransform scale)
        {
            var start = active && opacity <= 0.01 ? hiddenScale : scale.ScaleX;
            var settle = active && tokens.HasValue ? Own<TimeSpan>(tokens.Value, CopyButtonTokenKind.SettleDuration) : duration;
            var settleEasing = active && tokens.HasValue ? Own<Easing?>(tokens.Value, CopyButtonTokenKind.SettleEasing) : easing;
            TweenScale(scale, start, active ? 1 : hiddenScale, settle, settleEasing);
        }
    }

    private void PlayCheck()
    {
        ClearCheck();
        if (_copiedGlyph is not { } check || IsReducedMotion || CaptureMotionTokens() is not { } tokens)
        {
            return;
        }

        var duration = Own<TimeSpan>(tokens, CopyButtonTokenKind.CheckDrawDuration);
        if (duration <= TimeSpan.Zero)
        {
            return;
        }

        if (check.RenderTransform is ScaleTransform scale)
        {
            TweenScale(scale, Own<double>(tokens, CopyButtonTokenKind.HiddenGlyphScale), 1,
                Own<TimeSpan>(tokens, CopyButtonTokenKind.SettleDuration),
                Own<Easing?>(tokens, CopyButtonTokenKind.SettleEasing));
        }

        var size = Own<double>(tokens, CopyButtonTokenKind.GlyphSize);
        var delay = Own<TimeSpan>(tokens, CopyButtonTokenKind.CheckDrawDelay);
        var reveal = new ScaleTransform(0, 1);
        _checkReveal = reveal;
        check.SetCurrentValue(ClipProperty, new RectangleGeometry(new Rect(0, 0, size, size)) { Transform = reveal });
        Tween(reveal, ScaleTransform.ScaleXProperty, 0, 1, duration,
            Global<Easing>(tokens, SharedTokenKind.StateTransitionEasing), delay);
        _checkTimer = DispatcherTimer.RunOnce(ClearCheck, delay + duration);
    }

    private void ClearCheck()
    {
        _checkTimer?.Dispose();
        _checkTimer = null;
        if (_checkReveal is { } reveal)
        {
            reveal.Transitions = null;
            _copiedGlyph?.SetCurrentValue(ClipProperty, null);
            _checkReveal = null;
        }
    }

    private void RefreshPress(bool animate)
    {
        if (_surface?.RenderTransform is not ScaleTransform scale)
        {
            return;
        }

        var tokens = !IsReducedMotion ? CaptureMotionTokens() : null;
        if (tokens is not { } values)
        {
            TweenScale(scale, 1, 1, TimeSpan.Zero, null);
            return;
        }

        var pressed = IsPressed && IsEffectivelyEnabled;
        var end = pressed ? Own<double>(values, CopyButtonTokenKind.PressScale) : 1;
        var duration = !animate ? TimeSpan.Zero : pressed
            ? Global<TimeSpan>(values, SharedTokenKind.StateTransitionDurationPress)
            : Own<TimeSpan>(values, CopyButtonTokenKind.SettleDuration);
        TweenScale(scale, scale.ScaleX, end, duration, Own<Easing?>(values, CopyButtonTokenKind.SettleEasing));
    }

    private void AnnounceOutcome()
    {
        if (_announcement is not { } announcement)
        {
            return;
        }

        var message = State switch
        {
            ActionButtonState.Success => $"{Label}: {SuccessLabel}",
            ActionButtonState.Failure => $"{Label}: Could not copy",
            _ => null
        };
        ControlAutomationPeer.CreatePeerForElement(announcement);
        announcement.SetCurrentValue(CopyTextBlock.TextProperty,
            message is not null && announcement.Text == message ? message + "\u200B" : message);
    }

    private ControlTokenAccessor? CaptureMotionTokens() =>
        this.IsAttachedToVisualTree() && IsMotionEnabled && Motion.GetIsEnabled(this)
            ? ControlTokenAccessor.Capture<CopyButton>(this)
            : null;

    private static T Own<T>(ControlTokenAccessor tokens, CopyButtonTokenKind kind) =>
        tokens.GetOwn<T, CopyButtonTokenKind>(kind);

    private static T Global<T>(ControlTokenAccessor tokens, SharedTokenKind kind) => tokens.GetEffectiveGlobal<T>(kind);
}
