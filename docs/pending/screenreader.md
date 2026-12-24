# Pending decisions: screen reader (UI Automation)

Entries of the screen reader audit, to be moved into `docs/widgets.md` under their final numbers. Cited in the code
as `§NEW-U1` … `§NEW-U9`.

## §NEW-U1 What changes under the keyboard is said (2026-12-23)

Karpo told UI Automation where the keyboard is (`Uia.FocusMoved`) and nothing else. A switch switched by Space, a
slider stepped by an arrow, a group opened, a row chosen, a dropdown's new choice: the tree had the new state the
next time it was asked, and nobody was told to ask. Narrator said "Bluetooth, off" on arriving and stayed silent
when it went on.

Now the element with the keyboard is held against what a screen reader last heard of it (`Entry.Said`), and what
differs is raised as property-changed events (`UiaRaiseAutomationPropertyChangedEvent`): the toggle state, the
expand/collapse state, the selection, a slider's value, a value read beside a pattern, the item status, the name,
enabled. `UiaChanges.Between` says which (pure); `UiaChanges.Moved` says the element became another one with nobody
having said so (its content made again under the same keys), which is raised as the focus moving.

The look is a timer of the window's own (`Uia.CheckTimer`), armed from the dock's one window procedure
(`Uia.Touched`): 80 ms after something a person did (a key, a click, a screen reader's act; `Uia.IsInput`), else at
most every 500 ms, and only while the keyboard is in a window and a client listens. Without a screen reader nothing
is built and no timer runs.

Two things are deliberately not told. A text box's words (`UiaRole.Edit`): typing is said as it is typed, by the
screen reader's own echo. And a name that changed with nobody at the keys (`UiaChanges.OnItsOwn`): a clock's and a
meter's change all day, and a focus resting on one would talk for ever; a state, a value and a status are still told
when they change by themselves (a switch Windows took a moment to switch).

Tests: `NarratorTests.WhatChangesUnderTheKeyboardIsToldAsItsPropertiesChanging`.

## §NEW-U2 Place in its set, out of sight, shortcut, and a value beside a pattern (2026-12-23)

The providers answered no `PositionInSet`/`SizeOfSet`, so Narrator said "Pin to taskbar, menu item" and never
"2 of 7"; `IsOffscreen` was never answered, so what a scrolled panel had cut away read as there; a menu row's
shortcut ("Ctrl+C") was drawn and not said; and an element had one pattern, so a dropdown could open or say its
choice, not both.

Now: a list item, a menu item and a tab say their place among their own kind under their parent
(`UiaTree.PlaceOf`: a header between two rows is not counted); an element wholly outside its room is off screen
(`UiaTree.Offscreen`; the room is its window's, or `UiaNode.Room` where it stands in another, as a submenu's rows
do); `UiaNode.Accelerator` is `AcceleratorKey`; and `UiaNode.Value` beside another pattern is a read-only
`IValueProvider` next to it (a dropdown: Expand and its choice).

Tests: `NarratorTests.AnItemSaysWhereItStandsAmongItsOwnAndWhetherItShows`,
`NarratorTests.TheProvidersAnswerPlaceShortcutSightAndAValueBesideAPattern` (the providers called through their own
tables, as a client calls them).

## §NEW-U3 A line's own keys are followed (2026-12-23)

A folder's line that walks its own keys (the month's days, a calendar view, the to-dos, a note, a quick settings
page inside a folder) is one stop of the folder's (§471), and that stop was all a screen reader had: the arrows
moved a ring from day to day, from task to task, and Narrator said nothing, because to UI Automation the focus had
not moved.

Now what the line's keys are on is an element under that stop while they are on it, and it is the focused one, so
each press is said (`FolderFlyout.OwnKeyedNode`; its id carries `OwnBit`, the line and the target, so it is another
element as the keys move and the same one while they stay). The line says what it is where a name is not enough
(`CellIsland.OwnKeyedSaid`): a day is its date in full, "Today", how many events and the holiday's name
(`CalendarLines.DaySaid`); a task is a tick box, ticked or not, with "Important" and its due day as its status, and
the box a task is typed in an edit box with its words; a note is an edit box with its text; a control of a quick
settings page is what `PanelAccess.Describe` says of it. Any other line's is named as a stop is (its tooltip, else
its words), found by `LineFocus.Part`. Pressed by a screen reader it is Enter on it, toggled Space, posted as the
keys' own press; only while the line's keys are still on it, since they are the only way onto another.

