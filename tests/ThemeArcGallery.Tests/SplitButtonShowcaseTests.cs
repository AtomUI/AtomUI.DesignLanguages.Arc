using AtomUI;
using AtomUI.Controls;
using AtomUI.DesignLanguages.Arc;
using AtomUI.Desktop.Controls;
using AtomUI.Icons.AntDesign;
using AtomUI.Toolkits.GalleryBase.Controls;
using AtomUI.Toolkits.GalleryBase.SourceCode;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Input.Platform;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Headless;
using Avalonia.Rendering.Composition;
using Avalonia.VisualTree;
using SkiaSharp;
using ThemeArcGallery.ShowCases.SplitButtons;
using Xunit;
using Button = AtomUI.Desktop.Controls.Button;
using CheckBox = AtomUI.Desktop.Controls.CheckBox;
using MenuFlyout = AtomUI.Desktop.Controls.MenuFlyout;
using MenuItem = AtomUI.Desktop.Controls.MenuItem;
using NumericUpDown = AtomUI.Desktop.Controls.NumericUpDown;
using Segmented = AtomUI.Desktop.Controls.Segmented;
using SplitButton = AtomUI.Desktop.Controls.SplitButton;

namespace ThemeArcGallery.Tests;

public sealed class SplitButtonShowcaseTests
{
    [AvaloniaFact]
    public void BasicAndArcCardsShareTheFirstRowWithoutAClippedShadow()
    {
        using var scene = new GalleryScenario("split-button");
        var basic = Assert.Single(scene.Controls<ShowCaseItem>(), item => item.SourceKey == "basic");
        var arc = Assert.Single(scene.Controls<ShowCaseItem>(), item => item.SourceKey == "arc");
        var first = new Rect(basic.TranslatePoint(default, scene.Window)!.Value, basic.Bounds.Size);
        var second = new Rect(arc.TranslatePoint(default, scene.Window)!.Value, arc.Bounds.Size);
        Assert.Equal(first.Width, second.Width);
        Assert.Equal(first.Y, second.Y);
        Assert.True(first.Right < second.X);
        Assert.All(new[] { basic, arc }, card =>
        {
            var frame = Assert.Single(card.GetVisualDescendants().OfType<Border>(), border => border.Name == "PART_RootBorder");
            Assert.True(frame.CornerRadius.TopLeft > 0);
            Assert.Equal(default(BoxShadows), frame.BoxShadow);
        });
    }

    [AvaloniaFact]
    public void CustomSizeExamplesHaveRoomForTheirMainLabels()
    {
        using var scene = new GalleryScenario("split-button");
        var custom = scene.Controls<SplitButton>().Where(button => Equals(button.Content, "Custom")).ToArray();
        Assert.Equal(2, custom.Length);
        Assert.All(custom, split =>
        {
            var primary = Part(split, "semantic-primary");
            Assert.Equal(CustomizableSizeType.Custom, primary.SizeType);
            Assert.True(primary.Bounds.Height - primary.Padding.Top - primary.Padding.Bottom > primary.FontSize);
            Assert.Contains(primary.GetVisualDescendants().OfType<Avalonia.Controls.TextBlock>(),
                text => text.Text == "Custom" && text.Bounds.Height > 0);
        });
    }

    [AvaloniaFact]
    public void ArcComparisonDividerKeepsOneDipOfVisualContrast()
    {
        using var scene = new GalleryScenario("split-button");
        scene.Window.SetRenderScaling(2);
        scene.Flush();

        var split = Assert.Single(scene.Controls<SplitButton>(), button => button.Name == "ArcComparisonSplitButton");
        var stroke = DividerStroke(split);
        Assert.Equal(1, stroke.Bounds.Width);
        Assert.InRange(DividerContrastWidth(scene, split, stroke), 1.8, 2.1);
    }

