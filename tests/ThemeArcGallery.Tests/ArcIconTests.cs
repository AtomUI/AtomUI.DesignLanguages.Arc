using AtomUI.Controls.Themes.Arc;
using AtomUI.Desktop.Controls;
using AtomUI.Theme;
using AtomUI.Theme.Configuration;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using Avalonia.VisualTree;
using SkiaSharp;
using Xunit;
using Window = Avalonia.Controls.Window;

namespace ThemeArcGallery.Tests;

public sealed class ArcIconTests(ITestOutputHelper output)
{
    [Theory]
    [InlineData(ThemeAppearance.Light)]
    [InlineData(ThemeAppearance.Dark)]
    public async Task ActionGlyphsRenderThroughStandardIconButtons(ThemeAppearance appearance)
    {
        await using var session = HeadlessUnitTestSession.StartNew(typeof(FrameworkLanguageTestApp));
        await session.Dispatch(() => VerifyActionGlyphs(appearance), TestContext.Current.CancellationToken);
    }

    private void VerifyActionGlyphs(ThemeAppearance appearance)
    {
        var toolbar = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 4 };
        var entries = new (string Name, Func<PathIcon> Create)[]
        {
            ("Add", ArcIcons.Add),
            ("Continue", ArcIcons.Forward),
            ("Copy", ArcIcons.Copy),
            ("Copied", ArcIcons.Success),
            ("Open menu", ArcIcons.MenuChevron)
        };

        foreach (var (name, create) in entries)
        {
            var icon = create();
            var button = new IconButton
            {
                Icon = icon, IconWidth = 24, IconHeight = 24, Width = 32, Height = 32,
                IsMotionEnabled = false
            };
            AutomationProperties.SetName(button, name);
            Assert.Equal(name, new ButtonAutomationPeer(button).GetName());
            Assert.NotSame(icon, create());
            toolbar.Children.Add(button);
        }

        var scope = new ThemeConfigProvider
        {
            Config = new ThemeConfigBuilder().WithLanguage("AntDesign").WithAppearance(appearance).Build(),
            Child = toolbar
        };
        var window = new Window
        {
            Content = scope, Width = 240, Height = 100,
            Background = appearance == ThemeAppearance.Dark ? Brushes.Black : Brushes.White
        };
        window.Show();
        try
        {
            Dispatcher.UIThread.RunJobs();
            window.UpdateLayout();
            var enabled = AssertRendered(window, toolbar);
            toolbar.IsEnabled = false;
            Dispatcher.UIThread.RunJobs();
            var disabled = AssertRendered(window, toolbar);
            for (var i = 0; i < entries.Length; i++)
            {
                Assert.NotEqual(enabled[i], disabled[i]);
            }
            output.WriteLine($"{appearance}, {window.RenderScaling}×, {entries.Length} glyphs at 24 DIP: {enabled[0]} → {disabled[0]}");
        }
        finally
        {
            window.Close();
        }
    }

    private static Color[] AssertRendered(Window window, StackPanel toolbar)
    {
        using var frame = window.CaptureRenderedFrame();
        Assert.NotNull(frame);
        using var png = new MemoryStream();
        frame.Save(png, PngBitmapEncoderOptions.Default);
        png.Position = 0;
        using var image = SKBitmap.Decode(png);
        var colors = new List<Color>();
        foreach (var button in toolbar.Children.Cast<IconButton>())
        {
            var icon = Assert.IsType<PathIcon>(button.Icon);
            Assert.True(button.IsVisualAncestorOf(icon));
            Assert.Equal(new Size(24, 24), icon.Bounds.Size);
            var brush = Assert.IsAssignableFrom<ISolidColorBrush>(button.IconBrush);
            Assert.Equal(brush.Color, Assert.IsAssignableFrom<ISolidColorBrush>(icon.Foreground).Color);
            var path = Assert.Single(icon.GetVisualDescendants().OfType<Avalonia.Controls.Shapes.Path>());
            Assert.Equal(new Size(24, 24), path.Bounds.Size);
            Assert.Equal(brush.Color, Assert.IsAssignableFrom<ISolidColorBrush>(path.Stroke).Color);
            colors.Add(brush.Color);

            var origin = icon.TranslatePoint(default, window);
            Assert.NotNull(origin);
            var left = (int)origin.Value.X;
            var top = (int)origin.Value.Y;
            var background = image.GetPixel(left, top);
            var drawn = 0;
            for (var y = 1; y < 23; y++)
            {
                for (var x = 1; x < 23; x++)
                {
                    if (image.GetPixel(left + x, top + y) != background)
                    {
                        drawn++;
                    }
                }
            }
            Assert.InRange(drawn, 10, 260);
        }

        return colors.ToArray();
    }
}
