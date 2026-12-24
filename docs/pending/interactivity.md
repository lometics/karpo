# Pending decisions: pointer interactivity

Entries of the pointer audit of 2026-12-23, to be numbered into `docs/widgets.md`. Cited in the code as `§NEW-I1` … `§NEW-I6`.

## §NEW-I1 Small turns of the wheel add up to a notch (2026-12-23)

A precision touchpad, and a wheel that turns freely, send many small turns (a few units each) where a notched wheel
sends 120 at once. Three places read each message by itself:

- **The bar's volume, brightness and sound face** (`VolumeIsland.Wheel`, `BrightnessIsland.Step`,
  `FolderIsland.Wheel`) took any turn short of a notch for a whole one — "a notch each, never nothing" —, so two fingers
  moved a centimetre over the volume widget stepped it once per message: twenty, thirty steps of two, the volume from 40
  to 100 in one stroke. They keep what a turn leaves short of a notch now and step once it is whole
  (`SliderMath.Notches`, the rule the panel's and the folders' sliders already had as `SliderMath.Wheel`). A notch is
  still two, a notched wheel is unchanged.
- **A menu's scroll** (`Flyout`, WM_MOUSEWHEEL) moved by `delta / 120 × step` and rounded the place to a whole px in
  the same line: a turn of a unit or two was under half a px, rounded away every time, and a long menu (the time zones,
  a settings level) did not move under a slow two-finger scroll at all. What the rounding leaves is owed to the next
  turn (`Flyout.WheelScroll`). A notch scrolls what it did; a stepper under the pointer still takes the wheel (§502).

Tests: `QuickSettingsTests.SmallTurnsOfTheWheelAddUpToANotch`, `StepperWheelTests.SmallTurnsOfTheWheelScrollAMenu`
(pure); `SoundIconTests.TheWheelStepsTheVolumeTwoANotchBetweenTheEnds`,
`CardPointerTests.APressThatMovesNothingAfterTheWheelDoesNotTick`,
`BrightnessWidgetTests.OnlyItsOwnScreenSetsTheBarsDisplayAlone` (KARPO_UI_TESTS=1: turns of 10, 30 and 40 that step
only once they make 120).

By hand, on a real touchpad: two fingers over the bar's volume and brightness, and down a long menu, slowly.

## §NEW-I2 A press elsewhere takes the keys out of a menu's field and a page's text box (2026-12-23)

Backlog 35, where it still stood: "After clicking into a text field, clicking empty space doesn't take the focus or
selection away". §22 ("A click on nothing in particular ends the editing") settled it for the quick panel, §521 and
§525 for the settings panel's boxes, and the notes', to-dos' and contacts' lines end their typing at a press elsewhere
in their folder. Two places were left.

- **A menu's field** (`Flyout.Fields.cs`; §219): only the keys took the keys out of it (Escape, Tab, the arrows onto
  another row). A press on another row that leaves the level standing (a tick, a switch, a stepper), or on the
  level's own room (a heading, a rule: every other px is a row's, §379), left the caret blinking and the words
  selected, and what was typed next still went into the box. A left press that is not a field's now lets the field
  with the keys go (`FieldPressedAway`, `FieldLeft`):
  - on the menu's room at once; on a row once the button is up and the press has been that row's click
    (`FieldLeftAfter`, from `Flyout.Message`). The click first: one that shuts the level or the menu (its head, a row
    with a level of its own, a choice) leaves the field as it always did, and nothing moves under a press — not the
    rows that go with a line's suggestions, not a menu shown again for what the line kept. Only the field the press
    went down off lets go, never one a level the click opened gave the keys to.
  - a line's words are kept and its suggestions go, as on every other way out of it (§332); a search keeps its words
    and its rows (the level is still the search's: a key typed over one of its results goes back into it, as
    before); a filter keeps filtering.
  - a press on a colour's spectrum or slider puts back a hex typed and not kept first: the colour mixed by hand is
    the one kept (§523), where the half-typed hex was kept over it as the menu closed.

  The pointer only roaming still takes nothing (§219), and a press outside the menu closes it as ever.
- **The clear button of a menu's field** counted from the press that gave the box the keys: a box without the keys
  shows no button, but a press at its far end — to put the caret after the last letter, the hex box's above all (§559:
  not focused as its picker opens) — emptied it. It is a button only where it showed as the press came
  (`FieldPressed`).
- **A quick page's text box in a folder** (a network's key, a hotspot's name: `QuickPageTile`): a press beside the
  controls on its own line ended the editing (§88), a press on another line of the folder or on the folder's own room
  did not: the line is not one of the lines that type (`CellIsland.TypingOn`), so the folder never told it. Every
  other line is told of the press now (`CellIsland.PressedElsewhere`, nothing by default), and the page's line lets
  its control go as it does for the press beside them.

Tests (KARPO_UI_TESTS=1): `MenuFieldTests.APressOnTheMenusRoomTakesTheKeysOutOfTheField`,
`.AClickOnAnotherRowTakesTheKeysAndIsStillItsClick`, `.APressWhereNoClearButtonShowsEmptiesNothing`;
`QuickPageLineTests.APressOnAnotherLineOfTheFolderEndsTheEditing` (a real folder window).

