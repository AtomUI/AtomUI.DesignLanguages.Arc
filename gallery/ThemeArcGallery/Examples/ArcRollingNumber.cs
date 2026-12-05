using System.Diagnostics;
using System.Globalization;
using AtomUI.DesignLanguages.Arc;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Controls.Primitives;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace ArcDesktopExamples;

/// <summary>Displays clipped character wheels while exposing the latest formatted value to automation.</summary>
public sealed class ArcRollingNumber : TemplatedControl
{
    #region 公共属性定义

    /// <summary>Committed target string. Updates immediately when a new target arrives.</summary>
    public string DisplayText { get; private set; } = string.Empty;

    /// <summary>Wheels for both cases of Latin letters as well as digits.</summary>
    public bool RollLetters { get; init; }

    /// <summary>Matches reels from the right when the string length changes.</summary>
    public bool MatchFromRight { get; init; } = true;

    /// <summary>Whether any digit still has a pending or active motion.</summary>
    public bool IsRolling => _timer.IsEnabled;

    #endregion

    private const string Digits = "0123456789";
    private const string Uppercase = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
    private const string Lowercase = "abcdefghijklmnopqrstuvwxyz";
    private static readonly TimeSpan s_duration = ArcMotionPresets.MorphVisualDuration;
    private static readonly Avalonia.Animation.Easings.Easing s_curve = ArcMotionPresets.CreateStandardEasing();
    private readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromMilliseconds(16) };
    private readonly Dictionary<string, FormattedText> _glyphs = new(StringComparer.Ordinal);
    private readonly Dictionary<string, double> _cellWidths = new(StringComparer.Ordinal);
    private IReadOnlyList<Part> _parts = [];
    private Dictionary<int, Wheel> _wheels = [];
    private Typography _typography;
    private double _rowHeight;

    static ArcRollingNumber()
    {
        AffectsRender<ArcRollingNumber>(FontFamilyProperty, FontSizeProperty, FontWeightProperty, FontStyleProperty, ForegroundProperty);
        AffectsMeasure<ArcRollingNumber>(FontFamilyProperty, FontSizeProperty, FontWeightProperty, FontStyleProperty);
    }

    public ArcRollingNumber()
    {
        ClipToBounds = true;
        _timer.Tick += (_, _) =>
        {
            var now = Stopwatch.GetTimestamp();
            if (!IsEffectivelyVisible || !_wheels.Values.Any(wheel => IsMoving(wheel, now)))
            {
                _timer.Stop();
            }
            InvalidateVisual();
        };
        this.GetObservable(ArcMotion.ModeProperty).Subscribe(mode =>
        {
            if (mode != ArcMotionMode.Standard)
            {
                Finish();
            }
        });
    }

    /// <summary>Commits formatted text. A negative direction rolls down, positive rolls up, and zero jumps.</summary>
    public void Show(string value, int direction = 0)
    {
        ArgumentNullException.ThrowIfNull(value);
        if (value == DisplayText && direction != 0)
        {
            return;
        }
        var previousDisplay = DisplayText;
        var now = Stopwatch.GetTimestamp();
        var previous = _wheels;
        var hadMotion = _timer.IsEnabled;
        var animate = direction != 0 && previousDisplay.Length > 0 && this.IsAttachedToVisualTree() &&
                      IsEffectivelyVisible && ArcMotion.GetMode(this) == ArcMotionMode.Standard;
        var characters = TextElements(value);
        var alphabetParts = characters.Select(character => (Character: character, Alphabet: Alphabet(character))).ToArray();
        var placeIndex = MatchFromRight ? alphabetParts.Count(part => part.Alphabet is not null) : 0;
        var parts = new List<Part>(alphabetParts.Length);
        var nextWheels = new Dictionary<int, Wheel>();
        foreach (var (character, alphabet) in alphabetParts)
        {
            if (alphabet is not null)
            {
                var place = MatchFromRight ? --placeIndex : placeIndex++;
                var stop = alphabet.IndexOf(character[0]);
                var start = 0d;
                if (previous.TryGetValue(place, out var old) && old.Alphabet == alphabet)
                {
                    if (animate && old.Stop == stop)
                    {
                        nextWheels.Add(place, old);
                        parts.Add(new Part(character, place));
                        continue;
                    }
                    start = hadMotion ? Position(old, now) : old.Target;
                }

                var target = animate ? NextStop(start, stop, direction, alphabet.Length) : stop;
                var delay = TimeSpan.FromMilliseconds(Math.Min(126, parts.Count * 18));
                nextWheels.Add(place, new Wheel(alphabet, animate ? start : target, target, stop, now, delay));
                parts.Add(new Part(character, place));
            }
            else
            {
                parts.Add(new Part(character, null));
            }
        }
        DisplayText = value;
        AutomationProperties.SetName(this, value);
        _parts = parts;
        _wheels = nextWheels;
        _timer.Stop();
        if (animate && _wheels.Values.Any(wheel => IsMoving(wheel, now)))
        {
            _timer.Start();
        }
        InvalidateMeasure();
        InvalidateVisual();
    }

    internal double WheelPosition(int place)
    {
        var wheel = _wheels[place];
        return _timer.IsEnabled ? Position(wheel, Stopwatch.GetTimestamp()) : wheel.Target;
    }

    protected override AutomationPeer OnCreateAutomationPeer() => new RollingNumberPeer(this);

    protected override Size MeasureOverride(Size availableSize)
    {
        EnsureTypography();
        var width = _parts.Sum(part => part.Place is { } place
            ? CellWidth(_wheels[place].Alphabet) : Glyph(part.Text).WidthIncludingTrailingWhitespace);
        return new Size(Math.Ceiling(width), _rowHeight);
    }

    public override void Render(DrawingContext context)
    {
        EnsureTypography();
        using var clip = context.PushClip(new Rect(Bounds.Size));
        var offset = 0d;
        var now = Stopwatch.GetTimestamp();
        foreach (var part in _parts)
        {
            if (part.Place is not { } place)
            {
                var text = Glyph(part.Text);
                context.DrawText(text, new Point(offset, (_rowHeight - text.Height) / 2));
                offset += text.WidthIncludingTrailingWhitespace;
                continue;
            }

            var wheel = _wheels[place];
            var position = _timer.IsEnabled ? Position(wheel, now) : wheel.Target;
            var step = (int)Math.Floor(position);
            var width = CellWidth(wheel.Alphabet);
            DrawWheelGlyph(wheel.Alphabet, width, step, opacity: 1 - (position - step), shift: step - position);
            DrawWheelGlyph(wheel.Alphabet, width, step + 1, opacity: position - step, shift: step + 1 - position);
            offset += width;
        }

        void DrawWheelGlyph(string alphabet, double width, int index, double opacity, double shift)
        {
            if (opacity <= 0)
            {
                return;
            }
            var glyph = Glyph(alphabet[Wrap(index, alphabet.Length)].ToString());
            using var alpha = context.PushOpacity(opacity);
            var x = offset + (width - glyph.WidthIncludingTrailingWhitespace) / 2;
            var y = (_rowHeight - glyph.Height) / 2 + shift * _rowHeight;
            context.DrawText(glyph, new Point(x, y));
        }
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        Finish();
        base.OnDetachedFromVisualTree(e);
    }

    private void Finish()
    {
        _timer.Stop();
        InvalidateVisual();
    }

    private static bool IsMoving(Wheel wheel, long now) =>
        Math.Abs(wheel.Start - wheel.Target) > .0001 &&
        Stopwatch.GetElapsedTime(wheel.ChangedAt, now) < wheel.Delay + s_duration;

    private static double Position(Wheel wheel, long now)
    {
        var elapsed = Stopwatch.GetElapsedTime(wheel.ChangedAt, now) - wheel.Delay;
        var progress = Math.Clamp(elapsed.TotalMilliseconds / s_duration.TotalMilliseconds, 0, 1);
        return wheel.Start + (wheel.Target - wheel.Start) * s_curve.Ease(progress);
    }

    private static int NextStop(double start, int stop, int direction, int alphabetLength)
    {
        var position = direction > 0 ? (int)Math.Ceiling(start) : (int)Math.Floor(start);
        var current = Wrap(position, alphabetLength);
        return direction > 0 ? position + Wrap(stop - current, alphabetLength) : position - Wrap(current - stop, alphabetLength);
    }

    private static int Wrap(int position, int length) => (position % length + length) % length;

    private string? Alphabet(string text) => text.Length == 1 ? text[0] switch
    {
        >= '0' and <= '9' => Digits,
        >= 'A' and <= 'Z' when RollLetters => Uppercase,
        >= 'a' and <= 'z' when RollLetters => Lowercase,
        _ => null
    } : null;

    private static List<string> TextElements(string value)
    {
        var items = new List<string>();
        var enumerator = StringInfo.GetTextElementEnumerator(value);
        while (enumerator.MoveNext())
        {
            items.Add(enumerator.GetTextElement());
        }
        return items;
    }

    private void EnsureTypography()
    {
        var current = new Typography(new Typeface(FontFamily, FontStyle, FontWeight), FontSize, Foreground ?? Brushes.Black);
        if (_typography == current)
        {
            return;
        }
        _typography = current;
        _glyphs.Clear();
        _cellWidths.Clear();
        _rowHeight = Math.Ceiling(Glyph("Ag").Height);
    }

    private double CellWidth(string alphabet)
    {
        if (!_cellWidths.TryGetValue(alphabet, out var width))
        {
            width = alphabet.Max(symbol => Glyph(symbol.ToString()).WidthIncludingTrailingWhitespace);
            _cellWidths.Add(alphabet, width);
        }
        return width;
    }

    private FormattedText Glyph(string text)
    {
        if (!_glyphs.TryGetValue(text, out var glyph))
        {
            glyph = new FormattedText(text, CultureInfo.InvariantCulture, FlowDirection.LeftToRight,
                _typography.Typeface, _typography.Size, _typography.Foreground);
            _glyphs.Add(text, glyph);
        }
        return glyph;
    }

    private readonly record struct Part(string Text, int? Place);
    private readonly record struct Wheel(string Alphabet, double Start, int Target, int Stop, long ChangedAt, TimeSpan Delay);
    private readonly record struct Typography(Typeface Typeface, double Size, IBrush Foreground);

    private sealed class RollingNumberPeer(ArcRollingNumber owner) : ControlAutomationPeer(owner)
    {
        protected override string GetNameCore() => owner.DisplayText;

        protected override AutomationControlType GetAutomationControlTypeCore() => AutomationControlType.Text;
    }
}
