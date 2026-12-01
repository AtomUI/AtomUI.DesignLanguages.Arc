using AtomUI.Desktop.Controls;
using AtomUI.Controls.Primitives;
using AtomUI.Icons.AntDesign;
using AtomUI.Toolkits.GalleryBase.Configuration;
using AtomUI.Toolkits.GalleryBase.Navigation;
using AtomUI.Toolkits.GalleryBase.Shell;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Layout;
using Button = AtomUI.Desktop.Controls.Button;
using ScrollViewer = AtomUI.Desktop.Controls.ScrollViewer;

namespace ThemeArcGallery;

internal sealed class ArcGalleryNavigation : UserControl, IGallerySidebarNavMenuHost, IDisposable
{
    private readonly Button _toggle;
    private readonly PathIcon _fold = new MenuFoldOutlined();
    private readonly PathIcon _unfold = new MenuUnfoldOutlined();
    private readonly GalleryWorkspaceViewModel _workspace;
    private readonly IReadOnlyList<NavMenuNode> _nodes;
    private readonly Dictionary<NavMenuNode, string> _groupLabels = new();
    private readonly IDisposable _state;

    internal ArcGalleryNavigation(GalleryBaseConfiguration configuration, GalleryWorkspaceViewModel workspace, Action<string> navigate)
    {
        _workspace = workspace;
        _toggle = new Button
        {
            Name = "NavigationCollapseButton", Width = 40, Height = 40, ButtonType = ButtonType.Text,
            HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center
        };
        SidebarNavMenu = new NavMenu
        {
            Name = "ShowCaseNavMenu", Mode = NavMenuMode.Inline, IsItemBackgroundEnabled = false,
            HorizontalAlignment = HorizontalAlignment.Stretch, Padding = new Avalonia.Thickness(0)
        };
        ScrollViewer.SetIsLiteMode(SidebarNavMenu, true);
        Avalonia.Controls.ScrollViewer.SetAllowAutoHide(SidebarNavMenu, true);
        var adapter = new GalleryNavigationMenuAdapter();
        _nodes = adapter.BuildNodes(configuration.NavigationNodes);
        foreach (var node in _nodes)
        {
            SidebarNavMenu.Items.Add(node);
            CollectLabels(node);
        }
        SidebarNavMenu.DefaultOpenPaths = adapter.BuildDefaultOpenPaths(configuration.DefaultOpenKeys);
        SidebarNavMenu.DefaultSelectedPath = new TreeNodePath(configuration.DefaultRoute.Value);
        SidebarNavMenu.NavMenuItemClick += (_, args) =>
        {
            if (args.NavMenuItem.ItemKey is { } key)
            {
                navigate(key.Value);
            }
        };
        _toggle.Click += (_, _) => SidebarNavMenu.IsInlineCollapsed = !SidebarNavMenu.IsInlineCollapsed;
        _state = SidebarNavMenu.GetObservable(NavMenu.IsInlineCollapsedProperty).Subscribe(_ => UpdateToggle());
        _workspace.PropertyChanged += OnWorkspaceChanged;
        Content = SidebarNavMenu;
        UpdateLanguage();
    }

    internal void Select(string slug)
    {
        if (FindNode(_nodes, slug) is { } node && !ReferenceEquals(SidebarNavMenu.SelectedItem, node))
        {
            SidebarNavMenu.SelectedItem = node;
        }
    }

    public NavMenu SidebarNavMenu { get; }

    public Control SidebarHeaderAction => _toggle;

    private void OnWorkspaceChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs args)
    {
        if (args.PropertyName is nameof(GalleryWorkspaceViewModel.IsZhCN) or nameof(GalleryWorkspaceViewModel.IsZhTW) or
            nameof(GalleryWorkspaceViewModel.IsPtBR) or nameof(GalleryWorkspaceViewModel.IsEnUS))
        {
            UpdateLanguage();
        }
    }

    private void UpdateLanguage()
    {
        foreach (var (node, label) in _groupLabels)
        {
            node.Header = GalleryShellText.Translate(_workspace, label);
        }
        UpdateToggle();
    }

    private void CollectLabels(NavMenuNode node)
    {
        if (node.Header is string label)
        {
            _groupLabels[node] = label;
        }
        foreach (var child in node.Children.OfType<NavMenuNode>())
        {
            CollectLabels(child);
        }
    }

    private void UpdateToggle()
    {
        var collapsed = SidebarNavMenu.IsInlineCollapsed;
        var label = GalleryShellText.Translate(_workspace, collapsed ? "Expand navigation" : "Collapse navigation");
        _toggle.Icon = collapsed ? _unfold : _fold;
        AutomationProperties.SetName(_toggle, label);
        AtomUI.Desktop.Controls.ToolTip.SetTip(_toggle, label);
    }

    private static NavMenuNode? FindNode(IEnumerable<NavMenuNode> nodes, string slug)
    {
        foreach (var node in nodes)
        {
            if (node.ItemKey?.Value == slug)
            {
                return node;
            }
            if (FindNode(node.Children.OfType<NavMenuNode>(), slug) is { } child)
            {
                return child;
            }
        }
        return null;
    }

    public void Dispose()
    {
        _workspace.PropertyChanged -= OnWorkspaceChanged;
        _state.Dispose();
    }
}
