using System.Diagnostics;
using AtomUI.Animations;
using AtomUI.Controls;
using AtomUI.Controls.Arc;
using AtomUI.Desktop.Controls.Arc.DesignTokens;
using AtomUI.Theme.Resources;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Animation.Easings;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using SwapTextBlock = Avalonia.Controls.TextBlock;
using static AtomUI.Desktop.Controls.Arc.ButtonMotion;

namespace AtomUI.Desktop.Controls.Arc;

public sealed partial class ActionSwap
{
    private static readonly Size Unbounded = new(double.PositiveInfinity, double.PositiveInfinity);
    private Border? _surface;
    private StackPanel? _contentRow;
    private Border? _currentLayer;
    private Border? _previousLayer;
    private Border? _failedLayer;
    private Border? _spinnerLayer;
    private IconPresenter? _currentIcon;
    private IconPresenter? _previousIcon;
    private SwapTextBlock? _announcement;
    private RotateTransform? _spinnerRotation;
    private long _spinStarted;
    private bool _spinRequested;
    private IDisposable? _retireIcon;
    private IDisposable? _retireWipe;
    private ScaleTransform? _wipeScale;

    private bool AllowsSpatialMotion => this.IsAttachedToVisualTree() && IsMotionEnabled && !IsReducedMotion && Motion.GetIsEnabled(this);

    private void AttachPresentation(INameScope scope)
    {
        _surface = scope.Find<Border>("PART_Surface");
        _contentRow = scope.Find<StackPanel>("PART_ContentRow");
        _currentLayer = scope.Find<Border>("PART_CurrentLayer");
        _previousLayer = scope.Find<Border>("PART_PreviousLayer");
        _failedLayer = scope.Find<Border>("PART_FailedLayer");
        _spinnerLayer = scope.Find<Border>("PART_SpinnerLayer");
        _currentIcon = scope.Find<IconPresenter>("PART_CurrentIcon");
        _previousIcon = scope.Find<IconPresenter>("PART_PreviousIcon");
        _announcement = scope.Find<SwapTextBlock>("PART_Announcement");
        _spinnerRotation = scope.Find<Avalonia.Controls.Shapes.Arc>("PART_SpinnerArc")?.RenderTransform as RotateTransform;
        _lettersPanel = scope.Find<StackPanel>("PART_Letters");
        _outgoingLetters = scope.Find<Canvas>("PART_PreviousLetters");
        RefreshPresentation(false);
    }

    private void ReleasePresentation()
    {
        ClearLetters();
        ClearPreviousIcon();
        ClearWipe();
        if (_currentIcon is { } icon)
        {
            icon.Icon = null;
        }
        _surface = _currentLayer = _previousLayer = _failedLayer = _spinnerLayer = null;
        _currentIcon = _previousIcon = null;
        _contentRow = _lettersPanel = null;
        _outgoingLetters = null;
        _announcement = null;
        _spinnerRotation = null;
    }

    private void RefreshPresentation(bool animate)
    {
        if (_surface is null)
        {
            return;
        }

        var spatial = AllowsSpatialMotion;
        PseudoClasses.Set(":spatial", spatial);
        var tone = Phase == ActionButtonState.Failure ? ActionSwapTone.Danger : ActiveState?.Tone ?? ActionSwapTone.Neutral;
        var nextIcon = Phase == ActionButtonState.Idle ? ActiveState?.Icon : null;
        var previousBrush = _currentIcon?.IconBrush ?? EffectiveGlyphBrush;
        UpdateIcon(nextIcon, previousBrush, animate && spatial);
        SetCurrentValue(EffectiveToneProperty, tone);
        PseudoClasses.Set(":has-glyph", nextIcon is not null || Phase != ActionButtonState.Idle);
        PseudoClasses.Set(":has-label", DisplayLabel.Length > 0);
        UpdateLetters(DisplayLabel, animate && spatial);
        UpdateSurfaceWidth(animate);
        if (!animate || Phase == ActionButtonState.Pending)
        {
            RefreshPress(false);
        }
        UpdateSpinner();
        Announce();
    }

