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
