using AtomUI.DesignLanguages.Arc;
using AtomUI.Desktop.Controls.Arc;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class ArcCopyButtonTokenRule : IControlTokenRule<ArcToken, CopyButtonToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<CopyButtonToken> target)
    {
        var own = target.Own;
        own.ButtonHeight = 32;
        own.ContentPadding = new Thickness(12, 0);
        own.FrameThickness = new Thickness(target.Global.LineWidth);
        own.ButtonRadius = new CornerRadius(14);
        own.ContentSpacing = 8;
        own.GlyphSize = 16;
        own.LabelSize = 13;
        own.LabelLetterSpacing = own.LabelSize * -0.01;
        own.DisabledOpacity = 0.5;
        own.LabelSlide = 3;
        own.HiddenGlyphScale = 0.7;
        own.PressScale = 0.97;
        own.ExitDuration = ArcMotionPresets.Instant;
        own.LabelEnterDuration = ArcMotionPresets.Standard;
        own.LabelEnterDelay = TimeSpan.FromMilliseconds(40);
        own.SettleDuration = ArcMotionPresets.ActionButtonGlyphSettle;
        own.CheckDrawDuration = ArcMotionPresets.Standard;
        own.CheckDrawDelay = TimeSpan.FromMilliseconds(60);
        own.SettleEasing = ArcMotionPresets.CreateActionButtonSettleEasing();
        own.HoverBackground = context.Language.SurfaceMuted;
    }
}
