using System.Runtime.CompilerServices;
using AtomUI.Animations;
using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Resources;
using Avalonia;
using Avalonia.Animation.Easings;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls.Themes.Arc;

internal sealed class ArcSplitButtonPress
{
    private static readonly ConditionalWeakTable<SplitButton, PressController> Controllers = new();

    private static readonly ScaleMotion s_small = new(0.96, ArcMotionPresets.Instant, ArcMotionPresets.CreateStandardEasing());
    private static readonly ScaleMotion s_medium = new(0.97, ArcMotionPresets.Instant, ArcMotionPresets.CreateStandardEasing());
    private static readonly ScaleMotion s_wide = new(0.985, ArcMotionPresets.Instant, ArcMotionPresets.CreateStandardEasing());
    private static readonly ScaleMotion s_release = new(1, ArcMotionPresets.SnappyVisualDuration, ArcMotionPresets.CssSpring);

    public static readonly AttachedProperty<bool> IsEnabledProperty =
        AvaloniaProperty.RegisterAttached<ArcSplitButtonPress, SplitButton, bool>("IsEnabled");

    public static readonly AttachedProperty<CacheMode?> MotionCacheProperty =
        AvaloniaProperty.RegisterAttached<ArcSplitButtonPress, SplitButton, CacheMode?>("MotionCache");

    static ArcSplitButtonPress()
    {
        IsEnabledProperty.Changed.AddClassHandler<SplitButton>((split, _) =>
        {
            if (GetIsEnabled(split))
            {
                Controllers.GetValue(split, owner => new PressController(owner));
            }
            else if (Controllers.TryGetValue(split, out var controller))
            {
                Controllers.Remove(split);
                controller.Dispose();
            }
        });
    }

    public static bool GetIsEnabled(SplitButton split) => split.GetValue(IsEnabledProperty);
    public static void SetIsEnabled(SplitButton split, bool value) => split.SetValue(IsEnabledProperty, value);
    public static CacheMode? GetMotionCache(SplitButton split) => split.GetValue(MotionCacheProperty);

    private enum PressSource
    {
        None,
        Pointer,
        PrimaryKeyboard,
        OwnerKeyboard
    }

    private sealed class PressController : IDisposable
    {
        private readonly SplitButton _owner;
        private Button? _primary;
        private Button? _secondary;
        private CancellationTokenSource? _token;
        private MotionResult _result;
        private PressSource _pressSource;
        private int _run;
        private bool _releasing;

        internal PressController(SplitButton owner)
        {
            _owner = owner;
            owner.TemplateApplied += OnTemplateApplied;
            owner.AttachedToVisualTree += OnAttached;
            owner.DetachedFromVisualTree += OnDetached;
            owner.PropertyChanged += OnOwnerPropertyChanged;
            owner.ResourcesChanged += OnOwnerResourcesChanged;
            owner.AddHandler(InputElement.KeyDownEvent, OnOwnerKeyDown, RoutingStrategies.Bubble, handledEventsToo: true);
            owner.AddHandler(InputElement.KeyUpEvent, OnOwnerKeyUp, RoutingStrategies.Tunnel, handledEventsToo: true);
            owner.LostFocus += OnOwnerLostFocus;
            AttachParts();
        }

        private void OnTemplateApplied(object? sender, TemplateAppliedEventArgs args)
        {
            Cancel();
            SetParts(
                args.NameScope.Find<Button>("PART_PrimaryButton"),
                args.NameScope.Find<Button>("PART_SecondaryButton"));
        }

        private void OnAttached(object? sender, VisualTreeAttachmentEventArgs args)
        {
            if (_primary is null || _secondary is null)
            {
                AttachParts();
            }
        }

        private void OnDetached(object? sender, VisualTreeAttachmentEventArgs args) => Cancel();

        private void OnOwnerPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs change)
        {
            if (change.Property == TemplatedControl.TemplateProperty ||
                change.Property == StyledElement.ThemeProperty)
            {
                Cancel();
                return;
            }

            if (change.Property == ArcSplitButtonIndicator.IsOpenProperty)
            {
                if (ArcSplitButtonIndicator.GetIsOpen(_owner))
                {
                    Cancel();
                }
                return;
            }

            if (change.Property == SplitButton.IsMotionEnabledProperty ||
                change.Property == SplitButton.IsInteractionEffectEnabledProperty ||
                change.Property == InteractionEffect.EffectProperty ||
                change.Property == ArcMotion.ModeProperty ||
                change.Property == Motion.IsEnabledProperty ||
                change.Property == InputElement.IsEffectivelyEnabledProperty ||
                change.Property == Visual.IsVisibleProperty)
            {
                if (!CanPress())
                {
                    Cancel();
                }
            }
        }

        private void OnOwnerResourcesChanged(object? sender, ResourcesChangedEventArgs args)
        {
            if (!CanPress())
            {
                Cancel();
            }
        }

