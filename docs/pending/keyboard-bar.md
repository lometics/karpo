# The bar's keyboard: dead ends found by the keyboard audit (pending entries for docs\widgets.md)

Entries for the end of `docs\widgets.md`, kept here until they are numbered. The code cites them as `§NEW-K1` to
`§NEW-K7`. All of them are about the keyboard on a bar (Win+T, Win+B; `Dock.Keys.cs`, `Dock.AppList.cs`, §362
item 7, §470). Two things they leave open are at the end.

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

## §NEW-K4 A key held down acts once on the bar, but for the keys that move (2026-12-23)

The keyboard audit: Win+T, the arrow onto a window's card, Delete held a moment too long. Window after window
closed, and when the last one of an app nothing pins went, its button with it, the keys were found on the first
card of the app that took its place — and the next repeat closed that app's window too. Esc held put the list
away and left the bar in one go; Space held on a switch flipped it back and forth; Enter held on a button of
several windows put its list up and away again.

The bar's keys never read whether a key was a repeat (bit 30 of WM_KEYDOWN's lParam), which edit mode's have
read since its keymap was written (`EditKeys.cs`: "a press that removes, copies, pastes, opens or selects again
with every repeat is a key stuck, not a wish").

- **The rule** (`Dock.ActsOnce`): Enter, Space, Delete, Esc, the menu key and Shift+F10 act once a press; their
  repeats are taken and do nothing. The arrows, Tab, Home and End step on while held, as Windows' own do.
  Edit mode's rule for the same keys, but for Esc: there it steps a level out with every repeat, here one press
  is one level — the list away, or the bar left — because the level after the bar is another app's window.
  The same holds for a key still down as the keys come back to the bar: Enter held on a jump list's row, or Esc
  on a flyout the bar opened, no longer acts on the button behind it.
- **Delete on a list's last window** puts the keys back on the button before it asks the window to close
  (`Dock.LastListed`; a tab's card counts as the window it is in). Where the button goes with its window, the
  button that takes its place has the keys and shows its list, as any button the keys come onto does, and they
  are not in its cards. (Where it was the bar's last button the keys go to the one before it, §NEW-K1, whose list
  is not put up until an arrow comes onto it: a build of the bar moves the ring and opens nothing.)

Not the bar's to stop: a key held as a folder or a menu opens repeats into that folder or menu, which has the keys
by then.

Tests: `BarKeysTests.AKeyHeldDownActsOnce`, `TheKeysThatMoveStepOnWhileHeld`, `TheBarsHeldKeysAreEditModes`,
`ClosingAListsLastWindowIsKnown`. By hand: three Notepads, Win+T, Up, Delete held: one closes; let go and press
again for the next.

## §NEW-K5 In a window list, Shift+F10 opens the window's menu and Home and End are the first and the last card (2026-12-23)

The keyboard audit, with the keys on a window's card (Win+T, the arrow into the list):

- **Shift+F10** opened the app's jump list. The menu key beside it opened the window's own menu, as §362 item 7
  says ("the menu key opens its window's menu"), and §470 has the two as one key ("Menu key, Shift+F10"). The
  list's keys (`Dock.ListKey`) knew the menu key alone, so Shift+F10 fell through to the button under the list.
  Both ask through one rule now (`Dock.MenuKey`), on a card as on a stop.
- **Home and End** went to the bar's first and last button and the list closed. In the cards they are the cards'
  now: the first and the last (`ListMove.First`, `Last`, from `Dock.ListStep`), as §470 has Home and End for the
  thing the keys are in ("the first, the last stop of the region or the line"). On the button they are the
  bar's, as before.

Tests: `BarKeysTests.HomeAndEndAreTheFirstAndTheLastCard`, `ShiftF10IsTheMenuKey`; the arrows' cases stay in
`AppButtonRulesTests.AnArrowMovesInTheListByTheBarsEdge`. By hand: three windows of one app, Win+T, Up, End: the
last card is lit; Home: the first; Shift+F10: Restore, Move, Size, … Close of that window.

## §NEW-K6 The menu key opens a widget's menu at the widget, and on "…" and the tray's chevron it is their right click (2026-12-23)

The keyboard audit: Win+T, Tab to the widgets, the menu key on the clock. Its menu opened wherever the mouse
pointer happened to be along the bar — at the other end of it, with the pointer there — and not at the clock the
ring was on. Start's menu and an app's jump list opened at their own buttons.

`Dock.Context`, the right click, hung a widget's menu (its own rows, `IWidgetMenu`; its menu at rest,
`OptionsFlyout`) from the pointer's place along the bar (`DockWindow.PointerAnchor`), which is right for a right
click and wrong for the keys: the point `KeyAct` handed it, the stop's middle, was never read. `Context` now
takes `keys`, and asked by them hangs the menu from the stop itself (`DockWindow.Anchor(hit)`, the middle of its
inner side), as Start's and an app's are. The pointer's right click is as it was.

**"…" and the tray's chevron.** The menu key on either opened its list, as Enter does. §470 has the menu key as
"the right click (`Dock.Context`) on any stop", and their right click is their widget's menu (the app buttons',
the tray's). The menu key opens that now, at the stop; Enter and Space open the list as before.

No test: which point a menu is handed is wiring between `KeyAct` and `Context`. By hand: the pointer at the far
left of a bar, Win+T, Tab to the widgets on the right, the menu key: the menu stands over the widget with the
ring; Win+B, the menu key on the chevron: the tray's menu, Enter: the hidden icons.

For the screen reader's lane: UI Automation's "Menu" act calls `Context` the same way (`Dock.Uia.cs`, `ActFor`)
and still opens a widget's menu at the pointer; it wants `keys: true` there.

## §NEW-K7 Edit mode ends the bar's keys and never begins them (2026-12-23)

The keyboard audit, two ways into the same muddle:

- **Win+T or Win+B in edit mode.** A ring came onto an app button or the tray beside edit mode's own focus, and
  no key moved it: a bar being arranged hands its keys to edit mode (`Dock.EditKey`) before the bar's own are
  asked. It stayed until edit mode ended.
- **Win+T, then Win+Alt+Enter** (the taskbar's settings, §520). Edit mode began with the ring still on the
  button. And it took the window in front as the one to go back to, which was the bar itself, the keys being on
  it: Esc out of edit mode then left the bar in front, no ring on it, no window with the keys, and typing went
  nowhere.

Now:

- The bar's keys never begin on a bar being arranged (`Dock.EnterKeys`, and `EnterKeysAt`, the screen reader's
  way in): Win+T and Win+B do nothing in edit mode, whose keys are its own (§470: Tab, the arrows, F6).
- Edit mode beginning ends them (`Dock.KeysToEdit`, from `BeginEdit`): the ring goes, a list they held with it,
  nothing handed back, as edit mode takes the keys next. Where their bar was in front, edit mode goes back, as
  it ends, to the window the keys would have gone back to (`KeysBack`, §NEW-K2: the one that had them, else the
  next in line), not to the bar.
- Beside it, the keys going from one display's bar to another's (Win+T with the pointer on the other display)
  put away the list they held on the first, as leaving a bar does: it stayed up over a bar without the ring.

No test of its own: the guards are one condition each, and where the keys go back to is `KeysBackTo`'s
(`BarKeysTests.TheKeysGoBackToTheWindowThatHadThem`, `WithItsWindowGoneTheKeysGoToTheNextInLine`). By hand:
Notepad in front, Win+T, Win+Alt+Enter: edit mode, no ring on the app button; Esc, Esc: Notepad has the keys
and types. In edit mode, Win+T: nothing.

## Left open

Nothing is recorded for either, so neither was changed:

- **Enter on an app button of several windows whose list is already up** (the keys on it, Win+T) only puts the
  list away, as the next click on such a button does (`TileClicked`); a second Enter opens it again. §362 item 1
  decided what a click on such a button does; nothing says what Enter does while the keys hold the list up.
- **Win+T and Win+B in edit mode** do nothing (§NEW-K7). They could instead put edit mode's focus on the first
  app button or on the tray.
