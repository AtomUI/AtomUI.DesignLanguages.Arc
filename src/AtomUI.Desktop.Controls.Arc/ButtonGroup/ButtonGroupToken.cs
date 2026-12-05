using AtomUI.Theme.DesignTokens;
using Avalonia;
using Avalonia.Animation.Easings;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Arc;

/// <summary>Geometry and motion values for a desktop button group's joined surface.</summary>
[ControlDesignToken]
public sealed partial class ButtonGroupToken : AbstractControlDesignToken
{
    /// <summary>Thickness of the frame around the joined surface.</summary>
    public partial Thickness FrameBorderThickness { get; set; }

    /// <summary>Opacity of the surface when the entire group is disabled.</summary>
    public partial double GroupDisabledOpacity { get; set; }

    /// <summary>Opacity of an unavailable action segment.</summary>
    public partial double ItemDisabledOpacity { get; set; }

    /// <summary>Duration of the short opacity transition for the shared highlight and label slot.</summary>
    public partial TimeSpan FeedbackFadeDuration { get; set; }

    /// <summary>Duration of the return to rest after a segment is pressed.</summary>
    public partial TimeSpan PressReleaseDuration { get; set; }

    /// <summary>Minimum height of a middle-size action segment.</summary>
    public partial double SegmentMinHeight { get; set; }

    /// <summary>Minimum height of a small action segment.</summary>
    public partial double SegmentMinHeightSM { get; set; }

    /// <summary>Content padding of a middle-size action segment.</summary>
    public partial Thickness SegmentPadding { get; set; }

    /// <summary>Content padding of a small action segment.</summary>
    public partial Thickness SegmentPaddingSM { get; set; }

    /// <summary>Inset at either end of a middle-size horizontal divider.</summary>
    public partial double DividerInset { get; set; }

    /// <summary>Inset at either end of a small horizontal divider.</summary>
    public partial double DividerInsetSM { get; set; }

    /// <summary>Inset at either end of a divider in a vertical group.</summary>
    public partial double VerticalDividerInset { get; set; }

    /// <summary>Inset of the shared highlight within a segment.</summary>
    public partial double HighlightInset { get; set; }

    /// <summary>Highlight color on an outlined group's resting surface.</summary>
    public partial Color OutlineHoverColor { get; set; }

    /// <summary>Highlight color while a segment of an outlined group is pressed.</summary>
    public partial Color OutlinePressedColor { get; set; }

    /// <summary>Highlight color on a solid group's resting surface.</summary>
    public partial Color SolidHoverColor { get; set; }

    /// <summary>Highlight color while a segment of a solid group is pressed.</summary>
    public partial Color SolidPressedColor { get; set; }

    /// <summary>Minimum width of the middle-size menu trigger.</summary>
    public partial double MenuTriggerMinWidth { get; set; }

    /// <summary>Minimum width of the small menu trigger.</summary>
    public partial double MenuTriggerMinWidthSM { get; set; }

    /// <summary>Scale of the content layer while a labeled segment is pressed.</summary>
    public partial double ContentPressScale { get; set; }

    /// <summary>Scale of the content layer while an icon-only segment is pressed.</summary>
    public partial double IconPressScale { get; set; }

    /// <summary>Duration of the shared highlight's travel between segments.</summary>
    public partial TimeSpan HighlightMoveDuration { get; set; }

    /// <summary>Duration of a change in the label slot width.</summary>
    public partial TimeSpan LabelMorphDuration { get; set; }

    /// <summary>Easing used for the shared highlight.</summary>
    public partial Easing? HighlightMoveEasing { get; set; }

    /// <summary>Easing used when the label slot changes width.</summary>
    public partial Easing? LabelMorphEasing { get; set; }
}
