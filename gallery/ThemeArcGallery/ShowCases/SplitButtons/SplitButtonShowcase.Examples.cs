using System.Windows.Input;
using AtomUI;
using AtomUI.Animations;
using AtomUI.DesignLanguages.Arc;
using AtomUI.Desktop.Controls;
using AtomUI.Icons.AntDesign;
using AtomUI.Theme.Resources;
using AtomUI.Toolkits.GalleryBase.Controls;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Primitives.PopupPositioning;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Threading;
using ThemeArcGallery.Features.Buttons;
using CheckBox = AtomUI.Desktop.Controls.CheckBox;
using Flyout = AtomUI.Desktop.Controls.Flyout;
using MenuFlyout = AtomUI.Desktop.Controls.MenuFlyout;
using MenuItem = AtomUI.Desktop.Controls.MenuItem;
using MenuSeparator = AtomUI.Desktop.Controls.MenuSeparator;
using NumericUpDown = AtomUI.Desktop.Controls.NumericUpDown;
using Segmented = AtomUI.Desktop.Controls.Segmented;
using SplitButton = AtomUI.Desktop.Controls.SplitButton;
using TextBlock = Avalonia.Controls.TextBlock;

namespace ThemeArcGallery.ShowCases.SplitButtons;

internal sealed partial class SplitButtonShowcase
{
    #region arc
    private static Control CreateArcExample(GalleryPreviewContext context)
    {
        const string address = "https://uiarc.dev/components/split-button";
        var split = ExampleButton("Copy page");
        split.Name = "ArcComparisonSplitButton";
        split.IsPrimaryButtonType = true;
        var presentation = new SplitButtonArcPreview(split);
        var alternative = new MenuItem { Header = "Copy title", Icon = new CopyOutlined() };
        var unavailable = new MenuItem { Header = "Copy selection", IsEnabled = false, Icon = new SelectOutlined() };
        var clear = new MenuItem { Header = "Clear copy status", IsDanger = true, Icon = new DeleteOutlined() };
        var flyout = new MenuFlyout { Items = { alternative, unavailable, new MenuSeparator(), clear } };
        split.Flyout = flyout;
        presentation.UseMenu(flyout);
        var feedback = ActionButtonShowcases.LiveStatus();
        var appearance = Choice("Appearance", new[] { "Primary", "Secondary" }, 0,
            value =>
            {
                split.IsPrimaryButtonType = value == "Primary";
                split.SizeType = split.IsPrimaryButtonType ? CustomizableSizeType.Middle : CustomizableSizeType.Small;
            });
        IDisposable? reset = null;
        var copying = false;

        split.Click += async (_, _) => await Copy(address);
        alternative.Click += async (_, _) => await Copy("Split button");
        clear.Click += (_, _) => Commit(false);
        split.DetachedFromVisualTree += (_, _) => reset?.Dispose();
        return Column(appearance, presentation.Stage, feedback);

        async Task Copy(string value)
        {
            if (copying)
            {
                return;
            }
            copying = true;
            try
            {
                var copied = await context.Services.CopyTextAsync(context.Window, value, context.Cancellation);
                if (!context.Cancellation.IsCancellationRequested)
                {
                    Commit(copied);
                    feedback.Text = copied ? null : "Clipboard unavailable";
                }
            }
            catch (OperationCanceledException) when (context.Cancellation.IsCancellationRequested)
            {
            }
            catch (Exception)
            {
                if (!context.Cancellation.IsCancellationRequested)
                {
                    Commit(false);
                    feedback.Text = "Clipboard unavailable";
                }
            }
            finally
            {
                copying = false;
            }
        }

        void Commit(bool copied)
        {
            reset?.Dispose();
            feedback.Text = null;
            presentation.ShowReceipt(copied);
            if (copied)
            {
                reset = DispatcherTimer.RunOnce(() => presentation.ShowReceipt(false), ArcMotionPresets.SplitButtonReceipt);
            }
        }
    }
    #endregion

    #region sizes
    private static Control CreateSizeExample()
    {
        return Column(Row(false), Row(true));

        static Control Row(bool primary)
        {
            var row = new WrapPanel();
            BindToken(row, WrapPanel.ItemSpacingProperty, SharedTokenKind.SpacingSM);
            BindToken(row, WrapPanel.LineSpacingProperty, SharedTokenKind.SpacingSM);
            foreach (var size in new[] { CustomizableSizeType.Small, CustomizableSizeType.Middle,
                         CustomizableSizeType.Large, CustomizableSizeType.Custom })
            {
                var button = ExampleButton(size.ToString());
                button.SizeType = size;
                button.IsPrimaryButtonType = primary;
                if (size == CustomizableSizeType.Custom)
                {
                    BindToken(button, HeightProperty, SharedTokenKind.ControlHeightLG);
                    BindToken(button, SplitButton.PaddingProperty, SharedTokenKind.PaddingXS);
                    BindToken(button, SplitButton.FontSizeProperty, SharedTokenKind.FontSizeLG);
                }
                row.Children.Add(button);
            }
            return row;
        }
    }
    #endregion

