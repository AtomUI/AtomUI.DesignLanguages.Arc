using AtomUI.Animations;
using AtomUI.Controls.Arc;
using AtomUI.Desktop.Controls.Arc.DesignTokens;
using AtomUI.Theme.Resources;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Animation.Easings;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls.Arc;

public sealed partial class ButtonGroup
{
    private readonly ButtonGroupHighlight _highlightMotion = new();

    private readonly List<Border> _dividers = [];
    private Canvas? _adornments;
    private Border? _highlight;
    private Control? _highlightedSegment;

    internal bool AllowsMotion => IsMotionEnabled && Motion.GetIsEnabled(this);
    internal bool AllowsSpatialMotion => AllowsMotion && !IsReducedMotion;

    internal T GetGroupToken<T>(ButtonGroupTokenKind token) =>
        ControlTokenAccessor.Capture<ButtonGroup>(this).GetOwn<T, ButtonGroupTokenKind>(token);

    /// <inheritdoc />
    protected override Size MeasureOverride(Size availableSize)
    {
        var measured = base.MeasureOverride(availableSize);
        if (_viewport is null || _containers.Count == 0)
        {
            return measured;
        }

        var width = availableSize.Width - BorderThickness.Left - BorderThickness.Right - Padding.Left - Padding.Right;
        var expandedWidth = _menuTrigger is { IsVisible: true } menu ? menu.DesiredSize.Width : 0;
        var anyCollapsible = false;
        foreach (var item in _containers.Keys)
        {
            if (item.IsVisible)
            {
                expandedWidth += item.GetExpandedWidth();
                anyCollapsible |= item.CanCollapse;
            }
        }

        var compact = anyCollapsible && ShouldCollapseLabels(width, expandedWidth);
        if (compact == _isCompact)
        {
            return measured;
        }

        _isCompact = compact;
        PseudoClasses.Set(":compact", compact);
        foreach (var item in _containers.Keys)
        {
            item.SetCompact(compact);
        }

        return base.MeasureOverride(availableSize);
    }

    private IEnumerable<Control> GetSegments()
    {
        if (ItemsPanelRoot is { } panel)
        {
            foreach (var item in panel.Children)
            {
                if (item is ButtonGroupItem && item.IsEffectivelyVisible)
                {
                    yield return item;
                }
            }
        }

        if (_menuTrigger is { IsEffectivelyVisible: true } trigger)
        {
            yield return trigger;
        }
    }

    private void OnGroupLayoutUpdated(object? sender, EventArgs e)
    {
        if (this.IsAttachedToVisualTree())
        {
            UpdateAdornments();
        }
    }

    private void UpdateAdornments()
    {
        if (_adornments is not { } canvas)
        {
            return;
        }

        var active = GetFeedbackTarget();
        UpdateHighlight(active, canvas);
        UpdateDividers(active, canvas);
    }

    private void UpdateHighlight(Control? active, Canvas canvas)
    {
        if (_highlight is not { } highlight)
        {
            return;
        }

        if (active is null || !active.IsEffectivelyVisible || ButtonGroupHighlight.BoundsInCanvas(active, canvas) is not { } bounds ||
            bounds.Width <= 0 || bounds.Height <= 0)
        {
            if (highlight.IsVisible && _highlightedSegment is not null)
            {
                SetHighlightVisibility(highlight, false);
            }
            _highlightedSegment = null;
            return;
        }

        var inset = Math.Clamp(HighlightInset, 0, Math.Min(bounds.Width, bounds.Height) / 2);
        var target = bounds.Deflate(new Thickness(inset));
        var radius = Math.Max(0, CornerRadius.TopLeft - BorderThickness.Left - inset);
        highlight.SetCurrentValue(Border.CornerRadiusProperty, new CornerRadius(radius));
        highlight.SetCurrentValue(Border.BackgroundProperty,
            ReferenceEquals(active, _pressedSegment) ? PressedHighlightBrush : HighlightBrush);
        var keyboardTarget = _hoveredSegment is null && ReferenceEquals(active, _keyboardSegment);
        if (_highlightedSegment is null || !AllowsSpatialMotion || keyboardTarget)
        {
            if (target != _highlightMotion.Destination || _highlightMotion.IsMoving || _highlightedSegment is null)
            {
                _highlightMotion.Snap(target);
            }
        }
        else if (target != _highlightMotion.Destination)
        {
            if (ReferenceEquals(active, _highlightedSegment) && _highlightMotion.IsAtDestination)
            {
                _highlightMotion.Snap(target);
            }
            else
            {
                _highlightMotion.Move(target, GetGroupToken<TimeSpan>(ButtonGroupTokenKind.HighlightMoveDuration),
                    GetGroupToken<Easing?>(ButtonGroupTokenKind.HighlightMoveEasing));
            }
        }

        if (_highlightedSegment is null)
        {
            SetHighlightVisibility(highlight, true);
        }
        _highlightedSegment = active;
    }