    [AvaloniaFact]
    public async Task LargeSolidSegmentsKeepAlignedEdgesDuringPressAndRelease()
    {
        using var scene = new GalleryScenario("split-button");
        scene.Window.SetRenderScaling(2);
        scene.Flush();
        var split = Assert.Single(scene.Controls<SplitButton>(),
            button => button.IsPrimaryButtonType && button.SizeType == CustomizableSizeType.Large);
        var scroll = split.GetVisualAncestors().OfType<Avalonia.Controls.ScrollViewer>().First();
        // Match the reported viewport: the Large solid preset starts at physical row 1061 at rest.
        scroll.Offset = new Vector(0, split.TranslatePoint(default, scene.Window)!.Value.Y - 530.5);
        scene.Flush();
        var origin = split.TranslatePoint(default, scene.Window)!.Value;
        Assert.Equal(530.5, origin.Y);

        var primary = Part(split, "semantic-primary");
        var secondary = Part(split, "semantic-secondary");
        var layout = Assert.IsType<Grid>(primary.GetVisualParent());
        var primaryBounds = primary.Bounds;
        var secondaryBounds = secondary.Bounds;
        var press = scene.Center(primary);
        var anchor = scene.Center(secondary);
        var visual = ElementComposition.GetElementVisual(split)!;
        var scaling = scene.Window.RenderScaling;
        var dividerLeft = DividerStroke(split).TranslatePoint(default, split)!.Value.X;
        var clicks = 0;
        split.Click += (_, _) => clicks++;
        Assert.Null(layout.CacheMode);
        using var restingPixels = CapturePixels(scene);
        var restingEdges = AssertAlignedEdges(restingPixels);

        scene.Window.MouseMove(press);
        scene.Window.MouseDown(press, MouseButton.Left);
        Assert.True(primary.IsPressed);
        Assert.False(secondary.IsPressed);
        await scene.Until(() => Math.Abs(visual.Scale.X - 0.97) < 0.0001);
        await Task.Delay(ArcMotionPresets.Standard, TestContext.Current.CancellationToken);
        var center = visual.CenterPoint;
        var x = (int)Math.Floor((origin.X + center.X + (dividerLeft - center.X) * visual.Scale.X) * scaling);
        using var pixels = CapturePixels(scene);
        var pressedEdges = AssertAlignedEdges(pixels);
        Assert.True(pressedEdges.Top > restingEdges.Top && pressedEdges.Bottom < restingEdges.Bottom);
        foreach (var localY in new[] { 0.5, 12, split.Bounds.Height })
        {
            var y = (int)Math.Floor((origin.Y + center.Y + (localY - center.Y) * visual.Scale.Y) * scaling);
            var colors = Enumerable.Range(x - 4, 12).Select(column => pixels.GetPixel(column, y).Red).ToArray();
            // The neutral pressed surface and the divider have the same tone. Across the join, coverage
            // should transition directly towards the darker arrow, including at the antialiased edges.
            Assert.Equal(colors.OrderDescending().ToArray(), colors);
        }
        Assert.IsType<BitmapCache>(layout.CacheMode);
        Assert.Equal(primaryBounds, primary.Bounds);
        Assert.Equal(secondaryBounds, secondary.Bounds);

        scene.Window.MouseUp(press, MouseButton.Left);
        await Task.Delay(16, TestContext.Current.CancellationToken);
        using var returningPixels = CapturePixels(scene);
        AssertAlignedEdges(returningPixels);
        await scene.Until(() => visual.Scale.X == 1 && layout.CacheMode is null);
        using var releasedPixels = CapturePixels(scene);
        Assert.Equal(restingEdges, AssertAlignedEdges(releasedPixels));
        Assert.Equal(1, clicks);
        Assert.Equal(anchor, scene.Center(secondary));
        scene.Click(secondary);
        await scene.Until(() => split.Flyout!.IsOpen);
        Assert.Equal(anchor, scene.Center(secondary));
        Assert.Equal(1, clicks);
        scene.Press(PhysicalKey.Escape);
        await scene.Until(() => !split.Flyout!.IsOpen && secondary.IsFocused);

        (int Top, int Bottom) AssertAlignedEdges(SKBitmap frame)
        {
            var primaryEdges = ReadEdges(dividerLeft - 8);
            Assert.Equal(primaryEdges, ReadEdges(dividerLeft + 8));
            return primaryEdges;

            (int Top, int Bottom) ReadEdges(double sampleX)
            {
                var column = (int)((origin.X + sampleX) * scaling);
                var firstRow = (int)((origin.Y - 4) * scaling);
                var lastRow = (int)((origin.Y + split.Bounds.Height + 4) * scaling);
                var backdrop = frame.GetPixel(column, firstRow).Red;
                var fill = frame.GetPixel(column, (int)((origin.Y + 8) * scaling)).Red;
                var visibleEdge = backdrop - (backdrop - fill) * 0.05;
                var covered = Enumerable.Range(firstRow, lastRow - firstRow + 1)
                    .Where(row => frame.GetPixel(column, row).Red < visibleEdge);
                return (covered.First(), covered.Last());
            }
        }
    }

    [AvaloniaFact]
    public async Task PressedDangerDividerKeepsOneDipOfVisualContrast()
    {
        using var scene = new GalleryScenario("split-button");
        scene.Window.SetRenderScaling(2);
        var split = Assert.Single(scene.Controls<SplitButton>(), button => Equals(button.Content, "Discard copy"));
        split.GetVisualAncestors().OfType<Avalonia.Controls.ScrollViewer>().First().Offset = new Vector(0, 650);
        scene.Flush();

        var primary = Part(split, "semantic-primary");
        var secondary = Part(split, "semantic-secondary");
        var stroke = DividerStroke(split);
        var anchor = scene.Center(secondary);
        var press = scene.Center(primary);
        scene.Window.MouseMove(press);
        scene.Window.MouseDown(press, MouseButton.Left);
        Assert.True(primary.IsPressed);
        var visual = ElementComposition.GetElementVisual(split)!;
        await scene.Until(() => Math.Abs(visual.Scale.X - 0.97) < 0.0001);
        await Task.Delay(ArcMotionPresets.Standard, TestContext.Current.CancellationToken);
        Assert.Equal(visual.Scale.X, visual.Scale.Y);
        Assert.Equal(anchor, scene.Center(secondary));
        Assert.InRange(DividerContrastWidth(scene, split, stroke), 1.75, 2.1);
        scene.Window.MouseUp(press, MouseButton.Left);
    }

    private static Border DividerStroke(SplitButton split) =>
        Assert.Single(split.GetVisualDescendants().OfType<Border>(), border => border.Name == "PART_SeparatorStroke");

