using AtomUI.Desktop.Controls.Arc.DesignTokens;
using Avalonia.Animation;
using Avalonia.Animation.Easings;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls.Arc;

public sealed partial class ExpandingButtonGroupItem
{
    private Border? _widthHost;
    private Panel? _labelReveal;

    internal void SettleExpansionMotion()
    {
        PseudoClasses.Set(":motion", MotionMode.Enabled);
        PseudoClasses.Set(":spatial", MotionMode.Spatial);
        UpdateExpansionWidth(false);
        UpdateLabelReveal(false);
        SettleMotion();
    }

    private void AttachExpansionPresentation(INameScope scope)
    {
        _widthHost = scope.Find<Border>("PART_WidthHost");
        _labelReveal = scope.Find<Panel>("PART_LabelReveal");
        SettleExpansionMotion();
    }

    private void ReleaseExpansionPresentation()
    {
        StopExpansionMotion();
        _widthHost = null;
        _labelReveal = null;
    }

    private void StopExpansionMotion()
    {
        if (_widthHost is { } host)
        {
            host.Transitions = null;
        }
        if (_labelReveal is { } reveal)
        {
            reveal.Transitions = null;
            if (reveal.RenderTransform is TranslateTransform translation)
            {
                translation.Transitions = null;
            }
            if (reveal.Effect is BlurEffect blur)
            {
                blur.Transitions = null;
            }
        }
    }

    private void UpdateExpansionWidth(bool animate)
    {
        if (_widthHost is not { } host)
        {
            return;
        }

        var canAnimate = animate && MotionMode.Spatial && this.IsAttachedToVisualTree() && host.Bounds.Width > 0;
        if (canAnimate && host.Transitions is null && Group is { } group)
        {
            host.Transitions =
            [
                new DoubleTransition
                {
                    Property = WidthProperty,
                    Duration = group.GetToken<TimeSpan>(ExpandingButtonGroupTokenKind.WidthDuration),
                    Easing = group.GetToken<Easing?>(ExpandingButtonGroupTokenKind.WidthEasing) ?? new LinearEasing()
                }
            ];
        }
        else if (!canAnimate)
        {
            host.Transitions = null;
        }

        var width = IsExpanded ? Math.Max(MinHeight, LabelInset + ExpandedLabelWidth + EndInset) : MinHeight;
        host.Width = width;
    }

    private void UpdateLabelReveal(bool animate)
    {
        if (_labelReveal is not { } reveal)
        {
            return;
        }

        var group = Group;
        var canAnimate = animate && MotionMode.Enabled && this.IsAttachedToVisualTree() && reveal.Bounds.Height > 0;
        var spatial = MotionMode.Spatial && group is not null;
        var duration = group is null ? default : group.GetToken<TimeSpan>(IsExpanded
            ? ExpandingButtonGroupTokenKind.LabelDuration
            : ExpandingButtonGroupTokenKind.LabelExitDuration);
        reveal.Transitions = canAnimate
            ? [new DoubleTransition { Property = OpacityProperty, Duration = duration }]
            : null;

        if (reveal.RenderTransform is TranslateTransform translation)
        {
            translation.Transitions = spatial && canAnimate
                ? [new DoubleTransition { Property = TranslateTransform.XProperty, Duration = duration }]
                : null;
            var hiddenOffset = group?.GetToken<double>(ExpandingButtonGroupTokenKind.LabelHiddenOffset) ?? 0;
            translation.X = spatial && !IsExpanded ? FlowDirection == FlowDirection.RightToLeft ? hiddenOffset : -hiddenOffset : 0;
        }
        if (reveal.Effect is BlurEffect blur)
        {
            blur.Transitions = spatial && canAnimate
                ? [new DoubleTransition { Property = BlurEffect.RadiusProperty, Duration = duration }]
                : null;
            blur.Radius = spatial && !IsExpanded ? group!.GetToken<double>(ExpandingButtonGroupTokenKind.LabelBlur) : 0;
        }
    }
}
