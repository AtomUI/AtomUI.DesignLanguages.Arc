using System.ComponentModel;
using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme;
using AtomUI.Toolkits.GalleryBase.Shell;
using Avalonia.Media;
using Menu = AtomUI.Desktop.Controls.Menu;
using MenuItem = AtomUI.Desktop.Controls.MenuItem;
using MenuItemToggleType = Avalonia.Controls.MenuItemToggleType;
using MenuSeparator = AtomUI.Desktop.Controls.MenuSeparator;

namespace ThemeArcGallery;

internal sealed class GalleryWindowMenu : IDisposable
{
    private readonly GalleryWorkspaceViewModel _workspace;
    private readonly MenuItem _design = Branch("Design Language");
    private readonly MenuItem _brand = Branch("Brand Color");
    private readonly MenuItem _neutral = Branch("Neutral Color");
    private readonly MenuItem _themes = Branch("Other Themes");
    private readonly MenuItem _light;
    private readonly MenuItem _dark;
    private readonly MenuItem _system;
    private readonly MenuItem _simplified;
    private readonly MenuItem _traditional;
    private readonly MenuItem _english;
    private readonly MenuItem _portuguese;

    internal GalleryWindowMenu(GalleryWindow window, GalleryWorkspaceViewModel workspace)
    {
        _workspace = workspace;
        _light = Radio("Light Mode", "ThemeAppearance", () => workspace.SetAppearanceModeCommand.Execute(ThemePreference.Light).Subscribe());
        _dark = Radio("Dark Mode", "ThemeAppearance", () => workspace.SetAppearanceModeCommand.Execute(ThemePreference.Dark).Subscribe());
        _system = Radio("Follow System", "ThemeAppearance", () => workspace.SetAppearanceModeCommand.Execute(ThemePreference.System).Subscribe());
        _simplified = Radio("简体中文", "Language", () => workspace.SwitchToZhCNCommand.Execute().Subscribe());
        _traditional = Radio("繁體中文", "Language", () => workspace.SwitchToZhTWCommand.Execute().Subscribe());
        _english = Radio("English", "Language", () => workspace.SwitchToEnUSCommand.Execute().Subscribe());
        _portuguese = Radio("Português (Brasil)", "Language", () => workspace.SwitchToPtBRCommand.Execute().Subscribe());

        var effect = Check("Enable interaction feedback", true,
            enabled => workspace.ToggleWaveSpiritCommand.Execute(enabled).Subscribe());
        var motion = Check("Enable Motion", true, enabled =>
        {
            if (!enabled)
            {
                effect.IsChecked = false;
            }
            window.SetMotionMode(enabled ? ArcMotionMode.Standard : ArcMotionMode.Off);
            workspace.ToggleMotionCommand.Execute(enabled).Subscribe();
        });
        effect.Click += (_, _) =>
        {
            if (effect.IsChecked)
            {
                motion.IsChecked = true;
                window.SetMotionMode(ArcMotionMode.Standard);
            }
        };

        Menu = new Menu
        {
            Name = "WorkspaceTitleBarMenu",
            Items =
            {
                Branch("Settings", Branch("Window Options",
                    Check("Enable FullScreen", window.IsFullScreenCaptionButtonVisible, value => window.IsFullScreenCaptionButtonVisible = value),
                    Check("Enable Pin", window.IsPinCaptionButtonVisible, value => window.IsPinCaptionButtonVisible = value),
                    Check("Enable Minimize", window.IsMinimizeCaptionButtonVisible, value => window.IsMinimizeCaptionButtonVisible = value),
                    Check("Enable Maximize", window.IsMaximizeCaptionButtonVisible, value => window.IsMaximizeCaptionButtonVisible = value),
                    Check("Enable Move", window.IsMoveEnabled, value => window.IsMoveEnabled = value),
                    Check("Enable Resize", window.CanResize, value => window.CanResize = value))),
                Branch("Theme", _design, _brand, _neutral, new MenuSeparator(),
                    Branch("Appearance", _light, _dark, _system),
                    Check("Compact Mode", false, value => workspace.ToggleCompactModeCommand.Execute(value).Subscribe()),
                    _themes, motion, effect),
                Branch("Language", _simplified, _traditional, _english, _portuguese)
            }
        };
        _workspace.PropertyChanged += HandleWorkspaceChanged;
        RefreshAppearance();
        RefreshPalette();
        RefreshMenuLabels(Menu.Items.OfType<MenuItem>());
    }

    internal Menu Menu { get; }

