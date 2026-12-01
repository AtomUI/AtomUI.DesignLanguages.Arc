using AtomUI.Desktop.Controls.DesignTokens;
using AtomUI.DesignLanguages.Arc;
using AtomUI.Media;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class DataGridTokenRule : IControlTokenRule<ArcToken, DataGridToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<DataGridToken> target)
    {
        var token  = target.Own;
        var global = target.Global;

        var header = context.Language.SurfaceMuted;
        var row = global.ColorBgContainer;
        var selected = ColorUtils.OnBackground(context.Language.ControlOnSubtle, row);
        var selectedHover = ColorUtils.OnBackground(global.ColorFillSecondary, selected);
        var radius = new CornerRadius(context.Language.PanelRadius);
        var padding = RowPadding(global.Size, 52, global.FontHeight, global.LineWidth);
        var mediumPadding = RowPadding(global.SizeSM, global.ControlHeight, global.FontHeight, global.LineWidth);
        var smallPadding = RowPadding(global.SizeXS, global.ControlHeightSM, global.FontHeightSM, global.LineWidth);
        var hoverFillSolid  = ColorUtils.OnBackground(global.ColorFillTertiary, row);
        var headerHoverBg   = ColorUtils.OnBackground(global.ColorFillSecondary, header);
        var headerActiveBg  = ColorUtils.OnBackground(global.ColorFill, header);

        token.HeaderBg                = header;
        token.HeaderColor             = global.ColorText;
        token.HeaderSortActiveBg      = headerActiveBg;
        token.HeaderSortHoverBg       = headerHoverBg;
        token.BodySortBg              = header;
        token.RowHoverBg              = hoverFillSolid;
        token.RowSelectedBg           = selected;
        token.RowSelectedHoverBg      = selectedHover;
        token.RowExpandedBg           = header;
        token.CellPadding             = padding;
        token.CellPaddingMD           = mediumPadding;
        token.CellPaddingSM           = smallPadding;
        token.BorderColor             = global.ColorBorderSecondary;
        token.HeaderBorderRadius      = radius;
        token.FooterBg                = header;
        token.FooterColor             = global.ColorTextHeading;
        token.CellFontSize            = global.FontSize;
        token.CellFontSizeMD          = global.FontSize;
        token.CellFontSizeSM          = global.FontSizeSM;
        token.HeaderSplitColor        = global.ColorBorderSecondary;
        token.FixedHeaderSortActiveBg = headerActiveBg;
        token.HeaderFilterHoverBg     = headerHoverBg;

        token.FilterDropdownMenuBg = global.ColorBgElevated;
        token.FilterDropdownBg     = global.ColorBgElevated;
        token.ExpandIconBg         = row;
        token.SelectionColumnWidth = global.ControlHeight;

        token.ExpandIconMargin = new Thickness(0, Math.Max(0, (global.FontHeight - global.ControlInteractiveSize) / 2), 0, 0);
        token.HeaderIconColor = global.ColorIcon;
        token.HeaderIconHoverColor = global.ColorIconHover;

        var expandHalfInner = Math.Max(0, global.ControlInteractiveSize / 2 - global.LineWidth);
        var expandSize      = expandHalfInner * 2 + global.LineWidth * 3;
        token.ExpandIconHalfInner       = expandHalfInner;
        token.ExpandIconSize            = expandSize;
        token.RowReorderIndicatorSize   = global.SizeMD;
        token.ExpandIconScale           = expandSize > 0 ? global.ControlInteractiveSize / expandSize : 1;
        token.SortIconSize              = global.FontHeight / 2.5;
        token.SortIndicatorLayoutMargin = new Thickness(global.UniformlyMarginXS, 0, 0, 0);
        token.FilterIndicatorPadding    = new Thickness(global.UniformlyPaddingXXS, global.UniformlyPaddingXS);

        token.TableFontSize                  = token.CellFontSize;
        token.TableBg                        = row;
        token.TableRadius                    = token.HeaderBorderRadius;
        token.TablePadding                   = token.CellPadding;
        token.TablePaddingMiddle             = token.CellPaddingMD;
        token.TablePaddingSmall              = token.CellPaddingSM;
        token.TableBorderColor               = token.BorderColor;
        token.TableHeaderTextColor           = token.HeaderColor;
        token.TableHeaderBg                  = token.HeaderBg;
        token.TableFooterTextColor           = token.FooterColor;
        token.TableFooterBg                  = token.FooterBg;
        token.TableHeaderCellSplitColor      = token.HeaderSplitColor;
        token.TableHeaderSortBg              = token.HeaderSortActiveBg;
        token.TableHeaderSortHoverBg         = token.HeaderSortHoverBg;
        token.TableBodySortBg                = token.BodySortBg;
        token.TableFixedHeaderSortActiveBg   = token.FixedHeaderSortActiveBg;
        token.TableHeaderFilterActiveBg      = token.HeaderFilterHoverBg;
        token.TableFilterDropdownBg          = token.FilterDropdownBg;
        token.TableRowHoverBg                = token.RowHoverBg;
        token.TableSelectedRowBg             = token.RowSelectedBg;
        token.TableTopLeftColumnCornerRadius = new CornerRadius(radius.TopLeft, 0, 0, 0);

        token.TableFontSizeMiddle       = token.CellFontSizeMD;
        token.TableFontSizeSmall        = token.CellFontSizeSM;
        token.TableSelectionColumnWidth = token.SelectionColumnWidth;
        token.TableExpandIconBg         = token.ExpandIconBg;
        token.TableExpandColumnWidth    = global.ControlInteractiveSize + global.UniformlyPadding * 2;
        token.TableExpandedRowBg        = token.RowExpandedBg;

        token.TableFilterDropdownWidth               = 120;
        token.TableFilterDropdownHeight              = 264;
        token.TableFilterDropdownSearchWidth         = 140;
        token.TableFilterButtonSpacing               = global.UniformlyMarginXS;
        token.TableFilterButtonContainerMargin       = new Thickness(0, global.UniformlyMarginXS, 0, 0);
        token.TableFilterButtonLayoutSeparatorMargin = new Thickness(0, global.UniformlyMarginXXS, 0, 0);
        token.TableFilterDropdownPadding             = global.PaddingXS;
        token.LeftFrozenShadows = new BoxShadows(new BoxShadow
        {
            OffsetX = 10,
            OffsetY = 0,
            Blur    = 8,
            Spread  = -8,
            IsInset = true,
            Color   = global.ColorSplit
        });
        token.RightFrozenShadows = new BoxShadows(new BoxShadow
        {
            OffsetX = -10,
            OffsetY = 0,
            Blur    = 8,
            Spread  = -8,
            IsInset = true,
            Color   = global.ColorSplit
        });
        token.ColumnReorderActiveBg = headerHoverBg;

        token.PaginationMargin        = new Thickness(0, global.UniformlyMarginSM);
        token.PaginationMarginSM      = new Thickness(0, global.UniformlyMarginXS);
        token.PaginationPanelMargin   = new Thickness(global.UniformlyMarginSM, 0);
        token.PaginationPanelMarginSM = new Thickness(global.UniformlyMarginXS, 0);

        var selection = new SurfaceStateInputs(global.ColorText,
            target.FromOwn(nameof(token.TableSelectedRowBg), token.TableSelectedRowBg),
            target.FromOwn(nameof(token.RowSelectedHoverBg), token.RowSelectedHoverBg));
        target.SetSelectedRow(selection, ColorContrast.FitTextOnFixedFills);
    }

    private static Thickness RowPadding(double horizontal, double height, double lineHeight, double borderWidth) =>
        new(horizontal, Math.Max(0, (height - lineHeight) / 2 - borderWidth));
}
