using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class MentionsTokenRule : IControlTokenRule<ArcToken, MentionsToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<MentionsToken> target)
    {
        var global = target.Global;
        var own = target.Own;
        ArcInputTokens.Apply(context.Language, global);
        own.OptionHeight = global.ControlHeightSM;
        own.PopupContentPadding = new Thickness(global.SizeXXS);
        own.MinPopupWidth = 140;
        own.OptionColor = global.ColorText;
        own.OptionSelectedColor = global.ColorText;
    }
}
