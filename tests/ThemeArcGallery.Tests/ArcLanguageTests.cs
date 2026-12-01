using AtomUI;
using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme;
using AtomUI.Theme.Configuration;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using AtomUI.Theme.Resources;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Media;
using Xunit;

namespace ThemeArcGallery.Tests;

public sealed class ArcLanguageTests
{
    [Theory]
    [InlineData(ArcAccent.Neutral, "#353535", "#1D1D1D", "#BEBEBE", "#E8E8E8", 10, 13)]
    [InlineData(ArcAccent.Violet, "#7747FF", "#7747FF", "#A78BFF", "#8A66FF", 13, 22)]
    [InlineData(ArcAccent.Blue, "#0562EF", "#0562EF", "#6BA3FF", "#3B82F6", 12, 22)]
    [InlineData(ArcAccent.Green, "#0DB879", "#10A870", "#53DCA6", "#1FAE78", 13, 20)]
    [InlineData(ArcAccent.Amber, "#F3AD20", "#EDA11A", "#FFCB62", "#E8A52A", 16, 20)]
    [InlineData(ArcAccent.Orange, "#F48120", "#F07818", "#FFAD5E", "#EF873A", 13, 20)]
    [InlineData(ArcAccent.Coral, "#F15F55", "#EC564B", "#FF9386", "#EC6A60", 14, 20)]
    [InlineData(ArcAccent.Rose, "#ED4E9D", "#E64494", "#FF8BC5", "#E457A0", 14, 20)]
    public void FoundationProvidesTheExpectedLightAndDarkAccents(ArcAccent name, string lightAccent, string lightOn,
        string darkAccent, string darkOn, int lightOpacity, int darkOpacity)
    {
        var language = new ArcLanguage();
        var seedColor = ArcAccents.GetSeed(name);
        Assert.Equal(Color.Parse(lightAccent), seedColor);
        Check(ThemeAppearance.Light, lightAccent, lightOn, lightOpacity);
        Check(ThemeAppearance.Dark, darkAccent, darkOn, darkOpacity);

        void Check(ThemeAppearance appearance, string accent, string on, int opacity)
        {
            var variant = new DesignVariant(language.Axes.DefaultStyle, appearance, DesignDensity.Default, DesignIdiom.Desktop);
            var global = new DesignToken();
            var token = new ArcToken();
            language.DefineSeeds(in variant, global, token);
            global.ColorPrimary = seedColor;
            language.DeriveLanguage(in variant, global, token);
            language.DeriveGlobal(new TokenEvaluationContext<ArcToken>(variant, token), global);
            Assert.Equal(Color.Parse(accent), token.Accent);
            Assert.Equal(Color.Parse(on), token.ControlOn);
            Assert.Equal((byte)Math.Round(opacity / 100d * 255), token.AccentSubtle.A);
            Assert.Equal(appearance == ThemeAppearance.Light ? Color.Parse("#0B0B0B") : Color.Parse("#F2F2F2"), global.ColorBgSolid);
            Assert.Equal(appearance == ThemeAppearance.Light ? Colors.White : Color.Parse("#141414"), global.ColorTextLightSolid);
            Assert.Equal((36d, 44d, 50d), (global.ControlHeightSM, global.ControlHeight, global.ControlHeightLG));
            if (name == ArcAccent.Neutral && appearance == ThemeAppearance.Dark)
            {
                Assert.Equal(Color.Parse("#141414"), token.ControlGlyph);
                Assert.Equal(token.ControlGlyph, token.ControlThumbOn);
                Assert.Equal(Color.Parse("#868686"), token.ControlFill);
            }
        }
    }

