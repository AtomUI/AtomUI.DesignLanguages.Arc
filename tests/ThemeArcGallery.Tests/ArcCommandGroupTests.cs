using System.Diagnostics;
using ArcDesktopExamples;
using AtomUI;
using AtomUI.Controls.Arc;
using AtomUI.Desktop.Controls.Arc;
using AtomUI.Desktop.Controls.Themes.Arc;
using AtomUI.Theme.Styling;
using AtomUI.Toolkits.GalleryBase.Controls;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Input.Platform;
using Avalonia.Input.Raw;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Xunit;
using Button = AtomUI.Desktop.Controls.Button;
using ButtonVariant = AtomUI.Desktop.Controls.ButtonVariant;
using ScrollViewer = AtomUI.Desktop.Controls.ScrollViewer;
using DropdownButton = AtomUI.Desktop.Controls.DropdownButton;

namespace ThemeArcGallery.Tests;

public sealed class ArcCommandGroupTests
{
    [AvaloniaFact]
    public void RealPointerAndArrowKeysNavigateTheSameCommands()
    {
        var buttons = new[] { "A", "B", "C" }.Select(label =>
            new Button { Content = label, Width = 80, Variant = ButtonVariant.Text }).ToArray();
        var group = ArcCommandGroup.Create(buttons);
        group.HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Left;
        using var host = new ArcTestWindow(new StackPanel { Children = { group } }, 1,
            new AtomUI.Desktop.Controls.Window());
        var grid = Assert.IsType<Grid>(Assert.IsType<Border>(group).Child);
        var overlay = Assert.Single(grid.Children.OfType<Canvas>());
        Assert.False(overlay.IsHitTestVisible);
        var marker = Assert.IsType<Border>(Assert.Single(overlay.Children));
        Assert.False(marker.IsVisible);
        host.MoveTo(buttons[0]);
        Assert.True(marker.IsVisible);
        Assert.True(buttons[0].IsPointerOver);
        host.MoveTo(buttons[1]);
        Assert.True(buttons[1].IsPointerOver);
        host.MoveTo(buttons[2]);
        Assert.True(buttons[2].IsPointerOver);
        host.MoveTo(buttons[1]);
        Assert.True(buttons[1].IsPointerOver);
        Assert.False(marker.IsHitTestVisible);

        Assert.True(buttons[0].Focus());
        host.PressKey(PhysicalKey.ArrowRight);
        Assert.True(buttons[1].IsFocused);
        host.PressKey(PhysicalKey.ArrowRight);
        Assert.True(buttons[2].IsFocused);
        host.PressKey(PhysicalKey.ArrowLeft);
        Assert.True(buttons[1].IsFocused);
    }

