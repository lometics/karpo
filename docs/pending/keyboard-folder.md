# Pending decisions: the keyboard in the open folder and its lines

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
