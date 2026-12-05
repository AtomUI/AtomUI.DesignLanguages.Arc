using AtomUI.Theme.DesignTokens;
using Avalonia;
using Avalonia.Animation.Easings;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Arc;

/// <summary>Geometry, motion and state colors for the ActionSwap pill.</summary>
[ControlDesignToken]
public sealed partial class ActionSwapToken : AbstractControlDesignToken
{
    public partial double HeightSM { get; set; }
    public partial double HeightMD { get; set; }
    public partial double HeightLG { get; set; }
    public partial Thickness PillPaddingSM { get; set; }
    public partial Thickness PillPaddingMD { get; set; }
    public partial Thickness PillPaddingLG { get; set; }
    public partial Thickness FrameThickness { get; set; }
    public partial CornerRadius PillRadius { get; set; }
    public partial double GlyphSize { get; set; }
    public partial double GlyphGap { get; set; }
    public partial double SpinnerSize { get; set; }
    public partial double SpinnerStroke { get; set; }
    public partial double SpinnerTrackOpacity { get; set; }
    public partial double LabelSize { get; set; }
    public partial double DisabledOpacity { get; set; }
    public partial double PressScale { get; set; }
    public partial double WidePressScale { get; set; }
    public partial double LetterRise { get; set; }
    public partial double LetterBlur { get; set; }
    public partial TimeSpan LetterStagger { get; set; }
    public partial TimeSpan MorphDuration { get; set; }
    public partial TimeSpan LabelEnterDuration { get; set; }
    public partial TimeSpan LabelExitDuration { get; set; }
    public partial TimeSpan PressDuration { get; set; }
    public partial TimeSpan ReleaseDuration { get; set; }
    public partial TimeSpan SpinnerPeriod { get; set; }
    public partial TimeSpan WipeDuration { get; set; }
    public partial TimeSpan WipeDelay { get; set; }
    public partial Easing? SettleEasing { get; set; }
    public partial Color AccentForeground { get; set; }
    public partial Color NeutralHover { get; set; }
    public partial Color QuietHover { get; set; }
    public partial Color QuietHoverBorder { get; set; }
    public partial Color SuccessBackground { get; set; }
    public partial Color SuccessBorder { get; set; }
    public partial Color SuccessHoverBorder { get; set; }
    public partial Color WarningBackground { get; set; }
    public partial Color WarningBorder { get; set; }
    public partial Color WarningHoverBorder { get; set; }
    public partial Color DangerBackground { get; set; }
    public partial Color DangerBorder { get; set; }
    public partial Color DangerHoverBorder { get; set; }
}
