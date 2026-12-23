// keys: a line's own Left and Right where the line is drawn mirrored (§NEW-K33). A folder's line is painted mirrored in
// Arabic, Urdu and Persian (Mirror.cs): the month's days, a week's, the weather's hours and days and the search's chips
// run from the right. An arrow goes to what stands on its side of the line as it shows, so there Right is the one
// before and Left the one after; Up and Down are what they are in every language. Each line is asked in English and in
// Arabic, by the keys alone as the folder hands them (CellIsland.KeyOn).
//
// Nothing here reaches an account, the network or the index: an empty calendar, the saved weather, a fake index.
// Needs Direct2D: KARPO_UI_TESTS=1.

using Karpo.Core;
using Karpo.Dock;
using Karpo.Dock.Weather;
using Karpo.Dock.WinSearch;
using Karpo.Tests.Forecasts;
using Karpo.Tests.Islands;
using Karpo.Tests.Localization;
using Karpo.Tests.Searching;
using TerraFX.Interop.Windows;
using Mods = Karpo.Dock.QuickSettings.Controls.Mods;

namespace Karpo.Tests.Folders;

[Collection(InLanguage.Collection)]
public sealed class MirroredKeysTests
{
    /// <summary>The languages asked, and which way Right goes along a line in each: on (+1), or back where it is mirrored.</summary>
    private static readonly (string Language, int Right)[] Ways = [("en", 1), ("ar", -1)];

    /// <summary>A Wednesday in the middle of its month: a week and a day either way stay in it.</summary>
    private static readonly DateTime Wednesday = new(2026, 6, 17, 12, 0, 0);

    /// <summary>The month: Right is the day after, and in Arabic the day before, which stands at its right; Down the week under in both.</summary>
    [UiFact]
    public void TheMonthsArrowsGoToTheDayOnTheirSide() =>
        AtAWednesday(gfx =>
        {
            foreach (var (language, right) in Ways)
            {
                using var spoken = InLanguage.Use(language);
                using var month = new MonthTile($"{ListFormPictures.Owner}/f/month", ListKind.Month.New(), gfx, new Config());
                var today = DateOnly.FromDateTime(Wednesday);
                Assert.Equal(today, month.Picked);
                Assert.True(month.KeyOn(VK.VK_RIGHT, WidgetSurface.List));
                Assert.Equal(today.AddDays(right), month.Picked);
                Assert.True(month.KeyOn(VK.VK_LEFT, WidgetSurface.List));
                Assert.True(month.KeyOn(VK.VK_LEFT, WidgetSurface.List));
                Assert.Equal(today.AddDays(-right), month.Picked);
                Assert.True(month.KeyOn(VK.VK_DOWN, WidgetSurface.List));
                Assert.Equal(today.AddDays(7 - right), month.Picked);
                Assert.True(month.KeyOn(VK.VK_UP, WidgetSurface.List));
                Assert.Equal(today.AddDays(-right), month.Picked);
            }
        });

    /// <summary>The week's and the day's views: Right is the day after, and in Arabic the day before.</summary>
    [UiFact]
    public void TheCalendarViewsArrowsGoToTheDayOnTheirSide() =>
        AtAWednesday(gfx =>
        {
            foreach (var (language, right) in Ways)
            {
                using var spoken = InLanguage.Use(language);
                foreach (var word in new[] { "weekView", "dayView" })
                {
                    using var view = new CalendarViewTile($"{ListFormPictures.Owner}/f/{word}", new CellItem { Kind = word }, gfx, new Config());
                    var today = DateOnly.FromDateTime(Wednesday);
                    Assert.Equal(today, view.Picked);
                    Assert.True(view.KeyOn(VK.VK_RIGHT, WidgetSurface.List), $"{language}, {word}: Right");
                    Assert.Equal(today.AddDays(right), view.Picked);
                    Assert.True(view.KeyOn(VK.VK_LEFT, WidgetSurface.List), $"{language}, {word}: Left");
                    Assert.True(view.KeyOn(VK.VK_LEFT, WidgetSurface.List), $"{language}, {word}: Left");
                    Assert.Equal(today.AddDays(-right), view.Picked);
                }
            }
        });

