using AtomUI;
using AtomUI.Animations;
using AtomUI.Controls;
using AtomUI.Controls.Commons;
using AtomUI.Controls.Themes.Arc;
using AtomUI.DesignLanguages.Arc;
using AtomUI.Desktop.Controls;
using AtomUI.Theme;
using AtomUI.Theme.Configuration;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using AtomUI.Theme.Styling;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Animation.Easings;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Controls.Presenters;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Styling;
using Avalonia.VisualTree;
using Xunit;
using Segmented = AtomUI.Desktop.Controls.Segmented;
using SegmentedItem = AtomUI.Desktop.Controls.SegmentedItem;

namespace ThemeArcGallery.Tests;

public sealed class ArcSegmentedThemeTests
{
    [Theory]
    [InlineData(ThemeAppearance.Light)]
    [InlineData(ThemeAppearance.Dark)]
    public void TokenRuleMatchesArcSegmentedSpecForBothAppearances(ThemeAppearance appearance)
    {
        var language = new ArcLanguage();
        var variant = new DesignVariant(language.Axes.DefaultStyle, appearance, DesignDensity.Default, DesignIdiom.Desktop);
        var global = new DesignToken();
        var arc = new ArcToken();
        language.DefineSeeds(in variant, global, arc);
        language.DeriveLanguage(in variant, global, arc);
        var context = new TokenEvaluationContext<ArcToken>(variant, arc);
        language.DeriveGlobal(in context, global);
        var restingShadow = global.BoxShadows;

        var segmented = ArcDesktopTokenTestFixture.Evaluate<SegmentedToken>(in context, global);
        Assert.Equal(new Thickness(3), segmented.TrackPadding);
        Assert.Equal(arc.SurfaceMuted, segmented.TrackBg);
        Assert.Equal(global.ColorBorder, segmented.TrackBorderColor);
        Assert.Equal(new Thickness(1), segmented.TrackBorderThickness);
        Assert.Equal(global.ColorBgContainer, segmented.ItemSelectedBg);
        Assert.Equal(global.ColorBorder, segmented.ItemSelectedBorderColor);
        Assert.Equal(new Thickness(1), segmented.ItemSelectedBorderThickness);
        Assert.Equal(global.ColorTextTertiary, segmented.ItemColor);
        Assert.Equal(global.ColorText, segmented.ItemHoverColor);
        Assert.Equal(global.ColorText, segmented.ItemSelectedColor);
        Assert.Equal(Colors.Transparent, segmented.ItemHoverBg);
        Assert.Equal(Colors.Transparent, segmented.ItemActiveBg);
        Assert.Equal(new Thickness(12, 0), segmented.SegmentedItemPadding);
        Assert.Equal(new Thickness(10, 0), segmented.SegmentedItemPaddingSM);
        Assert.Equal(new Thickness(6, 0, 0, 0), segmented.SegmentedItemContentMargin);
        Assert.Equal((28d, 36d, 42d), (segmented.ItemMinHeightSM, segmented.ItemMinHeight, segmented.ItemMinHeightLG));
        Assert.Equal(new CornerRadius(22), global.BorderRadiusLG);
        Assert.Equal(new CornerRadius(18), global.BorderRadius);
        Assert.Equal(new CornerRadius(14), global.BorderRadiusSM);
        Assert.Equal(new CornerRadius(10), global.BorderRadiusXS);
        Assert.Equal(restingShadow, global.BoxShadowsTertiary);
        Assert.Equal(TimeSpan.FromMilliseconds(630), global.MotionDurationSlow);
        Assert.IsType<SpringEasing>(global.MotionEaseInOut);
    }

