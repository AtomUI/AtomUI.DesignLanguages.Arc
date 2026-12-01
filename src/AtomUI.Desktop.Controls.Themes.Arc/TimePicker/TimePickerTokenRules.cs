using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class TimePickerTokenRule : IControlTokenRule<ArcToken, TimePickerToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<TimePickerToken> target) =>
        ArcTimePickerTokens.Apply(context.Language, target.Global, target.Own);
}

[ControlTokenRule]
internal sealed class RangeTimePickerTokenRule : IControlTokenRule<ArcToken, RangeTimePickerToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<RangeTimePickerToken> target)
    {
        var global = target.Global;
        var own = target.Own;
        ArcTimePickerTokens.Apply(context.Language, global, own);
        own.RangePickerArrowMargin = new Thickness(global.SizeXS, 0);
        own.RangePickerIndicatorThickness = global.LineWidthBold;
        own.RangeMarginToAnchor = global.SizeXS;
    }
}

internal static class ArcTimePickerTokens
{
    internal static void Apply(ArcToken arc, DesignToken global, AbstractTimePickerToken own)
    {
        ArcTimeViewTokens.Apply(arc, global, own);
        own.ButtonsMargin = new Thickness(0, global.SizeXS, 0, 0);
        own.ItemBackgroundInset = new Thickness(global.SizeXXS, global.LineWidth);
        own.CenterItemContent = true;
    }
}

internal static class ArcTimeViewTokens
{
    internal static void Apply(ArcToken arc, DesignToken global, AbstractTimeViewToken own)
    {
        ArcInputTokens.Apply(arc, global);
        own.ItemHeight = global.ControlHeightSM;
        own.ItemWidth = global.ControlHeightLG + global.SizeXS;
        own.PeriodHostWidth = own.ItemWidth;
        own.ItemPadding = new Thickness(Math.Max(0, (own.ItemWidth - own.ItemHeight) / 2), 0);
        own.ItemMargin = new Thickness(global.SizeXXS, 0);
        own.PopupArrowVisible = false;
    }
}
