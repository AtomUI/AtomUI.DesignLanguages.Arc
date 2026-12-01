using System.Runtime.CompilerServices;
using AtomUI.Animations;
using AtomUI.Controls;
using AtomUI.DesignLanguages.Arc;
using AtomUI.Desktop.Controls.DesignTokens;
using AtomUI.Theme.Resources;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Animation.Easings;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Media;
using Avalonia.Styling;

namespace AtomUI.Desktop.Controls.Themes.Arc;

internal sealed class ArcSegmentedBehavior : ControlBehavior<Segmented>
{
}

internal static class ArcSegmentedPresentation
{
    private static readonly object s_stateDurationKey =
        ControlTokenResourceKey.Global(SegmentedTokens.Identity, SharedTokenKind.StateTransitionDuration);

    private static readonly object s_stateEasingKey =
        ControlTokenResourceKey.Global(SegmentedTokens.Identity, SharedTokenKind.StateTransitionEasing);

    private static readonly ConditionalWeakTable<Segmented, Attachment> Attachments = new();
    private static int _registered;

    internal static void EnsureRegistered()
    {
        if (Interlocked.Exchange(ref _registered, 1) != 0)
        {
            return;
        }

        TemplatedControl.TemplateAppliedEvent.AddClassHandler<Segmented>(OnTemplateApplied);
    }

    private static void OnTemplateApplied(Segmented segmented, TemplateAppliedEventArgs args)
    {
        Attachments.GetValue(segmented, owner => new Attachment(owner)).Sync();
    }

    private sealed class Attachment
    {
        private readonly Segmented _segmented;
        private Style? _style;
        private TimeSpan _appliedStateDuration;
        private EasingSignature _appliedStateEasing;

        internal Attachment(Segmented segmented)
        {
            _segmented = segmented;
            segmented.ResourcesChanged += OnResourcesChanged;
            segmented.AttachedToVisualTree += OnAttachedToVisualTree;
            segmented.DetachedFromVisualTree += OnDetachedFromVisualTree;
        }

        private void OnResourcesChanged(object? sender, ResourcesChangedEventArgs e) => Sync();

        private void OnAttachedToVisualTree(object? sender, VisualTreeAttachmentEventArgs e) => Sync();

        private void OnDetachedFromVisualTree(object? sender, VisualTreeAttachmentEventArgs e) => DetachStyle();

        internal void Sync()
        {
            if (ControlBehavior<Segmented>.GetScoped(_segmented) is not null)
            {
                EnsureStyle();
            }
            else
            {
                DetachStyle();
            }
        }

        private void EnsureStyle()
        {
            var duration = ResolveStateDuration();
            var easing = ResolveStateEasing();
            var signature = EasingSignature.From(easing);

            if (_style is not null &&
                _appliedStateDuration == duration &&
                _appliedStateEasing == signature)
            {
                return;
            }

            DetachStyle();
            _appliedStateDuration = duration;
            _appliedStateEasing = signature;
            _style = CreateStyle(duration, easing);
            _segmented.Styles.Insert(0, _style);
        }

        private void DetachStyle()
        {
            if (_style is null)
            {
                return;
            }

            _segmented.Styles.Remove(_style);
            _style = null;
        }

        private TimeSpan ResolveStateDuration()
        {
            if (_segmented.TryFindResource(s_stateDurationKey, _segmented.ActualThemeVariant, out var value) &&
                value is TimeSpan duration)
            {
                return duration;
            }

            return ArcMotionPresets.Fast;
        }

        private Easing ResolveStateEasing()
        {
            if (_segmented.TryFindResource(s_stateEasingKey, _segmented.ActualThemeVariant, out var value) &&
                value is Easing easing)
            {
                return easing;
            }

            return ArcMotionPresets.CreateStandardEasing();
        }

