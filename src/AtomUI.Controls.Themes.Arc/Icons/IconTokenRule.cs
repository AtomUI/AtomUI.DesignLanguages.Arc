using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Languages;
using Avalonia.Media;

namespace AtomUI.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class IconTokenRule : IControlTokenRule<ArcToken, IconToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<IconToken> target)
    {
        var own = target.Own;
        var global = target.Global;
        own.SecondaryStrokeColor = global.ColorIcon;
        own.SecondaryFillColor = context.Language.Accent;
        own.FallbackColor = global.ColorIcon;
        own.StrokeWidth = 2;
        own.StrokeLineCap = PenLineCap.Round;
        own.StrokeLineJoin = PenLineJoin.Round;
    }
}
