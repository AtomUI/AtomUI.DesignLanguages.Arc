using System.Globalization;
using ArcDesktopExamples;
using AtomUI.DesignLanguages.Arc;
using AtomUI.Desktop.Controls;
using AtomUI.Media;
using AtomUI.Theme.Resources;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Media;
using Button = AtomUI.Desktop.Controls.Button;
using ColorPicker = AtomUI.Desktop.Controls.ColorPicker;
using TextBlock = Avalonia.Controls.TextBlock;

namespace ThemeArcGallery.Features.Colors;

internal static class ColorShowcase
{
    private static readonly Color s_start = Color.FromArgb(172, 54, 97, 188);
    private static readonly Color[] s_presets =
    [
        Color.Parse("#99544CC2"), Color.Parse("#FF2C8867"), Color.Parse("#FFA54C27"), Color.Parse("#FF202331")
    ];

    internal static Control Create(GalleryPreviewContext context)
    {
        var live = Picker("Update immediately", confirm: false);
        var confirm = Picker("Confirm before applying", confirm: true);
        var primary = new PreviewSwatch { Width = 40, Height = 40 };
        var description = new ArcMotionText
        {
            MotionEffect = ArcMotionTextEffect.Morph, FontFamily = ArcTypography.Code,
            FontSize = 17, HorizontalAlignment = HorizontalAlignment.Left
        };
        description.Bind(ArcMotionText.ForegroundProperty, new DynamicResourceExtension(SharedTokenKind.ColorText));
        var contrast = new TextBlock();
        var recent = new WrapPanel { ItemSpacing = 8 };
        var savedColors = new List<Color>();
        var save = Command("Save current swatch");
        var commands = Row(save);
        var status = new TextBlock();
        AutomationProperties.SetLiveSetting(status, AutomationLiveSetting.Polite);
        var selected = s_start;

        live.ValueChanged += (_, args) => Update(args.NewColor);
        confirm.ValueChanged += (_, args) => Update(args.NewColor);
        save.Click += (_, _) =>
        {
            if (savedColors.Contains(selected))
            {
                return;
            }
            var color = selected;
            savedColors.Add(color);
            var restore = Command(CssHex(color));
            AutomationProperties.SetName(restore, $"Apply saved {CssHex(color)}");
            restore.Click += (_, _) =>
            {
                live.Value = color;
                status.Text = $"Restored {CssHex(color)}";
            };
            recent.Children.Add(restore);
            live.PaletteGroup = confirm.PaletteGroup = Palettes(savedColors);
            status.Text = $"Saved {CssHex(color)}";
            save.IsEnabled = false;
        };

        if (context.Services.ScreenColorSampler is { } sampler)
        {
            var sample = Command("Sample screen color");
            sample.Click += async (_, _) =>
            {
                sample.IsEnabled = false;
                try
                {
                    var result = await sampler.PickAsync(context.Cancellation);
                    if (!context.Cancellation.IsCancellationRequested && result is { } color)
                    {
                        live.Value = color;
                        status.Text = $"Sampled {CssHex(color)}";
                    }
                }
                catch (OperationCanceledException) when (context.Cancellation.IsCancellationRequested)
                {
                }
                catch (Exception) when (!context.Cancellation.IsCancellationRequested)
                {
                    status.Text = "Screen sampler unavailable";
                }
                finally
                {
                    sample.IsEnabled = !context.Cancellation.IsCancellationRequested;
                }
            };
            commands.Children.Add(sample);
        }

        var gradient = new GalleryGradientPicker
        {
            Value = new LinearGradientBrush
            {
                StartPoint = RelativePoint.TopLeft, EndPoint = RelativePoint.BottomRight,
                GradientStops = [new GradientStop(s_start, 0), new GradientStop(s_presets[1], 1)]
            },
            IsNeedConfirm = true, IsAlphaEnabled = true, IsFormatEnabled = true,
            ShouldUseOverlayPopup = true
        };
        AutomationProperties.SetName(gradient, "Edit gradient color stops");
        var stopReport = new TextBlock();
        gradient.GradientValueChanged += (_, _) => UpdateStops();
        UpdateStops();
        Update(s_start);

        return Column(
            Row(Labelled("Immediate", live), Labelled("Confirmation", confirm)),
            Row(primary, Column(description, contrast)),
            commands, recent, status,
            Labelled("Gradient stops", gradient), stopReport);

        void Update(Color? value)
        {
            if (value is not { } color)
            {
                return;
            }
            selected = color;
            primary.Apply(color);
            description.Show(CssHex(color));
            contrast.Text = FormattableString.Invariant($"Contrast on white · {ContrastOnWhite(color):0.00}:1");
            save.IsEnabled = !savedColors.Contains(color);
        }

        void UpdateStops()
        {
            var stops = gradient.Value?.GradientStops ?? [];
            stopReport.Text = $"{stops.Count} stops · " +
                string.Join(" · ", stops.Select(stop => stop.Offset.ToString("P0", CultureInfo.InvariantCulture)));
        }
    }

