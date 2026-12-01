using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class DatePickerTokenRule : IControlTokenRule<ArcToken, DatePickerToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<DatePickerToken> target)
    {
        ArcDatePickerTokens.Apply(context.Language, target.Global, target.Own);
        target.Own.HeaderBorderThickness = new Thickness(0, 0, 0, target.Global.LineWidth);
    }
}

[ControlTokenRule]
internal sealed class RangeDatePickerTokenRule : IControlTokenRule<ArcToken, RangeDatePickerToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<RangeDatePickerToken> target)
    {
        var global = target.Global;
        var own = target.Own;
        ArcDatePickerTokens.Apply(context.Language, global, own);
        own.RangePickerArrowMargin = new Thickness(global.SizeXS, 0);
        own.RangePickerIndicatorThickness = global.LineWidthBold;
        own.RangePanelSpacing = global.Size;
    }
}

internal static class ArcDatePickerTokens
{
    internal static void Apply(ArcToken arc, DesignToken global, AbstractDatePickerToken own)
    {
        ArcTimeViewTokens.Apply(arc, global, own);
        own.HeaderMargin = new Thickness(0);
        own.PanelContentPadding = new Thickness(global.SizeSM);
        own.ButtonsPanelMargin = new Thickness(0, global.SizeXS, 0, 0);
    }
}
