using AtomUI.Desktop.Controls;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Input.Platform;
using Avalonia.Input.Raw;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.VisualTree;
using SkiaSharp;
using Xunit;
using Button = AtomUI.Desktop.Controls.Button;
using Carousel = AtomUI.Desktop.Controls.Carousel;
using ListBox = AtomUI.Desktop.Controls.ListBox;
using ListBoxItem = AtomUI.Desktop.Controls.ListBoxItem;
using ScrollViewer = AtomUI.Desktop.Controls.ScrollViewer;
using TextBlock = Avalonia.Controls.TextBlock;
using TextBox = Avalonia.Controls.TextBox;
using Timeline = AtomUI.Desktop.Controls.Timeline;

namespace ThemeArcGallery.Tests;

public sealed class ArcCollectionShowcaseTests
{
    [AvaloniaFact]
    public async Task ReorderKeepsTheSameRowAndRollsBackEscapeBeforeKeyboardMovesIt()
    {
        using var scene = new GalleryScenario("reorderable-list");
        var list = Assert.Single(scene.Controls<ListBox>());
        var original = list.Items.ToArray();
        Assert.True(list.Bounds.Height >= 245, $"List viewport is {list.Bounds.Height} DIP for {original.Length} draft rows");
        await scene.Until(() => list.GetVisualDescendants().OfType<ListBoxItem>().Count() == 5);
        var layout = original[2];
        var grip = ByName(scene, "Drag Page layout");
        var first = scene.Center(Assert.IsAssignableFrom<Control>(list.ContainerFromIndex(0)));
        scene.Window.MouseDown(scene.Center(grip), MouseButton.Left);
        scene.Window.MouseMove(first, RawInputModifiers.LeftMouseButton);
        scene.Window.MouseUp(first, MouseButton.Left);
        scene.Flush();
        Assert.Same(layout, list.Items[0]);
        Assert.Same(layout, list.SelectedItem);

        await scene.Until(() => scene.Controls<Button>().Any(button => AutomationProperties.GetName(button) == "Drag Page layout"));
        grip = ByName(scene, "Drag Page layout");
        var last = scene.Center(Assert.IsAssignableFrom<Control>(list.ContainerFromIndex(original.Length - 1)));
        scene.Window.MouseDown(scene.Center(grip), MouseButton.Left);
        scene.Window.MouseMove(last, RawInputModifiers.LeftMouseButton);
        scene.Flush();
        Assert.Same(layout, list.Items[^1]);
        Assert.True(list.IsKeyboardFocusWithin);
        scene.Press(PhysicalKey.Escape);
        Assert.True(scene.Shows("Order restored"));
        scene.Window.MouseUp(last, MouseButton.Left);
        scene.Flush();
        Assert.Same(layout, list.Items[0]);
        await scene.Until(() => list.ContainerFromIndex(0)?.IsFocused == true);
        scene.Press(PhysicalKey.ArrowDown, RawInputModifiers.Alt);
        Assert.Same(layout, list.Items[1]);
        Assert.Same(layout, list.SelectedItem);
    }

    [AvaloniaFact]
    public void ImageComparisonKeepsMediaAlignedThroughDragAndKeyboard()
    {
        using var scene = new GalleryScenario("image-compare");
        var frame = Assert.Single(scene.Controls<Grid>(), item => item.Name == "ComparisonViewport");
        var original = Assert.Single(scene.Controls<Image>(), item => item.Name == "OriginalCover");
        var graded = Assert.Single(scene.Controls<Image>(), item => item.Name == "GradedCover");
        Assert.NotNull(original.Source);
        Assert.Same(original.Source, graded.Source);
        Assert.Equal(original.Bounds.Size, graded.Bounds.Size);
        Assert.Equal(frame.Bounds.Width / 2, MaskWidth(), 1);
        var sample = frame.TranslatePoint(new Point(frame.Bounds.Width * .6, 32), scene.Window)!.Value;
        var before = Sample(scene, sample);
        var thumb = Command(scene, "↔");
        var point = scene.Center(thumb);
        scene.Window.MouseDown(point, MouseButton.Left);
        scene.Window.MouseMove(point + new Vector(81, 0), RawInputModifiers.LeftMouseButton);
        scene.Window.MouseUp(point + new Vector(81, 0), MouseButton.Left);
        scene.Flush();
        Assert.InRange(MaskWidth() - frame.Bounds.Width / 2, 79, 83);
        Assert.NotEqual(before, Sample(scene, sample));
        Assert.Equal(original.Bounds.Size, graded.Bounds.Size);
        Assert.True(thumb.IsFocused);
        var width = MaskWidth();
        scene.Press(PhysicalKey.ArrowLeft);
        Assert.Equal(width - frame.Bounds.Width * .05, MaskWidth(), 1);
        scene.Press(PhysicalKey.End);
        Assert.Equal(frame.Bounds.Width, MaskWidth());

        double MaskWidth() => Assert.IsType<RectangleGeometry>(graded.GetVisualParent()!.Clip).Rect.Width;
    }