    private void UpdateSurfaceWidth(bool animate)
    {
        if (_surface is not { } surface || _contentRow is not { } row)
        {
            return;
        }

        var labelWidth = 0d;
        if (_lettersPanel is { } letters)
        {
            foreach (var letter in letters.Children)
            {
                letter.Measure(Unbounded);
                labelWidth += letter.DesiredSize.Width;
            }
        }

        var hasGlyph = Phase != ActionButtonState.Idle || ActiveState?.Icon is not null;
        var glyphWidth = hasGlyph ? Token<double>(ActionSwapTokenKind.GlyphSize) : 0;
        var gap = hasGlyph && labelWidth > 0 ? row.Spacing : 0;
        var border = BorderThickness.Left + BorderThickness.Right;
        var padding = Padding.Left + Padding.Right;
        var folded = Phase == ActionButtonState.Pending && DisplayLabel.Length == 0;
        var width = folded ? MinHeight : Math.Max(MinHeight, glyphWidth + gap + labelWidth + border + padding);
        var spatial = animate && AllowsSpatialMotion && surface.Bounds.Width > 0;
        if (spatial && surface.Transitions is null)
        {
            surface.Transitions =
            [
                new DoubleTransition
                {
                    Property = WidthProperty,
                    Duration = Token<TimeSpan>(ActionSwapTokenKind.MorphDuration),
                    Easing = Token<Easing?>(ActionSwapTokenKind.SettleEasing) ?? new LinearEasing()
                }
            ];
        }
        else if (!spatial)
        {
            surface.Transitions = null;
        }

        surface.Width = width;
    }

    private void UpdateIcon(PathIcon? next, IBrush? previousBrush, bool animate)
    {
        ClearPreviousIcon();
        ClearWipe();
        if (_currentIcon is not { } current)
        {
            return;
        }

        var duration = animate ? Token<TimeSpan>(ActionSwapTokenKind.LabelExitDuration) : TimeSpan.Zero;
        var easing = Token<Easing?>(ActionSwapTokenKind.SettleEasing);
        var changed = !ReferenceEquals(current.Icon, next);
        if (changed)
        {
            var old = current.Icon;
            current.Icon = null;
            if (old is not null && _previousIcon is { } previous && _previousLayer is { } layer && duration > TimeSpan.Zero)
            {
                previous.SetCurrentValue(IconPresenter.IconBrushProperty, previousBrush);
                previous.Icon = old;
                layer.IsVisible = true;
                Tween(layer, OpacityProperty, 1, 0, duration, easing);
                if (layer.RenderTransform is ScaleTransform scale)
                {
                    TweenScale(scale, 1, 0.5, duration, easing);
                }
                _retireIcon = DispatcherTimer.RunOnce(ClearPreviousIcon, duration);
            }
            current.Icon = next;
            if (animate && _currentLayer is { } incoming)
            {
                incoming.IsVisible = false;
            }
        }

        SetLayerVisible(_currentLayer, next is not null, changed && animate);
        SetLayerVisible(_failedLayer, Phase == ActionButtonState.Failure, animate);
        SetLayerVisible(_spinnerLayer, Phase == ActionButtonState.Pending, animate);
        if (changed && next is not null && ActiveState?.Tone == ActionSwapTone.Success && animate)
        {
            PlayWipe();
        }
    }

    private void SetLayerVisible(Border? layer, bool visible, bool animate)
    {
        if (layer is null || (layer.IsVisible == visible && !visible))
        {
            return;
        }

        var entering = visible && !layer.IsVisible;
        layer.IsVisible = visible;
        if (entering && animate)
        {
            var easing = Token<Easing?>(ActionSwapTokenKind.SettleEasing);
            var duration = Token<TimeSpan>(ActionSwapTokenKind.LabelEnterDuration);
            Tween(layer, OpacityProperty, 0, 1, duration, easing);
            if (layer.RenderTransform is ScaleTransform scale)
            {
                TweenScale(scale, 0.5, 1, duration, easing);
            }
        }
        else if (visible && !animate)
        {
            Tween(layer, OpacityProperty, 1, 1, TimeSpan.Zero, null);
            if (layer.RenderTransform is ScaleTransform scale)
            {
                TweenScale(scale, 1, 1, TimeSpan.Zero, null);
            }
        }
    }

