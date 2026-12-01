using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class WindowTitleBarButtonTokenRule : IControlTokenRule<ArcToken, WindowTitleBarButtonToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<WindowTitleBarButtonToken> target)
    {
        var token  = target.Own;
        var global = target.Global;

        TitleBarActionTokenCalculator.Calculate(in context, global, token);
        token.CaptionButtonIconSize     = global.IconSize;
        token.CaptionButtonPadding      = new Thickness(global.SizeUnit * 2);
        token.CaptionButtonCornerRadius = TitleBarActionTokenCalculator.CalculateCaptionCornerRadius(
            token.CaptionButtonIconSize,
            token.CaptionButtonPadding);
    }
}
