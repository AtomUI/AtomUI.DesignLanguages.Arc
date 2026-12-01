using AtomUI.Animations;
using Avalonia.Animation.Easings;

namespace AtomUI.DesignLanguages.Arc;

internal sealed class ArcButtonPressEffect : InteractionEffect
{
    internal static ArcButtonPressEffect Instance { get; } = new();

    private static readonly ScaleMotion s_small = new(0.96, ArcMotionPresets.Instant, ArcMotionPresets.CreateStandardEasing());
    private static readonly ScaleMotion s_medium = new(0.97, ArcMotionPresets.Instant, ArcMotionPresets.CreateStandardEasing());
    private static readonly ScaleMotion s_wide = new(0.985, ArcMotionPresets.Instant, ArcMotionPresets.CreateStandardEasing());
    private static readonly ScaleMotion s_release = new(1, ArcMotionPresets.SnappyVisualDuration, ArcMotionPresets.CssSpring);

    public override IInteractionEffectSession OnPressStarted(in InteractionEffectStartContext context)
    {
        var motion = context.Size.Width switch
        {
            > 220 => s_wide,
            > 0 and <= 48 => s_small,
            _ => s_medium
        };
        return new PressSession(context.Playback, context.Playback.PlayOnSurface(motion));
    }

    private sealed class PressSession(IInteractionEffectPlayback playback, IDisposable press) : IInteractionEffectSession
    {
        public void Complete(bool activated) => playback.PlayOnSurface(s_release);

        public void Cancel() => press.Dispose();

        public void Dispose() => press.Dispose();
    }

    private sealed class ScaleMotion(double scale, TimeSpan duration, Easing easing) : AbstractMotion(duration, easing)
    {
        protected override void Build(MotionBuilder builder, in MotionContext context) =>
            builder.Scale.FromCurrent().To(scale);
    }
}
