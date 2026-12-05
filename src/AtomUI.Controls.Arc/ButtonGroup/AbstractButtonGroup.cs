using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;

namespace AtomUI.Controls.Arc;

/// <summary>The shared item, orientation and action contract for an Arc button group.</summary>
public abstract partial class AbstractButtonGroup : ItemsControl
{
    #region 公共属性定义

    /// <summary>Identifies the <see cref="Orientation" /> property.</summary>
    public static readonly StyledProperty<Orientation> OrientationProperty =
        AvaloniaProperty.Register<AbstractButtonGroup, Orientation>(nameof(Orientation), Orientation.Horizontal);

    /// <summary>Identifies the <see cref="Variant" /> property.</summary>
    public static readonly StyledProperty<ButtonGroupVariant> VariantProperty =
        AvaloniaProperty.Register<AbstractButtonGroup, ButtonGroupVariant>(nameof(Variant), ButtonGroupVariant.Outline);

    /// <summary>Identifies the <see cref="CollapseLabels" /> property.</summary>
    public static readonly StyledProperty<bool> CollapseLabelsProperty =
        AvaloniaProperty.Register<AbstractButtonGroup, bool>(nameof(CollapseLabels), true);

    /// <summary>Identifies the <see cref="MoreActions" /> property.</summary>
    public static readonly StyledProperty<IEnumerable<ButtonGroupAction>?> MoreActionsProperty =
        AvaloniaProperty.Register<AbstractButtonGroup, IEnumerable<ButtonGroupAction>?>(nameof(MoreActions));

    /// <summary>Identifies the <see cref="MoreActionsLabel" /> property.</summary>
    public static readonly StyledProperty<string?> MoreActionsLabelProperty =
        AvaloniaProperty.Register<AbstractButtonGroup, string?>(nameof(MoreActionsLabel));

    /// <summary>Gets or sets the axis along which the commands are arranged.</summary>
    public Orientation Orientation
    {
        get => GetValue(OrientationProperty);
        set => SetValue(OrientationProperty, value);
    }

    /// <summary>Gets or sets the visual treatment of the joined surface.</summary>
    public ButtonGroupVariant Variant
    {
        get => GetValue(VariantProperty);
        set => SetValue(VariantProperty, value);
    }

    /// <summary>Gets or sets whether an overflowing horizontal group can hide labels that have icons.</summary>
    public bool CollapseLabels
    {
        get => GetValue(CollapseLabelsProperty);
        set => SetValue(CollapseLabelsProperty, value);
    }

    /// <summary>Gets or sets the additional actions presented by the trailing menu trigger.</summary>
    public IEnumerable<ButtonGroupAction>? MoreActions
    {
        get => GetValue(MoreActionsProperty);
        set => SetValue(MoreActionsProperty, value);
    }

    /// <summary>Gets or sets the accessible name and tooltip of the more actions trigger.</summary>
    public string? MoreActionsLabel
    {
        get => GetValue(MoreActionsLabelProperty);
        set => SetValue(MoreActionsLabelProperty, value);
    }

    #endregion
}
