using AtomUI.Theme.Resources;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls.Themes.Arc;

/// <summary>Builds a desktop command toolbar with shared hover and keyboard focus feedback.</summary>
public static class ArcCommandGroup
{
    /// <summary>Places the supplied desktop controls in one wrapping, keyboard-navigable command group.</summary>
    public static Control Create(params Control[] commands) => Create(Orientation.Horizontal, commands);

    /// <summary>Creates a row or column of commands with navigation along its main axis.</summary>
    public static Control Create(Orientation orientation, params Control[] commands)
    {
        ArgumentNullException.ThrowIfNull(commands);
        var items = commands.ToArray();
        var overlay = new Canvas();
        var row = new WrapPanel { Orientation = orientation, ItemSpacing = 2, LineSpacing = 2 };
        var grid = new Grid { Children = { overlay, row } };
        var highlightVisual = new Border { CornerRadius = new CornerRadius(16) };
        highlightVisual.Bind(Border.BackgroundProperty, new DynamicResourceExtension(SharedTokenKind.ColorFillSecondary));
        ArcButtonGroupHighlight? highlight = null;
        grid.AttachedToVisualTree += (_, _) =>
        {
            highlight = new ArcButtonGroupHighlight(overlay, highlightVisual);
            foreach (var command in items)
            {
                command.PointerEntered += OnPointerEntered;
                command.GotFocus += OnGotFocus;
                command.LostFocus += OnLostFocus;
            }
        };
        grid.DetachedFromVisualTree += (_, _) =>
        {
            foreach (var command in items)
            {
                command.PointerEntered -= OnPointerEntered;
                command.GotFocus -= OnGotFocus;
                command.LostFocus -= OnLostFocus;
            }
            highlight?.Dispose();
            highlight = null;
        };
        grid.PointerExited += (_, _) => highlight?.SetTarget(items.FirstOrDefault(command => command.IsKeyboardFocusWithin));
        grid.AddHandler(InputElement.KeyDownEvent, (_, args) => Navigate(items, orientation, args), RoutingStrategies.Bubble);
        foreach (var command in items)
        {
            row.Children.Add(command);
        }

        var frame = new Border
        {
            Padding = new Thickness(3),
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(18),
            Child = grid
        };
        frame.Bind(Border.BorderBrushProperty, new DynamicResourceExtension(SharedTokenKind.ColorBorder));
        return frame;

        void OnPointerEntered(object? sender, PointerEventArgs e) => highlight?.SetTarget((Control?)sender);

        void OnGotFocus(object? sender, FocusChangedEventArgs e) => highlight?.SetTarget((Control?)sender);

        void OnLostFocus(object? sender, RoutedEventArgs e) =>
            highlight?.SetTarget(items.FirstOrDefault(item => item.IsPointerOver));
    }

    private static void Navigate(Control[] commands, Orientation orientation, KeyEventArgs args)
    {
        var previous = orientation == Orientation.Horizontal ? Key.Left : Key.Up;
        var nextKey = orientation == Orientation.Horizontal ? Key.Right : Key.Down;
        if (args.Handled || (args.Key != previous && args.Key != nextKey && args.Key is not (Key.Home or Key.End)))
        {
            return;
        }
        var current = Array.FindIndex(commands, item => item.IsKeyboardFocusWithin);
        if (current < 0)
        {
            return;
        }

        var step = args.Key == previous || args.Key == Key.End ? -1 : 1;
        current = args.Key switch { Key.Home => -1, Key.End => commands.Length, _ => current };
        for (var offset = 1; offset < commands.Length; offset++)
        {
            var next = (current + step * offset + commands.Length) % commands.Length;
            var target = commands[next];
            if (target.IsEffectivelyVisible && target.IsEffectivelyEnabled && FocusCommand(target))
            {
                args.Handled = true;
                return;
            }
        }
    }

    private static bool FocusCommand(Control target) =>
        target.Focus(NavigationMethod.Directional) ||
        target.GetVisualDescendants().OfType<Button>().FirstOrDefault(button =>
            button.Classes.Contains("semantic-primary"))?.Focus(NavigationMethod.Directional) == true;
}
