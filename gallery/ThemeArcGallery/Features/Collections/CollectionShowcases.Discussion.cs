using System.Globalization;
using ArcDesktopExamples;
using AtomUI.Desktop.Controls;
using AtomUI.Theme.Resources;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Button = AtomUI.Desktop.Controls.Button;
using ScrollViewer = AtomUI.Desktop.Controls.ScrollViewer;
using TextBlock = Avalonia.Controls.TextBlock;
using TextBox = Avalonia.Controls.TextBox;

namespace ThemeArcGallery.Features.Collections;

internal static partial class CollectionShowcases
{
    internal static Control Chat(GalleryPreviewContext context)
    {
        var rows = new StackPanel { Spacing = 8 };
        var viewport = new ScrollViewer
        {
            Width = 462, Height = 272, Content = rows,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled
        };
        var composer = new TextArea { Lines = 2, Width = 462, PlaceholderText = "Write a message" };
        var attach = Command("Attach sample brief");
        var removeAttachment = Command("Remove attachment");
        var send = Command("Send message");
        var simulate = Command("Simulate reply");
        var read = Command("Mark messages read");
        var pending = Status();
        var typing = Status();
        var receipt = Status();
        var messages = new List<ChatMessage>();
        var sample = new ChatAttachment("Review brief.txt", "Review the headline and the first cover.");
        ChatAttachment? attachment = null;
        Append(new ChatMessage(1, "Morgan", new DateTime(2026, 11, 29, 16, 20, 0), "The layout is ready for review.", null, true));
        Append(new ChatMessage(2, "Morgan", new DateTime(2026, 11, 29, 16, 21, 0), "Please check the first cover.", null, true));
        Append(new ChatMessage(3, "You", new DateTime(2026, 11, 30, 9, 30, 0), "I will check both sizes.", null, false));
        UpdateDraft();
        UpdateReceipt();
        composer.GetObservable(TextArea.TextProperty).Subscribe(_ => UpdateDraft());
        attach.Click += (_, _) => { attachment = sample; UpdateDraft(); };
        removeAttachment.Click += (_, _) => { attachment = null; UpdateDraft(); };
        read.Click += (_, _) =>
        {
            foreach (var message in messages)
            {
                message.Unread = false;
            }
            UpdateReceipt();
        };
        send.Click += (_, _) =>
        {
            var text = composer.Text?.Trim() ?? string.Empty;
            if (text.Length == 0 && attachment is null)
            {
                return;
            }
            Append(new ChatMessage(messages.Count + 1, "You", messages[^1].At.AddMinutes(2), text, attachment, false));
            composer.Text = string.Empty;
            attachment = null;
            UpdateDraft();
            composer.Focus();
            ScrollLatest();
        };
        simulate.Click += async (_, _) =>
        {
            simulate.IsEnabled = false;
            typing.Text = "Morgan is typing…";
            try
            {
                await Task.Delay(1100, context.Cancellation);
                Append(new ChatMessage(messages.Count + 1, "Morgan", messages[^1].At.AddMinutes(2),
                    "Thanks. I will add the final notes.", null, true));
                ScrollLatest();
            }
            catch (OperationCanceledException) when (context.Cancellation.IsCancellationRequested)
            {
            }
            finally
            {
                simulate.IsEnabled = true;
                typing.Text = null;
            }
        };
        return Column(Panel(viewport), Row(receipt, read, simulate), typing, composer,
            Row(attach, removeAttachment, send), pending);

        void Append(ChatMessage message)
        {
            var previous = messages.LastOrDefault();
            var newDay = previous?.At.Date != message.At.Date;
            if (newDay)
            {
                rows.Children.Add(new TextBlock
                {
                    Text = message.At.ToString("dd MMM yyyy", CultureInfo.InvariantCulture), FontWeight = FontWeight.SemiBold
                });
            }
            var grouped = !newDay && previous is not null && previous.Author == message.Author &&
                          (message.At - previous.At).TotalMinutes <= 3;
            var body = new StackPanel { Spacing = 6 };
            if (!grouped)
            {
                body.Children.Add(new TextBlock { Text = message.Author, FontWeight = FontWeight.SemiBold });
            }
            if (message.Body.Length > 0)
            {
                body.Children.Add(new TextBlock { Text = message.Body, TextWrapping = TextWrapping.Wrap });
            }
            if (message.Attachment is { } document)
            {
                var copyFile = Command(document.Name);
                copyFile.Click += async (_, _) => await CopyAttachment(document);
                body.Children.Add(copyFile);
            }
            if (message.Id == 2)
            {
                body.Children.Add(ReactToCommentExample.Create());
            }
            var bubble = Panel(body, 8);
            bubble.Name = $"Message_{message.Id}";
            bubble.MaxWidth = 390;
            bubble.HorizontalAlignment = message.Author == "You" ? HorizontalAlignment.Right : HorizontalAlignment.Left;
            AutomationProperties.SetName(bubble, $"{message.Author}, {message.At:HH:mm}");
            rows.Children.Add(bubble);
            messages.Add(message);
            UpdateReceipt();
        }

        void ScrollLatest()
        {
            Dispatcher.UIThread.Post(() =>
            {
                if (viewport.IsAttachedToVisualTree())
                {
                    viewport.Offset = new Vector(0, Math.Max(0, viewport.Extent.Height - viewport.Viewport.Height));
                }
            }, DispatcherPriority.Loaded);
        }

        void UpdateDraft()
        {
            pending.Text = attachment is { } draftAttachment ? $"Attached · {draftAttachment.Name}" : null;
            attach.IsEnabled = attachment is null;
            removeAttachment.IsVisible = attachment is not null;
            send.IsEnabled = attachment is not null || !string.IsNullOrWhiteSpace(composer.Text);
        }

        void UpdateReceipt()
        {
            var unseen = messages.Count(message => message.Unread);
            receipt.Text = unseen == 0 ? "Messages read" : $"{unseen} unread";
            read.IsEnabled = unseen > 0;
        }

        async Task CopyAttachment(ChatAttachment document)
        {
            try
            {
                if (await context.Services.CopyTextAsync(context.Window, document.Text, context.Cancellation))
                {
                    pending.Text = $"Copied {document.Name}";
                }
            }
            catch (OperationCanceledException) when (context.Cancellation.IsCancellationRequested)
            {
            }
        }
    }

