using AtomUI.Controls;
using AtomUI.Controls.Themes.Arc;
using AtomUI.Icons.AntDesign;
using AtomUI.Theme;
using AtomUI.Theme.Configuration;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.VisualTree;
using SkiaSharp;
using Xunit;

namespace ThemeArcGallery.Tests;

public sealed class ArcCommonControlsTests
{
    [AvaloniaTheory]
    [InlineData(ThemeAppearance.Light, "#F8F8F8", "#0B0B0B")]
    [InlineData(ThemeAppearance.Dark, "#242424", "#F2F2F2")]
    public void AvatarAndIconConsumeTheArcRules(ThemeAppearance appearance, string surface, string foreground)
    {
        var initials = new Avatar { Text = "AS" };
        var custom = new Avatar { Text = "XL", Size = 88 };
        var icon = new PlusOutlined();

        using var host = new ArcTestWindow(new ThemeConfigProvider
        {
            Config = new ThemeConfigBuilder().WithLanguage("Arc").WithAppearance(appearance).Build(),
            Child = new StackPanel { Children = { initials, custom, icon } }
        }, 1);

        Assert.Equal(new Size(36, 36), host.Sample(initials).Bounds.Size);
        Assert.Equal(new Size(88, 88), host.Sample(custom).Bounds.Size);
        Assert.Equal(Color.Parse(surface), Assert.IsAssignableFrom<ISolidColorBrush>(initials.Background).Color);
        Assert.Equal(Color.Parse(foreground), Assert.IsAssignableFrom<ISolidColorBrush>(initials.Foreground).Color);
        Assert.Contains(initials.GetVisualDescendants().OfType<TextBlock>(), text => text.IsVisible && text.Text == "AS");
        Assert.Equal(2, icon.StrokeWidth);
        Assert.Equal(Color.Parse(foreground), Assert.IsAssignableFrom<ISolidColorBrush>(icon.StrokeBrush).Color);
        icon.StrokeBrush = Brushes.Fuchsia;
        Assert.Same(Brushes.Fuchsia, icon.StrokeBrush);
        host.FlushLayout();
    }

    [AvaloniaTheory]
    [InlineData(ThemeAppearance.Light)]
    [InlineData(ThemeAppearance.Dark)]
    public async Task AvatarOpensTheBorrowedDrawingWhenTheOriginalBytesAreInvalid(ThemeAppearance appearance)
    {
        var ellipse = new DrawingImage
        {
            Drawing = new GeometryDrawing { Brush = Brushes.SeaGreen, Geometry = new EllipseGeometry(new Rect(0, 0, 20, 20)) }
        };
        var avatar = new Avatar
        {
            Text = "AS",
            Source = new BytesImageSource(new byte[] { 0, 1, 2, 3 }),
            FallbackSource = ArcAvatarImages.BorrowDrawing(ellipse)
        };
        var result = new TaskCompletionSource<(bool IsFallback, ImageLoadError? Error)>(
            TaskCreationOptions.RunContinuationsAsynchronously);
        avatar.ImageOpened += (_, args) => result.TrySetResult((args.IsFallback, null));
        avatar.ImageFailed += (_, args) => result.TrySetResult((args.IsFallback, args.Error));
        using var host = new ArcTestWindow(new ThemeConfigProvider
        {
            Config = new ThemeConfigBuilder().WithLanguage("Arc").WithAppearance(appearance).Build(),
            Child = avatar
        }, 1, new AtomUI.Desktop.Controls.Window());

        var outcome = await result.Task.WaitAsync(TimeSpan.FromSeconds(5), TestContext.Current.CancellationToken);
        Assert.True(outcome.IsFallback && outcome.Error is null,
            $"Fallback={outcome.IsFallback}; state={avatar.LoadState}; error={outcome.Error}");
        Assert.Equal(ImageLoadState.Loaded, avatar.LoadState);
        host.FlushLayout();
        using var frame = host.Window.CaptureRenderedFrame();
        Assert.NotNull(frame);
        using var png = new MemoryStream();
        frame.Save(png, PngBitmapEncoderOptions.Default);
        using var pixels = SKBitmap.Decode(png.ToArray());
        var center = avatar.TranslatePoint(new Rect(avatar.Bounds.Size).Center, host.Window)!.Value;
        Assert.Equal(new SKColor(46, 139, 87), pixels.GetPixel((int)center.X, (int)center.Y));
    }
}
