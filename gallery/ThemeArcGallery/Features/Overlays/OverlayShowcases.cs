using AtomUI;
using AtomUI.Desktop.Controls;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Button = AtomUI.Desktop.Controls.Button;
using DrawerPlacement = AtomUI.Desktop.Controls.DrawerPlacement;
using Flyout = AtomUI.Desktop.Controls.Flyout;
using ScrollViewer = AtomUI.Desktop.Controls.ScrollViewer;
using TextBlock = Avalonia.Controls.TextBlock;
using ToolTip = AtomUI.Desktop.Controls.ToolTip;

namespace ThemeArcGallery.Features.Overlays;

internal static class OverlayShowcases
{
    internal static Control Dialog(GalleryPreviewContext context)
    {
        var trigger = Trigger("Review changes");
        var finish = Trigger("Keep changes");
        var dialog = new Dialog
        {
            Title = "Review changes",
            DialogHostType = DialogHostType.Overlay,
            IsModal = true,
            IsMaskClosable = true,
            StandardButtons = DialogStandardButton.Cancel,
            EscapeStandardButton = DialogStandardButton.Cancel,
            PlacementTarget = trigger,
            OverlayScope = context.Window,
            HostWidth = 360,
            Content = Body("The draft has been updated.", finish)
        };
        trigger.Click += (_, _) => dialog.IsOpen = true;
        finish.Click += (_, _) => dialog.IsOpen = false;
        dialog.Opened += (_, _) => finish.Focus();
        dialog.Closed += (_, _) => trigger.Focus();
        return new Grid { Children = { trigger, dialog } };
    }

    internal static Control Drawer(GalleryPreviewContext context)
    {
        var trigger = Trigger("Open inspector");
        var close = Trigger("Close inspector");
        var body = Body("Settings for the selected draft.", close);
        var drawer = new Drawer
        {
            Title = "Draft inspector",
            Placement = DrawerPlacement.Right,
            DialogSize = new Dimension(328),
            OpenOn = context.Window,
            IsShowMask = true,
            IsShowCloseButton = true,
            IsCloseOnMaskClick = true,
            Content = body
        };
        trigger.Click += (_, _) => drawer.IsOpen = true;
        close.Click += (_, _) => drawer.IsOpen = false;
        drawer.Opened += (_, _) => close.Focus();
        drawer.Closed += (_, _) => trigger.Focus();
        body.KeyDown += (_, args) =>
        {
            if (args.Key == Key.Escape)
            {
                args.Handled = true;
                drawer.IsOpen = false;
            }
        };
        return new Grid { Children = { trigger, drawer } };
    }

    internal static Control Popover(GalleryPreviewContext _)
    {
        var anchor = Trigger("Draft details");
        anchor.HorizontalAlignment = HorizontalAlignment.Right;
        var close = Trigger("Done");
        var panel = Body("Last edited by the design team.", close);
        panel.MinWidth = 210;
        var flyout = new Flyout
        {
            Content = panel,
            RequestedPlacement = PlacementMode.Right,
            ShouldUseOverlayPopup = true
        };
        anchor.Flyout = flyout;
        flyout.Opened += (_, _) => close.Focus();
        close.Click += (_, _) => flyout.Hide();
        return anchor;
    }

    internal static Control Tooltip(GalleryPreviewContext _)
    {
        var row = new WrapPanel { ItemSpacing = 8 };
        foreach (var (label, hint) in new[] { ("Save", "Save draft"), ("Share", "Share draft") })
        {
            var control = Trigger(label);
            ToolTip.SetTip(control, hint);
            ToolTip.SetShowDelay(control, 500);
            ToolTip.SetBetweenShowDelay(control, 250);
            AutomationProperties.SetHelpText(control, hint);
            control.GotFocus += (_, args) =>
            {
                if (args.NavigationMethod is NavigationMethod.Tab or NavigationMethod.Directional)
                {
                    ToolTip.SetIsOpen(control, true);
                }
            };
            control.LostFocus += (_, _) => ToolTip.SetIsOpen(control, false);
            control.KeyDown += (_, args) =>
            {
                if (args.Key == Key.Escape && ToolTip.GetIsOpen(control))
                {
                    args.Handled = true;
                    ToolTip.SetIsOpen(control, false);
                }
                else if (args.Key == Key.F1)
                {
                    args.Handled = true;
                    ToolTip.SetIsOpen(control, true);
                }
            };
            row.Children.Add(control);
        }
        return row;
    }