    internal static Control Comments(GalleryPreviewContext _)
    {
        var remarks = new List<DiscussionComment>
        {
            new(1, null, "Ada", "Could we make the action clearer on the cover?"),
            new(2, 1, "You", "I will check the action label in the next revision."),
            new(3, null, "Morgan", "Please keep the review summary with the final draft.")
        };
        var panel = new StackPanel { Spacing = 8 };
        var input = new Mentions
        {
            Width = 435, Lines = 3, TriggerPrefix = ["@"], ShouldUseOverlayPopup = true,
            OptionsSource = [new MentionOption { Header = "Ada", Value = "ada" }, new MentionOption { Header = "Morgan", Value = "morgan" }]
        };
        var composing = new TextBlock();
        var quotePreview = new TextBlock { TextWrapping = TextWrapping.Wrap };
        var submit = Command("Save reply");
        var cancel = Command("Cancel edit");
        var form = Column(composing, quotePreview, input, Row(submit, cancel));
        form.IsVisible = false;
        var status = Status();
        DiscussionComment? editing = null;
        DiscussionComment? replying = null;
        string? quote = null;
        Button? initiator = null;
        var entries = new Dictionary<int, Button>();
        input.GetObservable(Mentions.ValueProperty).Subscribe(value => submit.IsEnabled = !string.IsNullOrWhiteSpace(value));
        cancel.Click += (_, _) => Finish(initiator);
        submit.Click += (_, _) =>
        {
            var text = input.Value?.Trim();
            if (string.IsNullOrEmpty(text))
            {
                return;
            }
            var key = 0;
            if (editing is { } current)
            {
                current.Text = text;
                current.Edited = true;
                key = current.Id;
                status.Text = "Comment updated";
            }
            else if (replying is { } target)
            {
                key = remarks.Max(item => item.Id) + 1;
                remarks.Add(new DiscussionComment(key, target.Id, "You", text) { Quote = quote });
                status.Text = $"Replied to {target.Author}";
            }
            Refresh();
            Finish(entries.TryGetValue(key, out var button) ? button : null);
        };
        Refresh();
        return Column(panel, form, status);

        void Refresh()
        {
            panel.Children.Clear();
            entries.Clear();
            foreach (var comment in remarks.Where(comment => comment.ParentId is null))
            {
                Add(comment, 0, comment.Resolved);
            }
        }

        void Add(DiscussionComment comment, int depth, bool resolved)
        {
            var title = new TextBlock { Text = comment.Edited ? $"{comment.Author} · Edited" : comment.Author, FontWeight = FontWeight.SemiBold };
            var message = new TextBlock { Text = comment.Text, TextWrapping = TextWrapping.Wrap, MaxWidth = 460 };
            var reply = Command("Reply");
            var quoted = Command("Quote");
            reply.Name = $"Reply_{comment.Id}";
            quoted.Name = $"Quote_{comment.Id}";
            AutomationProperties.SetName(reply, $"Reply to {comment.Author}");
            AutomationProperties.SetName(quoted, $"Quote {comment.Author}");
            reply.IsEnabled = quoted.IsEnabled = !resolved;
            reply.Click += (_, _) => Start(comment, edit: false, withQuote: false, reply);
            quoted.Click += (_, _) => Start(comment, edit: false, withQuote: true, quoted);
            var actions = Row(reply, quoted);
            entries.Add(comment.Id, reply);
            if (comment.Author == "You")
            {
                var edit = Command("Edit");
                edit.Name = $"Edit_{comment.Id}";
                edit.IsEnabled = !resolved;
                edit.Click += (_, _) => Start(comment, edit: true, withQuote: false, edit);
                actions.Children.Add(edit);
            }
            if (depth == 0)
            {
                var resolve = Command(comment.Resolved ? "Reopen thread" : "Resolve thread");
                resolve.Name = $"Resolve_{comment.Id}";
                resolve.Click += (_, _) =>
                {
                    comment.Resolved = !comment.Resolved;
                    status.Text = comment.Resolved ? "Thread resolved" : "Thread reopened";
                    Refresh();
                    panel.UpdateLayout();
                    if (panel.GetVisualDescendants().OfType<Button>().FirstOrDefault(button => button.Name == resolve.Name) is { } replacement)
                    {
                        replacement.Focus();
                    }
                };
                actions.Children.Add(resolve);
            }
            var bubble = Column(title);
            if (comment.Quote is { } excerpt)
            {
                var cited = new TextBlock
                {
                    Text = excerpt, FontStyle = FontStyle.Italic, TextWrapping = TextWrapping.Wrap, MaxWidth = 435
                };
                cited.Bind(TextBlock.ForegroundProperty, new DynamicResourceExtension(SharedTokenKind.ColorTextSecondary));
                bubble.Children.Add(cited);
            }
            bubble.Children.Add(message);
            if (comment.Resolved)
            {
                bubble.Children.Add(new TextBlock { Text = "Resolved" });
            }
            bubble.Children.Add(actions);
            var card = Panel(bubble, 8);
            card.Name = $"Comment_{comment.Id}";
            card.Margin = new Thickness(Math.Min(depth, 4) * 18, 0, 0, 0);
            panel.Children.Add(card);
            foreach (var child in remarks.Where(item => item.ParentId == comment.Id))
            {
                Add(child, depth + 1, resolved);
            }
        }

        void Start(DiscussionComment comment, bool edit, bool withQuote, Button trigger)
        {
            editing = edit ? comment : null;
            replying = edit ? null : comment;
            initiator = trigger;
            quote = withQuote ? comment.Text : null;
            input.Value = edit ? comment.Text : string.Empty;
            composing.Text = edit ? "Edit comment" : $"Reply to {comment.Author}";
            quotePreview.Text = quote;
            quotePreview.IsVisible = quote is not null;
            submit.Content = edit ? "Save edit" : "Save reply";
            form.IsVisible = true;
            form.UpdateLayout();
            form.BringIntoView();
            (input.GetVisualDescendants().OfType<TextBox>().FirstOrDefault() as Control ?? input).Focus();
        }

        void Finish(Button? focus)
        {
            editing = null;
            replying = null;
            quote = null;
            initiator = null;
            form.IsVisible = false;
            input.Value = string.Empty;
            form.UpdateLayout();
            focus?.Focus();
        }
    }

    private sealed record ChatAttachment(string Name, string Text);

    private sealed record ChatMessage(int Id, string Author, DateTime At, string Body, ChatAttachment? Attachment, bool InitiallyUnread)
    {
        internal bool Unread { get; set; } = InitiallyUnread;
    }

    private sealed record DiscussionComment(int Id, int? ParentId, string Author, string InitialText)
    {
        internal string Text { get; set; } = InitialText;
        internal string? Quote { get; init; }
        internal bool Edited { get; set; }
        internal bool Resolved { get; set; }
    }
}
