using Avalonia.Animation.Easings;

namespace AtomUI.DesignLanguages.Arc;

/// <summary>Shared Arc timings and easing curves from the pinned Arc Foundation.</summary>
public static class ArcMotionPresets
{
    /// <summary>Fast feedback such as the initial press.</summary>
    public static TimeSpan Instant { get; } = TimeSpan.FromMilliseconds(120);

    /// <summary>Short state transitions.</summary>
    public static TimeSpan Fast { get; } = TimeSpan.FromMilliseconds(160);

    /// <summary>Default exit duration.</summary>
    public static TimeSpan Exit { get; } = TimeSpan.FromMilliseconds(180);

    /// <summary>Default duration for entering or changing state.</summary>
    public static TimeSpan Standard { get; } = TimeSpan.FromMilliseconds(240);

    /// <summary>Long duration for larger transitions.</summary>
    public static TimeSpan Considered { get; } = TimeSpan.FromMilliseconds(480);

    /// <summary>Full duration of the piecewise CSS spring.</summary>
    public static TimeSpan CssSpringDuration { get; } = TimeSpan.FromMilliseconds(580);

    /// <summary>Perceived settling time for presses and small indicators.</summary>
    public static TimeSpan SnappyVisualDuration { get; } = TimeSpan.FromMilliseconds(260);

    /// <summary>Time the SplitButton copy example keeps its success receipt.</summary>
    public static TimeSpan SplitButtonReceipt { get; } = TimeSpan.FromMilliseconds(2400);

    /// <summary>Delay between successive glyphs in a SplitButton label.</summary>
    public static TimeSpan SplitButtonGlyphStagger { get; } = TimeSpan.FromMilliseconds(16);

    /// <summary>Delay between successive entries in an animated SplitButton menu.</summary>
    public static TimeSpan SplitButtonMenuStagger { get; } = TimeSpan.FromMilliseconds(35);

    /// <summary>Maximum delay of a glyph in the SplitButton receipt.</summary>
    public static TimeSpan SplitButtonGlyphMaxDelay { get; } = TimeSpan.FromMilliseconds(100);

    public const double SplitButtonGlyphEnterOffset = 5;
    public const double SplitButtonGlyphExitOffset = -4;
    public const double SplitButtonIconHiddenScale = 0.6;
    public const double SplitButtonIconBlurRadius = 2;
    public const double SplitButtonMenuItemOffset = -2;

    /// <summary>Fade-out time of the previous ActionButton label on desktop and mobile.</summary>
    public static TimeSpan ActionButtonLabelExit { get; } = TimeSpan.FromMilliseconds(100);

    /// <summary>Lead-in before the ActionButton success check starts drawing.</summary>
    public static TimeSpan ActionButtonCheckDelay { get; } = TimeSpan.FromMilliseconds(50);

    /// <summary>Period of the ActionButton pending indicator.</summary>
    public static TimeSpan ActionButtonSpinnerPeriod { get; } = TimeSpan.FromMilliseconds(700);

    /// <summary>Width spring playback including the tail after its 240 ms visual duration.</summary>
    public static TimeSpan ActionButtonWidthSettle { get; } = TimeSpan.FromMilliseconds(360);

    /// <summary>Glyph and press spring playback including the tail after its 260 ms visual duration.</summary>
    public static TimeSpan ActionButtonGlyphSettle { get; } = TimeSpan.FromMilliseconds(390);

    /// <summary>Creates the critically damped Arc spring across the normalized playback interval.</summary>
    public static SpringEasing CreateActionButtonSettleEasing()
    {
        // Motion maps visual duration to 2π / (1.2 × duration); playback reserves 1.5 visual durations.
        var frequency = 2 * Math.PI * (1.5 / 1.2);
        return new SpringEasing(1, frequency * frequency, 2 * frequency, 0);
    }

    /// <summary>Perceived settling time for panels and layout shifts.</summary>
    public static TimeSpan SmoothVisualDuration { get; } = TimeSpan.FromMilliseconds(400);

    /// <summary>Perceived settling time for shared rectangles and content width.</summary>
    public static TimeSpan MorphVisualDuration { get; } = TimeSpan.FromMilliseconds(420);

    /// <summary>Creates the Arc enter spline.</summary>
    public static SplineEasing CreateEnterEasing() => new(0.16, 1, 0.30, 1);

    /// <summary>Creates the Arc standard spline.</summary>
    public static SplineEasing CreateStandardEasing() => new(0.22, 1, 0.36, 1);

    /// <summary>Creates the Arc exit spline.</summary>
    public static SplineEasing CreateExitEasing() => new(0.70, 0, 0.84, 0);

    /// <summary>Creates the Arc spline for movement within the current view.</summary>
    public static SplineEasing CreateInOutEasing() => new(0.65, 0, 0.35, 1);

    /// <summary>Evaluates the Arc Foundation CSS spring on an equally spaced, piecewise-linear timeline.</summary>
    public static Easing CssSpring { get; } = new CssSpringEasing();

    private sealed class CssSpringEasing : Easing
    {
        // Arc Foundation, 8302b52, --ease-spring. The package carries the upstream MIT license.
        private static ReadOnlySpan<double> Samples =>
        [
            0, 0.0213, 0.0739, 0.1443, 0.2235, 0.305, 0.3849, 0.4606, 0.5305,
            0.594, 0.6508, 0.7011, 0.7452, 0.7836, 0.8168, 0.8454, 0.8699, 0.8907,
            0.9084, 0.9234, 0.9361, 0.9467, 0.9557, 0.9632, 0.9694, 0.9747, 0.979,
            0.9826, 0.9857, 0.9882, 0.9902, 0.992, 0.9934, 0.9946, 0.9955, 0.9963, 1
        ];

        public override double Ease(double progress)
        {
            var samples = Samples;
            var position = Math.Clamp(progress, 0, 1) * (samples.Length - 1);
            var index = Math.Min((int)position, samples.Length - 2);
            return samples[index] + (samples[index + 1] - samples[index]) * (position - index);
        }
    }
}
