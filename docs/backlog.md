# Karpo backlog

Collected 28–30 September 2026, when nothing here was started. Numbers stay stable, so an item can be
referred to by number; they follow the order the items were asked for, grouped here by theme. There is
no item 9.

Much has been built since: each item ends with its state on 2026-12-23, and § is a section of
`docs\widgets.md`. A bug is **done** only where a section says so. Bugs 22, 26, 27, 33 and 35 were
read again in the pointer audit of 2026-12-24 (§787 to §792); their state is of that day.

## Bugs

- **15. Network Properties crashes Karpo.** Clicking Properties in the network flyout takes the
  whole app down. Likely the new code that opens Windows' own properties dialog for a saved network.
  Status, 2026-12-23: **Done** — §17: the dialog runs in a Karpo process of its own
  (`WifiProperties.cs`); importing it from `wlanapi.dll` "ended the dock on every click".
- **26. Crash when starting any app, on another laptop.** Seen on a different laptop. This PC also
  logged three crashes (fail-fast, 0xC0000409) on 28 Sep at 23:47–23:48, with dumps in
  `%LOCALAPPDATA%\CrashDumps`. Worth reading those dumps too.
  Status, 2026-12-24: **Open — needs a dump from that laptop.** No § names it.
  `Karpo.Tests\Startup\NativeBoundaryTests.cs` ties the three crashes of 28 Sep to item 15's import;
  the other laptop's crash is recorded nowhere. Read again: every window procedure catches and logs,
  and `Program.cs` logs an unhandled exception, so a fail-fast as an app starts would come from
  native code on the new-window path (the icon, the app's id, the thumbnail) or from a stack
  overflow. Reading found neither.
- **12. Disk widget's read/write figures come and go.** They should always show, in a layout that
  doesn't shift as the numbers change.
  Status, 2026-12-23: **Done** — §24, "A disk's read and write stay put (backlog 12)".
- **16. Volume sound on every scroll notch.** Scrolling over the volume slider plays the tick once
  per notch; it should be debounced to one sound.
  Status, 2026-12-23: **Done** — §9: a run of notches "plays one tick … (300 ms) after its last
  notch …, not one a notch" (`Feedback.Notch`). The section states the behaviour without naming the
  item.
- **17. Energy saver icon doesn't update** after energy saver is turned on.
  Status, 2026-12-23: **Done** — §17, §177: energy saver is read from its own status
  (`EnergySaver.cs`), and every view redraws on its broadcast. The section states the behaviour
  without naming the item.
- **20. App previews stay open** after the pointer has moved away.
  Status, 2026-12-23: **Done** — §20: "A leave no message told of closes it too"
  (`PreviewHover.cs`).
- **21. No hover highlight inside a subfolder.** Folders and pins inside a folder's subfolder don't
  highlight their background on hover.
  Status, 2026-12-23: **Done** — §9, "(backlog 21)".
- **22. Spotify's media buttons sometimes missing** (previous, play/pause, next).
  Status, 2026-12-24: **Open — needs the person's PC.** No § says it is fixed; the code names the
  item (`Karpo.Dock\MediaReads.cs`, `MediaReadsTests`), and §20's thumbnail toolbar (2026-10-09)
  reads a window's own buttons, "unproven until seen with Spotify on the person's PC".
- **27. Windows Security's "action recommended"** shows on Windows' taskbar but not on Karpo's.
  Status, 2026-12-24: **Probably done — needs the person's PC.** No § names it; the code does
  (`Karpo.Dock\Tray.cs`, `EnsureFirst`: an icon never seen added is asked for again), with no test.
  The Security widget watches antivirus and firewall only, by decision.
- **33. Suggestion boxes reset the text** after every keystroke (to confirm which boxes: stock
  symbol, weather place, time zone, widget search).
  Status, 2026-12-24: **Done.** The settings app's three boxes (place, symbol, time zone) — §22;
  they went with the app (§341). Today's fields keep what is typed while the setting changes under
  them (`MenuTextField.Show`; `MenuTextFieldTests.TheSettingChangingUnderItNeverTakesWhatIsTyped`);
  the pointer audit could not make one reset.
- **35. Clicking away doesn't clear focus.** After clicking into a text field, clicking empty
  space doesn't take the focus or selection away; only another text field or navigating does.
  Most other controls behave the same, less visibly. (To confirm: Settings, Karpo's flyouts, or
  both.)
  Status, 2026-12-24: **Done** — §22 for the quick panel, §521 and §525 for the settings boxes, and
  §788 for a menu's fields and a quick page's text box in a folder; the settings window's half
  went with the app (§341).

## Editing the bar and adding widgets

- **39. Add buttons on the bar.** An add button at the end of the taskbar, and add buttons to the
  left and right, where the spacers sit. **Reworked with the three sections** (2026-10-05: the bar
  goes back to three sections, left, middle and right, or top, middle and bottom; spacers removed
  completely): every section has its own add button at its end, adding into that section, and an
  empty section keeps its add button (and is a drop zone) in edit mode while taking no room at rest
  (docs\widgets.md §7b, §13).
  Status, 2026-12-23: **Done** — §7b, §13, §300 (a "+" at every section's inner ends, one in an
  empty section), §576.
- **40. No widget gallery any more.** Clicking add anywhere opens one list of widgets, grouped, each
  with its icon and name. One list, which may use several columns when needed. Since 2026-10-05 the
  list has no spacer: the bar's three sections replace it.
  Status, 2026-12-23: **Done** — §7, §7b; since §136, §576, §578 and §593 it is one add page of
  tiles, grouped by subject, at the edit bar. Asked for again 2026-12-29: since §808 that page is a gallery, each tile picturing
  its widget.
- **1. Settings, Remove and Duplicate only in edit mode.** These rows appear in a widget's
  right-click menu only while the taskbar is in edit mode.
  Status, 2026-12-23: **Done** — §7b, settled by §257 ("should only appear in edit mode"); Duplicate
  is Cut and Copy since §129.
- **3. Three widget libraries:** one for the taskbar, one for grid folders, one for list folders.
  Status, 2026-12-23: **Done** — §7b. The grid library went with grid folders at the person's word
  (§70: "should be deleted completely"): two libraries today, the taskbar's and the list's.
- **5. Edit button on folders.** An edit icon in the bottom-right corner of a folder that switches
  to edit mode. **Taken out again** (2026-10-05: "remove the edit button and close button from the
  folder views again"), with the close control an arranged folder had in the same place.
  Status, 2026-12-23: **Dropped at the person's word** (2026-10-05, above; §7b).
- **24. Make adding widgets easier.**
  Status, 2026-12-23: **Done** — §7b, §136, §576, §593: a search, ready-made groups, a tree of
  subjects, and the pick under the pointer a ghost that a click places.
- **4. Improve editing the bar in general.** Parked: the person will try the add buttons, the
  widget list and the folder edit button first (39, 40, 5) and say what still bothers them.
  Status, 2026-12-23: **Partly.** Still parked: edit mode was rebuilt since (§42, §43, §150, §520,
  §575, §593) and typing finds a widget (§7b, "Left for item 4"), but adding several in one visit is
  not built and the person has not said what still bothers them.

## Pins and folders

- **2. Pins synced with Windows.** A pin added to Windows 11's taskbar is added to every open or
  visible Karpo layout, after its last pin. Removing a pin in Karpo removes it from Windows'
  taskbar too, but only once no layout holds it any more.
  Status, 2026-12-23: **Done** — §23.1, §668 (`Karpo.Core\WindowsPins.cs`).
- **14. Folder widget for list and grid.** Shows a folder's contents inside the card or line,
  styled like the drive flyout's items. **Consolidated into the pin** (2026-10-04, with 28: "there
  should only be one way to pin/show a folder. the pin should be that way"): a pin to a folder set to
  show "Its contents" is this card and line, and on the taskbar a row of the folder's items, a
  button each, optionally with their titles. The separate widget is gone; a file that held one reads
  it as such a pin (docs\widgets.md §32).
  Status, 2026-12-23: **Done** — §9, §32. A widget of its own again since §380 ("lets split folder
  and pin again"), a folder's list line only (§70, §492), in File Explorer's views (§498).
- **28. Folder pin modes.** A pin to a folder gets one of three click modes:
  - open the folder in File Explorer;
  - one level: a flyout of its contents;
  - cascading: subfolders open submenus, with unlimited depth, each opening **on click**, not on
    hover.

  **Consolidated** (2026-10-04, with 14): a pin to a folder has two settings, the same on the
  taskbar, in grid folders and in list folders — how to show (just the folder, or its contents) and
  its navigation (these three modes), which applies to the pinned folder itself with "Just the
  folder" and to each subfolder shown with "Its contents"; files always just open. The lists have no
  folder title and no "Open in File Explorer" footer (a folder row's right click has it), and the
  cascade goes as deep as the folders do from every place. The grid's "always File Explorer" is gone
  (docs\widgets.md §32).

  Status, 2026-12-23: **Partly, reshaped at the person's word.** Built in §32; then §380 split the
  pin from the folder's contents, §398 made a subfolder open in place rather than as a submenu, and
  §492 took the taskbar's part out. Today a pin to a folder opens File Explorer, and the Folder
  contents line opens File Explorer or goes into subfolders in place, on click, at any depth
  (`PinFolderNavigation`). There is no one-level flyout and no cascading submenu.
- **29. Heading for list view.** A title line to group the lines under it; one level only, list
  view only.
  Status, 2026-12-23: **Done** — §9 ("backlog 29"; `HeadingTile.cs`).

## New widgets

- **10. Snipping Tool shortcut** that starts a screenshot straight away, if Windows allows it.
  Status, 2026-12-23: **Done** — §7 (`ms-screenclip:`).
- **13. Clipboard history.** Taskbar only; shows the recent clipboard values, images too if
  possible, in a flyout.
  Status, 2026-12-23: **Done** — §7, §101: a ready-made folder holding the clipboard line.
- **18. Settings shortcut** that opens Windows Settings.
  Status, 2026-12-23: **Done** — §7.
- **23. Phone Link shortcut.** A widget that opens Phone Link. The app offers no way to read its
  data, so a shortcut only. **Removed at the person's request** (2026-10-04: "remove phone link
  widget completely from everywhere. it can just be replaced by a user by a pin"). A bar or
  folder that held it gets a pin to Phone Link in its place.
  Status, 2026-12-23: **Dropped at the person's word** (2026-10-04, above; §7).

## Widget improvements

- **7. Now playing shows its source.** The flyout shows the playing app's icon, or where possible
  the favicon of the website it plays on.
  Status, 2026-12-23: **Done** — §9, §422: on the now-playing line. Not on the bar's face (§422,
  "Not done").
- **11. Graphs across the whole widget.** Processor, memory, graphics and the other graphs, and
  stock, span the whole width and fade behind the text.
  Status, 2026-12-23: **Done** — §24. §55 took the graph off the bar for the performance readings,
  at the person's word.
- **19. Bluetooth flyout shows paired devices only.** An "Add device" button opens Windows' own
  settings for adding a device.
  Status, 2026-12-23: **Done** — §17.
- **31. Bluetooth battery as an icon.** A device's battery shows as a battery icon filled to its
  level (with the percentage beside it, as Windows does).
  Status, 2026-12-23: **Done** — §17.
- **32. Stock chart range.** Each stock widget can be set how far back its chart goes, including
  "the last X years".
  Status, 2026-12-23: **Done** — §25; the widget is "markets" since §253 and §258.
- **34. Search and Search Google in Windows 11's style.** Both get an option to show a search box
  or only the icon, and the box looks like Windows 11's.
  Status, 2026-12-23: **Done** — §28. The Search Google half was dropped at the person's word (§28,
  2026-10-11: "remove the web search widget alltogether").

## Search and Start

- **36. Search closes on a second click.** Clicking Search while Windows Search is open closes it
  instead of opening it again.
  Status, 2026-12-23: **Done** — §28.
- **37. Karpo's flyouts close Windows Search.** Opening any Karpo flyout closes Windows Search (and
  Start) if it's open.
  Status, 2026-12-23: **Done** — §28.
- **38. Start is Windows' Start.** Karpo's own Start menu was built, then removed at the person's
  request: the Start button, a lone press of the Windows key and Ctrl+Esc always open Windows' own
  Start, placed at Karpo's Start button (the first one where there are several).
  Status, 2026-12-23: **Done** — §26, §373, §666. A ready-made "Start (beta)" folder exists beside
  it since §641; the button still opens Windows' Start.

## Defaults and screens

- **25. Better defaults.** Windows' taskbar hidden by default, and Karpo's never hidden.
  Status, 2026-12-23: **Done** — §23.2, §465 ("when karpo is running the windows taskbar should
  never show. also not configurable").
- **30. Keyboard layout on the default bar,** as on Windows 11.
  Status, 2026-12-23: **Done** — §23.3, §124.
- **6. Same layout on every screen.** An option that switches the layout on every screen when it
  is switched on one.
  Status, 2026-12-23: **Open.** Built in §23.4, gone with §41's named layouts (2026-10-07) and not
  back; no word of the person's drops the option by name, so whether it is dropped is theirs to say.
- **41. The default layout is Windows'.** "you should make the default layout that shows with new
  installations as close as possible to how windows would show it": a new install's or a reset's bar
  is Windows 11's taskbar entry by entry, following Windows' own taskbar settings (docs\widgets.md
  §23.5).
  Status, 2026-12-23: **Done** — §23.5, §167.

## Later: to brainstorm, not to build yet

- **8. Workspaces.** Saved sets of apps, each with its screen, position and size, started with one
  click.
  Status, 2026-12-23: **Open**, as its heading says: to brainstorm, not to build.
