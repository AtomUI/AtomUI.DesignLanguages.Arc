using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.DesignTokens;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.Arc;

internal readonly record struct ArcOverlayValues(Color Background, Color BorderColor, CornerRadius CornerRadius, BoxShadows Shadow)
{
    internal const double MenuPopupRadius = 20;
    internal const double MenuPopupPadding = 5;

    internal static ArcOverlayValues From(ArcToken arc, DesignToken global) =>
        new(global.ColorBgElevated, arc.Border, new CornerRadius(arc.PanelRadius), global.BoxShadowsTertiary);
}
