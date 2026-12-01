using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.Arc;

internal static class MenuPopupTokenCalculator
{
    public static void Calculate(in TokenEvaluationContext<ArcToken> context, DesignToken global, AbstractMenuPopupToken token)
    {
        var lang         = context.Language;
        var overlay      = ArcOverlayValues.From(lang, global);
        var popupPadding = ArcOverlayValues.MenuPopupPadding;
        var itemRadius   = Math.Max(0, ArcOverlayValues.MenuPopupRadius - global.LineWidth - popupPadding);

        token.DangerItemColor         = global.ColorError;
        token.DangerItemHoverColor    = global.ColorErrorHover;
        token.GroupTitlePadding       = new Thickness(11, global.UniformlyPaddingXXS);
        token.ItemBg                  = overlay.Background;
        token.ItemBorderRadius        = new CornerRadius(itemRadius);
        token.ItemColor               = global.ColorText;
        token.ItemDisabledColor       = global.ColorTextDisabled;
        token.ItemHeight              = global.ControlHeightSM;
        token.ItemHoverBg             = context.Language.SurfaceMuted;
        token.ItemHoverColor          = global.ColorText;
        token.ItemIconMarginInlineEnd = 10;
        token.ItemIconSize            = global.IconSize;
        token.ItemMargin              = new Thickness(0, 0, global.UniformlyMarginXXS, 0);
        token.ItemPaddingInline       = new Thickness(11, 0);
        token.KeyGestureColor         = global.ColorTextTertiary;
        token.MenuPopupBgColor        = overlay.Background;
        token.MenuPopupContentPadding = new Thickness(popupPadding);
        token.MenuPopupMaxWidth       = 800;
        token.MenuPopupMinWidth       = 192;
        token.MenuPopupShadows        = BuildPopupShadows(in overlay);
        token.SeparatorItemHeight     = global.LineWidth + 8;
    }

    internal static BoxShadows BuildPopupShadows(in ArcOverlayValues overlay)
    {
        var ring   = new BoxShadow { Spread = 1, Color = overlay.BorderColor };
        var shadow = overlay.Shadow;
        if (shadow.Count == 0)
        {
            return new BoxShadows(ring);
        }

        var rest = new BoxShadow[shadow.Count];
        for (var i = 0; i < shadow.Count; i++)
        {
            rest[i] = shadow[i];
        }

        return new BoxShadows(ring, rest);
    }
}