    private void HandleWorkspaceChanged(object? sender, PropertyChangedEventArgs args)
    {
        RefreshAppearance();
        if (args.PropertyName is nameof(GalleryWorkspaceViewModel.AvailableThemes) or
            nameof(GalleryWorkspaceViewModel.CurrentThemeId) or nameof(GalleryWorkspaceViewModel.CurrentDesignLanguage) or
            nameof(GalleryWorkspaceViewModel.BrandColor) or nameof(GalleryWorkspaceViewModel.NeutralColor))
        {
            RefreshPalette();
        }
        if (args.PropertyName is nameof(GalleryWorkspaceViewModel.IsZhCN) or nameof(GalleryWorkspaceViewModel.IsZhTW) or
            nameof(GalleryWorkspaceViewModel.IsPtBR) or nameof(GalleryWorkspaceViewModel.IsEnUS))
        {
            RefreshMenuLabels(Menu.Items.OfType<MenuItem>());
        }
    }

    private void RefreshAppearance()
    {
        _light.IsChecked = _workspace.IsLightAppearanceMode;
        _dark.IsChecked = _workspace.IsDarkAppearanceMode;
        _system.IsChecked = _workspace.IsSystemAppearanceMode;
        _simplified.IsChecked = _workspace.IsZhCN;
        _traditional.IsChecked = _workspace.IsZhTW;
        _english.IsChecked = _workspace.IsEnUS;
        _portuguese.IsChecked = _workspace.IsPtBR;
    }

    private void RefreshPalette()
    {
        _design.Items.Clear();
        foreach (var language in _workspace.DesignLanguages)
        {
            var item = Radio(language, "DesignLanguages", () => _workspace.SwitchDesignLanguageCommand.Execute(language).Subscribe());
            item.IsChecked = language == _workspace.CurrentDesignLanguage;
            _design.Items.Add(item);
        }

        _themes.Items.Clear();
        foreach (var theme in _workspace.AvailableThemes.Where(item => !item.IsLanguageDefault))
        {
            var item = Radio(theme.Name, "AdditionalThemes", () => _workspace.SwitchThemeCommand.Execute(theme.Id).Subscribe());
            item.IsChecked = theme.Id == _workspace.CurrentThemeId;
            _themes.Items.Add(item);
        }
        _themes.IsVisible = _themes.Items.Count != 0;

        PopulateColors(_brand, _workspace.CanChooseBrandColor, _workspace.BrandColor,
            [("Default", null), ("Blue", Color.Parse("#1677FF")), ("Green", Color.Parse("#389E63")), ("Purple", Color.Parse("#722ED1"))],
            color => _workspace.SetBrandColorCommand.Execute(color).Subscribe());
        PopulateColors(_neutral, _workspace.CanChooseNeutralColor, _workspace.NeutralColor,
            [("Default", null), ("Neutral", Color.Parse("#737373")), ("Stone", Color.Parse("#78716C")), ("Slate", Color.Parse("#64748B"))],
            color => _workspace.SetNeutralColorCommand.Execute(color).Subscribe());
    }

    private static void PopulateColors(MenuItem parent, bool adjustable, Color? selected,
        (string Name, Color? Color)[] choices, Action<Color?> apply)
    {
        parent.IsVisible = adjustable;
        parent.Items.Clear();
        if (adjustable)
        {
            foreach (var option in choices)
            {
                var item = Radio(option.Name, (string)parent.Header!, () => apply(option.Color));
                item.IsChecked = selected == option.Color;
                parent.Items.Add(item);
            }
        }
    }

    private static MenuItem Branch(string text, params object[] children)
    {
        var item = new MenuItem { Header = text, Tag = text };
        foreach (var child in children)
        {
            item.Items.Add(child);
        }
        return item;
    }

    private static MenuItem Radio(string text, string group, Action action)
    {
        var item = new MenuItem { Header = text, Tag = text, GroupName = group, ToggleType = MenuItemToggleType.Radio };
        item.Click += (_, _) => action();
        return item;
    }

    private static MenuItem Check(string text, bool initial, Action<bool> action)
    {
        var item = new MenuItem { Header = text, Tag = text, IsChecked = initial, ToggleType = MenuItemToggleType.CheckBox };
        item.Click += (_, _) => action(item.IsChecked);
        return item;
    }

    private void RefreshMenuLabels(IEnumerable<MenuItem> items)
    {
        foreach (var item in items)
        {
            if (item.Tag is string key)
            {
                item.Header = GalleryShellText.Translate(_workspace, key);
            }
            RefreshMenuLabels(item.Items.OfType<MenuItem>());
        }
    }

    public void Dispose() => _workspace.PropertyChanged -= HandleWorkspaceChanged;
}
