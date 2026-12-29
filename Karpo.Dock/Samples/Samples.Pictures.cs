// §808: what the add page's gallery shows in place of what only a running PC has: a track playing, a minute of a machine's
// readings, the tray's icons, a few status icons; and in place of what is the person's own, notifications, copies, notes and
// tasks, screen time, networks and devices. A picture's alone (LookStand): the ghost over a bar and a widget put in show
// the PC's own.

using Karpo.Core;
using Karpo.Dock.QuickSettings;
using Karpo.Dock.QuickSettings.Services;

namespace Karpo.Dock;

internal static partial class Samples
{
    [ThreadStatic]
    private static bool pictured;

    /// <summary>Whether a widget made now on this thread is for a picture of the gallery.</summary>
    public static bool Pictured => pictured;

    /// <summary>Everything made on this thread until it ends shows a picture's samples; what stood before stands again after.</summary>
    public static IDisposable Picture() => new PictureScope();

    private sealed class PictureScope : IDisposable
    {
        private readonly (bool, MediaStand?, Func<IIndicatorSource>?, NotificationStore?, ClipboardStore?, Func<ScreenTimeSnapshot>?, QuickSources?, Func<IBatterySource>?, Func<ISoundSource>?) was =
            (pictured, MediaIsland.Stand, IndicatorSources.Made, NotificationPartTile.Stand, ClipboardLine.Stand, ScreenTimeFaceDrawing.Stand, QuickPageTile.Sources, BatteryIsland.Made, SoundParts.Made);

        public PictureScope()
        {
            pictured = true;
            MediaIsland.Stand = Track();
            IndicatorSources.Made = static () => new SampleIndicators(Indicated());
            NotificationPartTile.Stand = Notifications();
            ClipboardLine.Stand = Copies();
            ScreenTimeFaceDrawing.Stand = Days;
            QuickPageTile.Sources = QuickSources.Samples;
            BatteryIsland.Made = static () => new SampleBattery();
            SoundParts.Made = static () => new SampleSound();
        }

        public void Dispose() =>
            (pictured, MediaIsland.Stand, IndicatorSources.Made, NotificationPartTile.Stand, ClipboardLine.Stand, ScreenTimeFaceDrawing.Stand, QuickPageTile.Sources, BatteryIsland.Made, SoundParts.Made) = was;
    }

    /// <summary>A picture's notifications: four of three apps, this morning's.</summary>
    public static NotificationStore Notifications()
    {
        WpnRow Row(long id, int minutes, string app, string title, string body) =>
            new(id, Clock.Now().AddMinutes(-minutes).ToFileTimeUtc(), 0, app, title, body, null);
        return NotificationStore.Holding(
        [
            Row(4, 3, "Mail", "Anna Keller", "Slides for Thursday"), // not-ui: a sample
            Row(3, 12, "Calendar", "Team meeting", "10:00–10:30"), // not-ui: a sample
            Row(2, 38, "Mail", "Lena Brunner", "Lunch at 12:30?"), // not-ui: a sample
            Row(1, 65, "Photos", "New memories", "A weekend in Lucerne"), // not-ui: a sample
        ], static app => (app, null));
    }

    /// <summary>A picture's clipboard: three copies.</summary>
    public static ClipboardStore Copies() => ClipboardStore.Holding(
    [
        new("sample-1", ClipKind.Text, "Meet at the station at 9:12", null, Pinned: false), // not-ui: a sample
        new("sample-2", ClipKind.Text, "https://www.example.com/tickets", null, Pinned: false), // not-ui: a sample
        new("sample-3", ClipKind.Text, "Milk, bread, apples", null, Pinned: false), // not-ui: a sample
    ]);

    /// <summary>A picture's screen time: a fortnight of Windows' own apps, today's morning so far.</summary>
    public static ScreenTimeSnapshot Days()
    {
        var today = DateOnly.FromDateTime(Clock.Now());
        var windir = Environment.GetEnvironmentVariable("WINDIR") ?? @"C:\Windows";
        double[] hours = [6.5, 7.2, 5.1, 0.6, 8.1, 7.7, 6.9, 7.4, 5.8, 1.2, 0.4, 7.9, 6.3, 2.75];
        double[] shares = [0.55, 0.3, 0.15];
        var log = new ScreenTimeLog();
        for (var index = 0; index < hours.Length; index++)
        {
            var day = log.Ensure(today.AddDays(index - (hours.Length - 1)));
            day.Total = TimeSpan.FromHours(hours[index]);
            for (var app = 0; app < shares.Length; app++)
            {
                day.Apps[Path.Combine(windir, TrayApps[app])] = TimeSpan.FromHours(hours[index] * shares[app]);
            }
        }
        return new ScreenTimeSnapshot(today, log);
    }

    /// <summary>The track a picture's Now playing plays.</summary>
    public static MediaStand Track() => new(Title: "Clair de lune", Artist: "Claude Debussy", AppName: "Spotify", // not-ui: a sample
        Position: TimeSpan.FromSeconds(102), Duration: TimeSpan.FromSeconds(301), CanSeek: true);

    /// <summary>What a picture's status icons say: the microphone in use, the location asked for, Do not disturb.</summary>
    public static IndicatorState Indicated() => new() { Microphone = ["Teams"], Location = ["Maps"], DoNotDisturb = true }; // not-ui: a sample

    /// <summary>The apps whose icons a picture's tray shows: Windows' own, on every PC.</summary>
    public static readonly string[] TrayApps = ["explorer.exe", "System32\\Taskmgr.exe", "System32\\notepad.exe"];

    /// <summary>A minute of a quiet machine put into <paramref name="graph"/>, one reading a second, the same on every PC.</summary>
    public static void Reading(PerformanceIsland graph, Metric metric)
    {
        const double Mega = 1 << 20;
        const ulong Giga = 1UL << 30;
        var middle = metric switch
        {
            Metric.Memory => 0.56,
            Metric.Gpu => 0.21,
            Metric.Disk => 0.12,
            _ => 0.32,
        };
        // Memory hardly moves; the others swing about their middle.
        var swing = metric == Metric.Memory ? 0.02 : middle * 0.6;
        for (var second = 0; second < 64; second++)
        {
            var wave = (0.6 * Math.Sin(second * 0.37)) + (0.4 * Math.Sin((second * 0.91) + 1));
            var share = middle + (swing * wave);
            graph.Feed((float)share, (6 + (4 * wave)) * Mega, (0.9 + (0.5 * wave)) * Mega,
                new MemoryReading((uint)Math.Round(share * 100), 16 * Giga, (ulong)((1 - share) * 16 * Giga)), (3 + (2 * wave)) * Mega, (1.2 + (0.8 * wave)) * Mega);
        }
    }
}
