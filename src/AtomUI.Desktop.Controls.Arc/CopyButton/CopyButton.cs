using AtomUI.Animations;
using AtomUI.Controls;
using AtomUI.Controls.Arc;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Input.Platform;
using Avalonia.VisualTree;
using CopyLabel = Avalonia.Controls.TextBlock;

namespace AtomUI.Desktop.Controls.Arc;

/// <summary>A desktop copy button with outlined and plain presentations.</summary>
[PseudoClasses(":plain", ":icon-only", ":mouse-over")]
[TemplatePart("PART_Surface", typeof(Border), IsRequired = true)]
[TemplatePart("PART_IdleGlyph", typeof(Border))]
[TemplatePart("PART_CopiedGlyph", typeof(Border))]
[TemplatePart("PART_FailedGlyph", typeof(Border))]
[TemplatePart("PART_Label", typeof(CopyLabel))]
[TemplatePart("PART_PreviousLabel", typeof(CopyLabel))]
[TemplatePart("PART_Announcement", typeof(CopyLabel))]
public sealed partial class CopyButton : AbstractCopyButton, IMotionAwareControl
{
    #region 公共属性定义

    /// <summary>Identifies the <see cref="IsMotionEnabled" /> property.</summary>
    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<CopyButton>();

    /// <summary>Identifies the <see cref="IsReducedMotion" /> property.</summary>
    public static readonly StyledProperty<bool> IsReducedMotionProperty =
        ActionButton.IsReducedMotionProperty.AddOwner<CopyButton>();

    /// <inheritdoc />
    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    /// <summary>Gets or sets whether transitions omit movement and stroke drawing.</summary>
    public bool IsReducedMotion
    {
        get => GetValue(IsReducedMotionProperty);
        set => SetValue(IsReducedMotionProperty, value);
    }

    #endregion

    /// <inheritdoc />
    protected override async Task WriteClipboardAsync(string value, CancellationToken cancellation)
    {
        cancellation.ThrowIfCancellationRequested();
        if (TopLevel.GetTopLevel(this)?.Clipboard is not { } clipboard)
        {
            throw new InvalidOperationException("The active window does not provide a clipboard.");
        }

        await clipboard.SetTextAsync(value);
        cancellation.ThrowIfCancellationRequested();
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        ReleasePresentation();
        base.OnApplyTemplate(e);
        AttachPresentation(e.NameScope);
    }

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        RefreshPresentation(false);
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        PseudoClasses.Set(":mouse-over", false);
        RefreshPresentation(false);
    }

    /// <inheritdoc />
    protected override void OnPointerEntered(PointerEventArgs e)
    {
        base.OnPointerEntered(e);
        PseudoClasses.Set(":mouse-over", e.Pointer.Type is PointerType.Mouse or PointerType.Pen);
    }

    /// <inheritdoc />
    protected override void OnPointerExited(PointerEventArgs e)
    {
        base.OnPointerExited(e);
        PseudoClasses.Set(":mouse-over", false);
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == VariantProperty)
        {
            PseudoClasses.Set(":plain", Variant == CopyButtonVariant.Plain);
        }
        else if (change.Property == IsIconOnlyProperty)
        {
            PseudoClasses.Set(":icon-only", IsIconOnly);
            RefreshPresentation(false);
        }
        else if (change.Property == IsMotionEnabledProperty || change.Property == IsReducedMotionProperty ||
                 change.Property == Motion.IsEnabledProperty)
        {
            RefreshPresentation(false);
        }
        else if (change.Property == IsPressedProperty || change.Property == IsEffectivelyEnabledProperty)
        {
            RefreshPress(true);
        }
    }

    /// <inheritdoc />
    protected override void OnPresentationChanged() => RefreshPresentation(true);

    /// <inheritdoc />
    protected override void OnActionSucceeded()
    {
        PlayCheck();
        base.OnActionSucceeded();
    }
}
