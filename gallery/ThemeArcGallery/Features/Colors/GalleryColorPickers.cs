using AtomUI.Desktop.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.VisualTree;
using ColorPicker = AtomUI.Desktop.Controls.ColorPicker;
using ComboBox = AtomUI.Desktop.Controls.ComboBox;

namespace ThemeArcGallery.Features.Colors;

internal sealed class GalleryColorPicker : ColorPicker
{
    protected override Type StyleKeyOverride => typeof(ColorPicker);

    protected override void NotifyPickerPresenterCreated(Control pickerPresenter)
    {
        base.NotifyPickerPresenterCreated(pickerPresenter);
        GalleryColorPickerInput.Attach(this, pickerPresenter);
    }
}

internal sealed class GalleryGradientPicker : GradientColorPicker
{
    protected override Type StyleKeyOverride => typeof(GradientColorPicker);

    protected override void NotifyPickerPresenterCreated(Control pickerPresenter)
    {
        base.NotifyPickerPresenterCreated(pickerPresenter);
        GalleryColorPickerInput.Attach(this, pickerPresenter);
        if (pickerPresenter is GradientColorPickerView view)
        {
            AttachStopRelease(view);
        }
    }

    private static void AttachStopRelease(GradientColorPickerView view)
    {
        Control? track = null;
        IPointer? pointer = null;
        view.AddHandler(InputElement.PointerPressedEvent, (_, args) =>
        {
            if (!args.GetCurrentPoint(view).Properties.IsLeftButtonPressed || args.Source is not Visual source)
            {
                return;
            }
            track = source.GetSelfAndVisualAncestors().OfType<Control>()
                .FirstOrDefault(visual => visual.Name == "PART_Track" &&
                                          visual.GetVisualAncestors().OfType<Control>().Any(parent => parent.Name == "PART_GradientColorSlider"));
            pointer = track is null ? null : args.Pointer;
        }, RoutingStrategies.Tunnel, handledEventsToo: true);

        view.AddHandler(InputElement.PointerReleasedEvent, (_, args) =>
        {
            if (!ReferenceEquals(pointer, args.Pointer) || track is not { } releasedTrack)
            {
                return;
            }
            pointer = null;
            track = null;
            view.UpdateLayout();
            ApplyArrangedStops(view, releasedTrack);
        }, RoutingStrategies.Bubble, handledEventsToo: true);

        view.DetachedFromVisualTree += (_, _) =>
        {
            pointer = null;
            track = null;
        };
    }

    private static void ApplyArrangedStops(GradientColorPickerView view, Control track)
    {
        if (view.Value is not { } gradient)
        {
            return;
        }
        // AtomUI 6.3.1 publishes the drag's brush before arrange writes the current offset to the active thumb.
        var stops = new List<(double Offset, Color Color)>();
        foreach (var thumb in track.GetVisualChildren().OfType<Control>().Where(item => item.GetType().Name == "GradientColorSliderThumb"))
        {
            var registry = AvaloniaPropertyRegistry.Instance;
            if (registry.FindRegistered(thumb, "Value") is { } value &&
                registry.FindRegistered(thumb, "Color") is { } color &&
                thumb.GetValue(value) is double offset && thumb.GetValue(color) is Color paint)
            {
                stops.Add((offset, paint));
            }
        }
        if (stops.Count == 0)
        {
            return;
        }
        var arranged = stops.OrderBy(stop => stop.Offset).ToArray();
        var original = gradient.GradientStops.Select(stop => (stop.Offset, stop.Color));
        if (arranged.SequenceEqual(original))
        {
            return;
        }
        var updated = new LinearGradientBrush
        {
            StartPoint = gradient.StartPoint, EndPoint = gradient.EndPoint,
            Opacity = gradient.Opacity, SpreadMethod = gradient.SpreadMethod
        };
        foreach (var (offset, color) in arranged)
        {
            updated.GradientStops.Add(new GradientStop(color, offset));
        }
        view.SetCurrentValue(GradientColorPickerView.ValueProperty, updated);
    }
}

internal static class GalleryColorPickerInput
{
    internal static void Attach(AbstractColorPicker owner, Control presenter)
    {
        TopLevel? root = null;
        if (presenter is TemplatedControl templateOwner)
        {
            templateOwner.TemplateApplied += (_, args) =>
            {
                if (args.NameScope.Find<Control>("PART_ColorInput") is { } editor)
                {
                    editor.Width = double.NaN;
                    editor.HorizontalAlignment = HorizontalAlignment.Stretch;
                }
            };
        }
        presenter.PropertyChanged += (_, change) =>
        {
            if (change.Property == AbstractColorPickerView.FormatProperty)
            {
                owner.SetCurrentValue(AbstractColorPicker.FormatProperty, change.GetNewValue<ColorFormat>());
            }
        };
        presenter.AttachedToVisualTree += (_, _) =>
        {
            root = TopLevel.GetTopLevel(owner);
            root?.AddHandler(InputElement.KeyDownEvent, CloseOnEscape, RoutingStrategies.Tunnel, handledEventsToo: true);
        };
        presenter.DetachedFromVisualTree += (_, _) =>
        {
            root?.RemoveHandler(InputElement.KeyDownEvent, CloseOnEscape);
            root = null;
        };
        presenter.AddHandler(Avalonia.Controls.Button.ClickEvent, (_, args) =>
        {
            if (args.Source is Control { Name: "PART_ConfirmButton" or "PART_CancelButton" })
            {
                owner.Focus();
            }
        }, RoutingStrategies.Bubble, handledEventsToo: true);

        void CloseOnEscape(object? sender, KeyEventArgs args)
        {
            if (args.Key != Key.Escape || args.Source is not Visual input ||
                (!ReferenceEquals(input, owner) && !input.GetSelfAndVisualAncestors().Contains(presenter)) ||
                presenter.GetVisualDescendants().OfType<ComboBox>().Any(item => item.IsDropDownOpen))
            {
                return;
            }
            owner.ClosePicker();
            owner.Focus();
            args.Handled = true;
        }
    }
}
