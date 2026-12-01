using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class DateViewerTokenRule : IControlTokenRule<ArcToken, DateViewerToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<DateViewerToken> target)
    {
        ArcDateViewerTokens.Apply(context.Language, target.Global, target.Own);
        target.Own.FooterBorderThickness = new Thickness(0, target.Global.LineWidth, 0, 0);
    }
}

[ControlTokenRule]
internal sealed class RangeDateViewerTokenRule : IControlTokenRule<ArcToken, RangeDateViewerToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<RangeDateViewerToken> target)
    {
        ArcDateViewerTokens.Apply(context.Language, target.Global, target.Own);
        target.Own.PanelSpacing = target.Global.Size;
    }
}

internal static class ArcDateViewerTokens
{
    internal static void Apply(ArcToken arc, DesignToken global, AbstractDateViewerToken own)
    {
        own.PanelBg = global.ColorBgElevated;
        own.CellHoverBg = arc.SurfaceMuted;
        own.CellRangeBg = arc.ControlOnSubtle;
        own.CellRangeColor = global.ColorText;
        own.CellCornerRadius = global.BorderRadiusSM;
        own.CellTodayBg = Colors.Transparent;
        own.CellTodayColor = global.ColorPrimaryText;
        own.CellTodayBorderColor = arc.ControlOn;
        own.HeaderTitleFontWeight = FontWeight.SemiBold;
        own.WeekHeaderHeight = global.ControlHeightXS;
        own.WeekHeaderFontWeight = FontWeight.Medium;
        own.CellActiveColor = global.ColorPrimaryText;
        own.CellHeight = global.ControlHeightSM;
        own.CellWidth = global.ControlHeightSM;
        own.CellRowHeight = own.CellHeight + global.SizeXXS;
        own.PeriodCellWidth = global.ControlHeightLG * 1.5;
        own.PeriodCellPadding = new Thickness(global.SizeXS, 0);
        own.ContentCellMinHeight = ArcCalendarTokens.FullCellMinHeight(global);
        own.ContentCellSurfaceMargin = new Thickness(global.SizeXXS, 0);
        own.ContentCellTopBorderThickness = new Thickness(0, global.LineWidth, 0, 0);
        own.ContentCellValueMargin = new Thickness(global.SizeXS, global.SizeXXS, global.SizeXS, 0);
        own.ContentCellContentMargin = new Thickness(global.SizeXS, 0);
        own.PanelPadding = new Thickness(0);
        own.HeaderHorizontalPadding = new Thickness(global.SizeSM, 0);
        own.DateBodyPadding = new Thickness(global.SizeSM, global.SizeXXS);
        own.HeaderBorderThickness = new Thickness(0, 0, 0, global.LineWidth);
        own.PanelWidth = 7 * (own.CellWidth + global.SizeXXS) + own.DateBodyPadding.Left + own.DateBodyPadding.Right;
        own.WeekNumberOpacity = 0.5;
    }
}
