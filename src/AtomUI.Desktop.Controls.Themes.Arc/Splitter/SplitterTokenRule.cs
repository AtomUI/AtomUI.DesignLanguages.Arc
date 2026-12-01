using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class SplitterTokenRule : IControlTokenRule<ArcToken, SplitterToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<SplitterToken> target)
    {
        var token    = target.Own;
        var global   = target.Global;
        var language = context.Language;

        token.SplitBarDraggableSize          = 16;
        token.SplitBarSize                   = 1;
        token.SplitTriggerSize               = 6;
        token.SplitBarHandleSize             = token.SplitTriggerSize + global.FontSizeSM * 2;
        var collapseOffset                   = token.SplitBarSize / 2d + 1d;
        token.SplitBarCollapseOffset         = collapseOffset;
        token.SplitBarCollapseOffsetNegative = -(global.FontSizeSM + collapseOffset);
        token.SplitBarCollapseCrossOffset    = -token.SplitBarDraggableSize / 2d;

        token.HandleLineThickness    = token.SplitBarSize;
        token.HandleLineColor        = global.ColorBorderSecondary;
        token.HandleLineHoverColor   = language.Accent;
        token.HandleLineDragColor    = language.AccentStrong;
        token.HandleGripColor        = language.BorderStrong;
        token.HandleGripHoverColor   = language.Accent;
        token.HandleGripDragColor    = language.AccentStrong;
        token.HandleIconColor        = global.ColorTextSecondary;
        token.HandleIconHoverColor   = global.ColorText;
        token.HandleIconPressedColor = global.ColorText;
        token.HandleIconSize         = global.FontSizeSM;
    }
}
