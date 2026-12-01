using System.Globalization;
using AtomUI;
using AtomUI.Desktop.Controls;
using AtomUI.Theme.Resources;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Media;
using Button = AtomUI.Desktop.Controls.Button;
using Expander = AtomUI.Desktop.Controls.Expander;
using TextBlock = Avalonia.Controls.TextBlock;
using ToggleSwitch = AtomUI.Desktop.Controls.ToggleSwitch;

namespace ThemeArcGallery.Features.WorkspaceBlocks;

internal static partial class WorkspaceBlocks
{
    private static readonly string[] s_plans = ["Starter", "Team", "Studio"];
    private static readonly decimal[] s_monthly = [12m, 24m, 42m];

    internal static Control Plans(GalleryPreviewContext _)
    {
        var yearly = new ToggleSwitch();
        AutomationProperties.SetName(yearly, "Use annual billing");
        var options = new Segmented { ItemsSource = s_plans, SelectedIndex = 1 };
        var selection = Status();
        var table = new Grid
        {
            Width = 493, ColumnDefinitions = new ColumnDefinitions("124,*,*,*"),
            RowDefinitions = new RowDefinitions("Auto,Auto,Auto,Auto,Auto")
        };
        var highlight = new Border { CornerRadius = new CornerRadius(9), IsHitTestVisible = false };
        highlight.Bind(Border.BackgroundProperty, new DynamicResourceExtension(SharedTokenKind.ColorFillSecondary));
        Grid.SetRowSpan(highlight, 5);
        table.Children.Add(highlight);
        var costs = new TextBlock[s_plans.Length];
        Add("Monthly cost", 1, 0);
        Add("Reviewers", 2, 0);
        Add("Projects", 3, 0);
        Add("Export", 4, 0);
        for (var index = 0; index < s_plans.Length; index++)
        {
            Add(s_plans[index], 0, index + 1, strong: true);
            costs[index] = Add(string.Empty, 1, index + 1, strong: true);
            Add(new[] { "2", "8", "Unlimited" }[index], 2, index + 1);
            Add(new[] { "3", "12", "Unlimited" }[index], 3, index + 1);
            Add(new[] { "Markdown", "HTML + Markdown", "All formats" }[index], 4, index + 1);
        }
        yearly.GetObservable(ToggleSwitch.IsCheckedProperty).Subscribe(_ => Refresh());
        options.SelectionChanged += (_, _) => Refresh();
        Refresh();
        return Column(Row(new TextBlock { Text = "Annual billing", VerticalAlignment = VerticalAlignment.Center }, yearly),
            options, table, selection);

        TextBlock Add(string label, int row, int column, bool strong = false)
        {
            var text = new TextBlock
            {
                Text = label, Margin = new Thickness(8, 7), TextWrapping = TextWrapping.Wrap,
                FontWeight = strong ? FontWeight.SemiBold : FontWeight.Normal
            };
            Grid.SetRow(text, row);
            Grid.SetColumn(text, column);
            table.Children.Add(text);
            return text;
        }

        void Refresh()
        {
            var annual = yearly.IsChecked == true;
            for (var index = 0; index < costs.Length; index++)
            {
                costs[index].Text = Price(annual ? s_monthly[index] * .8m : s_monthly[index]);
            }
            if (options.SelectedIndex is >= 0 and < 3)
            {
                var index = options.SelectedIndex;
                Grid.SetColumn(highlight, index + 1);
                var charge = annual ? $"{Price(s_monthly[index] * .8m * 12)} billed yearly" : $"{costs[index].Text} billed monthly";
                selection.Text = $"{s_plans[index]} selected · {charge}";
                AutomationProperties.SetName(highlight, $"{s_plans[index]} comparison column");
            }
        }
    }

    internal static Control Changelog(GalleryPreviewContext context)
    {
        var filter = new Segmented { ItemsSource = new[] { "All changes", "Features", "Fixes" }, SelectedIndex = 0 };
        var list = new StackPanel { Spacing = 8, Width = 470 };
        var receipt = Status();
        var releases = new[]
        {
            new Revision("1.3", "December 2026", "Features", "Added review charts with keyboard probes."),
            new Revision("1.2.1", "November 2026", "Fixes", "Corrected focus restoration after closing an inspector."),
            new Revision("1.2", "November 2026", "Features", "Added a workspace review queue."),
            new Revision("1.1.1", "October 2026", "Fixes", "Kept the selected draft after a filter reset.")
        };
        var state = releases.ToDictionary(release => release.Version, release => new Expander
        {
            Header = $"Version {release.Version} · {release.Category}", Content = Summary(release)
        });
        filter.SelectionChanged += (_, _) => Refresh();
        Refresh();
        return Column(filter, list, receipt);

        Control Summary(Revision release)
        {
            var copy = Command($"Copy version {release.Version}");
            copy.Click += async (_, _) =>
            {
                try
                {
                    var copied = await context.Services.CopyTextAsync(context.Window,
                        $"Version {release.Version}\n{release.Month}\n{release.Description}", context.Cancellation);
                    if (!context.Cancellation.IsCancellationRequested)
                    {
                        receipt.Text = copied ? $"Copied version {release.Version}" : "Clipboard unavailable";
                    }
                }
                catch (OperationCanceledException) when (context.Cancellation.IsCancellationRequested)
                {
                }
            };
            return Column(new TextBlock { Text = release.Description, TextWrapping = TextWrapping.Wrap }, copy);
        }

        void Refresh()
        {
            list.Children.Clear();
            var category = filter.SelectedItem as string;
            foreach (var month in releases.Where(release => category is null or "All changes" || release.Category == category)
                         .GroupBy(release => release.Month))
            {
                list.Children.Add(new TextBlock { Text = month.Key, FontWeight = FontWeight.SemiBold });
                foreach (var release in month)
                {
                    list.Children.Add(state[release.Version]);
                }
            }
            receipt.Text = null;
        }
    }

    private static string Price(decimal value) => value.ToString("C2", CultureInfo.GetCultureInfo("en-US"));

    private static Button Command(string caption) => new() { Content = caption, HorizontalAlignment = HorizontalAlignment.Left };

    private static WrapPanel Row(params Control[] children)
    {
        var row = new WrapPanel { ItemSpacing = 9 };
        row.Children.AddRange(children);
        return row;
    }

    private static StackPanel Column(params Control[] children)
    {
        var column = new StackPanel { Spacing = 9, HorizontalAlignment = HorizontalAlignment.Left };
        column.Children.AddRange(children);
        return column;
    }

    private static TextBlock Status()
    {
        var text = new TextBlock();
        AutomationProperties.SetLiveSetting(text, AutomationLiveSetting.Polite);
        return text;
    }

    private sealed record Revision(string Version, string Month, string Category, string Description);
}
