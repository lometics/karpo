## §NEW-D1 A block's words end before its Join (2026-12-23)

In the day and the week view a meeting's Join stands on its block against the right edge, the words beside it
(§208). The layout wraps the words in the room the Join leaves (`CalendarLayout.JoinIn`), but a title's last line
"takes the rest" and is cut where it is drawn, and the painter cut it at the block's edge: in a week's column
"Team check-in", half an hour long, ran under the camera, its last letters behind the button (the README's picture,
Saturday). The same for any title longer than its block has lines for: "Daily stand", "Quarterly pl" with the camera
on them.

- **A line beside the Join is cut short of it** (`CalendarPainter.LineRoom`): a line of the title or the details
  whose band the Join stands in is drawn in the room the layout wrapped it in, 5 DIP short of the Join, and ends
  in the ellipsis there ("Team c…"). A line under the Join, in a block taller than the button, keeps the block's
  whole width; so does every line over a Join at the block's foot.
- **The now-line breaks off for the same boxes** (`CalendarPainter.WordBoxes` asks the same room), so it no longer
  stops for words that are not drawn.
- Where the Join goes, and when a block has none, is §208's and did not move.

Tests: `JoinEverywhereTests.ABlocksWordsEndBeforeItsJoin` (meetings of 15, 30, 45, 60 and 120 minutes and two at
once, titles longer than their blocks, in the day and the week view one to three lists wide, at 100 and 150 %,
100 and 150 % text: no box of a block's words meets its Join; before, "Team check-in" in a 540 px week had words
at 747–795 under its Join at 778–798). Pictured: `join-words-<dark|light>-<100|150>.png`
(`JoinBesideWordsPictures`), looked at before and after.

## §NEW-D2 An unread message has a dot (2026-12-23)

The mail's messages were told apart by their sender's weight alone (§95: "semibold while unread"), 14 semibold
against 14 regular in the same ink. Side by side it can be seen; down a list of five it reads as one list, and a
screen reader was told nothing: a message's button was named by when it came, its sender and its subject.

- **An unread message has a dot in the accent** on its sender's line, 6 DIP at the list's text and as much larger
  as the text is (`MailIsland.UnreadDotDip`), a circle as the month's and the now-line's are: in the list's leading
  column, under the header's envelope, which is in the accent for the same reason. Where several inboxes show,
  each message's inbox has its bar in the middle of that column, and the dot stands before it, on the gutter. A
  read message's column is empty (or its bar alone).
- **The sender stays semibold while unread** (§95), the subject and the first words as they were: no words in the
  accent (§388), no envelope per row (§95).
- **To a screen reader the message says "Unread" first**: the dot is a piece of the line with that word
  (`dock.mail.unread`, in every language), and a row's name is its pieces' words in order
  (`FolderFlyout.StopNames`): "Unread, 4m, Sandra Gerber, Lunch on Friday? …". A read one's name is as it was.
- The line on one row is as it was: the newest message and how many are unread.

Tests: `MailCardTests.AnUnreadMessageHasADotAndSaysSoFirst` (the three unread of five have the piece, first of
their row and saying the word, on the sender's line, inside the leading column, clear of the inbox's bar; at 100
and 150 % and at 225 % text), `MailCardTests.OnlyAnUnreadMessagesLeadingColumnIsInked` (drawn: ink at the dot, none
in a read message's column; dark and light, 100 and 150 %), `MailPresetTests.NarratorSaysWhichMessagesAreUnread`
(the opened folder's UIA tree). Pictured: `mail-unread-<dark|light>-<100|150>.png` (`UnreadPictures`: one inbox, two
inboxes) and a "Two inboxes" panel on `mail-preset-<dark|light>.png`.

## §NEW-D3 Down a side bar, the time over a date is told from the date (2026-12-23)

The time-and-date face down a bar on a side is the time's parts one over another (§162) and the date's rows under
them (§598), all in one size, one weight and one ink, 4 px apart: at 13:11 on 13 November a 48-DIP bar read "13",
"11", "13/11", "2026", four rows of a date (the Store's side-bar picture).

- **The time's rows are in the strong weight** (`DateTimeFaceDrawing.SideTimeWeight`), and measured in it
  (`ClockFaceDrawing.SideTime`'s weight), so they still fit across every bar.
- **The date's rows are in the quieter ink** (`IslandInk.Secondary`), as a clock's label under its time is. With
  high contrast both are the text colour, as everywhere, and the weight and the room say it.
- **The date stands half as far again under the time**: 3 DIP or three leadings, where it was 2 or two.
- Still one row a part, never one line and never turned (§162); the date still has its month and its year and is
  never larger than the time (§598). Across a bar nothing moved: Windows' two lines, both regular in the primary
  ink (§118). The clock face alone is as it was.

Tests: `SideFacePictures.DownASideBarTheTimeIsStrongAndTheDateQuiet` (as drawn: the time's rows semibold in the
primary ink, the date's regular in the secondary and no larger, every row inside the room, the date further under
the time than the time's rows are apart; six thicknesses, dark and light, 100 and 150 %; across a bar two regular
lines in the primary ink), `SideFacePictures.TheClocksRowsFitAcrossEverySideBar` now measures the time over a date
in its own weight. Pictured: `side-faces-<islands|floating>-<dark|light>-<100|150>.png`, looked at before and after.
