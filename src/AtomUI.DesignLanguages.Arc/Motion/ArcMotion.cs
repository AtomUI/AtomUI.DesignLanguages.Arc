using AtomUI.Animations;
using Avalonia;
using Avalonia.Controls;

namespace AtomUI.DesignLanguages.Arc;

/// <summary>Defines how much visual motion Arc presents when a state changes.</summary>
public enum ArcMotionMode
{
    /// <summary>Use the timing and movement defined by the component.</summary>
    Standard,

    /// <summary>Present state changes with an optional short fade and omit spatial movement.</summary>
    Reduced,

    /// <summary>Apply the final state immediately and stop continuous decoration.</summary>
    Off
}

/// <summary>Applies an inheritable Arc motion preference to each visual scope.</summary>
public sealed class ArcMotion
{
    /// <summary>Stores the motion preference inherited by the owner's descendants.</summary>
    public static readonly AttachedProperty<ArcMotionMode> ModeProperty =
        AvaloniaProperty.RegisterAttached<ArcMotion, StyledElement, ArcMotionMode>(
            "Mode", ArcMotionMode.Standard, inherits: true);

    private ArcMotion()
    {
    }

    /// <summary>Gets the configured or inherited motion preference.</summary>
    public static ArcMotionMode GetMode(StyledElement target) => target.GetValue(ModeProperty);

    /// <summary>Sets a preference on the element and its descendants.</summary>
    public static void SetMode(StyledElement target, ArcMotionMode value) => target.SetValue(ModeProperty, value);

    /// <summary>Resolves the preference with the effective theme and per-target motion switches.</summary>
    public static ArcMotionMode ResolveMode(Control target, bool enableThemeMotion) =>
        enableThemeMotion && Motion.GetIsEnabled(target) ? GetMode(target) : ArcMotionMode.Off;

    /// <summary>Creates scoped popup and dialog resources for the chosen motion preference.</summary>
    public static ResourceDictionary CreateOverlayOverrides(ArcMotionMode mode) =>
        ArcOverlayMotionScheme.CreateOverrides(mode);

    /// <summary>Creates the stronger anchored reveal used by a morphing select.</summary>
    public static (AbstractMotion Open, AbstractMotion Close) CreateSelectMorph() =>
        ArcOverlayMotionScheme.CreateSelectMorph();
}
