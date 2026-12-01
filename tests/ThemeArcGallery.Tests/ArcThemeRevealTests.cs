using System.Diagnostics;
using AtomUI;
using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Input.Raw;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Xunit;
using Button = AtomUI.Desktop.Controls.Button;
using ComboBox = AtomUI.Desktop.Controls.ComboBox;
using ListBox = AtomUI.Desktop.Controls.ListBox;

namespace ThemeArcGallery.Tests;

public sealed class ArcThemeRevealTests
{
    [AvaloniaTheory]
    [InlineData("theme-switch", false)]
    [InlineData("theme-switch-eclipse", false)]
    [InlineData("theme-switch-eclipse", true)]
    [InlineData("theme-switch-split", false)]
    [InlineData("theme-switch-rise", false)]
    public async Task GalleryCommitsExactlyOnceAndUncoversTheExpectedRegion(string slug, bool fromDark)
    {
        var manager = Application.Current!.GetThemeManager()!;
        var original = manager.CurrentSelection!;
        var before = fromDark ? ThemeAppearance.Dark : ThemeAppearance.Light;
        var after = fromDark ? ThemeAppearance.Light : ThemeAppearance.Dark;
        await manager.ApplyAsync(ThemeSelection.Of<ArcLanguage>().WithAppearance(before));
        var commits = 0;
        manager.ThemeChanged += OnThemeChanged;
        var gallery = new GalleryWindow();
        gallery.Show();
        try
        {
            Select(gallery, slug);
            var trigger = SwitchButton(gallery);
            var snapshot = gallery.FindControl<Image>("AppearanceSnapshot")!;
            var surface = gallery.FindControl<Grid>("GallerySurface")!;
            var point = trigger.TranslatePoint(new Point(trigger.Bounds.Width / 2, trigger.Bounds.Height / 2), surface)!.Value;
            Assert.Null(snapshot.Source);
            Press(gallery, trigger);
            await WaitUntil(gallery, () => manager.CurrentTheme?.Variant.Appearance == after);
            Assert.Equal(1, commits);
            Assert.True(snapshot.IsVisible);
            Assert.False(snapshot.IsHitTestVisible);
            Assert.NotNull(snapshot.Source);
            var size = surface.Bounds.Size;
            await WaitUntil(gallery, () => snapshot.Clip is { } clip && ShowsExpectedRegion(clip, size, point, slug, fromDark));
            await WaitUntil(gallery, () => snapshot.Source is null);
            Assert.False(snapshot.IsVisible);
            Assert.Null(snapshot.Clip);
            Assert.Equal(1, commits);
            Assert.True(trigger.IsFocused);
            Assert.Equal(fromDark ? "Switch to dark mode" : "Switch to light mode", AutomationProperties.GetName(trigger));
            Assert.Equal(after, manager.CurrentTheme?.Variant.Appearance);
        }
        finally
        {
            gallery.Close();
            manager.ThemeChanged -= OnThemeChanged;
            await manager.ApplyAsync(original);
        }

        void OnThemeChanged(object? sender, ThemeChangedEventArgs args) => commits++;
    }