Left as it is: a right press elsewhere in a folder does not end a line's typing (its release opens that line's menu
over the folder, and the words are there when it closes); the settings panel's add-page search keeps the keys under a
press on the page's empty room (§525, §650: typing anywhere on the page searches).

## §NEW-I3 A tooltip comes once the pointer has rested, and a press sends it away (2026-12-23)

§500 has the tooltip "the host's own — the menu's, the folder's, the bar's — after Windows' hover time, as their
buttons' are". The bar's did not wait: it came the moment the pointer crossed a button, so a pointer on its way
across the bar trailed a tooltip from button to button, an open app's button flashed its name for the 80 ms before
its window list opened (PreviewHover), and a click left the tooltip standing over the button it had just pressed.

- **The bar** (`TipRest`, `DockWindow.ShowTooltip`): the tip comes once the pointer has rested on the button for
  Windows' hover time (SPI_GETMOUSEHOVERTIME, 400 ms unless changed; the bar's timer `TIP`). With one up, the next
  button's comes at once, as Windows moves a tooltip along its taskbar — also across the gap between two buttons
  (100 ms, Windows' reshow time). A button going down, any of the three, sends it away, and what was pressed has none
  again until the pointer has been somewhere else. The bar laid out again under a still pointer (a window renamed)
  neither starts the wait again nor takes the tip down. A demo's bar (`--demo`) shows its tooltip from the start, as
  before; what a button says for a moment (`Say`, "can't close…") is not waited for.
- **A folder** (`FolderFlyout.Tips.cs`) already waited, but its tip came back 400 ms after every click on the part
  it was for: over the arrow someone was stepping the months with, at every pause. The part pressed has none again
  until the pointer has been elsewhere, or the folder has closed (`tipSpent`).

Tests: `TipRestTests` (pure, the rules against a clock of the test's own: the rest, a pointer crossing, the bar laid
out again, one button to the next, the gap, a press, leaving the bar);
`FolderTipTests.ATipStaysAwayAfterAPressUntilThePointerHasBeenElsewhere` (KARPO_UI_TESTS=1: the calendar folder's
"next month" arrow). The bar's own wiring needs a bar on the real desktop: by hand — rest on Start, slide along the
app buttons, click one, rest again on it, leave and come back.

## §NEW-I4 Only the left button drags on a bar (2026-12-23)

A press on a bar at rest may become a drag: the bar's edge pulled, a slider's thumb, a widget moved along an unlocked
bar (§663), the bar carried to another edge (§534). All but the last began for the wheel's button too.

- A middle click is a click of its own (a new window of the app, the sound face's mute; any other widget's click).
  Held and moved a few px on a widget of an unlocked bar, it turned edit mode on with the widget on the pointer — and
  edit mode ignores a middle release, so the widget stayed on the pointer until the next left click. On a slider's
  track it set the level where it landed; on the bar's edge it resized the bar.
- `DockWindow.Pressed` begins a drag for the left button alone. The middle button's press and release are the click
  they were.
- A pressed button whose press lost the mouse to another window (with a widget or a tray icon held) kept its pressed
  look, its release never coming: it springs back as the hold is dropped (`DockWindow.CaptureChanged`).

No test: the gate is one condition in a bar's window procedure, which only a bar on the real desktop runs. By hand, on
an unlocked bar: middle-press an app button and move a little (a new window, no edit mode); middle click the volume
slider's track (the level stays).

## §NEW-I5 A window list is its app's, not its place's (2026-12-23)

The open window list is kept by its button's place along the bar (`Preview.Tile`). When windows come and go the bar's
buttons are worked out again and the list is laid out again for the button at that place (`Dock.RefreshPreview`). An
app that is not pinned loses its button with its last window — closed from its card's ×, the pointer still there —
and the next app's button moves into its place: the list filled with the next app's windows under the pointer, and
the second click of someone closing windows one after another closed one of those.

The list is laid out again only while one of the windows it listed is still among those its button lists
(`PreviewHover.SameApp`); otherwise it closes, as it always did when the place was left empty. A window more or less
of the same app lays it out again as before; a list a click or the keys hold (§362) closes with its app in the same
way.

Tests: `PreviewHoverTests.A_list_whose_button_place_is_another_apps_is_not_that_apps` (pure). By hand: two unpinned
apps side by side, the first with one window; hover it, close the window from the list's ×.

## §NEW-I6 A greyed control of a page takes its press (2026-12-23)

In a folder, a quick page's hit test (`QuickPageTile.Under`) skipped a control that is greyed and went on to what
lies under it. An opened network's "Next" is greyed until a key is typed and lies over the network's row, whose click
shuts its card (§605): a click on the greyed button shut the card, the "Connect automatically" tick and the card's
place lost. The quick panel never did this (`QuickPanel.Topmost` finds the greyed control and does nothing with it).

A greyed control on top takes the pointer and answers nothing, in a folder as in the panel: no hover, no press, no
tooltip of the row behind it. Labels and backgrounds let the pointer through as before (`Widget.HitTestVisible`).

Test (KARPO_UI_TESTS=1): `QuickPageLineTests.APressOnAGreyedButtonIsNotTheRowsUnderIt`.
