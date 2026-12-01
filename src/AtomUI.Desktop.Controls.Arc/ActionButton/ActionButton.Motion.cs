using System.Diagnostics;
using AtomUI.Animations;
using AtomUI.Controls.Arc;
using AtomUI.Desktop.Controls.Arc.DesignTokens;
using AtomUI.Theme.Resources;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Animation.Easings;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using AvaloniaTextBlock = Avalonia.Controls.TextBlock;

namespace AtomUI.Desktop.Controls.Arc;

public sealed partial class ActionButton
{
    private static readonly Size Unbounded = new(double.PositiveInfinity, double.PositiveInfinity);
    private static readonly LinearEasing Linear = new();

    private Border? _surface;
    private Grid? _labelSlot;
    private AvaloniaTextBlock? _label;
    private AvaloniaTextBlock? _exitingLabel;
    private Border? _arrow;
    private Border? _spinner;
    private RotateTransform? _spinnerRotation;
    private Border? _check;
    private ScaleTransform? _checkReveal;
    private ActionButtonState _presentedState;
    private IDisposable? _finishWidth;
    private IDisposable? _finishLabel;
    private bool _spinFrameRequested;
    private Action<TimeSpan>? _spinFrame;
    private long _spinStarted;
    private TimeSpan _spinPeriod;

    private void AttachPresentation(INameScope names)
    {
        StopLabelMotion();
        UpdateSpinner(TimeSpan.Zero, false);
        ClearCheckReveal();
        _surface = names.Find<Border>("PART_Surface");
        _labelSlot = names.Find<Grid>("PART_LabelSlot");
        _label = names.Find<AvaloniaTextBlock>("PART_Label");
        _exitingLabel = names.Find<AvaloniaTextBlock>("PART_ExitingLabel");
        _arrow = names.Find<Border>("PART_Arrow");
        _spinner = names.Find<Border>("PART_SpinnerLayer");
        _spinnerRotation = names.Find<Shape>("PART_Spinner")?.RenderTransform as RotateTransform;
        _check = names.Find<Border>("PART_Check");
        RefreshPresentation(false);
    }

    private void RefreshPresentation(bool animate)
    {
        var tokens = CaptureMotionTokens();
        var spatial = !IsReducedMotion ? tokens : null;
        var spinnerPeriod = State == ActionButtonState.Pending
            ? Own<TimeSpan>(spatial, ActionButtonTokenKind.SpinnerPeriod)
            : TimeSpan.Zero;
        if (_label is not null)
        {
            AutomationProperties.SetLiveSetting(_label,
                State == ActionButtonState.Idle ? AutomationLiveSetting.Off : AutomationLiveSetting.Polite);
            RefreshLabel(DisplayLabel, animate ? spatial : null);
        }

        if (!animate || _presentedState != State)
        {
            var phaseTokens = animate ? tokens : null;
            UpdateGlyph(_arrow, ActionButtonState.Idle, phaseTokens);
            UpdateGlyph(_spinner, ActionButtonState.Pending, phaseTokens);
            UpdateGlyph(_check, ActionButtonState.Success, phaseTokens);
            UpdateCheck(animate ? spatial : null);
            _presentedState = State;
            if (!animate)
            {
                RefreshPress(false);
            }
        }
        UpdateSpinner(spinnerPeriod, animate && spatial.HasValue);
    }

