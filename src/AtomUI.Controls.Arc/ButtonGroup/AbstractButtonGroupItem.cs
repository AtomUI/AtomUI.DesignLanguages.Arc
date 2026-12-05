using AtomUI.Desktop.Controls;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Input;

namespace AtomUI.Controls.Arc;

/// <summary>An independently focusable action in an Arc button group.</summary>
public abstract class AbstractButtonGroupItem : AbstractButton
{
    #region 公共属性定义

    /// <summary>Identifies the <see cref="Label" /> property.</summary>
    public static readonly StyledProperty<string> LabelProperty =
        AvaloniaProperty.Register<AbstractButtonGroupItem, string>(nameof(Label), string.Empty,
            coerce: static (_, value) => value ?? string.Empty);

    /// <summary>Identifies the <see cref="ReservedLabels" /> property.</summary>
    public static readonly StyledProperty<IEnumerable<string>?> ReservedLabelsProperty =
        AvaloniaProperty.Register<AbstractButtonGroupItem, IEnumerable<string>?>(nameof(ReservedLabels));

    /// <summary>Identifies the <see cref="IsIconOnly" /> property.</summary>
    public static readonly StyledProperty<bool> IsIconOnlyProperty =
        AvaloniaProperty.Register<AbstractButtonGroupItem, bool>(nameof(IsIconOnly), false);

    /// <summary>Identifies the <see cref="NavigateUri" /> property.</summary>
    public static readonly StyledProperty<Uri?> NavigateUriProperty =
        AvaloniaProperty.Register<AbstractButtonGroupItem, Uri?>(nameof(NavigateUri));

    /// <summary>Identifies the <see cref="IsActionEnabled" /> property.</summary>
    public static readonly StyledProperty<bool> IsActionEnabledProperty =
        AvaloniaProperty.Register<AbstractButtonGroupItem, bool>(nameof(IsActionEnabled), true);

    /// <summary>Gets or sets the action label and default accessible name.</summary>
    public string Label
    {
        get => GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    /// <summary>Gets or sets the labels included in the reserved text width.</summary>
    public IEnumerable<string>? ReservedLabels
    {
        get => GetValue(ReservedLabelsProperty);
        set => SetValue(ReservedLabelsProperty, value);
    }

    /// <summary>Gets or sets whether the label is visually hidden when an icon is available.</summary>
    public bool IsIconOnly
    {
        get => GetValue(IsIconOnlyProperty);
        set => SetValue(IsIconOnlyProperty, value);
    }

    /// <summary>Gets or sets the link followed when no command is set.</summary>
    public Uri? NavigateUri
    {
        get => GetValue(NavigateUriProperty);
        set => SetValue(NavigateUriProperty, value);
    }

    /// <summary>Gets or sets whether the item can be invoked while retaining its normal focus behavior.</summary>
    public bool IsActionEnabled
    {
        get => GetValue(IsActionEnabledProperty);
        set => SetValue(IsActionEnabledProperty, value);
    }

    /// <summary>Gets whether the effective action is link navigation.</summary>
    protected bool IsLink => Command is null && NavigateUri is not null;

    /// <summary>Gets whether the item can show the compact icon presentation.</summary>
    protected bool CanShowOnlyIcon => Icon is not null && Content is null;

    #endregion

    /// <inheritdoc />
    protected override (ButtonColor Color, ButtonVariant Variant) ResolveFallbackColorAndVariant() =>
        (IsDanger ? ButtonColor.Danger : ButtonColor.Default, ButtonVariant.Text);

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer() => new GroupItemAutomationPeer(this);

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (IsLink && e.Key == Key.Space)
        {
            e.Handled = true;
            return;
        }

        base.OnKeyDown(e);
    }

    /// <inheritdoc />
    protected override async void OnClick()
    {
        if (!IsActionEnabled || !IsEffectivelyEnabled)
        {
            return;
        }

        var uri = IsLink ? NavigateUri : null;
        base.OnClick();
        if (uri is { IsAbsoluteUri: true } && TopLevel.GetTopLevel(this)?.Launcher is { } launcher)
        {
            await launcher.LaunchUriAsync(uri);
        }
    }

    /// <summary>Provides the shared accessible name and action availability.</summary>
    protected class GroupItemAutomationPeer(AbstractButtonGroupItem item) : ButtonAutomationPeer(item)
    {
        protected override string? GetNameCore() =>
            AutomationProperties.GetName(item) ?? (string.IsNullOrEmpty(item.Label) ? base.GetNameCore() : item.Label);

        protected override AutomationControlType GetAutomationControlTypeCore() =>
            item.IsLink ? AutomationControlType.Hyperlink : base.GetAutomationControlTypeCore();

        protected override bool IsEnabledCore() => item.IsActionEnabled && base.IsEnabledCore();
    }
}
