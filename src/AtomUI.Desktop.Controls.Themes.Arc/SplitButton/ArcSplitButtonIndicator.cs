using System.Runtime.CompilerServices;
using AtomUI.Animations;
using AtomUI.DesignLanguages.Arc;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls.Themes.Arc;

internal sealed class ArcSplitButtonIndicator
{
    private static readonly ConditionalWeakTable<SplitButton, Rotation> Rotations = new();

    public static readonly AttachedProperty<bool> IsEnabledProperty =
        AvaloniaProperty.RegisterAttached<ArcSplitButtonIndicator, SplitButton, bool>("IsEnabled");

    public static readonly AttachedProperty<bool> IsOpenProperty =
        AvaloniaProperty.RegisterAttached<ArcSplitButtonIndicator, SplitButton, bool>("IsOpen");

    static ArcSplitButtonIndicator()
    {
        IsEnabledProperty.Changed.AddClassHandler<SplitButton>((split, _) =>
        {
            if (GetIsEnabled(split))
            {
                Rotations.GetValue(split, owner => new Rotation(owner));
            }
            else if (Rotations.TryGetValue(split, out var rotation))
            {
                Rotations.Remove(split);
                rotation.Dispose();
            }
        });
    }

    public static bool GetIsEnabled(SplitButton split) => split.GetValue(IsEnabledProperty);
    public static void SetIsEnabled(SplitButton split, bool value) => split.SetValue(IsEnabledProperty, value);
    public static bool GetIsOpen(SplitButton split) => split.GetValue(IsOpenProperty);
    public static void SetIsOpen(SplitButton split, bool value) => split.SetValue(IsOpenProperty, value);

    private sealed class Rotation : IDisposable
    {
        private readonly SplitButton _owner;
        private PathIcon? _icon;
        private ITransform? _original;
        private ITransform? _installed;
        private RotateTransform? _rotation;
        private Avalonia.Controls.Primitives.Popup? _popup;
        private bool _closing;
        private double _target = double.NaN;

        internal Rotation(SplitButton owner)
        {
            _owner = owner;
            owner.PropertyChanged += OnOwnerChanged;
            owner.AttachedToVisualTree += OnAttached;
            owner.DetachedFromVisualTree += OnDetached;
            if (owner.IsAttachedToVisualTree())
            {
                SyncFlyoutLightDismiss();
                SetIndicator();
            }
        }

        private void OnAttached(object? sender, VisualTreeAttachmentEventArgs args)
        {
            SyncFlyoutLightDismiss();
            if (GetIsOpen(_owner))
            {
                AttachPopup();
            }
            SetIndicator();
        }

        private void OnDetached(object? sender, VisualTreeAttachmentEventArgs args)
        {
            DetachPopup();
            ResetIndicator();
        }

        private void OnOwnerChanged(object? sender, AvaloniaPropertyChangedEventArgs change)
        {
            if (change.Property == SplitButton.OpenIndicatorProperty && _owner.IsAttachedToVisualTree())
            {
                SetIndicator();
            }
            else if (change.Property == SplitButton.FlyoutProperty)
            {
                SyncFlyoutLightDismiss();
                DetachPopup();
                if (GetIsOpen(_owner))
                {
                    AttachPopup();
                }
            }
            else if (change.Property == SplitButton.TriggerTypeProperty)
            {
                SyncFlyoutLightDismiss();
            }
            else if (change.Property == IsOpenProperty)
            {
                if (GetIsOpen(_owner))
                {
                    AttachPopup();
                    _closing = false;
                }
                else
                {
                    _closing = false;
                }
                UpdateAngle(true);
            }
            else if (change.Property == SplitButton.IsMotionEnabledProperty || change.Property == ArcMotion.ModeProperty ||
                     change.Property == Motion.IsEnabledProperty)
            {
                UpdateAngle(false);
            }
        }

