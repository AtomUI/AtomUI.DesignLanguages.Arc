using AtomUI;
using AtomUI.Controls;
using AtomUI.Controls.Data;
using AtomUI.Desktop.Controls;
using AtomUI.Icons.AntDesign;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Button = AtomUI.Desktop.Controls.Button;
using ComboBox = AtomUI.Desktop.Controls.ComboBox;
using GroupBox = AtomUI.Desktop.Controls.GroupBox;
using ListView = AtomUI.Desktop.Controls.ListView;
using Separator = AtomUI.Desktop.Controls.Separator;
using SplitView = AtomUI.Desktop.Controls.SplitView;
using TextBlock = Avalonia.Controls.TextBlock;

namespace ThemeArcGallery.Features.Documentation;

internal static class DesktopRoleShowcases
{
    internal static IReadOnlyList<Type> LayoutTypes { get; } =
        [typeof(FloatButton), typeof(Space), typeof(CompactSpace), typeof(Collapse), typeof(GroupBox),
            typeof(ListView), typeof(Separator), typeof(SplitView)];

    internal static IReadOnlyList<Type> SelectionTypes { get; } =
        [typeof(ComboBox), typeof(Cascader), typeof(TreeSelect), typeof(DateViewer), typeof(ListTransfer)];

    internal static IReadOnlyList<Type> FeedbackTypes { get; } =
        [typeof(MessageBox), typeof(PopupConfirm), typeof(Tour), typeof(Result), typeof(Spin)];

    internal static IReadOnlyList<Type> ContentTypes { get; } =
        [typeof(Descriptions), typeof(ImagePreviewer), typeof(MarqueeLabel), typeof(QRCode), typeof(BorderBeam)];

    internal static Control Layout(GalleryPreviewContext _)
    {
        var floatAction = new FloatButton
        {
            Icon = new ArrowUpOutlined(), HorizontalAlignment = HorizontalAlignment.Right
        };
        AutomationProperties.SetName(floatAction, "Float action");
        var floatState = Text("Run the floating action");
        floatAction.Click += (_, _) => floatState.Text = "Floating action invoked";
        var gap = new Space { Children = { Command("First command"), Command("Second command") } };
        var compact = new CompactSpace { Children = { Command("Keep"), Command("Move") } };
        var collapse = new Collapse();
        collapse.Items.Add(new CollapseItem { Header = "Draft rules", Content = Text("Use concise headings.") });
        collapse.Items.Add(new CollapseItem { Header = "Review rules", Content = Text("Check links and keyboard actions.") });
        var grouped = new GroupBox
        {
            HeaderTitle = "Review settings", Content = new AtomUI.Desktop.Controls.CheckBox { Content = "Require approval" }
        };
        var view = new ListView
        {
            Height = 157, Width = 340, IsSelectable = true,
            ItemsSource = ListItems("Outline", "Copy", "Layout", "Proof")
        };
        var split = new SplitView
        {
            Width = 405, Height = 128, OpenPaneLength = 130, DisplayMode = SplitViewDisplayMode.Inline,
            Pane = Text("Draft navigation"), Content = Text("Main draft"), IsPaneOpen = true
        };
        var showPane = Command("Toggle navigation pane");
        showPane.Click += (_, _) => split.IsPaneOpen = !split.IsPaneOpen;
        return Column(
            Section("FloatButton", new Grid { Width = 340, Children = { floatState, floatAction } }),
            Section("Space and CompactSpace", Column(gap, compact)),
            Section("Collapse", collapse),
            Section("GroupBox", grouped),
            Section("ListView", view),
            Section("Separator", Column(Text("Draft"), new Separator { Width = 335 }, Text("Review"))),
            Section("SplitView", Column(showPane, split)));
    }

    internal static Control Selection(GalleryPreviewContext _)
    {
        var choices = new ComboBox { Width = 235, ItemsSource = new[] { "Ada", "Morgan", "Theo" }, SelectedIndex = 0 };
        var branch = new CascaderOption { Header = "Editorial", Value = "editorial" };
        branch.Children.Add(new CascaderOption { Header = "Drafts", Value = "drafts" });
        branch.Children.Add(new CascaderOption { Header = "Reviews", Value = "reviews" });
        var cascade = new Cascader { Width = 270, OptionsSource = new[] { branch } };
        var folder = new TreeItemNode
        {
            Header = "Workspace",
            Children = { new TreeItemNode { Header = "Outline" }, new TreeItemNode { Header = "Release notes" } }
        };
        var tree = new TreeSelect { Width = 270, ItemsSource = new[] { folder }, IsDefaultExpandAll = true };
        var date = new DateViewer { Width = 350, DisplayDate = new DateTime(2026, 12, 1), ShowHeader = true };
        var chosenDate = Text("Choose a review date");
        date.GetObservable(DateViewer.ValueProperty).Subscribe(value =>
            chosenDate.Text = value is { } selected ? $"Review date · {selected:yyyy-MM-dd}" : "Choose a review date");
        var transfer = new ListTransfer
        {
            Width = 430, SourceTitle = "Available", TargetTitle = "Selected",
            ItemsSource = ListItems("Ada", "Morgan", "Theo", "Remy")
        };
        return Column(Section("ComboBox", choices), Section("Cascader", cascade), Section("TreeSelect", tree),
            Section("DateViewer", Column(date, chosenDate)), Section("ListTransfer", transfer));
    }

