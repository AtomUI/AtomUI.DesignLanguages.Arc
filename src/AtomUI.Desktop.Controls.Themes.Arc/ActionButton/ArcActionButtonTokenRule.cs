using AtomUI.DesignLanguages.Arc;
using AtomUI.Desktop.Controls.Arc;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class ArcActionButtonTokenRule : IControlTokenRule<ArcToken, ActionButtonToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<ActionButtonToken> target)
    {
        var own = target.Own;
        var global = target.Global;
        own.ContentPadding = new Thickness(global.SizeMD, 0);
        own.FrameBorderThickness = new Thickness(global.LineWidth);
        own.LabelMinHeight = Math.Ceiling(global.FontSize * global.RelativeLineHeight);
        own.LabelWeight = FontWeight.Medium;
        own.GlyphSize = 17;
        own.SpinnerSize = global.IconSize;
        own.SpinnerStrokeWidth = 1.5;
        own.SpinnerSweepAngle = 270;
        own.DisabledOpacity = 0.7;
        own.LabelExitDuration = ArcMotionPresets.ActionButtonLabelExit;
        own.WidthMorphDuration = ArcMotionPresets.ActionButtonWidthSettle;
        own.SettleDuration = ArcMotionPresets.ActionButtonGlyphSettle;
        own.CheckDrawDelay = ArcMotionPresets.ActionButtonCheckDelay;
        own.SpinnerPeriod = ArcMotionPresets.ActionButtonSpinnerPeriod;
        own.SettleEasing = ArcMotionPresets.CreateActionButtonSettleEasing();
        own.LabelRise = 2;
        own.ArrowEnterDistance = 6;
        own.ArrowExitDistance = 8;
        own.HiddenGlyphScale = 0.6;
        own.GlyphBlurRadius = 2;
        own.PressScale = 0.97;
        own.WidePressScale = 0.985;
        own.WidePressThreshold = 220;
    }
}
