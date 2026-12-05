using AtomUI.Theme.DesignTokens;
using Avalonia;
using Avalonia.Animation.Easings;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Arc;

/// <summary>Defines the surfaces, item geometry and feedback of a floating button group.</summary>
[ControlDesignToken]
public sealed partial class FloatingButtonGroupToken : AbstractControlDesignToken
{
    public partial Color MutedTrayColor { get; set; }
    public partial Color FloatingTrayColor { get; set; }
    public partial Color MutedTrayBorderColor { get; set; }
    public partial Color FloatingTrayBorderColor { get; set; }
    public partial Color TileColor { get; set; }
    public partial Color ModeActiveColor { get; set; }
    public partial Color HoverColor { get; set; }
    public partial Color PressedColor { get; set; }
    public partial Color DividerColor { get; set; }
    public partial Color FocusColor { get; set; }
    public partial BoxShadows FloatingShadow { get; set; }
    public partial Thickness FrameThickness { get; set; }
    public partial double ItemFontSize { get; set; }
    public partial double ItemFontSizeSM { get; set; }
    public partial double ItemLetterSpacing { get; set; }
    public partial double ItemLetterSpacingSM { get; set; }
    public partial double ItemHeight { get; set; }
    public partial double ItemHeightSM { get; set; }
    public partial Thickness ItemPadding { get; set; }
    public partial Thickness ItemPaddingSM { get; set; }
    public partial Thickness TrayPadding { get; set; }
    public partial Thickness TrayPaddingSM { get; set; }
    public partial CornerRadius TrayRadius { get; set; }
    public partial CornerRadius TrayRadiusSM { get; set; }
    public partial CornerRadius ItemRadius { get; set; }
    public partial CornerRadius ItemRadiusSM { get; set; }
    public partial double ItemSpacing { get; set; }
    public partial double ItemSpacingSM { get; set; }
    public partial double DividerLength { get; set; }
    public partial double DividerLengthSM { get; set; }
    public partial Thickness DividerMargin { get; set; }
    public partial Thickness DividerMarginVertical { get; set; }
    public partial double ItemContentSpacing { get; set; }
    public partial double DividerThickness { get; set; }
    public partial double DisabledOpacity { get; set; }
    public partial double EnterScale { get; set; }
    public partial double PressScale { get; set; }
    public partial double LabelRise { get; set; }
    public partial double LabelBlur { get; set; }
    public partial TimeSpan HighlightMoveDuration { get; set; }
    public partial TimeSpan FeedbackFadeDuration { get; set; }
    public partial TimeSpan PressDuration { get; set; }
    public partial Easing? MotionEasing { get; set; }
}
