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
using Avalonia.Headless;
using Avalonia.VisualTree;
using ThemeArcGallery.ShowCases.SplitButtons;
using Xunit;
using Button = AtomUI.Desktop.Controls.Button;
using CheckBox = AtomUI.Desktop.Controls.CheckBox;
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
