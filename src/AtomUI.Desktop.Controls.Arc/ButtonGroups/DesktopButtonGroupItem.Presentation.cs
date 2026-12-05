using System.Globalization;
using AtomUI.Utils;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Animation.Easings;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Media;
using Avalonia.Media.TextFormatting;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls.Arc;

public abstract partial class DesktopButtonGroupItem
{
    private Panel? _labelSlot;
    private ContentPresenter? _contentPresenter;
    private ContentPresenter? _previousLabel;
    private ContentPresenter? _iconPresenter;
    private StackPanel? _pressContent;
    private ScaleTransform? _pressScale;
    private IDisposable? _widthTimer;
    private IDisposable? _fadeTimer;
    private double _expandedLabelWidth;
    private bool _animatingLabelLayers;

    internal double ExpandedLabelWidth => _expandedLabelWidth;
    internal virtual string? AdditionalMeasuredLabel => null;

    internal virtual void OnLabelMetricsChanged() { }

    private void AttachPresentation(INameScope scope)
    {
        _labelSlot = scope.Find<Panel>("PART_LabelSlot");
        _contentPresenter = scope.Find<ContentPresenter>("PART_Content");
        _previousLabel = scope.Find<ContentPresenter>("PART_PreviousLabel");
        _iconPresenter = scope.Find<ContentPresenter>("PART_Icon");
        var pressContent = scope.Find<Control>("PART_PressContent");
        _pressContent = pressContent as StackPanel;
        _pressScale = pressContent?.RenderTransform as ScaleTransform;
    }

    private void ReleasePresentation()
    {
        StopLabelMotion();
        if (_pressScale is { } scale)
        {
            scale.Transitions = null;
            scale.ScaleX = scale.ScaleY = 1;
        }
        _labelSlot = null;
        _contentPresenter = _previousLabel = _iconPresenter = null;
        _pressScale = null;
        _pressContent = null;
    }

    private void UpdateLabelWidth(bool animate, string? oldLabel = null)
    {
        var previousWidth = _expandedLabelWidth;
        var previousPresentation = _labelSlot?.Bounds.Width ?? previousWidth;
        var previousLabelPosition = _labelSlot is { } labelSlot
            ? _contentPresenter?.TranslatePoint(default, labelSlot) ?? default
            : default;
        var nextWidth = Content is null ? Math.Max(MeasureLabel(Label), MeasureLabel(AdditionalMeasuredLabel)) : 0;
        if (Content is null && ReservedLabels is { } reserved)
        {
            foreach (var label in reserved)
            {
                nextWidth = Math.Max(nextWidth, MeasureLabel(label));
            }
        }
        _expandedLabelWidth = nextWidth;
        if (!MathUtils.AreClose(nextWidth, previousWidth))
        {
            OnLabelMetricsChanged();
        }
        StopLabelMotion();
        if (_labelSlot is not { } slot)
        {
            return;
        }

        var (motionEnabled, spatialMotion) = MotionMode;
        var animateLabel = animate && ShowContent && Content is null && this.IsAttachedToVisualTree();
        if (animateLabel && spatialMotion && previousPresentation > 0 &&
            Math.Abs(nextWidth - previousWidth) > 0.01)
        {
            var (_, duration, easing, _, _) = LabelMotion;
            if (duration > TimeSpan.Zero)
            {
                slot.Width = previousPresentation;
                slot.Transitions =
                [
                    new DoubleTransition
                    {
                        Property = WidthProperty, Duration = duration,
                        Easing = easing ?? new LinearEasing()
                    }
                ];
                slot.Width = GetReservedSlotWidth(slot);
                _widthTimer = DispatcherTimer.RunOnce(() => SettleLabelWidth(slot), duration);
            }
        }
        if (_widthTimer is null)
        {
            SettleLabelWidth(slot);
        }
        if (animateLabel && motionEnabled && !string.IsNullOrEmpty(oldLabel))
        {
            var (fade, _, _, rise, blur) = LabelMotion;
            CrossFadeLabel(oldLabel, previousLabelPosition, fade, spatialMotion ? rise : 0, spatialMotion ? blur : 0);
        }
        InvalidateMeasure();
    }

    private double MeasureLabel(string? label)
    {
        if (string.IsNullOrEmpty(label))
        {
            return 0;
        }

        var typeface = new Typeface(FontFamily, FontStyle, FontWeight, FontStretch);
        if (LetterSpacing == 0)
        {
            return new FormattedText(label, CultureInfo.CurrentUICulture, FlowDirection, typeface, FontSize, Foreground)
                .WidthIncludingTrailingWhitespace;
        }

        using var layout = new TextLayout(label, typeface, FontSize, Foreground,
            flowDirection: FlowDirection, letterSpacing: LetterSpacing);
        return layout.WidthIncludingTrailingWhitespace;
    }

    internal void SettleMotion()
    {
        UpdateLabelWidth(false);
        UpdatePress();
    }

