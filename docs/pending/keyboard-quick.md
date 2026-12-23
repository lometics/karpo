# Pending entries for docs\widgets.md: the keys in quick settings pages, their controls and the text editors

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

## Found and left

- **Escape in a page's field** closes the page (or the folder) instead of letting go of the field first. §470's
  table says "one level back: a field lets go, a page goes back"; §88 leaves Escape to the folder whatever has the
  keys in a page ("A field being typed in takes every key but Tab and Escape"). The two do not agree for a field
  of a page; left for the person to say.
- **Left and Right between controls side by side** in a page (Next and Cancel, the eye and Copy) do nothing in the
  page and go to the folder; §88 and §248 have Up and Down walk a page's controls. Left as decided.
- **Bluetooth's "Remove device" is now walked before "Connect"**, because it stands before it (§NEW-K44), and it
  removes at once. If the keys should reach Connect first, the two should change places on the page, which is the
  person's to say.