    private static ColorPicker Picker(string name, bool confirm)
    {
        var picker = new GalleryColorPicker
        {
            Value = s_start, Format = ColorFormat.Hex, IsNeedConfirm = confirm,
            IsTextVisible = true, IsAlphaEnabled = true, IsFormatEnabled = true,
            IsPaletteGroupEnabled = true, PaletteGroup = Palettes([]),
            ShouldUseOverlayPopup = true, Placement = PlacementMode.BottomEdgeAlignedLeft, MarginToAnchor = 5
        };
        AutomationProperties.SetName(picker, name);
        return picker;
    }

    private static List<ColorPickerPalette> Palettes(IReadOnlyCollection<Color> saved)
    {
        var groups = new List<ColorPickerPalette> { new("Editorial palette", true, s_presets) };
        if (saved.Count > 0)
        {
            groups.Add(new ColorPickerPalette("Saved swatches", true, saved.ToArray()));
        }
        return groups;
    }

    internal static string CssHex(Color color) => color.A == byte.MaxValue
        ? $"#{color.R:X2}{color.G:X2}{color.B:X2}"
        : $"#{color.R:X2}{color.G:X2}{color.B:X2}{color.A:X2}";

    internal static double ContrastOnWhite(Color color)
    {
        var alpha = color.A / 255d;
        var r = Linear(color.R / 255d * alpha + 1 - alpha);
        var g = Linear(color.G / 255d * alpha + 1 - alpha);
        var b = Linear(color.B / 255d * alpha + 1 - alpha);
        return 1.05 / (.2126 * r + .7152 * g + .0722 * b + .05);

        static double Linear(double channel) => channel <= .04045 ? channel / 12.92 : Math.Pow((channel + .055) / 1.055, 2.4);
    }

    private static Button Command(string caption) => new() { Content = caption, HorizontalAlignment = HorizontalAlignment.Left };

    private static Control Labelled(string label, Control input) => Column(new TextBlock { Text = label }, input);

    private static WrapPanel Row(params Control[] elements)
    {
        var panel = new WrapPanel { ItemSpacing = 14 };
        panel.Children.AddRange(elements);
        return panel;
    }

    private static StackPanel Column(params Control[] elements)
    {
        var panel = new StackPanel { Spacing = 9, HorizontalAlignment = HorizontalAlignment.Left };
        panel.Children.AddRange(elements);
        return panel;
    }

    private sealed class PreviewSwatch : Control
    {
        private IBrush _paint = Brushes.Transparent;

        internal void Apply(Color color)
        {
            _paint = new SolidColorBrush(color);
            InvalidateVisual();
        }

        public override void Render(DrawingContext context)
        {
            var surface = new Rect(Bounds.Size);
            using var clip = context.PushClip(new RoundedRect(surface, 7));
            context.FillRectangle(Brushes.White, surface);
            const int tile = 8;
            for (var row = 0; row * tile < Bounds.Height; row++)
            {
                for (var column = row % 2; column * tile < Bounds.Width; column += 2)
                {
                    context.FillRectangle(Brushes.LightGray, new Rect(column * tile, row * tile, tile, tile));
                }
            }
            context.FillRectangle(_paint, surface);
        }
    }
}