    /// <summary>
    /// The weather's strips walked by Left and Right — the hours' graph, the hours' list, the days in columns (Compact)
    /// and the days' graph. Read in English, Right goes from the first on to the last; in Arabic the same strip stands
    /// the other way round, so Left reads it in that order and Right comes onto it at its last, the one at the left
    /// end. The days down a list (Full) are walked by Up and Down in both.
    /// </summary>
    [UiFact]
    public void TheWeathersStripsAreWalkedTheWayTheyShow() =>
        Offscreen.OnStaThread(gfx => SavedWeather.AtAFixedTime(() =>
        {
            var strips = new (string Name, Func<WeatherLineTile> Make)[]
            {
                ("the hours", () => Weather(ListKind.WeatherHours, (key, island) => new WeatherHoursTile(key, island, gfx, new Config()))),
                ("the hours' list", () => Weather(ListKind.WeatherHoursList, (key, island) => new WeatherHoursListTile(key, island, gfx, new Config()))),
                ("the days in columns", () => Weather(ListKind.WeatherDays, (key, island) => new WeatherDaysTile(key, island, gfx, new Config()), LineSize.Compact)),
                ("the days' graph", () => Weather(ListKind.WeatherDaysGraph, (key, island) => new WeatherDaysGraphTile(key, island, gfx, new Config()))),
            };
            foreach (var (name, make) in strips)
            {
                List<int> read;
                using (InLanguage.Use("en"))
                {
                    using var strip = make();
                    read = Walked(strip, VK.VK_RIGHT);
                    Assert.True(read.Count >= 3, $"{name}: too few stops to tell the way");
                    Assert.Equal(read.AsEnumerable().Reverse(), Walked(strip, VK.VK_LEFT));
                }
                using (InLanguage.Use("ar"))
                {
                    using var strip = make();
                    Assert.Equal(read, Walked(strip, VK.VK_LEFT));
                    // Onto it from its right end, where it starts: on to the second, back, and off it again.
                    Assert.True(strip.KeyOn(VK.VK_RIGHT, WidgetSurface.List), name);
                    Assert.Equal(read[^1], strip.Lighted.Keyed);
                    Assert.True(strip.KeyOn(VK.VK_RIGHT, WidgetSurface.List), name);
                    Assert.Equal(read[^2], strip.Lighted.Keyed);
                    Assert.True(strip.KeyOn(VK.VK_LEFT, WidgetSurface.List), name);
                    Assert.True(strip.KeyOn(VK.VK_LEFT, WidgetSurface.List) is false, name);
                    Assert.Equal(0, strip.Lighted.Keyed);
                }
            }

            foreach (var (language, _) in Ways)
            {
                using var spoken = InLanguage.Use(language);
                using var days = Weather(ListKind.WeatherDays, (key, island) => new WeatherDaysTile(key, island, gfx, new Config()));
                var down = Walked(days, VK.VK_DOWN);
                Assert.True(down.Count >= 3, $"{language}: too few days to tell the way");
                Assert.Equal(down.AsEnumerable().Reverse(), Walked(days, VK.VK_UP));
                Assert.False(days.KeyOn(VK.VK_RIGHT, WidgetSurface.List));
                Assert.False(days.KeyOn(VK.VK_LEFT, WidgetSurface.List));
            }
        }));

    /// <summary>The stops <paramref name="key"/> walks <paramref name="strip"/> through from none, until the keys are the folder's again.</summary>
    private static List<int> Walked(WeatherLineTile strip, int key)
    {
        var seen = new List<int>();
        while (strip.KeyOn(key, WidgetSurface.List))
        {
            seen.Add(strip.Lighted.Keyed);
            Assert.True(seen.Count < 200, "the keys never left the line");
        }
        return seen;
    }