    [AvaloniaTheory]
    [InlineData("Large", 0)]
    [InlineData("Discard copy", 650)]
    public async Task SolidTriggerFillIsContinuousWhileMenuIsOpen(string label, int scrollOffset)
    {
        using var scene = new GalleryScenario("split-button");
        scene.Window.SetRenderScaling(2);
        var split = Assert.Single(scene.Controls<SplitButton>(),
            button => button.IsPrimaryButtonType && Equals(button.Content, label));
        split.GetVisualAncestors().OfType<Avalonia.Controls.ScrollViewer>().First().Offset = new Vector(0, scrollOffset);
        scene.Flush();
        var trigger = Part(split, "semantic-secondary");
        var divider = DividerStroke(split);
        var anchor = scene.Center(trigger);
        var flyout = Assert.IsType<MenuFlyout>(split.Flyout);
        Assert.Equal(1, divider.Bounds.Width);

        scene.Window.MouseMove(anchor);
        scene.Flush();
        Assert.True(trigger.IsPointerOver);
        scene.Click(trigger);
        await scene.Until(() => flyout.IsOpen && flyout.Popup?.Child?.IsEffectivelyVisible == true);
        await Task.Delay(ArcMotionPresets.Standard, TestContext.Current.CancellationToken);
        var hovered = SampleTrigger();

        scene.Window.MouseMove(new Point(600, 480));
        scene.Flush();
        await scene.Until(() => !trigger.IsPointerOver);
        await Task.Delay(ArcMotionPresets.Standard, TestContext.Current.CancellationToken);
        var unhovered = SampleTrigger();
        Assert.True(flyout.IsOpen);
        Assert.Equal(anchor, scene.Center(trigger));

        scene.Press(PhysicalKey.Escape);
        await scene.Until(() => !flyout.IsOpen && trigger.IsFocused);
        Assert.Equal(anchor, scene.Center(trigger));
        Assert.Equal(hovered.Expected, hovered.Actual);
        Assert.Equal(unhovered.Expected, unhovered.Actual);

        (SKColor[] Expected, SKColor[] Actual) SampleTrigger()
        {
            scene.Flush();
            var origin = trigger.TranslatePoint(default, scene.Window)!.Value;
            var scale = scene.Window.RenderScaling;
            var x = (int)(origin.X * scale);
            var y = (int)((origin.Y + trigger.Bounds.Height / 4) * scale);
            var insideX = (int)((origin.X + trigger.Bounds.Width / 4) * scale);
            var top = (int)(origin.Y * scale);
            using var pixels = CapturePixels(scene);
            var background = ToPixel(trigger.Background);
            var primary = ToPixel(Part(split, "semantic-primary").Background);
            Assert.NotEqual(primary, background);
            return ([primary, ToPixel(divider.Background), background, background, background],
                [pixels.GetPixel(x - 3, y), pixels.GetPixel(x - 1, y), pixels.GetPixel(x, y),
                    pixels.GetPixel(insideX, y), pixels.GetPixel(insideX, top)]);
        }

        static SKColor ToPixel(IBrush? brush)
        {
            var color = Assert.IsAssignableFrom<ISolidColorBrush>(brush).Color;
            return new SKColor(color.R, color.G, color.B, color.A);
        }
    }

    private static double DividerContrastWidth(GalleryScenario scene, SplitButton split, Border stroke)
    {
        var visual = ElementComposition.GetElementVisual(split)!;
        var scale = scene.Window.RenderScaling;
        var splitOrigin = split.TranslatePoint(default, scene.Window)!.Value;
        var strokeOrigin = stroke.TranslatePoint(default, split)!.Value;
        var center = visual.CenterPoint;
        var x = (splitOrigin.X + center.X + (strokeOrigin.X - center.X) * visual.Scale.X) * scale;
        var y = (int)((splitOrigin.Y + center.Y + (strokeOrigin.Y + stroke.Bounds.Height / 4 - center.Y) * visual.Scale.Y) * scale);
        var width = stroke.Bounds.Width * visual.Scale.X * scale;
        var first = (int)Math.Floor(x) - 3;
        var last = (int)Math.Ceiling(x + width) + 3;
        using var pixels = CapturePixels(scene);
        var left = pixels.GetPixel(first, y).Green;
        var right = pixels.GetPixel(last - 1, y).Green;
        var divider = Assert.IsAssignableFrom<ISolidColorBrush>(stroke.Background).Color.G;
        // On these light-theme examples the green channel measures the seam's contrast against both segments.
        return Enumerable.Range(first, last - first).Sum(column =>
        {
            var surface = column + 0.5 < x + width / 2 ? left : right;
            return Math.Max(0, pixels.GetPixel(column, y).Green - surface) / (double)(divider - surface);
        });
    }

    private static SKBitmap CapturePixels(GalleryScenario scene)
    {
        scene.Flush();
        using var frame = scene.Window.CaptureRenderedFrame();
        Assert.NotNull(frame);
        using var stream = new MemoryStream();
        frame.Save(stream, PngBitmapEncoderOptions.Default);
        stream.Position = 0;
        return SKBitmap.Decode(stream);
    }

