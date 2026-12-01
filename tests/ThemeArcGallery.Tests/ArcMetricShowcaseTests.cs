using ArcDesktopExamples;
using AtomUI.DesignLanguages.Arc;
using Avalonia.Automation.Peers;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Xunit;
using Button = AtomUI.Desktop.Controls.Button;
using Statistic = AtomUI.Desktop.Controls.Statistic;
using ToggleSwitch = AtomUI.Desktop.Controls.ToggleSwitch;

namespace ThemeArcGallery.Tests;

public sealed class ArcMetricShowcaseTests
{
    [AvaloniaFact]
    public async Task CounterReversesAnActiveWheelAndAnnouncesTheLatestFormattedValue()
    {
        using var scene = new GalleryScenario("animated-counter");
        var number = Assert.Single(scene.Controls<ArcRollingNumber>());
        var originalWidth = number.Bounds.Width;
        Assert.Equal("995", number.DisplayText);
        scene.Click(Command(scene, "Show 1,024"));
        Assert.Equal("1,024", number.DisplayText);
        Assert.True(number.IsRolling);
        Assert.True(number.Bounds.Width > originalWidth);
        await scene.Until(() => number.WheelPosition(0) is > 6 and < 13);
        var reversePoint = scene.Center(Command(scene, "Show −12"));
        scene.Window.MouseMove(reversePoint);
        scene.Window.MouseDown(reversePoint, MouseButton.Left);
        var motionPosition = number.WheelPosition(0);
        scene.Window.MouseUp(reversePoint, MouseButton.Left);
        var resumed = number.WheelPosition(0);
        scene.Flush();
        Assert.Equal("-12", number.DisplayText);
        Assert.Equal("-12", ControlAutomationPeer.CreatePeerForElement(number)!.GetName());
        Assert.InRange(Math.Abs(resumed - motionPosition), 0, 1.5);
        await scene.Until(() => !number.IsRolling);
        Assert.Equal(2, (number.WheelPosition(0) % 10 + 10) % 10);
        Assert.True(number.Bounds.Width < originalWidth);

        scene.Click(Command(scene, "Show 986"));
        Assert.True(number.IsRolling);
        scene.Window.SetMotionMode(ArcMotionMode.Reduced);
        scene.Flush();
        Assert.False(number.IsRolling);
        Assert.Equal("986", number.DisplayText);
        Assert.Equal(6, (number.WheelPosition(0) % 10 + 10) % 10);
    }

    [AvaloniaFact]
    public async Task MetricCardUpdatesValueUnitAndTrendFromTheSamePeriod()
    {
        using var scene = new GalleryScenario("metric-card");
        var metric = Assert.Single(scene.Controls<Statistic>());
        var number = Assert.IsType<ArcRollingNumber>(metric.Content);
        Assert.True(number.IsEffectivelyVisible);
        Assert.Equal("148", number.DisplayText);
        Assert.True(scene.Shows("+16 drafts from prior week"));
        var period = Command(scene, "Show monthly activity");
        scene.Click(period);
        Assert.Equal("262", number.DisplayText);
        Assert.True(scene.Shows("−23 drafts from prior month"));
        await scene.Until(() => !number.IsRolling);
        Assert.Equal("262", ControlAutomationPeer.CreatePeerForElement(number)!.GetName());
        Assert.Equal("Show weekly activity", period.Content);
        scene.Click(period);
        Assert.Equal("148", number.DisplayText);
        Assert.True(scene.Shows("+16 drafts from prior week"));
    }

    [AvaloniaFact]
    public async Task BillingSwitchSynchronizesPriceSavingsAndChargeAcrossQuickToggles()
    {
        using var scene = new GalleryScenario("billing-toggle");
        var selector = Assert.Single(scene.Controls<ToggleSwitch>());
        var price = Assert.Single(scene.Controls<ArcRollingNumber>());
        Assert.Equal("$12.00", price.DisplayText);
        Assert.True(scene.Shows("Billed monthly"));
        Assert.False(scene.Shows("Save 20%"));
        scene.Click(selector);
        Assert.True(selector.IsChecked);
        Assert.Equal("$9.60", price.DisplayText);
        Assert.True(scene.Shows("Save 20%"));
        Assert.True(scene.Shows("Billed annually · $115.20 total"));
        scene.Click(selector);
        Assert.False(selector.IsChecked);
        Assert.Equal("$12.00", price.DisplayText);
        Assert.False(scene.Shows("Save 20%"));
        await scene.Until(() => !price.IsRolling);
        Assert.Equal("$12.00", ControlAutomationPeer.CreatePeerForElement(price)!.GetName());
    }

    [AvaloniaFact]
    public async Task CountdownCrossesTheMinuteBoundaryCompletesAndStopsOnNavigation()
    {
        var time = new ManualTime();
        var clock = new ArcCountdownClock(time);
        clock.Start(TimeSpan.FromSeconds(62));
        Assert.Equal(62, clock.SecondsRemaining);
        time.Advance(TimeSpan.FromSeconds(3));
        Assert.Equal(59, clock.SecondsRemaining);
        Assert.False(clock.TryComplete());
        time.Advance(TimeSpan.FromSeconds(59));
        Assert.Equal(0, clock.SecondsRemaining);
        Assert.True(clock.TryComplete());
        Assert.False(clock.TryComplete());

        using var scene = new GalleryScenario("countdown");
        var digits = Assert.Single(scene.Controls<ArcRollingNumber>());
        scene.Click(Command(scene, "Start countdown"));
        Assert.True(scene.Shows("Review window open"));
        scene.Click(Command(scene, "Advance 3 seconds"));
        Assert.StartsWith("00:5", digits.DisplayText);
        scene.Click(Command(scene, "Finish review window"));
        Assert.Equal("00:00", digits.DisplayText);
        Assert.True(scene.Shows("Review window closed"));
        Assert.False(Command(scene, "Advance 3 seconds").IsEnabled);
        await scene.Until(() => !digits.IsRolling);
        scene.Click(Command(scene, "Start again"));
        Assert.Equal("01:02", digits.DisplayText);
        scene.Window.NavigateToPage("start");
        scene.Flush();
        Assert.False(digits.IsRolling);
        await Task.Delay(1100, TestContext.Current.CancellationToken);
        Assert.Equal("01:02", digits.DisplayText);
    }

    private static Button Command(GalleryScenario scene, string label) =>
        Assert.Single(scene.Controls<Button>(), item => Equals(item.Content, label));

    private sealed class ManualTime : TimeProvider
    {
        private long _timestamp;

        public override long TimestampFrequency => TimeSpan.TicksPerSecond;

        public override long GetTimestamp() => _timestamp;

        internal void Advance(TimeSpan elapsed) => _timestamp += elapsed.Ticks;
    }
}
