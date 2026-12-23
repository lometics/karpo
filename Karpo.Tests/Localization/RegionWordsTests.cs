// §NEW-L2: the names and the formats a region has come from Windows (RegionFormats, Nls), not from
// .NET's culture, which is the invariant one in the dock and in these tests: Sunday first, "Monday",
// "Dec", "14:05" and a decimal point for everybody.

using Karpo.Dock.Panels;

namespace Karpo.Tests.Localization;

public sealed class RegionWordsTests
{
    [Theory]
    [InlineData("de-DE", DayOfWeek.Wednesday, "Mittwoch")]
    [InlineData("fr-FR", DayOfWeek.Sunday, "dimanche")]
    [InlineData("en-US", DayOfWeek.Monday, "Monday")]
    public void ADayIsNamedAsItsRegionNamesIt(string region, DayOfWeek day, string name) =>
        Assert.Equal(name, RegionFormats.DayName(day, region));

    /// <summary>An alarm's days: a row a day, the week as Karpo starts it, each named as the region names it.</summary>
    [Fact]
    public void AnAlarmsDaysAreTheRegionsFromTheDayKarposWeeksStartOn()
    {
        string[] Days(OptionDevices? devices) =>
            [.. OptionRows.Of(ListKind.Alarm.New(), devices).Where(row => row.Key.StartsWith(OptionRows.AlarmDay, StringComparison.Ordinal)).Select(row => row.Title)];

        string[] From(DayOfWeek first) => [.. AlarmDays.From(first).Select(day => RegionFormats.DayName(day))];

        Assert.Equal(From(DayOfWeek.Monday), Days(new OptionDevices { FirstDay = DayOfWeek.Monday }));
        Assert.Equal(From(DayOfWeek.Saturday), Days(new OptionDevices { FirstDay = DayOfWeek.Saturday }));
        // Nobody said: the region's own first day, which .NET's invariant culture had as Sunday everywhere.
        Assert.Equal(From(RegionFormats.FollowedFirstDay()), Days(null));
    }

    /// <summary>A chart's month under its axis, in the region's short name.</summary>
    [Fact]
    public void AMonthsShortNameIsTheRegions()
    {
        Nls.Region = "de-DE";
        try
        {
            Assert.Equal("Dez", Nls.ShortMonthName(12).TrimEnd('.'));
            Assert.NotEqual("Oct", Nls.ShortMonthName(10));
        }
        finally
        {
            Nls.Region = null;
        }
        Assert.Equal(12, Enumerable.Range(1, 12).Select(Nls.ShortMonthName).Where(name => name.Length > 0).Distinct().Count());
    }

    /// <summary>The region's time has no seconds, and its day without a year and its month of a year say which month.</summary>
    [Fact]
    public void ATimeADayAndAMonthAreWrittenByTheRegion()
    {
        var at = new DateTime(2026, 10, 9, 14, 5, 37);

        Assert.DoesNotContain("37", RegionFormats.ShortTime(at), StringComparison.Ordinal);
        Assert.Contains("05", RegionFormats.ShortTime(at), StringComparison.Ordinal);
        Assert.Contains("9", RegionFormats.MonthDay(at), StringComparison.Ordinal);
        Assert.DoesNotContain("2026", RegionFormats.MonthDay(at), StringComparison.Ordinal);
        Assert.Contains("2026", RegionFormats.YearMonth(at), StringComparison.Ordinal);
        Assert.EndsWith(RegionFormats.ShortTime(at), RegionFormats.ShortDateAndTime(at), StringComparison.Ordinal);
    }
}
