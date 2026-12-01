using ArcDesktopExamples;
using AtomUI.DesignLanguages.Arc;
using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Media.TextFormatting;
using SkiaSharp;
using Xunit;
using Button = AtomUI.Desktop.Controls.Button;
using ScrollViewer = AtomUI.Desktop.Controls.ScrollViewer;

namespace ThemeArcGallery.Tests;

public sealed class ArcTextMotionShowcaseTests
{
    [AvaloniaFact]
    public async Task RevealReplaysAtTwoWidthsAndKeepsTheCurrentChineseTextAccessible()
    {
        using var scene = new GalleryScenario("text-reveal");
        var text = Assert.Single(scene.Controls<ArcMotionText>());
        await scene.Until(() => text.RevealStarts == 1 && text.Segments > 0);
        var wideLines = text.Lines;
        Assert.Equal(7, text.Segments);
        scene.Click(Command(scene, "Use narrow width"));
        Assert.True(text.Bounds.Width <= 235);
        Assert.True(text.Lines > wideLines);

        var prior = text.RevealStarts;
        scene.Click(Command(scene, "Replay reveal"));
        Assert.Equal(prior + 1, text.RevealStarts);
        Assert.True(text.IsPlaying);
        scene.Click(Command(scene, "Show Chinese"));
        Assert.True(text.Segments > 7);
        Assert.Equal("让每一个想法都有生长的空间。", ControlAutomationPeer.CreatePeerForElement(text)!.GetName());
        scene.Window.SetMotionMode(ArcMotionMode.Reduced);
        scene.Flush();
        Assert.False(text.IsPlaying);
        scene.Click(Command(scene, "Replay reveal"));
        Assert.False(text.IsPlaying);
        Assert.Equal("让每一个想法都有生长的空间。", text.DisplayText);
    }

    [AvaloniaFact]
    public async Task InViewTitleWaitsForTheInnerViewportAndPlaysOncePerAttachment()
    {
        using var scene = new GalleryScenario("in-view-title");
        var title = Assert.Single(scene.Controls<ArcMotionText>());
        var scroll = Assert.Single(scene.Controls<ScrollViewer>(), item => item.Name == "TitleViewport");
        Assert.Equal(210, scroll.Bounds.Height);
        Assert.True(scroll.Extent.Height > scroll.Viewport.Height);
        Assert.Equal(0, title.RevealStarts);
        var pointer = scene.Center(scroll);
        scene.Window.MouseWheel(pointer, new Vector(0, -6));
        scene.Flush();
        await scene.Until(() => title.RevealStarts == 1);
        Assert.True(scroll.Offset.Y > 0);
        await scene.Until(() => !title.IsPlaying);
        scene.Window.MouseWheel(pointer, new Vector(0, 6));
        scene.Flush();
        await scene.Until(() => scroll.Offset.Y == 0);
        scene.Window.MouseWheel(pointer, new Vector(0, -6));
        scene.Flush();
        await scene.Until(() => scroll.Offset.Y > 0);
        Assert.Equal(1, title.RevealStarts);
        scene.Window.NavigateToPage("start");
        scene.Flush();
        scene.Window.NavigateToPage("in-view-title");
        scene.Flush();
        var remounted = Assert.Single(scene.Controls<ArcMotionText>());
        Assert.NotSame(title, remounted);
        Assert.Equal(0, remounted.RevealStarts);
    }

    [AvaloniaFact]
    public async Task MorphFollowsMeasuredWidthAndExposesOneTargetDuringFastChanges()
    {
        using var scene = new GalleryScenario("text-morph");
        var text = Assert.Single(scene.Controls<ArcMotionText>());
        var draft = text.Bounds.Width;
        scene.Click(Command(scene, "Send to review"));
        Assert.True(text.IsPlaying);
        await scene.Until(() => text.Bounds.Width > draft + 5 && text.IsPlaying);
        var during = text.Bounds.Width;
        scene.Click(Command(scene, "Show publish status in Chinese"));
        Assert.Equal("待发布", ControlAutomationPeer.CreatePeerForElement(text)!.GetName());
        Assert.Empty(ControlAutomationPeer.CreatePeerForElement(text)!.GetChildren());
        Assert.True(text.IsPlaying);
        await scene.Until(() => !text.IsPlaying);
        using var natural = new TextLayout("待发布", new Typeface(text.FontFamily, text.FontStyle, text.FontWeight),
            text.FontSize, Brushes.Black);
        Assert.Equal(Math.Ceiling(natural.Width), text.Bounds.Width);
        Assert.NotEqual(during, text.Bounds.Width);
    }