    [AvaloniaFact]
    public void LargePresetsShareTheirEdgesAndUseOneInsetDivider()
    {
        using var scene = new GalleryScenario("split-button");
        scene.Window.SetRenderScaling(2);
        scene.Flush();
        var large = scene.Controls<SplitButton>().Where(button => button.SizeType == CustomizableSizeType.Large).ToArray();
        Assert.Equal(2, large.Length);
        foreach (var split in large)
        {
            var primary = Part(split, "semantic-primary");
            var secondary = Part(split, "semantic-secondary");
            var mainRect = new Rect(primary.TranslatePoint(default, scene.Window)!.Value, primary.Bounds.Size);
            var triggerRect = new Rect(secondary.TranslatePoint(default, scene.Window)!.Value, secondary.Bounds.Size);
            Assert.Equal(mainRect.Top, triggerRect.Top);
            Assert.Equal(mainRect.Bottom, triggerRect.Bottom);
            Assert.Equal(50, mainRect.Height);
            Assert.Equal(14, secondary.IconHeight);
            Assert.Equal(14, secondary.IconWidth);
        }

        var solid = Assert.Single(large, button => button.IsPrimaryButtonType);
        var outlined = Assert.Single(large, button => !button.IsPrimaryButtonType);
        Assert.Equal(new CornerRadius(16, 0, 0, 16), Part(solid, "semantic-primary").EffectiveCornerRadius);
        Assert.Equal(new CornerRadius(0, 16, 16, 0), Part(solid, "semantic-secondary").EffectiveCornerRadius);
        Assert.Equal(new CornerRadius(16, 0, 0, 16), Part(outlined, "semantic-primary").EffectiveCornerRadius);
        Assert.Equal(new CornerRadius(0, 16, 16, 0), Part(outlined, "semantic-secondary").EffectiveCornerRadius);

        var sizesCard = Assert.Single(scene.Controls<ShowCaseItem>(), item => item.SourceKey == "sizes");
        Assert.Empty(sizesCard.GetVisualDescendants().OfType<CompactSpace>());
        var smallSolid = Assert.Single(sizesCard.GetVisualDescendants().OfType<SplitButton>(),
            button => button.SizeType == CustomizableSizeType.Small && button.IsPrimaryButtonType);
        var smallOutlined = Assert.Single(sizesCard.GetVisualDescendants().OfType<SplitButton>(),
            button => button.SizeType == CustomizableSizeType.Small && !button.IsPrimaryButtonType);
        var middleSolid = Assert.Single(sizesCard.GetVisualDescendants().OfType<SplitButton>(),
            button => button.SizeType == CustomizableSizeType.Middle && button.IsPrimaryButtonType);
        var middleOutlined = Assert.Single(sizesCard.GetVisualDescendants().OfType<SplitButton>(),
            button => button.SizeType == CustomizableSizeType.Middle && !button.IsPrimaryButtonType);
        Assert.Equal(new CornerRadius(12, 0, 0, 12), Part(smallSolid, "semantic-primary").EffectiveCornerRadius);
        Assert.Equal(new CornerRadius(12, 0, 0, 12), Part(smallOutlined, "semantic-primary").EffectiveCornerRadius);
        Assert.Equal(new CornerRadius(14, 0, 0, 14), Part(middleSolid, "semantic-primary").EffectiveCornerRadius);
        Assert.Equal(new CornerRadius(14, 0, 0, 14), Part(middleOutlined, "semantic-primary").EffectiveCornerRadius);
        Assert.Equal(12, Part(smallSolid, "semantic-secondary").IconHeight);
        Assert.Equal(12, Part(middleSolid, "semantic-secondary").IconHeight);

        var divider = Assert.Single(solid.GetVisualDescendants().OfType<Border>(),
            border => border.Name == "PART_SeparatorSpace");
        var stroke = Assert.IsType<Border>(divider.Child);
        var brush = Assert.IsAssignableFrom<ISolidColorBrush>(stroke.Background);
        Assert.Equal(255, brush.Color.A);
        Assert.InRange(brush.Color.R, (byte)42, (byte)52);
        Assert.Equal(Color.Parse("#0B0B0B"), Assert.IsAssignableFrom<ISolidColorBrush>(divider.Background).Color);
        Assert.Equal(solid.BorderThickness.Left, divider.Bounds.Width);
        Assert.Equal(50, divider.Bounds.Height);
        Assert.Equal(divider.Bounds.Height - solid.BorderThickness.Top - solid.BorderThickness.Bottom, stroke.Bounds.Height);
    }

