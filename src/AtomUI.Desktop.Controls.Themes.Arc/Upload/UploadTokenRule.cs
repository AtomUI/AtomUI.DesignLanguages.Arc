using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class UploadTokenRule : IControlTokenRule<ArcToken, UploadToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<UploadToken> target)
    {
        var global = target.Global;
        var own = target.Own;
        own.ActionsColor = global.ColorIcon;
        own.PictureCardSize = global.ControlHeightLG * 2;
        own.TextListItemMargin = new Thickness(0, global.SizeXS, 0, 0);
        own.TextListNamePadding = new Thickness(global.SizeXS, 0);
        own.TextListItemPadding = new Thickness(global.SizeXS, global.SizeXXS);
        own.TextListProgressLineHeight = 2;
        own.TextListProgressPadding = new Thickness(
            own.TextListItemPadding.Left + global.IconSize + own.TextListNamePadding.Left, 0,
            own.TextListItemPadding.Right, 0);
        own.UploadThumbnailSize = global.ControlHeightSM;
        own.DragIconSize = global.ControlHeightSM;
        own.DragIconMargin = new Thickness(0, 0, 0, global.SizeSM);
        own.DragHeaderMargin = new Thickness(0, 0, 0, global.SizeXXS);
        own.PictureListItemMargin = new Thickness(global.LineWidth, global.SizeXS, global.LineWidth, 0);
        own.PictureListPreviewerSize = global.SizeXXL;
    }
}