    [AvaloniaTheory]
    [InlineData(ThemeAppearance.Light)]
    [InlineData(ThemeAppearance.Dark)]
    public void RenderedSizesAndRoundShapeKeepConcentricThumbGeometryRestingShadowAndGap(ThemeAppearance appearance)
    {
        var small = CreateSegmented(CustomizableSizeType.Small, SegmentedShape.Default, 2);
        var middle = CreateSegmented(CustomizableSizeType.Middle, SegmentedShape.Default, 0);
        var large = CreateSegmented(CustomizableSizeType.Large, SegmentedShape.Default, 1);
        var roundSmall = CreateSegmented(CustomizableSizeType.Small, SegmentedShape.Round, 2);
        var roundMiddle = CreateSegmented(CustomizableSizeType.Middle, SegmentedShape.Round, 0);
        var vertical = new Segmented
        {
            ItemsSource = new[] { "Daily", "Weekly", "Monthly" },
            SelectedIndex = 1,
            Orientation = Orientation.Vertical,
            HorizontalAlignment = HorizontalAlignment.Left
        };
        var withIcon = new Segmented
        {
            SelectedIndex = 0,
            HorizontalAlignment = HorizontalAlignment.Left,
            Items =
            {
                new SegmentedItem { Content = "Preview", Icon = ArcIcons.Copy() },
                new SegmentedItem { Content = "Source" }
            }
        };

        var panel = new StackPanel
        {
            Spacing = 12,
            Margin = new Thickness(16),
            Children = { small, middle, large, roundSmall, roundMiddle, withIcon, vertical }
        };
        var scope = new ThemeConfigProvider
        {
            Config = new ThemeConfigBuilder()
                .WithLanguage(ArcLanguage.LanguageId)
                .WithAppearance(appearance)
                .WithToken(nameof(DesignToken.EnableMotion), "false")
                .Build(),
            Child = panel
        };
        var window = new AtomUI.Desktop.Controls.Window();
        using var host = new ArcTestWindow(scope, 2, window);
        window.Width = 540;
        window.Height = 560;
        host.FlushLayout();

        AssertSizeGeometry(small, expectedHeight: 36, expectedThumbHeight: 28, expectedOuterRadius: 14, expectedThumbRadius: 10);
        AssertSizeGeometry(middle, expectedHeight: 44, expectedThumbHeight: 36, expectedOuterRadius: 18, expectedThumbRadius: 14);
        AssertSizeGeometry(large, expectedHeight: 50, expectedThumbHeight: 42, expectedOuterRadius: 22, expectedThumbRadius: 18);
        AssertSizeGeometry(roundSmall, expectedHeight: 36, expectedThumbHeight: 28, expectedOuterRadius: 18, expectedThumbRadius: 14);
        AssertSizeGeometry(roundMiddle, expectedHeight: 44, expectedThumbHeight: 36, expectedOuterRadius: 22, expectedThumbRadius: 18);

        // Verify exact 4 DIP inset on outer edges (1 DIP border + 3 DIP padding) when last/first items are selected.
        AssertThumbInsetFromFrame(small, checkLeft: false, checkRight: true);
        AssertThumbInsetFromFrame(middle, checkLeft: true, checkRight: false);

        // Verify 2 DIP vertical gap matches ArcUI track spacing in vertical orientation too.
        var verticalItems = vertical.GetVisualDescendants().OfType<SegmentedItem>().ToArray();
        Assert.Equal(3, verticalItems.Length);
        Assert.Equal(2d, verticalItems[1].Bounds.Top - verticalItems[0].Bounds.Bottom, precision: 1);
        Assert.Equal(2d, verticalItems[2].Bounds.Top - verticalItems[1].Bounds.Bottom, precision: 1);

        // Verify resting shadow (not floating shadow) on thumb.
        var expectedShadow = BoxShadows.Parse(appearance == ThemeAppearance.Dark ? "0 1 2 0 #2E000000" : "0 1 2 0 #09000000");
        Assert.Equal(expectedShadow, small.EffectiveSelectedThumbBoxShadows);
        Assert.Equal(expectedShadow, middle.EffectiveSelectedThumbBoxShadows);

        // Verify hover and press on unselected item keep background transparent while switching foreground to ColorText.
        var middleItems = middle.GetVisualDescendants().OfType<SegmentedItem>().ToArray();
        var unselected = middleItems[1];
        var selectedColor = Assert.IsAssignableFrom<ISolidColorBrush>(middleItems[0].Foreground).Color;
        var mutedColor = Assert.IsAssignableFrom<ISolidColorBrush>(unselected.Foreground).Color;
        Assert.NotEqual(selectedColor, mutedColor);
        host.MoveTo(unselected);
        host.FlushLayout();
        Assert.True(unselected.IsPointerOver);
        Assert.Equal(Colors.Transparent, Assert.IsAssignableFrom<ISolidColorBrush>(unselected.Background).Color);
        Assert.Equal(selectedColor, Assert.IsAssignableFrom<ISolidColorBrush>(unselected.Foreground).Color);

        var center = host.Sample(unselected).Bounds.Center;
        host.Window.MouseDown(center, MouseButton.Left);
        host.FlushLayout();
        Assert.Equal(Colors.Transparent, Assert.IsAssignableFrom<ISolidColorBrush>(unselected.Background).Color);
        Assert.Equal(selectedColor, Assert.IsAssignableFrom<ISolidColorBrush>(unselected.Foreground).Color);
        host.Window.MouseUp(center, MouseButton.Left);
        host.FlushLayout();

        // Capture visual acceptance image when requested.
        var evidenceDir = Environment.GetEnvironmentVariable("ARC_SEGMENTED_EVIDENCE");
        if (!string.IsNullOrWhiteSpace(evidenceDir))
        {
            middle.SelectedIndex = 0;
            host.Window.MouseMove(new Point(2, 2));
            host.FlushLayout();
            Assert.Equal(mutedColor, Assert.IsAssignableFrom<ISolidColorBrush>(middleItems[1].Foreground).Color);
            Assert.Equal(mutedColor, Assert.IsAssignableFrom<ISolidColorBrush>(middleItems[2].Foreground).Color);
            Directory.CreateDirectory(evidenceDir);
            using var frame = host.Window.CaptureRenderedFrame();
            Assert.NotNull(frame);
            var suffix = appearance == ThemeAppearance.Dark ? "dark" : "light";
            using var stream = File.Create(Path.Combine(evidenceDir, $"segmented-matrix-{suffix}.png"));
            frame.Save(stream, PngBitmapEncoderOptions.Default);
        }

        static Segmented CreateSegmented(CustomizableSizeType size, SegmentedShape shape, int selectedIndex) => new()
        {
            ItemsSource = new[] { "Theme default", "Fade", "None" },
            SelectedIndex = selectedIndex,
            SizeType = size,
            Shape = shape,
            HorizontalAlignment = HorizontalAlignment.Left
        };

        static void AssertSizeGeometry(Segmented control, double expectedHeight, double expectedThumbHeight,
            double expectedOuterRadius, double expectedThumbRadius)
        {
            var items = control.GetVisualDescendants().OfType<SegmentedItem>().ToArray();
            var thumb = Assert.Single(control.GetVisualDescendants().OfType<SegmentedThumb>());
            Assert.Equal(3, items.Length);
            Assert.Equal(expectedHeight, control.Bounds.Height, precision: 1);
            Assert.Equal(expectedThumbHeight, thumb.ThumbBounds.Height, precision: 1);
            Assert.Equal(new CornerRadius(expectedOuterRadius), control.EffectiveCornerRadius);
            Assert.Equal(new CornerRadius(expectedThumbRadius), control.EffectiveSelectedThumbCornerRadius);
            Assert.Equal(new CornerRadius(expectedThumbRadius), thumb.CornerRadius);
            Assert.Equal(FontWeight.Medium, control.FontWeight);
            Assert.All(items, item =>
            {
                Assert.Equal(FontWeight.Medium, item.FontWeight);
                Assert.Equal(expectedThumbHeight, item.Bounds.Height, precision: 1);
            });
            Assert.Equal(2d, items[1].Bounds.Left - items[0].Bounds.Right, precision: 1);
            Assert.Equal(2d, items[2].Bounds.Left - items[1].Bounds.Right, precision: 1);
        }

        static void AssertThumbInsetFromFrame(Segmented control, bool checkLeft, bool checkRight)
        {
            var frame = Assert.Single(control.GetVisualChildren().OfType<Border>(), border => border.Name == "Frame");
            var thumb = Assert.Single(control.GetVisualDescendants().OfType<SegmentedThumb>());
            var topLeft = thumb.TranslatePoint(thumb.ThumbBounds.TopLeft, frame)!.Value;
            var bottomRight = thumb.TranslatePoint(thumb.ThumbBounds.BottomRight, frame)!.Value;
            Assert.Equal(4d, topLeft.Y, precision: 1);
            Assert.Equal(4d, frame.Bounds.Height - bottomRight.Y, precision: 1);
            if (checkLeft)
            {
                Assert.Equal(4d, topLeft.X, precision: 1);
            }
            if (checkRight)
            {
                Assert.Equal(4d, frame.Bounds.Width - bottomRight.X, precision: 1);
            }
        }
    }