Tests: `KeyboardSweepTests.NarratorFollowsALinesOwnKeys` (the month), `NotebookLinesTests.TheTaskTheKeysChoseIsSaidAsATickBox`.

## §NEW-U4 A cascading submenu is in its menu's tree (2026-12-23)

Only a root menu's window has a tree (`MenuAccess`). A submenu that opens beside its row is another window with
none, so Right on "Sort by" took the keys into a list Narrator could not see: silence until Escape.

Now the rows of an open side submenu are the children of the row that opened it, in the root's tree, to any depth
(ids `depth << 16 | row`), each standing where its own window shows it (`UiaNode.Room`); the row the keys are on
there is the focused element, and the move is told (`Flyout.UiaKeysMoved`). A row that opens a submenu is
expand/collapse (collapsed, expanded while it is open) instead of a plain button; a row's shortcut is its
accelerator, and what it opens its help. Asked by a screen reader, a row inside a submenu is focused or chosen
there, and a parent row collapses its submenu.

Left as it was: a menu that configures (the edit deck's side menus), which already had its own tree, and
`ElementProviderFromPoint` over a submenu's own window, which still finds nothing (the rows are reached by the keys
and by walking the tree).

Tests: `InlineMenuTests.ACascadingMenusSubmenuIsInItsTree`.

## §NEW-U5 Every stop of the bar's keys takes the focus (2026-12-23)

On a bar only an app button, "…", a tray icon and the chevron answered `IsKeyboardFocusable`; Start, Search, Task
view, a widget's cell, the clock and show desktop did not, though Win+T and the arrows stop at every one of them.
A screen reader that checks before following (NVDA does) dropped the focus there.

Now an entry is focusable exactly where the keys stop (`KeyStops.RegionOf`), one rule for both.

Tests: `NarratorTests.EveryEntryTheKeysStopAtTakesTheFocus`; `TheTreeSaysWhatEachEntryIsAndWhereItStands` updated.

## §NEW-U6 A panel's text boxes, chosen rows, segments and dropdowns say what they are (2026-12-23)

In a panel of controls (the quick settings, search, the mail, a share, the settings pages):

- a text box was an edit with a name and no value: what was typed could not be read back, nor set, and an empty
  one with a placeholder had no name at all. It is a value now (read, and set by a screen reader), named by its
  label, else its placeholder; the placeholder is its help where it has both; a password box says it is one and
  gives no value.
- a list's chosen row (the connected network, the playing device) said nothing of being chosen. It is a selection
  item, selected. Its status is its detail and the words at its end, no longer the glyph drawn there.
- a segmented control's parts were buttons by their name, and nothing at all where they had only their text. They
  are list items, the chosen one selected, and say "2 of 3" (§NEW-U2).
- a dropdown was a button by its name, its choice unsaid. It is a combo box, collapsed, with its choice as its value.
- every control's `AutomationId` was its localized name, so it changed with the language and two controls of one
  name shared it. It is the control's kind and place now (`Button1`, `Slider4`).

Tests: `NarratorTests.APanelsTextBoxesRowsSegmentsAndDropdownsSayWhatTheyAre`; `APanelsControlsSayWhatTheyAre`
(the ids).

## §NEW-U7 An alarm ringing and a timer over are told (2026-12-23)

An alarm rang and a countdown ran out with a sound, a line that changed and a mark on a shut folder: nothing a
screen reader says. A person who cannot see the bar heard a chime and did not know whose.

Now both are a notification on the first bar's window (`Dock.Tell`, `Uia.Announce`): "Gym, Ringing" (the alarm's
name, else "Alarm"; `Dock.RingingSaid`), "The timer is over", "Focus time is over" — the words the line and the face
show, so no new strings. Nothing is opened and nothing takes the focus, as before.