    #region states
    private static Control CreateStateExample()
    {
        var danger = ExampleButton("Discard draft");
        danger.IsDanger = true;
        var solid = ExampleButton("Discard copy");
        solid.IsDanger = true;
        solid.IsPrimaryButtonType = true;
        var disabled = ExampleButton("Unavailable");
        disabled.IsEnabled = false;
        var effectiveType = new TextBlock();
        solid.GetObservable(SplitButton.EffectiveButtonTypeProperty).Subscribe(type =>
            effectiveType.Text = $"Effective button type: {type}");
        return Column(danger, solid, disabled, effectiveType);
    }
    #endregion

    #region commands
    private Control CreateCommandExample()
    {
        var commandTarget = ExampleButton("Run command");
        commandTarget.Name = "CommandSplitButton";
        var result = ActionButtonShowcases.LiveStatus();
        var suppress = new CheckBox { Content = "Handle Click before Command" };
        var canRun = new CheckBox { Content = "Command can execute", IsChecked = true };
        var clicks = 0;
        var invocations = 0;
        var lastParameter = string.Empty;
        var command = new ExampleCommand(_ => canRun.IsChecked == true, parameter =>
        {
            invocations++;
            lastParameter = (string?)parameter ?? string.Empty;
            Report();
        });
        commandTarget.Command = command;
        // SplitButton restores its last hotkey during logical attachment. Set the showcase gesture after that step.
        commandTarget.Loaded += (_, _) => UpdateHotKey();
        ShowcaseHost.GetObservable(GalleryShowCaseHost.SelectedTabProperty).Subscribe(_ =>
        {
            if (commandTarget.IsLoaded)
                UpdateHotKey();
        });
        commandTarget.Click += (_, args) =>
        {
            clicks++;
            args.Handled = suppress.IsChecked == true;
            Report();
        };
        canRun.IsCheckedChanged += (_, _) => command.Invalidate();
        var parameter = Choice("Command parameter", new[] { "Draft", "Copy" }, 0,
            value => commandTarget.CommandParameter = value);
        Report();
        return Column(parameter, canRun, suppress, commandTarget,
            new TextBlock { Text = "F7 runs the command. Alt+Down and F4 open the menu." }, result);

        void Report() => result.Text = $"Click: {clicks} · Command: {invocations}" +
            (lastParameter.Length == 0 ? string.Empty : $" · {lastParameter}");

        void UpdateHotKey() => commandTarget.HotKey = ShowcaseHost.SelectedTab == GalleryShowCaseTab.Examples
            ? new KeyGesture(Key.F7)
            : null;
    }
    #endregion

    #region flyout
    private static Control CreateFlyoutExample()
    {
        var split = ExampleButton("Preview flyout");
        split.Name = "PlacementSplitButton";
        var gap = Number("Gap to flyout", null, value =>
        {
            if (value is { } gapValue)
                split.GutterToFlyout = gapValue;
            else
                split.ClearValue(SplitButton.GutterToFlyoutProperty);
        });
        var trigger = Choice("Trigger", Enum.GetValues<FlyoutTriggerType>(), 1, value => split.TriggerType = value);
        var enter = Number("Hover enter, ms", split.MouseEnterDelay, value =>
            split.MouseEnterDelay = (int)(value ?? SplitButton.MouseEnterDelayProperty.GetDefaultValue(typeof(SplitButton))));
        var leave = Number("Hover leave, ms", split.MouseLeaveDelay, value =>
            split.MouseLeaveDelay = (int)(value ?? SplitButton.MouseLeaveDelayProperty.GetDefaultValue(typeof(SplitButton))));
        var placement = Choice("Placement",
            new[] { PlacementMode.BottomEdgeAlignedRight, PlacementMode.Bottom, PlacementMode.Top,
                PlacementMode.Left, PlacementMode.Right, PlacementMode.AnchorAndGravity },
            0, value => split.Placement = value);
        var anchor = Choice("Anchor", new[] { PopupAnchor.Bottom, PopupAnchor.Top, PopupAnchor.Right },
            0, value => split.PlacementAnchor = value);
        var gravity = Choice("Gravity", new[] { PopupGravity.Bottom, PopupGravity.Top, PopupGravity.Right },
            0, value => split.PlacementGravity = value);
        var kind = Choice("Flyout content", new[] { "Menu", "Content", "None" }, 0, value =>
        {
            split.Flyout?.Hide();
            var flyout = value switch
            {
                "Menu" => ExampleMenu(),
                "Content" => new Flyout { Content = new TextBlock { Text = "Document actions" } },
                _ => null
            };
            if (flyout is not null)
            {
                flyout.IsLightDismissEnabled = split.TriggerType == FlyoutTriggerType.Click;
            }
            split.Flyout = flyout;
        });
        return Column(kind, trigger, Row(enter, leave), placement, Row(anchor, gravity), gap,
            Row(Toggle("Show popup arrow", false, value => split.IsArrowVisible = value),
                Toggle("Point at center", false, value => split.IsPointAtCenter = value)),
            Row(Toggle("Overlay popup", true, value => split.ShouldUseOverlayPopup = value),
                Toggle("Pin popup open", false, value => split.IsPopupPinnedOpen = value)), split);
    }
    #endregion

