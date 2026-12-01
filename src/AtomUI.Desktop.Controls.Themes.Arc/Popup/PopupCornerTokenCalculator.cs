using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Arc;

internal static class PopupCornerTokenCalculator
{
    public static void Calculate(in TokenEvaluationContext<ArcToken> context, DesignToken global, AbstractPopupCornerToken token)
    {
        token.PopupCornerRadius = new CornerRadius(ArcOverlayValues.MenuPopupRadius);
    }
}
