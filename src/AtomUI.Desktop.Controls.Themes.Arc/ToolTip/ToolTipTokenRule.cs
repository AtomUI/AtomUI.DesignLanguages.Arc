using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class ToolTipTokenRule : IControlTokenRule<ArcToken, ToolTipToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<ToolTipToken> target)
    {
        var token    = target.Own;
        var global   = target.Global;

        token.ToolTipMaxWidth      = 240;
        token.ToolTipFontSize      = global.FontSize;
        token.ToolTipMinHeight     = global.ControlHeightXS;
        token.ToolTipBackground    = global.ColorText;
        token.ToolTipColor         = global.ColorBgLayout;
        token.ToolTipCornerRadius  = global.BorderRadius;
        token.ContentPadding       = new Thickness(global.Size, global.SizeSM);
        token.MotionDuration       = global.MotionDurationFast;
        token.ToolTipShadows = global.BoxShadowsSecondary;
        token.MarginToAnchor       = 4;
        token.ArrowSize            = 10;
        token.ArrowTipRadius       = global.BorderRadiusXS.TopLeft;
        token.ArrowBaseRadius      = global.BorderRadiusXS.TopLeft;
        token.ArrowStrokeThickness = 0;
    }
}
