using AtomUI.Animations;
using AtomUI.Controls;
using AtomUI.Controls.Arc;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using ActionLabel = Avalonia.Controls.TextBlock;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls.Arc;

/// <summary>A desktop action button that shows progress and success in its label and trailing glyph.</summary>
[PseudoClasses(":mouse-over")]
[TemplatePart("PART_Surface", typeof(Border))]
[TemplatePart("PART_LabelSlot", typeof(Grid))]
[TemplatePart("PART_Label", typeof(ActionLabel))]
[TemplatePart("PART_ExitingLabel", typeof(ActionLabel))]
[TemplatePart("PART_Arrow", typeof(Border))]
[TemplatePart("PART_SpinnerLayer", typeof(Border))]
[TemplatePart("PART_Spinner", typeof(Shape))]
[TemplatePart("PART_Check", typeof(Border))]
public sealed partial class ActionButton : AbstractActionButton, IMotionAwareControl
{
    #region 公共属性定义

    /// <summary>Identifies the <see cref="IsMotionEnabled" /> property.</summary>
    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<ActionButton>();

    /// <summary>Identifies the <see cref="IsReducedMotion" /> property.</summary>
    public static readonly StyledProperty<bool> IsReducedMotionProperty =
        AvaloniaProperty.Register<ActionButton, bool>(nameof(IsReducedMotion));

    /// <inheritdoc />
    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    /// <summary>Gets or sets whether phase changes omit spatial and continuous animation.</summary>
    public bool IsReducedMotion
    {
        get => GetValue(IsReducedMotionProperty);
        set => SetValue(IsReducedMotionProperty, value);
    }

    #endregion

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        AttachPresentation(e.NameScope);
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        RefreshPresentation(false);
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        PseudoClasses.Set(":mouse-over", false);
        RefreshPresentation(false);
    }

    protected override void OnPointerEntered(PointerEventArgs e)
    {
        base.OnPointerEntered(e);
        PseudoClasses.Set(":mouse-over", e.Pointer.Type == PointerType.Mouse);
    }

    protected override void OnPointerExited(PointerEventArgs e)
    {
        base.OnPointerExited(e);
        PseudoClasses.Set(":mouse-over", false);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == IsReducedMotionProperty || change.Property == IsMotionEnabledProperty ||
            change.Property == Motion.IsEnabledProperty || change.Property == WidthProperty)
        {
            RefreshPresentation(false);
        }
        else if (change.Property == IsPressedProperty || change.Property == IsEffectivelyEnabledProperty)
        {
            RefreshPress(true);
        }
    }

    protected override void OnPresentationChanged()
    {
        base.OnPresentationChanged();
        RefreshPresentation(true);
    }
}