    private void RefreshLabel(string text, ControlTokenAccessor? tokens)
    {
        if (_label is not { } label || _labelSlot is not { } slot)
        {
            return;
        }

        if (tokens.HasValue && label.Text == text)
        {
            return;
        }

        var previous = label.Text;
        var previousOpacity = label.Opacity;
        var previousTop = label.Bounds.Top + ((label.RenderTransform as TranslateTransform)?.Y ?? 0);
        var width = slot.Bounds.Width;
        StopLabelMotion();
        label.Text = text;
        if (!tokens.HasValue || width <= 0 || previous == text)
        {
            return;
        }

        label.Measure(Unbounded);
        var naturalWidth = label.DesiredSize.Width;
        var morphDuration = Own<TimeSpan>(tokens, ActionButtonTokenKind.WidthMorphDuration);
        if (morphDuration > TimeSpan.Zero && !double.IsFinite(Width) && Math.Abs(width - naturalWidth) > 0.1)
        {
            Tween(slot, WidthProperty, width, naturalWidth, morphDuration,
                Own<Easing>(tokens, ActionButtonTokenKind.SettleEasing));
            _finishWidth = DispatcherTimer.RunOnce(() =>
            {
                slot.Transitions = null;
                slot.ClearValue(WidthProperty);
            }, morphDuration);
        }

        var exitDuration = Own<TimeSpan>(tokens, ActionButtonTokenKind.LabelExitDuration);
        if (_exitingLabel is { } exiting && exitDuration > TimeSpan.Zero)
        {
            exiting.Text = previous;
            Canvas.SetTop(exiting, previousTop);
            exiting.IsVisible = true;
            Tween(exiting, OpacityProperty, previousOpacity, 0, exitDuration,
                Global<Easing>(tokens, SharedTokenKind.StateTransitionEasing));
            _finishLabel = DispatcherTimer.RunOnce(() => ClearExitLabel(exiting), exitDuration);
        }

        var enterDuration = Global<TimeSpan>(tokens, SharedTokenKind.MotionDurationFast);
        var enterEasing = Global<Easing>(tokens, SharedTokenKind.MotionEaseOut);
        Tween(label, OpacityProperty, 0, 1, enterDuration, enterEasing);
        if (label.RenderTransform is TranslateTransform offset)
        {
            Tween(offset, TranslateTransform.YProperty, Own<double>(tokens, ActionButtonTokenKind.LabelRise), 0,
                enterDuration, enterEasing);
        }
    }

    private void StopLabelMotion()
    {
        _finishWidth?.Dispose();
        _finishWidth = null;
        _finishLabel?.Dispose();
        _finishLabel = null;
        if (_labelSlot is { } slot)
        {
            slot.Transitions = null;
            slot.ClearValue(WidthProperty);
        }
        if (_label is { } label)
        {
            label.Transitions = null;
            label.SetCurrentValue(OpacityProperty, 1);
            if (label.RenderTransform is TranslateTransform offset)
            {
                offset.Transitions = null;
                offset.Y = 0;
            }
        }
        if (_exitingLabel is { } exiting)
        {
            ClearExitLabel(exiting);
        }
    }

    private static void ClearExitLabel(AvaloniaTextBlock exiting)
    {
        exiting.Transitions = null;
        exiting.IsVisible = false;
        exiting.Text = null;
    }

    private void UpdateGlyph(Border? glyph, ActionButtonState phase, ControlTokenAccessor? tokens)
    {
        if (glyph is null)
        {
            return;
        }

        var active = phase == State;
        var wasActive = phase == _presentedState;
        var easing = Global<Easing>(tokens, active ? SharedTokenKind.MotionEaseOut : SharedTokenKind.StateTransitionEasing);
        var duration = active != wasActive
            ? Global<TimeSpan>(tokens, IsReducedMotion ? SharedTokenKind.StateTransitionDurationPress : SharedTokenKind.MotionDurationFast)
            : TimeSpan.Zero;
        var opacity = glyph.Opacity;
        glyph.Transitions = duration > TimeSpan.Zero
            ? [new DoubleTransition { Property = OpacityProperty, Duration = duration, Easing = easing ?? Linear }]
            : null;
        glyph.Classes.Set("active-glyph", active);

        var spatial = duration > TimeSpan.Zero && !IsReducedMotion;
        var spatialDuration = spatial ? duration : TimeSpan.Zero;
        if (glyph.RenderTransform is TranslateTransform translation)
        {
            var start = active && opacity < 0.01 ? -Own<double>(tokens, ActionButtonTokenKind.ArrowEnterDistance) : translation.X;
            var end = spatial && !active ? Own<double>(tokens, ActionButtonTokenKind.ArrowExitDistance) : 0;
            Tween(translation, TranslateTransform.XProperty, start, end, spatialDuration, easing);
        }
        if (glyph.RenderTransform is ScaleTransform scale)
        {
            var hiddenScale = Own(tokens, ActionButtonTokenKind.HiddenGlyphScale, 1d);
            var start = active && opacity < 0.01 ? hiddenScale : scale.ScaleX;
            var end = spatial && !active ? hiddenScale : 1;
            var scaleDuration = spatial && active ? Own<TimeSpan>(tokens, ActionButtonTokenKind.SettleDuration) : spatialDuration;
            var scaleEasing = active ? Own<Easing>(tokens, ActionButtonTokenKind.SettleEasing) : easing;
            TweenScale(scale, start, end, scaleDuration, scaleEasing);
        }
        var hiddenBlur = Own<double>(tokens, ActionButtonTokenKind.GlyphBlurRadius);
        var currentBlur = (glyph.Effect as BlurEffect)?.Radius ?? 0;
        var blurStart = active && opacity < 0.01 ? hiddenBlur : currentBlur;
        UpdateGlyphBlur(glyph, blurStart, spatial && !active ? hiddenBlur : 0, spatialDuration, easing);
    }

