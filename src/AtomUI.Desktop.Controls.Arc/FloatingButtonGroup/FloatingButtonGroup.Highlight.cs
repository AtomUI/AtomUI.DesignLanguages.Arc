using AtomUI.Desktop.Controls.Arc.DesignTokens;
using Avalonia.Animation;
using Avalonia.Animation.Easings;
using Avalonia.Controls;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Arc;

public sealed partial class FloatingButtonGroup
{
    private readonly ButtonGroupHighlight _highlightMotion = new();
    private Canvas? _highlightLayer;
    private Border? _highlight;
    private FloatingButtonGroupItem? _highlightedItem;

    private void UpdateHighlight()
    {
        if (_highlightLayer is not { } layer || _highlight is not { } highlight)
        {
            return;
        }

        var target = IsAvailable(_pressedItem) ? _pressedItem :
            IsAvailable(_hoveredItem) ? _hoveredItem :
            IsAvailable(_keyboardItem) && _keyboardItem!.IsKeyboardFocusWithin ? _keyboardItem : null;
        if (target is null || ButtonGroupHighlight.BoundsInCanvas(target, layer) is not { Width: > 0, Height: > 0 } bounds)
        {
            if (_highlightedItem is not null)
            {
                SetHighlightedItem(null);
                _highlightMotion.Stop();
                PseudoClasses.Set(":highlight-visible", false);
                PseudoClasses.Set(":highlight-pressed", false);
            }
            return;
        }

        var pressed = _pressedItem == target || _keyboardItem == target && _pressedKey is not null;
        PseudoClasses.Set(":highlight-pressed", pressed);
        var appearing = _highlightedItem is null;
        if (appearing || !AllowsSpatialMotion)
        {
            if (appearing || _highlightMotion.Destination != bounds || _highlightMotion.IsMoving)
            {
                _highlightMotion.Snap(bounds);
            }
        }
        else if (bounds != _highlightMotion.Destination)
        {
            if (target == _highlightedItem && _highlightMotion.IsAtDestination)
            {
                _highlightMotion.Snap(bounds);
            }
            else
            {
                _highlightMotion.Move(bounds, GetGroupToken<TimeSpan>(FloatingButtonGroupTokenKind.HighlightMoveDuration),
                    GetGroupToken<Easing?>(FloatingButtonGroupTokenKind.MotionEasing));
            }
        }

        if (highlight.RenderTransform is ScaleTransform scale)
        {
            if (appearing && AllowsSpatialMotion)
            {
                scale.Transitions = null;
                scale.ScaleX = scale.ScaleY = GetGroupToken<double>(FloatingButtonGroupTokenKind.EnterScale);
                ConfigureScaleMotion(scale);
            }
            scale.ScaleX = scale.ScaleY = AllowsSpatialMotion && pressed
                ? GetGroupToken<double>(FloatingButtonGroupTokenKind.PressScale)
                : 1;
        }
        SetHighlightedItem(target);
        PseudoClasses.Set(":highlight-visible", true);
    }

    private void SetHighlightedItem(FloatingButtonGroupItem? target)
    {
        if (_highlightedItem != target)
        {
            _highlightedItem?.SetFeedbackActive(false);
            _highlightedItem = target;
            target?.SetFeedbackActive(true);
        }
    }

    private void ConfigureHighlightMotion()
    {
        if (_highlight is not { } highlight)
        {
            return;
        }

        highlight.Transitions = AllowsMotion
            ? [new DoubleTransition
            {
                Property = OpacityProperty, Duration = GetGroupToken<TimeSpan>(FloatingButtonGroupTokenKind.FeedbackFadeDuration)
            }]
            : null;
        if (highlight.RenderTransform is ScaleTransform scale)
        {
            ConfigureScaleMotion(scale);
        }
    }

    private void ConfigureScaleMotion(ScaleTransform scale)
    {
        var duration = GetGroupToken<TimeSpan>(FloatingButtonGroupTokenKind.PressDuration);
        var easing = GetGroupToken<Easing?>(FloatingButtonGroupTokenKind.MotionEasing) ?? new LinearEasing();
        scale.Transitions = AllowsSpatialMotion
            ?
            [
                new DoubleTransition { Property = ScaleTransform.ScaleXProperty, Duration = duration, Easing = easing },
                new DoubleTransition { Property = ScaleTransform.ScaleYProperty, Duration = duration, Easing = easing }
            ]
            : null;
    }

    private void ResetHighlight()
    {
        _highlightMotion.Stop();
        SetHighlightedItem(null);
        if (_highlight is { } highlight)
        {
            highlight.Transitions = null;
            if (highlight.RenderTransform is ScaleTransform scale)
            {
                scale.Transitions = null;
            }
        }
        PseudoClasses.Set(":highlight-visible", false);
        PseudoClasses.Set(":highlight-pressed", false);
    }
}