    #region motion
    private static Control CreateMotionExample()
    {
        var split = ExampleButton("Preview motion");
        split.Name = "MotionSplitButton";
        var motion = Toggle("Enable motion", true, value => split.IsMotionEnabled = value);
        var feedback = Toggle("Enable press feedback", true, value => split.IsInteractionEffectEnabled = value);
        var options = new[] { "Theme default", "Fade", "None" };
        var open = Choice("Open motion", options, 0, value =>
        {
            if (value == "Theme default")
                split.ClearValue(SplitButton.OpenMotionProperty);
            else
                split.OpenMotion = value == "Fade" ? new FadeInMotion { Duration = ArcMotionPresets.Fast } : null;
        });
        var close = Choice("Close motion", options, 0, value =>
        {
            if (value == "Theme default")
                split.ClearValue(SplitButton.CloseMotionProperty);
            else
                split.CloseMotion = value == "Fade" ? new FadeOutMotion { Duration = ArcMotionPresets.Fast } : null;
        });
        var preference = Choice("Motion preference", Enum.GetValues<ArcMotionMode>(), 0, value =>
        {
            ArcMotion.SetMode(split, value);
            split.Resources.MergedDictionaries.Clear();
            split.Resources.MergedDictionaries.Add(ArcMotion.CreateOverlayOverrides(value));
        });
        return Column(Row(motion, feedback), preference, Row(open, close), split);
    }
    #endregion

    private static SplitButton ExampleButton(string title)
    {
        return new SplitButton { Content = title, Flyout = ExampleMenu() };
    }

    private static MenuFlyout ExampleMenu() => new()
    {
        Items =
        {
            new MenuItem { Header = "Save a copy", Icon = new CopyOutlined() },
            new MenuItem { Header = "Export draft", Icon = new ExportOutlined() }
        }
    };

    private static StackPanel Column(params Control[] children)
    {
        var panel = new StackPanel();
        BindToken(panel, StackPanel.SpacingProperty, SharedTokenKind.SpacingSM);
        panel.Children.AddRange(children);
        return panel;
    }

    private static WrapPanel Row(params Control[] children)
    {
        var panel = new WrapPanel();
        BindToken(panel, WrapPanel.ItemSpacingProperty, SharedTokenKind.SpacingSM);
        BindToken(panel, WrapPanel.LineSpacingProperty, SharedTokenKind.SpacingXS);
        panel.Children.AddRange(children);
        return panel;
    }

    private static Control Choice<T>(string title, T[] values, int selected, Action<T> change)
    {
        var segmented = new Segmented
        {
            ItemsSource = values,
            SelectedIndex = selected,
            SizeType = CustomizableSizeType.Small,
            HorizontalAlignment = HorizontalAlignment.Left
        };
        AutomationProperties.SetName(segmented, title);
        segmented.SelectionChanged += (_, _) =>
        {
            if (segmented.SelectedItem is T value)
            {
                change(value);
            }
        };
        change(values[selected]);
        return Column(new TextBlock { Text = title }, segmented);
    }

    private static CheckBox Toggle(string text, bool selected, Action<bool> change)
    {
        var box = new CheckBox { Content = text, IsChecked = selected };
        box.IsCheckedChanged += (_, _) => change(box.IsChecked == true);
        return box;
    }

    private static Control Number(string title, double? value, Action<double?> change)
    {
        var number = new NumericUpDown
        {
            Minimum = 0, Value = (decimal?)value, Increment = 1, MinWidth = 140,
            SizeType = CustomizableSizeType.Small, HorizontalAlignment = HorizontalAlignment.Left,
            PlaceholderText = "Theme default"
        };
        AutomationProperties.SetName(number, title);
        number.ValueChanged += (_, _) => change((double?)number.Value);
        return Column(new TextBlock { Text = title }, number);
    }

    private static void BindToken(StyledElement element, AvaloniaProperty property, SharedTokenKind token) =>
        element.Bind(property, new DynamicResourceExtension(token));

    private sealed class ExampleCommand(Func<object?, bool> canExecute, Action<object?> execute) : ICommand
    {
        public event EventHandler? CanExecuteChanged;
        public bool CanExecute(object? parameter) => canExecute(parameter);
        public void Execute(object? parameter) => execute(parameter);
        internal void Invalidate() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}
