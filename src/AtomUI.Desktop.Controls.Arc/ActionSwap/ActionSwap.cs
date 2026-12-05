using AtomUI.Animations;
using AtomUI.Controls;
using AtomUI.Controls.Arc;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.VisualTree;
using SwapTextBlock = Avalonia.Controls.TextBlock;

namespace AtomUI.Desktop.Controls.Arc;

/// <summary>A desktop action pill that morphs between states with optional asynchronous work.</summary>
[PseudoClasses(":mouse-over", ":spatial", ":has-glyph", ":has-label")]
[TemplatePart("PART_Surface", typeof(Border), IsRequired = true)]
[TemplatePart("PART_ContentRow", typeof(StackPanel))]
[TemplatePart("PART_Letters", typeof(StackPanel))]
[TemplatePart("PART_PreviousLetters", typeof(Canvas))]
[TemplatePart("PART_Announcement", typeof(SwapTextBlock))]
[TemplatePart("PART_CurrentIcon", typeof(IconPresenter))]
[TemplatePart("PART_PreviousIcon", typeof(IconPresenter))]
[TemplatePart("PART_CurrentLayer", typeof(Border))]
[TemplatePart("PART_PreviousLayer", typeof(Border))]
[TemplatePart("PART_FailedLayer", typeof(Border))]
[TemplatePart("PART_SpinnerLayer", typeof(Border))]
[TemplatePart("PART_SpinnerArc", typeof(Avalonia.Controls.Shapes.Arc))]
public sealed partial class ActionSwap : AbstractActionSwap, IMotionAwareControl
{
    #region 公共属性定义

    /// <summary>Identifies the <see cref="SizeType" /> property.</summary>
    public static readonly StyledProperty<SizeType> SizeTypeProperty =
        AvaloniaProperty.Register<ActionSwap, SizeType>(nameof(SizeType), SizeType.Middle);

    /// <summary>Identifies the <see cref="IsMotionEnabled" /> property.</summary>
    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<ActionSwap>();

    /// <summary>Identifies the <see cref="IsReducedMotion" /> property.</summary>
    public static readonly StyledProperty<bool> IsReducedMotionProperty =
        ActionButton.IsReducedMotionProperty.AddOwner<ActionSwap>();

    /// <summary>Gets or sets the size of the pill.</summary>
    public SizeType SizeType
    {
        get => GetValue(SizeTypeProperty);
        set => SetValue(SizeTypeProperty, value);
    }

    /// <inheritdoc />
    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    /// <summary>Gets or sets whether the presentation omits spatial and continuous motion.</summary>
    public bool IsReducedMotion
    {
        get => GetValue(IsReducedMotionProperty);
        set => SetValue(IsReducedMotionProperty, value);
    }

    #endregion

    #region 内部属性定义

    internal static readonly StyledProperty<ActionSwapTone> EffectiveToneProperty =
        AvaloniaProperty.Register<ActionSwap, ActionSwapTone>(nameof(EffectiveTone));

    internal static readonly StyledProperty<IBrush?> EffectiveGlyphBrushProperty =
        AvaloniaProperty.Register<ActionSwap, IBrush?>(nameof(EffectiveGlyphBrush));

    internal ActionSwapTone EffectiveTone => GetValue(EffectiveToneProperty);
    internal IBrush? EffectiveGlyphBrush => GetValue(EffectiveGlyphBrushProperty);

    #endregion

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
        if (change.Property == IsMotionEnabledProperty || change.Property == IsReducedMotionProperty ||
            change.Property == Motion.IsEnabledProperty)
        {
            RefreshPresentation(false);
        }
        else if (change.Property == IsPressedProperty || change.Property == IsEffectivelyEnabledProperty)
        {
            RefreshPress(true);
        }
        else if (change.Property == MinHeightProperty || change.Property == PaddingProperty ||
                 change.Property == BorderThicknessProperty || change.Property == FontFamilyProperty ||
                 change.Property == FontSizeProperty || change.Property == FontWeightProperty ||
                 change.Property == LetterSpacingProperty || change.Property == FlowDirectionProperty)
        {
            UpdateSurfaceWidth(false);
        }
    }

    /// <inheritdoc />
    protected override void OnPresentationChanged() => RefreshPresentation(true);
}