    private static void UpdateGlyphBlur(Border glyph, double start, double end, TimeSpan duration, Easing? easing)
    {
        if (duration <= TimeSpan.Zero || (start <= 0 && end <= 0))
        {
            glyph.SetCurrentValue(EffectProperty, null);
            return;
        }

        var blur = new BlurEffect();
        glyph.SetCurrentValue(EffectProperty, blur);
        Tween(blur, BlurEffect.RadiusProperty, start, end, duration, easing);
        if (end <= 0)
        {
            blur.PropertyChanged += ClearSettledBlur;
        }

        void ClearSettledBlur(object? sender, AvaloniaPropertyChangedEventArgs change)
        {
            if (change.Property == BlurEffect.RadiusProperty && blur.Radius <= 0.001)
            {
                blur.PropertyChanged -= ClearSettledBlur;
                if (ReferenceEquals(glyph.Effect, blur))
                {
                    glyph.SetCurrentValue(EffectProperty, null);
                }
            }
        }
    }

    private void UpdateCheck(ControlTokenAccessor? tokens)
    {
        ClearCheckReveal();
        var duration = Global<TimeSpan>(tokens, SharedTokenKind.MotionDurationMid);
        if (_check is not { } check || State != ActionButtonState.Success || duration <= TimeSpan.Zero)
        {
            return;
        }

        var size = Own<double>(tokens, ActionButtonTokenKind.GlyphSize);
        var reveal = new ScaleTransform(0, 1);
        _checkReveal = reveal;
        check.SetCurrentValue(ClipProperty, new RectangleGeometry(new Rect(0, 0, size, size)) { Transform = reveal });
        Tween(reveal, ScaleTransform.ScaleXProperty, 0, 1, duration,
            Global<Easing>(tokens, SharedTokenKind.MotionEaseOut),
            Own<TimeSpan>(tokens, ActionButtonTokenKind.CheckDrawDelay));
        reveal.PropertyChanged += ReleaseCompletedClip;

        void ReleaseCompletedClip(object? sender, AvaloniaPropertyChangedEventArgs change)
        {
            if (change.Property == ScaleTransform.ScaleXProperty && reveal.ScaleX >= 1)
            {
                reveal.PropertyChanged -= ReleaseCompletedClip;
                if (ReferenceEquals(_checkReveal, reveal))
                {
                    _checkReveal = null;
                    check.SetCurrentValue(ClipProperty, null);
                }
            }
        }
    }

    private void ClearCheckReveal()
    {
        if (_checkReveal is { } reveal)
        {
            reveal.Transitions = null;
            _check?.SetCurrentValue(ClipProperty, null);
            _checkReveal = null;
        }
    }

