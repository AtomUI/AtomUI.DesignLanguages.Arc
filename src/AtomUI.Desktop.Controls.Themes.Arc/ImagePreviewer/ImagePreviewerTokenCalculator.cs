using AtomUI.DesignLanguages.Arc;
using AtomUI.Media;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.Arc;

internal static class ImagePreviewerTokenCalculator
{
    public static void Calculate(in TokenEvaluationContext<ArcToken> context, DesignToken global, AbstractImagePreviewerToken token)
    {

        token.PreviewOperationColor         = global.ColorWhite.SetAlphaF(0.90);
        token.PreviewOperationHoverColor    = global.ColorWhite;
        token.PreviewOperationColorDisabled = global.ColorWhite.SetAlphaF(0.40);
        token.PreviewOperationSize          = global.IconSize;

        token.ErrorIconSize   = global.ControlHeightLG * 1.2;
        token.MaskBgColor     = global.ColorBgMask;
        token.DialogMinWidth  = 710;
        token.DialogMinHeight = 240;
        token.CoverImageWidth = 200;

        token.TitleBarBackgroundColor = context.Language.SurfaceRaised;

        token.NavButtonBgColor             = Color.Parse("#141414").SetAlphaF(0.76);
        token.NavButtonBgHoverColor        = Color.Parse("#141414").SetAlphaF(0.88);
        token.FloatToolbarPadding          = new Thickness(global.UniformlyPaddingLG, 0);
        token.FloatToolbarIndicatorPadding = new Thickness(0);
    }
}
