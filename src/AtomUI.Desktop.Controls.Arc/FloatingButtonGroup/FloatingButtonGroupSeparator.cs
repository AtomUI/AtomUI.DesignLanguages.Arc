using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;

namespace AtomUI.Desktop.Controls.Arc;

/// <summary>Separates adjacent clusters of floating toolbar actions.</summary>
public sealed class FloatingButtonGroupSeparator : TemplatedControl
{
    #region 内部属性定义

    internal static readonly StyledProperty<Orientation> TrayOrientationProperty =
        AvaloniaProperty.Register<FloatingButtonGroupSeparator, Orientation>(nameof(TrayOrientation));

    internal static readonly StyledProperty<double> LineLengthProperty =
        AvaloniaProperty.Register<FloatingButtonGroupSeparator, double>(nameof(LineLength));

    internal Orientation TrayOrientation
    {
        get => GetValue(TrayOrientationProperty);
        set => SetValue(TrayOrientationProperty, value);
    }

    internal double LineLength
    {
        get => GetValue(LineLengthProperty);
        set => SetValue(LineLengthProperty, value);
    }

    #endregion

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer() => new SeparatorAutomationPeer(this);

    private sealed class SeparatorAutomationPeer(FloatingButtonGroupSeparator separator) : ControlAutomationPeer(separator)
    {
        protected override AutomationControlType GetAutomationControlTypeCore() => AutomationControlType.Separator;
    }
}
