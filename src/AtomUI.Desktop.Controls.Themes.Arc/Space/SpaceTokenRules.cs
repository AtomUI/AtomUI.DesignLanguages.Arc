using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class SpaceTokenRule : IControlTokenRule<ArcToken, SpaceToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<SpaceToken> target)
    {
        target.Own.GapSmallSize = target.Global.SizeXS;
        target.Own.GapMiddleSize = target.Global.SizeSM;
        target.Own.GapLargeSize = target.Global.Size;
    }
}

[ControlTokenRule]
internal sealed class CompactSpaceAddOnTokenRule : IControlTokenRule<ArcToken, CompactSpaceAddOnToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<CompactSpaceAddOnToken> target)
    {
        var own = target.Own;
        var global = target.Global;
        own.AddonBg = context.Language.SurfaceMuted;
        own.AddOnPadding = new Thickness(global.Size, 0);
        own.AddOnPaddingSM = new Thickness(global.SizeSM, 0);
        own.AddOnPaddingLG = new Thickness(global.SizeMD, 0);
    }
}
