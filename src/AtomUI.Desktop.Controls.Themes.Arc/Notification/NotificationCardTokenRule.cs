using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class NotificationCardTokenRule : IControlTokenRule<ArcToken, NotificationCardToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<NotificationCardToken> target)
    {
        var token    = target.Own;
        var global   = target.Global;
        var language = context.Language;

        var marginXXS = global.UniformlyMarginXXS;
        var marginXS  = global.UniformlyMarginXS;
        var marginMD  = global.UniformlyMarginMD;

        var balloonBg             = global.ColorBgElevated;
        var balloonBorder         = global.ColorBorder;
        var balloonTitle          = global.ColorText;
        var balloonDescription    = global.ColorTextSecondary;
        var balloonClose          = global.ColorIcon;
        var balloonCloseHover     = global.ColorIconHover;
        var balloonCloseHoverBg   = language.SurfaceMuted;
        var balloonClosePressedBg = global.ColorFill;
        var infoIcon              = global.ColorInfo;
        var successIcon           = global.ColorSuccess;
        var warningIcon           = global.ColorWarning;
        var errorIcon             = global.ColorError;

        global.ColorTextHeading  = balloonTitle;
        global.ColorText         = balloonDescription;
        global.ColorIcon         = balloonClose;
        global.ColorIconHover    = balloonCloseHover;
        global.ColorBgTextHover  = balloonCloseHoverBg;
        global.ColorBgTextActive = balloonClosePressedBg;

        var balloonShadow = global.BoxShadowsTertiary;

        token.RestingShadows     = balloonShadow;
        token.InformationShadows = balloonShadow;
        token.SuccessShadows     = balloonShadow;
        token.WarningShadows     = balloonShadow;
        token.ErrorShadows       = balloonShadow;

        token.NotificationPadding         = new Thickness(12, 10, 12, 10);
        token.NotificationBg              = balloonBg;
        token.NotificationBorderThickness = new Thickness(global.LineWidth);
        token.NotificationBorderColor     = balloonBorder;

        token.InformationBg                  = balloonBg;
        token.InformationBorderColor         = balloonBorder;
        token.InformationIconColor           = infoIcon;
        token.InformationTitleColor          = balloonTitle;
        token.InformationDescriptionColor    = balloonDescription;
        token.InformationCloseIconColor      = balloonClose;
        token.InformationCloseIconHoverColor = balloonCloseHover;

        token.SuccessBg                  = balloonBg;
        token.SuccessBorderColor         = balloonBorder;
        token.SuccessIconColor           = successIcon;
        token.SuccessTitleColor          = balloonTitle;
        token.SuccessDescriptionColor    = balloonDescription;
        token.SuccessCloseIconColor      = balloonClose;
        token.SuccessCloseIconHoverColor = balloonCloseHover;

        token.WarningBg                  = balloonBg;
        token.WarningBorderColor         = balloonBorder;
        token.WarningIconColor           = warningIcon;
        token.WarningTitleColor          = balloonTitle;
        token.WarningDescriptionColor    = balloonDescription;
        token.WarningCloseIconColor      = balloonClose;
        token.WarningCloseIconHoverColor = balloonCloseHover;

        token.ErrorBg                  = balloonBg;
        token.ErrorBorderColor         = balloonBorder;
        token.ErrorIconColor           = errorIcon;
        token.ErrorTitleColor          = balloonTitle;
        token.ErrorDescriptionColor    = balloonDescription;
        token.ErrorCloseIconColor      = balloonClose;
        token.ErrorCloseIconHoverColor = balloonCloseHover;

        token.NotificationIconSize          = global.IconSizeLG;
        token.NotificationCloseButtonSize   = global.ControlHeightXS;
        token.NotificationSectionSpacing    = marginXXS;
        token.NotificationActionsMargin     = new Thickness(0, marginXS, 0, 0);
        var closeTopOffset = Math.Max(0, 10 + Math.Round((global.FontHeightLG - token.NotificationCloseButtonSize) / 2.0));
        token.NotificationCloseButtonMargin = new Thickness(0, closeTopOffset, 12, 0);
        token.NotificationTitlePadding      = new Thickness(0, 0, token.NotificationCloseButtonSize + marginXS, 0);

        token.NotificationProgressHeight  = 2;
        token.NotificationProgressTrackBg = balloonCloseHoverBg;
        token.NotificationProgressMargin  = new Thickness(
            global.BorderRadiusLG.TopLeft, 0,
            global.BorderRadiusLG.TopRight, 0);
        token.NotificationProgressBg = new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0, 0.5, RelativeUnit.Relative),
            EndPoint   = new RelativePoint(1, 0.5, RelativeUnit.Relative),
            GradientStops = new GradientStops
            {
                new() { Color = language.GradientFrom, Offset = 0 },
                new() { Color = language.GradientTo, Offset = 1 }
            }
        }.ToImmutable();

        token.NotificationWidth        = 360;
        token.NotificationIconMargin   = new Thickness(0, 0, marginXS, 0);
        token.NotificationTopMargin    = new Thickness(marginMD, marginMD, marginMD, 0);
        token.NotificationBottomMargin = new Thickness(marginMD, 0, marginMD, marginMD);
    }
}
