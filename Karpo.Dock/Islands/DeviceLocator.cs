// This PC's position, and the rules of asking Windows for it (docs\widgets.md §815; the person, 2027-01-01: "karpo asks my
// precise location every 5 seconds or so … try to minimize that").
//
// Windows 11 asks the person "let Karpo access your precise location?" the first time a program that has no answer yet asks for
// the position, and for the Wi-Fi networks and connection too (a network's address tells where a PC is). A program installed
// anew, as every test build's package is, has no answer yet. So:
//
//   nothing asks at Karpo's start: the Wi-Fi bars are read without it (SystemStatus.SignalOf), the networks only once their
//   page is opened (WindowsWifi.Scan); a widget that shows the weather, the air, the tides, the earthquakes or the sun here asks
//   once in a run of Karpo, whatever was answered; a stage run (Stage.On) never does;
//   a position is every widget's for half an hour, and asked for once at a time.

using Karpo.Core;
using Karpo.Dock.Weather;
using Windows.Devices.Geolocation;
using Windows.Security.Authorization.AppCapabilityAccess;

namespace Karpo.Dock;

/// <summary>weather: whether Windows would ask the person before it answers (the top of DeviceLocator.cs).</summary>
internal static class LocationConsent
{
    /// <summary>Whether asking Windows for the position, or for the Wi-Fi networks, would show its question now. Asking this never does.</summary>
    public static bool WouldAsk
    {
        get
        {
            try
            {
                return AppCapability.Create("location").CheckAccess() == AppCapabilityAccessStatus.UserPromptRequired;
            }
            catch (Exception error) when (error is not OutOfMemoryException)
            {
                // A Windows that does not know the question does not ask it.
                return false;
            }
        }
    }
}

/// <summary>weather: this PC's position for every widget that follows it, asked for as seldom as it can be (the top of this file).</summary>
internal sealed class DeviceLocator(Func<bool> wouldAsk, Func<CancellationToken, Task<(double Latitude, double Longitude)?>> ask, Func<DateTime> utc, bool quiet = false)
{
    /// <summary>How long a position is this PC's: a forecast's place does not change sooner.</summary>
    internal static readonly TimeSpan Holds = TimeSpan.FromMinutes(30);

    /// <summary>The most one asking takes, the person's answer not waited for longer.</summary>
    private static readonly TimeSpan Longest = TimeSpan.FromMinutes(1);

    private readonly object gate = new();
    private (double Latitude, double Longitude, DateTime Utc)? last;
    private Task<(double Latitude, double Longitude)?>? asking;
    private bool asked;

    public static DeviceLocator Shared { get; } = new(() => LocationConsent.WouldAsk, FromWindows, Clock.RealUtc, Stage.On);

    /// <summary>The position last had, however long ago; null before any.</summary>
    public (double Latitude, double Longitude)? Last
    {
        get
        {
            lock (gate)
            {
                return last is { } at ? (at.Latitude, at.Longitude) : null;
            }
        }
    }

    /// <summary>This PC's position, null where Windows gives none or would have to ask the person once more.</summary>
    public Task<(double Latitude, double Longitude)?> Where(CancellationToken cancel)
    {
        lock (gate)
        {
            if (last is { } at && utc() - at.Utc < Holds)
            {
                return Task.FromResult<(double Latitude, double Longitude)?>((at.Latitude, at.Longitude));
            }
            if (asking is not { IsCompleted: false })
            {
                if (wouldAsk())
                {
                    if (quiet || asked)
                    {
                        return Task.FromResult<(double Latitude, double Longitude)?>(null);
                    }
                    asked = true;
                }
                asking = Task.Run(Ask, CancellationToken.None);
            }
            return asking.WaitAsync(cancel);
        }
    }

    private async Task<(double Latitude, double Longitude)?> Ask()
    {
        try
        {
            using var stop = new CancellationTokenSource(Longest);
            var found = await ask(stop.Token).ConfigureAwait(false);
            if (found is (var latitude, var longitude))
            {
                lock (gate)
                {
                    last = (latitude, longitude, utc());
                }
            }
            return found;
        }
        catch (Exception error) when (error is not OutOfMemoryException)
        {
            Console.Error.WriteLine($"Karpo: this PC's position not found: {error.GetType().Name}");
            return null;
        }
    }

    /// <summary>The position as Windows gives it to desktop apps where its location is on; null otherwise.</summary>
    private static async Task<(double Latitude, double Longitude)?> FromWindows(CancellationToken cancel)
    {
        if (await Geolocator.RequestAccessAsync().AsTask(cancel).ConfigureAwait(false) != GeolocationAccessStatus.Allowed)
        {
            return null;
        }
        var locator = new Geolocator { DesiredAccuracy = PositionAccuracy.Default };
        var position = await locator.GetGeopositionAsync(Holds, TimeSpan.FromSeconds(15)).AsTask(cancel).ConfigureAwait(false);
        var point = position.Coordinate.Point.Position;
        return (point.Latitude, point.Longitude);
    }
}
