using ArcDesktopExamples;
using AtomUI.Desktop.Controls;
using AtomUI.Media;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Input.Raw;
using Avalonia.Media;
using Avalonia.VisualTree;
using ThemeArcGallery.Features.Colors;
using Xunit;
using Button = AtomUI.Desktop.Controls.Button;
using ColorPicker = AtomUI.Desktop.Controls.ColorPicker;
using ComboBox = AtomUI.Desktop.Controls.ComboBox;
using ComboBoxItem = AtomUI.Desktop.Controls.ComboBoxItem;
using NumericUpDown = AtomUI.Desktop.Controls.NumericUpDown;
using TextBox = Avalonia.Controls.TextBox;

namespace ThemeArcGallery.Tests;

public sealed class ArcColorShowcaseTests
{
    [AvaloniaFact]
    public async Task ColorPopupChangesAlphaAndFormatAndRestoresSavedSwatches()
    {
        using var scene = new GalleryScenario("color-picker");
        var picker = Assert.Single(scene.Controls<ColorPicker>(), item => !item.IsNeedConfirm);
        var original = picker.Value!.Value;
        var readout = Assert.Single(scene.Controls<ArcMotionText>());
        Assert.Equal(ColorShowcase.CssHex(original), readout.DisplayText);
        Assert.DoesNotContain(scene.Controls<Button>(), item => Equals(item.Content, "Sample screen color"));
        var popup = await Open<ColorPickerView>(scene, picker);
        ChangeAlpha(scene, popup, "25");
        await scene.Until(() => picker.Value is { A: < 70 });
        Assert.Equal(63, picker.Value!.Value.A);
        Assert.Equal(ColorShowcase.CssHex(picker.Value.Value), readout.DisplayText);
        Assert.True(scene.Shows(FormattableString.Invariant($"Contrast on white · {ColorShowcase.ContrastOnWhite(picker.Value.Value):0.00}:1")));

        var format = Assert.IsType<ComboBox>(Part(popup, "PART_ColorFormatComboBox"));
        scene.Click(format);
        await scene.Until(() => scene.Window.GetVisualDescendants().OfType<ComboBoxItem>()
            .Any(item => Equals(item.Content, "RGB") && item.IsEffectivelyVisible && item.Bounds.Height > 0));
        var rgb = Assert.Single(scene.Window.GetVisualDescendants().OfType<ComboBoxItem>(),
            item => Equals(item.Content, "RGB") && item.IsEffectivelyVisible);
        await scene.Until(() => scene.Window.InputHitTest(scene.Center(rgb)) is Visual hit &&
                                hit.GetSelfAndVisualAncestors().Contains(rgb));
        scene.Click(rgb);
        Assert.Equal(ColorFormat.Rgba, picker.Format);
        Assert.True(Part(popup, "PART_RgbValuePanel").IsEffectivelyVisible);
        var blue = Part(popup, "PART_BValueInput");
        var alpha = Part(popup, "PART_AlphaInput");
        var blueRight = blue.TranslatePoint(new Point(blue.Bounds.Width, 0), popup)!.Value.X;
        var alphaLeft = alpha.TranslatePoint(default, popup)!.Value.X;
        Assert.True(blueRight <= alphaLeft, $"Blue ends at {blueRight}, alpha starts at {alphaLeft} DIP");

        picker.ClosePicker();
        await scene.Until(() => !popup.IsAttachedToVisualTree());
        var result = picker.Value.Value;
        scene.Click(Command(scene, "Save current swatch"));
        Assert.True(scene.Shows($"Saved {ColorShowcase.CssHex(result)}"));
        Assert.Contains(picker.PaletteGroup!, group => group.Label == "Saved swatches" && group.Colors.Contains(result));
        picker.Value = original;
        scene.Click(Command(scene, ColorShowcase.CssHex(result)));
        Assert.Equal(result, picker.Value.Value);
    }

    [AvaloniaFact]
    public async Task ConfirmationEscapeDiscardsOnlyTheDraftAndConfirmCommitsOnce()
    {
        using var scene = new GalleryScenario("color-picker");
        var picker = Assert.Single(scene.Controls<ColorPicker>(), item => item.IsNeedConfirm);
        var original = picker.Value!.Value;
        var changes = 0;
        picker.ValueChanged += (_, _) => changes++;
        var popup = await Open<ColorPickerView>(scene, picker);
        ChangeAlpha(scene, popup, "33");
        Assert.Equal(original, picker.Value);
        scene.Press(PhysicalKey.Escape);
        await scene.Until(() => !popup.IsAttachedToVisualTree());
        Assert.Equal(original, picker.Value);
        Assert.Equal(0, changes);
        Assert.True(picker.IsFocused);

        popup = await Open<ColorPickerView>(scene, picker);
        var alpha = Assert.IsType<NumericUpDown>(Part(popup, "PART_AlphaInput"));
        Assert.InRange(alpha.Value!.Value, 66, 69);
        ChangeAlpha(scene, popup, "40");
        scene.Click(Part(popup, "PART_ConfirmButton"));
        await scene.Until(() => !popup.IsAttachedToVisualTree());
        Assert.Equal(102, picker.Value!.Value.A);
        Assert.Equal(1, changes);
        Assert.True(picker.IsFocused);
    }

