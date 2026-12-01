using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Resources;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using Slider = AtomUI.Desktop.Controls.Slider;
using ScrollViewer = AtomUI.Desktop.Controls.ScrollViewer;
using TextBlock = Avalonia.Controls.TextBlock;

namespace ThemeArcGallery.Features.Sliders;

internal static class SliderShowcases
{
    internal static Control Standard(GalleryPreviewContext _)
    {
        var one = SliderFor("Opacity", 45);
        var range = SliderFor("Review window", 0);
        range.IsRangeMode = true;
        range.RangeValues = [25, 70];
        var value = Status();
        var bounds = Status();
        one.GetObservable(Slider.ValueProperty).Subscribe(number => value.Text = $"Opacity · {number:0}%");
        range.GetObservable(Slider.RangeValuesProperty).Subscribe(numbers =>
        {
            if (numbers is { Count: 2 })
            {
                bounds.Text = $"Review window · {numbers[0]:0}–{numbers[1]:0}";
            }
        });
        return Column(one, value, range, bounds);
    }

    internal static Control Elastic(GalleryPreviewContext _)
    {
        var slider = SliderFor("Elastic volume", 55);
        var transform = new ScaleTransform(1, 1);
        slider.RenderTransform = transform;
        var target = new Grid { Width = slider.Width, Background = Brushes.Transparent, Children = { slider } };
        slider.HorizontalAlignment = HorizontalAlignment.Stretch;
        var stretch = new Transitions
        {
            new DoubleTransition
            {
                Property = ScaleTransform.ScaleXProperty, Duration = ArcMotionPresets.SnappyVisualDuration,
                Easing = ArcMotionPresets.CssSpring
            }
        };
        IPointer? active = null;
        target.AddHandler(InputElement.PointerPressedEvent, (_, args) =>
        {
            if (args.GetCurrentPoint(target).Properties.IsLeftButtonPressed)
            {
                active = args.Pointer;
                transform.Transitions = null;
                transform.ScaleX = 1;
            }
        }, RoutingStrategies.Tunnel, handledEventsToo: true);
        target.AddHandler(InputElement.PointerMovedEvent, (_, args) =>
        {
            if (!ReferenceEquals(active, args.Pointer) || ArcMotion.GetMode(target) != ArcMotionMode.Standard)
            {
                return;
            }
            var x = args.GetPosition(target).X;
            var width = target.Bounds.Width;
            var distance = Math.Max(-x, x - width);
            if (distance <= 0 || width <= 0)
            {
                transform.ScaleX = 1;
                return;
            }
            slider.RenderTransformOrigin = new RelativePoint(x < 0 ? 1 : 0, .5, RelativeUnit.Relative);
            transform.ScaleX = 1 + .22 * distance / (75 + distance);
        }, RoutingStrategies.Bubble, handledEventsToo: true);
        target.AddHandler(InputElement.PointerReleasedEvent, (_, args) =>
        {
            if (ReferenceEquals(active, args.Pointer))
            {
                active = null;
                Rest(animate: true);
            }
        }, RoutingStrategies.Bubble, handledEventsToo: true);
        target.AddHandler(InputElement.PointerCaptureLostEvent, (_, args) =>
        {
            if (ReferenceEquals(active, args.Pointer))
            {
                active = null;
                Rest(animate: true);
            }
        }, RoutingStrategies.Bubble, handledEventsToo: true);
        target.DetachedFromVisualTree += (_, _) => Rest(animate: false);
        target.GetObservable(ArcMotion.ModeProperty).Subscribe(mode =>
        {
            if (mode != ArcMotionMode.Standard)
            {
                Rest(animate: false);
            }
        });
        var status = Status();
        slider.GetObservable(Slider.ValueProperty).Subscribe(value => status.Text = $"Volume · {value:0}%");
        return Column(target, status);

        void Rest(bool animate)
        {
            transform.Transitions = animate && ArcMotion.GetMode(target) == ArcMotionMode.Standard ? stretch : null;
            transform.ScaleX = 1;
        }
    }

    internal static Control Histogram(GalleryPreviewContext _)
    {
        const int capacity = 20;
        var source = new[] { 5, 9, 14, 24, 31, 45, 52, 64, 76, 80, 69, 61, 58, 42, 34, 26, 21, 14, 9, 4 };
        var panel = new Grid { Width = 330, Height = 89 };
        var bars = Enumerable.Range(0, capacity).Select(index => new Border
        {
            Name = $"ReviewBucket{index:D2}", Height = source[index], CornerRadius = new CornerRadius(2, 2, 0, 0),
            Margin = new Thickness(1.5, 0), VerticalAlignment = VerticalAlignment.Bottom, IsHitTestVisible = false
        }).ToArray();
        for (var index = 0; index < capacity; index++)
        {
            panel.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
            Grid.SetColumn(bars[index], index);
            panel.Children.Add(bars[index]);
        }
        var slider = SliderFor("Review score range", 0);
        slider.IsRangeMode = true;
        slider.RangeValues = [25, 70];
        var status = Status();
        slider.GetObservable(Slider.RangeValuesProperty).Subscribe(_ => Refresh());
        panel.ResourcesChanged += (_, _) => Refresh();
        return Column(panel, slider, status);

        void Refresh()
        {
            if (slider.RangeValues is not { Count: 2 } range)
            {
                return;
            }
            var accent = Brush(panel, SharedTokenKind.ColorText, Brushes.Black);
            var muted = Brush(panel, SharedTokenKind.ColorFillSecondary, Brushes.LightGray);
            for (var index = 0; index < bars.Length; index++)
            {
                var center = (index + .5) * (100d / capacity);
                var included = center >= range[0] && center <= range[1];
                bars[index].Classes.Set("in-range", included);
                bars[index].Background = included ? accent : muted;
            }
            status.Text = $"Scores · {range[0]:0}–{range[1]:0}";
        }
    }

