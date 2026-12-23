# Pending decisions: the keys in the settings pages and on the bar being edited

Entries for docs\widgets.md, written beside it while several changes are in flight; their numbers (§NEW-K20 …) are
placeholders the code cites until they are given their own.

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
