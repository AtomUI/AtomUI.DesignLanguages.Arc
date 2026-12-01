using System.Globalization;
using AtomUI.Controls;
using AtomUI.Desktop.Controls;
using AtomUI.Theme.Resources;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Layout;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Media;
using ThemeArcGallery.Features.Accounts;
using Button = AtomUI.Desktop.Controls.Button;
using Expander = AtomUI.Desktop.Controls.Expander;
using TextBlock = Avalonia.Controls.TextBlock;

namespace ThemeArcGallery.Features.Support;

internal static partial class SupportShowcases
{
    internal static Control Faq(GalleryPreviewContext _)
    {
        var topics = new[] { "Workspace", "Review", "Publishing" };
        var selector = Variants(topics);
        var search = new SearchEdit { Width = 425, PlaceholderText = "Search this topic", IsAllowClear = true };
        var entries = new[]
        {
            new FaqEntry("Workspace", "Where are drafts stored?", "Drafts remain in your workspace until you publish them."),
            new FaqEntry("Workspace", "How do I change the workspace theme?", "Open the theme menu and choose an appearance."),
            new FaqEntry("Review", "How do I invite a reviewer?", "Open the draft and add a reviewer from your workspace."),
            new FaqEntry("Review", "Can I reopen a review?", "Reopen the approval request from the review list."),
            new FaqEntry("Publishing", "How do I export a draft?", "Choose Markdown or HTML from the export menu."),
            new FaqEntry("Publishing", "Can I publish a private draft?", "Finish the approval checklist before publishing.")
        };
        var list = new StackPanel { Spacing = 7, Width = 445 };
        var info = Status();
        search.GetObservable(SearchEdit.TextProperty).Subscribe(_ => Refresh());
        selector.SelectionChanged += (_, _) => Refresh();
        Refresh();
        return Column(selector, search, list, info);

        void Refresh()
        {
            var topic = selector.SelectedItem as string ?? topics[0];
            var query = search.Text?.Trim() ?? string.Empty;
            list.Children.Clear();
            var matches = entries.Where(entry => entry.Topic == topic && (query.Length == 0 ||
                entry.Question.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                entry.Answer.Contains(query, StringComparison.OrdinalIgnoreCase))).ToArray();
            foreach (var entry in matches)
            {
                var fold = new Expander
                {
                    Header = Highlight(entry.Question, query), Content = Highlight(entry.Answer, query),
                    IsExpanded = query.Length > 0, Tag = entry.Question
                };
                AutomationProperties.SetName(fold, entry.Question);
                list.Children.Add(fold);
            }
            info.Text = matches.Length == 0 ? "No matching questions" : null;
        }
    }

