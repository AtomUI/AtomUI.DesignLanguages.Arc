using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Resources;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.TextFormatting;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls.Themes.Arc;

/// <summary>Wraps text to the available width and offers expansion only when it exceeds the initial lines.</summary>
public static class ArcExpandableText
{
    public static Control Create(string value, int collapsedLines = 3)
    {
        ArgumentNullException.ThrowIfNull(value);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(collapsedLines);
        var text = new Avalonia.Controls.TextBlock
        {
            Text = value, TextWrapping = TextWrapping.Wrap, TextTrimming = TextTrimming.CharacterEllipsis,
            MaxLines = collapsedLines
        };
        var viewport = new Border { Child = text, ClipToBounds = true };
        var toggle = new Button
        {
            Content = "Read more", Variant = ButtonVariant.Outlined,
            HorizontalAlignment = HorizontalAlignment.Left, IsVisible = false
        };
        var group = new StackPanel { Spacing = 8, Children = { viewport, toggle } };
        var standard = new Transitions
        {
            new DoubleTransition
            {
                Property = Layoutable.HeightProperty, Duration = ArcMotionPresets.MorphVisualDuration,
                Easing = ArcMotionPresets.CssSpring
            }
        };
        var expanded = false;
        var measuredWidth = double.NaN;
        IDisposable? settle = null;
        viewport.GetObservable(Visual.BoundsProperty).Subscribe(bounds =>
        {
            if (bounds.Width > 0 && bounds.Width != measuredWidth)
            {
                measuredWidth = bounds.Width;
                UpdateOverflow();
            }
        });
        text.GetObservable(Avalonia.Controls.TextBlock.FontSizeProperty).Subscribe(_ => UpdateOverflow());
        group.GetObservable(ArcMotion.ModeProperty).Subscribe(_ =>
        {
            if (!AllowsMovement())
            {
                Settle();
            }
        });
        group.DetachedFromVisualTree += (_, _) => Settle();
        toggle.Click += (_, _) =>
        {
            var previous = viewport.Bounds.Height;
            expanded = !expanded;
            text.MaxLines = expanded ? 0 : collapsedLines;
            toggle.Content = expanded ? "Show less" : "Read more";
            AutomationProperties.SetName(toggle, (string)toggle.Content);
            Settle();
            if (!AllowsMovement() || previous <= 0 || viewport.Bounds.Width <= 0)
            {
                return;
            }
            text.Measure(new Size(viewport.Bounds.Width, double.PositiveInfinity));
            viewport.Height = previous;
            viewport.Transitions = standard;
            viewport.Height = text.DesiredSize.Height;
            settle = DispatcherTimer.RunOnce(Settle, ArcMotionPresets.MorphVisualDuration);
        };
        return group;

        void UpdateOverflow()
        {
            if (viewport.Bounds.Width <= 0)
            {
                return;
            }
            using var layout = new TextLayout(value,
                new Typeface(text.FontFamily, text.FontStyle, text.FontWeight, text.FontStretch), text.FontSize,
                text.Foreground, textWrapping: TextWrapping.Wrap, maxWidth: viewport.Bounds.Width);
            toggle.IsVisible = layout.TextLines.Count > collapsedLines;
            if (!toggle.IsVisible && expanded)
            {
                expanded = false;
                text.MaxLines = collapsedLines;
                toggle.Content = "Read more";
                AutomationProperties.SetName(toggle, "Read more");
                Settle();
            }
        }

        void Settle()
        {
            settle?.Dispose();
            settle = null;
            viewport.Transitions = null;
            viewport.ClearValue(Layoutable.HeightProperty);
        }

        bool AllowsMovement()
        {
            var enabled = !group.TryFindResource(SharedTokenKind.EnableMotion, group.ActualThemeVariant, out var value)
                          || value is not false;
            return group.IsAttachedToVisualTree() && ArcMotion.ResolveMode(group, enabled) == ArcMotionMode.Standard;
        }
    }
}
