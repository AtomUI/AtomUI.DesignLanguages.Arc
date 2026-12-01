using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class WindowTokenRule : IControlTokenRule<ArcToken, WindowToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<WindowToken> target)
    {
        var token    = target.Own;
        var global   = target.Global;
        var language = context.Language;

        token.DefaultBackground        = global.ColorBgContainer;
        token.DefaultForeground        = global.ColorText;
        token.CornerRadius             = new CornerRadius(language.SurfaceRadius);
        token.SystemBarColor           = new SolidColorBrush(global.ColorBgContainer);
        token.TitleBarHeight           = 40;
        token.FrameBorderActive        = language.BorderStrong;
        token.FrameBorderInactive      = language.BorderSubtle;
        token.FrameShadows             = global.WindowFrameShadows;
        token.FullscreenPopoverShadows = global.BoxShadowsTertiary;
    }
}