    [Fact]
    public async Task SemanticPartStylesMotionModeAndLanguageSwitchPreserveContracts()
    {
        await using var session = HeadlessUnitTestSession.StartNew(typeof(FrameworkLanguageTestApp));
        await session.Dispatch(VerifySemanticStylesAndLanguageSwitch, TestContext.Current.CancellationToken);
    }

    private static void VerifySemanticStylesAndLanguageSwitch()
    {
        var segmented = new Segmented
        {
            SelectedIndex = 0,
            HorizontalAlignment = HorizontalAlignment.Left,
            Items =
            {
                new SegmentedItem { Content = "Standard", Icon = ArcIcons.Copy() },
                new SegmentedItem { Content = "Reduced" },
                new SegmentedItem { Content = "Off" }
            }
        };
        segmented.Styles.Add(new Style(selector => selector.OfType<Segmented>())
        {
            Children =
            {
                new SegmentedItemStyle { Setters = { new Setter(Visual.OpacityProperty, 0.9d) } },
                new SegmentedLabelStyle { Setters = { new Setter(TextElement.FontWeightProperty, FontWeight.Bold) } },
                new SegmentedIconStyle { Setters = { new Setter(Visual.OpacityProperty, 0.75d) } }
            }
        });

        var scope = new ThemeConfigProvider
        {
            Config = new ThemeConfigBuilder()
                .WithLanguage(ArcLanguage.LanguageId)
                .WithAppearance(ThemeAppearance.Light)
                .Build(),
            Child = segmented
        };
        using var host = new ArcTestWindow(scope, 1, new AtomUI.Desktop.Controls.Window());

        var items = segmented.GetVisualDescendants().OfType<SegmentedItem>().ToArray();
        var label = Assert.Single(items[0].GetVisualDescendants().OfType<ContentPresenter>(),
            part => part.Classes.Contains("semantic-label"));
        var icon = Assert.Single(items[0].GetVisualDescendants().OfType<IconPresenter>(),
            part => part.Classes.Contains("semantic-icon"));

        Assert.Equal(FontWeight.Medium, segmented.FontWeight);
        Assert.Equal(0.9d, items[0].Opacity);
        Assert.Equal(FontWeight.Bold, TextElement.GetFontWeight(label));
        Assert.Equal(0.75d, icon.Opacity);
        Assert.NotNull(segmented.Transitions);
        Assert.Equal(new Thickness(2, 0, 0, 0), items[1].Margin);

        // Verify thumb transitions match ArcUI motionTokens.spring.morph (visualDuration 0.42s, bounce 0) exactly.
        var thumbTransitions = segmented.Transitions.OfType<TransitionBase>().ToArray();
        Assert.Equal(2, thumbTransitions.Length);
        Assert.All(thumbTransitions, transition =>
        {
            Assert.Equal(TimeSpan.FromMilliseconds(630), transition.Duration);
            var spring = Assert.IsType<SpringEasing>(transition.Easing);
            var omega = 2 * Math.PI / (0.42 * 1.2);
            foreach (var ms in new[] { 0d, 50d, 100d, 200d, 300d, 420d, 580d, 630d })
            {
                var t = ms / 1000d;
                var expected = 1 - (1 + omega * t) * Math.Exp(-omega * t);
                Assert.Equal(expected, spring.Ease(ms / 630d), precision: 6);
            }
        });

        // Verify item & icon color transitions match ArcUI --duration-fast (160ms) + --ease-standard (0.22, 1, 0.36, 1).
        var itemTransitions = Assert.IsAssignableFrom<Transitions>(items[0].Transitions).OfType<SolidColorBrushTransition>().ToArray();
        Assert.Contains(itemTransitions, t => t.Property == Avalonia.Controls.Primitives.TemplatedControl.ForegroundProperty);
        Assert.All(itemTransitions, t =>
        {
            Assert.Equal(TimeSpan.FromMilliseconds(160), t.Duration);
            var spline = Assert.IsType<SplineEasing>(t.Easing);
            Assert.Equal((0.22, 1d, 0.36, 1d), (spline.X1, spline.Y1, spline.X2, spline.Y2));
        });
        var iconTransition = Assert.Single(Assert.IsAssignableFrom<Transitions>(icon.Transitions).OfType<SolidColorBrushTransition>());
        Assert.Equal(IconPresenter.IconBrushProperty, iconTransition.Property);
        Assert.Equal(TimeSpan.FromMilliseconds(160), iconTransition.Duration);
        var iconSpline = Assert.IsType<SplineEasing>(iconTransition.Easing);
        Assert.Equal((0.22, 1d, 0.36, 1d), (iconSpline.X1, iconSpline.Y1, iconSpline.X2, iconSpline.Y2));

        // ArcMotion.Mode Reduced/Off and Motion.IsEnabled=False suppress thumb, item, and icon transitions cleanly.
        ArcMotion.SetMode(scope, ArcMotionMode.Reduced);
        host.FlushLayout();
        Assert.Null(segmented.Transitions);
        Assert.Null(items[0].Transitions);
        Assert.Null(icon.Transitions);

        ArcMotion.SetMode(scope, ArcMotionMode.Standard);
        host.FlushLayout();
        Assert.NotNull(segmented.Transitions);
        Assert.NotNull(items[0].Transitions);
        Assert.NotNull(icon.Transitions);

        Motion.SetIsEnabled(segmented, false);
        host.FlushLayout();
        Assert.Null(segmented.Transitions);
        Assert.Null(items[0].Transitions);
        Assert.Null(icon.Transitions);

        Motion.SetIsEnabled(segmented, true);
        host.FlushLayout();
        Assert.NotNull(segmented.Transitions);
        Assert.NotNull(items[0].Transitions);
        Assert.NotNull(icon.Transitions);

        // Switching to AntDesign detaches Arc presentation style cleanly; switching back restores it.
        scope.Config = new ThemeConfigBuilder()
            .WithLanguage("AntDesign")
            .WithAppearance(ThemeAppearance.Light)
            .Build();
        host.FlushLayout();
        Assert.Equal(FontWeight.Normal, segmented.FontWeight);
        Assert.Equal(default(Thickness), items[1].Margin);
        Assert.IsType<LinearEasing>(Assert.IsAssignableFrom<Transitions>(items[0].Transitions).OfType<SolidColorBrushTransition>().First().Easing);

        scope.Config = new ThemeConfigBuilder()
            .WithLanguage(ArcLanguage.LanguageId)
            .WithAppearance(ThemeAppearance.Light)
            .Build();
        host.FlushLayout();
        Assert.Equal(FontWeight.Medium, segmented.FontWeight);
        Assert.Equal(new Thickness(2, 0, 0, 0), items[1].Margin);
        Assert.IsType<SplineEasing>(Assert.IsAssignableFrom<Transitions>(items[0].Transitions).OfType<SolidColorBrushTransition>().First().Easing);
    }

