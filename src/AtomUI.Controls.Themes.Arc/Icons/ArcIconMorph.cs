using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Resources;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Logging;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.VisualTree;

namespace AtomUI.Controls.Themes.Arc;

/// <summary>The eight reversible icon pairs in the Arc icon-morph family.</summary>
public enum ArcIconMorphKind
{
    Menu,
    Play,
    Plus,
    Copy,
    Theme,
    Chevron,
    Bell,
    Heart
}

/// <summary>Animates two states of an Arc icon while keeping one standard PathIcon in the button.</summary>
public sealed class ArcIconMorph
{
    private static readonly AttachedProperty<double> ProgressProperty =
        AvaloniaProperty.RegisterAttached<ArcIconMorph, PathIcon, double>("Progress");
    private static readonly AttachedProperty<double> AccentProperty =
        AvaloniaProperty.RegisterAttached<ArcIconMorph, PathIcon, double>("Accent", 1);

    private readonly ArcIconMorphKind _kind;
    private readonly Transitions _transitions;
    private readonly DrawingImage _frame = new() { Viewbox = new Rect(0, 0, 24, 24) };
    private CancellationTokenSource? _accentPlayback;
    private bool _isActive;

    public ArcIconMorph(ArcIconMorphKind kind, bool initiallyActive = false)
    {
        if (!Enum.IsDefined(kind))
        {
            throw new ArgumentOutOfRangeException(nameof(kind));
        }

        _kind = kind;
        _isActive = initiallyActive;
        Icon = new PathIcon
        {
            IsHitTestVisible = false,
            Template = new FuncControlTemplate<PathIcon>((_, _) => new Viewbox
            {
                Child = new Image
                {
                    Width = 24, Height = 24, Source = _frame, IsHitTestVisible = false
                }
            })
        };
        Icon.SetValue(ProgressProperty, initiallyActive ? 1 : 0);
        _transitions =
        [
            new DoubleTransition
            {
                Property = ProgressProperty,
                Duration = ArcMotionPresets.MorphVisualDuration,
                Easing = ArcMotionPresets.CssSpring
            }
        ];
        Icon.GetObservable(ArcMotion.ModeProperty).Subscribe(_ => ApplyMotionPolicy());
        Icon.GetObservable(PathIcon.ForegroundProperty).Subscribe(_ => Redraw());
        Icon.GetObservable(ProgressProperty).Subscribe(_ => Redraw());
        Icon.GetObservable(AccentProperty).Subscribe(_ => Redraw());
        Icon.ResourcesChanged += (_, _) => ApplyMotionPolicy();
        Icon.AttachedToVisualTree += (_, _) => ApplyMotionPolicy();
        Icon.DetachedFromVisualTree += (_, _) => StopMotion();
    }

    /// <summary>The single icon assigned to a standard AtomUI button's Icon property.</summary>
    public PathIcon Icon { get; }

    /// <summary>Selects the second icon and plays its activation accent when motion is enabled.</summary>
    public bool IsActive
    {
        get => _isActive;
        set
        {
            if (_isActive == value)
            {
                return;
            }
            _isActive = value;
            ApplyMotionPolicy();
            Icon.SetValue(ProgressProperty, value ? 1 : 0);
            if (value && Icon.Transitions is not null && _kind is ArcIconMorphKind.Bell or ArcIconMorphKind.Heart)
            {
                _ = PlayAccentAsync();
            }
            else if (_kind == ArcIconMorphKind.Heart)
            {
                _accentPlayback?.Cancel();
            }
        }
    }

    private void ApplyMotionPolicy()
    {
        var enabled = !Icon.TryFindResource(SharedTokenKind.EnableMotion, Icon.ActualThemeVariant, out var value)
                      || value is not false;
        if (Icon.IsAttachedToVisualTree() && ArcMotion.ResolveMode(Icon, enabled) == ArcMotionMode.Standard)
        {
            Icon.Transitions = _transitions;
        }
        else
        {
            StopMotion();
        }
    }

    private void StopMotion()
    {
        Icon.Transitions = null;
        _accentPlayback?.Cancel();
    }

    private void Redraw()
    {
        var drawing = new DrawingGroup();
        using (var context = drawing.Open())
        {
            if (Icon.Foreground is { } brush)
            {
                ArcIconMorphDrawing.Draw(context, _kind, brush, Icon.GetValue(ProgressProperty), Icon.GetValue(AccentProperty));
            }
        }
        _frame.Drawing = drawing;
    }

    private async Task PlayAccentAsync()
    {
        _accentPlayback?.Cancel();
        using var playback = new CancellationTokenSource();
        _accentPlayback = playback;
        var animation = new Animation
        {
            Duration = TimeSpan.FromMilliseconds(_kind == ArcIconMorphKind.Bell ? 900 : 550),
            Children =
            {
                new KeyFrame { Cue = new Cue(0), Setters = { new Setter(AccentProperty, 0d) } },
                new KeyFrame { Cue = new Cue(1), Setters = { new Setter(AccentProperty, 1d) } }
            }
        };
        try
        {
            await animation.RunAsync(Icon, playback.Token);
        }
        catch (OperationCanceledException) when (playback.IsCancellationRequested)
        {
        }
        catch (Exception error)
        {
            Logger.TryGet(LogEventLevel.Error, LogArea.Animations)?
                .Log(this, "Arc icon accent playback failed: {Error}", error);
        }
        finally
        {
            if (ReferenceEquals(_accentPlayback, playback))
            {
                _accentPlayback = null;
            }
        }
    }
}