    [AvaloniaFact]
    public async Task DropdownMenuMatchesArcPopupRadiusPaddingAndConcentricItemGeometry()
    {
        using var scene = new GalleryScenario("split-button");
        var split = Assert.Single(scene.Controls<SplitButton>(), button => button.Name == "BasicSplitButton");
        var secondary = Part(split, "semantic-secondary");
        scene.Click(secondary);
        await scene.Until(() => split.Flyout!.IsOpen && split.Flyout.Popup?.Child is not null);

        var popupChild = Assert.IsAssignableFrom<Visual>(split.Flyout!.Popup!.Child);
        var popupRoot = Assert.Single(popupChild.GetVisualDescendants()
            .OfType<ArrowDecoratedBox>(), box => box.Classes.Contains("semantic-popup-root"));
        var items = popupChild.GetVisualDescendants().OfType<AtomUI.Desktop.Controls.MenuItem>().ToArray();
        Assert.Equal(2, items.Length);

        Assert.Equal(new CornerRadius(20), popupRoot.CornerRadius);
        Assert.Equal(new Thickness(5), popupRoot.Padding);
        Assert.Equal(new Thickness(1), popupRoot.BorderThickness);
        Assert.Equal(192d, popupRoot.MinWidth);

        var first = items[0];
        var last = items[^1];
        Assert.Equal(new CornerRadius(14), first.CornerRadius);
        Assert.Equal(new Thickness(11, 0), first.Padding);
        Assert.Equal(36d, first.Bounds.Height);

        var rootOrigin = popupRoot.TranslatePoint(default, scene.Window)!.Value;
        var firstOrigin = first.TranslatePoint(default, scene.Window)!.Value;
        var lastOrigin = last.TranslatePoint(default, scene.Window)!.Value;
        Assert.Equal(6d, firstOrigin.X - rootOrigin.X, precision: 1);
        Assert.Equal(6d, (rootOrigin.X + popupRoot.Bounds.Width) - (firstOrigin.X + first.Bounds.Width), precision: 1);
        Assert.Equal(6d, firstOrigin.Y - rootOrigin.Y, precision: 1);
        Assert.Equal(6d, (rootOrigin.Y + popupRoot.Bounds.Height) - (lastOrigin.Y + last.Bounds.Height), precision: 1);

        scene.Press(PhysicalKey.Escape);
        await scene.Until(() => !split.Flyout.IsOpen);

        split.IsArrowVisible = true;
        scene.Click(secondary);
        await scene.Until(() => split.Flyout!.IsOpen && split.Flyout.Popup?.Child is not null);
        var arrow = Assert.Single(split.Flyout!.Popup!.Child!.GetVisualDescendants().OfType<ArrowIndicator>());
        Assert.Equal(16d, arrow.ArrowSize);
        Assert.True(arrow.Bounds.Width >= 15d && arrow.Bounds.Height >= 5d,
            $"Expected visible popup arrow geometry, got {arrow.Bounds.Width}x{arrow.Bounds.Height}.");
        scene.Press(PhysicalKey.Escape);
        await scene.Until(() => !split.Flyout.IsOpen);
    }

    [AvaloniaFact]
    public async Task PlainArcSplitButtonFlipsItsDefaultChevronAndKeepsTheAnchor()
    {
        using var scene = new GalleryScenario("split-button");
        var split = Assert.Single(scene.Controls<SplitButton>(), button => button.Name == "BasicSplitButton");
        var secondary = Part(split, "semantic-secondary");
        var indicator = Assert.IsType<DownOutlined>(split.OpenIndicator);
        var rotation = Assert.IsType<RotateTransform>(indicator.RenderTransform);
        var before = secondary.TranslatePoint(default, scene.Window);
        var inFlight = false;
        var startedClosingBeforeClosed = false;
        rotation.PropertyChanged += (_, change) =>
        {
            if (change.Property == RotateTransform.AngleProperty && rotation.Angle is > 0 and < 180)
                inFlight = true;
            if (change.Property == RotateTransform.AngleProperty && split.Flyout?.IsOpen == true && rotation.Angle < 179.5)
                startedClosingBeforeClosed = true;
        };

        scene.Click(secondary);
        await scene.Until(() => split.Flyout!.IsOpen && Math.Abs(rotation.Angle - 180) < 0.1);
        Assert.True(inFlight);
        Assert.Equal(before, secondary.TranslatePoint(default, scene.Window));
        startedClosingBeforeClosed = false;
        scene.Press(PhysicalKey.Escape);
        await scene.Until(() => !split.Flyout!.IsOpen && rotation.Angle < 0.1 && secondary.IsFocused);
        Assert.True(startedClosingBeforeClosed, "Expected chevron to start closing immediately when close motion begins.");
        split.IsMotionEnabled = false;
        scene.Click(secondary);
        await scene.Until(() => split.Flyout!.IsOpen);
        Assert.Equal(180, rotation.Angle);
        Assert.Equal(before, secondary.TranslatePoint(default, scene.Window));
    }

    [AvaloniaFact]
    public async Task ArcExampleCrossfadesIconsAndKeepsTheMenuAnchor()
    {
        using var scene = new GalleryScenario("split-button");
        var split = Assert.Single(scene.Controls<SplitButton>(), button => button.Name == "ArcComparisonSplitButton");
        var primary = Part(split, "semantic-primary");
        var secondary = Part(split, "semantic-secondary");
        var ready = Assert.Single(split.GetVisualDescendants().OfType<IconPresenter>(), icon => icon.Name == "ArcSplitReadyIcon");
        var copied = Assert.Single(split.GetVisualDescendants().OfType<IconPresenter>(), icon => icon.Name == "ArcSplitCopiedIcon");
        Assert.IsType<CopyOutlined>(ready.Icon);
        Assert.IsType<CheckOutlined>(copied.Icon);
        Assert.IsType<DownOutlined>(split.OpenIndicator);
        Assert.NotNull(ready.IconBrush);
        var anchor = secondary.TranslatePoint(default, scene.Window)!.Value;
        var extent = secondary.Bounds.Size;
        var overlapped = false;
        var samples = new List<(double Ready, double Copied)>();
        copied.PropertyChanged += (_, change) =>
        {
            if (change.Property == Visual.OpacityProperty)
            {
                samples.Add((ready.Opacity, copied.Opacity));
                overlapped |= copied.Opacity is > 0 and < 1 && ready.Opacity is > 0 and < 1;
            }
        };

        scene.Click(primary);
        await scene.Until(() => AutomationProperties.GetName(split) == "Copied");
        scene.Click(secondary);
        await scene.Until(() => split.Flyout!.IsOpen);
        Assert.Equal(anchor, secondary.TranslatePoint(default, scene.Window));
        Assert.Equal(extent, secondary.Bounds.Size);
        await scene.Until(() => copied.Opacity == 1 && ready.Opacity == 0);
        Assert.True(overlapped, $"Mode {ArcMotion.GetMode(split)}, motion {split.IsMotionEnabled}, opacity {string.Join(", ", samples)}");
        Assert.Equal(anchor, secondary.TranslatePoint(default, scene.Window));
        var rotation = Assert.IsType<RotateTransform>(split.OpenIndicator!.RenderTransform);
        await scene.Until(() => Math.Abs(rotation.Angle - 180) < 0.1);
        Assert.Equal("https://uiarc.dev/components/split-button", await scene.Window.Clipboard!.TryGetTextAsync());
        scene.Press(PhysicalKey.Escape);
        await scene.Until(() => !split.Flyout!.IsOpen && secondary.IsFocused);
    }

