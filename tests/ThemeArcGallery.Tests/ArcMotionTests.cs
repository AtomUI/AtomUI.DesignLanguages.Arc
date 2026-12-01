using AtomUI.Animations;
using AtomUI.DesignLanguages.Arc;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Xunit;

namespace ThemeArcGallery.Tests;

public sealed class ArcMotionTests
{
    [Fact]
    public void TimingMatchesTheReferenceAndSeparatesVisualFromCssDuration()
    {
        TimeSpan[] durations =
        [
            ArcMotionPresets.Instant, ArcMotionPresets.Fast, ArcMotionPresets.Exit,
            ArcMotionPresets.Standard, ArcMotionPresets.Considered, ArcMotionPresets.CssSpringDuration,
            ArcMotionPresets.SnappyVisualDuration, ArcMotionPresets.SmoothVisualDuration, ArcMotionPresets.MorphVisualDuration
        ];
        Assert.Equal([120, 160, 180, 240, 480, 580, 260, 400, 420],
                     durations.Select(duration => (int)duration.TotalMilliseconds));
    }

    [Fact]
    public void CssSpringMatchesEveryNodeAndInterpolatesEachInterval()
    {
        double[] reference =
        [
            0, 0.0213, 0.0739, 0.1443, 0.2235, 0.305, 0.3849, 0.4606, 0.5305,
            0.594, 0.6508, 0.7011, 0.7452, 0.7836, 0.8168, 0.8454, 0.8699, 0.8907,
            0.9084, 0.9234, 0.9361, 0.9467, 0.9557, 0.9632, 0.9694, 0.9747, 0.979,
            0.9826, 0.9857, 0.9882, 0.9902, 0.992, 0.9934, 0.9946, 0.9955, 0.9963, 1
        ];
        var curve = ArcMotionPresets.CssSpring;
        for (var index = 0; index < reference.Length; index++)
        {
            Assert.Equal(reference[index], curve.Ease(index / 36d), precision: 12);
        }
        for (var index = 0; index < reference.Length - 1; index++)
        {
            Assert.Equal((reference[index] + reference[index + 1]) / 2,
                         curve.Ease((index + 0.5) / 36), precision: 12);
        }
    }

    [Fact]
    public void SplineEasingsMatchArcControlPoints()
    {
        var enter = ArcMotionPresets.CreateEnterEasing();
        var standard = ArcMotionPresets.CreateStandardEasing();
        var exit = ArcMotionPresets.CreateExitEasing();
        var inOut = ArcMotionPresets.CreateInOutEasing();
        Assert.Equal((0.16, 1d, 0.30, 1d), (enter.X1, enter.Y1, enter.X2, enter.Y2));
        Assert.Equal((0.22, 1d, 0.36, 1d), (standard.X1, standard.Y1, standard.X2, standard.Y2));
        Assert.Equal((0.70, 0d, 0.84, 0d), (exit.X1, exit.Y1, exit.X2, exit.Y2));
        Assert.Equal((0.65, 0d, 0.35, 1d), (inOut.X1, inOut.Y1, inOut.X2, inOut.Y2));
    }

    [AvaloniaFact]
    public void ScopePreferencesFollowInheritanceAndTheFrameworkOffSwitches()
    {
        var first = new Border();
        var second = new Border();
        var scope = new Border { Child = first };
        using var host = new ArcTestWindow(new StackPanel { Children = { scope, second } }, 1);

        ArcMotion.SetMode(scope, ArcMotionMode.Reduced);
        Assert.Equal(ArcMotionMode.Reduced, ArcMotion.ResolveMode(first, enableThemeMotion: true));
        Assert.Equal(ArcMotionMode.Standard, ArcMotion.ResolveMode(second, enableThemeMotion: true));
        Assert.Equal(ArcMotionMode.Off, ArcMotion.ResolveMode(first, enableThemeMotion: false));
        Motion.SetIsEnabled(first, false);
        Assert.Equal(ArcMotionMode.Off, ArcMotion.ResolveMode(first, enableThemeMotion: true));
        Motion.SetIsEnabled(first, true);
        ArcMotion.SetMode(first, ArcMotionMode.Off);
        Assert.Equal(ArcMotionMode.Off, ArcMotion.ResolveMode(first, enableThemeMotion: true));
        first.ClearValue(ArcMotion.ModeProperty);
        Assert.Equal(ArcMotionMode.Reduced, ArcMotion.ResolveMode(first, enableThemeMotion: true));
        Assert.Equal(ArcMotionMode.Standard, ArcMotion.ResolveMode(second, enableThemeMotion: true));
    }
}
