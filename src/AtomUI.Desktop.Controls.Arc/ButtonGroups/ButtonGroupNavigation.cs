using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Arc;

internal static class ButtonGroupNavigation
{
    internal static Control? FindNext(
        IEnumerable<Control> actions, Control current, Key key, Orientation orientation, FlowDirection flowDirection)
    {
        var forward = flowDirection == FlowDirection.RightToLeft ? -1 : 1;
        var step = key switch
        {
            Key.Home or Key.End => 1,
            Key.Up when orientation == Orientation.Vertical => -1,
            Key.Down when orientation == Orientation.Vertical => 1,
            Key.Left when orientation == Orientation.Horizontal => -forward,
            Key.Right when orientation == Orientation.Horizontal => forward,
            _ => 0
        };
        if (step == 0)
        {
            return null;
        }

        var items = actions.ToList();
        if (items.Count == 0)
        {
            return null;
        }
        return key switch
        {
            Key.Home => items[0],
            Key.End => items[^1],
            _ => items[(items.IndexOf(current) + step + items.Count) % items.Count]
        };
    }
}
