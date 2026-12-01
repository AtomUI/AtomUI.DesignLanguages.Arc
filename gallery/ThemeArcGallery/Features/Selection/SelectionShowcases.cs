using AtomUI.DesignLanguages.Arc;
using AtomUI.Controls.Utils;
using AtomUI.Desktop.Controls;
using AtomUI.Desktop.Controls.Themes.Arc;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Layout;
using Button = AtomUI.Desktop.Controls.Button;
using TextBlock = Avalonia.Controls.TextBlock;

namespace ThemeArcGallery.Features.Selection;

internal static class SelectionShowcases
{
    private static readonly string[] ProjectNames = ["Atlas", "Beacon", "Cedar", "Delta"];

    internal static Control Single(GalleryPreviewContext _)
    {
        var control = Pick("Choose project", ProjectNames);
        var status = Status();
        control.SelectionChanged += (_, _) => status.Text = control.SelectedOption?.Header is { } selected
            ? $"Project · {selected}" : null;
        return Column(control, status);
    }

    internal static Control Searchable(GalleryPreviewContext _)
    {
        var auto = new AutoCompleteSearchEdit
        {
            PlaceholderText = "Search projects", Width = 250, IsAllowClear = true,
            OptionsSource = ProjectNames.Select(project => new AutoCompleteOption { Header = project, Content = project })
        };
        var status = Status();
        AutomationProperties.SetName(auto, "Search projects");
        auto.GetObservable(AbstractAutoComplete.FilterValueProperty).Subscribe(query =>
        {
            status.Text = !string.IsNullOrWhiteSpace(query) &&
                !ProjectNames.Any(item => item.Contains(query, StringComparison.OrdinalIgnoreCase)) ? "No matching projects" : null;
        });
        auto.ValueChanged += (_, args) =>
        {
            if (ProjectNames.Any(project => project == args.Value))
            {
                status.Text = $"Project · {args.Value}";
            }
        };
        return Column(auto, status);
    }

    internal static Control Multiple(GalleryPreviewContext _)
    {
        var control = Pick("Choose reviewers", ["Ada", "Morgan", "Theo", "Remy"]);
        control.Mode = SelectMode.Multiple;
        control.IsAllowClear = true;
        control.IsResponsiveTagMode = true;
        control.MaxTagCount = 2;
        var status = Status();
        control.SelectionChanged += (_, _) =>
        {
            var selected = control.SelectedOptions?.Select(item => item.Header?.ToString()).ToArray() ?? [];
            status.Text = selected.Length == 0 ? "No reviewers selected" : string.Join(", ", selected);
        };
        return Column(control, status);
    }

    internal static Control Morph(GalleryPreviewContext _)
    {
        var control = Pick("Choose density", ["Compact", "Comfortable", "Spacious"]);
        control.IsFilterEnabled = true;
        control.Filter = ValueFilterFactory.BuildFilter(ValueFilterMode.Contains);
        var (open, close) = ArcMotion.CreateSelectMorph();
        control.GetObservable(ArcMotion.ModeProperty).Subscribe(mode =>
        {
            if (mode == ArcMotionMode.Standard)
            {
                control.OpenMotion = open;
                control.CloseMotion = close;
            }
            else
            {
                control.ClearValue(AbstractSelect.OpenMotionProperty);
                control.ClearValue(AbstractSelect.CloseMotionProperty);
            }
        });
        var status = Status();
        control.SelectionChanged += (_, _) => status.Text = control.SelectedOption?.Header is { } selected
            ? $"Density · {selected}" : null;
        return Column(control, status);
    }

    internal static Control Chips(GalleryPreviewContext _)
    {
        var status = Status();
        var filters = new[] { "Design", "Review", "Release", "Archived" }
            .Select(label => new CheckableTag { Content = label, VerticalAlignment = VerticalAlignment.Center }).ToArray();
        filters[^1].IsVisible = false;
        var more = new Button { Content = "More filters" };
        more.Click += (_, _) =>
        {
            filters[^1].IsVisible = !filters[^1].IsVisible;
            more.Content = filters[^1].IsVisible ? "Fewer filters" : "More filters";
        };
        foreach (var filter in filters)
        {
            filter.GetObservable(CheckableTag.IsCheckedProperty).Subscribe(_ =>
            {
                var names = filters.Where(item => item.IsChecked == true).Select(item => item.Content?.ToString()).ToArray();
                status.Text = names.Length == 0 ? "All drafts" : string.Join(" + ", names);
            });
        }
        var group = ArcCommandGroup.Create(filters.Cast<Control>().Append(more).ToArray());
        group.HorizontalAlignment = HorizontalAlignment.Left;
        AutomationProperties.SetName(group, "Draft filters");
        return Column(group, status);
    }

    private static Select Pick(string name, string[] values)
    {
        var control = new Select { PlaceholderText = name, Width = 245, IsDefaultActiveFirstOption = true };
        foreach (var value in values)
        {
            control.Options.Add(new SelectOption { Header = value, Content = value });
        }
        AutomationProperties.SetName(control, name);
        return control;
    }

    private static TextBlock Status()
    {
        var status = new TextBlock();
        AutomationProperties.SetLiveSetting(status, AutomationLiveSetting.Polite);
        return status;
    }

    private static StackPanel Column(params Control[] controls)
    {
        var panel = new StackPanel { Spacing = 9, HorizontalAlignment = HorizontalAlignment.Left };
        panel.Children.AddRange(controls);
        return panel;
    }
}
