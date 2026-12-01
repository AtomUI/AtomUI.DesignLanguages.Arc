using AtomUI.Desktop.Controls.Arc;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class ActionButtonTokenRule : IControlTokenRule<LanguageDesignToken, ActionButtonToken>
{
    public void Apply(in TokenEvaluationContext<LanguageDesignToken> context,
        ControlTokenTarget<ActionButtonToken> target)
    {
        var own = target.Own;
        var global = target.Global;
        own.ContentPadding = new Thickness(global.SizeMD, 0);
        own.FrameBorderThickness = new Thickness(global.LineWidth);
        own.LabelMinHeight = Math.Ceiling(global.FontSize * global.RelativeLineHeight);
        own.LabelWeight = FontWeight.Normal;
        own.GlyphSize = global.IconSize;
        own.SpinnerSize = global.IconSize;
        own.SpinnerStrokeWidth = global.LineWidth;
        own.SpinnerSweepAngle = 270;
        own.DisabledOpacity = 0.6;
        own.LabelExitDuration = global.StateTransitionDurationFast;
        own.WidthMorphDuration = global.MotionDurationMid;
        own.SettleDuration = global.MotionDurationMid;
        own.CheckDrawDelay = TimeSpan.Zero;
        own.SpinnerPeriod = global.MotionDurationVerySlow;
        own.SettleEasing = global.MotionEaseOut;
        own.LabelRise = 0;
        own.ArrowEnterDistance = 0;
        own.ArrowExitDistance = 0;
        own.HiddenGlyphScale = 1;
        own.GlyphBlurRadius = 0;
        own.PressScale = 1;
        own.WidePressScale = 1;
        own.WidePressThreshold = 0;
    }
}
