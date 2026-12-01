using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Languages;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class QRCodeTokenRule : IControlTokenRule<ArcToken, QRCodeToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<QRCodeToken> target)
    {
        var token            = target.Own;
        var global           = target.Global;
        var colorBgContainer = global.ColorBgContainer;

        token.QRCodeTextColor           = global.ColorText;
        token.QRCodeMaskBackgroundColor = Color.FromArgb(244, colorBgContainer.R, colorBgContainer.G, colorBgContainer.B);
    }
}
