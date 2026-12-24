# The keys in Karpo's menus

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
