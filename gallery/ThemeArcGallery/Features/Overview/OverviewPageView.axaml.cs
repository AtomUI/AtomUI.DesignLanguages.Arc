using AtomUI.Icons.AntDesign;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.Media.Imaging;
using Button = AtomUI.Desktop.Controls.Button;

namespace ThemeArcGallery.Features.Overview;

internal sealed partial class OverviewPageView : UserControl
{
    private readonly Func<string, Task> _copy;
    private readonly Func<Uri, Task> _open;

    internal OverviewPageView(Bitmap banner, Control? search, Func<string, Task> copy, Func<Uri, Task> open)
    {
        InitializeComponent();
        _copy = copy;
        _open = open;
        BannerImage.Source = banner;
        SearchHost.Content = search;
        AtomUIVersionTag.Text = $"AtomUI {OverviewInstall.AtomUIVersion}";
        InstallTabs.SelectionChanged += (_, _) => UpdateCode();
        IncludeColorPicker.IsCheckedChanged += OnPackageChanged;
        IncludeDataGrid.IsCheckedChanged += OnPackageChanged;
        IncludeInter.IsCheckedChanged += OnPackageChanged;
        UpdateCode();
    }

    internal void UpdateLanguage(Func<string, string> label)
    {
        InstallHeading.Text = label("Install AtomUI Arc");
        InstallDescription.Text = label("Add the folder containing the Arc packages to your NuGet sources, then install Arc in your Avalonia desktop project.");
        DesktopCoreCheck.Content = label("Desktop (Core)");
        PackageManagerTab.Content = label("Package Manager");
        QuickStartTab.Content = label("Quick Start");
        CopyInstallButton.Content = label("Copy");
        LearningHeading.Text = label("Keep learning");
        LearningDescription.Text = label("Explore the AtomUI manual and API documentation.");
        var open = label("Open");
        LearningLinks.ItemsSource = new OverviewLearningLink[]
        {
            new(label("User Manual"), label("Learn the AtomUI project structure and how to get started."),
                new Uri("https://www.atomui.net/manual/AtomUIProgrammingBible/6.0"), new ReadOutlined(), open),
            new(label("API Documentation"), label("Look up AtomUI OSS types, members and versions."),
                new Uri("https://www.atomui.net/reference/AtomUIOSS/v6.0.1"), new ApiOutlined(), open)
        };
    }

    internal void UpdateServiceStatus(string? status)
    {
        InstallStatus.Text = status;
        InstallStatus.IsVisible = status is not null;
    }

    private void OnPackageChanged(object? sender, RoutedEventArgs e) => UpdateCode();

    private void UpdateCode()
    {
        if (InstallTabs.SelectedIndex >= 0)
        {
            InstallCode.Text = OverviewInstall.GetText((InstallFormat)InstallTabs.SelectedIndex,
                IncludeColorPicker.IsChecked == true, IncludeDataGrid.IsChecked == true, IncludeInter.IsChecked == true);
        }
    }

    private async void CopyInstallOnClick(object? sender, RoutedEventArgs e)
    {
        if (InstallCode.Text is { Length: > 0 } code)
        {
            await _copy(code);
        }
    }

    private async void OpenLearningLinkOnClick(object? sender, RoutedEventArgs e)
    {
        if (sender is Button { DataContext: OverviewLearningLink link })
        {
            await _open(link.Uri);
        }
    }

    private void OverviewContentOnSizeChanged(object? sender, SizeChangedEventArgs e)
    {
        var compact = e.NewSize.Width < 560;
        Grid.SetRow(InstallCode, compact ? 1 : 0);
        Grid.SetColumnSpan(InstallCode, compact ? 2 : 1);
        InstallCode.Margin = compact ? new Thickness(0, 8, 0, 0) : default;
        Grid.SetRow(SearchHost, compact ? 1 : 0);
        Grid.SetColumn(SearchHost, compact ? 0 : 1);
        SearchHost.Margin = compact ? new Thickness(0, 8, 0, 0) : new Thickness(12, 0, 0, 0);
    }

    private void LearningLinksOnSizeChanged(object? sender, SizeChangedEventArgs e)
    {
        if (LearningLinks.ItemsPanelRoot is UniformGrid grid)
        {
            grid.Columns = e.NewSize.Width >= 600 ? 2 : 1;
        }
    }
}

internal sealed record OverviewLearningLink(string Title, string Description, Uri Uri, PathIcon Icon, string OpenText);
