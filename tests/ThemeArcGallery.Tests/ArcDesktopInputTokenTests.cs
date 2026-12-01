using AtomUI.DesignLanguages.Arc;
using AtomUI.Desktop.Controls;
using AtomUI.Theme;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using Avalonia.Media;
using Xunit;

namespace ThemeArcGallery.Tests;

public sealed class ArcDesktopInputTokenTests
{
    [Fact]
    public void InputFamilyHasAConcreteRuleForEachPlannedTerminal()
    {
        Type[] expected =
        [
            typeof(AutoCompleteSearchEditToken), typeof(AutoCompleteTextAreaToken), typeof(AutoCompleteToken),
            typeof(CalendarToken), typeof(LunarCalendarToken), typeof(CascaderToken), typeof(CheckBoxToken),
            typeof(ComboBoxToken), typeof(DatePickerToken), typeof(RangeDatePickerToken),
            typeof(DateViewerToken), typeof(RangeDateViewerToken), typeof(LineEditToken), typeof(SearchEditToken),
            typeof(TextAreaToken), typeof(TextBoxToken), typeof(MentionsToken), typeof(NumericUpDownToken),
            typeof(OtpLineEditToken), typeof(RadioButtonToken), typeof(RateToken), typeof(SegmentedToken),
            typeof(SelectToken), typeof(SliderToken), typeof(ToggleSwitchToken),
            typeof(RangeTimePickerToken), typeof(TimePickerToken), typeof(TreeSelectToken), typeof(UploadToken)
        ];
        foreach (var tokenType in expected)
        {
            ArcDesktopTokenTestFixture.FindRule(tokenType);
        }
    }

    [Theory]
    [InlineData(ThemeAppearance.Light, "#1D1D1D", "#FFFFFF", "#1D1D1D")]
    [InlineData(ThemeAppearance.Dark, "#E8E8E8", "#141414", "#868686")]
    public void FieldsPickersAndSelectionReadTheEffectiveAppearance(ThemeAppearance appearance,
        string switchTrack, string switchThumb, string sliderFill)
    {
        var language = new ArcLanguage();
        var variant = new DesignVariant(language.Axes.DefaultStyle, appearance, DesignDensity.Default, DesignIdiom.Desktop);
        var global = new DesignToken();
        var arc = new ArcToken();
        language.DefineSeeds(in variant, global, arc);
        language.DeriveLanguage(in variant, global, arc);
        var context = new TokenEvaluationContext<ArcToken>(variant, arc);
        language.DeriveGlobal(in context, global);

        var edit = ArcDesktopTokenTestFixture.Evaluate<LineEditToken>(in context, global);
        Assert.Equal(14d, edit.InputFontSize);
        Assert.Equal(arc.BorderStrong, global.InputActiveBorderColor);
        Assert.Equal(11d, global.InputPadding.Left);

        var select = ArcDesktopTokenTestFixture.Evaluate<SelectToken>(in context, global);
        Assert.Equal(arc.ControlOnSubtle, select.OptionSelectedBg);
        Assert.Equal(global.ColorText, select.OptionSelectedColor);
        Assert.Equal(36d, select.OptionHeight);
        Assert.Equal(global.InputPadding, select.SingleModePadding);
        Assert.Equal(32d, select.MultipleItemHeight);

        var viewer = ArcDesktopTokenTestFixture.Evaluate<RangeDateViewerToken>(in context, global);
        Assert.Equal(304d, viewer.PanelWidth);
        Assert.Equal(arc.ControlOnSubtle, viewer.CellRangeBg);
        Assert.Equal(global.ColorText, viewer.CellRangeColor);

        var toggle = ArcDesktopTokenTestFixture.Evaluate<ToggleSwitchToken>(in context, global);
        Assert.Equal((42d, 24d, 3d), (toggle.TrackMinWidth, toggle.TrackHeight, toggle.TrackPadding));
        Assert.Equal(Color.Parse(switchTrack), toggle.TrackCheckedBg);
        Assert.Equal(Color.Parse(switchThumb), toggle.HandleCheckedBg);
        var slider = ArcDesktopTokenTestFixture.Evaluate<SliderToken>(in context, global);
        Assert.Equal(Color.Parse(sliderFill), slider.TrackBg);
        Assert.Equal((22d, 6d), (slider.ThumbCircleSize, slider.RailSize));
    }
}
