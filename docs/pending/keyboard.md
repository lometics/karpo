# The keyboard, audited everywhere: pending entries for docs\widgets.md

The person, 2026-12-23: "make sure that keyboard navigation, languages, screenreader stuff, and general interactivity is
implemented properly everywhere. go and audit and fix as well then."

Every surface the keys reach was walked against §470's one model (and §471, §362 item 7, §520, §551, §575): the bar, the
window lists, the menus, the settings pages and the bar being edited, the open folder and its lines, the quick settings
pages and the text boxes. What was found broken and is mended is below, one entry a behaviour, under the placeholder the
code cites (`§NEW-K1` …; the numbers have gaps, each part having had a range of its own); they get their numbers as they
go into `docs\widgets.md`. Nothing here changes a recorded decision: each entry mends a case the record did not reach.
What was found and left for the person to say is at the end of its part and gathered at the end of this file.

---

# The bar (§NEW-K1 to §NEW-K7)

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

## Left open: the bar

Nothing is recorded for either, so neither was changed:

- **Enter on an app button of several windows whose list is already up** (the keys on it, Win+T) only puts the
  list away, as the next click on such a button does (`TileClicked`); a second Enter opens it again. §362 item 1
  decided what a click on such a button does; nothing says what Enter does while the keys hold the list up.
- **Win+T and Win+B in edit mode** do nothing (§NEW-K7). They could instead put edit mode's focus on the first
  app button or on the tray.

---

# The menus (§NEW-K10 to §NEW-K19)

Entries for `docs\widgets.md`, from the keyboard audit of Karpo's menus (`Flyout`, the class every menu, level, control's
list and overflow is). §470's table is the model throughout; each entry is where a menu did not keep to it.

## §NEW-K10 Space acts once (2026-12-23)

Windows makes a character of every key that types (`Program.cs` translates each message), so a Space the menu had acted
on arrived a second time as the character " ", and a field took it:

- Space on "Label ›" opened the level, its field's words selected, and the space was typed over them: the label was a
  space. On a field's own row under the pointer likewise.
- Space on a switch of a list long enough for a filter (§279) flipped it; the space then went to the filter, which took
  the keys and hid every row without a space in its words.
- In a control's list (§521) letters typed run together to the row they start, a space among them, but Space's key
  picked the lit row before its character came: "New Mexico" could not be typed to past "New Jersey".
- The Space still down from opening a menu was typed into the field it opened on, with every repeat.

Now (`Flyout.Heard`, `spaceActed`): a Space pressed while no field has the keys is the menu's, for as long as it is
held, and its character is dropped; the next key pressed, or Space let go, ends that. Pressed in a field it is typed,
as it was. A Space among letters being typed into a control's list (`Flyout.Jumping`, within the second they run
together in) is one of them and picks nothing; with none typed it picks, and a list shown again starts with none typed.
(A space's character before any letter had ever been typed into a control's list threw, caught by the window procedure:
"no letters yet" was no string. It jumps nowhere.) A letter typed on a row under a filter still goes to the filter (§279).

Tests: `MenuKeysTests` (`ASpaceThatOpensALineOfTextIsNotTypedIntoIt`, `TheSpaceThatOpenedAMenuIsNotTypedIntoItsField`,
`ASpaceThatFlipsARowUnderAFilterLeavesTheFilterAlone`, `ASpaceAmongLettersTypedIntoAControlsListIsOneOfThem`), each
sending the key down and then its character, as Windows does; the tests before sent one or the other.

## §NEW-K11 The Menu key and Shift+F10 in the overflows (2026-12-23)

§470: "Menu key, Shift+F10 | what a right click on it opens". In the tray's overflow, behind "…" and in the status
icons' flyout a right click on an item opens its menu (`Flyout.ContextClicks`); the two keys did nothing there, so a
hidden tray icon's menu, a hidden app's jump list and a status icon's settings could not be opened from the keys.

Now (`Flyout.ContextKey`): where right clicks count, the Menu key and Shift+F10 (a system key: WM_SYSKEYDOWN) on the lit
row say what the right click's release says (`FlyoutEventKind.Context`), and that the keys asked
(`FlyoutEvent.ByKeys`); not a repeat of the key, not with no row lit, not on a row that opens a submenu. What opens
stands by the item, not at the pointer, which is anywhere (`Dock.ContextChosen`): a hidden tray icon is sent the
keyboard's menu request at its place (`Tray.Key`, as the Menu key on an icon on the bar sends it, §470), a status icon's
menu opens from its arrow, a hidden app's jump list from "…" as before. Enter and Space on a hidden tray icon are the
keyboard's select at its place too, not a click where the pointer happens to be (`Dock.Chosen`, `Topic.Overflow`: the
pointer's own click there was always a `Release`).

Tests: `MenuKeysTests.TheMenuKeyAndShiftF10AreARightClickOnTheLitRow` (both keys, the row named and the keys said;
nothing for F10 alone, a repeat, no row lit, a row with a submenu, a menu that takes no right clicks). What the dock
sends the icon's app is `Tray.Key`, which `Dock.Keys.cs` already uses: not tested again here, and not tried by hand.

## §NEW-K12 Up, Down, Home, End and Left in a list that scrolls (2026-12-23)

What stands still over a list that scrolls and under it (a level's head, its filter or its search, a menu's foot:
§271, §276) is placed among the rows wherever the scroll stands, and the keys went by place alone:

- Up took the field for the row above whenever it was nearer than the real one: from the first row under a heading
  with the list scrolled, and from any row the wheel had left half under the field. The keys jumped to the field and the
  rows above were never reached. Down likewise onto a menu's foot.
- From the field, Down went to a row hidden under it rather than the first in sight.
- Home lit the level's head and End the foot's row without the list moving: the keys said the first row and the list
  showed its middle.
- Left on a row of a level goes back (§268) unless the menu is a grid, and a grid was known by a row standing level
  with the first: the head's place, scrolled, came level with a row's, and Left moved up a row instead.

Now (`Flyout.Nearest`, `IntoBand`): Up and Down keep to the rows that scroll while there is one that way, and go on to
what stands still only past the first or the last; from what stands still, onto the first row in sight under it (one
more than half hidden is not) or the last in sight over the foot. Home and End take the list to its top and its end as
well. A menu whose first row stands still is no grid (`Flyout.IsGrid`). A menu with nothing standing still goes as it
did.

Tests: `MenuKeysTests.UpAndDownKeepToTheRowsOfAListThatScrolls` — a level of thirty rows under two headings: down a row
at a time and back up, each step the next row and never the field; the field from the first row alone; a row lit
half under the field, the field then the nearer of the two above it; Down from the field over a scrolled list; End
and Home with the list's scroll; Left going back with the head's place on a row's.

## §NEW-K13 Page Up and Page Down (2026-12-23)