    internal static Control Contact(GalleryPreviewContext context)
    {
        const string mailbox = "support@example.com";
        var name = Field("Contact name");
        var email = Field("Contact email");
        var message = new TextArea { Lines = 3, PlaceholderText = "Describe the request" };
        AutomationProperties.SetName(message, "Contact message");
        var nameItem = AccountShowcases.FormField("Name", "name", name);
        var emailItem = AccountShowcases.FormField("Email address", "email", email);
        var messageItem = AccountShowcases.FormField("Message", "message", message);
        var form = new Form { FormLayout = FormLayout.Vertical, Width = 365, IsShowColon = false };
        form.Items.Add(nameItem);
        form.Items.Add(emailItem);
        form.Items.Add(messageItem);
        var send = Command("Record demo request");
        var outcome = Status();
        var requests = new List<ContactRequest>();
        name.TextChanged += (_, _) => AccountShowcases.Apply(nameItem, null);
        email.TextChanged += (_, _) => AccountShowcases.Apply(emailItem, null);
        message.TextChanged += (_, _) => AccountShowcases.Apply(messageItem, null);
        send.Click += (_, _) =>
        {
            var sender = name.Text?.Trim() ?? string.Empty;
            var address = email.Text?.Trim() ?? string.Empty;
            var body = message.Text?.Trim() ?? string.Empty;
            var checks = new (FormItem Item, Control Input, string? Error)[]
            {
                (nameItem, name, sender.Length == 0 ? "Enter a contact name" : null),
                (emailItem, email, AccountShowcases.ValidEmail(address) ? null : "Enter a valid email address"),
                (messageItem, message, body.Length == 0 ? "Enter a message" : null)
            };
            foreach (var check in checks)
            {
                AccountShowcases.Apply(check.Item, check.Error);
            }
            var first = checks.FirstOrDefault(check => check.Error is not null);
            if (first.Error is not null)
            {
                first.Input.Focus();
                outcome.Text = null;
                return;
            }
            requests.Add(new ContactRequest(sender, address, body));
            message.Text = string.Empty;
            outcome.Text = $"Demo request recorded · {requests.Count}";
        };

        var support = Variants("Email", "Office hours");
        var cities = new[]
        {
            (Label: "Tokyo", Zone: "Asia/Tokyo"), (Label: "Berlin", Zone: "Europe/Berlin"),
            (Label: "New York", Zone: "America/New_York")
        };
        var location = Variants(cities.Select(city => city.Label).ToArray());
        var channel = new ContentControl();
        var copy = Command("Copy support email");
        var copyReceipt = Status();
        var emailDetails = Column(new TextBlock { Text = mailbox }, copy, copyReceipt);
        var clocks = new TextBlock();
        var sampleTime = new DateTimeOffset(2026, 12, 1, 9, 0, 0, TimeSpan.Zero);
        var officeDetails = Column(location, new TextBlock { Text = "Demo shift · 1 Dec 2026" }, clocks);
        copy.Click += async (_, _) =>
        {
            try
            {
                var success = await context.Services.CopyTextAsync(context.Window, mailbox, context.Cancellation);
                if (!context.Cancellation.IsCancellationRequested)
                {
                    copyReceipt.Text = success ? "Support email copied" : "Clipboard unavailable";
                }
            }
            catch (OperationCanceledException) when (context.Cancellation.IsCancellationRequested)
            {
            }
        };
        location.SelectionChanged += (_, _) => UpdateClock();
        support.SelectionChanged += (_, _) => channel.Content = support.SelectedIndex == 0 ? emailDetails : officeDetails;
        UpdateClock();
        channel.Content = emailDetails;
        return Row(Column(form, send, outcome), Column(support, channel));

        void UpdateClock()
        {
            var city = cities[Math.Clamp(location.SelectedIndex, 0, cities.Length - 1)];
            var local = TimeZoneInfo.ConvertTimeBySystemTimeZoneId(sampleTime, city.Zone);
            clocks.Text = $"{city.Label} · {local.ToString("HH:mm", CultureInfo.InvariantCulture)}";
        }
    }

    private static TextBlock Highlight(string source, string query)
    {
        var output = new TextBlock { TextWrapping = TextWrapping.Wrap };
        if (query.Length == 0)
        {
            output.Text = source;
            return output;
        }
        var offset = 0;
        var next = source.IndexOf(query, offset, StringComparison.OrdinalIgnoreCase);
        while (next >= 0)
        {
            output.Inlines!.Add(new Run(source[offset..next]));
            var match = new Run(source.Substring(next, query.Length)) { FontWeight = FontWeight.Bold };
            match.Bind(Run.ForegroundProperty, new DynamicResourceExtension(SharedTokenKind.ColorInfo));
            output.Inlines.Add(match);
            offset = next + query.Length;
            next = source.IndexOf(query, offset, StringComparison.OrdinalIgnoreCase);
        }
        output.Inlines!.Add(new Run(source[offset..]));
        return output;
    }

    private static LineEdit Field(string name)
    {
        var field = new LineEdit { PlaceholderText = name };
        AutomationProperties.SetName(field, name);
        return field;
    }

    private static Segmented Variants(params string[] names) => new() { ItemsSource = names, SelectedIndex = 0 };

    private static Button Command(string caption) => new() { Content = caption, HorizontalAlignment = HorizontalAlignment.Left };

    private static StackPanel Column(params Control[] items)
    {
        var panel = new StackPanel { Spacing = 9, HorizontalAlignment = HorizontalAlignment.Left };
        panel.Children.AddRange(items);
        return panel;
    }

    private static WrapPanel Row(params Control[] items)
    {
        var panel = new WrapPanel { ItemSpacing = 14 };
        panel.Children.AddRange(items);
        return panel;
    }

    private static TextBlock Status()
    {
        var status = new TextBlock();
        AutomationProperties.SetLiveSetting(status, AutomationLiveSetting.Polite);
        return status;
    }

    private sealed record FaqEntry(string Topic, string Question, string Answer);
    private sealed record ContactRequest(string Name, string Email, string Message);
}