    private void UpdateDividers(Control? active, Canvas canvas)
    {
        Control? previous = null;
        var used = 0;
        foreach (var segment in GetSegments())
        {
            if (previous is not null && ButtonGroupHighlight.BoundsInCanvas(segment, canvas) is { } bounds &&
                ButtonGroupHighlight.BoundsInCanvas(previous, canvas) is { } preceding)
            {
                if (used == _dividers.Count)
                {
                    var line = new Border { IsHitTestVisible = false };
                    _dividers.Add(line);
                    canvas.Children.Insert(0, line);
                }

                var divider = _dividers[used++];
                divider.SetCurrentValue(Border.BackgroundProperty, DividerBrush);
                divider.SetCurrentValue(OpacityProperty, ReferenceEquals(active, segment) ||
                    ReferenceEquals(active, previous) ? 0 : Variant == ButtonGroupVariant.Solid ? 0.24 : 1);
                var lineWidth = Math.Max(0, BorderThickness.Left);
                if (Orientation == Orientation.Horizontal)
                {
                    var seam = preceding.Center.X < bounds.Center.X ? bounds.Left : bounds.Right;
                    var inset = Math.Min(DividerInset, bounds.Height / 2);
                    ButtonGroupHighlight.Place(divider, new Rect(seam - lineWidth / 2, bounds.Top + inset, lineWidth, bounds.Height - 2 * inset));
                }
                else
                {
                    var inset = Math.Min(DividerInset, bounds.Width / 2);
                    ButtonGroupHighlight.Place(divider, new Rect(bounds.Left + inset, bounds.Top - lineWidth / 2, bounds.Width - 2 * inset, lineWidth));
                }
            }

            previous = segment;
        }

        while (_dividers.Count > used)
        {
            canvas.Children.Remove(_dividers[^1]);
            _dividers.RemoveAt(_dividers.Count - 1);
        }
    }

    private void SetHighlightVisibility(Border highlight, bool visible)
    {
        highlight.IsVisible = true;
        highlight.Transitions = !AllowsMotion ? null :
            [new DoubleTransition { Property = OpacityProperty,
                Duration = GetGroupToken<TimeSpan>(ButtonGroupTokenKind.FeedbackFadeDuration) }];
        PseudoClasses.Set(":highlight-visible", visible);
        if (!visible)
        {
            _highlightMotion.Stop();
        }
    }

    private void ResetHighlight()
    {
        _highlightMotion.Stop();
        _highlightedSegment = null;
        PseudoClasses.Set(":highlight-visible", false);
        if (_highlight is { } highlight)
        {
            highlight.Transitions = null;
        }
    }

    private void ReleaseAdornments()
    {
        ResetHighlight();
        foreach (var divider in _dividers)
        {
            _adornments?.Children.Remove(divider);
        }
        _dividers.Clear();
        _adornments = null;
        _highlight = null;
        _highlightMotion.Attach(null);
    }

}