    private double GetIconExtent()
    {
        if (Icon is null || _iconPresenter is not { } icon)
        {
            return 0;
        }

        var width = double.IsNaN(icon.Width) ? icon.DesiredSize.Width : icon.Width;
        return width + (_pressContent?.Spacing ?? 0);
    }

    private double GetReservedSlotWidth(Panel slot) =>
        _expandedLabelWidth + (_iconPresenter is { } icon && slot.IsVisualAncestorOf(icon) ? GetIconExtent() : 0);

    private void CrossFadeLabel(string oldLabel, Point position, TimeSpan duration, double rise, double blur)
    {
        if (_previousLabel is not { } previous || _contentPresenter is not { } current)
        {
            return;
        }
        previous.Content = oldLabel;
        if (previous.GetVisualParent() is Canvas)
        {
            Canvas.SetLeft(previous, position.X);
            Canvas.SetTop(previous, position.Y);
        }
        previous.IsVisible = true;
        var currentOpacity = current.Opacity;
        previous.SetCurrentValue(OpacityProperty, currentOpacity);
        current.SetCurrentValue(OpacityProperty, 0d);
        previous.Transitions = [new DoubleTransition { Property = OpacityProperty, Duration = duration }];
        current.Transitions = [new DoubleTransition { Property = OpacityProperty, Duration = duration }];
        previous.SetCurrentValue(OpacityProperty, 0d);
        current.SetCurrentValue(OpacityProperty, currentOpacity);
        _animatingLabelLayers = !MathUtils.AreClose(rise, 0) || !MathUtils.AreClose(blur, 0);
        if (_animatingLabelLayers)
        {
            AnimateLabelLayer(previous, duration, 0, -rise, 0, blur);
            AnimateLabelLayer(current, duration, rise, 0, blur, 0);
        }
        _fadeTimer = DispatcherTimer.RunOnce(ClearLabelFade, duration);
    }

    private static void AnimateLabelLayer(
        ContentPresenter label, TimeSpan duration, double startY, double endY, double startBlur, double endBlur)
    {
        if (!MathUtils.AreClose(startY, endY) && label.RenderTransform is TranslateTransform translation)
        {
            translation.Y = startY;
            translation.Transitions = [new DoubleTransition { Property = TranslateTransform.YProperty, Duration = duration }];
            translation.Y = endY;
        }
        if (!MathUtils.AreClose(startBlur, endBlur) && label.Effect is BlurEffect effect)
        {
            effect.Radius = startBlur;
            effect.Transitions = [new DoubleTransition { Property = BlurEffect.RadiusProperty, Duration = duration }];
            effect.Radius = endBlur;
        }
    }

    private static void ClearLabelLayer(ContentPresenter label)
    {
        if (label.RenderTransform is TranslateTransform { Transitions: not null } translation)
        {
            translation.Transitions = null;
            translation.Y = 0;
        }
        if (label.Effect is BlurEffect { Transitions: not null } effect)
        {
            effect.Transitions = null;
            effect.Radius = 0;
        }
    }

    private void SettleLabelWidth(Panel slot)
    {
        _widthTimer?.Dispose();
        _widthTimer = null;
        slot.Transitions = null;
        slot.ClearValue(WidthProperty);
        slot.MinWidth = ShowContent && Content is null ? GetReservedSlotWidth(slot) : 0;
    }

    private void ClearLabelFade()
    {
        var wasFading = _fadeTimer is not null;
        _fadeTimer?.Dispose();
        _fadeTimer = null;
        if (_previousLabel is { } previous)
        {
            previous.Transitions = null;
            if (_animatingLabelLayers)
            {
                ClearLabelLayer(previous);
            }
            previous.IsVisible = false;
            previous.Content = null;
        }
        if (wasFading && _contentPresenter is { } current)
        {
            current.Transitions = null;
            if (_animatingLabelLayers)
            {
                ClearLabelLayer(current);
            }
        }
        _animatingLabelLayers = false;
    }

    private void StopLabelMotion()
    {
        if (_labelSlot is { } slot)
        {
            SettleLabelWidth(slot);
            slot.MinWidth = 0;
        }
        ClearLabelFade();
    }

    private void UpdatePress()
    {
        if (_pressScale is not { } scale)
        {
            return;
        }
        var standard = MotionMode.Spatial;
        var pressed = IsPressed && IsActionEnabled && IsEffectivelyEnabled;
        var (duration, easing, pressedScale) = PressMotion;
        scale.Transitions = standard && !pressed
            ?
            [
                new DoubleTransition
                {
                    Property = ScaleTransform.ScaleXProperty, Duration = duration, Easing = easing ?? new LinearEasing()
                },
                new DoubleTransition
                {
                    Property = ScaleTransform.ScaleYProperty, Duration = duration, Easing = easing ?? new LinearEasing()
                }
            ]
            : null;
        scale.ScaleX = scale.ScaleY = standard && pressed
            ? pressedScale
            : 1;
    }
}
