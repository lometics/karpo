# Pending decisions: the menu tests that had gone red

Entry of the integration of 2026-12-24, to be numbered into `docs/widgets.md`. Cited in the code as `§NEW-T1`.

## §NEW-T1 Five menu tests follow the menus as they are (2026-12-24)

Five tests that draw real menus (`KARPO_UI_TESTS=1`, which the runner does not set) were red on `master` itself, each
for a change to a menu made after the test was written. None showed a fault in a menu; each test is put right.

- **A number's row is opened by its words.** Since §521 every number's row opens a level of its field, and its
  stepper stands at the row's end, as wide as its widest figure (§456). In the 480 px configuration menu the stepper's
  "−" stands over the row's middle ("How long the slider is", "Days ahead"), where the tests' click lands: it stepped
  the number and opened nothing. `Flyout.ClickWords` (tests only) clicks the row's words;
  `InlineMenuTests.EveryWidgetsMenuOpensItsLevelsInPlace` and `MenuHitSweepTests.TheHeadGoesBackFromAnywhereOnIt` use
  it for a number's row.
- **A colour is under its section.** §592 and §626 put each colour under Taskbar, Taskbar Widgets, Flyouts or Flyout Widgets;
  `EveryMenuSheet` still looked for "Outline" among the Look's own rows. Its tile is "Look → Taskbar → Outline".
- **The weather's line has no styles** since §590 (its sizes are its forms); `MenuIconsTests.ThePickerAndTheMenusOnARealMenu`
  still asked for its Style row. The case is gone; the calendar's, the performance's and the clock's stay.
- **The icon picked is one not chosen.** `LevelAfterCommitTests` picked the first icon not named "Default (Folder)";
  the picker's default is named after what it stands for now, so the test picked the default again, which changes
  nothing. It picks the first icon that is not the chosen one.

Tests: the five themselves, 31 of their classes' 31 passing on the hidden desktop.
