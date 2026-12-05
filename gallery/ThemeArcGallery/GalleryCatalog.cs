using ArcDesktopExamples;
using AtomUI.DesignLanguages.Arc;
using AtomUI.Desktop.Controls;
using AtomUI.Desktop.Controls.Arc;
using Avalonia.Controls;
using ThemeArcGallery.Features.Accounts;
using ThemeArcGallery.Features.Appearance;
using ThemeArcGallery.Features.Buttons;
using ThemeArcGallery.Features.Charts;
using ThemeArcGallery.Features.Collections;
using ThemeArcGallery.Features.Colors;
using ThemeArcGallery.Features.Content;
using ThemeArcGallery.Features.Dates;
using ThemeArcGallery.Features.Data;
using ThemeArcGallery.Features.Documents;
using ThemeArcGallery.Features.Documentation;
using ThemeArcGallery.Features.Editing;
using ThemeArcGallery.Features.Feedback;
using ThemeArcGallery.Features.Files;
using ThemeArcGallery.Features.Gestures;
using ThemeArcGallery.Features.Layout;
using ThemeArcGallery.Features.Menus;
using ThemeArcGallery.Features.Metrics;
using ThemeArcGallery.Features.Overlays;
using ThemeArcGallery.Features.Selection;
using ThemeArcGallery.Features.Sliders;
using ThemeArcGallery.Features.Support;
using ThemeArcGallery.Features.TextMotion;
using ThemeArcGallery.Features.Welcome;
using ThemeArcGallery.Features.Workspace;
using ThemeArcGallery.Features.WorkspaceBlocks;
using ThemeArcGallery.ShowCases.ActionSwaps;
using ThemeArcGallery.ShowCases.ButtonGroups;
using ThemeArcGallery.ShowCases.CopyButtons;
using ThemeArcGallery.ShowCases.SplitButtons;

namespace ThemeArcGallery;

/// <summary>One route in the Arc documentation, with its desktop control and source examples.</summary>
public sealed record GalleryPage(
    string Slug,
    string Title,
    string Description,
    string Axaml,
    string CSharp,
    IReadOnlyList<Type> Controls,
    Uri? Reference = null,
    Func<GalleryPreviewContext, Control>? Preview = null)
{
    internal bool UseShowCaseItem { get; init; }
}

/// <summary>The active Gallery window and services for a page's preview.</summary>
public sealed record GalleryPreviewContext(TopLevel Window, IGalleryDesktopServices Services, CancellationToken Cancellation);

