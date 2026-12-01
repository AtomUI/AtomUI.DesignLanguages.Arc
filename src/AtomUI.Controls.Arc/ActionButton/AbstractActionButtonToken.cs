using AtomUI.Theme.DesignTokens;
using Avalonia.Animation.Easings;
using Avalonia.Media;

namespace AtomUI.Controls.Arc.DesignTokens;

/// <summary>Shared design token vocabulary for the label, glyphs, and state transitions of an Arc action button.</summary>
[ControlDesignToken]
public abstract partial class AbstractActionButtonToken : AbstractControlDesignToken
{
    /// <summary>Weight of the text shown in each phase.</summary>
    public partial FontWeight LabelWeight { get; set; }

    /// <summary>Width and height reserved for each trailing glyph.</summary>
    public partial double GlyphSize { get; set; }

    /// <summary>Diameter of the pending indicator.</summary>
    public partial double SpinnerSize { get; set; }

    /// <summary>Stroke thickness of the pending indicator.</summary>
    public partial double SpinnerStrokeWidth { get; set; }

    /// <summary>Angular span of the pending indicator in degrees.</summary>
    public partial double SpinnerSweepAngle { get; set; }

    /// <summary>Opacity of a disabled button outside the pending state.</summary>
    public partial double DisabledOpacity { get; set; }

    /// <summary>Duration of the outgoing label fade.</summary>
    public partial TimeSpan LabelExitDuration { get; set; }

    /// <summary>Duration of the transition between the natural widths of two labels.</summary>
    public partial TimeSpan WidthMorphDuration { get; set; }

    /// <summary>Settling time of the incoming glyph and of the released button surface.</summary>
    public partial TimeSpan SettleDuration { get; set; }

    /// <summary>Delay before drawing the success check.</summary>
    public partial TimeSpan CheckDrawDelay { get; set; }

    /// <summary>Time for one complete rotation of the pending indicator.</summary>
    public partial TimeSpan SpinnerPeriod { get; set; }

    /// <summary>Easing of the width and scale as they settle at their target values.</summary>
    public partial Easing? SettleEasing { get; set; }

    /// <summary>Distance below its resting position where an incoming label starts.</summary>
    public partial double LabelRise { get; set; }

    /// <summary>Distance from which the incoming arrow appears.</summary>
    public partial double ArrowEnterDistance { get; set; }

    /// <summary>Distance the outgoing arrow travels.</summary>
    public partial double ArrowExitDistance { get; set; }

    /// <summary>Starting and ending scale of entering and exiting status glyphs.</summary>
    public partial double HiddenGlyphScale { get; set; }

    /// <summary>Blur radius of an entering or exiting glyph.</summary>
    public partial double GlyphBlurRadius { get; set; }

    /// <summary>Scale applied when pressing a button.</summary>
    public partial double PressScale { get; set; }

}
