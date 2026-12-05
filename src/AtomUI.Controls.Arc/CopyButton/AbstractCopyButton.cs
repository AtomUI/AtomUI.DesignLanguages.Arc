using Avalonia;

namespace AtomUI.Controls.Arc;

/// <summary>A button that copies a string and reports the clipboard outcome in place.</summary>
/// <remarks>Set <see cref="AbstractActionButton.Action" /> to supply an alternate clipboard writer.</remarks>
public abstract class AbstractCopyButton : AbstractActionButton
{
    #region 公共属性定义

    /// <summary>Identifies the <see cref="Value" /> property.</summary>
    public static readonly StyledProperty<string> ValueProperty =
        AvaloniaProperty.Register<AbstractCopyButton, string>(nameof(Value), string.Empty,
            coerce: static (_, value) => value ?? string.Empty);

    /// <summary>Identifies the <see cref="IsIconOnly" /> property.</summary>
    public static readonly StyledProperty<bool> IsIconOnlyProperty =
        AvaloniaProperty.Register<AbstractCopyButton, bool>(nameof(IsIconOnly));

    /// <summary>Identifies the <see cref="Variant" /> property.</summary>
    public static readonly StyledProperty<CopyButtonVariant> VariantProperty =
        AvaloniaProperty.Register<AbstractCopyButton, CopyButtonVariant>(nameof(Variant));

    /// <summary>Identifies the <see cref="FailureLabel" /> property.</summary>
    public static readonly StyledProperty<string> FailureLabelProperty =
        AvaloniaProperty.Register<AbstractCopyButton, string>(nameof(FailureLabel), "Failed");

    /// <summary>Gets or sets the text written to the clipboard.</summary>
    public string Value
    {
        get => GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    /// <summary>Gets or sets whether only the glyph is shown. The idle label remains the accessible name.</summary>
    public bool IsIconOnly
    {
        get => GetValue(IsIconOnlyProperty);
        set => SetValue(IsIconOnlyProperty, value);
    }

    /// <summary>Gets or sets the visual treatment of the button.</summary>
    public CopyButtonVariant Variant
    {
        get => GetValue(VariantProperty);
        set => SetValue(VariantProperty, value);
    }

    /// <summary>Gets or sets the visible label after the writer rejects the copy.</summary>
    public string FailureLabel
    {
        get => GetValue(FailureLabelProperty);
        set => SetValue(FailureLabelProperty, value);
    }

    /// <inheritdoc />
    protected override string DisplayLabel => State == ActionButtonState.Failure ? FailureLabel : base.DisplayLabel;

    /// <inheritdoc />
    protected override bool ShowsPendingState => false;

    /// <inheritdoc />
    protected override ActionButtonState FailureState => ActionButtonState.Failure;

    #endregion

    #region 公共事件定义

    /// <summary>Raised each time the active copy successfully completes.</summary>
    public event EventHandler? Copied;

    #endregion

    static AbstractCopyButton()
    {
        LabelProperty.OverrideDefaultValue<AbstractCopyButton>("Copy");
        SuccessLabelProperty.OverrideDefaultValue<AbstractCopyButton>("Copied");
        ResetAfterMsProperty.OverrideDefaultValue<AbstractCopyButton>(1800);
    }

    /// <inheritdoc />
    protected override Func<CancellationToken, Task> ResolveAction()
    {
        var value = Value;
        return Action ?? (token => WriteClipboardAsync(value, token));
    }

    /// <inheritdoc />
    protected override void OnActionSucceeded()
    {
        base.OnActionSucceeded();
        Copied?.Invoke(this, EventArgs.Empty);
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == FailureLabelProperty)
        {
            UpdatePresentation();
        }
    }

    /// <summary>Writes the activation's captured value to the platform clipboard.</summary>
    protected abstract Task WriteClipboardAsync(string value, CancellationToken cancellation);
}
