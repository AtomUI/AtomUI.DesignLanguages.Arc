using AtomUI.Controls.Arc.DesignTokens;
using AtomUI.Theme.DesignTokens;
using Avalonia;

namespace AtomUI.Desktop.Controls.Arc;

/// <summary>Desktop action button tokens, including its content geometry and width-dependent press feedback.</summary>
[ControlDesignToken]
public sealed partial class ActionButtonToken : AbstractActionButtonToken
{
    /// <summary>Space between the border and the button contents.</summary>
    public partial Thickness ContentPadding { get; set; }

    /// <summary>Thickness of the button frame.</summary>
    public partial Thickness FrameBorderThickness { get; set; }

    /// <summary>Minimum height of the label slot while its text changes.</summary>
    public partial double LabelMinHeight { get; set; }

    /// <summary>Scale applied when pressing a button wider than <see cref="WidePressThreshold" />.</summary>
    public partial double WidePressScale { get; set; }

    /// <summary>Width above which the press uses <see cref="WidePressScale" />.</summary>
    public partial double WidePressThreshold { get; set; }
}
