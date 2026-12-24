# Pending decisions: the panels' polish (lane E)

Entries for `docs/widgets.md`, in its order; cited in the code as `§NEW-E1` … `§NEW-E4` until they are numbered.

## §NEW-E1 The toggles row stays icons only; what tells on from off is held in every look (2026-12-23)

Asked: whether a toggle that is on can be told from one that is off, as Windows' quick settings tell them, and whether
each tile should have its name under it, as Windows' have.

**The names: left alone.** §68 decided the row ("Icon-only row … No details/arrow: pure on/off") and the folders' audit
kept it ("The toggles row stays icons only (§68, 'no details/arrow')"). So a tile's name is its tooltip, which says where
it stands too ("Wi-Fi: on", "Airplane mode: off", "Energy saver isn't available on this PC"), and that is what a screen
reader calls its button (§471: a stop is named by its tooltip).

**On and off: nothing changed.** `TogglesTile.PaintCard` already draws Windows' own tile: the accent behind the glyph
while a toggle is on (`QuickTheme.Accent`, the glyph in `TextOnAccent`), a control's fill and its hairline while it is off
(`ControlFill`, `ControlStroke`, the glyph in the text's colour), a disabled fill and ink for one this PC has not. Weighed
for every palette, dark and light, Windows' own look and high contrast, on what a folder's line stands on there: the two
fills are 4.9:1 apart at the least (Graphite, dark; 6.2:1 in Karpo's own look, light and dark), the glyph reads at
5.2:1 at the least on the accent (Moss, light) and 8.9:1 on a toggle that is off. WCAG 1.4.11 asks 3:1 of what is not
text. Looked at in every look at 100 and 150 %: the accent's tile is the one thing in the row that is filled.

Tests: `ToggleTilesTests.AToggleThatIsOnIsToldFromOneThatIsOffInEveryLook` (3:1 between the fills and for the glyph on
each, every look; the figures to `toggle-contrast.txt`), `EveryToggleSaysItsNameAndWhereItStands` (every toggle's tooltip
and its button's name to a screen reader, the same words), `TheTogglesInEveryLook` (the sheets
`toggle-looks-<dark|light>-<100|150>.png`).

## §NEW-E2 A graph gives way under its words, and a share's change reads on its own chart (2026-12-23)

A share on the bar writes "+0.36%" in green over its own green chart (§24: the chart is the widget's ground, at 0.28 of
its strength under the words). Green on Karpo's dark card reads at 4.95:1; over the chart's line there it read at
3.2:1, the red over its own at 2.7:1. On the light card the green read at 2.8:1 and the red at 3.7:1 before any chart
was under them.

The fade alone cannot give a colour 4.5:1 on a ground it does not read on bare, so there are two rules now
(`GraphBackdrop`, `MarketChart.Over`):

- **How much of a graph shows under words is computed** (`GraphBackdrop.Under`): 0.28 as before where every word still
  reads at 4.5:1 on the graph's strongest pixel under it; else less, by steps of 0.02, the most that leaves them that;
  none where no strength does. The words are the look's own text and quieter text; what they stand on is what the look
  makes its text readable on (`ToneRules.PlateSurfaces` on a bar: the card, the bar under a faint one, each with its
  pattern's ink; a folder's line's own background in a list, `GraphBackdrop.Grounds`). A word that reads under 4.5:1 on
  the ground bare is held to that instead: §462's rule for a pattern (never under what the text reads at on the same
  surface bare; it gives way, fainter, else none). A pixel of the graph is weighed at sixteen strengths between none and
  all of it, and against 4.55:1 for what rounding takes.
- **A share's change keeps its hue and is made to read** (`GraphBackdrop.Readable`): the green or the red as it is where
  it reads at 4.5:1 on the ground and on every shade of the chart under it, else mixed towards white on a dark ground
  and black on a light one, by twentieths, the least that does (`ToneRules.Readable`). On Karpo's dark card the green
  is #83CA93 and the red #F0948F; on its light card #266835 and #A13630. The chart itself keeps the full colours. Flat,
  stale and high contrast are written in the look's quiet ink as before.

The same holds for a share's line in a list (`MarketIsland.Ticker`) and for the performance graphs, which share the
fade (`PerformanceIsland`: the processor's, the memory's, the graphics', the disk's and the network's, on the bar and in
a list): their accent gives way under the look's text by the first rule.

What it comes to: in Windows' own look and in Karpo's, dark and light, every chart keeps 0.28 (held by the test) and
only the change's colour is different. In the palettes with a mid-tone card the chart is fainter under the words where
the quiet text has little to spare, 0.12 to 0.26: a flat or stale share's grey chart in the dark Daylight, Paper, Bloom,
Ember, Blueprint and Moss and the light Bloom and Moss, a red one and candles in the dark Ember and the light Moss too
(40 of the 248 cases the test weighs; `market-contrast.txt` lists them). In Ember's light mode the quiet text reads at 4.15:1 on its card bare (it is the text at 78 %), so
nothing lighter may run under it: the chart shows beside the words and not under them (0 to 0.02 there), and across a
horizontal bar, where the words are the whole button, not at all. The change there is its green or red mixed nearly to
white (#CFEBD6, #FBE4E3): no green and no red reads at 4.5:1 on that orange, and its sign says which way. Both are the
owner's to weigh: a quiet text that reads on Ember's light card would give the chart its room back.

Tests: `MarketContrastTests`: the rule (`AGraphGivesWayWhereItsWordsWouldNotRead`, `AColourOverItsOwnGraphIsMadeToRead`);
every look, a line and candles, up, down, flat and stale, each ink on every shade of the chart at the strength the
face draws it (`EveryWordOfAShareReadsOverItsChartInEveryLook`; the figures to `market-contrast.txt`); the performance
graphs on the bar and in a list (`AReadingsGraphLeavesItsWordsReadableInEveryLook`); and on the pixels the face draws
(`AShareOnTheBarReadsOnThePixelsOfItsChart`, KARPO_UI_TESTS: each word's ink against the brightest and the darkest
pixel of the chart under it, 100 and 150 %, every look; sheets `market-contrast-<dark|light>-<100|150>.png`). Run on
the drawing as it was, the pixel test names 253 words under 4.5:1 (the red over its own chart 2.75:1 on Karpo's dark
card, 2.33:1 on Daylight's); now none. The performance graphs' own picture (`GraphsBehindTheirWords`) is as it was but
for a share's change.

## §NEW-E3 Popular's rows of tiles are whole (2026-12-23)

The add page's Popular (§136: a fixed list; §578: tiles; §593: as many across as 200 DIP each fit in the edit bar's
width) showed nine tiles five to a row on the bar's page: four in the second row and a hole. The number across follows
the edit bar, which is as wide as its entries' words in the language and narrower on a small display, so no one count
fills every width: eleven on a folder's page, three to eight across.

Popular's fixed handful stands as it is. After it Popular has **spares** (`AddTree.Popular`, `AddLeaf.Spare`): what
people add next, in a fixed order, each again from its home as the handful is — Quick settings, Bluetooth,
Notifications, Timer, Processor, Mail, Stock, Brightness (on a folder's page the row of toggles, Bluetooth, the
notifications, the timer, the processor, the mail, the markets, the brightness). The page shows as many of them, from
the first, as fill the tiles' last row (`AddTree.Filling`, `PanelLayout.Filled`), none where the handful fills it, and
none where there are not enough of them to fill it (no width the page takes). What a bar or a folder is arranged with
(Folder; Heading, Separator) stays last. A spare that is not shown is no tile, no stop of the keys and no element of
the tree; the search lists each widget once as before (a row shown again has no words of its own).

On the bar's page, five across: Clock, Calendar, Weather, Sound, Wi-Fi / Battery, Media, Pin, Quick settings, Folder.

Tests: `AddTreeTests.PopularsSparesFillItsLastRow` (the spares a run of their own, again, none of the handful, enough
for eight across on both pages), `SparesFillTheLastRowOrStayAway` (the count), `SettingsPanelTests.PopularsTilesFillTheirRows`
(the page laid at 100 and 150 %, the bar at its own width and held to narrower displays, both pages: every row whole,
the handful in order, the first spares, the arranging rows last, no stop for a spare not shown), and
`SceneTreeTests.TheAddPagesPopularFillsItsRows` (KARPO_UI_TESTS: the page as drawn, `add-popular-<dark|light>-<100|150>.png`).

## §NEW-E4 The battery's icon and Quick settings' are told apart (2026-12-23)

On the add page the Battery tile and the Quick settings folder both showed a pill: the battery's was Battery10 (U+E83F),
which at 16 px is a filled slab whose cap is one pixel, and Quick settings' was ToggleFilled (U+EC11), the bare track
Windows layers its toggle switch from, a pill with nothing in it.

- Quick settings, the row of toggles and Windows' quick settings' button: ToggleRight (U+F19F), the switch with its
  thumb, the glyph Windows has for a toggle that is a picture of its own.
- The battery (the widget, its ready-made folder, a folder's battery face in the settings): Battery6 (U+E856), of the
  family Windows' own battery icon is, part full so its outline and its cap show at 16 px. The live glyph on the bar
  is the level's as before (`SystemStatus`); the icon picker's "battery" is the full one as before.

Both are in Segoe Fluent Icons and in Segoe MDL2 Assets.

Tests: `AddTreeTests.TheBatteryAndQuickSettingsAreToldApart` (the two glyphs; nothing the add list offers on either
page wears the bare track or the full battery); the pictures of §NEW-E3 show them.
