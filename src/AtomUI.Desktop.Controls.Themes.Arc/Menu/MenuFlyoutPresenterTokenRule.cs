using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class MenuFlyoutPresenterTokenRule : IControlTokenRule<ArcToken, MenuFlyoutPresenterToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<MenuFlyoutPresenterToken> target)
    {
        var token   = target.Own;
        var global  = target.Global;
        var overlay = ArcOverlayValues.From(context.Language, global);

        MenuPopupTokenCalculator.Calculate(in context, global, token);
        token.MenuPopupBorderColor     = overlay.BorderColor;
        token.MenuPopupBorderThickness = new Thickness(global.LineWidth);
        token.MenuPopupShadows         = overlay.Shadow;
    }
}
