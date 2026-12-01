using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class TreeSelectTokenRule : IControlTokenRule<ArcToken, TreeSelectToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<TreeSelectToken> target)
    {
        var global = target.Global;
        var own = target.Own;
        var arc = context.Language;
        ArcSelectTokens.Apply(arc, global, own);
        own.HeaderHeight = global.ControlHeightSM;
        own.NodeHoverBg = arc.SurfaceMuted;
        own.NodeSelectedBg = arc.ControlOnSubtle;
        own.NodeSelectedColor = global.ColorText;
        own.TreeItemMargin = new Thickness(0, global.LineWidth);
        own.TreeItemHeaderPadding = ArcSelectTokens.OptionPadding(global);
        own.TreeItemHeaderMargin = new Thickness(0);
        own.TreeNodeSwitcherMargin = new Thickness(0, 0, global.SizeXXS, 0);
        own.TreeNodeIconMargin = new Thickness(0, 0, global.SizeXS, 0);
        own.FilterHighlightColor = global.ColorPrimaryText;
        own.MinPopupWidth = 280;
        own.PopupContentPadding = new Thickness(global.SizeXXS);
    }
}
