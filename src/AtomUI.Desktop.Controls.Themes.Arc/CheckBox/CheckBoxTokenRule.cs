using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class CheckBoxTokenRule : IControlTokenRule<ArcToken, CheckBoxToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<CheckBoxToken> target)
    {
        var global = target.Global;
        var own = target.Own;
        global.BorderRadiusSM = new CornerRadius(5);
        global.ColorBorder = context.Language.BorderStrong;
        global.ColorWhite = context.Language.ControlGlyph;
        own.CheckIndicatorSize = 18;
        own.CheckedMarkSize = 12;
        own.IndicatorTristateMarkSize = 8;
        own.IndicatorTristateMarkHeight = 2;
        own.IndicatorHoverBorderColor = context.Language.ControlOn;
        own.TextMargin = new Thickness(global.SizeXS, 0);
        own.IndicatorTristateMarkColor = context.Language.ControlOn;
    }
}
