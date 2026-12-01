using ArcDesktopExamples;
using AtomUI.Desktop.Controls;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Headless.XUnit;
using Avalonia.Input.Platform;
using Avalonia.Media;
using Avalonia.VisualTree;
using Xunit;
using Button = AtomUI.Desktop.Controls.Button;
using Card = AtomUI.Desktop.Controls.Card;
using Expander = AtomUI.Desktop.Controls.Expander;
using TextBlock = Avalonia.Controls.TextBlock;

namespace ThemeArcGallery.Tests;

public sealed class ArcSupportShowcaseTests
{
    [AvaloniaFact]
    public void FaqSearchesTheActiveTopicAndHighlightsTheActualMatch()
    {
        using var scene = new GalleryScenario("faq-section");
        var topics = Assert.Single(scene.Controls<Segmented>());
        var search = Assert.Single(scene.Controls<SearchEdit>());
        Assert.Equal(2, scene.Controls<Expander>().Count());
        Select(scene, topics, 2);
        scene.Click(search);
        scene.Type("MARKDOWN");
        var answer = Assert.Single(scene.Controls<Expander>());
        Assert.Equal("How do I export a draft?", AutomationProperties.GetName(answer));
        Assert.True(answer.IsExpanded);
        var content = Assert.IsType<TextBlock>(answer.Content);
        var highlighted = Assert.Single(content.Inlines!.OfType<Run>(), run => run.FontWeight == FontWeight.Bold);
        Assert.Equal("Markdown", highlighted.Text);
        search.SelectAll();
        scene.Type("inspector");
        Assert.Empty(scene.Controls<Expander>());
        Assert.True(scene.Shows("No matching questions"));
    }

    [AvaloniaFact]
    public async Task ContactValidatesAndRecordsRequestsAndConvertsAllOfficeTimes()
    {
        using var scene = new GalleryScenario("contact-section");
        var submit = Command(scene, "Record demo request");
        var name = Assert.Single(scene.Controls<LineEdit>(), item => AutomationProperties.GetName(item) == "Contact name");
        var email = Assert.Single(scene.Controls<LineEdit>(), item => AutomationProperties.GetName(item) == "Contact email");
        var message = Assert.Single(scene.Controls<TextArea>());
        scene.Click(submit);
        Assert.True(name.IsKeyboardFocusWithin);
        Assert.True(scene.Shows("Enter a contact name"));
        scene.Type("Ada");
        scene.Click(email);
        scene.Type("ada@example.com");
        scene.Click(submit);
        Assert.True(message.IsKeyboardFocusWithin);
        Assert.True(scene.Shows("Enter a message"));
        scene.Type("Please review the publication checklist.");
        scene.Click(submit);
        Assert.True(scene.Shows("Demo request recorded · 1"));
        Assert.True(string.IsNullOrEmpty(message.Text));

        scene.Click(Command(scene, "Copy support email"));
        await scene.Until(() => scene.Shows("Support email copied"));
        Assert.Equal("support@example.com", await scene.Window.Clipboard!.TryGetTextAsync());
        var channels = Assert.Single(scene.Controls<Segmented>());
        Select(scene, channels, 1);
        Assert.True(scene.Shows("Tokyo · 18:00"));
        var cities = Assert.Single(scene.Controls<Segmented>(), item => !ReferenceEquals(item, channels));
        Select(scene, cities, 1);
        Assert.True(scene.Shows("Berlin · 10:00"));
        Select(scene, cities, 2);
        Assert.True(scene.Shows("New York · 04:00"));
    }

    [AvaloniaFact]
    public async Task ReadingAnArticleReturnsToItsExactFilterPageAndOpener()
    {
        using var scene = new GalleryScenario("blog-grid");
        var filter = Assert.Single(scene.Controls<Segmented>());
        var paging = Assert.Single(scene.Controls<Pagination>());
        Select(scene, filter, 2);
        Assert.Equal(4, paging.Total);
        var next = Assert.Single(paging.GetVisualDescendants().OfType<TextBlock>(),
            item => item.Text == "2" && item.IsEffectivelyVisible);
        scene.Click(next);
        await scene.Until(() => paging.CurrentPage == 2);
        var opener = Command(scene, "Read Edit a draft with comments");
        scene.Click(opener);
        Assert.True(scene.Shows("Quote the comment when a question needs context. Resolve the thread after the draft reflects the answer."));
        var back = Command(scene, "Back to articles");
        Assert.True(back.IsFocused);
        scene.Click(back);
        Assert.Equal(2, filter.SelectedIndex);
        Assert.Equal(2, paging.CurrentPage);
        Assert.Same(opener, Command(scene, "Read Edit a draft with comments"));
        Assert.True(opener.IsFocused);
    }

    [AvaloniaFact]
    public async Task NewsletterInsertsAndAnimatesTheActualNewIssueAndIgnoresDuplicates()
    {
        using var scene = new GalleryScenario("newsletter-signup");
        var stack = Assert.Single(scene.Controls<Canvas>(), item => item.Name == "JournalIssueStack");
        var counter = Assert.Single(scene.Controls<ArcRollingNumber>());
        var email = Assert.Single(scene.Controls<LineEdit>());
        var submit = Command(scene, "Subscribe to the journal");
        Assert.Equal("03", counter.DisplayText);
        scene.Click(submit);
        Assert.True(email.IsKeyboardFocusWithin);
        Assert.True(scene.Shows("Enter a valid email address"));
        scene.Type("reader@example.com");
        scene.Click(submit);
        Assert.True(scene.Shows("Demo subscription saved · issue 04 added"));
        Assert.Equal(4, Assert.IsType<Card>(stack.Children[^1]).Tag);
        Assert.Equal("04", counter.DisplayText);
        var lift = Assert.IsType<TranslateTransform>(Assert.IsType<Card>(stack.Children[^1]).RenderTransform);
        Assert.True(lift.Y > 0);
        await scene.Until(() => Math.Abs(lift.Y) < .15 && !counter.IsRolling);
        scene.Click(submit);
        Assert.True(scene.Shows("This address is already subscribed"));
        Assert.Equal(4, Assert.IsType<Card>(stack.Children[^1]).Tag);
    }

    private static void Select(GalleryScenario scene, Segmented selector, int index) =>
        scene.Click(selector.GetVisualDescendants().OfType<SegmentedItem>().ElementAt(index));

    private static Button Command(GalleryScenario scene, string caption) =>
        Assert.Single(scene.Controls<Button>(), item => Equals(item.Content, caption) && item.IsEffectivelyVisible);
}
