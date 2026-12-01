using System.Globalization;
using ArcDesktopExamples;
using AtomUI.Controls;
using AtomUI.DesignLanguages.Arc;
using AtomUI.Desktop.Controls;
using AtomUI.Theme.Resources;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using ThemeArcGallery.Features.Accounts;
using Card = AtomUI.Desktop.Controls.Card;
using TextBlock = Avalonia.Controls.TextBlock;

namespace ThemeArcGallery.Features.Support;

internal static partial class SupportShowcases
{
    internal static Control Blog(GalleryPreviewContext _)
    {
        var stories = new[]
        {
            new Article("Workspace", "Open an editorial workspace", "Set up a place for drafts and reviewers.",
                "Start by choosing the people who can open a draft. The review queue shows unassigned work."),
            new Article("Writing", "Write an action-first title", "Make the next step clear in the headline.",
                "Begin with the action readers can take. Keep the draft title brief and name the result."),
            new Article("Workspace", "Invite a reviewer", "Send review work to the right person.",
                "Choose a reviewer from your workspace. Give them the context they need to make a decision."),
            new Article("Writing", "Make space for the main point", "Keep the summary easy to scan.",
                "Start with a short summary. Give each supporting detail a separate paragraph."),
            new Article("Workspace", "Review changes in order", "Use the revision history to compare draft edits.",
                "Open the changes list from the review queue. Follow the timestamps before marking the draft ready."),
            new Article("Writing", "Edit a draft with comments", "Turn feedback into a concrete revision.",
                "Quote the comment when a question needs context. Resolve the thread after the draft reflects the answer."),
            new Article("Workspace", "Publish from the queue", "Check that approvals are complete before handoff.",
                "Filter the queue to approved drafts. Open the checklist and confirm the final outputs."),
            new Article("Writing", "Prepare a publishing summary", "Record the decisions that matter.",
                "Keep the last decision and its reason in one paragraph. Include a link to the finished draft.")
        };
        var filter = Variants("All articles", "Workspace", "Writing");
        var paging = new Pagination { PageSize = 2, CurrentPage = 1 };
        var list = new StackPanel { Width = 452, Spacing = 7 };
        var shelf = Column(filter, list, paging);
        var host = new ContentControl { Content = shelf };
        filter.SelectionChanged += (_, _) =>
        {
            paging.CurrentPage = 1;
            Refresh();
        };
        paging.GetObservable(Pagination.CurrentPageProperty).Subscribe(_ => Refresh());
        Refresh();
        return host;

        void Refresh()
        {
            var topic = filter.SelectedItem as string;
            var matches = stories.Where(story => topic is null or "All articles" || story.Topic == topic).ToArray();
            if (paging.Total != matches.Length)
            {
                paging.Total = matches.Length;
            }
            list.Children.Clear();
            var start = (Math.Max(1, paging.CurrentPage) - 1) * paging.PageSize;
            foreach (var article in matches.Skip(start).Take(paging.PageSize))
            {
                var open = Command($"Read {article.Title}");
                open.Click += (_, _) =>
                {
                    var back = Command("Back to articles");
                    back.Click += (_, _) => Swap(host, shelf, open);
                    var reader = Column(new TextBlock { Text = article.Title, FontFamily = ArcTypography.Display, FontSize = 24 },
                        new TextBlock { Text = article.Description, FontWeight = FontWeight.SemiBold, TextWrapping = TextWrapping.Wrap },
                        new TextBlock { Text = article.Body, Width = 440, TextWrapping = TextWrapping.Wrap }, back);
                    Swap(host, reader, back);
                };
                list.Children.Add(new Card
                {
                    Header = article.Title, Content = Column(new TextBlock { Text = article.Description }, open)
                });
            }
        }
    }

    internal static Control Newsletter(GalleryPreviewContext context)
    {
        var email = Field("Newsletter email");
        email.Width = 285;
        var subscribe = Command("Subscribe to the journal");
        var receipt = Status();
        var issueCounter = new ArcRollingNumber { FontSize = 24, FontFamily = ArcTypography.Display, FontWeight = FontWeight.SemiBold };
        issueCounter.Show("03");
        var editions = new List<Edition>
        {
            new(3, "A clearer review queue"),
            new(2, "Write better draft summaries"),
            new(1, "Start an editorial workspace")
        };
        var addresses = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var holder = new Canvas { Name = "JournalIssueStack", Width = 366, Height = 149 };
        RenderIssues(animate: false);
        email.TextChanged += (_, _) => email.ClearValue(LineEdit.StatusProperty);
        subscribe.Click += (_, _) =>
        {
            var entered = email.Text?.Trim() ?? string.Empty;
            if (!AccountShowcases.ValidEmail(entered))
            {
                email.Status = InputControlStatus.Error;
                receipt.Text = "Enter a valid email address";
                email.Focus();
                return;
            }
            if (!addresses.Add(entered))
            {
                receipt.Text = "This address is already subscribed";
                return;
            }
            var number = editions[0].Number + 1;
            editions.Insert(0, new Edition(number, "Prepare your next review"));
            issueCounter.Show(number.ToString("00", CultureInfo.InvariantCulture), 1);
            RenderIssues(animate: true);
            receipt.Text = $"Demo subscription saved · issue {number:00} added";
        };
        return Column(holder, Row(new TextBlock { Text = "Current issue", VerticalAlignment = VerticalAlignment.Center },
            issueCounter), email, subscribe, receipt);

        void RenderIssues(bool animate)
        {
            holder.Children.Clear();
            for (var index = Math.Min(2, editions.Count - 1); index >= 0; index--)
            {
                var edition = editions[index];
                var card = new Card
                {
                    Header = $"Issue {edition.Number:00}", Width = 329 - index * 12, Height = 103, Tag = edition.Number,
                    Content = new TextBlock { Text = edition.Title }
                };
                Canvas.SetLeft(card, 8 + index * 5);
                Canvas.SetTop(card, 24 - index * 8);
                holder.Children.Add(card);
                if (index == 0 && animate && ArcMotion.GetMode(holder) == ArcMotionMode.Standard)
                {
                    var lift = new TranslateTransform(0, 21);
                    card.RenderTransform = lift;
                    Dispatcher.UIThread.Post(() =>
                    {
                        if (context.Cancellation.IsCancellationRequested || !card.IsAttachedToVisualTree())
                        {
                            return;
                        }
                        lift.Transitions = new Transitions
                        {
                            new DoubleTransition
                            {
                                Property = TranslateTransform.YProperty, Duration = ArcMotionPresets.Standard,
                                Easing = ArcMotionPresets.CreateEnterEasing()
                            }
                        };
                        lift.Y = 0;
                    }, DispatcherPriority.Loaded);
                }
            }
        }
    }

    private static void Swap(ContentControl host, Control content, Control focus)
    {
        host.Content = content;
        host.UpdateLayout();
        focus.Focus();
    }

    private sealed record Article(string Topic, string Title, string Description, string Body);
    private sealed record Edition(int Number, string Title);
}