Tests: `AlarmTests.ARingingAlarmIsToldByItsName`.

## §NEW-U8 A folder's line says which it is and what it shows (2026-12-23)

In an open folder every line and card was called by its widget's kind (`Info.Title`). A folder of nine apps was
"Pin, button" nine times; the battery's line "Battery" without its charge; the clock's "Clock" without the time; an
alarm's switch "Alarm, button" with no word of being on or off; a stop named by what it shows could be named by a
glyph of the icon font, which a screen reader says as nothing or as a code point.

Now a line is called as the bar's cell of the same widget is (`FolderFlyout.LineSaid`, after `Dock.DescribeCell`):
why this PC hasn't got it, else its tooltip's first line (a pin its app, the battery its charge, a meter its
reading), the rest its help. With no tooltip, a row the folder draws itself is called by the name drawn on it, and a
card by its widget and the words it shows that are no stop's (`FolderFlyout.LineName`: at most eight pieces, 240
characters; a clock's time, an alarm's name, time and "Rings in 8 h"). A card that walks its own keys stays its
widget alone: what it holds is said as the keys walk it (§NEW-U3).

A stop that is more than a button says so (`CellIsland.StopSaid`): a switch line, the switch beside a page's way in,
each button of a row of toggles and an alarm's switch are toggles with their state (the alarm's called by its name
and time), so §NEW-U1 says "on" as they are switched; an alarm's Snooze and Dismiss are named when drawn as glyphs.
A switch whose state Windows tells no app stays a button named as it reads. Toggled by a screen reader, such a stop
is Enter on it, as invoked. A slider is a slider at its level, where it was a button that said nothing of it: the
brightness line's, and every control of a sound line as the sound page's own is (`PanelAccess.Describe`: the volume
and an app's sliders, a mute, a device's row and whether it is the one in use). Set by a screen reader it is stepped
there from where it stands, as the keys step it (`CellIsland.CardStep`), and §NEW-U1 says the level as the arrows
move it. A day of the year's view, which is a stop of the folder's (§471), says its date in full
and "Today": by its number alone a stop of every month shown was called "24".

Only words name anything (`FolderFlyout.Speakable`): a piece that is a glyph of the icon font alone, or a plate
other pieces stand on, is left out of a line's and a stop's name.

Tests: `KeyboardSweepTests.ALineIsCalledByItsWidgetAndTheWordsItShows` (pure),
`KeyboardSweepTests.ALineSaysWhatItShowsAndASwitchWhereItStands` (a clock, a switch, Wi-Fi with its page, an alarm,
a row of toggles and a pin in one folder; the alarm's switch toggled by a screen reader),
`KeyboardSweepTests.AYearsDaysSayTheirDates`, `KeyboardSweepTests.ASliderStepsByTheKeys` (the brightness, read and
set), `FolderSliderTests.ASliderInAListLineFollowsTheDrag` (the volume, read and set).

## §NEW-U9 The window list's cards are in the bar's tree (2026-12-23)

Win+T on a button with windows puts their list up and the arrows walk its cards (§362): Enter brings one forward,
Delete closes it. The list is a window with no tree, so a screen reader said the button and then nothing: the cards
were walked and chosen in silence.

Now the cards of the list standing over a button are that button's children in the bar's tree (`Dock.CardsSaid`,
`BarUia.WithCards`): list items by their windows' titles (the app's own thumbnail tooltip where it set one, as the
card is headed), standing where the list shows them (`UiaNode.Room`: the list's own room), "1 of 3"; the card the
keys are on is the focused element and each arrow is told (`Dock.ListKey`). Pressed by a screen reader a card is
its click; focused while the keys are on its button, the keys go onto it.

Left as it was: a card's close cross and an app's thumbnail buttons, which the keys do not reach either (Delete
closes a card's window); `ElementProviderFromPoint` over the list's own window.

Tests: `NarratorTests.AWindowListsCardsAreUnderTheirButton` (the tree; the list itself needs running apps).
