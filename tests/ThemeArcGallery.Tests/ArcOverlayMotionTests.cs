using System.Diagnostics;
using AtomUI.Animations;
using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Media;
using Avalonia.Rendering.Composition;
using Avalonia.VisualTree;
using Xunit;
using Button = AtomUI.Desktop.Controls.Button;
using Flyout = AtomUI.Desktop.Controls.Flyout;

namespace ThemeArcGallery.Tests;

public sealed class ArcOverlayMotionTests
{
    [Fact]
    public void OverlayPreferencesKeepFadesInReducedModeAndDisableSlotsWhenOff()
    {
        var reduced = ArcMotion.CreateOverlayOverrides(ArcMotionMode.Reduced);
        Assert.Equal(TimeSpan.FromMilliseconds(120), Assert.IsType<FadeInMotion>(reduced[MotionSlot.DialogOpen]).Duration);
        Assert.IsType<FadeOutMotion>(reduced[MotionSlot.PopoverClose]);
        var off = ArcMotion.CreateOverlayOverrides(ArcMotionMode.Off);
        Assert.True(off.ContainsKey(MotionSlot.DialogOpen));
        Assert.Null(off[MotionSlot.DialogOpen]);
        Assert.Null(off[MotionSlot.PopoverClose]);
        Assert.Empty(ArcMotion.CreateOverlayOverrides(ArcMotionMode.Standard));
    }

    [AvaloniaFact]
    public async Task DialogSurfaceAndMaskUseDifferentTimelinesAndReachTheirEndStates()
    {
        var cancellation = TestContext.Current.CancellationToken;
        var mask = new Border { Background = Brushes.Black };
        var surface = new Border { Background = Brushes.White, Width = 180, Height = 100 };
        using var host = new ArcTestWindow(new Grid { Children = { mask, surface } }, 1,
            new AtomUI.Desktop.Controls.Window());

        var maskOpen = GetMotion(MotionSlot.OverlayMaskOpen).PlayAsync(mask, cancellation);
        var panelOpen = GetMotion(MotionSlot.DialogOpen).PlayAsync(surface, cancellation);
        await RenderUntil(host, () => maskOpen.IsCompleted, cancellation);
        Assert.False(panelOpen.IsCompleted);
        await RenderUntil(host, () => panelOpen.IsCompleted, cancellation);
        Assert.True((await maskOpen).IsCompleted);
        Assert.True((await panelOpen).IsCompleted);
        Assert.Equal(1d, mask.Opacity);
        Assert.Equal(1d, surface.Opacity);
        Assert.Equal(1d, ElementComposition.GetElementVisual(surface)!.Scale.X);

        var maskClose = GetMotion(MotionSlot.OverlayMaskClose).PlayAsync(mask, cancellation);
        var panelClose = GetMotion(MotionSlot.DialogClose).PlayAsync(surface, cancellation);
        await RenderUntil(host, () => maskClose.IsCompleted && panelClose.IsCompleted, cancellation);
        Assert.True((await maskClose).IsCompleted);
        Assert.True((await panelClose).IsCompleted);
        Assert.Equal(0d, mask.Opacity);
        Assert.Equal(0d, surface.Opacity);
    }

    [AvaloniaFact]
    public async Task ReopeningAFlippedFlyoutKeepsOneOverlayAndReturnsFocus()
    {
        var cancellation = TestContext.Current.CancellationToken;
        var body = new Border
        {
            Width = 160, Height = 84, Background = Brushes.White,
            Child = new Button { Content = "Action" }
        };
        var flyout = new Flyout { Content = body, RequestedPlacement = PlacementMode.Bottom, ShouldUseOverlayPopup = true };
        var anchor = new Button { Content = "Open", Width = 96, Flyout = flyout };
        InteractionEffect.SetEffect(anchor, InteractionEffect.None);
        var root = new Canvas { Children = { anchor } };
        Canvas.SetLeft(anchor, 40);
        Canvas.SetTop(anchor, 146);
        using var host = new ArcTestWindow(root, 1, new AtomUI.Desktop.Controls.Window());
        Assert.True(anchor.Focus());

        flyout.ShowAt(anchor);
        await RenderUntil(host, () => body.IsAttachedToVisualTree(), cancellation);
        flyout.Hide();
        flyout.ShowAt(anchor);
        await RenderUntil(host, () => flyout.IsOpen && body.IsAttachedToVisualTree(), cancellation);
        var visible = Assert.Single(host.Window.GetVisualDescendants(), visual => ReferenceEquals(visual, body));
        Assert.Same(host.Window, TopLevel.GetTopLevel(body));
        var popupBottom = visible.TranslatePoint(new Point(0, body.Bounds.Height), host.Window);
        Assert.NotNull(popupBottom);
        Assert.True(popupBottom.Value.Y <= host.Sample(anchor).Bounds.Top + 1,
            $"Popup bottom {popupBottom.Value.Y:F1}, anchor top {host.Sample(anchor).Bounds.Top:F1}.");

        flyout.Hide();
        await RenderUntil(host, () => !flyout.IsOpen && !body.IsAttachedToVisualTree(), cancellation);
        Assert.True(anchor.IsFocused);
    }

    [Fact]
    public void FlippedPlacementRecomputesTheScaleOriginAndRespectsRetainedOrigin()
    {
        var placement = new PlacementMotionContext(PlacementMode.Bottom, false, false, FlowDirection.LeftToRight,
            new Rect(0, 0, 160, 84), new Rect(40, 146, 96, 44), true, 26);
        var definition = Assert.IsAssignableFrom<IPlacementAwareMotion>(GetMotion(MotionSlot.PopoverOpen));
        Assert.True(definition.RequiresPositionedAnchorForEntry);
        Assert.Equal(new RelativePoint(0.5, 0, RelativeUnit.Relative), definition.Resolve(placement, null).Origin);
        var flipped = placement with { VerticalFlipped = true };
        var expected = new RelativePoint(0.5, 1, RelativeUnit.Relative);
        Assert.Equal(expected, definition.Resolve(flipped, null).Origin);
        var close = Assert.IsAssignableFrom<IPlacementAwareMotion>(GetMotion(MotionSlot.PopoverClose));
        Assert.Equal(expected, close.Resolve(placement, expected).Origin);
    }

    private static AbstractMotion GetMotion(MotionSlot slot)
    {
        var arc = new ArcLanguage();
        var variant = new DesignVariant(arc.Axes.DefaultStyle, ThemeAppearance.Light, DesignDensity.Default, DesignIdiom.Desktop);
        Assert.True(arc.MotionScheme.TryGetMotion(slot, variant, out var motion));
        return Assert.IsAssignableFrom<AbstractMotion>(motion);
    }

    private static async Task RenderUntil(ArcTestWindow host, Func<bool> condition, CancellationToken cancellation)
    {
        var time = Stopwatch.StartNew();
        do
        {
            await Task.Delay(TimeSpan.FromMilliseconds(16), cancellation);
            host.FlushLayout();
            using var rendered = host.Window.CaptureRenderedFrame();
            Assert.NotNull(rendered);
            if (condition())
            {
                return;
            }
        } while (time.Elapsed < TimeSpan.FromSeconds(2));

        Assert.Fail("The requested popup or animation state did not settle.");
    }
}