    [AvaloniaFact]
    public async Task GradientTrackAddsAndMovesAStopBeforeTheOwnerCommitsIt()
    {
        using var scene = new GalleryScenario("color-picker");
        var picker = Assert.Single(scene.Controls<GradientColorPicker>());
        Assert.Equal(2, picker.Value!.GradientStops.Count);
        var popup = await Open<GradientColorPickerView>(scene, picker);
        var slider = Part(popup, "PART_GradientColorSlider");
        var track = Part(slider, "PART_Track");
        await scene.Until(() => track.Bounds.Width > 120);
        var center = scene.Center(track);
        scene.Window.MouseMove(center);
        scene.Window.MouseDown(center, MouseButton.Left);
        scene.Window.MouseUp(center, MouseButton.Left);
        scene.Flush();

        await scene.Until(() => Thumbs().Count == 3);
        Assert.Equal(2, picker.Value.GradientStops.Count);
        var positions = Thumbs().OrderBy(item => scene.Center(item).X).ToArray();
        var middle = positions[1];
        var point = scene.Center(middle);
        scene.Window.MouseDown(point, MouseButton.Left);
        scene.Window.MouseMove(point + new Vector(38, 0), RawInputModifiers.LeftMouseButton);
        scene.Window.MouseUp(point + new Vector(38, 0), MouseButton.Left);
        scene.Flush();
        Assert.True(scene.Center(middle).X > point.X + 20);
        var left = scene.Center(positions[0]).X;
        var moved = (scene.Center(middle).X - left) / (scene.Center(positions[2]).X - left);
        scene.Click(Part(popup, "PART_ConfirmButton"));
        await scene.Until(() => !popup.IsAttachedToVisualTree());
        Assert.Equal(3, picker.Value.GradientStops.Count);
        Assert.Contains(picker.Value.GradientStops, stop => Math.Abs(stop.Offset - moved) < .01);
        Assert.True(picker.IsFocused);

        IReadOnlyList<Control> Thumbs() => track.GetVisualDescendants().OfType<Control>()
            .Where(item => item.GetType().Name == "GradientColorSliderThumb").ToArray();
    }

    [AvaloniaFact]
    public async Task ScreenSamplingExposesTheActualCapabilityAndLeavesARejectedPickUntouched()
    {
        var backend = new SamplingBackend([Color.FromArgb(255, 1, 2, 3), null]);
        using var scene = new GalleryScenario("color-picker", services: new GalleryDesktopServices(backend));
        var picker = Assert.Single(scene.Controls<ColorPicker>(), item => !item.IsNeedConfirm);
        var sample = Command(scene, "Sample screen color");
        scene.Click(sample);
        await scene.Until(() => scene.Shows("Sampled #010203"));
        Assert.Equal(Color.Parse("#FF010203"), picker.Value);
        scene.Click(sample);
        await scene.Until(() => sample.IsEnabled);
        Assert.Equal(2, backend.Picks);
        Assert.Equal(Color.Parse("#FF010203"), picker.Value);
    }

    private static async Task<T> Open<T>(GalleryScenario scene, Control trigger) where T : Control
    {
        scene.Click(trigger);
        await scene.Until(() => scene.Window.GetVisualDescendants().OfType<T>()
            .Any(item => item.Bounds.Height > 0 && item.IsEffectivelyVisible));
        return Assert.Single(scene.Window.GetVisualDescendants().OfType<T>(), item => item.IsEffectivelyVisible);
    }

    private static void ChangeAlpha(GalleryScenario scene, Control popup, string text)
    {
        var alpha = Part(popup, "PART_AlphaInput");
        var input = Assert.Single(alpha.GetVisualDescendants().OfType<TextBox>(), item => item.IsEffectivelyVisible);
        scene.Click(input);
        input.SelectAll();
        scene.Type(text);
        scene.Press(PhysicalKey.Enter);
    }

    private static Control Part(Control parent, string name) =>
        Assert.Single(parent.GetVisualDescendants().OfType<Control>(), item => item.Name == name);

    private static Button Command(GalleryScenario scene, string caption) =>
        Assert.Single(scene.Controls<Button>(), item => Equals(item.Content, caption));

    private sealed class SamplingBackend(IEnumerable<Color?> colors) : IGalleryScreenColorSampler
    {
        private readonly Queue<Color?> _values = new(colors);
        public int Picks { get; private set; }

        public Task<Color?> PickAsync(CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            Picks++;
            return Task.FromResult(_values.Dequeue());
        }
    }
}