        private void SyncFlyoutLightDismiss()
        {
            if (_owner.IsAttachedToVisualTree() && _owner.Flyout is { } flyout)
            {
                var lightDismiss = _owner.TriggerType == FlyoutTriggerType.Click;
                if (flyout.IsLightDismissEnabled != lightDismiss)
                {
                    flyout.IsLightDismissEnabled = lightDismiss;
                }
            }
        }

        private void AttachPopup()
        {
            var popup = _owner.Flyout?.Popup;
            if (ReferenceEquals(_popup, popup))
            {
                return;
            }

            DetachPopup();
            _popup = popup;
            if (_popup is not null)
            {
                _popup.PropertyChanged += OnPopupChanged;
            }
        }

        private void DetachPopup()
        {
            if (_popup is not null)
            {
                _popup.PropertyChanged -= OnPopupChanged;
                _popup = null;
            }
            _closing = false;
        }

        private void OnPopupChanged(object? sender, AvaloniaPropertyChangedEventArgs change)
        {
            if (change.Property.Name == "IsPlayingCloseMotion")
            {
                var closing = change.NewValue is true;
                if (_closing != closing)
                {
                    _closing = closing;
                    UpdateAngle(true);
                }
            }
            else if (change.Property == Avalonia.Controls.Primitives.Popup.IsOpenProperty &&
                     change.NewValue is false && !_closing)
            {
                _closing = true;
                UpdateAngle(true);
            }
            else if (change.Property == Avalonia.Controls.Primitives.Popup.IsOpenProperty &&
                     change.NewValue is true && _closing)
            {
                _closing = false;
                UpdateAngle(true);
            }
        }

        private void SetIndicator()
        {
            ResetIndicator();
            if (_owner.OpenIndicator is not { } icon)
            {
                return;
            }

            _icon = icon;
            _original = icon.RenderTransform;
            _rotation = new RotateTransform();
            _installed = _original switch
            {
                Transform transform => new TransformGroup { Children = { transform, _rotation } },
                { } transform => new TransformGroup { Children = { new MatrixTransform(transform.Value), _rotation } },
                _ => _rotation
            };
            icon.SetCurrentValue(Visual.RenderTransformProperty, _installed);
            _target = double.NaN;
            UpdateAngle(false);
        }

        private void UpdateAngle(bool animate)
        {
            if (_rotation is not { } rotation)
            {
                return;
            }

            var opening = GetIsOpen(_owner) && !_closing;
            var target = opening ? 180d : 0d;
            if (animate && target == _target)
            {
                return;
            }

            _target = target;
            var current = rotation.Angle;
            if (animate && Math.Abs(current - target) > 0.01 && _owner.IsAttachedToVisualTree() &&
                ArcMotion.ResolveMode(_owner, _owner.IsMotionEnabled) == ArcMotionMode.Standard)
            {
                rotation.Transitions =
                [
                    new DoubleTransition
                    {
                        Property = RotateTransform.AngleProperty,
                        Duration = opening ? ArcMotionPresets.Standard : ArcMotionPresets.Fast,
                        Easing = opening ? ArcMotionPresets.CreateEnterEasing() : ArcMotionPresets.CreateStandardEasing()
                    }
                ];
                rotation.Angle = target;
                return;
            }

            rotation.Transitions = null;
            rotation.Angle = target;
        }

        private void ResetIndicator()
        {
            if (_rotation is not null)
            {
                _rotation.Transitions = null;
            }
            if (_icon is { } icon && ReferenceEquals(icon.RenderTransform, _installed))
            {
                icon.SetCurrentValue(Visual.RenderTransformProperty, _original);
            }
            _rotation = null;
            _icon = null;
            _original = null;
            _installed = null;
            _target = double.NaN;
        }

        public void Dispose()
        {
            _owner.PropertyChanged -= OnOwnerChanged;
            _owner.AttachedToVisualTree -= OnAttached;
            _owner.DetachedFromVisualTree -= OnDetached;
            DetachPopup();
            ResetIndicator();
        }
    }
}
