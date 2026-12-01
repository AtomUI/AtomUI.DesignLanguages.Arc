using System.Runtime.CompilerServices;
using AtomUI.Controls;
using AtomUI.DesignLanguages.Arc;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data;

namespace AtomUI.Desktop.Controls.Themes.Arc;

internal sealed class ArcMenuFlyoutPopupCornerBehavior : ControlBehavior<MenuFlyoutPresenter>
{
}

internal static class ArcMenuFlyoutPopupCorner
{
    private static readonly ConditionalWeakTable<MenuFlyoutPresenter, Attachment> Attachments = new();
    private static int _registered;

    internal static void EnsureRegistered()
    {
        if (Interlocked.Exchange(ref _registered, 1) != 0)
        {
            return;
        }

        TemplatedControl.TemplateAppliedEvent.AddClassHandler<MenuFlyoutPresenter>(OnTemplateApplied);
    }

    private static void OnTemplateApplied(MenuFlyoutPresenter presenter, TemplateAppliedEventArgs args)
    {
        var decorator = args.NameScope.Find<ArrowDecoratedBox>(AbstractArrowDecoratedBox.ArrowDecoratorPart);
        Attachments.GetValue(presenter, owner => new Attachment(owner)).Attach(decorator);
    }

    private sealed class Attachment
    {
        private readonly MenuFlyoutPresenter _presenter;
        private ArrowDecoratedBox? _decorator;
        private IDisposable? _binding;

        internal Attachment(MenuFlyoutPresenter presenter)
        {
            _presenter = presenter;
            presenter.ResourcesChanged += OnResourcesChanged;
        }

        internal void Attach(ArrowDecoratedBox? decorator)
        {
            if (!ReferenceEquals(_decorator, decorator))
            {
                ClearBinding();
                _decorator = decorator;
            }

            Sync();
        }

        private void OnResourcesChanged(object? sender, ResourcesChangedEventArgs e) => Sync();

        private void Sync()
        {
            if (_decorator is null)
            {
                return;
            }

            if (ControlBehavior<MenuFlyoutPresenter>.GetScoped(_presenter) is not null)
            {
                _binding ??= _decorator.Bind(
                    TemplatedControl.CornerRadiusProperty,
                    new TemplateBinding(TemplatedControl.CornerRadiusProperty));
            }
            else
            {
                ClearBinding();
            }
        }

        private void ClearBinding()
        {
            _binding?.Dispose();
            _binding = null;
        }
    }
}