    /// <summary>The search's chips: Ctrl+Right is the chip after, and in Arabic the chip before, which stands at its right.</summary>
    [UiFact]
    public void TheSearchsChipsAreSteppedTheWayTheyShow() =>
        Offscreen.OnStaThread(gfx =>
        {
            foreach (var (language, right) in Ways)
            {
                using var spoken = InLanguage.Use(language);
                var fakes = new WinSearchFakes();
                var cell = ListKind.WinSearch.New();
                using var line = new WinSearchLine(Config.IslandKey(ListFormPictures.Owner, cell.Id), cell, gfx, new Config(), fakes.Sources, new WinSearchHistory(), static (_, _, _) => null);
                line.StandIn(ListWidgets.Of(ListKind.WinSearch));
                line.Ticks = static () => 1_000;
                line.After = static (_, _) => { };
                line.Visible(true);
                fakes.Pump();
                foreach (var typed in "pa")
                {
                    Assert.True(line.CharOn(typed, WidgetSurface.List));
                }
                fakes.Pump();
                var chips = line.Chips();
                Assert.True(chips.Count >= 3, "too few chips to tell the way");
                Assert.Null(line.Chip);

                WinSearchLine.Held = Mods.Control;
                try
                {
                    // From "All", the first: Right goes on to the second, and mirrored round to the last.
                    Assert.True(line.KeyOn(VK.VK_RIGHT, WidgetSurface.List));
                    fakes.Pump();
                    Assert.Equal(right > 0 ? Next(null) : Before(null), line.Chip);
                    Assert.True(line.KeyOn(VK.VK_LEFT, WidgetSurface.List));
                    fakes.Pump();
                    Assert.Null(line.Chip);
                    Assert.True(line.KeyOn(VK.VK_LEFT, WidgetSurface.List));
                    fakes.Pump();
                    Assert.Equal(right > 0 ? Before(null) : Next(null), line.Chip);
                    // Ctrl+Tab is the next in every language.
                    var from = line.Chip;
                    Assert.True(line.KeyOn(VK.VK_TAB, WidgetSurface.List));
                    fakes.Pump();
                    Assert.Equal(Next(from), line.Chip);
                }
                finally
                {
                    WinSearchLine.Held = null;
                }
            }
        });

    /// <summary>Every filter the keys step through, "All" (null) first, as the line keeps them (WinSearchLine.Steps).</summary>
    private static readonly WinSearchCategory?[] Steps = [null, .. WinSearchQuery.Filters.Select(category => (WinSearchCategory?)category)];

    private static WinSearchCategory? Next(WinSearchCategory? chip) => Steps[(Array.IndexOf(Steps, chip) + 1) % Steps.Length];

    private static WinSearchCategory? Before(WinSearchCategory? chip) => Steps[(Array.IndexOf(Steps, chip) + Steps.Length - 1) % Steps.Length];

    /// <summary>A weather line over the saved answer, at <paramref name="size"/> where one is given.</summary>
    private static T Weather<T>(ListKind kind, Func<string, WidgetItem, T> make, LineSize? size = null)
        where T : WeatherLineTile
    {
        var island = kind.New();
        island.Weather = SavedWeather.Options();
        if (size is { } chosen)
        {
            island.Size = chosen;
        }
        island.Normalize();
        var line = make(Config.IslandKey(null, island.Id), island);
        line.Source = SavedWeather.Source();
        return line;
    }

    /// <summary><paramref name="body"/> on a made-up Wednesday, over an empty calendar: no account is read.</summary>
    private static void AtAWednesday(Action<Gfx> body) =>
        Offscreen.OnStaThread(gfx =>
        {
            var clock = Clock.Now;
            var calendars = CalendarIsland.Made;
            Clock.Now = () => Wednesday;
            CalendarIsland.Made = new CalendarStore();
            try
            {
                body(gfx);
            }
            finally
            {
                CalendarIsland.Made = calendars;
                Clock.Now = clock;
            }
        });
}
