// The keyboard on a bar (Karpo.Dock\Dock.Keys.cs, Dock.AppList.cs), where it could be lost or stuck
// (docs\pending\keyboard-bar.md, §NEW-K1 on): where it stands once its bar was built again, where the
// keys go back to, when they are gone, and what a key held down does. All of it rules the dock asks:
// nothing is hooked or pressed here, and no bar is made.

using Karpo.Dock;
using TerraFX.Interop.Windows;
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

    // --- A key held down (§NEW-K4) --------------------------------------------------------------

    /// <summary>
    /// §NEW-K4: a key held down acts once on the bar where its act closes, opens or leaves — Delete held on a
    /// card closed window after window, Esc held left the list and the bar in one go —, as in edit mode.
    /// </summary>
    [Theory]
    [InlineData(VK.VK_DELETE, false)]
    [InlineData(VK.VK_RETURN, false)]
    [InlineData(VK.VK_SPACE, false)]
    [InlineData(VK.VK_ESCAPE, false)]
    [InlineData(VK.VK_APPS, false)]
    [InlineData(VK.VK_F10, true)]
    public void AKeyHeldDownActsOnce(uint vk, bool shift) => Assert.True(TheDock.ActsOnce(vk, shift));

    /// <summary>§NEW-K4: the arrows, Tab, Home and End step on while held, as Windows' own do; F10 alone is no key of the bar's.</summary>
    [Theory]
    [InlineData(VK.VK_LEFT, false)]
    [InlineData(VK.VK_RIGHT, true)]
    [InlineData(VK.VK_UP, false)]
    [InlineData(VK.VK_DOWN, false)]
    [InlineData(VK.VK_TAB, false)]
    [InlineData(VK.VK_TAB, true)]
    [InlineData(VK.VK_HOME, false)]
    [InlineData(VK.VK_END, false)]
    [InlineData(VK.VK_F10, false)]
    public void TheKeysThatMoveStepOnWhileHeld(uint vk, bool shift) => Assert.False(TheDock.ActsOnce(vk, shift));

    /// <summary>
    /// The bar's rule and edit mode's agree on the keys both hear: what acts once here makes nothing of a repeat
    /// there. But for Esc, which acts once here and steps a level out with every repeat there (EditKeys.Of).
    /// </summary>
    [Theory]
    [InlineData(VK.VK_DELETE, false)]
    [InlineData(VK.VK_RETURN, false)]
    [InlineData(VK.VK_SPACE, false)]
    [InlineData(VK.VK_APPS, false)]
    [InlineData(VK.VK_F10, true)]
    [InlineData(VK.VK_LEFT, false)]
    [InlineData(VK.VK_TAB, false)]
    [InlineData(VK.VK_HOME, false)]
    [InlineData(VK.VK_END, false)]
    public void TheBarsHeldKeysAreEditModes(uint vk, bool shift) =>
        Assert.Equal(TheDock.ActsOnce(vk, shift), EditKeys.Of((int)vk, control: false, shift, repeat: true).Act == EditKeyAct.None);

    /// <summary>
    /// §NEW-K4: Delete on a list's last window puts the keys back on the button first — a tab's card counts as
    /// the window it is in —, so they are never in the cards of the app whose button takes its place.
    /// </summary>
    [Fact]
    public void ClosingAListsLastWindowIsKnown()
    {
        Assert.True(TheDock.LastListed([7], closing: 7));
        Assert.True(TheDock.LastListed([7, 7, 7], closing: 7));
        Assert.False(TheDock.LastListed([7, 8], closing: 7));
    }

    // --- The keys in a window list (§NEW-K5) ----------------------------------------------------

    /// <summary>
    /// §NEW-K5: in a window list Home and End are the first and the last card, whichever edge the bar is at —
    /// they went to the bar's first and last button, and the list closed.
    /// </summary>
    [Theory]
    [InlineData(Edge.Bottom)]
    [InlineData(Edge.Top)]
    [InlineData(Edge.Left)]
    [InlineData(Edge.Right)]
    public void HomeAndEndAreTheFirstAndTheLastCard(Edge edge)
    {
        Assert.Equal(TheDock.ListMove.First, TheDock.ListStep(edge, VK.VK_HOME));
        Assert.Equal(TheDock.ListMove.Last, TheDock.ListStep(edge, VK.VK_END));
        // No other key became a move.
        Assert.Equal(TheDock.ListMove.None, TheDock.ListStep(edge, VK.VK_TAB));
        Assert.Equal(TheDock.ListMove.None, TheDock.ListStep(edge, VK.VK_PRIOR));
    }

    /// <summary>
    /// §NEW-K5: Shift+F10 is the menu key, on a card as on a stop: on a card it opened the app's jump list,
    /// where the menu key opens the window's menu. F10 alone is neither.
    /// </summary>
    [Fact]
    public void ShiftF10IsTheMenuKey()
    {
        Assert.True(TheDock.MenuKey(VK.VK_APPS, shift: false));
        Assert.True(TheDock.MenuKey(VK.VK_APPS, shift: true));
        Assert.True(TheDock.MenuKey(VK.VK_F10, shift: true));
        Assert.False(TheDock.MenuKey(VK.VK_F10, shift: false));
        Assert.False(TheDock.MenuKey(VK.VK_RETURN, shift: true));
    }
}
