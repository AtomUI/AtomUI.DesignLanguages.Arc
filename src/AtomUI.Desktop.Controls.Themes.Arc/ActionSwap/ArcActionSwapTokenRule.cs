using AtomUI.DesignLanguages.Arc;
using AtomUI.Desktop.Controls.Arc;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class ArcActionSwapTokenRule : IControlTokenRule<ArcToken, ActionSwapToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<ActionSwapToken> target)
    {
        var own = target.Own;
        var global = target.Global;
        var arc = context.Language;
        own.HeightSM = 32;
        own.HeightMD = 40;
        own.HeightLG = 44;
        own.PillPaddingSM = new Thickness(16, 0);
        own.PillPaddingMD = new Thickness(18, 0);
        own.PillPaddingLG = new Thickness(20, 0);
        own.FrameThickness = new Thickness(global.LineWidth);
        own.PillRadius = new CornerRadius(arc.PillRadius);
        own.GlyphSize = 16;
        own.GlyphGap = 8;
        own.SpinnerSize = 14;
        own.SpinnerStroke = 1.5;
        own.SpinnerTrackOpacity = 0.24;
        own.LabelSize = 13;
        own.DisabledOpacity = 0.6;
        own.PressScale = 0.97;
        own.WidePressScale = 0.985;
        own.LetterRise = 4;
        own.LetterBlur = 3;
        own.LetterStagger = TimeSpan.FromMilliseconds(16);
        own.MorphDuration = ArcMotionPresets.MorphVisualDuration;
        own.LabelEnterDuration = ArcMotionPresets.Standard;
        own.LabelExitDuration = ArcMotionPresets.Fast;
        own.PressDuration = ArcMotionPresets.Instant;
        own.ReleaseDuration = ArcMotionPresets.ActionButtonGlyphSettle;
        own.SpinnerPeriod = TimeSpan.FromMilliseconds(750);
        own.WipeDuration = TimeSpan.FromMilliseconds(360);
        own.WipeDelay = TimeSpan.FromMilliseconds(20);
        own.SettleEasing = ArcMotionPresets.CreateActionButtonSettleEasing();
        own.AccentForeground = arc.AccentForeground;
        own.NeutralHover = global.ColorTextSecondary;
        own.QuietHover = arc.SurfaceMuted;
        own.QuietHoverBorder = arc.BorderStrong;
        own.SuccessBackground = ArcThemeColor.MixOklabOpaque(arc.Surface, global.ColorSuccess, 0.10);
        own.SuccessBorder = ArcThemeColor.MixOklabOpaque(arc.Border, global.ColorSuccess, 0.25);
        own.SuccessHoverBorder = ArcThemeColor.MixOklabOpaque(arc.Border, global.ColorSuccess, 0.42);
        own.WarningBackground = ArcThemeColor.MixOklabOpaque(arc.Surface, global.ColorWarning, 0.12);
        own.WarningBorder = ArcThemeColor.MixOklabOpaque(arc.Border, global.ColorWarning, 0.30);
        own.WarningHoverBorder = ArcThemeColor.MixOklabOpaque(arc.Border, global.ColorWarning, 0.48);
        own.DangerBackground = ArcThemeColor.MixOklabOpaque(arc.Surface, global.ColorError, 0.10);
        own.DangerBorder = ArcThemeColor.MixOklabOpaque(arc.Border, global.ColorError, 0.25);
        own.DangerHoverBorder = ArcThemeColor.MixOklabOpaque(arc.Border, global.ColorError, 0.42);
    }
}
