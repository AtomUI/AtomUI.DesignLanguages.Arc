using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Arc;

internal static class ProgressTokenCalculator
{
    public static void Calculate(
        in TokenEvaluationContext<ArcToken> context,
        DesignToken global,
        AbstractProgressToken token)
    {
        token.DefaultColor = context.Language.ControlFill;
        token.RemainingColor = context.Language.ControlTrack;
    }
}
