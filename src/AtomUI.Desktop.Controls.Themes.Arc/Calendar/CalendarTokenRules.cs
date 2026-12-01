using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class CalendarTokenRule : IControlTokenRule<ArcToken, CalendarToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<CalendarToken> target)
    {
        var global = target.Global;
        var own = target.Own;
        ArcCalendarTokens.Apply(context.Language, global, own);
        own.YearMonthCellWidth = global.ControlHeightLG * 1.5;
        own.MiniContentHeight = own.WeekHeaderHeight + 6 * (global.ControlHeightSM + global.SizeXXS);
        own.FullCellMinHeight = ArcCalendarTokens.FullCellMinHeight(global);
    }
}

[ControlTokenRule]
internal sealed class LunarCalendarTokenRule : IControlTokenRule<ArcToken, LunarCalendarToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<LunarCalendarToken> target)
    {
        var global = target.Global;
        var own = target.Own;
        ArcCalendarTokens.Apply(context.Language, global, own);
        own.MiniDateCellSize = global.ControlHeightLG;
        own.MiniMonthCellWidth = global.ControlHeightLG * 2;
        own.SecondaryTextFontSize = global.FontSizeSM;
        own.SecondaryTextLineHeight = global.FontHeightSM;
        own.MiniDateCellPadding = new Thickness(0, global.SizeXXS / 2);
        own.MiniDateCellCornerRadius = global.BorderRadiusSM;
        own.MiniDateCellHeight = Math.Max(own.MiniDateCellSize,
            global.FontHeight + own.SecondaryTextLineHeight + own.MiniDateCellPadding.Top + own.MiniDateCellPadding.Bottom);
        own.MiniContentHeight = own.WeekHeaderHeight + 6 * (own.MiniDateCellHeight + global.SizeXXS);
        own.SecondaryTextColor = global.ColorTextSecondary;
        own.WeekendTextColor = global.ColorErrorText;
        own.HolidayMarkerColor = global.ColorError;
        own.WorkdayMarkerColor = global.ColorTextTertiary;
        own.MarkerSize = global.SizeXXS;
        own.MarkerMargin = new Thickness(0, 0, global.SizeXXS, 0);
        own.MarkerCornerRadius = new CornerRadius(own.MarkerSize / 2);
        own.FullCellMinHeight = ArcCalendarTokens.FullCellMinHeight(global) + own.SecondaryTextLineHeight;
        own.RangeBarTopOffset = global.ControlHeightSM + own.SecondaryTextLineHeight + global.SizeXXS;
    }
}

internal static class ArcCalendarTokens
{
    internal static void Apply(ArcToken arc, DesignToken global, AbstractCalendarToken own)
    {
        own.FullBg = global.ColorBgContainer;
        own.FullPanelBg = global.ColorBgElevated;
        own.ItemActiveBg = arc.ControlOnSubtle;
        own.ItemActiveColor = global.ColorText;
        own.YearControlWidth = 84;
        own.MonthControlWidth = 72;
        own.WeekHeaderHeight = global.ControlHeightXS;
        own.WeekHeaderPadding = new Thickness(0, 0, global.SizeSM, global.SizeXXS);
        own.FullCellMargin = new Thickness(global.SizeXXS, 0);
        own.FullCellPadding = new Thickness(global.SizeXS, global.SizeXXS, global.SizeXS, 0);
        own.FullCellBorderThickness = new Thickness(0, global.LineWidth, 0, 0);
        own.RangeBarHeight = Math.Max(0, global.ControlHeightSM - global.SizeXXS);
        own.RangeBarGap = global.SizeXXS / 2;
        own.RangeBarLabelPadding = new Thickness(global.SizeXS, 0);
    }

    internal static double FullCellMinHeight(DesignToken global) =>
        global.ControlHeightSM + 3 * (global.FontHeightSM + global.SizeXXS) + global.SizeXS;
}
