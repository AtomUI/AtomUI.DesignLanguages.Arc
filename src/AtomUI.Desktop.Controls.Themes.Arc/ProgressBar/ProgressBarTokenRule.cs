using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class ProgressBarTokenRule : IControlTokenRule<ArcToken, ProgressBarToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<ProgressBarToken> target)
    {
        var token  = target.Own;
        var global = target.Global;

        LineProgressTokenCalculator.Calculate(in context, global, token);
        token.LineBorderRadius             = new CornerRadius(100);
        token.LineStrokeThicknessLG        = 6;
        token.LineStrokeThickness          = 4;
        token.LineStrokeThicknessSM        = 3;
        token.LineProgressPadding          = global.UniformlyPaddingXXS / 2;
        token.InnerLabelColor              = global.ColorTextLabel;
        token.InnerLabelEmptyOpacity       = 1;
        token.ProgressActiveMotionDuration = TimeSpan.FromSeconds(2.0);
    }
}