    [AvaloniaFact]
    public async Task SplitButtonMotionCardSegmentedControlsHaveAlignedConcentricSmallGeometry()
    {
        using var scene = new GalleryScenario("split-button");
        scene.Window.SetRenderScaling(2);
        scene.Flush();

        var motionPreference = Assert.Single(scene.Controls<Segmented>(),
            control => AutomationProperties.GetName(control) == "Motion preference");
        var openMotion = Assert.Single(scene.Controls<Segmented>(),
            control => AutomationProperties.GetName(control) == "Open motion");
        var closeMotion = Assert.Single(scene.Controls<Segmented>(),
            control => AutomationProperties.GetName(control) == "Close motion");

        var previewMotion = Assert.Single(scene.Controls<AtomUI.Desktop.Controls.SplitButton>(),
            control => Equals(control.Content, "Preview motion"));
        previewMotion.BringIntoView();
        openMotion.SelectedIndex = 1;
        closeMotion.SelectedIndex = 2;
        scene.Window.MouseMove(new Point(2, 2));
        scene.Flush();
        await scene.Until(() => ThumbAligned(openMotion, 1) && ThumbAligned(closeMotion, 2));

        var expectedShadow = BoxShadows.Parse("0 1 2 0 #09000000");
        foreach (var control in new[] { motionPreference, openMotion, closeMotion })
        {
            Assert.Equal(CustomizableSizeType.Small, control.SizeType);
            Assert.Equal(36d, control.Bounds.Height, precision: 1);
            Assert.Equal(new CornerRadius(14), control.EffectiveCornerRadius);
            Assert.Equal(new CornerRadius(10), control.EffectiveSelectedThumbCornerRadius);
            Assert.Equal(expectedShadow, control.EffectiveSelectedThumbBoxShadows);
            Assert.Equal(FontWeight.Medium, control.FontWeight);
            var thumb = Assert.Single(control.GetVisualDescendants().OfType<SegmentedThumb>());
            Assert.Equal(new CornerRadius(10), thumb.CornerRadius);
            Assert.Equal(28d, thumb.ThumbBounds.Height, precision: 1);
        }

        var evidenceDir = Environment.GetEnvironmentVariable("ARC_SEGMENTED_EVIDENCE");
        if (!string.IsNullOrWhiteSpace(evidenceDir))
        {
            Directory.CreateDirectory(evidenceDir);
            using var frame = scene.Window.CaptureRenderedFrame();
            Assert.NotNull(frame);
            using var stream = File.Create(Path.Combine(evidenceDir, "split-button-motion.png"));
            frame.Save(stream, PngBitmapEncoderOptions.Default);
        }

        bool ThumbAligned(Segmented control, int index)
        {
            var selected = control.GetVisualDescendants().OfType<SegmentedItem>().ElementAt(index);
            var thumb = Assert.Single(control.GetVisualDescendants().OfType<SegmentedThumb>());
            return Math.Abs(scene.Center(selected).X - thumb.TranslatePoint(thumb.ThumbBounds.Center, scene.Window)!.Value.X) <= 0.5;
        }
    }
}