    [AvaloniaFact]
    public async Task GalleryGroupScrollsZoomsAndClosesItsMenuWithEscape()
    {
        var cancellation = TestContext.Current.CancellationToken;
        var window = new GalleryWindow { Height = 550 };
        window.Show();
        try
        {
            window.NavigateToPage("button-group");
            Flush(window);
            var group = Assert.Single(window.GetVisualDescendants().OfType<ButtonGroup>(),
                control => control.Name == "DocumentActionsGroup");
            var arrow = Assert.Single(group.GetVisualDescendants().OfType<DropdownButton>());
            var actions = group.Items.OfType<ButtonGroupItem>().ToArray();
            Assert.Equal(3, actions.Length);
            Assert.True(actions[0].Focus(NavigationMethod.Tab));
            Press(window, PhysicalKey.ArrowRight);
            Assert.True(actions[1].IsFocused);
            Press(window, PhysicalKey.ArrowRight);
            Assert.True(actions[2].IsFocused);
            Press(window, PhysicalKey.ArrowRight);
            Assert.True(arrow.IsFocused);
            Press(window, PhysicalKey.ArrowRight);
            Assert.True(actions[0].IsFocused);
            Press(window, PhysicalKey.End);
            Assert.True(arrow.IsFocused);
            Press(window, PhysicalKey.Home);
            Assert.True(actions[0].IsFocused);
            var center = arrow.TranslatePoint(new Rect(arrow.Bounds.Size).Center, window);
            Assert.NotNull(center);
            var hit = Assert.IsAssignableFrom<Visual>(window.InputHitTest(center.Value));
            Assert.Contains(arrow, hit.GetSelfAndVisualAncestors());
            var before = arrow.Bounds;
            window.MouseDown(center.Value, MouseButton.Left);
            window.MouseUp(center.Value, MouseButton.Left);
            await WaitFor(window, () => arrow.DropdownFlyout?.IsOpen == true, cancellation);
            await WaitFor(window, () => arrow.DropdownFlyout!.Popup?.Child is Visual popup &&
                popup.GetVisualDescendants().OfType<AtomUI.Desktop.Controls.MenuItem>().Any(item => item.IsFocused), cancellation);
            Assert.Equal(before, arrow.Bounds);
            Press(window, PhysicalKey.Escape);
            await WaitFor(window, () => arrow.DropdownFlyout?.IsOpen == false && arrow.IsFocused, cancellation);
            Assert.True(Assert.Single(arrow.GetVisualDescendants().OfType<Border>(),
                part => part.Name == "PART_MenuFocus").IsEffectivelyVisible);

            Press(window, PhysicalKey.ArrowDown);
            await WaitFor(window, () => arrow.DropdownFlyout?.IsOpen == true, cancellation);
            Press(window, PhysicalKey.Escape);
            await WaitFor(window, () => arrow.DropdownFlyout?.IsOpen == false && arrow.IsFocused, cancellation);

            var scroller = group.GetVisualAncestors().OfType<ScrollViewer>().First();
            var origin = scroller.TranslatePoint(new Point(360, 295), window);
            Assert.NotNull(origin);
            window.MouseWheel(origin.Value, new Vector(0, -3));
            Flush(window);
            Assert.True(scroller.Offset.Y > 0);

            var zoomIn = Assert.Single(window.GetVisualDescendants().OfType<ButtonGroupItem>(),
                button => button.Label == "Zoom in");
            var readout = Assert.Single(window.GetVisualDescendants().OfType<ButtonGroupItem>(),
                button => button.Content is ArcRollingNumber);
            zoomIn.BringIntoView();
            Assert.True(zoomIn.Focus());
            Press(window, PhysicalKey.Enter);
            Assert.Equal("125%", Assert.IsType<ArcRollingNumber>(readout.Content).DisplayText);
            Assert.Equal("Zoom 125%, reset to 100%", ControlAutomationPeer.CreatePeerForElement(readout)?.GetName());
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public async Task GalleryGroupFoldsAndRestoresItsLabelsAndScrollsTheFocusedSegmentIntoView()
    {
        using var scene = new GalleryScenario("button-group", height: 550);
        var group = Assert.Single(scene.Controls<ButtonGroup>(), item => item.Name == "DocumentActionsGroup");
        var items = group.Items.OfType<ButtonGroupItem>().ToArray();
        Assert.Equal(["Share", "Duplicate", "Archive"], items.Select(item => item.Label));
        var originalWidths = items.Select(item => item.Bounds.Width).ToArray();
        Assert.All(items, item => Assert.True(LabelOf(item).IsEffectivelyVisible));

        group.MaxWidth = 190;
        await scene.Until(() => items.All(item => !LabelOf(item).IsEffectivelyVisible));
        Assert.Equal(items, group.Items.Cast<ButtonGroupItem>());
        Assert.All(items.Zip(originalWidths), pair => Assert.True(pair.First.Bounds.Width < pair.Second));
        Assert.InRange(group.Bounds.Width, 1, 190);
        Assert.All(items, item =>
        {
            Assert.Equal(item.Label, ControlAutomationPeer.CreatePeerForElement(item)?.GetName());
            Assert.Contains(item.GetVisualDescendants().OfType<AtomUI.Controls.IconPresenter>(),
                glyph => glyph.IsEffectivelyVisible && ReferenceEquals(glyph.Icon, item.Icon));
            var hit = Assert.IsAssignableFrom<Visual>(scene.Window.InputHitTest(scene.Center(item)));
            Assert.Contains(item, hit.GetSelfAndVisualAncestors());
        });

        var viewport = Assert.Single(group.GetVisualDescendants().OfType<Avalonia.Controls.ScrollViewer>());
        var arrow = Assert.Single(group.GetVisualDescendants().OfType<DropdownButton>());
        group.MaxWidth = 105;
        scene.Flush();
        Assert.True(viewport.Extent.Width > viewport.Viewport.Width);
        var outer = group.GetVisualAncestors().OfType<ScrollViewer>().First();
        scene.Window.MouseWheel(scene.Center(items[0]), new Vector(0, -3));
        await scene.Until(() => outer.Offset.Y > 0);
        Assert.Equal(0, viewport.Offset.X);
        Assert.True(items[0].Focus(NavigationMethod.Tab));
        scene.Press(PhysicalKey.End);
        await scene.Until(() => arrow.IsFocused && viewport.Offset.X > 0);

        group.ClearValue(Layoutable.MaxWidthProperty);
        await scene.Until(() => items.All(item => LabelOf(item).IsEffectivelyVisible));
        Assert.Equal(originalWidths, items.Select(item => item.Bounds.Width));
        Assert.True(arrow.IsFocused);

        static ContentPresenter LabelOf(ButtonGroupItem item) =>
            Assert.Single(item.GetVisualDescendants().OfType<ContentPresenter>(),
                part => part.Classes.Contains("semantic-content"));
    }

    [AvaloniaFact]
    public async Task GalleryPreviewCentersTheThreeReferenceGroupsAndRunsTheirActions()
    {
        using var scene = new GalleryScenario("button-group");
        var card = Assert.Single(scene.Controls<ShowCaseItem>());
        Assert.True(card.IsOccupyEntireRow);
        var panel = Assert.Single(card.GetVisualAncestors().OfType<ShowCaseMasonryPanel>());
        Assert.Equal(panel.Bounds.Width, card.Bounds.Width, precision: 1);
        var canvas = Assert.Single(card.GetVisualDescendants().OfType<Grid>(), control => control.Name == "ButtonGroupPreview");
        var groups = canvas.GetVisualDescendants().OfType<ButtonGroup>().ToArray();
        Assert.Equal(["DocumentActionsGroup", "ZoomActionsGroup", "EditorActionsGroup"], groups.Select(group => group.Name));
        Assert.All(groups, group =>
        {
            var center = group.TranslatePoint(new Rect(group.Bounds.Size).Center, canvas);
            Assert.NotNull(center);
            Assert.Equal(canvas.Bounds.Width / 2, center.Value.X, precision: 1);
        });
        Assert.Equal(ButtonGroupVariant.Solid, groups[2].Variant);
        Assert.All(groups[2].Items.OfType<ButtonGroupItem>(), item =>
            Assert.Contains(item.GetVisualDescendants().OfType<AtomUI.Controls.IconPresenter>(),
                glyph => ReferenceEquals(glyph.Icon, item.Icon) && Equals(glyph.IconBrush, item.Foreground)));

        var document = groups[0].Items.Cast<ButtonGroupItem>().ToArray();
        var editor = groups[2].Items.Cast<ButtonGroupItem>().ToArray();
        var width = groups[0].Bounds.Width;
        scene.Click(document[0]);
        await scene.Until(() => document[0].Label == "Copied");
        Assert.Equal("https://uiarc.dev/components/button-group", await scene.Window.Clipboard!.TryGetTextAsync());
        scene.Click(document[1]);
        Assert.Equal("Duplicated", document[1].Label);
        scene.Click(document[2]);
        Assert.Equal("Restore", document[2].Label);
        Assert.Equal(width, groups[0].Bounds.Width);
        scene.Click(document[2]);
        Assert.Equal("Archive", document[2].Label);
        scene.Click(editor[0]);
        Assert.Equal("Saved", editor[0].Label);
        scene.Click(editor[1]);
        Assert.Equal("Edit", editor[1].Label);
        scene.Click(editor[1]);
        Assert.Equal("Preview", editor[1].Label);

        var source = Assert.Single(card.GetVisualDescendants().OfType<Control>(),
            button => button.Name == "PART_ShowSourceButton");
        source.BringIntoView();
        scene.Flush();
        scene.Click(source);
        await scene.Until(() => scene.Controls<AtomUI.Desktop.Controls.Drawer>()
            .Any(drawer => drawer.IsOpen && drawer.Title == "Button group"));
        var drawer = Assert.Single(scene.Controls<AtomUI.Desktop.Controls.Drawer>(), candidate => candidate.IsOpen);
        var drawerContent = Assert.IsAssignableFrom<Control>(drawer.Content);
        await scene.Until(() => drawerContent.GetVisualDescendants().OfType<GalleryCodeViewer>()
            .Any(viewer => viewer.CodeText?.Contains("<atom:ButtonGroup", StringComparison.Ordinal) == true));
    }

    [AvaloniaFact]
    public async Task GalleryEditCentersItsCurrentContentAndKeepsOneHoverHighlight()
    {
        using var scene = new GalleryScenario("button-group");
        scene.Window.SetRenderScaling(2);
        scene.Flush();
        var zoom = Assert.Single(scene.Controls<ButtonGroup>(), group => group.Name == "ZoomActionsGroup");
        var plus = Assert.IsType<ButtonGroupItem>(zoom.Items[2]);
        for (var step = 0; step < 12; step++)
        {
            scene.Click(plus);
        }
        Assert.Equal("Zoom 400%, reset to 100%", Assert.IsType<ButtonGroupItem>(zoom.Items[1]).Label);

        var editor = Assert.Single(scene.Controls<ButtonGroup>(), group => group.Name == "EditorActionsGroup");
        var save = Assert.IsType<ButtonGroupItem>(editor.Items[0]);
        var preview = Assert.IsType<ButtonGroupItem>(editor.Items[1]);
        var icon = Assert.Single(preview.GetVisualDescendants().OfType<ContentPresenter>(),
            part => part.Classes.Contains("semantic-icon"));
        var label = Assert.Single(preview.GetVisualDescendants().OfType<ContentPresenter>(),
            part => part.Classes.Contains("semantic-content"));
        var highlight = Assert.Single(editor.GetVisualDescendants().OfType<Border>(),
            part => part.Name == "PART_Highlight");
        var canvas = Assert.IsType<Canvas>(highlight.GetVisualParent());
        var segmentBounds = preview.Bounds;
        var previewIconLeft = icon.TranslatePoint(default, preview)!.Value.X;

        scene.Click(preview);
        Assert.Equal("Edit", preview.Label);
        Assert.Equal(segmentBounds, preview.Bounds);
        var content = Assert.Single(preview.GetVisualDescendants().OfType<Control>(),
            part => part.Name == "PART_PressContent");
        var pressScale = Assert.IsType<ScaleTransform>(content.RenderTransform);
        await scene.Until(() => pressScale.ScaleX == 1 && pressScale.ScaleY == 1);
        var editIconLeft = icon.TranslatePoint(default, preview)!.Value.X;
        var editLabelLeft = label.TranslatePoint(default, preview)!.Value.X;
        Assert.True(editIconLeft > previewIconLeft);
        Assert.Equal(8d, editLabelLeft - editIconLeft - icon.Bounds.Width, precision: 1);
        Assert.Equal(preview.Bounds.Width / 2,
            (editIconLeft + editLabelLeft + label.Bounds.Width) / 2, precision: 1);

        var editHighlight = HighlightBounds(preview);
        await scene.Until(() => highlight.Opacity == 1 && highlight.Bounds == editHighlight);
        Assert.False(highlight.IsHitTestVisible);
        Assert.Equal(Color.FromRgb(36, 36, 36), Assert.IsAssignableFrom<ISolidColorBrush>(highlight.Background).Color);
        foreach (var x in new[] { 3d, preview.Bounds.Width / 2, preview.Bounds.Width - 3d })
        {
            var point = preview.TranslatePoint(new Point(x, preview.Bounds.Height / 2), scene.Window)!.Value;
            scene.Window.MouseMove(point);
            scene.Flush();
            var hit = Assert.IsAssignableFrom<Visual>(scene.Window.InputHitTest(point));
            Assert.Contains(preview, hit.GetSelfAndVisualAncestors());
            Assert.Equal(1, highlight.Opacity);
            Assert.Equal(editHighlight, highlight.Bounds);
        }

        scene.Window.MouseMove(scene.Center(save));
        await scene.Until(() => highlight.Opacity == 1 && highlight.Bounds == HighlightBounds(save));
        var outside = editor.TranslatePoint(new Point(editor.Bounds.Width / 2, editor.Bounds.Height + 8),
            scene.Window)!.Value;
        scene.Window.MouseMove(outside);
        await scene.Until(() => highlight.Opacity == 0);

        var document = Assert.Single(scene.Controls<ButtonGroup>(), group => group.Name == "DocumentActionsGroup");
        var arrow = Assert.Single(document.GetVisualDescendants().OfType<DropdownButton>());
        var arrowPoint = scene.Center(arrow);
        scene.Window.MouseMove(arrowPoint);
        var arrowHit = Assert.IsAssignableFrom<InputElement>(scene.Window.InputHitTest(arrowPoint));
        Assert.Contains(arrow, arrowHit.GetSelfAndVisualAncestors());
        Assert.Equal("Hand", arrowHit.Cursor?.ToString());
        scene.Click(arrow);
        await scene.Until(() => arrow.DropdownFlyout?.IsOpen == true);
        scene.Press(PhysicalKey.Escape);
        await scene.Until(() => arrow.DropdownFlyout?.IsOpen == false && arrow.IsFocused);

        Rect HighlightBounds(Control segment) =>
            new Rect(segment.TranslatePoint(default, canvas)!.Value, segment.Bounds.Size).Deflate(3);
    }

    [AvaloniaFact]
    public void DataBoundSegmentsHonorScopedPartStylesAndNavigateInBothOrientations()
    {
        var group = new ButtonGroup
        {
            ItemsSource = new[] { "First", "Much longer", "Last" },
            FlowDirection = FlowDirection.RightToLeft
        };
        group.Styles.Add(new Style(selector => selector.OfType<ButtonGroup>())
        {
            Children = { new ButtonGroupItemStyle { Setters = { new Setter(Visual.OpacityProperty, 0.8d) } } }
        });
        using var host = new ArcTestWindow(group, 1, new AtomUI.Desktop.Controls.Window());
        var first = Assert.IsType<ButtonGroupItem>(group.ContainerFromIndex(0));
        var middle = Assert.IsType<ButtonGroupItem>(group.ContainerFromIndex(1));
        var last = Assert.IsType<ButtonGroupItem>(group.ContainerFromIndex(2));
        Assert.Equal("First", first.Content);
        Assert.Equal(0.8, first.Opacity);
        Assert.True(host.Sample(first).Bounds.X > host.Sample(middle).Bounds.X);
        Assert.True(middle.Focus(NavigationMethod.Tab));
        host.PressKey(PhysicalKey.ArrowRight);
        Assert.True(first.IsFocused);

        group.Orientation = Orientation.Vertical;
        host.FlushLayout();
        Assert.Equal(first.Bounds.Width, middle.Bounds.Width);
        Assert.Equal(first.Bounds.Width, last.Bounds.Width);
        Assert.True(host.Sample(first).Bounds.Y < host.Sample(middle).Bounds.Y);
        host.PressKey(PhysicalKey.ArrowDown);
        Assert.True(middle.IsFocused);
    }

    [AvaloniaFact]
    public void AuthoredSegmentReleasesItsBindingsBeforeMovingToAnotherGroup()
    {
        var item = new ButtonGroupItem { Label = "Move" };
        var original = new ButtonGroup { SizeType = ButtonGroupSizeType.Small, Items = { item } };
        var destination = new ButtonGroup { Items = { new ButtonGroupItem { Label = "Existing" } } };
        using var host = new ArcTestWindow(new StackPanel { Children = { original, destination } }, 1,
            new AtomUI.Desktop.Controls.Window());
        Assert.Contains("semantic-item", item.Classes);

        original.Items.Remove(item);
        host.FlushLayout();
        Assert.DoesNotContain("semantic-item", item.Classes);
        destination.Items.Add(item);
        host.FlushLayout();
        Assert.Contains("semantic-item", item.Classes);
        Assert.Equal(destination.ContainerFromIndex(0)!.Bounds.Height, item.Bounds.Height);

        var destinationSize = item.Bounds.Size;
        original.SizeType = ButtonGroupSizeType.Middle;
        host.FlushLayout();
        Assert.Equal(destinationSize, item.Bounds.Size);
    }

    private static void Press(GalleryWindow window, PhysicalKey key)
    {
        window.KeyPressQwerty(key, RawInputModifiers.None);
        window.KeyReleaseQwerty(key, RawInputModifiers.None);
        Flush(window);
    }

    private static void Flush(GalleryWindow window)
    {
        Dispatcher.UIThread.RunJobs();
        window.UpdateLayout();
        Dispatcher.UIThread.RunJobs();
    }

    private static async Task WaitFor(GalleryWindow window, Func<bool> condition, CancellationToken cancellation)
    {
        var elapsed = Stopwatch.StartNew();
        while (!condition() && elapsed.Elapsed < TimeSpan.FromSeconds(2))
        {
            await Task.Delay(TimeSpan.FromMilliseconds(16), cancellation);
            Flush(window);
        }
        Assert.True(condition());
    }
}
