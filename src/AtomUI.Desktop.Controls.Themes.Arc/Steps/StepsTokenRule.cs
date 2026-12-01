using AtomUI.Desktop.Controls.DesignTokens;
using AtomUI.Media;
using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class StepsTokenRule : IControlTokenRule<ArcToken, StepsToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<StepsToken> target)
    {
        var token  = target.Own;
        var global = target.Global;

        token.CustomIconSize            = global.ControlHeight;
        token.CustomIconFontSize        = global.ControlHeightSM;
        token.IconContainerSize         = global.ControlHeight;
        token.IconContainerCornerRadius = new CornerRadius(token.IconContainerSize / 2);
        token.IconFontSize              = global.FontSizeSM;
        token.IconContainerSizeSM       = Math.Max(20, global.ControlHeightSM - 2);
        token.DotSize                   = Math.Max(6, global.ControlHeight / 4);
        token.DotCurrentSize            = Math.Max(8, global.ControlHeightLG / 4);
        token.NavArrowColor             = global.ColorTextDisabled;
        token.DescriptionMaxWidth       = 140;

        token.WaitIconColor        = global.ColorTextSecondary;
        token.WaitIconBgColor      = context.Language.SurfaceMuted;
        token.WaitIconBorderColor  = global.ColorBorder;
        token.WaitTitleColor       = global.ColorTextSecondary;
        token.WaitDescriptionColor = global.ColorTextTertiary;
        token.WaitTailColor        = global.ColorBorderSecondary;
        token.WaitDotColor         = global.ColorTextDisabled;

        token.ProcessIconColor        = global.ColorTextLightSolid;
        token.ProcessTitleColor       = global.ColorText;
        token.TitleFontWeight         = FontWeight.Medium;
        token.ProcessDescriptionColor = global.ColorTextSecondary;
        token.ProcessIconBorderColor  = global.ColorPrimary;
        token.ProcessDotColor         = global.ColorPrimary;
        token.ProcessTailColor        = global.ColorPrimary;

        token.ProgressGrooveColor = global.ColorBorderSecondary;
        token.ProgressColor       = global.ColorPrimary;

        token.FinishIconBgColor      = global.ColorPrimaryBg;
        token.FinishIconBorderColor  = global.ColorPrimaryBorder;
        token.FinishIconColor        = global.ColorPrimaryText;
        token.FinishTitleColor       = global.ColorText;
        token.FinishDescriptionColor = global.ColorTextSecondary;
        token.FinishTailColor        = global.ColorPrimary;
        token.FinishDotColor         = global.ColorPrimary;

        var onError = ColorContrast.OnSolid(global.ColorTextLightSolid, global.ColorError);
        token.ErrorIconColor        = onError;
        token.ErrorTitleColor       = global.ColorErrorText;
        token.ErrorDescriptionColor = global.ColorErrorText;
        token.ErrorTailColor        = global.ColorError;
        token.ErrorIconBgColor      = global.ColorError;
        token.ErrorIconBorderColor  = global.ColorError;
        token.ErrorDotColor         = global.ColorError;
        token.StepsNavActiveColor   = global.ColorPrimary;

        token.InlineDotSize       = 6;
        token.InlineHeaderMargin  = new Thickness();
        token.InlineHeaderPadding = new Thickness();
        token.InlineTitleColor    = global.ColorTextSecondary;
        token.InlineTailColor     = global.ColorTextDisabled;
        var inlineItemHorizontalPadding = global.UniformlyPaddingXXS + global.UniformlyMarginXXS / 2;
        token.InlineItemPadding   = new Thickness(
            inlineItemHorizontalPadding,
            global.UniformlyPaddingXS + global.LineWidth,
            inlineItemHorizontalPadding,
            0);

        token.HorizontalHeaderMargin     = new Thickness(global.UniformlyMarginSM, 0);
        token.SubHeaderMargin            = new Thickness(global.UniformlyMarginXS, 0, 0, 0);
        token.VerticalItemSpacing        = global.UniformlyMarginXXS;
        token.VerticalDescriptionPadding = new Thickness();
        token.DotLineThickness           = global.LineWidthBold;
        token.OutlineDotBorderThickness  = new Thickness(global.LineWidthBold);

        token.VerticalLabelContentMargin = new Thickness(0, global.UniformlyMarginSM, 0, 0);
        token.VerticalNavArrowMargin     = new Thickness();
        token.VerticalNavArrowMarginSM   = new Thickness();
        token.VerticalNavItemPadding     = new Thickness(global.UniformlyPaddingSM, global.UniformlyPadding);
        token.NavItemGutter              = global.Spacing;
        token.ProgressFramePadding       = new Thickness(global.LineWidthBold * 2);
        token.ProgressFramePaddingSM     = new Thickness(global.LineWidthBold * 2);

        var panelTitleHeight = global.FontSizeLG * global.RelativeLineHeightLG;
        var panelItemHeight  = global.UniformlyPaddingSM * 2 +
                               global.ControlHeight +
                               panelTitleHeight;
        var panelItemHeightSM = global.UniformlyPaddingXS * 2 +
                                global.ControlHeightSM +
                                global.FontSize * global.RelativeLineHeight;
        token.PanelArrowWidth   = panelItemHeight * 0.7071;
        token.PanelArrowWidthSM = panelItemHeightSM * 0.7071;

        token.PanelWaitBackground          = global.ColorBgContainer;
        token.PanelProcessBackground       = global.ColorPrimaryBg;
        token.PanelFinishBackground        = global.ColorPrimaryBg;
        token.PanelErrorBackground         = global.ColorErrorBg;
        token.PanelErrorActiveBackground   = global.ColorError;
        token.PanelWaitTextColor           = global.ColorTextSecondary;
        token.PanelProcessTextColor        = global.ColorPrimaryText;
        token.PanelFinishTextColor         = global.ColorPrimaryText;
        token.PanelErrorTextColor          = global.ColorErrorText;
        token.PanelActiveTextColor         = global.ColorTextLightSolid;
        token.PanelErrorActiveTextColor    = onError;

        token.PanelFirstBorderThickness  = new Thickness(global.LineWidth, global.LineWidth, 0, global.LineWidth);
        token.PanelMiddleBorderThickness = new Thickness(0, global.LineWidth, 0, global.LineWidth);
        token.PanelLastBorderThickness   = new Thickness(0, global.LineWidth, global.LineWidth, global.LineWidth);

        var panelRadius   = global.BorderRadius.TopLeft;
        var panelRadiusSM = global.BorderRadiusSM.TopLeft;
        token.PanelFirstCornerRadius   = new CornerRadius(panelRadius, 0, 0, panelRadius);
        token.PanelLastCornerRadius    = new CornerRadius(0, panelRadius, panelRadius, 0);
        token.PanelFirstCornerRadiusSM = new CornerRadius(panelRadiusSM, 0, 0, panelRadiusSM);
        token.PanelLastCornerRadiusSM  = new CornerRadius(0, panelRadiusSM, panelRadiusSM, 0);

        var primary = target.PrimarySurface;
        var indicatorText = target.FromOwn(nameof(token.ProcessIconColor), token.ProcessIconColor);
        target.SetProcessIndicator(new SurfaceStateInputs(indicatorText, global.ColorPrimary, primary.Hover),
            ColorContrast.FitBrandStates);
        var panel = new SurfaceStateInputs(target.FromOwn(nameof(token.PanelActiveTextColor), token.PanelActiveTextColor),
            global.ColorPrimary);
        target.SetWaitPanel(panel, ColorContrast.FitBrandStates);
        target.SetProcessPanel(panel, ColorContrast.FitBrandStates);
        target.SetFinishPanel(panel, ColorContrast.FitBrandStates);
    }
}
