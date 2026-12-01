using AtomUI.DesignLanguages.Arc;
using AtomUI.Desktop.Controls;
using AtomUI.Theme;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using Avalonia;
using Xunit;

namespace ThemeArcGallery.Tests;

public sealed class ArcDesktopContentTokenTests
{
    [Fact]
    public void ContentFamilyHasAConcreteRuleForEachPlannedTerminal()
    {
        Type[] expected =
        [
            typeof(AlertToken), typeof(AvatarGroupToken), typeof(CountBadgeToken), typeof(DotBadgeToken),
            typeof(RibbonBadgeToken), typeof(BorderBeamToken), typeof(CardToken), typeof(CarouselToken),
            typeof(DescriptionsToken), typeof(EmptyToken), typeof(ImageGroupPreviewerToken), typeof(ImagePreviewerToken),
            typeof(MarqueeLabelToken), typeof(CircleProgressToken), typeof(DashboardProgressToken),
            typeof(ProgressBarToken), typeof(StepsProgressBarToken), typeof(QRCodeToken), typeof(ResultToken),
            typeof(SkeletonToken), typeof(SpinToken), typeof(StatisticCountUpToken), typeof(StatisticToken),
            typeof(TimerStatisticToken), typeof(CheckableTagToken), typeof(TagToken), typeof(TimelineToken)
        ];
        foreach (var token in expected)
        {
            ArcDesktopTokenTestFixture.FindRule(token);
        }
    }

    [Theory]
    [InlineData(ThemeAppearance.Light)]
    [InlineData(ThemeAppearance.Dark)]
    public void CardsAndProgressUseArcSurfaceAndTrackValues(ThemeAppearance appearance)
    {
        var language = new ArcLanguage();
        var variant = new DesignVariant(language.Axes.DefaultStyle, appearance, DesignDensity.Default, DesignIdiom.Desktop);
        var global = new DesignToken();
        var arc = new ArcToken();
        language.DefineSeeds(in variant, global, arc);
        language.DeriveLanguage(in variant, global, arc);
        var context = new TokenEvaluationContext<ArcToken>(variant, arc);
        language.DeriveGlobal(in context, global);

        var card = ArcDesktopTokenTestFixture.Evaluate<CardToken>(in context, global);
        Assert.Equal(arc.Surface, card.ActionsBg);
        Assert.Equal(new CornerRadius(26), global.BorderRadiusLG);
        Assert.Equal(global.BoxShadows, card.RestingShadows);
        var progress = ArcDesktopTokenTestFixture.Evaluate<ProgressBarToken>(in context, global);
        Assert.Equal(arc.ControlFill, progress.DefaultColor);
        Assert.Equal(arc.ControlTrack, progress.RemainingColor);

        var skeleton = ArcDesktopTokenTestFixture.Evaluate<SkeletonToken>(in context, global);
        Assert.Equal((16d, 12d), (skeleton.TitleHeight, skeleton.ParagraphLineHeight));
        Assert.Equal(TimeSpan.FromMilliseconds(1800), skeleton.LoadingMotionDuration);
        Assert.Equal(arc.SkeletonFill, skeleton.GradientFromColor);
    }
}
