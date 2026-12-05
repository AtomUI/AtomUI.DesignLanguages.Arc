using AtomUI.Utils;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Animation.Easings;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Arc;

internal static class ButtonMotion
{
    private static readonly LinearEasing Linear = new();

    internal static void TweenScale(ScaleTransform target, double start, double end, TimeSpan duration, Easing? easing)
    {
        target.Transitions = null;
        if (duration > TimeSpan.Zero && !MathUtils.AreClose(start, end))
        {
            target.ScaleX = target.ScaleY = start;
            target.Transitions =
            [
                new DoubleTransition { Property = ScaleTransform.ScaleXProperty, Duration = duration, Easing = easing ?? Linear },
                new DoubleTransition { Property = ScaleTransform.ScaleYProperty, Duration = duration, Easing = easing ?? Linear }
            ];
        }
        target.ScaleX = target.ScaleY = end;
    }

    internal static void Tween(Animatable target, StyledProperty<double> property, double start, double end,
        TimeSpan duration, Easing? easing, TimeSpan delay = default)
    {
        target.Transitions = null;
        if (duration > TimeSpan.Zero && !MathUtils.AreClose(start, end))
        {
            target.SetCurrentValue(property, start);
            target.Transitions =
            [
                new DoubleTransition { Property = property, Duration = duration, Delay = delay, Easing = easing ?? Linear }
            ];
        }
        target.SetCurrentValue(property, end);
    }
}
