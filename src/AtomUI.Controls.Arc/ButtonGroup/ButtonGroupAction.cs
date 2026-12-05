using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;

namespace AtomUI.Controls.Arc;

/// <summary>An additional action whose presentation is supplied by the button group's host.</summary>
public sealed class ButtonGroupAction : AvaloniaObject
{
    #region 公共属性定义

    /// <summary>Identifies the <see cref="Label" /> property.</summary>
    public static readonly StyledProperty<string> LabelProperty =
        AvaloniaProperty.Register<ButtonGroupAction, string>(nameof(Label), string.Empty);

    /// <summary>Identifies the <see cref="Icon" /> property.</summary>
    public static readonly StyledProperty<PathIcon?> IconProperty =
        AvaloniaProperty.Register<ButtonGroupAction, PathIcon?>(nameof(Icon));

    /// <summary>Identifies the <see cref="Command" /> property.</summary>
    public static readonly StyledProperty<ICommand?> CommandProperty =
        AvaloniaProperty.Register<ButtonGroupAction, ICommand?>(nameof(Command));

    /// <summary>Identifies the <see cref="CommandParameter" /> property.</summary>
    public static readonly StyledProperty<object?> CommandParameterProperty =
        AvaloniaProperty.Register<ButtonGroupAction, object?>(nameof(CommandParameter));

    /// <summary>Identifies the <see cref="NavigateUri" /> property.</summary>
    public static readonly StyledProperty<Uri?> NavigateUriProperty =
        AvaloniaProperty.Register<ButtonGroupAction, Uri?>(nameof(NavigateUri));

    /// <summary>Identifies the <see cref="IsEnabled" /> property.</summary>
    public static readonly StyledProperty<bool> IsEnabledProperty =
        AvaloniaProperty.Register<ButtonGroupAction, bool>(nameof(IsEnabled), true);

    /// <summary>Identifies the <see cref="IsDanger" /> property.</summary>
    public static readonly StyledProperty<bool> IsDangerProperty =
        AvaloniaProperty.Register<ButtonGroupAction, bool>(nameof(IsDanger), false);

    /// <summary>Gets or sets the action label.</summary>
    public string Label
    {
        get => GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    /// <summary>Gets or sets the optional action icon.</summary>
    public PathIcon? Icon
    {
        get => GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    /// <summary>Gets or sets the command to invoke.</summary>
    public ICommand? Command
    {
        get => GetValue(CommandProperty);
        set => SetValue(CommandProperty, value);
    }

    /// <summary>Gets or sets the value passed to the command.</summary>
    public object? CommandParameter
    {
        get => GetValue(CommandParameterProperty);
        set => SetValue(CommandParameterProperty, value);
    }

    /// <summary>Gets or sets the link followed when no command is set.</summary>
    public Uri? NavigateUri
    {
        get => GetValue(NavigateUriProperty);
        set => SetValue(NavigateUriProperty, value);
    }

    /// <summary>Gets or sets whether the action can be invoked.</summary>
    public bool IsEnabled
    {
        get => GetValue(IsEnabledProperty);
        set => SetValue(IsEnabledProperty, value);
    }

    /// <summary>Gets or sets whether the action represents a destructive operation.</summary>
    public bool IsDanger
    {
        get => GetValue(IsDangerProperty);
        set => SetValue(IsDangerProperty, value);
    }

    #endregion
}
