using AtomUI.Controls.DesignTokens;
using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.DesignTokens;

namespace AtomUI.Controls.Themes.Arc;

/// <summary>Applies Arc's common skeleton values to a concrete skeleton token.</summary>
public static class ArcSkeletonTokens
{
    /// <summary>Sets the placeholder geometry and the available color and duration controls.</summary>
    public static void Apply(ArcToken language, DesignToken global, AbstractSkeletonToken token)
    {
        ArgumentNullException.ThrowIfNull(language);
        ArgumentNullException.ThrowIfNull(token);
        ArgumentNullException.ThrowIfNull(global);
        token.GradientFromColor = language.SkeletonFill;
        token.GradientToColor = language.SurfaceRaised;
        token.LoadingMotionDuration = TimeSpan.FromSeconds(1.8);
        token.BlockRadius = global.BorderRadius;
        token.TitleHeight = 16;
        token.ParagraphLineHeight = 12;
    }
}
