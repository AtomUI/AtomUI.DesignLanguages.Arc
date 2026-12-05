using System.Runtime.CompilerServices;
using AtomUI.DesignLanguages.Arc;
using AtomUI.Desktop.Controls.Arc;
using Avalonia;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls.Themes.Arc;

internal static class ArcButtonMotionPreference
{
    private static readonly ConditionalWeakTable<TemplatedControl, Subscription> Subscriptions = new();
    private static int _registered;

    internal static void EnsureRegistered()
    {
        if (Interlocked.Exchange(ref _registered, 1) == 0)
        {
            Register<ButtonGroup>(ButtonGroup.IsReducedMotionProperty);
            Register<FloatingButtonGroup>(FloatingButtonGroup.IsReducedMotionProperty);
            Register<ExpandingButtonGroup>(ExpandingButtonGroup.IsReducedMotionProperty);
            Register<CopyButton>(CopyButton.IsReducedMotionProperty);
            Register<ActionSwap>(ActionSwap.IsReducedMotionProperty);
        }
    }

    private static void Register<T>(StyledProperty<bool> reducedProperty) where T : TemplatedControl =>
        TemplatedControl.TemplateAppliedEvent.AddClassHandler<T>((group, _) =>
            Subscriptions.GetValue(group, owner => new Subscription(owner, reducedProperty)));

    private sealed class Subscription
    {
        private readonly TemplatedControl _group;
        private readonly StyledProperty<bool> _reducedProperty;
        private IDisposable? _subscription;
        private IDisposable? _override;

        internal Subscription(TemplatedControl group, StyledProperty<bool> reducedProperty)
        {
            _group = group;
            _reducedProperty = reducedProperty;
            group.AttachedToVisualTree += OnAttached;
            group.DetachedFromVisualTree += OnDetached;
            if (group.IsAttachedToVisualTree())
            {
                Attach();
            }
        }

        private void OnAttached(object? sender, VisualTreeAttachmentEventArgs e) => Attach();

        private void OnDetached(object? sender, VisualTreeAttachmentEventArgs e)
        {
            _subscription?.Dispose();
            _subscription = null;
            _override?.Dispose();
            _override = null;
        }

        private void Attach()
        {
            _subscription ??= _group.GetObservable(ArcMotion.ModeProperty).Subscribe(mode =>
            {
                _override?.Dispose();
                _override = mode switch
                {
                    ArcMotionMode.Off => _group.SetValue(ButtonGroup.IsMotionEnabledProperty, false, BindingPriority.StyleTrigger),
                    ArcMotionMode.Reduced => _group.SetValue(_reducedProperty, true, BindingPriority.StyleTrigger),
                    _ => null
                };
            });
        }
    }
}