    internal static Control Feedback(GalleryPreviewContext context)
    {
        var messageTrigger = Command("Show the message box");
        var message = new MessageBox
        {
            Title = "Review notice", Content = Text("The draft is ready to check."),
            DialogHostType = DialogHostType.Overlay, PlacementTarget = messageTrigger, OverlayScope = context.Window,
            HostWidth = 340
        };
        var notice = Text(string.Empty);
        messageTrigger.Click += (_, _) => message.IsOpen = true;
        message.Confirmed += (_, _) => notice.Text = "Message acknowledged";
        var confirmOutput = Text(string.Empty);
        var confirm = new PopupConfirm
        {
            Content = Command("Confirm assignment"), Title = "Assign the draft?",
            ConfirmContent = "Ada will receive the review."
        };
        confirm.Confirmed += (_, _) => confirmOutput.Text = "Review assigned";
        confirm.Cancelled += (_, _) => confirmOutput.Text = "Assignment cancelled";
        var first = Command("Draft");
        var second = Command("Review");
        var start = Command("Start tour");
        var tour = new Tour
        {
            StepsSource =
            [
                new TourStepOption { Target = first, Title = "Draft", Description = "Open the document here." },
                new TourStepOption { Target = second, Title = "Review", Description = "Check the required approvals." }
            ]
        };
        start.Click += (_, _) => tour.IsOpen = true;
        var result = new Result { Status = ResultStatus.Success, Header = "Review complete", SubHeader = "The demo is ready." };
        var change = Command("Toggle result status");
        change.Click += (_, _) =>
        {
            var success = result.Status == ResultStatus.Success;
            result.Status = success ? ResultStatus.Warning : ResultStatus.Success;
            result.Header = success ? "Review pending" : "Review complete";
        };
        var spinner = new Spin { IsSpinning = false, Content = Text("Reviewing the draft") };
        var spin = Command("Toggle loading");
        spin.Click += (_, _) => spinner.IsSpinning = !spinner.IsSpinning;
        return Column(
            Section("MessageBox", Column(new Grid { Children = { messageTrigger, message } }, notice)),
            Section("PopupConfirm", Column(confirm, confirmOutput)),
            Section("Tour", Column(start, Row(first, second), tour)),
            Section("Result", Column(result, change)),
            Section("Spin", Column(spinner, spin)));
    }

    internal static Control Content(GalleryPreviewContext _)
    {
        var descriptions = new Descriptions
        {
            Header = "Draft details", IsBordered = true, Width = 410,
            Items =
            {
                new DescriptionItem { Label = "Title", Content = "Release notes" },
                new DescriptionItem { Label = "Owner", Content = "Ada" }
            }
        };
        var edit = new LineEdit { Width = 320, Text = "https://example.com/review" };
        var qr = new QRCode { Width = 150, Height = 150 };
        edit.GetObservable(LineEdit.TextProperty).Subscribe(text => qr.Value = text ?? string.Empty);
        var marquee = new MarqueeLabel
        {
            Width = 265, Text = "The full review summary can be read by pausing the text.", IsPausedOnPointerOver = true
        };
        var preview = new ImagePreviewer
        {
            Width = 355, Height = 120, IsShowCoverMask = true,
            ItemsSource = [new ImagePreviewItem(ImageSource.Parse("avares://ThemeArcGallery/Assets/arc-banner.webp"))
            {
                Title = "Arc Gallery banner"
            }]
        };
        var beam = new BorderBeam { Width = 315, Height = 63, Content = Text("Draft highlight"), IsMotionEnabled = false };
        var toggle = Command("Toggle border motion");
        toggle.Click += (_, _) => beam.IsMotionEnabled = !beam.IsMotionEnabled;
        return Column(
            Section("Descriptions", descriptions),
            Section("ImagePreviewer", preview),
            Section("MarqueeLabel", marquee),
            Section("QRCode", Column(edit, qr)),
            Section("BorderBeam", Column(beam, toggle)));
    }

    private static ListItemData[] ListItems(params string[] values) =>
        values.Select(value => new ListItemData { Content = value, ItemKey = value }).ToArray();

    private static Control Section(string title, Control content)
    {
        var panel = new StackPanel { Spacing = 7, Margin = new Thickness(0, 0, 0, 7) };
        panel.Children.Add(new TextBlock { Text = title, FontWeight = FontWeight.SemiBold, FontSize = 17 });
        panel.Children.Add(content);
        return panel;
    }

    private static Button Command(string caption) => new() { Content = caption, HorizontalAlignment = HorizontalAlignment.Left };

    private static TextBlock Text(string content) => new() { Text = content, TextWrapping = TextWrapping.Wrap };

    private static StackPanel Column(params Control[] children)
    {
        var panel = new StackPanel { Spacing = 10, HorizontalAlignment = HorizontalAlignment.Left };
        panel.Children.AddRange(children);
        return panel;
    }

    private static WrapPanel Row(params Control[] controls)
    {
        var panel = new WrapPanel { ItemSpacing = 8 };
        panel.Children.AddRange(controls);
        return panel;
    }
}