    private void RefreshPress(bool animate)
    {
        if (_surface?.RenderTransform is not ScaleTransform scale)
        {
            return;
        }

        var tokens = IsReducedMotion ? null : CaptureMotionTokens();
        var pressed = tokens.HasValue && State != ActionButtonState.Pending && IsPressed && IsEffectivelyEnabled;
        var end = pressed
            ? Own(tokens, Bounds.Width > Own<double>(tokens, ActionButtonTokenKind.WidePressThreshold)
                ? ActionButtonTokenKind.WidePressScale : ActionButtonTokenKind.PressScale, 1d)
            : 1;
        var duration = animate
            ? pressed
                ? Global<TimeSpan>(tokens, SharedTokenKind.StateTransitionDurationPress)
                : Own<TimeSpan>(tokens, ActionButtonTokenKind.SettleDuration)
            : TimeSpan.Zero;
        TweenScale(scale, scale.ScaleX, end, duration,
            pressed ? Global<Easing>(tokens, SharedTokenKind.StateTransitionEasing)
                    : Own<Easing>(tokens, ActionButtonTokenKind.SettleEasing));
    }

    private void UpdateSpinner(TimeSpan period, bool fadeOut)
    {
        if (_spinnerRotation is not { } rotation)
        {
            return;
        }

        if (period > TimeSpan.Zero)
        {
            if (_spinPeriod <= TimeSpan.Zero)
            {
                _spinStarted = Stopwatch.GetTimestamp();
                rotation.Angle = 0;
            }
            _spinPeriod = period;
            RequestSpinFrame();
        }
        else if (!fadeOut || _spinner?.Opacity <= 0.001)
        {
            _spinPeriod = TimeSpan.Zero;
            rotation.Angle = 0;
        }
    }

    private void RequestSpinFrame()
    {
        if (!_spinFrameRequested && TopLevel.GetTopLevel(this) is { } host)
        {
            _spinFrameRequested = true;
            host.RequestAnimationFrame(_spinFrame ??= OnSpinFrame);
        }
    }

    private void OnSpinFrame(TimeSpan _)
    {
        _spinFrameRequested = false;
        if (!this.IsAttachedToVisualTree() || _spinPeriod <= TimeSpan.Zero ||
            _spinnerRotation is not { } rotation)
        {
            return;
        }

        if (State != ActionButtonState.Pending && _spinner?.Opacity <= 0.001)
        {
            UpdateSpinner(TimeSpan.Zero, false);
            return;
        }

        // Continue at the same angular velocity while the outgoing spinner fades.
        var turns = Stopwatch.GetElapsedTime(_spinStarted).TotalSeconds / _spinPeriod.TotalSeconds;
        rotation.Angle = turns % 1 * 360;
        RequestSpinFrame();
    }

    private ControlTokenAccessor? CaptureMotionTokens() =>
        _surface is not null && this.IsAttachedToVisualTree() && IsMotionEnabled && Motion.GetIsEnabled(this)
            ? ControlTokenAccessor.Capture<ActionButton>(this)
            : null;

    private static T Own<T>(ControlTokenAccessor? tokens, ActionButtonTokenKind kind, T fallback = default!) =>
        tokens.HasValue ? tokens.Value.GetOwn<T, ActionButtonTokenKind>(kind) : fallback;

    private static T Global<T>(ControlTokenAccessor? tokens, SharedTokenKind kind) =>
        tokens.HasValue ? tokens.Value.GetEffectiveGlobal<T>(kind) : default!;

    private static void TweenScale(ScaleTransform target, double start, double end, TimeSpan duration, Easing? easing)
    {
        target.Transitions = null;
        target.ScaleX = target.ScaleY = duration > TimeSpan.Zero ? start : end;
        if (start != end && duration > TimeSpan.Zero)
        {
            target.Transitions =
            [
                new DoubleTransition { Property = ScaleTransform.ScaleXProperty, Duration = duration, Easing = easing ?? Linear },
                new DoubleTransition { Property = ScaleTransform.ScaleYProperty, Duration = duration, Easing = easing ?? Linear }
            ];
            target.ScaleX = target.ScaleY = end;
        }
    }

    private static void Tween(Animatable target, StyledProperty<double> property, double start, double end,
        TimeSpan duration, Easing? easing, TimeSpan delay = default)
    {
        target.Transitions = null;
        if (start != end && duration > TimeSpan.Zero)
        {
            target.SetCurrentValue(property, start);
            target.Transitions =
            [
                new DoubleTransition { Property = property, Duration = duration, Delay = delay, Easing = easing ?? Linear }
            ];
        }
        target.SetCurrentValue(property, end);
    }
}