    internal static Control HoverCard(GalleryPreviewContext _)
    {
        var anchor = Trigger("Design team");
        var details = Trigger("Pin team");
        var body = Body("Maintains the Arc component library.", details);
        body.MinWidth = 220;
        var flyout = new Flyout
        {
            Content = body,
            RequestedPlacement = PlacementMode.BottomEdgeAlignedLeft,
            ShouldUseOverlayPopup = true,
            ShowMode = FlyoutShowMode.Transient
        };
        anchor.Flyout = flyout;
        IDisposable? pending = null;
        anchor.PointerEntered += (_, args) =>
        {
            if (args.Pointer.Type == PointerType.Mouse)
            {
                pending?.Dispose();
                pending = DispatcherTimer.RunOnce(() =>
                {
                    if (anchor.IsAttachedToVisualTree() && !flyout.IsOpen)
                    {
                        flyout.ShowAt(anchor);
                    }
                }, TimeSpan.FromMilliseconds(500));
            }
        };
        anchor.PointerExited += (_, _) => ScheduleClose();
        body.PointerEntered += (_, _) => pending?.Dispose();
        body.PointerExited += (_, _) => ScheduleClose();
        anchor.GotFocus += (_, args) =>
        {
            if (args.NavigationMethod is NavigationMethod.Tab or NavigationMethod.Directional && !flyout.IsOpen)
            {
                pending?.Dispose();
                flyout.ShowAt(anchor);
            }
        };
        anchor.LostFocus += (_, _) => ScheduleClose();
        anchor.KeyDown += (_, args) =>
        {
            if (args.Key == Key.Escape && flyout.IsOpen)
            {
                args.Handled = true;
                flyout.Hide();
            }
        };
        anchor.DetachedFromVisualTree += (_, _) =>
        {
            pending?.Dispose();
            flyout.Hide();
        };
        flyout.Closed += (_, _) => pending?.Dispose();
        details.Click += (_, _) => details.Content = Equals(details.Content, "Pin team") ? "Unpin team" : "Pin team";
        return anchor;

        void ScheduleClose()
        {
            pending?.Dispose();
            if (flyout.IsOpen)
            {
                pending = DispatcherTimer.RunOnce(() =>
                {
                    if (!anchor.IsPointerOver && !body.IsPointerOver && !body.IsKeyboardFocusWithin)
                    {
                        flyout.Hide();
                    }
                }, TimeSpan.FromMilliseconds(160));
            }
        }
    }

    internal static Control BottomSheet(GalleryPreviewContext context)
    {
        var anchor = Trigger("Open activity");
        var handle = Trigger("Resize activity sheet");
        var close = Trigger("Close activity");
        AutomationProperties.SetHelpText(handle, "Drag vertically or press Up or Down to resize");
        var list = new StackPanel { Spacing = 12 };
        foreach (var item in Enumerable.Range(1, 24))
        {
            list.Children.Add(new TextBlock { Text = $"Draft activity {item}" });
        }
        var scroll = new ScrollViewer
        {
            Name = "ActivityScroll",
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            Content = list
        };
        var body = new Grid { RowDefinitions = new RowDefinitions("Auto,*"), RowSpacing = 10 };
        body.Children.Add(new WrapPanel { ItemSpacing = 8, Children = { handle, close } });
        body.Children.Add(scroll);
        Grid.SetRow(scroll, 1);
        var sheet = new Drawer
        {
            Title = "Draft activity",
            Placement = DrawerPlacement.Bottom,
            OpenOn = context.Window,
            IsShowMask = true,
            IsCloseOnMaskClick = true,
            Content = body
        };
        const double preview = .45;
        const double full = .92;
        var stop = preview;
        var fraction = preview;
        var origin = default(Point);
        IPointer? drag = null;
        SetHeight(preview);
        anchor.Click += (_, _) =>
        {
            Snap(preview);
            sheet.IsOpen = true;
        };
        close.Click += (_, _) => sheet.IsOpen = false;
        sheet.Opened += (_, _) => handle.Focus();
        sheet.Closed += (_, _) =>
        {
            Release();
            anchor.Focus();
        };
        sheet.DetachedFromVisualTree += (_, _) => Release();
        body.KeyDown += (_, args) =>
        {
            if (args.Key == Key.Escape)
            {
                args.Handled = true;
                sheet.IsOpen = false;
            }
            else if (handle.IsFocused && args.Key is Key.Up or Key.Down)
            {
                args.Handled = true;
                Snap(args.Key == Key.Up ? full : preview);
            }
        };
        handle.AddHandler(InputElement.PointerPressedEvent, (_, args) =>
        {
            if (drag is null && args.GetCurrentPoint(handle).Properties.IsLeftButtonPressed)
            {
                args.Handled = true;
                handle.Focus();
                origin = args.GetPosition(context.Window);
                drag = args.Pointer;
                drag.Capture(handle);
            }
        }, RoutingStrategies.Tunnel);
        handle.PointerMoved += (_, args) =>
        {
            if (ReferenceEquals(drag, args.Pointer))
            {
                var movement = origin.Y - args.GetPosition(context.Window).Y;
                SetHeight(Math.Clamp(stop + movement / Math.Max(1, context.Window.ClientSize.Height), .22, full));
                args.Handled = true;
            }
        };
        handle.AddHandler(InputElement.PointerReleasedEvent, (_, args) =>
        {
            if (!ReferenceEquals(drag, args.Pointer))
            {
                return;
            }
            args.Handled = true;
            Release();
            if (fraction < .28)
            {
                sheet.IsOpen = false;
                return;
            }
            Snap(fraction > (preview + full) / 2 ? full : preview);
        }, RoutingStrategies.Tunnel, handledEventsToo: true);
        handle.PointerCaptureLost += (_, args) =>
        {
            if (ReferenceEquals(drag, args.Pointer))
            {
                drag = null;
                Snap(stop);
            }
        };
        return new Grid { Children = { anchor, sheet } };

        void Release()
        {
            var previous = drag;
            drag = null;
            if (previous?.Captured == handle)
            {
                previous.Capture(null);
            }
        }

        void Snap(double target)
        {
            stop = target;
            SetHeight(target);
        }

        void SetHeight(double target)
        {
            fraction = target;
            sheet.DialogSize = new Dimension(target * 100, DimensionUnitType.Percentage);
        }
    }

    private static Button Trigger(string label) => new()
    {
        Content = label,
        Variant = ButtonVariant.Outlined,
        HorizontalAlignment = HorizontalAlignment.Left
    };

    private static StackPanel Body(string message, Button action) => new()
    {
        Spacing = 12,
        Children = { new TextBlock { Text = message, TextWrapping = Avalonia.Media.TextWrapping.Wrap }, action }
    };
}
