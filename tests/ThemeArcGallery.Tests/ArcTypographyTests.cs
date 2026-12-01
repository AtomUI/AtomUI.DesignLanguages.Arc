using AtomUI.DesignLanguages.Arc;
using AtomUI.Fonts.Inter;
using Avalonia.Headless.XUnit;
using Avalonia.Media;
using Avalonia.Media.TextFormatting;
using Xunit;

namespace ThemeArcGallery.Tests;

public sealed class ArcTypographyTests(ITestOutputHelper output)
{
    [AvaloniaTheory]
    [InlineData(FontWeight.Regular)]
    [InlineData(FontWeight.Medium)]
    [InlineData(FontWeight.SemiBold)]
    [InlineData(FontWeight.Bold)]
    public void BodyResolvesTheRegisteredInterFace(FontWeight weight)
    {
        var fontManager = FontManager.Current;
        var embeddedInter = new FontFamily(InterFontConstants.FontFamily);
        Assert.True(fontManager.TryGetGlyphTypeface(new Typeface(embeddedInter, weight: weight), out var embeddedFace));
        Assert.True(fontManager.TryGetGlyphTypeface(new Typeface(ArcTypography.Body, weight: weight), out var bodyFace));
        Assert.Same(embeddedFace, bodyFace);
        Assert.StartsWith(InterFontConstants.FamilyName, bodyFace.FamilyName, StringComparison.Ordinal);
        Assert.Equal(weight, bodyFace.Weight);
        output.WriteLine($"{bodyFace.FamilyName} {(int)bodyFace.Weight} ({InterFontConstants.FontFamily})");
    }

    [AvaloniaFact]
    public void MixedLabelsShapeInTheBodyFontAndCjkFallback()
    {
        var typeface = new Typeface(ArcTypography.Body, weight: FontWeight.Medium);
        var embedded = new Typeface(new FontFamily(InterFontConstants.FontFamily), weight: FontWeight.Medium);
        Assert.True(FontManager.Current.TryGetGlyphTypeface(embedded, out var inter));
        using var draft = new TextLayout("Save draft 保存草稿", typeface, 14, Brushes.Black);
        using var saved = new TextLayout("Saved 已保存", typeface, 14, Brushes.Black);

        foreach (var label in new[] { draft, saved })
        {
            var faces = Assert.Single(label.TextLines).TextRuns
                              .OfType<ShapedTextRun>()
                              .Select(run => run.GlyphRun.GlyphTypeface)
                              .Distinct()
                              .ToArray();
            Assert.Contains(inter, faces);
            var fallback = Assert.Single(faces, face => face.CharacterToGlyphMap.TryGetGlyph('保', out var glyph) && glyph != 0);
            Assert.NotSame(inter, fallback);
            Assert.InRange(label.Height, 14, 28);
            output.WriteLine($"{string.Join(", ", faces.Select(face => face.FamilyName))}: {label.Width:F2} × {label.Height:F2} DIP");
        }

        Assert.True(draft.Width > saved.Width);
    }

    [AvaloniaFact]
    public void DisplayAndCodeUseTheirOwnFontStacks()
    {
        var fonts = FontManager.Current;
        Assert.True(fonts.TryGetGlyphTypeface(new Typeface(ArcTypography.Display), out var display));
        var displayFamilies = new[] { "Geist", "Geist Variable", InterFontConstants.FamilyName };
        Assert.Contains(display.FamilyName, displayFamilies);

        var typeface = new Typeface(ArcTypography.Code);
        using var letters = new TextLayout("iiii", typeface, 14, Brushes.Black);
        using var json = new TextLayout("{{}}", typeface, 14, Brushes.Black);
        Assert.True(letters.Width > 0);
        Assert.Equal(letters.Width, json.Width, precision: 3);
        var codeRun = Assert.Single(Assert.Single(json.TextLines).TextRuns.OfType<ShapedTextRun>());
        output.WriteLine($"Display: {display.FamilyName}; code: {codeRun.GlyphRun.GlyphTypeface.FamilyName}");
    }
}