    [AvaloniaFact]
    public async Task ShimmerUsesVisibleFramesAndStopsInReducedModeAndAfterLeaving()
    {
        using var scene = new GalleryScenario("text-shimmer");
        var text = Assert.Single(scene.Controls<ArcMotionText>());
        await scene.Until(() => text.IsPlaying && text.FrameCount > 3);
        var early = TextPixels(scene, text);
        await Task.Delay(450, TestContext.Current.CancellationToken);
        scene.Flush();
        Assert.NotEqual(early, TextPixels(scene, text));
        scene.Click(Command(scene, "Stop shimmer"));
        Assert.False(text.IsPlaying);
        Assert.Equal("Checking draft accessibility", text.DisplayText);
        var before = text.FrameCount;
        var pausedPixels = TextPixels(scene, text);
        await Task.Delay(120, TestContext.Current.CancellationToken);
        scene.Flush();
        Assert.Equal(before, text.FrameCount);
        Assert.Equal(pausedPixels, TextPixels(scene, text));

        scene.Click(Command(scene, "Resume shimmer"));
        await scene.Until(() => text.FrameCount > before);
        scene.Window.SetMotionMode(ArcMotionMode.Reduced);
        scene.Flush();
        Assert.False(text.IsPlaying);
        var reduced = text.FrameCount;
        await Task.Delay(120, TestContext.Current.CancellationToken);
        scene.Flush();
        Assert.Equal(reduced, text.FrameCount);
        scene.Window.SetMotionMode(ArcMotionMode.Standard);
        scene.Flush();
        await scene.Until(() => text.FrameCount > reduced);
        scene.Window.NavigateToPage("start");
        scene.Flush();
        Assert.False(text.IsPlaying);
    }

    [AvaloniaFact]
    public async Task LetterAndSignedNumberReelsStaggerAndSettleTheLatestColumns()
    {
        using var scene = new GalleryScenario("slot-text");
        var word = Assert.Single(scene.Controls<ArcRollingNumber>(), number => number.RollLetters);
        var number = Assert.Single(scene.Controls<ArcRollingNumber>(), number => !number.RollLetters);
        var width = word.Bounds.Width;
        scene.Click(Command(scene, "Show Ready"));
        Assert.Equal("READY", word.DisplayText);
        Assert.True(word.IsRolling);
        await scene.Until(() => (word.WheelPosition(0) - 3) / 14 is > .08 and < .97);
        var first = (word.WheelPosition(0) - 3) / 14;
        var fifth = (word.WheelPosition(4) - 19) / 5;
        Assert.True(first > fifth + .035);
        scene.Click(Command(scene, "Show Live"));
        Assert.Equal("LIVE", ControlAutomationPeer.CreatePeerForElement(word)!.GetName());
        await scene.Until(() => !word.IsRolling);
        Assert.True(word.Bounds.Width < width);
        Assert.Equal(11, word.WheelPosition(0) % 26);
        Assert.Equal(4, word.WheelPosition(3) % 26);

        scene.Click(Command(scene, "Show 1,200"));
        scene.Click(Command(scene, "Show −23"));
        scene.Window.SetMotionMode(ArcMotionMode.Reduced);
        scene.Flush();
        Assert.False(number.IsRolling);
        Assert.Equal("-23", ControlAutomationPeer.CreatePeerForElement(number)!.GetName());
    }

    private static Button Command(GalleryScenario scene, string caption) =>
        Assert.Single(scene.Controls<Button>(), item => Equals(item.Content, caption));

    private static int TextPixels(GalleryScenario scene, ArcMotionText text)
    {
        using var frame = scene.Window.CaptureRenderedFrame();
        Assert.NotNull(frame);
        using var encoded = new MemoryStream();
        frame.Save(encoded, PngBitmapEncoderOptions.Default);
        encoded.Position = 0;
        using var bitmap = SKBitmap.Decode(encoded);
        var origin = text.TranslatePoint(default, scene.Window)!.Value;
        var hash = new HashCode();
        for (var y = (int)origin.Y; y < (int)(origin.Y + text.Bounds.Height); y++)
        {
            for (var x = (int)origin.X; x < (int)(origin.X + text.Bounds.Width); x++)
            {
                hash.Add(bitmap.GetPixel(x, y));
            }
        }
        return hash.ToHashCode();
    }
}
