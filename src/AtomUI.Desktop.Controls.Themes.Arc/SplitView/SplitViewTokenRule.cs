using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Languages;
using Avalonia.Animation.Easings;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class SplitViewTokenRule : IControlTokenRule<ArcToken, SplitViewToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<SplitViewToken> target)
    {
        var token  = target.Own;
        var global = target.Global;

        token.OpenPaneThemeLength     = 280;
        token.CompactPaneThemeLength  = 40;
        token.PaneOpenMotionDuration  = global.MotionDurationMid;
        token.PaneCloseMotionDuration = global.MotionDurationFast;
        token.PaneMotionEasing        = Easing.Parse("0.1,0.9,0.2,1.0");
    }
}
