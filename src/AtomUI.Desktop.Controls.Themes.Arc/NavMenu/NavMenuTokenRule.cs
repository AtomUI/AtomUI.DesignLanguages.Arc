using AtomUI.Media;
using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class NavMenuTokenRule : IControlTokenRule<ArcToken, NavMenuToken>
{
    private static readonly Color s_darkSelectionBg = Color.Parse("#323232");

    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<NavMenuToken> target)
    {
        var token     = target.Own;
        var global    = target.Global;
        var lang      = context.Language;

        token.ActiveBarScaleX = 1.0d;
        token.ActiveBarHeight = global.LineWidthFocus;
        token.ItemContentMargin = new Thickness(
            global.UniformlyMarginXXS,
            0,
            global.UniformlyMarginXXS,
            global.UniformlyMarginXXS);

        token.ItemBorderRadius            = global.BorderRadius;
        token.SubMenuItemBorderRadius     = global.BorderRadius;
        token.ItemColor                   = global.ColorText;
        token.ItemHoverColor              = global.ColorText;
        token.HorizontalItemHoverColor    = global.ColorText;
        token.GroupTitleColor             = global.ColorTextTertiary;
        token.ItemBg                      = global.ColorBgContainer;
        token.ItemHoverBg                 = context.Language.SurfaceMuted;
        token.ItemActiveBg                = global.ColorFill;
        token.SubMenuItemBg               = Colors.Transparent;
        token.ItemSelectedBg              = context.Language.ControlOnSubtle;
        token.ItemSelectedColor = ColorContrast.OnSurface(global.ColorText,
            token.ItemSelectedBg, global.ColorBgContainer);
        token.HorizontalItemSelectedBg    = Colors.Transparent;
        token.HorizontalItemSelectedColor = ColorContrast.OnSurface(global.ColorPrimaryText,
            token.HorizontalItemSelectedBg, global.ColorBgContainer);

        token.ItemDisabledColor = global.ColorTextDisabled;

        token.DangerItemColor         = global.ColorError;
        token.DangerItemHoverColor    = global.ColorErrorHover;
        token.DangerItemSelectedColor = global.ColorError;
        token.DangerItemActiveBg      = global.ColorErrorBg;
        token.DangerItemSelectedBg    = global.ColorErrorBg;

        token.ItemContentPadding   = new Thickness(global.UniformlyPaddingSM, global.UniformlyPaddingXXS);
        token.ItemMargin           = new Thickness(0, 0, global.UniformlyMarginXXS, 0);
        token.ItemHeight           = global.ControlHeightSM;
        token.GroupTitleLineHeight = global.ControlHeight;
        token.CollapsedWidth       = global.ControlHeight * 2;
        token.InlineCollapsedWidth = 44.0;
        token.IconMargin           = new Thickness(0, 0, global.UniformlyMarginXS, 0);
        token.CollapsedIconSize    = global.IconSizeLG;
        token.GroupTitleFontSize   = global.FontSizeSM;

        token.DarkMenuBg                  = Color.Parse("#191919");
        token.DarkMenuPopupBg             = Color.Parse("#191919");
        token.DarkSubMenuItemBg           = Colors.Transparent;
        token.DarkItemBg                  = Colors.Transparent;
        token.DarkItemColor               = Color.Parse("#F2F2F2");
        token.DarkGroupTitleColor         = Color.Parse("#8F8F8F");
        token.DarkItemDisabledColor       = Color.Parse("#757575");
        token.DarkItemHoverColor          = Color.Parse("#F2F2F2");
        token.DarkItemHoverBg             = Color.Parse("#242424");
        token.DarkItemSelectedBg          = context.Variant.IsDark ? lang.ControlOnSubtle : s_darkSelectionBg;
        token.DarkItemSelectedColor = ColorContrast.OnSurface(Color.Parse("#F2F2F2"), token.DarkItemSelectedBg, token.DarkMenuBg);
        token.DarkDangerItemColor         = global.ColorError;
        token.DarkDangerItemHoverColor    = global.ColorErrorHover;
        token.DarkDangerItemSelectedBg    = global.ColorError;
        token.DarkDangerItemActiveBg      = global.ColorErrorActive;
        token.DarkDangerItemSelectedColor = ColorContrast.OnSolid(Colors.White, token.DarkDangerItemSelectedBg);

        token.MenuHorizontalHeight       = global.ControlHeight;
        token.HorizontalItemMargin       = new Thickness(global.UniformlyPaddingSM, 0);
        token.HorizontalLineHeight       = token.MenuHorizontalHeight;
        token.HorizontalItemBorderRadius = global.BorderRadius;
        token.HorizontalItemHoverBg      = lang.SurfaceMuted;

        token.MenuArrowSize = global.FontSize / 7 * 5;
        token.MenuSubMenuBg = global.ColorBgElevated;
        token.ItemIconSize  = global.IconSize;

        token.MenuPopupMinWidth               = 160.0;
        token.MenuPopupMaxWidth               = 800.0;
        token.MenuPopupMaxHeight              = token.ItemHeight * 8;
        token.TopLevelItemPopupMarginToAnchor = global.UniformlyMarginXXS;

        token.MenuPopupBg               = global.ColorBgElevated;
        token.MenuPopupShadows          = global.BoxShadowsTertiary;
        token.MenuPopupContentPadding   = new Thickness(global.SizeXS);
        token.VerticalItemsPanelSpacing = 2;
        token.VerticalChildItemsMargin  = new Thickness(0, 0, 0, global.UniformlyMarginXXS);

        token.InlineItemIndentUnit       = global.SizeMD;
        token.VerticalMenuContentPadding = new Thickness(0, global.UniformlyMarginXXS, 0, 0);

        token.ItemSelectedPathColor      = token.ItemSelectedColor;
        token.ItemPressedBg              = token.ItemSelectedBg;
        token.DarkItemSelectedPathColor  = token.DarkItemSelectedColor;
        token.DarkItemPressedBg          = token.DarkItemSelectedBg;
        token.HorizontalActiveBarColor   = token.HorizontalItemSelectedColor;
    }
}
