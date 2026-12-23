# The bar's keyboard: dead ends found by the keyboard audit (pending entries for docs\widgets.md)

Entries for the end of `docs\widgets.md`, kept here until they are numbered. The code cites them as `§NEW-K1` to
`§NEW-K8`. All of them are about the keyboard on a bar (Win+T, Win+B; `Dock.Keys.cs`, `Dock.AppList.cs`, §362
item 7, §470).

## §NEW-K1 A region left without a stop hands the keyboard on; a bar left without any gives the keys back (2026-12-23)

The keyboard audit, on a bar with no pins and one open app: Win+T, the arrow into its window list, Delete. The
window closed, its button went, and from then on no key did anything: not Esc, not Tab, not the arrows. The bar
still had the keys; only a click elsewhere or Win+B got out of it.

`DockWindow.KeepKeyFocus` finds the keyboard's stop again after every build of the bar. Where its region had no
stop left it took the ring away and nothing else: the bar stayed the one the keys were on (`Dock.keyed`) and in
front, with no stop for a key to act on (`KeysKey` answers none then).

- **Another region has stops**: the keyboard goes on to the first region along the bar that has one, at its first
  stop (`Dock.KeptStop`), as Tab would have taken it there. A screen reader is told, as for any move.
- **The bar has no stop at all**: the keyboard leaves the bar and the keys go back to the window that had them
  (`LeaveKeys`, as Esc; §NEW-K2 says where they go when that window is gone).

The rule a build keeps the keyboard by is one function now (`KeptStop`: the same stop, else the nearest app
button, else its region's last, else the next region), so the tests reach all of it.

Tests: `BarKeysTests.TheKeyboardStaysOnItsStopOrTheNearest`, `ARegionLeftEmptyHandsTheKeyboardToTheNextOne`,
`ABarWithNoStopLeftLetsTheKeyboardGo`. By hand (Karpo the taskbar, no pins, one app open): Win+T, the arrow into
the list, Delete: the ring is on Start (or the first stop the bar has); Esc gives the keys back.

## §NEW-K2 Esc never leaves the bar in front without the keys (2026-12-23)

The keyboard audit: Win+T from an app, the arrow onto its window's card, Delete, Esc. The ring went and nothing
came to the front: the bar kept the foreground without showing it, and what was typed next went nowhere until a
click. The same after Enter on the button of the app the keys came from (which minimizes it) and Esc — the
keys went to the minimized window —, and whenever the keys had come onto the bar from one of Karpo's own flyouts,
which is no window to go back to. Once the bar was in front that way, the next Win+T and Esc ended there again.

`LeaveKeys` gave the keys back only to the window `EnterKeys` had kept, and only while it was still a window;
otherwise it did nothing. Now the window they go to is decided by one rule (`Dock.KeysBackTo`):

1. the window that had them, while it is there, in sight and not minimized;
2. else the app window used last that is (`Apps.Recency`, this desktop's), brought forward as a click on its
   button brings it (`Apps.Activate`) — what Windows itself goes on to when a window closes or is minimized;
3. else the desktop (`GetShellWindow`), as `Desktops` leaves an empty desktop.

So Esc on the bar always ends with the keys somewhere a person can see.

Tests: `BarKeysTests.TheKeysGoBackToTheWindowThatHadThem`, `WithItsWindowGoneTheKeysGoToTheNextInLine`. By hand:
Win+T from Notepad with another window open, Up, Delete, Esc: the other window is in front and typing reaches it;
with nothing else open, the desktop has the keys (an arrow moves its selection).

## §NEW-K3 The ring leaves a bar whose keys went to another app (2026-12-23)

The keyboard audit: Win+T, the menu key on an app button (its jump list opens and has the keys), then a click on
another app, or the Windows key. The jump list closed and the ring stayed on the bar, which no longer had the
keys. A bar that hides by itself stayed in sight for good (a bar the keyboard is on is kept up, `KeptUp`), and the
next Win+T counted as pressed "again" and went to the second button. The same after Enter on an app button, a
click on a card of its window list, or Win+N while the ring was on the bar: each brings a window forward.

The keyboard left a bar in one place only: the bar's own WM_ACTIVATE (`KeysDeactivated`). That misses two cases.
A flyout the bar handed the keys to is one of Karpo's own windows, so the keyboard rightly stays (§470: the bar
keeps the keys through Karpo's own windows), and when that flyout then loses them to another app the bar is told
nothing: it was not active any more. And while the dock is handling a message of its own (`busy`), a message sent
to a bar in the middle of it goes by unread: the bar's deactivation as its own Enter brings an app forward is one.

Now the foreground watch (`FrontWatch`, EVENT_SYSTEM_FOREGROUND, which the full screen look already hears and
which is kept for afterwards while the dock is busy) ends it too: when a window comes to the front that is not
one of Karpo's own, the keyboard leaves the bar it was on (`Dock.KeysFrontChanged`, `KeysGone`), nothing handed
back, since the keys are already where the person put them. One of Karpo's flyouts in front changes nothing, as
before, and nothing in front (between two windows) is waited out.

Tests: `BarKeysTests.TheKeyboardLeavesTheBarForAnotherAppAndNotForKarposOwnWindows`. By hand, a bar that hides
by itself: Win+T, the menu key, click another window: the jump list and the ring go and the bar hides; Win+T,
Enter on an app: the ring goes as the app comes forward; Win+T, the menu key, Esc: the ring is still on the button.
