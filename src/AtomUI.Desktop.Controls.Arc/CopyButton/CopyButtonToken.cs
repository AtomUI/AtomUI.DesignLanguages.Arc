using AtomUI.Theme.DesignTokens;
using Avalonia;
using Avalonia.Animation.Easings;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Arc;

/// <summary>Geometry and motion for the Arc clipboard button.</summary>
[ControlDesignToken]
public sealed partial class CopyButtonToken : AbstractControlDesignToken
{
    public partial double ButtonHeight { get; set; }
    public partial Thickness ContentPadding { get; set; }
    public partial Thickness FrameThickness { get; set; }
    public partial CornerRadius ButtonRadius { get; set; }
    public partial double ContentSpacing { get; set; }
    public partial double GlyphSize { get; set; }
    public partial double LabelSize { get; set; }
    public partial double LabelLetterSpacing { get; set; }
    public partial double DisabledOpacity { get; set; }
    public partial double LabelSlide { get; set; }
    public partial double HiddenGlyphScale { get; set; }
    public partial double PressScale { get; set; }
    public partial TimeSpan ExitDuration { get; set; }
    public partial TimeSpan LabelEnterDuration { get; set; }
    public partial TimeSpan LabelEnterDelay { get; set; }
    public partial TimeSpan SettleDuration { get; set; }
    public partial TimeSpan CheckDrawDuration { get; set; }
    public partial TimeSpan CheckDrawDelay { get; set; }
    public partial Easing? SettleEasing { get; set; }
    public partial Color HoverBackground { get; set; }
}