        private static Style CreateStyle(TimeSpan stateDuration, Easing stateEasing)
        {
            var root = new Style(selector => selector.OfType<Segmented>())
            {
                Setters =
                {
                    new Setter(TemplatedControl.FontWeightProperty, FontWeight.Medium)
                }
            };

            // Matches ArcUI .track gap: 2px without adding outer inset that would break concentric corners.
            root.Children.Add(new Style(selector => selector.Nesting()
                .PropertyEquals(Segmented.IsExpandingProperty, false)
                .PropertyEquals(Segmented.OrientationProperty, Orientation.Horizontal)
                .Child()
                .OfType<SegmentedItem>()
                .Not(not => not.NthChild(0, 1)))
            {
                Setters =
                {
                    new Setter(Layoutable.MarginProperty, new Thickness(2, 0, 0, 0))
                }
            });

            root.Children.Add(new Style(selector => selector.Nesting()
                .PropertyEquals(Segmented.OrientationProperty, Orientation.Vertical)
                .Child()
                .OfType<SegmentedItem>()
                .Not(not => not.NthChild(0, 1)))
            {
                Setters =
                {
                    new Setter(Layoutable.MarginProperty, new Thickness(0, 2, 0, 0))
                }
            });

            // Matches ArcUI .button:active { color: var(--foreground); } on keyboard/touch press.
            root.Children.Add(new Style(selector => selector.Nesting()
                .Child()
                .OfType<SegmentedItem>()
                .Not(not => not.Class(":selected"))
                .Class(":pressed"))
            {
                Setters =
                {
                    new Setter(
                        TemplatedControl.ForegroundProperty,
                        new DynamicResourceExtension(SegmentedTokenKind.ItemSelectedColor))
                }
            });

            // Matches ArcUI .button { transition: color var(--duration-fast) var(--ease-standard); }
            // (160 ms, cubic-bezier(0.22, 1, 0.36, 1)) instead of the base template's default linear easing.
            var itemTransitions = new Transitions
            {
                new SolidColorBrushTransition
                {
                    Property = TemplatedControl.BackgroundProperty,
                    Duration = stateDuration,
                    Easing = CloneEasing(stateEasing)
                },
                new SolidColorBrushTransition
                {
                    Property = TemplatedControl.ForegroundProperty,
                    Duration = stateDuration,
                    Easing = CloneEasing(stateEasing)
                }
            };
            var iconTransitions = new Transitions
            {
                new SolidColorBrushTransition
                {
                    Property = IconPresenter.IconBrushProperty,
                    Duration = stateDuration,
                    Easing = CloneEasing(stateEasing)
                }
            };

            var motionActive = new Style(selector => selector.Nesting()
                .PropertyEquals(Segmented.IsMotionEnabledProperty, true));
            motionActive.Children.Add(new Style(selector => selector.Nesting()
                .Child()
                .OfType<SegmentedItem>())
            {
                Setters =
                {
                    new Setter(Animatable.TransitionsProperty, itemTransitions)
                }
            });
            motionActive.Children.Add(new Style(selector => selector.Nesting()
                .Child()
                .OfType<SegmentedItem>()
                .Template()
                .OfType<IconPresenter>()
                .Name("IconPresenter"))
            {
                Setters =
                {
                    new Setter(Animatable.TransitionsProperty, iconTransitions)
                }
            });
            root.Children.Add(motionActive);

            // Matches ArcUI reduced/off motion preference: omit thumb glide and item/icon transitions.
            root.Children.Add(CreateMotionSuppressionStyle(ArcMotion.ModeProperty, ArcMotionMode.Reduced));
            root.Children.Add(CreateMotionSuppressionStyle(ArcMotion.ModeProperty, ArcMotionMode.Off));
            root.Children.Add(CreateMotionSuppressionStyle(Motion.IsEnabledProperty, false));

            return root;
        }

        private static Style CreateMotionSuppressionStyle<T>(AvaloniaProperty<T> property, T value)
        {
            var style = new Style(selector => selector.Nesting()
                .PropertyEquals(property, value))
            {
                Setters =
                {
                    new Setter(Animatable.TransitionsProperty, null)
                }
            };

            style.Children.Add(new Style(selector => selector.Nesting()
                .Child()
                .OfType<SegmentedItem>())
            {
                Setters =
                {
                    new Setter(Animatable.TransitionsProperty, null)
                }
            });

            style.Children.Add(new Style(selector => selector.Nesting()
                .Child()
                .OfType<SegmentedItem>()
                .Template()
                .OfType<IconPresenter>()
                .Name("IconPresenter"))
            {
                Setters =
                {
                    new Setter(Animatable.TransitionsProperty, null)
                }
            });

            return style;
        }

        private static Easing CloneEasing(Easing easing) => easing switch
        {
            SplineEasing spline => new SplineEasing(spline.X1, spline.Y1, spline.X2, spline.Y2),
            SpringEasing spring => new SpringEasing(spring.Mass, spring.Stiffness, spring.Damping, spring.InitialVelocity),
            _ => easing
        };

        private readonly record struct EasingSignature(Type Type, double A, double B, double C, double D)
        {
            internal static EasingSignature From(Easing easing) => easing switch
            {
                SplineEasing spline => new EasingSignature(typeof(SplineEasing), spline.X1, spline.Y1, spline.X2, spline.Y2),
                SpringEasing spring => new EasingSignature(typeof(SpringEasing), spring.Mass, spring.Stiffness, spring.Damping, spring.InitialVelocity),
                _ => new EasingSignature(easing.GetType(), 0, 0, 0, 0)
            };
        }
    }
}
