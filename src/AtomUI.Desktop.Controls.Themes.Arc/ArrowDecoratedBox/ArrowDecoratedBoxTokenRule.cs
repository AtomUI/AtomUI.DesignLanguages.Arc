using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class ArrowDecoratedBoxTokenRule : IControlTokenRule<ArcToken, ArrowDecoratedBoxToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<ArrowDecoratedBoxToken> target)
    {
        var token   = target.Own;
        var global  = target.Global;
        var overlay = ArcOverlayValues.From(context.Language, global);

        token.ArrowSize              = global.SizePopupArrow;
        token.ArrowTipRadius         = global.BorderRadiusXS.TopLeft;
        token.ArrowBaseRadius        = Math.Min(4.0, global.BorderRadiusOuter.TopLeft);
        token.ArrowStrokeColor       = overlay.BorderColor;
        token.ArrowStrokeThickness   = global.LineWidth;
        token.ContentBorderColor     = overlay.BorderColor;
        token.ContentBorderThickness = new Thickness(global.LineWidth);
        token.ContentPadding         = global.PaddingXS;
        token.ContentMinHeight       = global.ControlHeight;
    }
}