    [AvaloniaFact]
    public async Task SemanticTabFindsTheRealPopupAndReleasesItOnReturn()
    {
        using var scene = new GalleryScenario("split-button");
        var host = Assert.Single(scene.Controls<GalleryShowCaseHost>());
        host.SelectedTab = GalleryShowCaseTab.SemanticParts;
        await scene.Until(() => scene.Controls<SemanticPartPreview>().Any(preview => preview.AdditionalRoots.Count > 0));
        var preview = Assert.Single(scene.Controls<SemanticPartPreview>());
        var split = Assert.IsType<SplitButton>(preview.PreviewContent);
        Assert.True(split.IsPopupPinnedOpen);
        Assert.True(split.Flyout!.IsOpen);
        Assert.NotNull(Part(split, "semantic-primary"));
        Assert.NotNull(Part(split, "semantic-secondary"));
        var popup = preview.AdditionalRoots.SelectMany(root => root.GetVisualDescendants().Prepend(root))
            .OfType<StyledElement>().ToArray();
        Assert.All(new[] { "semantic-popup-root", "semantic-item-title", "semantic-item",
                "semantic-item-content", "semantic-item-icon" },
            marker => Assert.Contains(popup, node => node.Classes.Contains(marker)));
        host.SelectedTab = GalleryShowCaseTab.Examples;
        await scene.Until(() => !split.Flyout.IsOpen && preview.AdditionalRoots.Count == 0);
    }

