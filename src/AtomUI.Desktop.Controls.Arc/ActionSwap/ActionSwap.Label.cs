using System.Globalization;
using AtomUI.Desktop.Controls.Arc.DesignTokens;
using Avalonia;
using Avalonia.Animation.Easings;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using SwapTextBlock = Avalonia.Controls.TextBlock;
using static AtomUI.Desktop.Controls.Arc.ButtonMotion;

namespace AtomUI.Desktop.Controls.Arc;

public sealed partial class ActionSwap
{
    private StackPanel? _lettersPanel;
    private Canvas? _outgoingLetters;
    private IDisposable? _retireLetters;

    private void UpdateLetters(string text, bool animate)
    {
        if (_lettersPanel is not { } panel)
        {
            return;
        }

        StopOutgoingLetters();
        var previous = panel.Children.OfType<SwapTextBlock>().ToArray();
        var next = FlowDirection == FlowDirection.RightToLeft && text.Length > 0
            ? new[] { text }
            : TextElements(text).ToArray();
        if (previous.Select(letter => letter.Text).SequenceEqual(next))
        {
            if (!animate)
            {
                foreach (var letter in previous)
                {
                    SettleLetter(letter);
                }
            }
            return;
        }

        var prefix = 0;
        while (prefix < previous.Length && prefix < next.Length && previous[prefix].Text == next[prefix])
        {
            prefix++;
        }
        var suffix = 0;
        while (suffix < previous.Length - prefix && suffix < next.Length - prefix &&
               previous[^(suffix + 1)].Text == next[^(suffix + 1)])
        {
            suffix++;
        }
        prefix = prefix >= 2 ? prefix : 0;
        suffix = suffix >= 2 ? suffix : 0;

        var exit = animate ? Token<TimeSpan>(ActionSwapTokenKind.LabelExitDuration) : TimeSpan.Zero;
        var enter = animate ? Token<TimeSpan>(ActionSwapTokenKind.LabelEnterDuration) : TimeSpan.Zero;
        var easing = Token<Easing?>(ActionSwapTokenKind.SettleEasing);
        var outgoing = _outgoingLetters;
        for (var index = prefix; index < previous.Length - suffix; index++)
        {
            var letter = previous[index];
            var position = outgoing is null ? null : letter.TranslatePoint(default, outgoing);
            panel.Children.Remove(letter);
            if (exit > TimeSpan.Zero && outgoing is not null && position is { } origin)
            {
                Canvas.SetLeft(letter, origin.X);
                Canvas.SetTop(letter, origin.Y);
                outgoing.Children.Add(letter);
                TweenLetter(letter, false, exit, TimeSpan.Zero, easing);
            }
        }

        for (var index = prefix; index < next.Length - suffix; index++)
        {
            var letter = new SwapTextBlock { Text = next[index], RenderTransform = new TranslateTransform() };
            panel.Children.Insert(index, letter);
            if (enter > TimeSpan.Zero)
            {
                var stagger = Token<TimeSpan>(ActionSwapTokenKind.LetterStagger);
                var delay = TimeSpan.FromTicks(Math.Min(stagger.Ticks * index, TimeSpan.FromMilliseconds(120).Ticks));
                if (previous.Length == 0)
                {
                    delay += TimeSpan.FromMilliseconds(100);
                }
                TweenLetter(letter, true, enter, delay, easing);
            }
        }

        if (outgoing?.Children.Count > 0)
        {
            _retireLetters = DispatcherTimer.RunOnce(StopOutgoingLetters, exit);
        }
    }

    private void TweenLetter(SwapTextBlock letter, bool entering, TimeSpan duration, TimeSpan delay, Easing? easing)
    {
        if (letter.RenderTransform is TranslateTransform translation)
        {
            var rise = Token<double>(ActionSwapTokenKind.LetterRise);
            Tween(translation, TranslateTransform.YProperty, entering ? rise : translation.Y,
                entering ? 0 : -rise, duration, easing, delay);
        }
        var blurRadius = Token<double>(ActionSwapTokenKind.LetterBlur);
        var blur = new BlurEffect { Radius = entering ? blurRadius : 0 };
        letter.SetCurrentValue(EffectProperty, blur);
        Tween(blur, BlurEffect.RadiusProperty, blur.Radius, entering ? 0 : blurRadius, duration, easing, delay);
        Tween(letter, OpacityProperty, entering ? 0 : letter.Opacity, entering ? 1 : 0, duration, easing, delay);
    }

    private void ClearLetters()
    {
        StopOutgoingLetters();
        _lettersPanel?.Children.Clear();
    }

    private void StopOutgoingLetters()
    {
        _retireLetters?.Dispose();
        _retireLetters = null;
        _outgoingLetters?.Children.Clear();
    }

    private static void SettleLetter(SwapTextBlock letter)
    {
        letter.Transitions = null;
        letter.SetCurrentValue(OpacityProperty, 1d);
        letter.SetCurrentValue(EffectProperty, null);
        if (letter.RenderTransform is TranslateTransform translation)
        {
            translation.Transitions = null;
            translation.Y = 0;
        }
    }

    private static IEnumerable<string> TextElements(string value)
    {
        var enumerator = StringInfo.GetTextElementEnumerator(value);
        while (enumerator.MoveNext())
        {
            yield return enumerator.GetTextElement();
        }
    }
}
