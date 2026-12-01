using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class RadioButtonTokenRule : IControlTokenRule<ArcToken, RadioButtonToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<RadioButtonToken> target)
    {
        var global = target.Global;
        var own = target.Own;
        var arc = context.Language;
        global.ColorBorder = arc.BorderStrong;
        own.RadioSize = 17;
        own.DotSize = 7;
        own.DotPadding = 4;
        own.DotColorDisabled = global.ColorTextDisabled;
        own.RadioColor = arc.ControlGlyph;
        own.RadioBgColor = arc.ControlOn;
        own.RadioCheckedColor = arc.ControlGlyph;
        own.IndicatorHoverBorderColor = arc.ControlOn;
        own.TextMargin = new Thickness(global.SizeXS, 0);
    }
}
