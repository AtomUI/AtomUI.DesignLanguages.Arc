using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class HyperLinkButtonTokenRule : IControlTokenRule<ArcToken, HyperLinkButtonToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<HyperLinkButtonToken> target)
    {
        var own = target.Own;
        var global = target.Global;
        own.ContentFontSize = global.FontSize;
        own.ContentFontSizeSM = global.FontSizeSM;
        own.ContentFontSizeLG = global.FontSizeLG;
        own.ContentLineHeight = own.ContentFontSize * global.RelativeLineHeight;
        own.ContentLineHeightSM = own.ContentFontSizeSM * global.RelativeLineHeightSM;
        own.ContentLineHeightLG = own.ContentFontSizeLG * global.RelativeLineHeightLG;
        own.ContentPadding = ArcButtonTokens.Padding(global, global.ControlHeight, own.ContentLineHeight, global.Size);
        own.ContentPaddingSM = ArcButtonTokens.Padding(global, global.ControlHeightSM, own.ContentLineHeightSM, global.SizeSM);
        own.ContentPaddingLG = ArcButtonTokens.Padding(global, global.ControlHeightLG, own.ContentLineHeightLG, global.SizeMD);
        own.OnlyIconSize = global.IconSize;
        own.OnlyIconSizeSM = global.IconSize;
        own.OnlyIconSizeLG = global.IconSize;
        own.IconOnyPadding = ArcButtonTokens.IconPadding(global, global.ControlHeight, own.OnlyIconSize);
        own.IconOnyPaddingSM = ArcButtonTokens.IconPadding(global, global.ControlHeightSM, own.OnlyIconSizeSM);
        own.IconOnyPaddingLG = ArcButtonTokens.IconPadding(global, global.ControlHeightLG, own.OnlyIconSizeLG);
        own.IconMargin = new Thickness(0, 0, global.SizeXS, 0);
    }
}
