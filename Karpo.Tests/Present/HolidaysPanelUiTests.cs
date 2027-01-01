// §554: the public holidays set on the real dock's settings panel, Karpo.exe --stage on a desktop of its own, driven as the
// pointer and the keys drive it (PanelPopupPlaceTests.Probe): §682 Add a country unfolded under its line, a country found by
// its name and clicked; the new calendar's region its dropdown, unfolded under its line too, a state clicked; the config the
// dock writes holding each. A stage run's config is its own (isolated): no holidays are fetched, nothing reaches the network.

using System.Text.Json.Nodes;
using Karpo.Core;
using Karpo.Dock;
using Karpo.Tests.Islands;
using TerraFX.Interop.Windows;
using Xunit.Abstractions;
using static Karpo.Tests.Present.PanelPopupPlaceTests;

namespace Karpo.Tests.Present;

public sealed class HolidaysPanelUiTests(ITestOutputHelper output)
{
    private static readonly string Holidays = "Karpo/@" + S.SettingsGeneralHeader + "/" + S.SettingsSectionsServices + "/" + S.CoreHolidaysName;

    /// <summary>The calendars the dock's config file holds now, a country and a region each.</summary>
    private static List<(string, string)> Calendars(Probe probe) =>
        JsonNode.Parse(probe.ConfigText())?["holidays"]?["calendars"] is JsonArray calendars
            ? [.. calendars.Select(each => ((string?)each?["country"] ?? "", (string?)each?["region"] ?? ""))]
            : [];

    /// <summary>The choice at <paramref name="at"/> of the open picker of row <paramref name="key"/> (its first in sight for none) clicked, and the config let be written.</summary>
    private static void Pick(Probe probe, string key, int? at, (string, string) calendar)
    {
        // A cell is named by its choice's place in the whole list, whatever is typed.
        var cell = at is { } choice ? probe.Seek(PanelHitKind.Act, $"{key}/{PanelPickers.BodyKey}#{choice}")
            : probe.Picker(key).First(spot => spot.Key.StartsWith(PanelHitKind.Act + ":", StringComparison.Ordinal));
        probe.Click(cell.Center);
        var until = Environment.TickCount64 + 5000;
        while (!Calendars(probe).Contains(calendar) && Environment.TickCount64 < until)
        {
            probe.Pump(100);
        }
        Assert.Equal([calendar], Calendars(probe));
    }

    [UiFact]
    public void ACountryAddedAndItsRegionPicked() => Drive(output, Edge.Bottom, null, probe =>
    {
        probe.Open();
        probe.Click(probe.Seek(PanelHitKind.Head, Holidays).Center);

        // Add a country: "Germ" finds Germany first.
        var add = Holidays + "/" + S.CoreHolidaysAdd;
        probe.Unfold(PanelHitKind.Pop, add);
        probe.Find(add, "Germ");
        Pick(probe, add, null, ("DE", ""));

        // Its region its dropdown: Bayern, after the whole country.
        var region = Holidays + "/" + HolidayPlaces.Name("DE") + "/" + S.SettingsHolidaysRegionHeader;
        probe.Unfold(PanelHitKind.Pop, region);
        var bayern = HolidayPlaces.Regions("DE").ToList().FindIndex(each => each.Code == "DE-BY");
        Assert.True(bayern >= 0, "Germany has no DE-BY");
        Pick(probe, region, bayern + 1, ("DE", "DE-BY"));
        Assert.Empty(probe.Menus());
    }, dress: config => config.Holidays = null);
}