    [Fact]
    public async Task UseArcRegistersGeneratedSchemaAndIsolatesThemeOverrides()
    {
        await using var session = HeadlessUnitTestSession.StartNew(typeof(ArcLanguageTestApp));
        await session.Dispatch(() =>
        {
            var manager = Application.Current!.GetThemeManager()!;
            Assert.Equal(ArcLanguage.LanguageId, manager.CurrentTheme?.Language);
            Assert.Contains(manager.Languages, language => language.Id == ArcLanguage.LanguageId);

            var neutral = new Border();
            var violet = new Border();
            var custom = new Border();
            var dark = new Border();
            var differingScope = new ThemeConfigProvider
            {
                Child = custom,
                Config = new ThemeConfigBuilder().WithLanguage(ArcLanguage.LanguageId)
                    .WithAppearance(ThemeAppearance.Light)
                    .WithToken(nameof(DesignToken.ColorPrimary), "#217C83")
                    .WithToken(nameof(DesignToken.ColorText), "#263B50")
                    .WithLanguageToken(nameof(ArcToken.AccentStrong), "#175560")
                    .Build()
            };
            var scopeErrors = new List<ThemeDiagnostic>();
            differingScope.ThemeChangeFailed += (_, result) => scopeErrors.AddRange(result.Diagnostics);
            using var host = new ArcTestWindow(new StackPanel
            {
                Children =
                {
                    Scope(neutral, ThemeAppearance.Light),
                    Scope(violet, ThemeAppearance.Light, (nameof(DesignToken.ColorPrimary), "#7747FF")),
                    differingScope,
                    Scope(dark, ThemeAppearance.Dark, (nameof(DesignToken.ColorPrimary), "#7747FF"))
                }
            }, 1);

            Assert.Empty(scopeErrors);
            Assert.Equal(Color.Parse("#353535"), Read(neutral, SharedTokenKind.ColorPrimary));
            Assert.Equal(Color.Parse("#7747FF"), Read(violet, SharedTokenKind.ColorPrimary));
            Assert.Equal(Color.Parse("#A78BFF"), Read(dark, SharedTokenKind.ColorPrimary));
            Assert.Equal(Color.Parse("#217C83"), Read(custom, SharedTokenKind.ColorPrimary));
            Assert.Equal(Color.Parse("#175560"), Read(custom, SharedTokenKind.ColorPrimaryHover));
            Assert.Equal(Color.Parse("#263B50"), Read(custom, SharedTokenKind.ColorText));
            Assert.Equal(Color.Parse("#263B50"), Read(custom, SharedTokenKind.ColorBgSolid));
            Assert.Equal(Read(neutral, SharedTokenKind.ColorBgSolid), Read(violet, SharedTokenKind.ColorBgSolid));
            Assert.Equal(Color.Parse("#F2F2F2"), Read(dark, SharedTokenKind.ColorBgSolid));

            differingScope.Config = new ThemeConfigBuilder().WithLanguage(ArcLanguage.LanguageId)
                                                           .WithAppearance(ThemeAppearance.Light).Build();
            host.FlushLayout();
            Assert.Equal(Read(neutral, SharedTokenKind.ColorPrimary), Read(custom, SharedTokenKind.ColorPrimary));
            Assert.Equal(Color.Parse("#7747FF"), Read(violet, SharedTokenKind.ColorPrimary));
        }, TestContext.Current.CancellationToken);
    }

    private static ThemeConfigProvider Scope(Border child, ThemeAppearance appearance,
        params (string Name, string Value)[] tokens)
    {
        var config = new ThemeConfigBuilder().WithLanguage(ArcLanguage.LanguageId).WithAppearance(appearance);
        foreach (var (name, value) in tokens)
        {
            config.WithToken(name, value);
        }
        return new ThemeConfigProvider { Child = child, Config = config.Build() };
    }

    private static Color Read(Control control, SharedTokenKind kind)
    {
        Assert.True(control.TryFindResource(kind, control.ActualThemeVariant, out var value), $"Missing resource {kind}");
        return Assert.IsAssignableFrom<ISolidColorBrush>(value).Color;
    }
}
