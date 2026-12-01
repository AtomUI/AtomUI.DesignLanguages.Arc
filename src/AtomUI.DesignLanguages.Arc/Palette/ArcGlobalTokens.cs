using AtomUI.Media;
using AtomUI.Theme.Derivation;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.DesignLanguages.Arc;

internal static class ArcGlobalTokens
{
    internal static void Apply(in TokenEvaluationContext<ArcToken> context, DesignToken token)
    {
        CalculatorUtils.CalculateStyleMapTokenValues(token);
        CalculatorUtils.CalculateSizeMapTokenValues(token);
        CalculatorUtils.CalculateFontMapTokenValues(token);
        CalculatorUtils.CalculateControlHeightMapTokenValues(token);
        ApplyColors(token, context.Language, context.Variant.IsDark);
        ApplyDimensions(token);
        ApplyMotion(token);
    }

    private static void ApplyColors(DesignToken token, ArcToken arc, bool dark)
    {
        token.ColorBgLayout = token.ColorBgBase ?? arc.Surface;
        token.ColorBgContainer = arc.Surface;
        token.ColorBgElevated = arc.SurfaceRaised;
        token.ColorBgBlur = ArcColor.Fade(arc.SurfaceRaised, 0.90);
        token.ColorText = token.ColorTextBase ?? Colors.Black;
        token.ColorTextSecondary = ArcColor.FromOklch(dark ? 0.77 : 0.46);
        token.ColorTextTertiary = ArcColor.FromOklch(dark ? 0.64 : 0.59);
        token.ColorTextQuaternary = ArcColor.Fade(token.ColorText, 0.38);
        token.ColorBgSpotlight = token.ColorText;
        token.ColorBorder = arc.Border;
        token.ColorBorderSecondary = arc.BorderSubtle;
        token.ColorFill = ArcColor.Fade(token.ColorText, 0.12);
        token.ColorFillSecondary = ArcColor.Fade(token.ColorText, 0.08);
        token.ColorFillTertiary = ArcColor.Fade(token.ColorText, 0.05);
        token.ColorFillQuaternary = ArcColor.Fade(token.ColorText, 0.035);

        // Shared solid surfaces belong to the neutral action, independent of the accent preference.
        token.ColorBgSolid = token.ColorText;
        token.ColorBgSolidHover = ArcColor.FromOklch(dark ? 0.91 : 0.23);
        token.ColorBgSolidActive = ArcColor.FromOklch(dark ? 0.85 : 0.30);
        token.ColorTextLightSolid = token.ColorBgLayout;

        token.ColorPrimary = arc.Accent;
        token.ColorPrimaryHover = arc.AccentStrong;
        token.ColorPrimaryActive = arc.AccentStrong;
        token.ColorPrimaryBg = arc.AccentSubtle;
        token.ColorPrimaryBgHover = ArcColor.Fade(arc.Accent, dark ? 0.30 : 0.20);
        token.ColorPrimaryBorder = ArcColor.Fade(arc.Accent, 0.35);
        token.ColorPrimaryBorderHover = ArcColor.Fade(arc.AccentStrong, 0.60);
        token.ColorPrimaryText = ColorContrast.FitForeground(arc.Accent, token.ColorBgContainer);
        token.ColorPrimaryTextHover = ColorContrast.FitForeground(arc.AccentStrong, token.ColorBgContainer);
        token.ColorPrimaryTextActive = token.ColorPrimaryTextHover;
        token.ColorLink ??= token.ColorPrimaryText;
        token.ColorLinkHover = token.ColorPrimaryTextHover;
        token.ColorLinkActive = token.ColorPrimaryTextActive;

        token.ColorBorderBg = token.ColorBgContainer;
        token.ColorSplit = token.ColorBorderSecondary;
        token.ColorFillContentHover = token.ColorFillSecondary;
        token.ColorFillAlter = arc.SurfaceMuted;
        token.ColorFillContent = token.ColorFillTertiary;
        token.ColorBgContainerDisabled = arc.SurfaceMuted;
        token.ColorBgTextHover = token.ColorFillSecondary;
        token.ColorBgTextActive = token.ColorFill;
        token.ColorTextPlaceholder = token.ColorTextTertiary;
        token.ColorTextDisabled = token.ColorTextQuaternary;
        token.ColorTextHeading = token.ColorText;
        token.ColorTextLabel = token.ColorText;
        token.ColorTextDescription = token.ColorTextSecondary;
        token.FontWeightStrong = FontWeight.SemiBold;
        token.OpacityLoading = 0.65;
        token.ColorIcon = token.ColorTextSecondary;
        token.ColorIconHover = token.ColorText;
        token.SelectionBackground = arc.ControlOnSubtle;
        token.ControlItemBgHover = arc.SurfaceMuted;
        token.ControlItemBgActive = arc.ControlOnSubtle;
        token.ControlItemBgActiveHover = ArcColor.Fade(arc.ControlOn, 0.16);
        token.ControlItemBgActiveDisabled = arc.SurfaceMuted;
        token.ControlItemColorActive = token.ColorText;
        token.ColorFocusBorder = arc.FocusOutline;
        token.ColorControlOutline = arc.FocusOutline;
        token.InputActiveBorderColor = arc.BorderStrong;
        token.ColorBgMask = Color.FromArgb(dark ? (byte)153 : (byte)102, 0, 0, 0);

        ApplyStatusColors(token, dark);
        token.BoxShadows = BoxShadows.Parse(dark ? "0 1 2 0 #2E000000" : "0 1 2 0 #09000000");
        token.BoxShadowsSecondary = BoxShadows.Parse(dark ? "0 8 22 0 #38000000" : "0 6 18 0 #11000000, 0 1 3 0 #09000000");
        token.BoxShadowsTertiary = BoxShadows.Parse(dark ? "0 22 55 0 #57000000" : "0 20 48 0 #1B000000, 0 3 10 0 #0B000000");
        token.WindowFrameShadows = token.BoxShadowsTertiary;
    }