§470: "Page Up, Page Down | a window's worth further in a line that scrolls". No menu took them: a list of every time
zone or every font was walked a row at a time.

Now (`Flyout.Paged`): Page Down and Page Up go on as Down and Up go, as many rows as the rows' room holds — from the row
left to the last one a window from it reaches —, stop at the list's last and first row, and reach what stands still
over or under the list only as one step from there. In a filter's or a search's field they are the rows' too (a line of
text has no use for them): Page Down from the field lands on the last row of the first window. They go on while held.
A colour's picker keeps its own (§523).

Tests: `MenuKeysTests.PageUpAndPageDownGoAWindowsWorthOfRows` (a filtered level from its field to its end and back, each
step a window's worth and no more; a held key; a plain menu longer than its room). `MenuTextFieldTests` still holds that
the field itself ignores the two keys.

## §NEW-K14 A stepper in a mirrored menu (2026-12-23)

A mirrored menu turns a stepper's buttons (`Flyout.Retained.cs`): "−" stands on the right. Left still stepped down, so
the key pointing at "+" took one off. The segments already went as they stood (§253, `SegmentStep`).

Now Left and Right step a stepper the way its buttons stand; "−" and "+" (and the number pad's) mean fewer and more in
every language. A colour's sliders are untouched: they read left to right everywhere (§523).

Tests: `MenuKeysTests.LeftAndRightStepAStepperTheWayItsButtonsStand` (English and Arabic, where the buttons stand and
what each key steps).

## §NEW-K15 Escape shuts a submenu a click opened (2026-12-23)

§246, §268: Escape shuts a cascading submenu before the menu. It did only while the keys were in the submenu; with one
opened by a click, the pointer still on its row, Escape closed the whole menu.

Now Escape shuts the deepest submenu that stands open, the keys in it or not, and lights the row it opened from; the
next Escape closes the next, and the last the menu (`Flyout.Press`).

Tests: `MenuKeysTests.EscapeShutsASubmenuAClickOpenedBeforeTheMenu` (one submenu, and two deep).

## §NEW-K16 A key held down acts once (2026-12-23)

A menu took every repeat of a held key as a press: Enter held a moment too long on a widget opened its menu and picked
its first row; on "Label ›" it opened the field, kept it and opened it again, for as long as it was held; Delete ran on
from one thing to the next. The bar has had the rule since edit mode's keys (`EditKeys.cs`): a press that removes,
picks or opens again with every repeat is a key stuck, not a wish.

Now (`Flyout.Key`, `Repeats`): a repeat is taken and does nothing — it is not handed on to what the menu stands over
either (`PassesKey`) — but for the keys that move (the arrows, Tab, Home, End, Page Up, Page Down), a stepper's Left,
Right, "−" and "+", which step on, and whatever is typed into a field that has the keys. A switch (AM/PM) is flipped
once. Enter never repeats, in a field either. The Menu key's repeat opens nothing (§NEW-K11).

Tests: `MenuKeysTests.AKeyHeldDownActsOnce`.

## §NEW-K17 Delete on a toggle of a widget's list (2026-12-23)

Each toggle of a toggles line's list has a remove button at its row's end (`OptionMenu.OrderedList`). The button had
no key, so Delete on its row was no key of the menu's and went on to what the menu stood over: in edit mode the
selected widget, which was removed whole. On a folder's face the same button has had Delete since §222 ("Delete on
it is its remove button").

Now Delete is that button's key: the toggle goes, the menu stays, and its tooltip says "Remove (Del)" as a face's does.

Tests: `MenuKeysTests` (`ATogglesRemoveButtonHasDeleteForItsKey`, `DeleteOnATogglesRowTakesThatToggleOff`: the button's
command, the menu open, nothing handed on).

## §NEW-K18 AltGr in a field (2026-12-23)

A menu's field took Ctrl with a letter for a shortcut with Alt down too, which is AltGr. On a Polish keyboard AltGr+A,
which types ą, first selected everything, and ą replaced it; AltGr+X cut, AltGr+V pasted, AltGr+C copied. The bar's
shortcuts have left Ctrl+Alt alone for the same reason since the edit keys.

Now a field's shortcuts and its word-wise keys need Ctrl without Alt (`Flyout.FieldKeyDown`).

Tests: `MenuKeysTests.AltGrTypesItsLetterIntoAField`.

## §NEW-K19 Tab from a field goes round (2026-12-23)

Tab and Shift+Tab go round a menu's rows (§470), and from a field they go on to the rows round it as Down and Up do
(§246). At an end they stopped as Down and Up stop: from a field on the last row Tab did nothing, and Shift+Tab from
one on the first.

Now Tab from a field on the last row goes on to the first, and Shift+Tab from one on the first to the last
(`Flyout.Leave`); Up and Down stop at the ends as before.

Tests: `MenuKeysTests.TabFromAFieldGoesRoundPastTheEnds`; `MenuTextFieldTests` still holds that the field hands Tab on.

---

# The settings pages and the bar being edited (§NEW-K20 to §NEW-K28)

Entries for docs\widgets.md, written beside it while several changes are in flight; their numbers (§NEW-K20 …) are
placeholders the code cites until they are given their own.

## §NEW-K20 The keys reach every choice of a picker that scrolls, and it opens on the one in force (2026-12-23)

The person, with the keys alone on the Appearance page's Font: Tab walked the fonts the picker's band showed and then left
the picker; the two hundred under the band could not be reached, and opened it showed the top of the list, not the font set.

§670's inline picker keeps a long body in a band of its own that scrolls (`PickerBand`, `pickerScrolls`). The keys' stops
were the controls drawn (`Controls`), which leaves out every cell outside the band; and nothing scrolled a body but the
wheel.

- **Stops.** Of a picker's body the keys stop on every cell, those scrolled out of its band too (`PanelLayout.Stops` →
  `PickerStops`). The pointer, the painting and a hit's box keep to what the band shows.
- **Into sight.** The keys on a cell bring it whole into its band (`PanelLayout.PickerScrollTo`: up to its top less the
  body's padding — to the very top where nothing stands over it —, down to its bottom), and the page then brings the cell
  itself into the page's sight, not the row's top (`EditDeck.Focus`).
- **Opened on its choice.** A picker opened by its head, inline from a row or folded from a tool, scrolls each body that
  scrolls to the choice in force (`EditDeck.ShowChosen`, `PanelLayout.PickerChosen`), as a ComboBox's list opens on what it
  is set to.

Tests: `PanelKeysTests.TheKeysStopOnEveryChoiceOfABodyThatScrolls`, `TheChoiceInForceIsFoundOutOfTheBandToo` (the layout
alone), `TabWalksPastTheBandAndAPickerOpensOnItsChoice` (a deck on a hidden desktop: sixty choices walked by Tab, each in
its band as the keys reach it; opened on the fortieth).

## §NEW-K21 A colour mixed by the keys on a settings page (2026-12-23)

The person, with the keys on a colour's spectrum, hue or opacity on a settings page: the ring showed and no key did anything;
the popup picker's mixer has had its keys since §523.

The inline mixer's three parts (`PanelHitKind.Mix`) now take the popup's keys, by the same rule (`PanelMix.Stepped`, which
says what `Flyout.MixKey` says): on the spectrum the four arrows move its point a step and Page Up and Page Down the value
ten; on a track Left and Right a step, Page Up and Page Down ten, Home and End its ends. Never mirrored (§523: the spectrum
and the sliders read left to right in every language). A track's Up and Down, the spectrum's Home and End are not the
mixer's.

- **Worn, then kept once.** Each step is worn as a drag's is (`EditDeckAction.Mix` with `FlyoutEventKind.Mix`); the run of
  them is one mix, kept once (`MixKept`: one change, one step of the undo, one recent colour — §670): by Enter or Space, as
  the keys leave the mixer for anything but another of its three parts (`EditDeck.Focus`), at a press anywhere, as anything
  else is acted on, as the keys go to another window, and as its page closes or another opens (`Dock.KeepPanelMix`).
- **Escape** puts the colour back (`MixUndone`) and does nothing else that time (`Dock.EscapeHeard` asks
  `EditDeck.CancelMix` first; a drag's mix the same).
- The pointer moving over the page while the keys mix mixes nothing: a mix is the keys' or a drag's (`mixKeys`).

A mix left worn when its page went used to stay worn, and held the hover try-ons back (`mixing` never cleared); the page
closing now keeps it.

Tests: `PanelKeysTests.AKeyStepsTheColourAsThePopupPickersDoes`, `TheOpacityStepsTheAlphaAndOtherKeysAreNotTheMixers`
(the rule), `TheKeysMixAColourOnItsSpectrumAndTracks` (a deck on a hidden desktop: steps worn, one keep by Enter, by
leaving, Escape putting back, the ends sending nothing).

## §NEW-K22 The flyout closed from inside hands the keys to its entry on the edit bar (2026-12-23)

The person, with the keys inside a settings page: Escape closed the page and the keys were gone — in no window of Karpo's,
or on whichever Windows picked —, and Tab did nothing or began at the edit bar's first entry.

The flyout is a window of its own and had the keys; hidden, nothing gave them on. Now the edit bar, shown with no page
while the flyout's window has the keys, takes them in its own window, on the entry the page hung from (`EditDeck.Opening`,
`EntryOf`: its own entry — §628 the one it stands under —, Add, the errors' indicator), its ring showing where the keys were
in use. Closed while another window has them (a press on the dim hands them to the bar being arranged) the edit bar takes
none; the add page, which gives the keys back to the window it took them from (§650, `FlyoutHost.TakeKeys`), is as it was.

Tests: `PanelKeysTests.TheFlyoutClosedFromInsideLeavesTheKeysOnItsEntry`, `TheFlyoutClosedFromOutsideTakesNoKeys` (decks on
a hidden desktop).

## §NEW-K23 A row removed by the keys hands them to the row in its place (2026-12-23)

The person, removing public holidays' countries with the keys: Enter on a country's Remove took it away and the keys with
it — no ring, and Tab began again at the edit bar's first entry, so every further Remove was the whole walk again.

§541 kept the keys on a row whose controls changed; a row gone altogether was not thought of. Now (`PanelLayout.Heir`, asked
by `EditDeck.Open` of the layout that was): the keys go to the same control — its kind, its place among its row's — of a row
of the same list, the one after it first (it stands where the gone one stood), then those before it; with no such row left,
to the head of what held it (the expander); with that gone too, to the nearest thing left on the page.

Tests: `PanelKeysTests.ARowGoneHandsTheKeysToTheRowInItsPlace` (the layouts alone: the middle, the last, the first, the
only one, the list shut, all of it gone, a thing never shown), `ARowRemovedByTheKeysLeavesThemOnTheNextRow` (a deck on a
hidden desktop, Tab going on from there).

## §NEW-K24 Home and End on the bar put out an edit bar's button's ring (2026-12-23)

The person, in edit mode with the keys on a section's "not shown" button: Home or End rang a block of the bar and left the
button's ring on — two rings, and Enter pressed the button, not the block the keys had gone to.

Home and End are the bar's (`EditKey`, `FocusEnd`); they now take the keys from the edit bar's button first
(`ClearRailFocus`, as a press on the bar does): one ring at a time (§471), and Enter is the block's.

No test of its own: one call, in the dock's key handler, which nothing can drive without the real keys.

## §NEW-K25 Space, Enter and the menu key wait while a widget follows the pointer (2026-12-23)

The person, after Ctrl+V in edit mode, the copy on the pointer: Enter or Space selected it under the pointer, or opened its
folder or its menu, the copy still carried.

The block with the keys is the copy itself while it follows (`DockWindow.Follow`). Enter does not place it — a click does
(§7) —, so the keys that press a block (`EditKeys.WaitsWhileFollowing`: Click, Open, Menu) are taken and do nothing till it
is put down or Escape calls it off. On the bar; a folder standing open arranged keeps its own keys as they were.

Tests: `EditBarKeysTests.TheKeysThatPressABlockWaitWhileAWidgetFollowsThePointer`.

## §NEW-K26 Several widgets removed together hand the keys to one that stays (2026-12-23)

The person, deleting the last two widgets of a bar, selected together: the keys were on nothing afterwards.

Each bar was told of the removed blocks one at a time and moved the keys to the neighbour in the layout as it still was —
onto the other one going. Now it is told of them together (`DockWindow.Removed(keys)`, from Delete and Ctrl+X) and the keys
go to the nearest block that stays (`Dock.FocusAfter`): the next along the bar, else the nearest before; none where none
stays.

Tests: `EditBarKeysTests.SeveralRemovedHandTheKeysToABlockThatStays`.

## §NEW-K27 A delete asked from an open folder is asked over the folder (2026-12-23)

The person, arranging a folder with the keys and deleting something of several that asks first ("Delete 3 widgets?"):
answered, the keys were on the bar under the folder, not in the folder they had been in.

The question (`DeleteAsk`, Windows' task dialog) is modal to the window it is asked over, and Windows hands the keys back to
that window; `RemoveSelected` asked over the bar whatever had the keys. Asked from a folder standing open it is now asked
over the folder, as a question from a folder's own menu already is (`Dock.OptionPicked`).

No test of its own: which window a system dialog is asked over, in the dock's own code.

## §NEW-K28 The arrows inside a settings page (2026-12-23)

The person, with the keys inside a settings page or the add page's results: the arrows did nothing — Tab alone walked a
page, one thing at a time, and Down came into a page from its entry (§575) with no way back but Shift+Tab.

Inside the flyout the four arrows now go to the nearest thing that way (`PanelLayout.Toward`, by `FocusNav.Toward` as a
folder's lines are walked): Up and Down from row to row, Left and Right along a row and no further (only what stands
beside it). Where things stand is the page's, its scroll set aside, so a row scrolled out of sight is where it is, and
the search and the way back, which do not scroll, stay over everything; the thing gone to is scrolled into sight as Tab's
is. Inside a picker's body that scrolls (§NEW-K20) its own cells first, those out of its band too, so a column is walked
to its end before the arrows leave it. **Up from the top** of a page goes back to its entry on the edit bar, as Down came
in from it.

Whose arrows come first: a colour's spectrum's four and a track's Left and Right (§NEW-K21; a track's Up and Down go on to
the next row, as the popup's do, §523), a tab strip's Left and Right (§592), those of a box being typed in and of the add
page's search (§521, §575), Ctrl+Up and Ctrl+Down on a row put in order (§551). With Shift or Alt they are nobody's, as
before. Not mirrored: the page is not drawn mirrored, so Left is the screen's left.

Tests: `PanelKeysTests.TheArrowsWalkAPageByWhereItsThingsStand`, `TheArrowsWalkABodyThatScrollsToItsEnd` (the layout
alone), `TheArrowsWalkAPageAndUpFromItsTopIsItsEntry` (a deck on a hidden desktop).

---

# The open folder and its lines (§NEW-K30 to §NEW-K39)

To be moved into `docs\widgets.md` under their final numbers. The person, 2026-12-23: "make sure that keyboard
navigation, languages, screenreader stuff, and general interactivity is implemented properly everywhere. go and audit
and fix as well then." What follows is what the audit of the folder's keys (§470, §471) found broken and what is true
now. Nothing here changes a decision of §470 or §471; each entry mends a case they did not reach.

## §NEW-K30 A stop that goes or moves takes the keys with it (2026-12-23)

The keys on a clipboard row's Delete, Enter: the row went, and the ring stayed drawn where it had been, round a stop
the line no longer had. Left, Right, Up and Down then did nothing (in a folder of several lines they jumped to the
line beside), until Tab. The same after a notification was dismissed, a group closed, "Clear all". In the mixer an
app that started or closed put the keys on another app's slider without a key pressed: Right then turned the wrong
app's volume, or nothing.

The folder kept the stop the keys were on as a number and a box (`keyPart`) and never looked at it again when the
lines changed.

- **Found again** (`FolderFlyout.KeysFoundAgain`, at the end of `FolderChanged`): the stop is looked for by its
  target in the line as it is now. There with another box (a row pinned, an item gone over it): the ring is where it
  is now, scrolled into sight. Gone: the keys are on the stop now nearest where it stood, which for a deleted row is
  the same button of the row that came up into its place; on the line whole where it has no stop left. A screen
  reader is told where they went.
- **The arrows never start from a stop that is not there** (`KeyAtRest`): the line's first stop going down or right,
  its last going up or left, as from a line whole.
- **The mixer's targets are its controls' own** (`SoundPartTile.TargetOf`), not their place in the layout: a control
  keeps the number it was given for as long as it is placed, and one newly placed gets the next. A line laid out
  afresh still numbers them by their place, one up, so nothing kept in a test or a picture moved.

Costs one more look at the focused line's stops per change of the folder, and only while the keys are on a stop.

Tests: `FolderKeysTests.AStopThatGoesLeavesTheKeysOnTheOneStandingThere` (a row gone over the keys' row, Delete by
Enter, Left after it, "Clear all", the four arrows after that); `SoundSliderKeysTests.AnAppThatClosesLeavesTheKeysOnTheSliderTheyWereOn`
(a made-up machine's app closes; Right still steps the app the keys were on). Both in the real folder on a hidden
desktop.

## §NEW-K31 A page opened by the keys has them on its first line (2026-12-23)

Enter on the Wi-Fi line's ">" opened its page with the keys on whichever of the page's lines had the number the
Wi-Fi line had in the folder, or on its last where the page was shorter: in the quick settings, on the footer's
pencil. Nothing showed where they were until an arrow was pressed, and that arrow started from there.

The folder kept the focused line as a number across the swap of its lines (`FolderChanged`, `LayOut`'s clamp).

- **Opened by the keys** (the ring was showing): the keys are on the page's first line, its first stop, as a folder
  opened by the keys has them (`TakeKeys`), and a screen reader is told.
- **Opened by the pointer**: the keys are on no line, and the first arrow goes to the first.
- **Back** (Escape, Backspace, the head): on the line the page was of, as before, and now on the stop of it
  that opened the page, its ">", where before they were on the line whole once anything had been walked in the page.

Tests: `FolderKeysTests.APageOpenedByTheKeysHasThemOnItsFirstLine` (the quick settings' Wi-Fi page: opened by Enter,
where the keys are, Escape and where they are again). `QuickPagesTests.BackFromAPageLightsWhereThePointerIsAndTheKeysStayOnTheLine`
holds as it was.

## §NEW-K32 The line typed in has the folder's keys (2026-12-23)

Karpo's search opened with a click: the box has the caret, a word is typed, the best match is lit, and Enter did
nothing. Opened from the keyboard, the same Enter opened it.

Enter that opens something is left by the search's line for the folder, whose click on the line it is
(`WinSearchLine.CardKey`, `FolderFlyout.Activate`), and the folder acts on the line its keys are on. A folder opened
by the pointer has its keys on no line, while the search's box takes the caret as it shows.

- **A key or a character for a line that is typing puts the folder's keys on that line first** (`FolderFlyout.Typing`,
  `KeysOnOwn`): on its own stop, no ring drawn for it (the caret says where the keys are; the ring comes with the
  first key that walks). So what the line leaves is done on it: Enter is its click, Tab goes to the line after it.
  The contacts' line, which opens the same way, has the same.

Tests: `FolderKeysTests.SearchOpenedByThePointerOpensItsBestMatchOnEnter` (a fake index; typed "pa" as `WM_CHAR`,
Enter as `WM_KEYDOWN`; the folder forwards the line's click and the best match is what the dock would open).

## §NEW-K33 A line's own Left and Right go the way the line shows (2026-12-23)

In Arabic, Urdu and Persian a folder's line is painted mirrored (§36, Mirror.cs): the month's days, a week's, the
weather's hours and days and the search's chips run from the right. The folder's own arrows already follow that
(`KeyAtRest`: a line's stops and a slider's steps go the other way across; a level's way back is §268's "Left (Right
in a mirrored menu)"), and so do the folder contents' grid (§498) and the Start's apps. The lines that walk their own
keys did not: in the month Right went to the day drawn at the left, in the weather's hours Right from the
line's edge came onto the hour at the far right and then ran leftwards, and Ctrl+Right stepped the search to the chip
at its left.

- **One helper** (`Mirror.Key`): Left for Right and Right for Left where the line is mirrored, every other key as it
  is. A line that walks across asks it once, as its key comes in: the month (`MonthTile.CardKey`), the day and week
  views (`CalendarViewTile.CardKey`), the weather's strips (`WeatherLineTile.CardKey`: the hours' graph and list, the
  days in columns and their graph), and the search's chips (`WinSearchLine.CardKey`; Ctrl+Tab is the chip after in
  every language).
- **Not swapped once for all in the folder** (`FolderFlyout.Key`): a text box's Left and Right are the caret's, in the
  text and not across the line, and the lines that already answer for themselves would have been turned twice.
- Up, Down, Page Up, Page Down and Home are what they were.

Tests: `MirroredKeysTests`, each line asked in English and in Arabic: the month (Right is the day after, in Arabic the
day before; Down the week under in both), the day and week views, the four weather strips (what Right reads in English,
Left reads in Arabic; Right comes on at the last), the days down a list (Up and Down in both), the chips.

## §NEW-K34 A key that acts, held down, acts once (2026-12-23)

Delete held a moment too long on a desktop's row closed that desktop and the next and the next. Space held on a task
ticked it and the one that came into its place. Enter held on a clipboard row's Delete emptied the history; on a switch
it turned it on, off, on. And the Enter that opened a folder from the bar, still down as the folder took the keys,
clicked its first line.

Windows repeats a key held down as more key-downs, and the folder gave each to the line as a new press. Only a folder
being arranged told them apart (`EditKeys.Of`, its `repeat`).

- **At rest, the repeats of Enter, Space, Delete, F2 and the menu key (Shift+F10) are taken and do nothing**
  (`FolderFlyout.HeldAct`, asked before anything else of the message): the key acts as it goes down, and again only
  once it has been let go.
- **The arrows, Tab, Home, End and the Page keys repeat as ever**: a held Down walks on.
- **In a text box every key repeats** — a line that is typing, or a page's field (`TextHasKeys`): a held Delete eats
  the words, a held Enter in a note makes lines. What counts is where the keys were as the key went down, so the
  Enter that started a task does not also end it.
- **The clipboard's Enter** still chooses its row as it is let go (§471): its repeats were nothing to that line
  already, and are now nothing to the folder either.

Tests: `FolderKeysTests.AHeldKeyThatActsActsOnce` (a made-up clipboard in the real folder: Enter on a row's Delete with
four repeats deletes one row; let go and pressed, the next; a repeat with no press of its own does nothing; a held
Down walks two rows; Enter held on a row chooses it only as it is let go) and
`TodoKeysTests.InTheFolderAHeldSpaceTicksOnceAndTheSpaceThatClicksIsNotTyped`.

## §NEW-K35 The Space that clicks is not typed too (2026-12-23)

Space on "Add a task" started a task that began with a space. Space on a notification's reply box, and on the Wi-Fi
page's "Connect", which gives the key's field the keys: the same space in front of what was typed. Space on a
converter's field chose its amount, as Enter does, and then replaced it with a space. Space on a contact opened the
card and put a space in the search, which then found nobody.

Windows sends a character after the key-down of a key that types, and Space is both: the folder's click
(`KeyAtRest`, a line's own `CardKey`) and then `WM_CHAR ' '`, which went to whichever line was typing by then, or
took a character as the start of a search.

- **The character after a Space that went down while no text box had the keys is nothing** (`FolderFlyout.HeldAct`,
  with §NEW-K34's key): taken, and given to no line. One place, for every line.
- **In a text box a space is a space**: a line typing, or a page's field that has the keys (`TextHasKeys`), gets the
  key and its character as before.

Tests: `TodoKeysTests.InTheFolderAHeldSpaceTicksOnceAndTheSpaceThatClicksIsNotTyped` sends both messages for every
Space, as the window gets them: on "Add a task" the box opens empty, and in it "a", two spaces and "b" read "a  b".

## §NEW-K36 The keys walk all of a line's own rows: the row they come to is in sight, Home and End are its ends, and the search's "Clear search history" is theirs (2026-12-23)

In a to-do list or a desktops line held shorter than its rows, Down walked on under the line's edge: the ring was on a
row nobody could see, and Space ticked it unseen. The contacts and the folder contents already brought their row into
sight (`IListScroll.ScrollReveal`).

Home and End on any of these lines left it at once for the folder's first line or its last, whatever row the keys were
on: in a list of thirty tasks there was no key for its first.

In Karpo's search, "Clear search history" over the searches made lately was a click's alone: no key came onto it.
`KeyboardSweepTests` says so ("1 of its 16 targets are no stop"), on the commit this work started from too: it has
been red since the home came (§655), against §471's "every target of every kind is reached by the keys".

- **The row the keys come to is scrolled into sight** in the to-do list (`TodoTile.ScrollReveal`; "Add a task" is the
  foot that stays, so nothing moves for it) and the desktops (`DesktopsLine.ScrollReveal`), asked once per move as the
  contacts' is.
- **Home and End are the line's first row and its last** in the to-do list, the desktops, the contacts (without the
  box: in it they are the caret's) and the folder contents (`FolderContentsView.WalkTo`). **There already, the key is
  the folder's**, which goes on to its first line or its last as before: twice Home is where once was.
- Page Up and Page Down are not walked by these lines yet: they do nothing in them, as before.
- **"Clear search history" is walked where it stands**, over the searches made lately (`WinSearchLine`: `Heading`,
  `Walk`): Up from the first of them is on it, ringed and lit; Enter there forgets them all, and the keys are on no
  row. **The first Down from the box goes past it**, to the first search: Down, Enter never forgets everything.
  A group's "Show all" is not walked: Ctrl+Tab and the chips do what it does.

Tests: `TodoKeysTests.TheKeysBringTheirRowIntoSightAndHomeAndEndAreTheListsEnds` (twelve tasks in a line of six rows),
`DesktopsPresetTests.TheKeysBringTheirRowIntoSightAndHomeAndEndAreTheEnds` (nine rows in three),
`ContactsPresetTests.AltGrCopiesNothingAndHomeAndEndAreTheRowsEnds`,
`FolderViewsTests.HomeAndEndAreTheFirstItemAndTheLast` (ten items as medium icons),
`WinSearchLineTests.ClearSearchHistoryIsWalkedByTheKeys`; and `KeyboardSweepTests` no longer names the search.

Still red in `KeyboardSweepTests`, and not mended here: the pinned apps ("no ring round stop 19"). §641 has "more
scroll under 'Pinned'", and the line does not scroll: a sized line draws in its form (`CellIsland.Scrolled`, §432)
before it is asked what scrolls, so the pins past the third line are cut for the pointer and walked unseen by the keys.

## §NEW-K37 The to-do list's keys stay on their task (2026-12-23)

The keys on a task, and a task typed on a phone came in over it as To Do was read again: the ring was now on the task
above, and Delete deleted that one. A task added here left the ring on the new task rather than on "Add a task".

The line kept the row the keys chose as its place in the rows (`chosen`), and the rows are laid anew whenever the list
changes.

- **Kept by what it is** (`TodoTile.Kept`, `Choose`): the row's kind and its task. Wherever that row stands now, the
  keys are on it, found as the line is drawn and as a key comes.
- **Gone** (deleted, ticked away): the row now in its place, or the last, as before — so Delete, Delete, Delete still
  clears a list from one place.

Tests: `TodoKeysTests.TheKeysStayOnTheirTaskWhenAnotherComesInOverIt` (a notebook of its own: the keys on B, a task
added at the top, Delete deletes B; again with the line not drawn in between).

## §NEW-K38 A desktop closed under the keys leaves them on the next (2026-12-23)

Delete on a desktop's row closed it and left the keys on nothing: no ring, and the next Down started from the top.

- **The keys are on the desktop now in its place**, on the last where it was the last, on "New desktop" where none is
  left (`DesktopsLine.KeysKept`): the line remembers where the keys' desktop stood among the others, and looks as it
  is laid out and as a key comes. A desktop closed in Task View under the keys is the same.
- With §NEW-K34 a held Delete closes one desktop; pressed again it closes the one that came up.

Tests: `DesktopsPresetTests.DeleteLeavesTheKeysOnTheDesktopNowInItsPlace` (made-up desktops: one in the middle, the
last, one closed from outside; F2 after Delete renames the desktop that came up).

## §NEW-K39 AltGr types, and is no Ctrl shortcut (2026-12-23)

AltGr reaches a window as Ctrl with Alt. On a Polish keyboard AltGr+A is ą and AltGr+C ć; on a Czech and a Hungarian
one AltGr+V is @. In the search's box, the contacts' and a task's, the letter's key was first taken as Ctrl+A, Ctrl+C
or Ctrl+V: ą replaced everything typed, ć put the best match's path on the clipboard, and @ pasted the clipboard in
front of itself.

§87 already has the rule for the note's toolbar keys: "never with Alt held, since Ctrl+Alt is AltGr".

- **Ctrl is a shortcut's only without Alt**, where these lines read it: the search (`WinSearchLine.Mods`), the
  contacts (`ContactsLine.Held`, and its Ctrl+C), a task's box (`TodoTile.CardKey`), a desktop's name
  (`DesktopsLine.CardKey`), a converter's field (`MarketConverter.Key`) and a notification's reply
  (`NotificationPartTile.CardKey`). The key is then one that types, and its character is typed.
- Ctrl alone is what it was.

Tests: `FolderKeysTests.AltGrTypesInTheSearchAndIsNoShortcut` (ć and ą typed after "packing", nothing copied; Ctrl+C
copies), `TodoKeysTests.AltGrTypesInATasksBox`, `DesktopsPresetTests.AltGrTypesInADesktopsName`,
`ContactsPresetTests.AltGrCopiesNothingAndHomeAndEndAreTheRowsEnds`. The keys held are each test's own
(`KeyState.Held`); none is pressed.

---

# Quick settings pages, their controls and the text editors (§NEW-K40 to §NEW-K44)

Written beside the record, to be numbered into it. An audit of the keyboard in the quick settings pages a folder
shows as a line (`QuickPageTile`), a page's own head (`PageHeadTile`), the one page a flyout still shows (Rename
desktop, `QuickPanel`), the pages' controls and the note and text editors, against §470's one model. What it found
and changed is here; what it found and left is at the end.

## §NEW-K40 A letter typed with AltGr is not a shortcut (2026-12-23)

AltGr is Ctrl+Alt to Windows, and several keyboards type a letter of their own with it: Polish ą on AltGr+A, ć on
C, ź on X, ż on Z; US International æ on Z, © on C. A text field of a page (a Wi-Fi key, a network's name, a
desktop's name), a line's text box (a task, a desktop, a reply) and a note took the key for Ctrl+A, Ctrl+C, Ctrl+X,
Ctrl+V, Ctrl+Z or Ctrl+Y before the letter arrived. So a person typing "Krak" and then ą had everything selected by
the key and replaced by the letter: the field said "ą". AltGr+X cut what was selected to the clipboard, AltGr+V
pasted over it, and in a note AltGr+Z took the last words back and AltGr+Y put them on again.

§87 already kept the note's toolbar keys off Ctrl+Alt ("never with Alt held, since Ctrl+Alt is AltGr typing € or @
on German and Swiss keyboards"). The same rule now holds for every letter shortcut of the three editors: Ctrl
without Alt.

- `TextField.Key` reads Alt itself (`KeyState.Down(VK_MENU)`), since no host passes it (`Mods` has Shift and
  Control), so the folder's page, the Rename desktop flyout, the contacts' and Windows search's boxes are all covered.
- `InlineEditor.Key` the same, for its callers pass Shift and Control alone.
- `NoteTile.CardKey` had Alt in hand for the toolbar and now asks it of Select all, Copy, Cut, Paste, Undo and Redo.

The key is then left as any other AltGr letter was (AltGr+E for € never was a shortcut), and the letter goes in at
the caret as a character. Ctrl alone is as before, and so are Shift+Delete, Shift+Insert and Ctrl+Insert.

Tests: `AltGrLettersTests` (a field and a line's box: AltGr+A selects nothing and ą goes in after "Krak"; AltGr+C
and AltGr+X are not taken; Ctrl+A still selects all) and `NotebookLinesTests.AltGrLettersTypeInANote` (the same in a
note, with AltGr+Z, Y, C and X, with Shift too; Ctrl+Z and Ctrl+A as before). The keys are held through
`KeyState.Held`. Nothing is selected where a copy or a cut could reach the clipboard, and Ctrl+V, which shares the
rule, is not pressed: failing, it would read this PC's clipboard.

## §NEW-K41 The keys bring a page's control into sight, and Home, End and the Page keys walk it (2026-12-23)

The Wi-Fi's and Bluetooth's lines are a fixed height (20 rows in their presets, 16 as a page in a folder's column,
`FolderPages`) and scroll their rows under the title (§88). Down walked the networks, and past the line's foot the ring went on down out of sight: the person pressed
Enter on a network they could not see. Only the wheel brought it back. And §470's model has Home and End go to the
first and the last stop of a line and Page Up and Down a window further in a line that scrolls; in a page of
controls they did nothing at all.

- **Into sight** (`QuickPageTile.ScrollReveal`, as the contacts' and a folder's contents have it): the control the
  keys come to is handed to the line's scroll once, with room for its ring, and the next drawing shows it whole under
  the title's row. Once: the wheel takes the rows where it likes afterwards. A control of the title's row always
  shows and asks nothing. The field a page gives the keys itself (a network's key after Connect) is brought into
  sight the same way.
- **Home, End**: the first control and the last. **Page Up, Page Down**: the control a window of the line further
  (`LineFocus.Page`, the folder's own rule), the window being the line as it was last given less the title's row; from
  nowhere, an end. Pressed where the keys already are, the key is the folder's, whose rule goes on: its first line, its
  last. In a field being typed in they stay the field's.

Tests: `QuickPageLineTests.TheKeysBringARowIntoSightAndGoToTheEnds` (twelve made-up networks in a line three rows
tall: every row Down comes to shows, the sixth too; scrolled away by hand it stays away; Page Down from the second
network is the fifth and Page Up the second again; End, Home, and each again is not taken).

## §NEW-K42 The keys stay in a page when their control goes (2026-12-23)

A page takes controls away as they are pressed: "Connect" goes once the network is joined (or becomes
"Connecting…"), a device's Connect and Remove become "Connecting…", the mobile hotspot's "Show password" is
replaced by "Hide password". Pressed by the keys, the control went and the keys with it: no ring anywhere in the
page, and the next Down started over from the title's row. With the eye that was every press: Space showed the
password, and Space again did nothing.

Now a control that wore the ring hands the keys on (`QuickPageTile.Heir`, as the layout comes in):

1. to the control standing in its very box, if there is one: "Hide password" for "Show password", so Space
   shows and hides and shows;
2. else to the nearest control still there before it in the order the keys walked: a network's or a device's row
   for its "Connect", its key's field or its "Remove device";
3. else to the nearest after it; with nothing left, to nothing, as before.

It is ringed as the one before was, and brought into sight (§NEW-K41). A control the pointer pressed wore no ring
and lets go to nothing, as it did; so does a field the page itself gave the keys.

Tests: `QuickPageLineTests.TheKeysStayInThePageWhenTheirControlGoes` (a made-up open network joined by Down and
Enter: the keys are on its row, ringed, and Down goes on to the next network; the same network disconnected by the
pointer leaves the keys on nothing) and `HotspotPresetTests.TheEyeKeepsTheKeysAndIsWalkedBeforeCopy` (Space on the
eye twice, the keys on it each time).

## §NEW-K43 A page's own head leaves the arrows to the folder (2026-12-23)

The head of the sound and the accessibility pages ("< Sound output") is the way back and one stop of the folder,
with the folder's ring round it. With the keys on it, the first Left or Right did nothing: the head took it and lit
a second ring of its own inside the folder's, and only the second press moved. The ring stayed until the pointer
came over the head.

The head takes Enter and Space alone, which go back (§421: "Enter or Space with the keys on a page's head"). Every
other key is the folder's from the first press, and the folder's ring is the one ring (§471); the head's own is gone
(`PageHeadTile.CardKey`, no `keyed`).

Tests: `QuickPagesTests.APagesHeadLeavesTheArrowsToTheFolder` (the accessibility page's head: Left, Right, Up and
Down are not taken, the first press included; Enter goes back, and Space).

## §NEW-K44 A row of controls is walked as it is read (2026-12-23)

`PageLayout.Buttons` places a row of buttons from the right, Cancel first so that it stands at the far end with the
default button before it, as Windows' dialogs have them. The keys walked them in the order placed, so from a key's
field Down came to Cancel before Next, and in Rename desktop Tab came to Cancel before Save: Tab and Enter threw
the name away. The title's row had the same turn (the switch before Refresh, which stands before it), and so had
the hotspot's Copy and eye and a joined network's Disconnect and Properties.

The keys now walk each row from its start, where every control stands as it did:

- `PageLayout.Buttons` and `PageLayout.Title` place from the right and hand the controls on from the left;
- `HotspotPage` places the eye before Copy, `WifiPage` a joined network's Properties before its Disconnect.

So: Refresh, then the Wi-Fi's switch; the key's field, Next, Cancel; the name, Save, Cancel; the eye, Copy;
Properties, Disconnect. A device of Bluetooth's has "Remove device" standing before "Connect", and is walked so too.
What a screen reader lists follows the same order.

Tests: `QuickPageLineTests.TheKeysWalkARowOfControlsAsItIsRead` (each pair stands and is walked in that order; Down
from a typed key is Next, then Cancel; Bluetooth's pair), `QuickFlyoutOffscreenTests.RenameTabsToSaveBeforeCancel`
(Tab, Tab, Up, and Enter on Save saves), `HotspotPresetTests.TheEyeKeepsTheKeysAndIsWalkedBeforeCopy`.

## Found and left: quick settings pages

- **Escape in a page's field** closes the page (or the folder) instead of letting go of the field first. §470's
  table says "one level back: a field lets go, a page goes back"; §88 leaves Escape to the folder whatever has the
  keys in a page ("A field being typed in takes every key but Tab and Escape"). The two do not agree for a field
  of a page; left for the person to say.
- **Left and Right between controls side by side** in a page (Next and Cancel, the eye and Copy) do nothing in the
  page and go to the folder; §88 and §248 have Up and Down walk a page's controls. Left as decided.
- **Bluetooth's "Remove device" is now walked before "Connect"**, because it stands before it (§NEW-K44), and it
  removes at once. If the keys should reach Connect first, the two should change places on the page, which is the
  person's to say.

---

# Every text box (§NEW-K50, §NEW-K51)

## §NEW-K50 A text box's Ctrl shortcuts are Ctrl without Alt, by one rule (2026-12-23)

AltGr is Ctrl+Alt to Windows, and on many keyboards it types a letter: Polish ą on A, ć on C, ź on X, ż on Z; Czech,
Hungarian and Slovak @ on V. Karpo's text boxes read Ctrl alone, so the key was taken for Ctrl+A, Ctrl+C, Ctrl+X, Ctrl+V or
Ctrl+Z first: "Krak" and AltGr+A selected everything and the ą that followed replaced it; AltGr+V pasted the clipboard in
front of the @; in a note AltGr+Z undid. §87 already said "never with Alt held, since Ctrl+Alt is AltGr", for the note's
formatting keys alone.

§NEW-K18 (a menu's field), §NEW-K39 (the lines' boxes) and §NEW-K40 (a page's field, a line's text box, a note) each mended
their own; this entry makes them one rule and closes the last two boxes:

- **One rule**: `KeyState.Shortcut(control, alt)` — Ctrl without Alt — and `KeyState.ShortcutControl`, the same read from
  the keys as they stood for the message. Every text box of the dock reads its shortcuts' Ctrl through it: a menu's field
  (`Flyout.Fields.cs`), a page's field (`TextField.Key`, which the Rename flyout, a quick page, the contacts' and the
  search's box share), a line's text box (`InlineEditor.Key`: the to-do list, a desktop's name, the converter, a
  notification's reply), a note (`NoteTile.CardKey`, its select all, copy, cut, paste, undo and redo), the contacts' Ctrl+C
  and the search's.
- **The edit bar's boxes** (a settings page's text and number boxes, the add page's search and a picker's:
  `Dock.EditDeck.cs`) read Ctrl alone still, and are mended here.

Ctrl alone is every shortcut it was, the caret's by words too.

Tests: `ShortcutKeysTests` (the rule's four cases; the keys held read by it; a menu's field, which is the edit bar's box
too, leaves its words alone under AltGr+A and selects them under Ctrl+A), beside `AltGrLettersTests`,
`MenuKeysTests.AltGrTypesItsLetterIntoAField`, `FolderKeysTests.AltGrTypesInTheSearchAndIsNoShortcut`,
`TodoKeysTests.AltGrTypesInATasksBox`, `DesktopsPresetTests.AltGrTypesInADesktopsName`,
`ContactsPresetTests.AltGrCopiesNothingAndHomeAndEndAreTheRowsEnds`, `NotebookLinesTests.AltGrLettersTypeInANote`. The keys
are held through `KeyState.Held`, never the person's keyboard, and no test presses Ctrl+V.

## §NEW-K51 An IME composes at the caret of every text box of a folder, and of the Rename flyout (2026-12-23)

Typing Chinese, Japanese or Korean, the IME shows what is being composed in a window of its own, and its candidates
under it. Karpo puts that window at the caret as a composition starts (`WM_IME_STARTCOMPOSITION`): §87 did it for a note,
and a menu's field has it. No other text box of a folder said where its caret is: Karpo's search, the contacts' search, a
field of a quick settings page shown as a line (a Wi-Fi key, a hotspot's name), a task, a desktop's name, a notification's
reply, the converter's amount; nor did the Rename flyout's name. There the window opened at the corner of the folder or
the flyout, or where the last note had left it, far from the box being typed in.

- **`TextField.CaretBox`**: where its caret stands, in the space the field is placed in, measured as `Paint` draws it
  (shown or blinked off); null while the field has not the keys.
- **`InlineEditor.CaretBox`**: where its caret was last painted, in its line's space; null until it is painted since it
  began.
- **The search, the contacts, the to-do list, the desktops, the notifications and the converter** say it as their line's
  caret (`CardCaret`), which the folder already asks for.
- **A page's field** is no typing line (the page takes its keys itself), so the folder asks the page by name
  (`QuickPageTile.FieldCaret`) where no line is typing (`FolderFlyout.ComposingAt`).
- **The Rename flyout** hears the message and places the window from its field's layer (`QuickPanel.ComposingAt`).
- **One placing** of the two windows, `FlyoutHost.ComposeAt`, for the folder, the flyout and a menu's field, which each
  had the same lines.

Not done: the edit bar's boxes (a settings page's text and number boxes, the add page's search). Their keys are the bar's
window's and their box is drawn in the flyout's window beside it, so the caret has to be carried from one window's space
to the other's; left, at the end of this file. In a line drawn mirrored (Arabic, Urdu, Persian) the caret is not mirrored
for the IME; those languages type without a composition window.

Tests: `WinSearchLineTests.TheBoxSaysWhereItsCaretStandsForAnIme`, `QuickPageLineTests.APagesFieldSaysWhereItsCaretStandsForAnIme`,
`QuickFlyoutOffscreenTests.RenameSaysWhereItsCaretStandsForAnIme`, `TodoKeysTests.ATasksBoxSaysWhereItsCaretStandsForAnIme`:
the caret is in its box, moves along as words are typed, and is nowhere once the box lets the keys go. No test starts an
IME; where Windows then puts its window is Windows'.

---

# Found and left, for the person to say

Gathered from the parts above and from what the audit found beside them; nothing of it was changed.

- **Escape in a text box of a quick settings page** (a Wi-Fi key, a hidden network's name) closes the page, or the folder,
  at once. §470's table: "one level back: a field lets go, a page goes back"; §88: "A field being typed in takes every key
  but Tab and Escape", Escape being the folder's. The two disagree for a field in a page.
- **Arabic, Urdu, Persian: Left and Right along the edit bar's entries and along a page's tab strip** go the other way
  round (`Dock.EditDeck.cs`, `(key == VK.VK_RIGHT) != Mirror.On`; §592: "mirrored right to left"), but the edit bar and its
  pages are not drawn mirrored (no `Mirror.Begin` in `SettingsPanel*.cs`, `Dock.EditDeck.cs`, `EditRail.cs`; only the back
  arrow and the chevrons turn). So Right goes to the entry drawn at the left. Either the bar and the strip are drawn
  mirrored (the languages' work) or those two lines are unmirrored; not both.
- **No key goes from the bar's widgets to the edit bar** (its entries, Add, Done): §7, "The display's edit bar is the
  pointer's". Tab skips the "+" buttons on the bar (§300). A copy following the pointer is put down by a click alone (§7,
  §298; §NEW-K25 only keeps Enter from pressing it). Tab walks the one bar that has the keys (§7). So a widget is added to
  the bar, and one is duplicated, by the pointer only.
- **Enter on an app button whose window list the keys hold up** puts the list away; a second Enter shows it again (§362
  item 1 decides the click; nothing says what Enter does there).
- **Win+T and Win+B in edit mode** do nothing now (§NEW-K7); they could put edit mode's focus on the first app button or on
  the tray.
- **A window card's thumbnail toolbar and media buttons** (previous, play, next; an app's own buttons) have no key; its
  close cross has Delete (§362 item 7).
- **The year view's days are stops of the arrows** (§471: "Its arrows and every day are the folder's stops, walked where
  they stand"), 122 of them in a folder's tree; Tab goes line to line, so they are no Tab stops. Left as decided.
- **Type to jump** is a control's list's alone (§521); a plain menu ignores letters.
- **A thing's Acts and a colour's swatch tool** in a menu's row have no key (`OptionMenu.cs`); the toggles' Remove has Delete
  now (§NEW-K17).
- **Page Up and Page Down in a line that walks its own rows** (the to-do list, the contacts, a folder's contents, the
  desktops) do nothing yet; Home and End are their ends now (§NEW-K36).
- **The pinned apps' line does not scroll** under "Pinned" (§641) where it is a sized line (§432, `CellIsland.Scrolled`):
  pins past its form are walked by the keys unseen, which `KeyboardSweepTests` says of StartPins on the base as well.
- **Bluetooth's "Remove device" is walked before "Connect"** now, standing before it (§NEW-K44); it removes at once.
- **The IME's composition window at the edit bar's boxes** (a settings page's text and number boxes, the add page's search)
  is not placed (`Dock.EditDeck.cs` hears no `WM_IME_STARTCOMPOSITION`): the keys are the bar's window's, the box is drawn in
  the flyout's window. Every other text box has it (§NEW-K51).
- **Right to left: what is typed into a page's field, the contacts' and the search's box** is drawn under the line's mirror
  (`TextField` draws its words itself, with no `Mirror.Keep`), against "Right to left"'s "a text box being typed in" kept
  upright.
