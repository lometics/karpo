// This PC's position asked for as seldom as it can be (docs\widgets.md §815).

using Karpo.Dock;

namespace Karpo.Tests.Forecasts;

public sealed class DeviceLocatorTests
{
    private static readonly (double, double)? Zurich = (47.37, 8.54);

    private DateTime now = new(2027, 1, 1, 12, 0, 0, DateTimeKind.Utc);
    private int asked;

    private DeviceLocator Locator(bool wouldAsk, (double, double)? answer, bool quiet = false) =>
        new(() => wouldAsk, _ => { asked++; return Task.FromResult(answer); }, () => now, quiet);

    [Fact]
    public async Task APositionIsEveryWidgetsForHalfAnHour()
    {
        var locator = Locator(wouldAsk: false, Zurich);
        Assert.Null(locator.Last);
        for (var widget = 0; widget < 5; widget++)
        {
            Assert.Equal(Zurich, await locator.Where(default));
        }
        Assert.Equal((1, Zurich), (asked, locator.Last));
        now += DeviceLocator.Holds;
        Assert.Equal(Zurich, await locator.Where(default));
        Assert.Equal(2, asked);
    }

    [Fact]
    public async Task ThePersonIsAskedOnceInARunWhateverTheyAnswer()
    {
        var locator = Locator(wouldAsk: true, answer: null);
        for (var time = 0; time < 5; time++)
        {
            Assert.Null(await locator.Where(default));
            now += TimeSpan.FromHours(1);
        }
        Assert.Equal(1, asked);
    }

    [Fact]
    public async Task AStageRunNeverAsksThePerson()
    {
        Assert.Null(await Locator(wouldAsk: true, Zurich, quiet: true).Where(default));
        Assert.Equal(0, asked);
        // Answered already, it may read it.
        Assert.Equal(Zurich, await Locator(wouldAsk: false, Zurich, quiet: true).Where(default));
    }

    [Fact]
    public async Task WidgetsAskingAtOnceAskTogether()
    {
        var answer = new TaskCompletionSource<(double, double)?>();
        var locator = new DeviceLocator(() => true, _ => { asked++; return answer.Task; }, () => now);
        var all = Enumerable.Range(0, 4).Select(_ => locator.Where(default)).ToList();
        answer.SetResult(Zurich);
        Assert.All(await Task.WhenAll(all), at => Assert.Equal(Zurich, at));
        Assert.Equal(1, asked);
    }

    [Theory]
    [InlineData(-100, 0u)]
    [InlineData(-72, 56u)]
    [InlineData(-50, 100u)]
    [InlineData(-30, 100u)]
    [InlineData(-120, 0u)]
    public void AWiFiSignalIsItsQuality(int dbm, uint quality) => Assert.Equal(quality, SystemStatus.QualityOf(dbm));
}