    private static void ApplyStatusColors(DesignToken token, bool dark)
    {
        Color Strong(Color color)
        {
            var lab = ArcColor.FromSrgb(color);
            return (lab with { Lightness = Math.Clamp(lab.Lightness + (dark ? 0.07 : -0.07), 0, 1) }).ToSrgb();
        }

        token.ColorSuccessHover = Strong(token.ColorSuccess);
        token.ColorSuccessActive = token.ColorSuccessHover;
        token.ColorSuccessBg = ArcColor.Fade(token.ColorSuccess, 0.12);
        token.ColorSuccessBgHover = ArcColor.Fade(token.ColorSuccess, 0.19);
        token.ColorSuccessBorder = ArcColor.Fade(token.ColorSuccess, 0.36);
        token.ColorSuccessBorderHover = token.ColorSuccess;
        token.ColorSuccessText = token.ColorSuccess;
        token.ColorSuccessTextHover = token.ColorSuccessHover;
        token.ColorSuccessTextActive = token.ColorSuccessActive;

        token.ColorWarningHover = Strong(token.ColorWarning);
        token.ColorWarningActive = token.ColorWarningHover;
        token.ColorWarningBg = ArcColor.Fade(token.ColorWarning, 0.12);
        token.ColorWarningBgHover = ArcColor.Fade(token.ColorWarning, 0.19);
        token.ColorWarningBorder = ArcColor.Fade(token.ColorWarning, 0.36);
        token.ColorWarningBorderHover = token.ColorWarning;
        token.ColorWarningText = token.ColorWarning;
        token.ColorWarningTextHover = token.ColorWarningHover;
        token.ColorWarningTextActive = token.ColorWarningActive;

        token.ColorErrorHover = Strong(token.ColorError);
        token.ColorErrorActive = token.ColorErrorHover;
        token.ColorErrorBg = ArcColor.Fade(token.ColorError, 0.12);
        token.ColorErrorBgHover = ArcColor.Fade(token.ColorError, 0.19);
        token.ColorErrorBgActive = ArcColor.Fade(token.ColorError, 0.24);
        token.ColorErrorBorder = ArcColor.Fade(token.ColorError, 0.36);
        token.ColorErrorBorderHover = token.ColorError;
        token.ColorErrorText = token.ColorError;
        token.ColorErrorTextHover = token.ColorErrorHover;
        token.ColorErrorTextActive = token.ColorErrorActive;

        token.ColorInfoHover = Strong(token.ColorInfo);
        token.ColorInfoActive = token.ColorInfoHover;
        token.ColorInfoBg = ArcColor.Fade(token.ColorInfo, 0.12);
        token.ColorInfoBgHover = ArcColor.Fade(token.ColorInfo, 0.19);
        token.ColorInfoBorder = ArcColor.Fade(token.ColorInfo, 0.36);
        token.ColorInfoBorderHover = token.ColorInfo;
        token.ColorInfoText = token.ColorInfo;
        token.ColorInfoTextHover = token.ColorInfoHover;
        token.ColorInfoTextActive = token.ColorInfoActive;
    }

