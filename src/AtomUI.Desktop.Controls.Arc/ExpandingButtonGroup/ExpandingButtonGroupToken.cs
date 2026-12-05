using AtomUI.Theme.DesignTokens;
using Avalonia;
using Avalonia.Animation.Easings;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Arc;

/// <summary>Geometry, colors and motion for an expanding action toolbar.</summary>
[ControlDesignToken]
public sealed partial class ExpandingButtonGroupToken : AbstractControlDesignToken
{
    public partial Color ExpandedColor { get; set; }
    public partial Color DangerExpandedColor { get; set; }
    public partial Color ConfirmedColor { get; set; }
    public partial Color ConfirmationGlyphColor { get; set; }
    public partial Color FocusColor { get; set; }
    public partial Thickness TrayBorderThickness { get; set; }
    public partial Thickness TrayPadding { get; set; }
    public partial CornerRadius Radius { get; set; }
    public partial double ItemSpacing { get; set; }
    public partial double ItemHeight { get; set; }
    public partial double ItemHeightSM { get; set; }
    public partial double ItemIconSize { get; set; }
    public partial double ItemIconSizeSM { get; set; }
    public partial double IconInset { get; set; }
    public partial double IconInsetSM { get; set; }
    public partial double LabelGap { get; set; }
    public partial double LabelGapSM { get; set; }
    public partial double EndInset { get; set; }
    public partial double EndInsetSM { get; set; }
    public partial double ItemFontSize { get; set; }
    public partial double ItemFontSizeSM { get; set; }
    public partial double ItemLetterSpacing { get; set; }
    public partial double ItemLetterSpacingSM { get; set; }
    public partial double BusyOpacity { get; set; }
    public partial double BusyPulseOpacity { get; set; }
    public partial double DisabledOpacity { get; set; }
    public partial double HoverHysteresis { get; set; }
    public partial double IconPressScale { get; set; }
    public partial double LabelHiddenOffset { get; set; }
    public partial double LabelBlur { get; set; }
    public partial double ConfirmationLabelRise { get; set; }
    public partial TimeSpan WidthDuration { get; set; }
    public partial TimeSpan LabelDuration { get; set; }
    public partial TimeSpan LabelExitDuration { get; set; }
    public partial TimeSpan PressReleaseDuration { get; set; }
    public partial Easing? WidthEasing { get; set; }
}