    internal static Control Ruler(GalleryPreviewContext _)
    {
        const double spacing = 12;
        const double width = 330;
        const int maximum = 40;
        var viewport = new ScrollViewer
        {
            Name = "RulerScroll", Width = width, Height = 56, Focusable = true,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Hidden,
            VerticalScrollBarVisibility = ScrollBarVisibility.Disabled
        };
        AutomationProperties.SetName(viewport, "Font size ruler");
        var strip = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness((width - spacing) / 2, 0) };
        for (var index = 0; index <= maximum; index++)
        {
            var major = index % 5 == 0;
            var tick = new Border { Width = 1, Height = major ? 18 : 9, Background = Brushes.Gray };
            var column = new StackPanel { Width = spacing, Spacing = 3 };
            column.Children.Add(tick);
            if (major)
            {
                column.Children.Add(new TextBlock
                {
                    Text = index.ToString(), FontSize = 9, HorizontalAlignment = HorizontalAlignment.Center,
                    IsHitTestVisible = false
                });
            }
            strip.Children.Add(column);
        }
        viewport.Content = strip;
        var pointer = new Border { Width = 2, Height = 27, IsHitTestVisible = false, VerticalAlignment = VerticalAlignment.Top };
        pointer.Background = Brushes.DodgerBlue;
        var surface = new Grid { Width = width, Background = Brushes.Transparent, Children = { viewport, pointer } };
        var status = Status();
        IPointer? owner = null;
        double start = 0;
        double initialOffset = 0;
        viewport.GetObservable(ScrollViewer.OffsetProperty).Subscribe(_ => status.Text = $"Font size · {Current()}");
        viewport.AttachedToVisualTree += (_, _) => Dispatcher.UIThread.Post(() => Commit(12), DispatcherPriority.Loaded);
        surface.AddHandler(InputElement.PointerPressedEvent, (_, args) =>
        {
            if (owner is null && args.GetCurrentPoint(surface).Properties.IsLeftButtonPressed)
            {
                owner = args.Pointer;
                start = args.GetPosition(surface).X;
                initialOffset = viewport.Offset.X;
                owner.Capture(surface);
                viewport.Focus();
                args.Handled = true;
            }
        }, RoutingStrategies.Tunnel);
        surface.PointerMoved += (_, args) =>
        {
            if (ReferenceEquals(owner, args.Pointer))
            {
                viewport.Offset = new Vector(Math.Clamp(initialOffset + start - args.GetPosition(surface).X, 0, maximum * spacing), 0);
            }
        };
        surface.AddHandler(InputElement.PointerReleasedEvent, (_, args) =>
        {
            if (ReferenceEquals(owner, args.Pointer))
            {
                owner = null;
                args.Pointer.Capture(null);
                Commit(Current());
                args.Handled = true;
            }
        }, RoutingStrategies.Tunnel, handledEventsToo: true);
        surface.PointerCaptureLost += (_, args) =>
        {
            if (ReferenceEquals(owner, args.Pointer))
            {
                owner = null;
                Commit(Current());
            }
        };
        viewport.AddHandler(InputElement.KeyDownEvent, (_, args) =>
        {
            if (args.Key is Key.Right or Key.Left)
            {
                Commit(Current() + (args.Key == Key.Right ? 1 : -1));
                args.Handled = true;
            }
        }, RoutingStrategies.Tunnel);
        return Column(surface, status);

        int Current() => Math.Clamp((int)Math.Round(viewport.Offset.X / spacing, MidpointRounding.AwayFromZero), 0, maximum);
        void Commit(int value) => viewport.Offset = new Vector(Math.Clamp(value, 0, maximum) * spacing, 0);
    }

    private static Slider SliderFor(string name, double value)
    {
        var slider = new Slider
        {
            Width = 330, Minimum = 0, Maximum = 100, Value = value,
            IsSnapToTickEnabled = true, TickFrequency = 5, SmallChange = 5, LargeChange = 10
        };
        AutomationProperties.SetName(slider, name);
        return slider;
    }

    private static IBrush Brush(Control target, object key, IBrush fallback) =>
        target.TryFindResource(key, target.ActualThemeVariant, out var value) ? value as IBrush ?? fallback : fallback;

    private static TextBlock Status()
    {
        var status = new TextBlock();
        AutomationProperties.SetLiveSetting(status, AutomationLiveSetting.Polite);
        return status;
    }

    private static StackPanel Column(params Control[] controls)
    {
        var panel = new StackPanel { Spacing = 12, HorizontalAlignment = HorizontalAlignment.Left };
        panel.Children.AddRange(controls);
        return panel;
    }
}
