using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;

namespace AtomUI.Controls.Arc;

/// <summary>Shared arrangement and presentation contract for an Arc action toolbar.</summary>
public abstract class AbstractFloatingButtonGroup : ItemsControl
{
    #region 公共属性定义

    /// <summary>Identifies the <see cref="Orientation" /> property.</summary>
    public static readonly StyledProperty<Orientation> OrientationProperty =
        AbstractButtonGroup.OrientationProperty.AddOwner<AbstractFloatingButtonGroup>();

    /// <summary>Identifies the <see cref="Variant" /> property.</summary>
    public static readonly StyledProperty<FloatingButtonGroupVariant> VariantProperty =
        AvaloniaProperty.Register<AbstractFloatingButtonGroup, FloatingButtonGroupVariant>(nameof(Variant));

    /// <summary>Identifies the <see cref="IsIconOnly" /> property.</summary>
    public static readonly StyledProperty<bool> IsIconOnlyProperty =
        AvaloniaProperty.Register<AbstractFloatingButtonGroup, bool>(nameof(IsIconOnly));

    /// <summary>Gets or sets the axis along which the actions are arranged.</summary>
    public Orientation Orientation
    {
        get => GetValue(OrientationProperty);
        set => SetValue(OrientationProperty, value);
    }

    /// <summary>Gets or sets the visual treatment of the tray.</summary>
    public FloatingButtonGroupVariant Variant
    {
        get => GetValue(VariantProperty);
        set => SetValue(VariantProperty, value);
    }

    /// <summary>Gets or sets the default icon-only presentation for items that have an icon.</summary>
    public bool IsIconOnly
    {
        get => GetValue(IsIconOnlyProperty);
        set => SetValue(IsIconOnlyProperty, value);
    }

    #endregion
}
