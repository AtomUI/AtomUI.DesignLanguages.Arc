using Avalonia;
using Avalonia.Controls;

namespace AtomUI.Controls.Arc;

/// <summary>A horizontal group of actions that reveals one action label at a time.</summary>
public abstract class AbstractExpandingButtonGroup : ItemsControl
{
    #region 公共属性定义

    /// <summary>Identifies the <see cref="DefaultExpandedItem" /> property.</summary>
    public static readonly StyledProperty<object?> DefaultExpandedItemProperty =
        AvaloniaProperty.Register<AbstractExpandingButtonGroup, object?>(nameof(DefaultExpandedItem));

    /// <summary>Identifies the <see cref="ConfirmDuration" /> property.</summary>
    public static readonly StyledProperty<TimeSpan> ConfirmDurationProperty =
        AvaloniaProperty.Register<AbstractExpandingButtonGroup, TimeSpan>(nameof(ConfirmDuration),
            TimeSpan.FromMilliseconds(1400), validate: static duration => duration >= TimeSpan.Zero);

    /// <summary>Gets or sets the item shown at rest. The first available action is used by default.</summary>
    public object? DefaultExpandedItem
    {
        get => GetValue(DefaultExpandedItemProperty);
        set => SetValue(DefaultExpandedItemProperty, value);
    }

    /// <summary>Gets or sets how long an action's confirmation stays visible.</summary>
    public TimeSpan ConfirmDuration
    {
        get => GetValue(ConfirmDurationProperty);
        set => SetValue(ConfirmDurationProperty, value);
    }

    #endregion
}
