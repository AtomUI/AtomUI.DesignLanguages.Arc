using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class ComboBoxTokenRule : IControlTokenRule<ArcToken, ComboBoxToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<ComboBoxToken> target)
    {
        var global = target.Global;
        var own = target.Own;
        var arc = context.Language;
        ArcInputTokens.Apply(arc, global);
        own.PopupContentPadding = new Thickness(global.SizeXXS);
        own.ItemColor = global.ColorText;
        own.ItemHoverColor = global.ColorText;
        own.ItemSelectedColor = global.ColorText;
        own.ItemBgColor = global.ColorBgElevated;
        own.ItemHoverBgColor = arc.SurfaceMuted;
        own.ItemSelectedBgColor = arc.ControlOnSubtle;
        own.ItemDisabledColor = global.ColorTextDisabled;
        own.HandleHoverColor = global.ColorText;
        own.ItemPadding = new Thickness(global.SizeSM, 0);
        own.ItemHeight = global.ControlHeightSM;
        own.ItemMargin = new Thickness(0, global.LineWidth);
    }
}