/// <summary>The shared source for navigation, title lookup and control lookup.</summary>
public static class GalleryCatalog
{
    private static readonly IReadOnlyList<GalleryPage> s_pages =
    [
        new("start", "Overview", "Enable Arc in an AtomUI desktop application and use the standard controls.",
            string.Empty, string.Empty,
            [typeof(AtomUI.Desktop.Controls.Window), typeof(WindowTitleBar), typeof(NavMenu)], Preview: GalleryDocumentation.Index),
        new("community", "Community", "Learn about AtomUI, its open-source incubation, and community channels.",
            string.Empty, string.Empty, []),
        new("button", "Button", "A desktop command using the shared Arc button theme.",
            """
            <atom:Button Content="Save draft"
                         Color="Default"
                         Variant="Solid" />
            """,
            """
            var save = new Button
            {
                Content = "Save draft",
                Color = ButtonColor.Default,
                Variant = ButtonVariant.Solid
            };
            """,
            [typeof(AtomUI.Desktop.Controls.Button), typeof(IconButton)], new Uri("https://uiarc.dev/components/button"),
            ButtonShowcase.Create) { UseShowCaseItem = true },
        new("action-button", "Action button", "Save preferences and retry a failed save.",
            """
            <atom:ActionButton x:Name="SaveButton"
                               Label="Save preferences"
                               PendingLabel="Saving"
                               SuccessLabel="Saved" />
            """,
            """
            using AtomUI.Desktop.Controls.Arc;

            var save = new ActionButton
            {
                Label = "Save preferences",
                Action = SaveAsync
            };
            """,
            [typeof(ActionButton)], new Uri("https://uiarc.dev/components/action-button"),
            ActionButtonShowcases.Action) { UseShowCaseItem = true },
        new("split-button", "Split button", "Save directly or choose an alternative from the arrow.",
            """<atom:SplitButton x:Name="Save" Content="Save draft" />""",
            """Save.Styles.Add(ArcSplitButtonStyles.CreateAnchorStyle());""",
            [typeof(AtomUI.Desktop.Controls.SplitButton)], new Uri("https://uiarc.dev/components/split-button"),
            context => new SplitButtonShowcase(context)),
        new("button-group", "Button group", "Adjacent desktop commands in a shared toolbar.",
            """
            <atom:ButtonGroup AutomationProperties.Name="Document actions"
                              MoreActions="{Binding MoreActions}"
                              MoreActionsLabel="More document actions">
                <atom:ButtonGroupItem Label="{Binding ShareLabel}" Command="{Binding ShareCommand}" />
                <atom:ButtonGroupItem Label="Duplicate" Command="{Binding DuplicateCommand}" />
            </atom:ButtonGroup>
            """,
            """
            var group = new ButtonGroup
            {
                Items =
                {
                    new ButtonGroupItem { Label = "Share", Command = ShareCommand },
                    new ButtonGroupItem { Label = "Duplicate", Command = DuplicateCommand }
                },
                MoreActions = MoreActions
            };
            """,
            [typeof(ButtonGroup), typeof(ButtonGroupItem)],
            new Uri("https://uiarc.dev/components/button-group"), context => new ButtonGroupShowcase(context)),
        new("copy-button", "Copy button", "Copy a share link or an invite code with in-place feedback.",
            """
            <StackPanel MaxWidth="400" Spacing="20">
                <StackPanel Spacing="8">
                    <TextBlock Text="Share link" />
                    <Border MinHeight="40" Padding="16,3,3,3" CornerRadius="9999"
                            Background="{atom:SharedTokenResource ColorBgContainer}"
                            BorderBrush="{atom:SharedTokenResource ColorBorder}" BorderThickness="1">
                        <Grid ColumnDefinitions="*,Auto" ColumnSpacing="12">
                            <TextBlock Text="example.com/launch" VerticalAlignment="Center"
                                       TextTrimming="CharacterEllipsis" />
                            <atom:CopyButton Grid.Column="1" Label="Copy link" Value="https://example.com/launch"
                                             CornerRadius="9999" />
                        </Grid>
                    </Border>
                </StackPanel>
                <Grid ColumnDefinitions="Auto,*,Auto" ColumnSpacing="12">
                    <TextBlock Text="Invite code" VerticalAlignment="Center" />
                    <TextBlock Grid.Column="1" Text="ARC-4821" VerticalAlignment="Center"
                               TextTrimming="CharacterEllipsis" />
                    <atom:CopyButton Grid.Column="2" Value="ARC-4821" Label="Copy invite code"
                                     IsIconOnly="True" Variant="Plain" />
                </Grid>
            </StackPanel>
            """,
            """
            var copyLink = new CopyButton
            {
                Value = "https://example.com/launch",
                Label = "Copy link",
                CornerRadius = new CornerRadius(9999)
            };
            var copyCode = new CopyButton
            {
                Value = "ARC-4821",
                Label = "Copy invite code",
                IsIconOnly = true,
                Variant = CopyButtonVariant.Plain
            };
            """,
            [typeof(CopyButton)], new Uri("https://uiarc.dev/components/copy-button"),
            CopyButtonShowcase.Create) { UseShowCaseItem = true },
        new("action-swap", "Action swap", "Follow, save to a library, or send an invite with in-place feedback.",
            """
            <atom:ActionSwap SizeType="Small">
                <atom:ActionSwap.States>
                    <atom:ActionSwapState Id="send" Label="Send invite" Tone="Accent" />
                    <atom:ActionSwapState Id="sent" Label="Sent" Tone="Success"
                                          PendingLabel="Sending" HoldFor="0:0:2.2" />
                </atom:ActionSwap.States>
            </atom:ActionSwap>
            """,
            """
            var invite = new ActionSwap
            {
                SizeType = SizeType.Small,
                States =
                {
                    new ActionSwapState { Id = "send", Label = "Send invite", Tone = ActionSwapTone.Accent, Icon = ArcIcons.Send() },
                    new ActionSwapState
                    {
                        Id = "sent", Label = "Sent", Tone = ActionSwapTone.Success, Icon = ArcIcons.Success(),
                        PendingLabel = "Sending", HoldFor = TimeSpan.FromMilliseconds(2200)
                    }
                }
            };
            invite.Action = (next, _, token) => next.Id == "sent" ? SendInviteAsync(token) : null;
            """,
            [typeof(ActionSwap)], new Uri("https://uiarc.dev/components/action-swap"),
            ActionSwapShowcase.Create) { UseShowCaseItem = true },
        new("confirm-morph", "Confirm morph", "Confirm or undo a draft discard in the same place.",
            """<ContentControl x:Name="ConfirmationHost" />""",
            """
            ConfirmationHost.Content = ConfirmDraftExample.Create(
                () => ArcConfirmationMethod.Press, DiscardAsync, RestoreAsync);
            """,
            [typeof(AtomUI.Desktop.Controls.Button)], new Uri("https://uiarc.dev/components/confirm-morph"),
            ConfirmButtonShowcase.Create),
        new("icon-morph", "Icon morph", "Toggle eight icon pairs and reverse them while they move.",
            """<atom:Button x:Name="MenuButton" />""",
            """
            var glyph = new ArcIconMorph(ArcIconMorphKind.Menu);
            MenuButton.Icon = glyph.Icon;
            MenuButton.Click += (_, _) => glyph.IsActive = !glyph.IsActive;
            """,
            [typeof(AtomUI.Desktop.Controls.Button)], new Uri("https://uiarc.dev/components/icon-morph"),
            ActionButtonShowcases.IconMorph),
        ThemeSwitch("theme-switch", "Theme switch", "Reveal the new appearance from the switch.",
            ArcThemeRevealKind.Reveal),
        ThemeSwitch("theme-switch-eclipse", "Theme switch eclipse", "Uncover the new appearance as the discs cross.",
            ArcThemeRevealKind.Eclipse),
        ThemeSwitch("theme-switch-split", "Theme switch split", "Reveal the new appearance from the center seam.",
            ArcThemeRevealKind.Split),
        ThemeSwitch("theme-switch-rise", "Theme switch rise", "Reveal the new appearance from the bottom.",
            ArcThemeRevealKind.Rise),
        new("hold-to-confirm", "Hold to confirm", "Hold to archive the draft, then restore it.",
            """<atom:Button x:Name="ArchiveButton" Content="Hold to archive" />""",
            """var hold = new ArcButtonHold(ArchiveButton, TimeSpan.FromSeconds(1.2), ShowProgress, Archive);""",
            [typeof(AtomUI.Desktop.Controls.Button)], new Uri("https://uiarc.dev/components/hold-to-confirm"),
            HoldToConfirmShowcase.Create),
        new("swipe-actions", "Swipe actions", "Swipe a row sideways or use its More menu.",
            """<ContentControl x:Name="SwipeHost" />""",
            """SwipeHost.Content = SwipeActionsExample.Create();""",
            [typeof(AtomUI.Desktop.Controls.ScrollViewer)], new Uri("https://uiarc.dev/components/swipe-actions"),
            _ => SwipeActionsExample.Create()),
        new("reactions", "Reactions", "Add or remove a reaction and see the count follow.",
            """<ContentControl x:Name="ReactionHost" />""",
            """ReactionHost.Content = ReactToCommentExample.Create(OnReactionChanged);""",
            [typeof(AtomUI.Desktop.Controls.Button)], new Uri("https://uiarc.dev/components/reactions"),
            _ => ReactToCommentExample.Create()),
        new("dialog", "Dialog", "Review the draft in a modal dialog.",
            """<atom:Dialog x:Name="ReviewDialog" Title="Review changes" IsModal="True" />""",
            """ReviewButton.Click += (_, _) => ReviewDialog.IsOpen = true;""",
            [typeof(AtomUI.Desktop.Controls.Dialog)], new Uri("https://uiarc.dev/components/dialog"),
            OverlayShowcases.Dialog),
        new("drawer", "Drawer", "Open the draft inspector from the right edge.",
            """<atom:Drawer x:Name="Inspector" Title="Draft inspector" Placement="Right" />""",
            """InspectorButton.Click += (_, _) => Inspector.IsOpen = true;""",
            [typeof(AtomUI.Desktop.Controls.Drawer)], new Uri("https://uiarc.dev/components/drawer"),
            OverlayShowcases.Drawer),
        new("popover", "Popover", "Open draft details at an edge and see the placement flip.",
            """<atom:Button x:Name="Details" Content="Draft details" />""",
            """Details.Flyout = new Flyout { Content = details, RequestedPlacement = PlacementMode.Right };""",
            [typeof(AtomUI.Desktop.Controls.FlyoutHost)], new Uri("https://uiarc.dev/components/popover"),
            OverlayShowcases.Popover),
        new("tooltip", "Tooltip", "Hover, Tab, or press F1 for a brief hint.",
            """<atom:Button Content="Save" atom:ToolTip.Tip="Save draft" />""",
            """ToolTip.SetShowDelay(SaveButton, 500);""",
            [typeof(AtomUI.Desktop.Controls.ToolTip)], new Uri("https://uiarc.dev/components/tooltip"),
            OverlayShowcases.Tooltip),
        new("bottom-sheet", "Bottom sheet", "Drag the activity handle to resize, then scroll the list.",
            """<atom:Drawer x:Name="ActivitySheet" Placement="Bottom" DialogSize="45%" />""",
            """ActivitySheet.DialogSize = new Dimension(92, DimensionUnitType.Percentage);""",
            [typeof(AtomUI.Desktop.Controls.Drawer)], new Uri("https://uiarc.dev/components/bottom-sheet"),
            OverlayShowcases.BottomSheet),
        new("hover-card", "Hover card", "Hover over the team and move into its preview.",
            """<atom:Button x:Name="TeamButton" Content="Design team" />""",
            """teamPreview.ShowAt(TeamButton);""",
            [typeof(AtomUI.Desktop.Controls.FlyoutHost)], new Uri("https://uiarc.dev/components/hover-card"),
            OverlayShowcases.HoverCard),
        new("floating-button-group", "Floating button group", "Editor actions, canvas tools, and a floating message toolbar.",
            """
            <StackPanel Spacing="24">
                <atom:FloatingButtonGroup HorizontalAlignment="Center" AutomationProperties.Name="Editor actions">
                    <atom:FloatingButtonGroupItem x:Name="Undo" Label="Undo" IsIconOnly="True" Shortcut="⌘Z" />
                    <atom:FloatingButtonGroupItem x:Name="Redo" Label="Redo" IsIconOnly="True" Shortcut="⇧⌘Z" IsActionEnabled="False" />
                    <atom:FloatingButtonGroupSeparator />
                    <atom:FloatingButtonGroupItem x:Name="Comment" Label="Comment" IsIconOnly="True" Shortcut="C" IsModeActive="False" />
                    <atom:FloatingButtonGroupItem x:Name="Share" Label="Share" />
                    <atom:FloatingButtonGroupSeparator />
                    <atom:FloatingButtonGroupItem x:Name="Present" Label="Present" IsModeActive="False" />
                </atom:FloatingButtonGroup>
                <StackPanel Orientation="Horizontal" Spacing="24" HorizontalAlignment="Center">
                    <atom:FloatingButtonGroup Orientation="Vertical" IsIconOnly="True" AutomationProperties.Name="Canvas tools">
                        <atom:FloatingButtonGroupItem x:Name="ZoomIn" Label="Zoom in" />
                        <atom:FloatingButtonGroupItem x:Name="ZoomOut" Label="Zoom out" />
                        <atom:FloatingButtonGroupItem x:Name="Fit" Label="Zoom to fit" IsActionEnabled="False" />
                        <atom:FloatingButtonGroupSeparator />
                        <atom:FloatingButtonGroupItem x:Name="LockLayer" Label="Lock layer" IsModeActive="False" />
                        <atom:FloatingButtonGroupItem x:Name="HideLayer" Label="Hide layer" IsModeActive="False" />
                    </atom:FloatingButtonGroup>
                    <atom:FloatingButtonGroup Variant="Floating" SizeType="Small" IsIconOnly="True" ToolTipPlacement="Bottom"
                                              VerticalAlignment="Center" AutomationProperties.Name="Message actions">
                        <atom:FloatingButtonGroupItem x:Name="CopyText" Label="Copy text" />
                        <atom:FloatingButtonGroupItem x:Name="PinMessage" Label="Pin message" IsModeActive="False" />
                        <atom:FloatingButtonGroupItem x:Name="Archive" Label="Archive" />
                        <atom:FloatingButtonGroupSeparator />
                        <atom:FloatingButtonGroupItem x:Name="Delete" Label="Delete" IsActionEnabled="False" />
                    </atom:FloatingButtonGroup>
                </StackPanel>
            </StackPanel>
            """,
            """
            Undo.Icon = ArcIcons.UndoTurn();
            Redo.Icon = ArcIcons.RedoTurn();
            Comment.Icon = ArcIcons.CommentBubble();
            Share.Icon = ArcIcons.HorizontalLink();
            Share.ReservedLabels = ["Share", "Copied"];
            Present.Icon = ArcIcons.Play();
            ZoomIn.Icon = ArcIcons.ZoomIn();
            ZoomOut.Icon = ArcIcons.ZoomOut();
            Fit.Icon = ArcIcons.Scan();
            LockLayer.Icon = ArcIcons.Lock();
            HideLayer.Icon = ArcIcons.Preview();
            CopyText.Icon = ArcIcons.Copy();
            PinMessage.Icon = ArcIcons.Pin();
            Archive.Icon = ArcIcons.ArchiveBox();
            Delete.Icon = ArcIcons.Trash();
            Present.ReservedLabels = ["Present", "Stop"];
            Present.Click += (_, _) =>
            {
                var presenting = Present.IsModeActive != true;
                Present.IsModeActive = presenting;
                Present.Label = presenting ? "Stop" : "Present";
                Present.Icon = presenting ? ArcIcons.Stop() : ArcIcons.Play();
            };
            """,
            [typeof(FloatingButtonGroup)], new Uri("https://uiarc.dev/components/floating-button-group"),
            FloatingButtonGroupShowcase.Create) { UseShowCaseItem = true },
        new("expanding-button-group", "Expanding button group", "Reveal an action label and confirm its result in place.",
            """
            <StackPanel Width="336" Spacing="18">
                <atom:ExpandingButtonGroup AutomationProperties.Name="Message actions">
                    <atom:ExpandingButtonGroupItem x:Name="Reply" Label="Reply" DoneLabel="Replied" />
                    <atom:ExpandingButtonGroupItem x:Name="Forward" Label="Forward" DoneLabel="Forwarded" />
                    <atom:ExpandingButtonGroupItem x:Name="Archive" Label="Archive" DoneLabel="Archived" />
                    <atom:ExpandingButtonGroupItem x:Name="Snooze" Label="Snooze" DoneLabel="Snoozed" />
                    <atom:ExpandingButtonGroupItem x:Name="DeleteMessage" Label="Delete" DoneLabel="Deleted" IsDanger="True" />
                </atom:ExpandingButtonGroup>
                <atom:ExpandingButtonGroup SizeType="Small" AutomationProperties.Name="File actions">
                    <atom:ExpandingButtonGroupItem x:Name="Download" Label="Download" DoneLabel="Downloaded" />
                    <atom:ExpandingButtonGroupItem x:Name="CopyLink" Label="Copy link" DoneLabel="Copied" />
                    <atom:ExpandingButtonGroupItem x:Name="Rename" Label="Rename" DoneLabel="Renamed" />
                </atom:ExpandingButtonGroup>
                <atom:ExpandingButtonGroup DefaultExpandedItem="{Binding #Publish}" AutomationProperties.Name="Page actions">
                    <atom:ExpandingButtonGroupItem x:Name="Publish" Label="Publish" DoneLabel="Published" />
                    <atom:ExpandingButtonGroupItem x:Name="Duplicate" Label="Duplicate" DoneLabel="Duplicated" />
                    <atom:ExpandingButtonGroupItem x:Name="Pin" Label="Pin" DoneLabel="Pinned" />
                    <atom:ExpandingButtonGroupItem x:Name="DeletePage" Label="Delete" DoneLabel="Deleted" IsDanger="True" />
                </atom:ExpandingButtonGroup>
            </StackPanel>
            """,
            """
            Reply.Icon = ArcIcons.Reply();
            Forward.Icon = ArcIcons.ForwardTurn();
            Archive.Icon = ArcIcons.ArchiveBox();
            Snooze.Icon = ArcIcons.ClockThree();
            DeleteMessage.Icon = ArcIcons.Trash();
            Download.Icon = ArcIcons.Download();
            CopyLink.Icon = ArcIcons.HorizontalLink();
            Rename.Icon = ArcIcons.PencilLine();
            Publish.Icon = ArcIcons.Globe();
            Duplicate.Icon = ArcIcons.Copy();
            Pin.Icon = ArcIcons.Pin();
            DeletePage.Icon = ArcIcons.Trash();

            Download.Action = async cancellation =>
            {
                await Task.Delay(700, cancellation);
                return true;
            };
            """,
            [typeof(ExpandingButtonGroup)], new Uri("https://uiarc.dev/components/expanding-button-group"),
            ExpandingButtonGroupShowcase.Create) { UseShowCaseItem = true },
        new("avatar", "Avatar", "Compare profile loading, a bad-image fallback, and initials.",
            """<atom:Avatar Text="AS" />""",
            """Avatar.FallbackSource = ArcAvatarImages.BorrowDrawing(fallbackDrawing);""",
            [typeof(AtomUI.Controls.Avatar)], new Uri("https://uiarc.dev/components/avatar"), ContentShowcases.Avatar),
        new("avatar-group", "Avatar group", "Add and remove a member while keeping the visible stack compact.",
            """<atom:AvatarGroup MaxDisplayCount="2" />""",
            """Team.Children.Add(new Avatar { Text = "RS" });""",
            [typeof(AtomUI.Desktop.Controls.AvatarGroup)], new Uri("https://uiarc.dev/components/avatar-group"),
            ContentShowcases.AvatarGroup),
        new("badge", "Badge", "Show a status and count notifications beyond the display limit.",
            """<atom:CountBadge Count="12" OverflowCount="9" />""",
            """Notifications.Count = 12;""",
            [typeof(AtomUI.Desktop.Controls.CountBadge), typeof(AtomUI.Desktop.Controls.DotBadge)],
            new Uri("https://uiarc.dev/components/badge"), ContentShowcases.Badge),
        new("card", "Card", "Review a draft and open its details.",
            """<atom:Card Header="Design review" IsHoverable="True" />""",
            """Card.Content = reviewActions;""",
            [typeof(AtomUI.Desktop.Controls.Card)], new Uri("https://uiarc.dev/components/card"), ContentShowcases.Card),
        new("expandable-card", "Expandable card", "Expand the checklist and watch the next action move.",
            """<atom:Card><atom:Expander Header="Draft checklist" /></atom:Card>""",
            """Checklist.IsExpanded = true;""",
            [typeof(AtomUI.Desktop.Controls.Expander)], new Uri("https://uiarc.dev/components/expandable-card"),
            ContentShowcases.ExpandableCard),
        new("empty-state", "Empty state", "Restore sample drafts from the empty view.",
            """<atom:Empty Description="No drafts yet" />""",
            """DraftHost.Content = restoredDrafts;""",
            [typeof(AtomUI.Desktop.Controls.Empty)], new Uri("https://uiarc.dev/components/empty-state"),
            ContentShowcases.EmptyState),
        new("dropdown-menu", "Dropdown menu", "Choose a draft command from an anchored menu.",
            """<atom:DropdownButton Content="Draft actions" />""",
            """DraftActions.Flyout = new MenuFlyout { RequestedPlacement = PlacementMode.BottomEdgeAlignedRight };""",
            [typeof(AtomUI.Desktop.Controls.DropdownButton)], new Uri("https://uiarc.dev/components/dropdown-menu"),
            MenuShowcases.Dropdown),
        new("context-menu", "Context menu", "Pin a draft from its own context menu.",
            """<atom:ContextMenu><atom:MenuItem Header="Pin draft" /></atom:ContextMenu>""",
            """DraftRow.ContextMenu = draftMenu;""",
            [typeof(AtomUI.Desktop.Controls.ContextMenu)], new Uri("https://uiarc.dev/components/context-menu"),
            MenuShowcases.Context),
        new("user-menu", "User menu", "Change sample account availability and appearance.",
            """<atom:DropdownButton Content="Ada Sun" />""",
            """AccountButton.Flyout = accountMenu;""",
            [typeof(AtomUI.Desktop.Controls.DropdownButton), typeof(AtomUI.Controls.Avatar)],
            new Uri("https://uiarc.dev/components/user-menu"), MenuShowcases.User),
        new("accordion", "Accordion", "Open one draft question at a time.",
            """<atom:Expander Header="Where are drafts stored?" IsExpanded="True" />""",
            """item.IsExpanded = true;""",
            [typeof(AtomUI.Desktop.Controls.Expander)], new Uri("https://uiarc.dev/components/accordion"), LayoutShowcases.Accordion),
        new("tabs", "Tabs", "Switch between the draft overview, notes, and history.",
            """<atom:TabControl><atom:TabItem Header="Overview" /></atom:TabControl>""",
            """DraftTabs.SelectedIndex = 1;""",
            [typeof(AtomUI.Desktop.Controls.TabControl)], new Uri("https://uiarc.dev/components/tabs"), LayoutShowcases.Tabs),
        new("breadcrumb", "Breadcrumb", "Move back to an ancestor in the draft’s path.",
            """<atom:Breadcrumb><atom:BreadcrumbItem Content="Workspace" /></atom:Breadcrumb>""",
            """Trail.NavigateRequest += (_, args) => OpenLocation(args.BreadcrumbItem.NavigateContext);""",
            [typeof(AtomUI.Desktop.Controls.Breadcrumb)], new Uri("https://uiarc.dev/components/breadcrumb"), LayoutShowcases.Breadcrumb),
        new("resizable-panels", "Resizable panels", "Resize the editor panes with the divider or arrow keys.",
            """<atom:Splitter><Border atom:Splitter.MinSize="96" /><Border atom:Splitter.MinSize="96" /></atom:Splitter>""",
            """Splitter.SetMinSize(EditorPane, new Dimension(96));""",
            [typeof(AtomUI.Desktop.Controls.Splitter)], new Uri("https://uiarc.dev/components/resizable-panels"), LayoutShowcases.Panels),
        new("scroll-area", "Scroll area", "Scroll the draft revisions to see the edges and scroll chaining.",
            """<atom:ScrollViewer Height="250" VerticalScrollBarVisibility="Auto" />""",
            """RevisionScroll.Offset += new Vector(0, 48);""",
            [typeof(AtomUI.Desktop.Controls.ScrollViewer)], new Uri("https://uiarc.dev/components/scroll-area"), LayoutShowcases.ScrollArea),
        new("expandable-text", "Expandable text", "Read the full note, then return to the preview.",
            """<ContentControl x:Name="NoteHost" />""",
            """NoteHost.Content = ArcExpandableText.Create(text, collapsedLines: 3);""",
            [], new Uri("https://uiarc.dev/components/expandable-text"), LayoutShowcases.ExpandableText),
        Editing("input", "Input", "Enter a draft title and correct a short value.",
            """<atom:LineEdit PlaceholderText="Release draft" IsAllowClear="True" />""",
            """DraftTitle.TextChanged += (_, _) => ValidateDraftTitle();""",
            typeof(AtomUI.Desktop.Controls.LineEdit), EditingShowcases.Input),
        Editing("textarea", "Textarea", "Write and clear multiline review notes.",
            """<atom:TextArea MaxLength="160" IsShowCount="True" IsAllowClear="True" />""",
            """ReviewNotes.MaxLength = 160;""",
            typeof(AtomUI.Desktop.Controls.TextArea), EditingShowcases.TextArea),
        Editing("number-field", "Number field", "Enter or step the reviewer count between 1 and 8.",
            """<atom:NumericUpDown Minimum="1" Maximum="8" Increment="1" />""",
            """Reviewers.Value = 3;""",
            typeof(AtomUI.Desktop.Controls.NumericUpDown), EditingShowcases.Number),
        Editing("password-field", "Password field", "Show or hide a sample password without losing the selection.",
            """<atom:LineEdit PasswordChar="●" IsEnableRevealButton="True" />""",
            """Password.IsEnableRevealButton = true;""",
            typeof(AtomUI.Desktop.Controls.LineEdit), EditingShowcases.Password),
        Editing("search-field", "Search field", "Submit a draft search, then clear it.",
            """<atom:SearchEdit PlaceholderText="Search drafts" IsAllowClear="True" />""",
            """Search.SearchRequested += (_, _) => UpdateResults(Search.Text);""",
            typeof(AtomUI.Desktop.Controls.SearchEdit), EditingShowcases.Search),
        Editing("tag-input", "Tag input", "Use commas or Enter to add tags. Backspace removes the last tag.",
            """<atom:Tag Text="design" IsClosable="True" />""",
            """tag.Closed += (_, _) => RemoveTag(tag);""",
            typeof(AtomUI.Desktop.Controls.Tag), EditingShowcases.TagInput),
        Editing("inline-edit", "Inline edit", "Edit the title in place and commit with Enter or cancel with Esc.",
            """<ContentControl x:Name="DraftTitleHost" />""",
            """DraftTitleHost.Content = DraftTitleEditor;""",
            typeof(AtomUI.Desktop.Controls.LineEdit), EditingShowcases.Inline),
        Editing("expanding-search", "Expanding search", "Open search, choose a draft, or cancel with Esc.",
            """<atom:SearchEdit x:Name="DraftSearch" IsAllowClear="True" />""",
            """DraftSearch.SearchRequested += (_, _) => OpenMatch(DraftSearch.Text);""",
            typeof(AtomUI.Desktop.Controls.SearchEdit), EditingShowcases.ExpandingSearch),
        Editing("password-strength", "Password strength", "Watch a sample password meet or lose individual requirements.",
            """<atom:ProgressBar Minimum="0" Maximum="4" />""",
            """Strength.Value = rules.Count(rule => rule.IsMet);""",
            typeof(AtomUI.Desktop.Controls.ProgressBar), EditingShowcases.Strength),
        Editing("phone-input", "Phone input", "Choose a calling country or paste an international number.",
            """<atom:LineEdit PlaceholderText="(201) 555-0123" />""",
            """var e164 = PhoneFormats.ToInternational(country, nationalDigits);""",
            typeof(AtomUI.Desktop.Controls.LineEdit), FormatShowcases.Phone),
        Editing("money-input", "Money input", "Commit an amount and check its exact minor units.",
            """<atom:LineEdit PlaceholderText="1,234.50" />""",
            """var rounded = decimal.Round(amount, precision, MidpointRounding.AwayFromZero);""",
            typeof(AtomUI.Desktop.Controls.LineEdit), FormatShowcases.Money),
        Editing("scrub-input", "Scrub input", "Drag the Width label or enter an expression.",
            """<atom:LineEdit x:Name="WidthEditor" />""",
            """if (ScrubExpression.TryEvaluate(WidthEditor.Text, out var value, out var unit)) Apply(value, unit);""",
            typeof(AtomUI.Desktop.Controls.LineEdit), FormatShowcases.Scrub),
        Editing("shortcut-recorder", "Shortcut recorder", "Record a shortcut, then search the reserved commands.",
            """<atom:Button Content="Record shortcut" />""",
            """var gesture = new KeyGesture(pressed.Key, pressed.KeyModifiers);""",
            typeof(AtomUI.Desktop.Controls.Button), FormatShowcases.Shortcut),
        Editing("select", "Select", "Choose a project from the keyboard or pointer.",
            """<atom:Select PlaceholderText="Choose project" />""",
            """Project.SelectedOption = project;""",
            typeof(AtomUI.Desktop.Controls.Select), SelectionShowcases.Single),
        Editing("combobox", "Combobox", "Filter projects and confirm an option.",
            """<atom:AutoCompleteSearchEdit PlaceholderText="Search projects" />""",
            """Projects.OptionsSource = projectOptions;""",
            typeof(AtomUI.Desktop.Controls.AutoCompleteSearchEdit), SelectionShowcases.Searchable),
        Editing("multi-select", "Multi select", "Add and remove reviewers from the same selection.",
            """<atom:Select Mode="Multiple" IsAllowClear="True" />""",
            """Reviewers.SelectionChanged += (_, _) => UpdateSelection(Reviewers.SelectedOptions);""",
            typeof(AtomUI.Desktop.Controls.Select), SelectionShowcases.Multiple),
        Editing("morph-select", "Morph select", "Reveal density options beneath their anchored trigger.",
            """<atom:Select IsFilterEnabled="True" PlaceholderText="Choose density" />""",
            """(Density.OpenMotion, Density.CloseMotion) = ArcMotion.CreateSelectMorph();""",
            typeof(AtomUI.Desktop.Controls.Select), SelectionShowcases.Morph),
        Editing("chip-group", "Chip group", "Toggle filters individually, including a hidden option.",
            """<atom:CheckableTag Content="Design" />""",
            """Filters.Content = ArcCommandGroup.Create(design, review, release);""",
            typeof(AtomUI.Desktop.Controls.CheckableTag), SelectionShowcases.Chips),
        Editing("checkbox", "Checkbox", "Include archived drafts by clicking or pressing Space.",
            """<atom:CheckBox Content="Include archived drafts" />""",
            """IncludeArchived.IsChecked = true;""",
            typeof(AtomUI.Desktop.Controls.CheckBox), StateShowcases.Check),
        Editing("switch", "Switch", "Toggle draft alerts directly or from code.",
            """<atom:ToggleSwitch />""",
            """DraftAlerts.IsChecked = true;""",
            typeof(AtomUI.Desktop.Controls.ToggleSwitch), StateShowcases.Switch),
        Editing("radio-group", "Radio group", "Select one workspace visibility option.",
            """<atom:RadioButtonGroup><atom:RadioButton Content="Private" /></atom:RadioButtonGroup>""",
            """VisibilityGroup.CheckedItem = PrivateOption;""",
            typeof(AtomUI.Desktop.Controls.RadioButtonGroup), StateShowcases.Radios),
        Editing("segmented-control", "Segmented control", "Choose the period for the summary.",
            """<atom:Segmented SelectedIndex="0" />""",
            """Period.ItemsSource = new[] { "Daily", "Weekly", "Monthly" };""",
            typeof(AtomUI.Desktop.Controls.Segmented), StateShowcases.Segments),
        Editing("rating", "Rating", "Preview a rating, then submit it with the pointer or keyboard.",
            """<atom:Rate Count="5" Value="3" />""",
            """ReviewRating.Value = 3;""",
            typeof(AtomUI.Desktop.Controls.Rate), StateShowcases.Rating),
        Editing("radio-cards", "Radio cards", "Choose a plan with its price and summary in view.",
            """<atom:RadioButtonGroup x:Name="Plans" />""",
            """Plans.CheckedItem = TeamPlan;""",
            typeof(AtomUI.Desktop.Controls.RadioButtonGroup), StateShowcases.RadioCards),
        Editing("toggle-group", "Toggle group", "Choose one alignment and combine text options.",
            """<atom:OptionButtonGroup SelectedIndex="0" />""",
            """Alignment.ItemsSource = new[] { "Left", "Center", "Right" };""",
            typeof(AtomUI.Desktop.Controls.OptionButtonGroup), StateShowcases.Toggles),
        Editing("calendar", "Calendar", "Browse months and choose a date. Sundays are disabled.",
            """<atom:Calendar Fullscreen="False" />""",
            """Planner.DisabledDate = day => day.DayOfWeek == DayOfWeek.Sunday;""",
            typeof(AtomUI.Desktop.Controls.Calendar), DateShowcases.Calendar),
        Editing("date-picker", "Date picker", "Open the current review date, or choose a different day.",
            """<atom:DatePicker Format="yyyy-MM-dd" IsNeedConfirm="True" />""",
            """ReviewDate.SelectedDateTime = new DateTime(2026, 11, 18);""",
            typeof(AtomUI.Desktop.Controls.DatePicker), DateShowcases.Date),
        Editing("time-picker", "Time picker", "Choose a review time in 15-minute steps.",
            """<atom:TimePicker MinuteIncrement="15" IsNeedConfirm="True" />""",
            """ReviewTime.SelectedTime = TimeSpan.FromMinutes(555);""",
            typeof(AtomUI.Desktop.Controls.TimePicker), DateShowcases.Time),
        Editing("date-range-picker", "Date range picker", "Choose and confirm each end of a cross-month review period.",
            """<atom:RangeDatePicker Format="yyyy-MM-dd" IsNeedConfirm="True" />""",
            """Period.RangeStartSelectedDate = start; Period.RangeEndSelectedDate = end;""",
            typeof(AtomUI.Desktop.Controls.RangeDatePicker), DateShowcases.Range),
        Editing("slider", "Slider", "Set opacity or drag the two review-window endpoints.",
            """<atom:Slider IsSnapToTickEnabled="True" TickFrequency="5" />""",
            """ReviewWindow.IsRangeMode = true; ReviewWindow.RangeValues = [25, 70];""",
            typeof(AtomUI.Desktop.Controls.Slider), SliderShowcases.Standard),
        Editing("elastic-slider", "Elastic slider", "Drag volume past an edge, then release.",
            """<atom:Slider Minimum="0" Maximum="100" />""",
            """Preview.RenderTransform = new ScaleTransform();""",
            typeof(AtomUI.Desktop.Controls.Slider), SliderShowcases.Elastic),
        Editing("range-histogram-slider", "Histogram range slider", "Select the review scores to highlight their buckets.",
            """<atom:Slider IsRangeMode="True" />""",
            """Scores.RangeValues = [25, 70];""",
            typeof(AtomUI.Desktop.Controls.Slider), SliderShowcases.Histogram),
        Editing("ruler-slider", "Ruler slider", "Drag the ruler under its marker or use the arrow keys.",
            """<atom:ScrollViewer HorizontalScrollBarVisibility="Hidden" />""",
            """Ruler.Offset = new Vector(selectedTick * tickSpacing, 0);""",
            typeof(AtomUI.Desktop.Controls.ScrollViewer), SliderShowcases.Ruler),
        Editing("tree-view", "Tree view", "Expand a folder and select a draft.",
            """<atom:TreeView />""",
            """SelectedDraft = tree.SelectedItem;""",
            typeof(AtomUI.Desktop.Controls.TreeView), DataShowcases.Tree),
        Editing("pagination", "Pagination", "Move across revision pages or reduce the collection.",
            """<atom:Pagination Total="42" PageSize="5" />""",
            """RevisionPager.Total = revisionCount;""",
            typeof(AtomUI.Desktop.Controls.Pagination), DataShowcases.Pager),
        Editing("filter-toolbar", "Filter toolbar", "Apply title and status filters, then reset them.",
            """<atom:LineEdit PlaceholderText="Filter by title" />""",
            """DraftList.ItemsSource = drafts.Where(MatchesFilters).ToArray();""",
            typeof(AtomUI.Desktop.Controls.LineEdit), DataShowcases.Filters),
        Editing("sortable-data-table", "Sortable data table", "Sort duplicate titles while keeping the draft IDs stable.",
            """<atom:DataGrid CanUserSortColumns="True" LeftFrozenColumnCount="1" />""",
            """Grid.ItemsSource = DataGridLocalSource.Create(rows, descriptor);""",
            typeof(AtomUI.Desktop.Controls.DataGrid), DataShowcases.Sortable),
        Editing("tree-table", "Tree table", "Expand a folder, sort its children, and select drafts.",
            """<atom:DataGrid AutoGenerateColumns="False" />""",
            """TreeGrid.ItemsSource = DataGridLocalSource.Create(visibleRows, descriptor);""",
            typeof(AtomUI.Desktop.Controls.DataGrid), DataShowcases.TreeTable),
        Editing("alert", "Alert", "Open draft history, dismiss the warning, or restore it.",
            """<atom:Alert Type="Warning" IsClosable="True" Message="Review required" />""",
            """Warning.CloseRequest += (_, _) => Warning.IsVisible = false;""",
            typeof(Alert), FeedbackShowcases.Alert),
        Editing("toast", "Toast", "Show a temporary receipt for a saved draft.",
            """<atom:Button Content="Show saved receipt" />""",
            """Messages.Show(new Message("Draft saved", MessageType.Success));""",
            typeof(WindowMessageManager), FeedbackShowcases.Toast),
        Editing("progress", "Progress", "Run a review check and track its completion.",
            """<atom:ProgressBar Maximum="100" Value="0" />""",
            """ReviewProgress.Value = completedPercent;""",
            typeof(AtomUI.Desktop.Controls.ProgressBar), FeedbackShowcases.Progress),
        Editing("skeleton", "Skeleton", "Load and reload a draft review in the same space.",
            """<atom:Skeleton IsLoading="True" IsActive="True" />""",
            """ReviewSkeleton.IsLoading = false;""",
            typeof(Skeleton), FeedbackShowcases.Skeleton),
        Editing("toast-stack", "Toast stack", "Hover over the stack to expand it and dismiss an individual notice.",
            """<atom:WindowNotificationManager IsStackEnabled="True" StackThreshold="2" />""",
            """Notices.Show(new Notification("Copy review", "Ready for the draft owner."));""",
            typeof(WindowNotificationManager), FeedbackShowcases.ToastStack),
        Editing("usage-meter", "Usage meter", "Allocate space and compare used, reserved, and available portions.",
            """<Grid ColumnDefinitions="58*,12*,30*" />""",
            """Meter.ColumnDefinitions[0].Width = new GridLength(used, GridUnitType.Star);""",
            typeof(Grid), FeedbackShowcases.Usage),
        Editing("onboarding-checklist", "Onboarding checklist", "Complete or undo setup steps and collapse their summary.",
            """<atom:Expander Header="0 of 3 complete" IsExpanded="True" />""",
            """ChecklistProgress.Value = Steps.Count(item => item.IsChecked == true);""",
            typeof(AtomUI.Desktop.Controls.Expander), FeedbackShowcases.Checklist),
        Editing("stepper", "Stepper", "Move through the draft, review, and publish stages.",
            """<atom:Steps Current="0" />""",
            """ReviewSteps.Current = nextIndex;""",
            typeof(Steps), FeedbackShowcases.Steps),
        Editing("cookie-consent", "Cookie preferences", "Save optional preferences, use essentials only, or cancel edits.",
            """<atom:ToggleSwitch AutomationProperties.Name="Analytics" />""",
            """SavedAnalytics = Analytics.IsChecked == true;""",
            typeof(AtomUI.Desktop.Controls.ToggleSwitch), FeedbackShowcases.Cookies),
        Editing("announcement-bar", "Announcement bar", "Browse announcements, pause rotation, or dismiss the bar.",
            """<Border ClipToBounds="True" />""",
            """CurrentIndex = (CurrentIndex + step + notices.Count) % notices.Count;""",
            typeof(Border), FeedbackShowcases.Announcement),
        Editing("code-block", "Code block", "Select a line or copy the complete C# snippet.",
            """<atom:TextArea IsReadOnly="True" Lines="5" FontFamily="{x:Static arc:ArcTypography.Code}" />""",
            """await window.Clipboard!.SetTextAsync(Snippet.Text ?? string.Empty);""",
            typeof(TextArea), DocumentShowcases.Code),
        Editing("json-viewer", "JSON viewer", "Find a nested value, browse the changes array, and copy its value or path.",
            """<atom:TreeView Height="240" />""",
            """await window.Clipboard!.SetTextAsync(selected.Value.GetRawText());""",
            typeof(AtomUI.Desktop.Controls.TreeView), DocumentShowcases.Json),
        Editing("mention-input", "Mention input", "Type @ for people or # for channels. Backspace removes a complete mention.",
            """<atom:Mentions Lines="3" />""",
            """Mentions.CandidateTriggered += (_, e) => Mentions.OptionsSource = e.TriggerChar == "#" ? Channels : People;""",
            typeof(Mentions), DocumentShowcases.Mention),
        Editing("rich-text-editor", "Rich text editor", "Format selected text, use a Markdown shortcut, or type / for block commands.",
            """<rich:RichEditor AllowImages="False" AllowTables="False" />""",
            """string markdown = ArcDocumentMarkdown.Write(Editor.Document!);""",
            typeof(AvaloniaRichEditor.Controls.RichEditor), DocumentShowcases.RichText),
        Editing("signature-pad", "Signature pad", "Draw with the pointer, undo a stroke, or export the signature.",
            """<examples:ArcSignaturePad Width="380" Height="150" />""",
            """Signature.WriteSvg(destination);""",
            typeof(ArcSignaturePad), DocumentShowcases.Signature),
        Editing("animated-counter", "Animated counter", "Roll through a digit count change, then reverse below zero.",
            """<examples:ArcRollingNumber FontSize="38" />""",
            """Counter.Show(value.ToString("N0"), value.CompareTo(previous));""",
            typeof(ArcRollingNumber), MetricShowcases.Counter),
        Editing("metric-card", "Metric card", "Compare the review queue and its trend for a week and a month.",
            """<atom:Statistic Header="Drafts ready for review"><examples:ArcRollingNumber /></atom:Statistic>""",
            """Trend.Text = $"{current - previous:+0;-0} drafts from prior period";""",
            typeof(Statistic), MetricShowcases.Metric),
        Editing("billing-toggle", "Billing toggle", "Switch between monthly and yearly billing to compare prices.",
            """<atom:ToggleSwitch AutomationProperties.Name="Annual billing" />""",
            """MonthlyPrice = AnnualBilling ? standardPrice * 0.8m : standardPrice;""",
            typeof(AtomUI.Desktop.Controls.ToggleSwitch), MetricShowcases.Billing),
        Editing("countdown", "Countdown", "Start a review window, cross the minute boundary, and finish it.",
            """<examples:ArcRollingNumber FontSize="38" />""",
            """if (ReviewClock.TryComplete()) CloseReviewWindow();""",
            typeof(ArcRollingNumber), MetricShowcases.Countdown),
        Editing("text-reveal", "Text reveal", "Replay the segmented text at two widths, in English or Chinese.",
            """<examples:ArcMotionText RevealOnEntry="True" MaxWidth="430" />""",
            """Title.Show("Make room for the ideas taking shape."); Title.Replay();""",
            typeof(ArcMotionText), TextMotionShowcases.Reveal),
        Editing("in-view-title", "In-view title", "Scroll the review queue until its title enters the viewport.",
            """<examples:ArcMotionText RevealOnEntry="True" />""",
            """Title.Show("Ready for editorial review");""",
            typeof(ArcMotionText), TextMotionShowcases.InView),
        Editing("text-morph", "Text morph", "Change the status quickly and watch the text surface follow its width.",
            """<examples:ArcMotionText MotionEffect="Morph" />""",
            """Status.Show("Ready for editorial review");""",
            typeof(ArcMotionText), TextMotionShowcases.Morph),
        Editing("text-shimmer", "Text shimmer", "Start and stop the moving highlight while keeping the current text.",
            """<examples:ArcMotionText MotionEffect="Shimmer" />""",
            """Status.SetShimmering(isChecking);""",
            typeof(ArcMotionText), TextMotionShowcases.Shimmer),
        Editing("slot-text", "Slot text", "Roll a word or a signed number and replace the target before it stops.",
            """<examples:ArcRollingNumber RollLetters="True" MatchFromRight="False" />""",
            """Reels.Show("READY", direction: 1);""",
            typeof(ArcRollingNumber), TextMotionShowcases.Slot),
        Editing("color-picker", "Color picker", "Edit color and alpha, compare immediate and confirmed changes, or adjust gradient stops.",
            """<atom:ColorPicker IsNeedConfirm="True" IsAlphaEnabled="True" IsFormatEnabled="True" />""",
            """ColorPicker.ValueChanged += (_, args) => PreviewColor = args.NewColor;""",
            typeof(AtomUI.Desktop.Controls.ColorPicker), ColorShowcase.Create),
        Editing("sparkline", "Sparkline", "Compare two review weeks and probe the values along the line.",
            """<examples:ArcPlot Height="100" />""",
            """Sparkline.Show(size => BuildWeek(size, reviews));""",
            typeof(ArcPlot), ChartShowcases.Sparkline),
        Editing("gauge", "Gauge", "Adjust readiness or select a marked value on the gauge.",
            """<examples:ArcPlot Height="205" />""",
            """Angle = 135 + readiness * 270 / 100;""",
            typeof(ArcPlot), ChartShowcases.Gauge),
        Editing("bar-chart", "Bar chart", "Probe each team and compare with the previous group's totals.",
            """<examples:ArcPlot Height="215" />""",
            """Bars.Show(size => BuildBars(size, groups));""",
            typeof(ArcPlot), ChartShowcases.Bars),
        Editing("activity-heatmap", "Activity heatmap", "Read a date's activity with the pointer or arrow keys.",
            """<examples:ArcPlot Height="226" />""",
            """var date = firstMonday.AddDays(dayIndex);""",
            typeof(ArcPlot), ChartShowcases.Heatmap),
        Editing("line-chart", "Line chart", "Change the time range, hide a series, and move the crosshair.",
            """<examples:ArcPlot Height="215" />""",
            """LineChart.Show(size => BuildLines(size, range, selectedSeries));""",
            typeof(ArcPlot), ChartShowcases.Lines),
        Editing("donut-chart", "Donut chart", "Select a section and compare the current and previous totals.",
            """<examples:ArcPlot Height="222" KeepProbe="True" />""",
            """Sweep = 360.0 * section.Value / total;""",
            typeof(ArcPlot), ChartShowcases.Donut),
        Editing("streamgraph", "Streamgraph", "Inspect a day across the streams, then isolate the review stream.",
            """<examples:ArcPlot Height="215" />""",
            """Baseline = (Scale - visibleStreams.Sum(stream => stream[day])) / 2;""",
            typeof(ArcPlot), ChartShowcases.Streamgraph),
        Editing("brush-chart", "Brush chart", "Move either range handle to compare selected days with the overview.",
            """<atom:Slider Minimum="0" Maximum="9" IsRangeMode="True" />""",
            """VisibleDays = dailyReviews[start..(end + 1)];""",
            typeof(ArcPlot), ChartShowcases.Brush),
        Editing("ridgeline", "Ridgeline", "Compare review times and read the median and 90th percentile for each group.",
            """<examples:ArcPlot Height="240" />""",
            """var median = Quantile(samples, 0.5); var p90 = Quantile(samples, 0.9);""",
            typeof(ArcPlot), ChartShowcases.Ridgeline),
        Editing("treemap", "Treemap", "Open a group and size its work by draft count or revision minutes.",
            """<examples:ArcPlot Height="215" />""",
            """CellWidth = PlotWidth * childWeight / totalWeight;""",
            typeof(ArcPlot), ChartShowcases.Treemap),
        Editing("waffle-chart", "Waffle chart", "Compare how 100 cells are allocated between review statuses.",
            """<examples:ArcPlot Height="262" KeepProbe="True" />""",
            """Cells = DistributeByLargestRemainder(counts, totalCells: 100);""",
            typeof(ArcPlot), ChartShowcases.Waffle),
        Editing("slope-chart", "Slope chart", "Compare each group's before and after values, then change the data.",
            """<examples:ArcPlot Height="242" />""",
            """Path = new LineGeometry(beforePoint, afterPoint);""",
            typeof(ArcPlot), ChartShowcases.Slope),
        Editing("reorderable-list", "Reorderable list", "Drag a draft by its handle or use Alt and the arrow keys to move it.",
            """<atom:ListBox ItemsSource="{Binding Drafts}" />""",
            """Drafts.Move(oldIndex, newIndex);""",
            typeof(AtomUI.Desktop.Controls.ListBox), CollectionShowcases.Reorder),
        Editing("image-compare", "Image compare", "Drag the divider or use arrow keys to reveal the adjusted cover.",
            """<Grid ClipToBounds="True"><Image /><Image /></Grid>""",
            """Reveal.Rect = new Rect(0, 0, width * fraction, height);""",
            typeof(Image), CollectionShowcases.Compare),
        Editing("carousel", "Carousel", "Swipe between covers or use the carousel arrows.",
            """<atom:Carousel IsSwipeEnabled="True" IsInfinite="False" />""",
            """Covers.Next();""",
            typeof(AtomUI.Desktop.Controls.Carousel), CollectionShowcases.Carousel),
        Editing("card-stack", "Card stack", "Pull a card to the side to discard it, then restore the same draft.",
            """<Canvas Width="380" Height="186" />""",
            """Drafts.Insert(0, discarded.Pop());""",
            typeof(Card), CollectionShowcases.CardStack),
        Editing("timeline", "Timeline", "Append events on the next day and check their chronological order.",
            """<atom:Timeline />""",
            """var days = history.OrderBy(item => item.At).GroupBy(item => item.At.Date);""",
            typeof(AtomUI.Desktop.Controls.Timeline), CollectionShowcases.Timeline),
        Editing("chat-thread", "Chat thread", "Send a message with an attachment, react, or simulate a reply.",
            """<atom:TextArea PlaceholderText="Write a message" />""",
            """Messages.Add(new ChatMessage(id, sender, time, text, attachment, false));""",
            typeof(TextArea), CollectionShowcases.Chat),
        Editing("comment-thread", "Comment thread", "Quote, reply, edit a comment, or resolve and reopen its thread.",
            """<atom:Mentions Lines="3" />""",
            """Comments.Add(new DiscussionComment(id, parentId, author, text));""",
            typeof(Mentions), CollectionShowcases.Comments),
        Editing("file-dropzone", "File drop zone", "Drop review files or open the system picker, then check the accepted and rejected files.",
            """<atom:UploadDropZone><atom:UploadDefaultDropArea /></atom:UploadDropZone>""",
            """await Upload.SelectFilesAsync(cancellationToken);""",
            typeof(UploadDropZone), FileDropShowcase.Create),
        Editing("command-palette", "Command palette", "Filter grouped commands, move the selection, then run the highlighted command.",
            """<atom:SearchEdit PlaceholderText="Find a command" />""",
            """SelectedCommand.Execute();""",
            typeof(SearchEdit), WorkspaceShowcases.Palette),
        Editing("notification-center", "Notification center", "Expand a notice group, mark a notice read, and return to the list.",
            """<atom:Drawer Title="Notifications" Placement="Right" />""",
            """UnreadCount = Notifications.Count(notice => !notice.Read);""",
            typeof(Drawer), WorkspaceShowcases.Notifications),
        Editing("file-upload", "File upload", "Queue local files, follow concurrent progress, retry a failed file, or cancel a handoff.",
            """<atom:Upload AutoUpload="True" MaxConcurrentTasks="2" />""",
            """await Upload.EnqueueFilesAsync(files, cancellationToken);""",
            typeof(Upload), WorkspaceShowcases.UploadQueue),
        Editing("otp-input", "OTP input", "Paste the demo code or enter it one digit at a time, then verify it.",
            """<atom:OtpLineEdit Length="6" InputMode="Numeric" />""",
            """VerifyCode(CodeEditor.Text ?? string.Empty);""",
            typeof(OtpLineEdit), WorkspaceShowcases.Otp),
        Editing("signup-form", "Signup form", "Enter account details, meet the password requirements, and accept the demo terms.",
            """<atom:Form FormLayout="Vertical" />""",
            """FirstInvalidField?.Focus();""",
            typeof(Form), AccountShowcases.Signup),
        Editing("sign-in", "Sign in", "Enter an email, retry or cancel the demo code, and open the workspace.",
            """<atom:OtpLineEdit Length="6" />""",
            """AccountStage.Content = CodeEditor.Text == DemoCode ? AccountCard : CodeForm;""",
            typeof(OtpLineEdit), AccountShowcases.SignIn),
        Editing("login-centered", "Centered login", "Try a simulated passkey or continue with the email code.",
            """<atom:Card Header="Sign in to Arc" HorizontalAlignment="Center" />""",
            """await DemoPasskey.CheckAsync(cancellationToken);""",
            typeof(Card), AccountShowcases.Centered),
        Editing("plan-comparison", "Plan comparison", "Compare three plans and update all prices when the billing period changes.",
            """<atom:ToggleSwitch AutomationProperties.Name="Use annual billing" />""",
            """MonthlyEquivalent = AnnualBilling ? MonthlyPrice * 0.8m : MonthlyPrice;""",
            typeof(AtomUI.Desktop.Controls.ToggleSwitch), WorkspaceBlocks.Plans),
        Editing("changelog-feed", "Changelog feed", "Filter updates, expand a release, and copy its summary.",
            """<atom:Expander Header="Version 1.3 · Features" />""",
            """await Clipboard.SetTextAsync(selectedRelease.Summary);""",
            typeof(AtomUI.Desktop.Controls.Expander), WorkspaceBlocks.Changelog),
        Editing("page-header", "Page header", "Scroll the workspace content to compact the header, then switch tabs.",
            """<Grid RowDefinitions="Auto,*" />""",
            """WorkspaceDetails.IsVisible = Viewport.Offset.Y < 52;""",
            typeof(Segmented), WorkspaceBlocks.Header),
        Editing("empty-states", "Empty states", "Switch between four empty states and recover each one.",
            """<atom:Empty Description="No drafts" />""",
            """Preview.Content = currentRecoveryState;""",
            typeof(Empty), WorkspaceBlocks.EmptyStates),
        Editing("comparison-table", "Comparison table", "Scroll the capability matrix and keep the highlighted plan aligned with its header.",
            """<atom:DataGrid Height="280" LeftFrozenColumnCount="1" />""",
            """Grid.ItemsSource = DataGridLocalSource.Create(features, descriptor);""",
            typeof(AtomUI.Desktop.Controls.DataGrid), WorkspaceBlocks.Table),
        Editing("logo-marquee", "Logo marquee", "Watch the repeated marks, pause and resume, or reduce motion to make them static.",
            """<Canvas ClipToBounds="True" />""",
            """Offset.X = (Offset.X - elapsedSeconds * 48) % SequenceWidth;""",
            typeof(Canvas), WelcomeShowcases.LogoMarquee),
        Editing("site-header", "Site header", "Scroll the preview, change sections, and open its menu from the keyboard.",
            """<atom:Segmented />""",
            """HeaderBackdrop.IsVisible = ContentScroll.Offset.Y > 34;""",
            typeof(Segmented), WelcomeShowcases.SiteHeader),
        Editing("site-footer", "Site footer", "Switch the link layout, open a demo resource, or subscribe to the digest.",
            """<StackPanel Orientation="Horizontal" />""",
            """SubscriptionAddresses.Add(emailAddress);""",
            typeof(StackPanel), WelcomeShowcases.SiteFooter),
        Editing("hero-section", "Hero section", "Try the dashboard, workflow, and typography welcome layouts.",
            """<ContentControl Content="{Binding WelcomePreview}" />""",
            """ReviewCount.Show(today.ToString(), direction: 1);""",
            typeof(ContentControl), WelcomeShowcases.Hero),
        Editing("stats-band", "Stats band", "Scroll to reveal the live counts, then hover over a metric for context.",
            """<examples:ArcRollingNumber FontSize="26" />""",
            """Counter.Show(latestCount.ToString(), direction: 1);""",
            typeof(ArcRollingNumber), WelcomeShowcases.Stats),
        Editing("cta-section", "Call to action", "Prepare a review, change reminder settings, or dismiss the notice.",
            """<atom:Segmented />""",
            """await PrepareReviewAsync(pageCancellation);""",
            typeof(AtomUI.Desktop.Controls.Button), WelcomeShowcases.Cta),
        Editing("faq-section", "FAQ section", "Switch the topic and search for a question or answer.",
            """<atom:SearchEdit PlaceholderText="Search this topic" />""",
            """Question.IsExpanded = !string.IsNullOrEmpty(query);""",
            typeof(SearchEdit), SupportShowcases.Faq),
        Editing("contact-section", "Contact section", "Record a demo support request or compare office hours by location.",
            """<atom:Form FormLayout="Vertical" />""",
            """OfficeTime = TimeZoneInfo.ConvertTimeBySystemTimeZoneId(sampleTime, zone);""",
            typeof(Form), SupportShowcases.Contact),
        Editing("blog-grid", "Article collection", "Filter articles, open a page, and return to the same position.",
            """<atom:Pagination PageSize="2" />""",
            """ReadingView.Content = OpenArticle(selectedArticle);""",
            typeof(Pagination), SupportShowcases.Blog),
        Editing("newsletter-signup", "Newsletter signup", "Subscribe with a demo email and watch the newest issue join the front.",
            """<examples:ArcRollingNumber FontSize="24" />""",
            """Issues.Insert(0, new Edition(nextIssue, title));""",
            typeof(ArcRollingNumber), SupportShowcases.Newsletter),
        new("arc-foundation", "Arc design tokens", "Compare resolved colors across appearance and accent choices.",
            """<Border Background="{atom:SharedTokenResource ColorBgContainer}" />""",
            """builder.UseArc();""", [typeof(ArcLanguage)],
            new Uri(GalleryDocumentation.ReferenceRoot + "foundation.css"), GalleryDocumentation.Foundation),
        new("arc-motion-tokens", "Arc motion tokens", "Replay a text reveal in standard, reduced, and off scopes.",
            """<StackPanel arc:ArcMotion.Mode="Reduced" />""",
            """ArcMotion.SetMode(preview, ArcMotionMode.Reduced);""", [typeof(ArcMotion), typeof(ArcMotionPresets)],
            new Uri(GalleryDocumentation.ReferenceRoot + "motion-tokens.ts"), GalleryDocumentation.Motion),
        Native("desktop-layout", "Desktop layout controls", "Browse layout, compact groups, and side panes supplied by AtomUI.",
            """<atom:SplitView />""", DesktopRoleShowcases.LayoutTypes, DesktopRoleShowcases.Layout),
        Native("desktop-selection", "Desktop selection controls", "Try list, tree, date, and transfer selection.",
            """<atom:TreeSelect />""", DesktopRoleShowcases.SelectionTypes, DesktopRoleShowcases.Selection),
        Native("desktop-feedback", "Desktop feedback controls", "Open a message or confirmation, follow a tour, and change feedback states.",
            """<atom:MessageBox Title="Review notice" />""", DesktopRoleShowcases.FeedbackTypes, DesktopRoleShowcases.Feedback),
        Native("desktop-content", "Desktop content controls", "Preview an image, edit a QR value, or turn on border motion.",
            """<atom:QRCode Value="https://example.com/review" />""", DesktopRoleShowcases.ContentTypes, DesktopRoleShowcases.Content)
    ];