    [AvaloniaFact]
    public async Task CarouselSwipesUsesTheRealNextButtonAndStopsAtTheEnd()
    {
        using var scene = new GalleryScenario("carousel");
        var carousel = Assert.Single(scene.Controls<Carousel>());
        Assert.Equal(0, carousel.SelectedIndex);
        var point = scene.Center(carousel);
        var initialHit = Assert.IsAssignableFrom<Visual>(scene.Window.InputHitTest(point));
        Assert.Contains(carousel, initialHit.GetSelfAndVisualAncestors());
        var end = point - new Vector(190, 0);
        scene.Window.MouseDown(point, MouseButton.Left);
        scene.Window.MouseMove(point - new Vector(55, 0), RawInputModifiers.LeftMouseButton);
        scene.Window.MouseMove(end, RawInputModifiers.LeftMouseButton);
        scene.Window.MouseUp(end, MouseButton.Left);
        scene.Flush();
        await scene.Until(() => carousel.SelectedIndex == 1 && scene.Shows("2 of 3 · Proofing cover"));
        var next = Assert.Single(carousel.GetVisualDescendants().OfType<CarouselNavButton>(), item => item.Name == "PART_NextButton");
        scene.Window.MouseMove(scene.Center(carousel));
        await scene.Until(() => scene.Window.InputHitTest(scene.Center(next)) is Visual hit &&
                                hit.GetSelfAndVisualAncestors().Contains(next) && next.IsEnabled);
        scene.Click(next);
        await scene.Until(() => carousel.SelectedIndex == 2 && scene.Shows("3 of 3 · Release cover"));
        Assert.True(carousel.Focus());
        scene.Press(PhysicalKey.ArrowRight);
        Assert.Equal(2, carousel.SelectedIndex);
        scene.Press(PhysicalKey.ArrowLeft);
        await scene.Until(() => carousel.SelectedIndex == 1);
        Assert.True(carousel.IsFocused);
    }

    [AvaloniaFact]
    public async Task CardStackTossAndQuickUndoRestoreTheOriginalIdentityAndZOrder()
    {
        using var scene = new GalleryScenario("card-stack");
        var stage = Assert.Single(scene.Controls<Canvas>(), item => item.Width == 380 && item.Height == 186);
        var firstStack = Cards().Select(card => (string)card.Tag!).ToArray();
        Assert.Equal(["layout", "copy", "outline"], firstStack);
        var top = Assert.Single(Cards(), card => card.IsHitTestVisible);
        var point = scene.Center(top);
        var end = point + new Vector(113, 0);
        scene.Window.MouseDown(point, MouseButton.Left);
        scene.Window.MouseMove(end, RawInputModifiers.LeftMouseButton);
        scene.Window.MouseUp(end, MouseButton.Left);
        scene.Flush();
        Assert.True(scene.Shows("Discarded Draft outline"));
        Assert.Equal("copy", Assert.Single(Cards(), card => card.IsHitTestVisible).Tag);
        scene.Click(Command(scene, "Undo discard"));
        Assert.True(scene.Shows("Restored Draft outline"));
        await Task.Delay(290, TestContext.Current.CancellationToken);
        scene.Flush();
        Assert.Equal(firstStack, Cards().Select(card => (string)card.Tag!));
        Assert.Equal("outline", Assert.Single(Cards(), card => card.IsHitTestVisible).Tag);

        Card[] Cards() => stage.Children.OfType<Card>().ToArray();
    }

    [AvaloniaFact]
    public void TimelineStillSortsNewEventsInsideTheActualDayGroup()
    {
        using var scene = new GalleryScenario("timeline");
        var timeline = Assert.Single(scene.Controls<Timeline>());
        Assert.Equal(2, timeline.Items.Count);
        scene.Click(Command(scene, "Append next day"));
        Assert.Equal(3, timeline.Items.Count);
        var last = Assert.IsType<TimelineItem>(timeline.Items[^1]);
        var text = last.GetVisualDescendants().OfType<TextBlock>().Select(item => item.Text).Where(value => value is not null).ToArray();
        Assert.Contains("01 Dec 2026", text);
        Assert.True(Array.IndexOf(text, "09:00  Draft updated") < Array.IndexOf(text, "11:00  Review handoff"));
        Assert.Contains("09:00  Draft updated", text);
        Assert.Contains("11:00  Review handoff", text);
    }

