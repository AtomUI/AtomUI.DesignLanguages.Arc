using AtomUI;
using AtomUI.Controls;
using AtomUI.Controls.Themes.Arc;
using AtomUI.DesignLanguages.Arc;
using AtomUI.Desktop.Controls;
using AtomUI.Desktop.Controls.DesignTokens;
using AtomUI.Theme;
using AtomUI.Theme.Configuration;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Resources;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.VisualTree;
using Xunit;
using Button = AtomUI.Desktop.Controls.Button;
using Card = AtomUI.Desktop.Controls.Card;
using ComboBox = AtomUI.Desktop.Controls.ComboBox;
using ScrollViewer = AtomUI.Desktop.Controls.ScrollViewer;
using ToggleSwitch = AtomUI.Desktop.Controls.ToggleSwitch;
using TreeView = AtomUI.Desktop.Controls.TreeView;

namespace ThemeArcGallery.Tests;

public sealed class ArcDesktopActivationTests
{
    [AvaloniaFact]
    public void DesktopStartupLoadsTheArcValuePackagesAndDefaultTemplates()
    {
        VerifyAppearance(ThemeAppearance.Light, "#0B0B0B");
        VerifyAppearance(ThemeAppearance.Dark, "#F2F2F2");
    }

    private static void VerifyAppearance(ThemeAppearance appearance, string actionFill)
    {
        var manager = Application.Current!.GetThemeManager()!;
        Assert.Equal(ArcLanguage.LanguageId, manager.CurrentTheme?.Language);

        var save = new Button
        {
            Content = "Save draft", Width = 144, Icon = ArcIcons.Add(),
            Color = ButtonColor.Default, Variant = ButtonVariant.Solid
        };
        var menu = new IconButton { Icon = ArcIcons.MenuChevron() };
        var title = new WindowTitleBarButton { Icon = ArcIcons.Copy() };
        var avatar = new Avatar { Text = "AS" };
        var editor = new LineEdit();
        var rootEditor = new LineEdit();
        var select = new ComboBox { ItemsSource = new[] { "One", "Two" }, SelectedIndex = 1, Width = 140 };
        var chooser = new ToggleSwitch { IsChecked = true };
        var tree = new TreeView();
        var scroll = new ScrollViewer { Content = tree, Height = 120 };
        var card = new Card { Content = "Drafts" };
        var skeleton = new Skeleton();
        var toolbar = new StackPanel { Orientation = Avalonia.Layout.Orientation.Horizontal };
        toolbar.Children.Add(save);
        toolbar.Children.Add(menu);
        toolbar.Children.Add(title);
        toolbar.Children.Add(avatar);
        var content = new StackPanel
        {
            Children = { toolbar, editor, select, chooser, scroll, card, skeleton }
        };
        var scope = new ThemeConfigProvider
        {
            Config = new ThemeConfigBuilder().WithLanguage(ArcLanguage.LanguageId)
                .WithAppearance(appearance)
                .WithToken(nameof(DesignToken.ColorPrimary), ArcAccents.GetSeed(ArcAccent.Violet).ToString())
                .WithToken(nameof(DesignToken.EnableMotion), "false")
                .Build(),
            Child = content
        };
        using var host = new ArcTestWindow(new StackPanel { Children = { scope, rootEditor } }, 1,
            new AtomUI.Desktop.Controls.Window());

        foreach (var control in new Avalonia.Controls.Primitives.TemplatedControl[]
                 { save, menu, title, avatar, editor, select, chooser, tree, scroll, card, skeleton })
        {
            Assert.NotNull(control.Template);
            Assert.NotEmpty(control.GetVisualChildren());
        }

        var buttonTokens = ControlTokenAccessor.Capture(save);
        Assert.Equal(14d, buttonTokens.GetOwn<double, ButtonTokenKind>(ButtonTokenKind.ContentFontSize));
        Assert.Equal(8d, buttonTokens.GetOwn<Thickness, ButtonTokenKind>(ButtonTokenKind.IconMargin).Right);
        Assert.Equal(Color.Parse(actionFill), buttonTokens.GetEffectiveGlobal<Color>(SharedTokenKind.ColorBgSolid));
        Assert.Equal(144d, save.Bounds.Width);
        Assert.Equal(Color.Parse(actionFill), Assert.IsAssignableFrom<ISolidColorBrush>(save.Background).Color);
        Assert.NotNull(menu.Icon?.GetVisualParent());
        Assert.Equal(typeof(IconButton), menu.StyleKey);
        Assert.Equal(typeof(WindowTitleBarButton), title.StyleKey);
        Assert.Equal(36d, avatar.Bounds.Width);

        var editorTokens = ControlTokenAccessor.Capture(editor);
        Assert.True(string.IsNullOrEmpty(editor.Text));
        Assert.Equal(11d, editorTokens.GetEffectiveGlobal<Thickness>(SharedTokenKind.InputPadding).Left);
        var violet = appearance == ThemeAppearance.Dark ? "#A78BFF" : "#7747FF";
        Assert.Equal(Color.Parse(violet), editorTokens.GetEffectiveGlobal<Color>(SharedTokenKind.ColorPrimary));
        Assert.NotEqual(Color.Parse(violet), ControlTokenAccessor.Capture(rootEditor)
            .GetEffectiveGlobal<Color>(SharedTokenKind.ColorPrimary));
        editor.Status = InputControlStatus.Error;
        host.FlushLayout();
        Assert.Equal(InputControlStatus.Error, editor.Status);
        Assert.NotEqual(editorTokens.GetEffectiveGlobal<Color>(SharedTokenKind.ColorBorder),
            editorTokens.GetEffectiveGlobal<Color>(SharedTokenKind.ColorErrorBorder));
        editor.IsEnabled = false;
        host.FlushLayout();
        Assert.False(editor.IsEffectivelyEnabled);
        Assert.NotEqual(editorTokens.GetEffectiveGlobal<Color>(SharedTokenKind.ColorText),
            editorTokens.GetEffectiveGlobal<Color>(SharedTokenKind.ColorTextDisabled));

        var chooserTokens = ControlTokenAccessor.Capture(chooser);
        var track = appearance == ThemeAppearance.Dark ? "#8A66FF" : "#7747FF";
        Assert.Equal(Color.Parse(track), chooserTokens.GetOwn<Color, ToggleSwitchTokenKind>(
            ToggleSwitchTokenKind.TrackCheckedBg));
        Assert.Equal("Two", select.SelectedItem);
        select.IsDropDownOpen = true;
        host.FlushLayout();
        Assert.True(select.IsDropDownOpen);
        select.IsDropDownOpen = false;
        host.FlushLayout();

        var treeTokens = ControlTokenAccessor.Capture(tree);
        Assert.Equal(36d, treeTokens.GetOwn<double, TreeViewTokenKind>(TreeViewTokenKind.HeaderHeight));
        Assert.Equal(8d, treeTokens.GetOwn<Thickness, TreeViewTokenKind>(TreeViewTokenKind.TreeItemHeaderPadding).Left);
        Assert.NotEqual(treeTokens.GetOwn<Color, TreeViewTokenKind>(TreeViewTokenKind.NodeHoverBg),
            treeTokens.GetOwn<Color, TreeViewTokenKind>(TreeViewTokenKind.NodeSelectedBg));
        var scrollTokens = ControlTokenAccessor.Capture(scroll);
        Assert.Equal(7d, scrollTokens.GetOwn<double, ScrollViewerTokenKind>(ScrollViewerTokenKind.NormalModeThumbThickness));
        var titleTokens = ControlTokenAccessor.Capture(title);
        Assert.Equal(2d, titleTokens.GetEffectiveGlobal<double>(SharedTokenKind.LineWidthFocus));
        Assert.InRange(titleTokens.GetEffectiveGlobal<Color>(SharedTokenKind.ColorBgMask).A, (byte)100, (byte)155);
        var cardTokens = ControlTokenAccessor.Capture(card);
        Assert.Equal(new CornerRadius(26), cardTokens.GetEffectiveGlobal<CornerRadius>(SharedTokenKind.BorderRadiusLG));
        var skeletonTokens = ControlTokenAccessor.Capture(skeleton);
        Assert.False(skeletonTokens.GetEffectiveGlobal<bool>(SharedTokenKind.EnableMotion));
        Assert.Equal(TimeSpan.FromMilliseconds(1800), skeletonTokens.GetOwn<TimeSpan, SkeletonTokenKind>(
            SkeletonTokenKind.LoadingMotionDuration));

        var invocations = 0;
        save.Click += (_, _) => invocations++;
        Assert.True(save.Focus());
        host.PressKey(PhysicalKey.Enter);
        Assert.Equal(1, invocations);
    }
}
