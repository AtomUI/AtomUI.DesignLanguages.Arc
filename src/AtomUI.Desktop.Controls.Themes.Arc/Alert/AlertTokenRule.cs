using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class AlertTokenRule : IControlTokenRule<ArcToken, AlertToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<AlertToken> target)
    {
        var token  = target.Own;
        var global = target.Global;

        token.DefaultPadding            = new Thickness(12, global.PaddingContentVertical);
        token.WithDescriptionPadding    = new Thickness(global.UniformlyPadding, global.UniformlyPaddingSM);
        token.IconDefaultMargin         = new Thickness(0, 0, global.UniformlyMarginXS, 0);
        token.IconWithDescriptionMargin = new Thickness(0, 0, global.UniformlyMarginSM, 0);
        token.ExtraElementMargin        = new Thickness(global.UniformlyMarginXS, 0, 0, 0);
        token.DescriptionLabelMargin    = new Thickness(0, global.UniformlyMarginXXS, 0, 0);

        token.CloseIconSize           = global.IconSize;
        token.DefaultIconSize         = global.IconSize;
        token.WithDescriptionIconSize = global.IconSizeLG;

        token.TextFontWeight      = FontWeight.Normal;
        token.InfoMessageColor    = global.ColorText;
        token.SuccessMessageColor = global.ColorText;
        token.WarningMessageColor = global.ColorText;
        token.ErrorMessageColor   = global.ColorText;

        token.InfoIconColor    = global.ColorInfo;
        token.SuccessIconColor = global.ColorSuccess;
        token.WarningIconColor = global.ColorWarning;
        token.ErrorIconColor   = global.ColorError;
    }
}
