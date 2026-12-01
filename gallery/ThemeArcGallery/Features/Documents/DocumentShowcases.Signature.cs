using ArcDesktopExamples;
using AtomUI.Theme.Resources;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Platform.Storage;

namespace ThemeArcGallery.Features.Documents;

internal static partial class DocumentShowcases
{
    internal static Control Signature(GalleryPreviewContext context)
    {
        var pad = new ArcSignaturePad { Width = 380, Height = 150 };
        AutomationProperties.SetName(pad, "Signature drawing area");
        pad.Bind(ArcSignaturePad.InkProperty, new DynamicResourceExtension(SharedTokenKind.ColorText));
        var baseline = new Border
        {
            Height = 1, Margin = new Thickness(12, 0, 12, 24), IsHitTestVisible = false,
            VerticalAlignment = Avalonia.Layout.VerticalAlignment.Bottom
        };
        baseline.Bind(Border.BackgroundProperty, new DynamicResourceExtension(SharedTokenKind.ColorBorderSecondary));
        var paper = new Border
        {
            Child = new Grid { Children = { baseline, pad } },
            CornerRadius = new CornerRadius(12), BorderThickness = new Thickness(1), ClipToBounds = true
        };
        paper.Bind(Border.BorderBrushProperty, new DynamicResourceExtension(SharedTokenKind.ColorBorder));
        var undo = Command("Undo stroke");
        var clear = Command("Clear signature");
        var png = Command("Save PNG");
        var svg = Command("Save SVG");
        var summary = Status();
        var status = Status();
        pad.StrokesChanged += (_, _) => Update();
        undo.Click += (_, _) => pad.Undo();
        clear.Click += (_, _) => pad.Clear();
        pad.KeyDown += (_, args) =>
        {
            if (args.Key == Key.Z && args.KeyModifiers is KeyModifiers.Control or KeyModifiers.Meta)
            {
                pad.Undo();
                args.Handled = true;
            }
        };
        png.Click += async (_, _) => await SaveAsync("png", pad.WritePng);
        svg.Click += async (_, _) => await SaveAsync("svg", pad.WriteSvg);
        Update();
        return Column(paper, Commands(undo, clear, png, svg), summary, status);

        void Update()
        {
            var count = pad.Strokes.Count;
            undo.IsEnabled = clear.IsEnabled = png.IsEnabled = svg.IsEnabled = count > 0;
            summary.Text = count == 1 ? "1 stroke" : $"{count} strokes";
        }

        async Task SaveAsync(string extension, Action<Stream> write)
        {
            var storage = context.Window.StorageProvider;
            if (!storage.CanSave)
            {
                status.Text = "File saving unavailable";
                return;
            }
            try
            {
                using var file = await storage.SaveFilePickerAsync(new FilePickerSaveOptions
                {
                    SuggestedFileName = $"signature.{extension}",
                    DefaultExtension = extension, ShowOverwritePrompt = true,
                    FileTypeChoices = [new FilePickerFileType(extension.ToUpperInvariant()) { Patterns = [$"*.{extension}"] }]
                });
                if (file is null || context.Cancellation.IsCancellationRequested)
                {
                    return;
                }
                using var content = new MemoryStream();
                write(content);
                content.Position = 0;
                await using var stream = await file.OpenWriteAsync();
                if (stream.CanSeek)
                {
                    stream.SetLength(0);
                }
                await content.CopyToAsync(stream, context.Cancellation);
                status.Text = $"Saved {extension.ToUpperInvariant()}";
            }
            catch (OperationCanceledException) when (context.Cancellation.IsCancellationRequested)
            {
            }
            catch (Exception) when (!context.Cancellation.IsCancellationRequested)
            {
                status.Text = "Could not save signature";
            }
        }
    }
}