    [AvaloniaFact]
    public async Task LatestSwitchSupersedesItsSnapshotAndReducedModesUseTheCommittedThemeDirectly()
    {
        var manager = Application.Current!.GetThemeManager()!;
        var original = manager.CurrentSelection!;
        await manager.ApplyAsync(ThemeSelection.Of<ArcLanguage>().WithAppearance(ThemeAppearance.Light));
        var commits = 0;
        manager.ThemeChanged += OnThemeChanged;
        var gallery = new GalleryWindow();
        gallery.Show();
        try
        {
            Select(gallery, "theme-switch-rise");
            var snapshot = gallery.FindControl<Image>("AppearanceSnapshot")!;
            var trigger = SwitchButton(gallery);
            Press(gallery, trigger);
            await WaitUntil(gallery, () => snapshot.Clip is not null);
            var first = snapshot.Source;
            Press(gallery, trigger);
            await WaitUntil(gallery, () => commits == 2 && snapshot.Clip is not null);
            Assert.NotNull(snapshot.Source);
            Assert.NotSame(first, snapshot.Source);
            Select(gallery, "start");
            Assert.Null(snapshot.Source);
            Assert.Null(snapshot.Clip);
            Assert.Equal(ThemeAppearance.Light, manager.CurrentTheme?.Variant.Appearance);

            Select(gallery, "theme-switch-rise");
            trigger = SwitchButton(gallery);
            gallery.SetMotionMode(ArcMotionMode.Reduced);
            Press(gallery, trigger);
            Assert.Null(snapshot.Source);
            await WaitUntil(gallery, () => commits == 3);
            Assert.Null(snapshot.Clip);
            Assert.Equal(ThemeAppearance.Dark, manager.CurrentTheme?.Variant.Appearance);
            gallery.SetMotionMode(ArcMotionMode.Off);
            Press(gallery, trigger);
            Assert.Null(snapshot.Source);
            await WaitUntil(gallery, () => commits == 4);
            Assert.Null(snapshot.Clip);
            Assert.Equal(ThemeAppearance.Light, manager.CurrentTheme?.Variant.Appearance);
        }
        finally
        {
            gallery.Close();
            manager.ThemeChanged -= OnThemeChanged;
            await manager.ApplyAsync(original);
        }

        void OnThemeChanged(object? sender, ThemeChangedEventArgs args) => commits++;
    }

    private static bool ShowsExpectedRegion(Geometry old, Size size, Point trigger, string slug, bool fromDark)
    {
        var center = new Point(size.Width / 2, size.Height / 2);
        switch (slug)
        {
            case "theme-switch":
                return !old.FillContains(trigger) && old.FillContains(new Point(size.Width - 6, size.Height - 6));
            case "theme-switch-split":
                return !old.FillContains(new Point(center.X, 8)) &&
                       !old.FillContains(new Point(center.X, size.Height - 8)) &&
                       old.FillContains(new Point(8, center.Y)) && old.FillContains(new Point(size.Width - 8, center.Y));
            case "theme-switch-rise":
                return !old.FillContains(new Point(center.X, size.Height - 8)) &&
                       old.FillContains(new Point(center.X, 8));
            default:
                var radius = new Vector(center.X, center.Y).Length;
                var left = old.FillContains(new Point(center.X - radius * .2, center.Y + radius * .1));
                var right = old.FillContains(new Point(center.X + radius * .2, center.Y + radius * .1));
                return fromDark ? left && !right : right && !left;
        }
    }

    private static Button SwitchButton(GalleryWindow window) =>
        Assert.Single(window.GetVisualDescendants().OfType<Button>(), button => Equals(button.Content, "Switch theme"));

    private static void Select(GalleryWindow window, string slug)
    {
        window.NavigateToPage(slug);
        Flush(window);
    }

    private static void Press(GalleryWindow window, Button trigger)
    {
        Assert.True(trigger.Focus());
        window.KeyPressQwerty(PhysicalKey.Enter, RawInputModifiers.None);
        window.KeyReleaseQwerty(PhysicalKey.Enter, RawInputModifiers.None);
        Flush(window);
    }

    private static void Flush(GalleryWindow window)
    {
        Dispatcher.UIThread.RunJobs();
        window.UpdateLayout();
        Dispatcher.UIThread.RunJobs();
    }

    private static async Task WaitUntil(GalleryWindow window, Func<bool> condition)
    {
        var timeout = Stopwatch.StartNew();
        while (!condition() && timeout.Elapsed < TimeSpan.FromSeconds(2))
        {
            await Task.Delay(16, TestContext.Current.CancellationToken);
            Flush(window);
            using var image = window.CaptureRenderedFrame();
            Assert.NotNull(image);
        }
        Assert.True(condition());
    }
}
