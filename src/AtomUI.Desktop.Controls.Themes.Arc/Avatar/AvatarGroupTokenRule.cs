using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class AvatarGroupTokenRule : IControlTokenRule<ArcToken, AvatarGroupToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<AvatarGroupToken> target)
    {
        var token  = target.Own;
        var global = target.Global;
        token.GroupSpace       = global.UniformlyMarginXXS;
        token.GroupOverlapping = global.UniformlyMarginXS;
    }
}
