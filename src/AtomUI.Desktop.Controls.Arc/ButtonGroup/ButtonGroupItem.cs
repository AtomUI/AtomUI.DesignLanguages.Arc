using AtomUI.Desktop.Controls.Arc.DesignTokens;
using Avalonia.Animation.Easings;

namespace AtomUI.Desktop.Controls.Arc;

/// <summary>A desktop button or link presented as a segment of a ButtonGroup.</summary>
public sealed partial class ButtonGroupItem : DesktopButtonGroupItem
{
    internal ButtonGroup? Group { get; set; }

    internal override (bool Enabled, bool Spatial) MotionMode =>
        Group is { } group ? (group.AllowsMotion, group.AllowsSpatialMotion) : default;

    internal override (TimeSpan Fade, TimeSpan Width, Easing? WidthEasing, double Rise, double Blur) LabelMotion =>
        Group is { } group
            ? (group.GetGroupToken<TimeSpan>(ButtonGroupTokenKind.FeedbackFadeDuration),
                group.GetGroupToken<TimeSpan>(ButtonGroupTokenKind.LabelMorphDuration),
                group.GetGroupToken<Easing?>(ButtonGroupTokenKind.LabelMorphEasing), 0, 0)
            : default;

    internal override (TimeSpan Duration, Easing? Easing, double Scale) PressMotion =>
        Group is { } group
            ? (group.GetGroupToken<TimeSpan>(ButtonGroupTokenKind.PressReleaseDuration),
                group.GetGroupToken<Easing?>(ButtonGroupTokenKind.HighlightMoveEasing),
                group.GetGroupToken<double>(ShowsOnlyIcon ? ButtonGroupTokenKind.IconPressScale : ButtonGroupTokenKind.ContentPressScale))
            : (default, null, 1);

    internal override void OnGroupPressCancelled() => Group?.CancelSegmentPress(this);
}