    private static GalleryPage Native(string slug, string title, string description, string axaml,
        IReadOnlyList<Type> controls, Func<GalleryPreviewContext, Control> preview) =>
        new(slug, title, description, axaml, "builder.UseDesktopControls();", controls,
            new Uri("https://github.com/AtomUI/AtomUI/tree/f1fe32ec47696bb966a63cd9da18056e0a4ed318/src/AtomUI.Desktop.Controls"), preview);

    private static GalleryPage Editing(string slug, string title, string description, string axaml, string csharp,
        Type control, Func<GalleryPreviewContext, Control> build) =>
        new(slug, title, description, axaml, csharp, [control], new Uri($"https://uiarc.dev/components/{slug}"), build);

    private static GalleryPage ThemeSwitch(string slug, string title, string description, ArcThemeRevealKind kind) =>
        new(slug, title, description,
            """
            <Grid>
                <Border x:Name="ThemeSurface" Background="{atom:SharedTokenResource ColorBgLayout}">
                    <atom:Button x:Name="ThemeButton" Content="Switch theme" HorizontalAlignment="Left" />
                </Border>
                <Image x:Name="PreviousAppearance" />
            </Grid>
            """,
            $$"""
            var reveal = new ArcThemeReveal(ThemeSurface, PreviousAppearance);
            await reveal.PlayAsync(ArcThemeRevealKind.{{kind}}, nextAppearance, ThemeButton,
                token => manager.ApplyAsync(selection.WithAppearance(nextAppearance), token));
            """,
            [typeof(AtomUI.Desktop.Controls.Button)], new Uri($"https://uiarc.dev/components/{slug}"),
            context => ThemeSwitchShowcase.Create(context, kind));

