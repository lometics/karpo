# Pending decisions: the keys in the settings pages and on the bar being edited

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
