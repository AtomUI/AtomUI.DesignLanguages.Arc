using AtomUI.Controls.Themes.Arc;
using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class SkeletonTokenRule : IControlTokenRule<ArcToken, SkeletonToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<SkeletonToken> target)
    {
        var token  = target.Own;
        var global = target.Global;

        ArcSkeletonTokens.Apply(context.Language, global, token);

        token.ParagraphMarginTop             = new Thickness(0, global.SizeXXS, 0, 0);
        token.AvatarMarginRight              = new Thickness(0, 0, global.UniformlyMargin, 0);
        token.ParagraphLineRoundCornerRadius = new CornerRadius(token.ParagraphLineHeight / 2);
        token.LoadingBackgroundStart         = CreateLoadingBackground(-3.0, 1.0, token.GradientFromColor, token.GradientToColor);
        token.LoadingBackgroundMiddle        = CreateLoadingBackground(-1.5, 2.5, token.GradientFromColor, token.GradientToColor);
        token.LoadingBackgroundEnd           = CreateLoadingBackground(0.0, 4.0, token.GradientFromColor, token.GradientToColor);
        token.ImageColor                     = context.Language.BorderStrong;

        var imageSizeBase           = global.ControlHeight * 1.5;
        token.ImageSize             = imageSizeBase;
        token.ImageContainerSize    = imageSizeBase * 2;
        token.ImageContainerMaxSize = imageSizeBase * 4;
    }

    private static LinearGradientBrush CreateLoadingBackground(double startX, double endX, Color fromColor, Color toColor) =>
        new()
        {
            StartPoint = new RelativePoint(startX, 0.5, RelativeUnit.Relative),
            EndPoint   = new RelativePoint(endX, 0.5, RelativeUnit.Relative),
            GradientStops =
            {
                new GradientStop { Offset = 0.25, Color = fromColor },
                new GradientStop { Offset = 0.37, Color = toColor },
                new GradientStop { Offset = 0.63, Color = fromColor }
            }
        };
}
