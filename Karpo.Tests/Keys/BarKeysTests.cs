// The keyboard on a bar (Karpo.Dock\Dock.Keys.cs, Dock.AppList.cs), where it could be lost or stuck
// (docs\pending\keyboard-bar.md, §NEW-K1 on): where it stands once its bar was built again. All of it
// rules the dock asks: nothing is hooked or pressed here, and no bar is made.

using Karpo.Dock;
using TheDock = Karpo.Dock.Dock;

namespace Karpo.Tests.Keys;

public sealed class BarKeysTests
{
    // --- The bar built again (§NEW-K1) ----------------------------------------------------------

    /// <summary>A bar by its stops: Start and a widget's cell, three app buttons, two tray icons and the chevron.</summary>
    private static Func<KeyRegion, IReadOnlyList<Hit>> Bar(int apps = 3, int tray = 2, bool rest = true) => region => region switch
    {
        KeyRegion.Apps => [.. Enumerable.Range(0, apps).Select(Hit.Tile)],
        KeyRegion.Tray => tray == 0 ? [] : [.. Enumerable.Range(0, tray).Select(Hit.Tray), Hit.TrayOverflow],
        _ => rest ? [Hit.Start, Hit.Cell(3, 0)] : [],
    };

    /// <summary>The regions of <paramref name="bar"/> that have stops, Start's first, as KeyStops.Regions lists them.</summary>
    private static List<KeyRegion> Regions(Func<KeyRegion, IReadOnlyList<Hit>> bar) =>
        [.. new[] { KeyRegion.Bar, KeyRegion.Apps, KeyRegion.Tray }.Where(region => bar(region).Count > 0)];

    private static (Hit Stop, KeyRegion Region)? Kept(Hit hit, KeyRegion region, Func<KeyRegion, IReadOnlyList<Hit>> bar) =>
        TheDock.KeptStop(hit, region, Regions(bar), bar);

    /// <summary>The keyboard stays on its stop while the bar still has it, and on the nearest of its region once it has not.</summary>
    [Fact]
    public void TheKeyboardStaysOnItsStopOrTheNearest()
    {
        Assert.Equal((Hit.Tile(1), KeyRegion.Apps), Kept(Hit.Tile(1), KeyRegion.Apps, Bar()));
        // The last app closed: the button before it.
        Assert.Equal((Hit.Tile(2), KeyRegion.Apps), Kept(Hit.Tile(3), KeyRegion.Apps, Bar()));
        Assert.Equal((Hit.Tile(0), KeyRegion.Apps), Kept(Hit.Tile(4), KeyRegion.Apps, Bar(apps: 1)));
        // A tray icon gone: the last stop of the tray.
        Assert.Equal((Hit.TrayOverflow, KeyRegion.Tray), Kept(Hit.Tray(5), KeyRegion.Tray, Bar()));
    }

    /// <summary>
    /// §NEW-K1: the only open app of a bar without pins closed (Win+T, into its window list, Delete): its region
    /// has no stop left. The keyboard goes on to the first region that has one, at its first stop — it used
    /// to lose its place and keep the keys, so Esc, Tab and the arrows did nothing.
    /// </summary>
    [Fact]
    public void ARegionLeftEmptyHandsTheKeyboardToTheNextOne()
    {
        Assert.Equal((Hit.Start, KeyRegion.Bar), Kept(Hit.Tile(0), KeyRegion.Apps, Bar(apps: 0)));
        Assert.Equal((Hit.Tray(0), KeyRegion.Tray), Kept(Hit.Tile(0), KeyRegion.Apps, Bar(apps: 0, rest: false)));
        Assert.Equal((Hit.Tile(0), KeyRegion.Apps), Kept(Hit.Tray(1), KeyRegion.Tray, Bar(tray: 0, rest: false)));
    }

    /// <summary>§NEW-K1: a bar left with no stop at all has nowhere to keep the keyboard: it leaves the bar.</summary>
    [Fact]
    public void ABarWithNoStopLeftLetsTheKeyboardGo() =>
        Assert.Null(Kept(Hit.Tile(0), KeyRegion.Apps, Bar(apps: 0, tray: 0, rest: false)));

    // --- Esc: where the keys go back to (§NEW-K2) -----------------------------------------------

    private const nint Desktop = 99;

    /// <summary>Esc hands the keys to the window that had them, while it is there to take them.</summary>
    [Fact]
    public void TheKeysGoBackToTheWindowThatHadThem() =>
        Assert.Equal(10, TheDock.KeysBackTo(10, [20, 10, 30], Desktop, _ => true));

    /// <summary>
    /// §NEW-K2: the window that had the keys was closed from its own card, or minimized by Enter on its own
    /// button, or there was none (the keys came from one of Karpo's flyouts). The bar used to stay in front
    /// without its ring and take what was typed; now the app window used last that can take the keys gets
    /// them, as Windows goes on to the next window, and the desktop where there is none.
    /// </summary>
    [Fact]
    public void WithItsWindowGoneTheKeysGoToTheNextInLine()
    {
        // 10 was closed and 20 is minimized: 30 is next.
        Assert.Equal(30, TheDock.KeysBackTo(10, [10, 20, 30], Desktop, window => window == 30));
        // No window to go back to: the one used last.
        Assert.Equal(20, TheDock.KeysBackTo(0, [20, 30], Desktop, _ => true));
        // Nothing open, or everything minimized: the desktop.
        Assert.Equal(Desktop, TheDock.KeysBackTo(10, [10, 20], Desktop, _ => false));
        Assert.Equal(Desktop, TheDock.KeysBackTo(0, [], Desktop, _ => true));
        // No desktop either (a dock on a desktop of its own): nothing to hand them to.
        Assert.Equal(0, TheDock.KeysBackTo(0, [], 0, _ => true));
    }

    // --- Another window in front (§NEW-K3) ------------------------------------------------------

    /// <summary>
    /// §NEW-K3: the keyboard leaves a bar once a window that is not Karpo's is in front — a jump list opened by
    /// the keys and put away by a click on another app left the ring on the bar, which then never hid. One of
    /// Karpo's own flyouts in front keeps it (it hands the keys back), and so does nothing in front at all,
    /// between two windows.
    /// </summary>
    [Fact]
    public void TheKeyboardLeavesTheBarForAnotherAppAndNotForKarposOwnWindows()
    {
        Assert.True(TheDock.KeysGone(front: 0x1234, ours: false));
        Assert.False(TheDock.KeysGone(front: 0x1234, ours: true));
        Assert.False(TheDock.KeysGone(front: 0, ours: false));
    }
}
