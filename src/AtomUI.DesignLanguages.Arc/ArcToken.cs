using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using Avalonia.Media;

namespace AtomUI.DesignLanguages.Arc;

/// <summary>Arc-specific surface, accent, selection and typography roles.</summary>
[LanguageDesignToken]
public partial class ArcToken : LanguageDesignToken
{
    /// <summary>Primary control and card surface.</summary>
    public partial Color Surface { get; set; }

    /// <summary>Raised menu or panel surface.</summary>
    public partial Color SurfaceRaised { get; set; }

    /// <summary>Muted surface for subordinate containers.</summary>
    public partial Color SurfaceMuted { get; set; }

    /// <summary>The normal border color.</summary>
    public partial Color Border { get; set; }

    /// <summary>The hairline separator color.</summary>
    public partial Color BorderSubtle { get; set; }

    /// <summary>The stronger outline used on active surfaces.</summary>
    public partial Color BorderStrong { get; set; }

    /// <summary>The resting fill for skeleton placeholders.</summary>
    public partial Color SkeletonFill { get; set; }

    /// <summary>Text accent and link color.</summary>
    public partial Color Accent { get; set; }

    /// <summary>Emphasized text accent.</summary>
    public partial Color AccentStrong { get; set; }

    /// <summary>Translucent tint for accent backgrounds.</summary>
    public partial Color AccentSubtle { get; set; }

    /// <summary>Foreground on a solid accent surface.</summary>
    public partial Color AccentForeground { get; set; }

    /// <summary>Fill of a selected checkbox, radio or switch.</summary>
    public partial Color ControlOn { get; set; }

    /// <summary>The glyph inside a selected control.</summary>
    public partial Color ControlGlyph { get; set; }

    /// <summary>Unselected track fill.</summary>
    public partial Color ControlTrack { get; set; }

    /// <summary>Unselected track fill on hover.</summary>
    public partial Color ControlTrackHover { get; set; }

    /// <summary>The thumb before selection.</summary>
    public partial Color ControlThumb { get; set; }

    /// <summary>The thumb on a selected track.</summary>
    public partial Color ControlThumbOn { get; set; }

    /// <summary>The filled range of a slider.</summary>
    public partial Color ControlFill { get; set; }

    /// <summary>The selected-control color mixed with transparent.</summary>
    public partial Color ControlOnSubtle { get; set; }

    /// <summary>The keyboard focus outline color.</summary>
    public partial Color FocusOutline { get; set; }

    /// <summary>The leading stop of the Arc brand gradient.</summary>
    public partial Color GradientFrom { get; set; }

    /// <summary>The trailing stop of the Arc brand gradient.</summary>
    public partial Color GradientTo { get; set; }

    /// <summary>Text on the Arc brand gradient.</summary>
    public partial Color GradientForeground { get; set; }

    /// <summary>Radius of a panel or standard overlay, in DIP.</summary>
    public partial double PanelRadius { get; set; }

    /// <summary>Radius of a large surface, in DIP.</summary>
    public partial double SurfaceRadius { get; set; }

    /// <summary>Radius of a pill surface, in DIP.</summary>
    public partial double PillRadius { get; set; }

    /// <summary>Font stack for display headings.</summary>
    public partial FontFamily? DisplayFontFamily { get; set; }

    /// <summary>Font stack for code samples.</summary>
    public partial FontFamily? CodeFontFamily { get; set; }
}