    [AvaloniaTheory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task SidebarNavigationRetiresThePinnedSplitButtonPopup(bool semanticParts)
    {
        using var scene = new GalleryScenario("split-button");
        var page = scene.Window.ActivePage!;
        var dedicatedHost = page.FindControl<ContentControl>("DedicatedShowcaseHost")!;
        var split = await OpenPinnedPopup();
        var flyout = split.Flyout!;
        var popup = flyout.Popup!;
        var popupContent = Assert.IsAssignableFrom<Control>(popup.Child);
        var releasedBeforeContentCleared = false;
        dedicatedHost.PropertyChanged += (_, change) =>
        {
            if (change.Property == ContentControl.ContentProperty && change.NewValue is null)
            {
                releasedBeforeContentCleared = !flyout.IsOpen && !popup.IsOpen && !popupContent.IsAttachedToVisualTree();
            }
        };
        ClickRoute("Button group");
        await scene.Until(() => scene.Window.ActivePage?.ViewModel?.Page.Slug == "button-group" &&
            dedicatedHost.Content is null);
        Assert.False(flyout.IsOpen);
        Assert.False(popup.IsOpen);
        Assert.False(popupContent.IsAttachedToVisualTree());
        Assert.True(releasedBeforeContentCleared);

        ClickRoute("Split button");
        await scene.Until(() => scene.Window.ActivePage?.ViewModel?.Page.Slug == "split-button");
        Assert.NotSame(page, scene.Window.ActivePage);
        var reopened = await OpenPinnedPopup();
        Assert.NotSame(split, reopened);
        Assert.True(reopened.Flyout!.IsOpen);

        async Task<SplitButton> OpenPinnedPopup()
        {
            SplitButton owner;
            if (semanticParts)
            {
                var host = Assert.Single(scene.Controls<GalleryShowCaseHost>());
                host.SelectedTab = GalleryShowCaseTab.SemanticParts;
                await scene.Until(() => scene.Controls<SemanticPartPreview>().Any());
                owner = Assert.IsType<SplitButton>(Assert.Single(scene.Controls<SemanticPartPreview>()).PreviewContent);
            }
            else
            {
                owner = Assert.Single(scene.Controls<SplitButton>(), item => item.Name == "PlacementSplitButton");
                var pin = Assert.Single(scene.Controls<CheckBox>(), box => Equals(box.Content, "Pin popup open"));
                pin.BringIntoView();
                scene.Flush();
                scene.Click(pin);
                owner.BringIntoView();
                scene.Flush();
            }
            Assert.True(owner.IsPopupPinnedOpen);
            Assert.True(owner.ShouldUseOverlayPopup);
            await scene.Until(() => owner.Flyout is { IsOpen: true, Popup.IsOpen: true });
            return owner;
        }

        void ClickRoute(string title)
        {
            var navigation = scene.Window.NavigationView.SidebarNavMenu;
            var label = Assert.Single(navigation.GetVisualDescendants().OfType<Avalonia.Controls.TextBlock>(),
                block => block.Text == title && block.IsEffectivelyVisible);
            var hit = Assert.IsAssignableFrom<Visual>(scene.Window.InputHitTest(scene.Center(label)));
            Assert.Same(NavigationRow(label), NavigationRow(hit));

            static Visual NavigationRow(Visual visual) => visual.GetSelfAndVisualAncestors()
                .First(ancestor => ancestor.GetType().Name == "NavMenuItem");

            scene.Click(label);
        }
    }

    [AvaloniaFact]
    public async Task CommandExampleReportsHandledClickParameterAndCanExecute()
    {
        using var scene = new GalleryScenario("split-button");
        var split = Assert.Single(scene.Controls<SplitButton>(), button => button.Name == "CommandSplitButton");
        split.BringIntoView();
        scene.Flush();
        scene.Click(Part(split, "semantic-primary"));
        Assert.True(scene.Shows("Click: 1 · Command: 1 · Draft"));
        var handle = Assert.Single(scene.Controls<CheckBox>(), box => Equals(box.Content, "Handle Click before Command"));
        handle.IsChecked = true;
        scene.Click(Part(split, "semantic-primary"));
        Assert.True(scene.Shows("Click: 2 · Command: 1 · Draft"));
        split.CommandParameter = "Copy";
        scene.Press(PhysicalKey.F7);
        Assert.True(scene.Shows("Click: 2 · Command: 2 · Copy"));
        var allow = Assert.Single(scene.Controls<CheckBox>(), box => Equals(box.Content, "Command can execute"));
        allow.IsChecked = false;
        await scene.Until(() => !split.IsEffectivelyEnabled);
        Assert.False(Part(split, "semantic-primary").IsEffectivelyEnabled);
        Assert.False(Part(split, "semantic-secondary").IsEffectivelyEnabled);
    }

    [AvaloniaFact]
    public async Task FlyoutExampleRunsClickHoverFocusAndKeyboardOnTheSameSplit()
    {
        using var scene = new GalleryScenario("split-button");
        var split = Assert.Single(scene.Controls<SplitButton>(), button => button.Name == "PlacementSplitButton");
        split.BringIntoView();
        scene.Flush();
        var secondary = Part(split, "semantic-secondary");
        var trigger = Assert.Single(scene.Controls<Segmented>(), control => AutomationProperties.GetName(control) == "Trigger");
        Assert.Equal(FlyoutTriggerType.Click, split.TriggerType);
        var popup = split.Flyout!;

        scene.Click(secondary);
        await scene.Until(() => popup.IsOpen);
        scene.Press(PhysicalKey.Escape);
        await scene.Until(() => !popup.IsOpen && secondary.IsFocused);
        scene.Press(PhysicalKey.F4);
        await scene.Until(() => popup.IsOpen);
        scene.Press(PhysicalKey.Escape);
        await scene.Until(() => !popup.IsOpen);

        trigger.SelectedItem = FlyoutTriggerType.Hover;
        scene.Window.MouseMove(new Point(2, 2));
        scene.Window.MouseMove(scene.Center(secondary));
        await scene.Until(() => popup.IsOpen);
        scene.Window.MouseMove(new Point(2, 2));
        await scene.Until(() => !popup.IsOpen);

        trigger.SelectedItem = FlyoutTriggerType.Focus;
        scene.Flush();
        var focusTarget = Assert.IsAssignableFrom<Control>(trigger.ContainerFromIndex(trigger.SelectedIndex));
        Assert.True(focusTarget.Focus());
        secondary.Focus(NavigationMethod.Tab);
        await scene.Until(() => popup.IsOpen);
    }

    [AvaloniaFact]
    public async Task ReplacingFlyoutInHoverModeStaysOpenWithoutLightDismissFlickerLoop()
    {
        using var scene = new GalleryScenario("split-button");
        var split = Assert.Single(scene.Controls<SplitButton>(), button => button.Name == "PlacementSplitButton");
        var scrollViewer = split.FindAncestorOfType<Avalonia.Controls.ScrollViewer>();
        split.BringIntoView();
        scene.Flush();
        if (scrollViewer is not null)
        {
            scrollViewer.Offset = new Vector(scrollViewer.Offset.X, scrollViewer.Offset.Y + 360);
            scene.Flush();
        }

        var secondary = Part(split, "semantic-secondary");
        var trigger = Assert.Single(scene.Controls<Segmented>(), control => AutomationProperties.GetName(control) == "Trigger");
        var kind = Assert.Single(scene.Controls<Segmented>(), control => AutomationProperties.GetName(control) == "Flyout content");

        trigger.SelectedItem = FlyoutTriggerType.Hover;
        split.Placement = PlacementMode.Top;
        split.IsArrowVisible = true;
        split.IsPointAtCenter = true;
        scene.Flush();

        kind.SelectedItem = "Content";
        scene.Flush();
        Assert.False(split.Flyout!.IsLightDismissEnabled);

        kind.SelectedItem = "Menu";
        scene.Flush();
        Assert.False(split.Flyout!.IsLightDismissEnabled);

        // Also verify direct replacement of SplitButton.Flyout on an Arc-themed SplitButton.
        var replaced = new MenuFlyout { Items = { new MenuItem { Header = "Fresh item" } } };
        split.Flyout = replaced;
        scene.Flush();
        Assert.False(replaced.IsLightDismissEnabled);

        var opens = 0;
        var closes = 0;
        replaced.Opened += (_, _) => opens++;
        replaced.Closed += (_, _) => closes++;

        var center = scene.Center(secondary);
        scene.Window.MouseMove(new Point(2, 2));
        scene.Flush();
        scene.Window.MouseMove(center);
        await scene.Until(() => replaced.IsOpen);

        for (var step = 0; step < 12; step++)
        {
            await Task.Delay(50, TestContext.Current.CancellationToken);
            scene.Flush();
            using var frame = scene.Window.CaptureRenderedFrame();
            Assert.NotNull(frame);
        }

        Assert.True(replaced.IsOpen);
        Assert.True(secondary.IsPointerOver);
        Assert.Equal(1, opens);
        Assert.Equal(0, closes);

        scene.Window.MouseMove(new Point(2, 2));
        await scene.Until(() => !replaced.IsOpen);

        trigger.SelectedItem = FlyoutTriggerType.Focus;
        split.Flyout = new MenuFlyout { Items = { new MenuItem { Header = "Focus item" } } };
        scene.Flush();
        Assert.False(split.Flyout.IsLightDismissEnabled);
    }

    [AvaloniaFact]
    public void FlyoutExampleNumericInputsRenderWithAtomTheme()
    {
        using var scene = new GalleryScenario("split-button");
        var card = Assert.Single(scene.Controls<ShowCaseItem>(), item => item.SourceKey == "flyout");
        card.BringIntoView();
        scene.Flush();

        foreach (var title in new[] { "Hover enter, ms", "Hover leave, ms", "Gap to flyout" })
        {
            var input = Assert.Single(card.GetVisualDescendants().OfType<NumericUpDown>(),
                control => AutomationProperties.GetName(control) == title);
            Assert.True(input.Bounds.Width > 0 && input.Bounds.Height > 0,
                $"Expected visible NumericUpDown for '{title}', got {input.Bounds.Width}x{input.Bounds.Height}.");
        }
    }

    [AvaloniaFact]
    public async Task SourceButtonOpensTheGalleryCodeDrawer()
    {
        using var scene = new GalleryScenario("split-button");
        var card = Assert.Single(scene.Controls<ShowCaseItem>(), item => item.SourceKey == "basic");
        var source = Assert.Single(card.GetVisualDescendants().OfType<Control>(),
            button => button.Name == "PART_ShowSourceButton");
        scene.Click(source);
        await scene.Until(() => scene.Controls<Drawer>().Any(drawer => drawer.IsOpen && drawer.Title == "Basic usage"));
    }

    [AvaloniaFact]
    public async Task ScopedPartStylesChangeOnlyTheStyledOwnerAndItsPopup()
    {
        using var scene = new GalleryScenario("split-button");
        var styled = Assert.Single(scene.Controls<SplitButton>(), button => Equals(button.Content, "Styled menu"));
        var plain = Assert.Single(scene.Controls<SplitButton>(), button => Equals(button.Content, "Default menu"));
        styled.BringIntoView();
        scene.Flush();
        Assert.Equal(FontWeight.SemiBold, Part(styled, "semantic-primary").FontWeight);
        Assert.NotEqual(Part(plain, "semantic-primary").FontWeight, Part(styled, "semantic-primary").FontWeight);
        scene.Click(Part(styled, "semantic-secondary"));
        await scene.Until(() => styled.Flyout!.IsOpen && styled.Flyout.Popup?.Child is not null);
        var styledPopup = Assert.Single(styled.Flyout!.Popup!.Child!.GetVisualDescendants()
            .OfType<ArrowDecoratedBox>(), box => box.Classes.Contains("semantic-popup-root"));
        var styledBrush = Assert.IsAssignableFrom<ISolidColorBrush>(styledPopup.BorderBrush).Color;
        scene.Press(PhysicalKey.Escape);
        await scene.Until(() => !styled.Flyout.IsOpen);

        plain.BringIntoView();
        scene.Flush();
        scene.Click(Part(plain, "semantic-secondary"));
        await scene.Until(() => plain.Flyout!.IsOpen && plain.Flyout.Popup?.Child is not null);
        var plainPopup = Assert.Single(plain.Flyout!.Popup!.Child!.GetVisualDescendants()
            .OfType<ArrowDecoratedBox>(), box => box.Classes.Contains("semantic-popup-root"));
        Assert.NotEqual(styledBrush, Assert.IsAssignableFrom<ISolidColorBrush>(plainPopup.BorderBrush).Color);
    }

    [Theory]
    [InlineData("basic")]
    [InlineData("arc")]
    [InlineData("sizes")]
    [InlineData("states")]
    [InlineData("content")]
    [InlineData("commands")]
    [InlineData("flyout")]
    [InlineData("motion")]
    [InlineData("parts")]
    public void EachCardHasCopyableSource(string source)
    {
        var provider = new SplitButtonCodeSnippets();
        Assert.True(provider.TryGetSnippetGroup(
            new ShowCaseCodeSnippetKey(typeof(SplitButtonShowcase).FullName!, "Examples", 0, source), out var group));
        Assert.Contains(group.Snippets, snippet => snippet.TabTitle == "AXAML" && snippet.Text.Contains("SplitButton"));
        Assert.Contains(group.Snippets, snippet => snippet.TabTitle == "C#" && !string.IsNullOrWhiteSpace(snippet.Text));
    }

    private static Button Part(SplitButton split, string marker) =>
        Assert.Single(split.GetVisualDescendants().OfType<Button>(), button => button.Classes.Contains(marker));
}