    [AvaloniaFact]
    public async Task ChatKeepsReactionAttachmentAndReadStateWhenAReplyArrives()
    {
        using var scene = new GalleryScenario("chat-thread");
        var viewport = Assert.Single(scene.Controls<ScrollViewer>(), item => item.Width == 462);
        Assert.True(scene.Shows("2 unread"));
        Assert.True(scene.Shows("30 Nov 2026"));
        var reaction = ByName(scene, "Like, 3 reactions");
        scene.Click(reaction);
        Assert.Equal("Like, 4 reactions, including yours", AutomationProperties.GetName(reaction));
        scene.Click(Command(scene, "Mark messages read"));
        Assert.True(scene.Shows("Messages read"));
        scene.Click(Command(scene, "Attach sample brief"));
        Assert.True(scene.Shows("Attached · Review brief.txt"));
        var composer = Assert.Single(scene.Controls<TextArea>());
        scene.Click(composer);
        scene.Type("Covers reviewed.");
        scene.Click(Command(scene, "Send message"));
        Assert.True(scene.Shows("Covers reviewed."));
        await scene.Until(() => viewport.Offset.Y > 0);
        var file = Command(scene, "Review brief.txt");
        scene.Click(file);
        await scene.Until(() => scene.Shows("Copied Review brief.txt"));
        Assert.Equal("Review the headline and the first cover.", await scene.Window.Clipboard!.TryGetTextAsync());

        scene.Click(Command(scene, "Simulate reply"));
        Assert.True(scene.Shows("Morgan is typing…"));
        await scene.Until(() => scene.Shows("Thanks. I will add the final notes."));
        Assert.True(scene.Shows("1 unread"));
        Assert.Equal("Like, 4 reactions, including yours", AutomationProperties.GetName(reaction));
    }

    [AvaloniaFact]
    public async Task CommentReplyQuotesAndMentionsThenEditsAndResolvesTheSameThread()
    {
        using var scene = new GalleryScenario("comment-thread");
        scene.Click(Named(scene, "Quote_1"));
        Assert.True(scene.Shows("Reply to Ada"));
        var input = Assert.Single(scene.Controls<TextBox>(), element => element.Name == "PART_TextArea" && element.IsEffectivelyVisible);
        scene.Click(input);
        scene.Type("@");
        scene.Type("m");
        var mentions = Assert.Single(scene.Controls<Mentions>());
        await scene.Until(() => mentions.IsDropDownOpen);
        scene.Press(PhysicalKey.ArrowDown);
        scene.Press(PhysicalKey.Enter);
        await scene.Until(() => mentions.Value == "@morgan ");
        scene.Type("the new action is clearer.");
        scene.Click(Command(scene, "Save reply"));
        Assert.True(scene.Shows("Replied to Ada"));
        var added = Assert.Single(scene.Controls<Border>(), card => card.Name == "Comment_4");
        Assert.Equal(18, added.Margin.Left);
        Assert.Contains(added.GetVisualDescendants().OfType<TextBlock>(), item => item.Text == "Could we make the action clearer on the cover?");
        Assert.Contains(added.GetVisualDescendants().OfType<TextBlock>(), item => item.Text == "@morgan the new action is clearer.");

        var edit = Named(scene, "Edit_4");
        edit.BringIntoView();
        scene.Flush();
        scene.Click(edit);
        scene.Click(input);
        input.SelectAll();
        scene.Type("Revised: the new cover is ready.");
        scene.Click(Command(scene, "Save edit"));
        Assert.True(scene.Shows("Comment updated"));
        Assert.True(scene.Shows("Revised: the new cover is ready."));
        Assert.Single(scene.Controls<Border>(), card => card.Name == "Comment_4");

        var resolve = Named(scene, "Resolve_1");
        resolve.BringIntoView();
        scene.Flush();
        scene.Click(resolve);
        Assert.True(scene.Shows("Thread resolved"));
        Assert.False(Named(scene, "Reply_4").IsEnabled);
        scene.Click(Named(scene, "Resolve_1"));
        Assert.True(scene.Shows("Thread reopened"));
        Assert.True(Named(scene, "Reply_4").IsEnabled);
    }

    private static Button Command(GalleryScenario scene, string caption) =>
        Assert.Single(scene.Controls<Button>(), item => Equals(item.Content, caption));

    private static Button ByName(GalleryScenario scene, string name) =>
        Assert.Single(scene.Controls<Button>(), item => AutomationProperties.GetName(item) == name);

    private static Button Named(GalleryScenario scene, string name) =>
        Assert.Single(scene.Controls<Button>(), item => item.Name == name);

    private static SKColor Sample(GalleryScenario scene, Point point)
    {
        using var frame = scene.Window.CaptureRenderedFrame();
        Assert.NotNull(frame);
        using var encoded = new MemoryStream();
        frame.Save(encoded, PngBitmapEncoderOptions.Default);
        encoded.Position = 0;
        using var bitmap = SKBitmap.Decode(encoded);
        return bitmap.GetPixel((int)point.X, (int)point.Y);
    }
}
