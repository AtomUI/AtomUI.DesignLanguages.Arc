using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class TreeViewFlyoutPresenterTokenRule : IControlTokenRule<ArcToken, TreeViewFlyoutPresenterToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<TreeViewFlyoutPresenterToken> target)
    {
        var token     = target.Own;
        var global    = target.Global;
        var overlay   = ArcOverlayValues.From(context.Language, global);

        PopupCornerTokenCalculator.Calculate(in context, global, token);
        token.PopupMinWidth       = 140;
        token.PopupMaxWidth       = 800;
        token.PopupMinHeight      = global.ControlHeightSM * 3;
        token.PopupMaxHeight      = global.ControlHeightSM * 24;
        token.PopupContentPadding = new Thickness(global.SizeXS);
        token.PopupBgColor        = overlay.Background;
    }
}