        private void OnOwnerKeyDown(object? sender, KeyEventArgs args)
        {
            if (args.Key == Key.Space &&
                _owner.IsFocused &&
                _pressSource == PressSource.None &&
                _owner.IsEffectivelyEnabled)
            {
                BeginPress(PressSource.OwnerKeyboard);
            }
        }

        private void OnOwnerKeyUp(object? sender, KeyEventArgs args)
        {
            if (args.Key == Key.Space && _pressSource == PressSource.OwnerKeyboard)
            {
                CompletePress();
            }
        }

        private void OnOwnerLostFocus(object? sender, RoutedEventArgs args)
        {
            if (_pressSource == PressSource.OwnerKeyboard)
            {
                Cancel();
            }
        }

        private void OnPrimaryPointerPressed(object? sender, PointerPressedEventArgs args)
        {
            if (_primary is null)
            {
                return;
            }

            if (args.GetCurrentPoint(_primary).Properties.IsLeftButtonPressed &&
                _primary.IsPressed && _primary.IsEffectivelyEnabled && !_primary.IsLoading)
            {
                BeginPress(PressSource.Pointer);
            }
        }

        private void OnPrimaryPointerReleased(object? sender, PointerReleasedEventArgs args)
        {
            if (args.InitialPressMouseButton == MouseButton.Left && _pressSource == PressSource.Pointer)
            {
                CompletePress();
            }
        }

        private void OnPrimaryPointerCaptureLost(object? sender, PointerCaptureLostEventArgs args)
        {
            if (_pressSource == PressSource.Pointer)
            {
                Cancel();
            }
        }

        private void OnPrimaryKeyDown(object? sender, KeyEventArgs args)
        {
            if (_primary is not null &&
                args.Key == Key.Space &&
                _primary.IsFocused &&
                _primary.IsPressed &&
                _pressSource == PressSource.None &&
                _primary.IsEffectivelyEnabled &&
                !_primary.IsLoading)
            {
                BeginPress(PressSource.PrimaryKeyboard);
            }
        }

        private void OnPrimaryKeyUp(object? sender, KeyEventArgs args)
        {
            if (args.Key == Key.Space && _pressSource == PressSource.PrimaryKeyboard)
            {
                CompletePress();
            }
        }

        private void OnPrimaryLostFocus(object? sender, RoutedEventArgs args)
        {
            if (_pressSource is PressSource.Pointer or PressSource.PrimaryKeyboard)
            {
                Cancel();
            }
        }