    public static IReadOnlyList<GalleryPage> Find(string? query)
    {
        var filter = query?.Trim();
        if (string.IsNullOrEmpty(filter))
        {
            return s_pages;
        }

        return s_pages.Where(page =>
            page.Title.Contains(filter, StringComparison.OrdinalIgnoreCase) ||
            page.Slug.Contains(filter, StringComparison.OrdinalIgnoreCase) ||
            SearchTerms(page).Contains(filter, StringComparison.OrdinalIgnoreCase))
            .ToArray();
    }

    internal static string SearchTerms(GalleryPage page) => string.Join(" ", page.Controls.Select(control => control.FullName)
        .Concat(s_roleRoutes.Where(role => role.Value == page.Slug).Select(role => role.Key)));

    private static readonly IReadOnlyDictionary<string, string> s_roleRoutes = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        ["Icon"] = "icon-morph", ["Buttons"] = "button", ["ButtonSpinner"] = "number-field",
        ["AutoComplete"] = "combobox", ["Input"] = "input", ["RadioButton"] = "radio-group", ["Switch"] = "switch",
        ["Transfer"] = "desktop-selection", ["AdornerLayer"] = "dialog", ["Flyouts"] = "popover",
        ["Menu"] = "dropdown-menu", ["Message"] = "toast", ["Notifications"] = "toast-stack", ["Popup"] = "popover",
        ["Tooltip"] = "tooltip", ["Primitives/ArrowDecoratedBox"] = "tooltip", ["Badge"] = "badge", ["TabControl/TabStrip"] = "tabs"
    };
}