    private void ClearPreviousIcon()
    {
        _retireIcon?.Dispose();
        _retireIcon = null;
        if (_previousIcon is { } previous)
        {
            previous.Icon = null;
            previous.ClearValue(IconPresenter.IconBrushProperty);
        }
        if (_previousLayer is { } layer)
        {
            layer.Transitions = null;
            layer.IsVisible = false;
        }
    }

    private void PlayWipe()
    {
        if (_currentLayer is not { } layer)
        {
            return;
        }
        var size = Token<double>(ActionSwapTokenKind.GlyphSize);
        var duration = Token<TimeSpan>(ActionSwapTokenKind.WipeDuration);
        var delay = Token<TimeSpan>(ActionSwapTokenKind.WipeDelay);
        var scale = new ScaleTransform(0, 1);
        _wipeScale = scale;
        layer.SetCurrentValue(ClipProperty, new RectangleGeometry(new Rect(0, 0, size, size)) { Transform = scale });
        Tween(scale, ScaleTransform.ScaleXProperty, 0, 1, duration,
            Token<Easing?>(ActionSwapTokenKind.SettleEasing), delay);
        _retireWipe = DispatcherTimer.RunOnce(ClearWipe, delay + duration);
    }

    private void ClearWipe()
    {
        _retireWipe?.Dispose();
        _retireWipe = null;
        if (_wipeScale is { } scale)
        {
            scale.Transitions = null;
            _currentLayer?.SetCurrentValue(ClipProperty, null);
            _wipeScale = null;
        }
    }

    private void RefreshPress(bool animate)
    {
        if (_surface?.RenderTransform is not ScaleTransform scale)
        {
            return;
        }

        var spatial = AllowsSpatialMotion;
        var pressed = spatial && IsPressed && IsEffectivelyEnabled && Phase != ActionButtonState.Pending;
        var pressScale = Token<double>(Bounds.Width > 220 ? ActionSwapTokenKind.WidePressScale : ActionSwapTokenKind.PressScale);
        var duration = !animate || !spatial ? TimeSpan.Zero :
            Token<TimeSpan>(pressed ? ActionSwapTokenKind.PressDuration : ActionSwapTokenKind.ReleaseDuration);
        TweenScale(scale, scale.ScaleX, pressed ? pressScale : 1, duration, Token<Easing?>(ActionSwapTokenKind.SettleEasing));
    }

    private void UpdateSpinner()
    {
        if (_spinnerRotation is not { } spinner)
        {
            return;
        }
        if (Phase == ActionButtonState.Pending && AllowsSpatialMotion)
        {
            if (!_spinRequested && TopLevel.GetTopLevel(this) is { } top)
            {
                _spinStarted = Stopwatch.GetTimestamp();
                _spinRequested = true;
                top.RequestAnimationFrame(Spin);
            }
        }
        else
        {
            spinner.Angle = 0;
        }
    }

    private void Spin(TimeSpan _)
    {
        if (Phase != ActionButtonState.Pending || !AllowsSpatialMotion ||
            _spinnerRotation is not { } spinner || TopLevel.GetTopLevel(this) is not { } top)
        {
            _spinRequested = false;
            return;
        }

        var period = Token<TimeSpan>(ActionSwapTokenKind.SpinnerPeriod);
        if (period <= TimeSpan.Zero)
        {
            _spinRequested = false;
            return;
        }
        spinner.Angle = Stopwatch.GetElapsedTime(_spinStarted).TotalMilliseconds % period.TotalMilliseconds / period.TotalMilliseconds * 360;
        top.RequestAnimationFrame(Spin);
    }

    private void Announce()
    {
        if (_announcement is not { } announcement)
        {
            return;
        }

        var text = Phase == ActionButtonState.Pending && DisplayLabel.Length == 0 ? "Working" : DisplayLabel;
        ControlAutomationPeer.CreatePeerForElement(announcement);
        announcement.Text = text;
    }

    private T Token<T>(ActionSwapTokenKind kind) =>
        ControlTokenAccessor.Capture<ActionSwap>(this).GetOwn<T, ActionSwapTokenKind>(kind);
}