        private void OnPrimaryPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs change)
        {
            if (change.Property == InputElement.IsEffectivelyEnabledProperty && _primary is { IsEffectivelyEnabled: false } ||
                change.Property == Button.IsLoadingProperty && _primary is { IsLoading: true } ||
                change.Property == Visual.IsVisibleProperty && _primary is { IsVisible: false })
            {
                Cancel();
            }
        }

        private void OnSecondaryPointerPressed(object? sender, PointerPressedEventArgs args)
        {
            if (_secondary is not null && args.GetCurrentPoint(_secondary).Properties.IsLeftButtonPressed)
            {
                Cancel();
            }
        }

        private void OnSecondaryKeyDown(object? sender, KeyEventArgs args)
        {
            if (args.Key is Key.Space or Key.Enter)
            {
                Cancel();
            }
        }

        private bool CanPress()
        {
            var themeMotionEnabled = !_owner.TryFindResource(SharedTokenKind.EnableMotion, _owner.ActualThemeVariant, out var value)
                                     || value is not false;
            return _owner.IsAttachedToVisualTree() &&
                   _owner.IsEffectivelyVisible &&
                   _owner.IsEffectivelyEnabled &&
                   _owner.IsInteractionEffectEnabled &&
                   !ReferenceEquals(InteractionEffect.GetEffect(_owner), InteractionEffect.None) &&
                   ArcMotion.ResolveMode(_owner, _owner.IsMotionEnabled && themeMotionEnabled) == ArcMotionMode.Standard;
        }

        private void BeginPress(PressSource source)
        {
            if (!CanPress() || _primary?.IsLoading == true)
            {
                return;
            }

            _pressSource = source;
            var motion = _owner.Bounds.Width switch
            {
                > 220 => s_wide,
                > 0 and <= 48 => s_small,
                _ => s_medium
            };
            Play(motion, releasing: false);
        }

        private void CompletePress()
        {
            _pressSource = PressSource.None;
            if (_token is null)
            {
                return;
            }

            if (!CanPress())
            {
                Cancel();
                return;
            }

            Play(s_release, releasing: true);
        }

        private void Play(AbstractMotion motion, bool releasing)
        {
            if (_token is null)
            {
                _token = new CancellationTokenSource();
                SetMotionCache(new BitmapCache());
            }

            _releasing = releasing;
            _result = default;
            var run = ++_run;
            var task = motion.PlayAsync(_owner, _token.Token);
            _ = ObserveAsync(task, run);
        }

        private void SetMotionCache(CacheMode? cache)
        {
            _owner.SetValue(MotionCacheProperty, cache);
            // Avalonia synchronizes changes to CacheMode when the visual is invalidated.
            _primary?.GetVisualParent()?.InvalidateVisual();
        }

        private async Task ObserveAsync(Task<MotionResult> task, int run)
        {
            try
            {
                var result = await task;
                if (run != _run)
                {
                    return;
                }

                _result = result;
                if (_releasing || !result.IsCompleted)
                {
                    Reset();
                }
            }
            catch
            {
                if (run == _run)
                {
                    Cancel();
                }
            }
        }

        private void Cancel()
        {
            _pressSource = PressSource.None;
            Reset();
        }

        private void Reset()
        {
            _run++;
            _releasing = false;
            var token = _token;
            _token = null;
            if (token is not null)
            {
                token.Cancel();
                token.Dispose();
                SetMotionCache(null);
            }

            var result = _result;
            _result = default;
            if (Motion.IsCurrent(_owner, result))
            {
                Motion.Reset(_owner);
            }
        }

        private void AttachParts()
        {
            Button? primary = null;
            Button? secondary = null;
            foreach (var descendant in _owner.GetVisualDescendants().OfType<Button>())
            {
                if (!ReferenceEquals(descendant.TemplatedParent, _owner))
                {
                    continue;
                }

                if (descendant.Name == "PART_PrimaryButton")
                {
                    primary = descendant;
                }
                else if (descendant.Name == "PART_SecondaryButton")
                {
                    secondary = descendant;
                }
            }

            SetParts(primary, secondary);
        }

        private void SetParts(Button? primary, Button? secondary)
        {
            if (!ReferenceEquals(_primary, primary))
            {
                DetachPrimary();
                _primary = primary;
                if (_primary is not null)
                {
                    _primary.AddHandler(InputElement.PointerPressedEvent, OnPrimaryPointerPressed, RoutingStrategies.Bubble, handledEventsToo: true);
                    _primary.AddHandler(InputElement.PointerReleasedEvent, OnPrimaryPointerReleased, RoutingStrategies.Tunnel, handledEventsToo: true);
                    _primary.PointerCaptureLost += OnPrimaryPointerCaptureLost;
                    _primary.AddHandler(InputElement.KeyDownEvent, OnPrimaryKeyDown, RoutingStrategies.Bubble, handledEventsToo: true);
                    _primary.AddHandler(InputElement.KeyUpEvent, OnPrimaryKeyUp, RoutingStrategies.Tunnel, handledEventsToo: true);
                    _primary.LostFocus += OnPrimaryLostFocus;
                    _primary.PropertyChanged += OnPrimaryPropertyChanged;
                }
            }

            if (!ReferenceEquals(_secondary, secondary))
            {
                DetachSecondary();
                _secondary = secondary;
                if (_secondary is not null)
                {
                    _secondary.AddHandler(InputElement.PointerPressedEvent, OnSecondaryPointerPressed, RoutingStrategies.Tunnel, handledEventsToo: true);
                    _secondary.AddHandler(InputElement.KeyDownEvent, OnSecondaryKeyDown, RoutingStrategies.Tunnel, handledEventsToo: true);
                }
            }
        }

        private void DetachPrimary()
        {
            if (_primary is not { } primary)
            {
                return;
            }

            primary.RemoveHandler(InputElement.PointerPressedEvent, OnPrimaryPointerPressed);
            primary.RemoveHandler(InputElement.PointerReleasedEvent, OnPrimaryPointerReleased);
            primary.PointerCaptureLost -= OnPrimaryPointerCaptureLost;
            primary.RemoveHandler(InputElement.KeyDownEvent, OnPrimaryKeyDown);
            primary.RemoveHandler(InputElement.KeyUpEvent, OnPrimaryKeyUp);
            primary.LostFocus -= OnPrimaryLostFocus;
            primary.PropertyChanged -= OnPrimaryPropertyChanged;
            _primary = null;
        }

        private void DetachSecondary()
        {
            if (_secondary is not { } secondary)
            {
                return;
            }

            secondary.RemoveHandler(InputElement.PointerPressedEvent, OnSecondaryPointerPressed);
            secondary.RemoveHandler(InputElement.KeyDownEvent, OnSecondaryKeyDown);
            _secondary = null;
        }

        public void Dispose()
        {
            Cancel();
            DetachPrimary();
            DetachSecondary();
            _owner.TemplateApplied -= OnTemplateApplied;
            _owner.AttachedToVisualTree -= OnAttached;
            _owner.DetachedFromVisualTree -= OnDetached;
            _owner.PropertyChanged -= OnOwnerPropertyChanged;
            _owner.ResourcesChanged -= OnOwnerResourcesChanged;
            _owner.RemoveHandler(InputElement.KeyDownEvent, OnOwnerKeyDown);
            _owner.RemoveHandler(InputElement.KeyUpEvent, OnOwnerKeyUp);
            _owner.LostFocus -= OnOwnerLostFocus;
        }
    }

    private sealed class ScaleMotion(double scale, TimeSpan duration, Easing easing) : AbstractMotion(duration, easing)
    {
        protected override void Build(MotionBuilder builder, in MotionContext context) =>
            builder.Scale.FromCurrent().To(scale);
    }
}
