using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class LineEditTokenRule : IControlTokenRule<ArcToken, LineEditToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<LineEditToken> target)
    {
        var global = target.Global;
        var own = target.Own;
        ArcInputTokens.Apply(context.Language, global);
        own.InputFontSize = global.FontSize;
        own.InputFontSizeSM = global.FontSizeSM;
        own.InputFontSizeLG = global.FontSizeLG;
        own.TransparentOutlineBorder = false;
        own.BottomOutlineBorder = false;
    }
}

[ControlTokenRule]
internal sealed class SearchEditTokenRule : IControlTokenRule<ArcToken, SearchEditToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<SearchEditToken> target)
    {
        ArcInputTokens.Apply(context.Language, target.Global);
        target.Own.InputFontSizeSM = target.Global.FontSizeSM;
    }
}

[ControlTokenRule]
internal sealed class TextBoxTokenRule : IControlTokenRule<ArcToken, TextBoxToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<TextBoxToken> target)
    {
        var global = target.Global;
        ArcInputTokens.Apply(context.Language, global);
        target.Own.ContentPadding = global.InputPadding;
        target.Own.ContentPaddingSM = global.InputPaddingSM;
        target.Own.ContentPaddingLG = global.InputPaddingLG;
    }
}

[ControlTokenRule]
internal sealed class TextAreaTokenRule : IControlTokenRule<ArcToken, TextAreaToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<TextAreaToken> target)
    {
        var global = target.Global;
        var own = target.Own;
        ArcInputTokens.Apply(context.Language, global);
        own.ResizeIndicatorLineColor = global.ColorTextTertiary;
        own.ResizeHandleSize = global.SizeSM;
        own.RightAddOnPadding = new Thickness(0, 0, global.InputPadding.Right, 0);
        own.RightAddOnPaddingSM = new Thickness(0, 0, global.InputPaddingSM.Right, 0);
        own.RightAddOnPaddingLG = new Thickness(0, 0, global.InputPaddingLG.Right, 0);
        own.LeftInnerAddOnMargin = new Thickness(0, 0, global.SizeXXS, 0);
        own.TransparentOutlineBorder = false;
        own.BottomOutlineBorder = false;
    }
}

[ControlTokenRule]
internal sealed class OtpLineEditTokenRule : IControlTokenRule<ArcToken, OtpLineEditToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<OtpLineEditToken> target)
    {
        var global = target.Global;
        var own = target.Own;
        ArcInputTokens.Apply(context.Language, global);
        own.CellWidth = global.ControlHeight;
        own.CellWidthSM = global.ControlHeightSM;
        own.CellWidthLG = global.ControlHeightLG;
        own.CellGap = global.SizeXS;
        own.JoinCells = false;
    }
}
