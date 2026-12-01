using AtomUI.DesignLanguages.Arc;
using AtomUI.Desktop.Controls;
using AtomUI.Theme;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using Avalonia.Media;
using Xunit;

namespace ThemeArcGallery.Tests;

public sealed class ArcDesktopCommandTokenTests
{
    [Fact]
    public void CommandFamilyHasAConcreteRuleForEachPlannedTerminal()
    {
        Type[] expected =
        [
            typeof(ButtonToken), typeof(HyperLinkButtonToken), typeof(ButtonSpinnerToken),
            typeof(DropdownButtonToken), typeof(FloatButtonToken), typeof(FormToken), typeof(ResetButtonToken),
            typeof(SubmitButtonToken), typeof(OptionButtonToken), typeof(CompactSpaceAddOnToken),
            typeof(SpaceToken), typeof(SplitButtonToken)
        ];
        foreach (var tokenType in expected)
        {
            ArcDesktopTokenTestFixture.FindRule(tokenType);
        }
    }

    [Theory]
    [InlineData(ThemeAppearance.Light, "#0B0B0B", "#FFFFFF")]
    [InlineData(ThemeAppearance.Dark, "#F2F2F2", "#141414")]
    public void EffectiveButtonAndFormValuesPreserveArcGeometryAndNeutralActions(
        ThemeAppearance appearance, string background, string foreground)
    {
        var language = new ArcLanguage();
        var variant = new DesignVariant(language.Axes.DefaultStyle, appearance, DesignDensity.Default, DesignIdiom.Desktop);
        var global = new DesignToken();
        var arc = new ArcToken();
        language.DefineSeeds(in variant, global, arc);
        global.ColorPrimary = ArcAccents.GetSeed(ArcAccent.Violet);
        language.DeriveLanguage(in variant, global, arc);
        var context = new TokenEvaluationContext<ArcToken>(variant, arc);
        language.DeriveGlobal(in context, global);

        var button = ArcDesktopTokenTestFixture.Evaluate<ButtonToken>(in context, global);
        var submit = ArcDesktopTokenTestFixture.Evaluate<SubmitButtonToken>(in context, global);
        var reset = ArcDesktopTokenTestFixture.Evaluate<ResetButtonToken>(in context, global);
        Assert.Equal(Color.Parse(background), global.ColorBgSolid);
        Assert.Equal(Color.Parse(foreground), button.SolidTextColor);
        Assert.Equal(FontWeight.Medium, button.FontWeight);
        Assert.Equal((14d, 14d, 14d), (button.ContentFontSizeSM, button.ContentFontSize, button.ContentFontSizeLG));
        Assert.Equal((11d, 15d, 19d), (button.ContentPaddingSM.Left, button.ContentPadding.Left, button.ContentPaddingLG.Left));
        Assert.Equal(16d, button.OnlyIconSize);
        Assert.Equal(8d, button.IconMargin.Right);
        Assert.Equal(button.ContentPadding, submit.ContentPadding);
        Assert.Equal(button.ContentPadding, reset.ContentPadding);

        var option = ArcDesktopTokenTestFixture.Evaluate<OptionButtonToken>(in context, global);
        Assert.Equal(arc.ControlOn, option.ButtonSolidCheckedBackground);
        Assert.Equal(arc.ControlOnSubtle, option.ButtonCheckedBackground);
        var form = ArcDesktopTokenTestFixture.Evaluate<FormToken>(in context, global);
        Assert.Equal(global.ColorTextLabel, form.LabelColor);
        Assert.Equal(16d, form.FormItemSpacing);
        Assert.Equal(4d, ArcDesktopTokenTestFixture.Evaluate<SplitButtonToken>(in context, global).GutterToFlyout);
    }
}
