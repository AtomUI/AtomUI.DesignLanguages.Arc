using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Animation.Easings;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class MessageCardTokenRule : IControlTokenRule<ArcToken, MessageCardToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<MessageCardToken> target)
    {
        var token   = target.Own;
        var global  = target.Global;
        var overlay = ArcOverlayValues.From(context.Language, global);

        var antMotionDurationMid       = TimeSpan.FromMilliseconds(global.MotionBase + global.MotionUnit * 2);
        global.MotionDurationMid       = antMotionDurationMid;
        global.StateTransitionDuration = antMotionDurationMid;
        global.MotionEaseInOut         = new SplineEasing(0.645, 0.045, 0.355, 1.0);

        token.ContentBg          = overlay.Background;
        token.LoadingIconColor   = global.ColorPrimary;
        token.LoadingShadows     = DialogTokenCalculator.WithOutlineRing(overlay.BorderColor, overlay.Shadow);

        token.InformationBg        = global.ColorInfoBg;
        token.InformationColor     = global.ColorText;
        token.InformationIconColor = global.ColorInfo;
        token.InformationShadows   = DialogTokenCalculator.WithOutlineRing(global.ColorInfoBorder, overlay.Shadow);

        token.SuccessBg        = global.ColorSuccessBg;
        token.SuccessColor     = global.ColorText;
        token.SuccessIconColor = global.ColorSuccess;
        token.SuccessShadows   = DialogTokenCalculator.WithOutlineRing(global.ColorSuccessBorder, overlay.Shadow);

        token.WarningBg        = global.ColorWarningBg;
        token.WarningColor     = global.ColorText;
        token.WarningIconColor = global.ColorWarning;
        token.WarningShadows   = DialogTokenCalculator.WithOutlineRing(global.ColorWarningBorder, overlay.Shadow);

        token.ErrorBg        = global.ColorErrorBg;
        token.ErrorColor     = global.ColorText;
        token.ErrorIconColor = global.ColorError;
        token.ErrorShadows   = DialogTokenCalculator.WithOutlineRing(global.ColorErrorBorder, overlay.Shadow);

        token.ContentPadding    = new Thickness(global.UniformlyPaddingSM, global.UniformlyPaddingXS);
        token.MessageIconMargin = new Thickness(0, 0, global.UniformlyMarginXS, 0);
        token.MessageTopMargin  = new Thickness(global.UniformlyMarginXS);
        token.MessageIconSize   = global.IconSize;
    }
}