    private static void ApplyDimensions(DesignToken token)
    {
        token.ControlHeightXS = Math.Max(0, token.ControlHeight - 14);
        token.ControlHeightSM = Math.Max(0, token.ControlHeight - 8);
        token.ControlHeightLG = token.ControlHeight + 6;
        token.BorderRadiusMD = token.BorderRadius;
        token.BorderRadiusSM = token.BorderRadius;
        token.BorderRadiusLG = token.BorderRadius;
        token.RelativeLineHeight = 1.4;
        token.RelativeLineHeightSM = 1.4;
        token.RelativeLineHeightLG = 1.4;
        token.FontHeight = token.FontSize * token.RelativeLineHeight;
        token.FontHeightSM = token.FontSizeSM * token.RelativeLineHeightSM;
        token.FontHeightLG = token.FontSizeLG * token.RelativeLineHeightLG;
        token.IconSizeXS = 12;
        token.IconSizeSM = 14;
        token.IconSize = 16;
        token.IconSizeLG = 20;
        token.LineWidthFocus = 2;
        token.FocusVisualBorderThickness = new Thickness(token.LineWidthFocus);
        token.ControlOutlineWidth = token.LineWidthFocus;
        token.ControlInteractiveSize = 18;
        token.UniformlyPaddingXXS = token.SizeXXS;
        token.UniformlyPaddingXS = token.SizeXS;
        token.UniformlyPaddingSM = token.SizeSM;
        token.UniformlyPadding = token.Size;
        token.UniformlyPaddingMD = token.SizeMD;
        token.UniformlyPaddingLG = token.SizeLG;
        token.UniformlyPaddingXL = token.SizeXL;
        token.PaddingXXS = new Thickness(token.UniformlyPaddingXXS);
        token.PaddingXS = new Thickness(token.UniformlyPaddingXS);
        token.PaddingSM = new Thickness(token.UniformlyPaddingSM);
        token.Padding = new Thickness(token.UniformlyPadding);
        token.PaddingMD = new Thickness(token.UniformlyPaddingMD);
        token.PaddingLG = new Thickness(token.UniformlyPaddingLG);
        token.PaddingXL = new Thickness(token.UniformlyPaddingXL);
        token.UniformlyMarginXXS = token.SizeXXS;
        token.UniformlyMarginXS = token.SizeXS;
        token.UniformlyMarginSM = token.SizeSM;
        token.UniformlyMargin = token.Size;
        token.UniformlyMarginMD = token.SizeMD;
        token.UniformlyMarginLG = token.SizeLG;
        token.UniformlyMarginXL = token.SizeXL;
        token.UniformlyMarginXXL = token.SizeXXL;
        token.MarginXXS = new Thickness(token.UniformlyMarginXXS);
        token.MarginXS = new Thickness(token.UniformlyMarginXS);
        token.MarginSM = new Thickness(token.UniformlyMarginSM);
        token.Margin = new Thickness(token.UniformlyMargin);
        token.MarginMD = new Thickness(token.UniformlyMarginMD);
        token.MarginLG = new Thickness(token.UniformlyMarginLG);
        token.MarginXL = new Thickness(token.UniformlyMarginXL);
        token.MarginXXL = new Thickness(token.UniformlyMarginXXL);
        token.SpacingXXS = token.SizeXXS;
        token.SpacingXS = token.SizeXS;
        token.SpacingSM = token.SizeSM;
        token.Spacing = token.Size;
        token.SpacingMD = token.SizeMD;
        token.SpacingLG = token.SizeLG;
        token.SpacingXL = token.SizeXL;
        token.SpacingXXL = token.SizeXXL;
        token.ControlPaddingHorizontal = token.UniformlyPadding;
        token.ControlPaddingHorizontalSM = token.UniformlyPaddingSM;
        token.PaddingContentHorizontalXS = token.UniformlyPaddingXS;
        token.PaddingContentHorizontalSM = token.UniformlyPaddingSM;
        token.PaddingContentHorizontal = token.UniformlyPadding;
        token.PaddingContentHorizontalLG = token.UniformlyPaddingMD;
        token.PaddingContentVerticalSM = token.UniformlyPaddingXXS;
        token.PaddingContentVertical = token.UniformlyPaddingXS;
        token.PaddingContentVerticalLG = token.UniformlyPaddingSM;
    }

    private static void ApplyMotion(DesignToken token)
    {
        token.MotionDurationFast = ArcMotionPresets.Fast;
        token.MotionDurationMid = ArcMotionPresets.Standard;
        token.MotionDurationSlow = ArcMotionPresets.Considered;
        token.MotionDurationVerySlow = ArcMotionPresets.CssSpringDuration;
        token.MotionDurationEnter = ArcMotionPresets.Standard;
        token.MotionDurationLeave = ArcMotionPresets.Exit;
        token.MotionEaseOut = ArcMotionPresets.CreateEnterEasing();
        token.MotionEaseIn = ArcMotionPresets.CreateExitEasing();
        token.MotionEaseInOut = ArcMotionPresets.CreateInOutEasing();
        token.MotionEaseEmphasized = ArcMotionPresets.CreateStandardEasing();
        token.MotionEasingEnter = token.MotionEaseOut;
        token.MotionEasingLeave = token.MotionEaseIn;
        token.StateTransitionDuration = ArcMotionPresets.Fast;
        token.StateTransitionDurationFast = ArcMotionPresets.Fast;
        token.StateTransitionDurationSlow = ArcMotionPresets.Standard;
        token.StateTransitionDurationPress = ArcMotionPresets.Instant;
        token.StateTransitionEasing = ArcMotionPresets.CreateStandardEasing();
    }
}
