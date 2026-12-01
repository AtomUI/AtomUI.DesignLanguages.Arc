using AtomUI.Desktop.Controls;
using AtomUI.Icons.AntDesign;
using Avalonia.Automation;
using Avalonia.Controls;

namespace ThemeArcGallery.Features.Community;

internal sealed partial class CommunityPageView : UserControl
{
    internal CommunityPageView() => InitializeComponent();

    internal void UpdateLanguage(Func<string, string> label)
    {
        AboutAtomUI.Text = label("About AtomUI");
        VisionLabel.Text = label("Vision:");
        VisionText.Text = label("To become a world-class provider of productivity software");
        MissionLabel.Text = label("Mission:");
        MissionText.Text = label("Make digital world builders more efficient");
        SetLinkLabel(HomePage, label("Home Page"), new GlobalOutlined());
        SetLinkLabel(CommunityGiteeLink, "Gitee", new GiteeOutlined());
        SetLinkLabel(CommunityAtomUIGitHubLink, "GitHub", new GithubOutlined());
        SetLinkLabel(ArcRepo, label("Arc UI Repo"), new BranchesOutlined());
        IncubationEyebrow.Text = label("INCUBATION SUPPORT");
        IncubationTitle.Text = label("AtomUI OSS joins the TLAIC open-source incubation program");
        IncubationDescription.Text = label("Supported by TLAIC, AtomUI OSS continues to advance cross-platform desktop software, open-source community operations, and the developer ecosystem.");
        IncubationPointOpenSource.Text = label("Open-source incubation");
        IncubationPointEcosystem.Text = label("Ecosystem building");
        IncubationPointLicense.Text = label("Open licensing");
        WeChatOfficial.Text = label("WeChat Press");
        TelegramGroup.Text = "Telegram";
        WeChatGroup.Text = label("WeChat Group");
        QQGroup.Text = label("QQ Group");
        NoticesTitle.Text = label("Arc UI Attribution & Licensing");
        NoticesDescription.Text = label("AtomUI.DesignLanguages.Arc is an independent Apache-2.0 implementation inspired by Arc UI. Examples adapted from Arc Library are MIT-licensed, and Inter is licensed under SIL OFL 1.1.");
        InterLicenseLink.Content = label("Inter License");
    }

    private static void SetLinkLabel(HyperLinkButton link, string label, PathIcon icon)
    {
        link.Content = new CommunityLinkLabel(label, icon);
        AutomationProperties.SetName(link, label);
    }
}

internal sealed record CommunityLinkLabel(string Label, PathIcon Icon);
