# Performance: decisions pending their place in widgets.md

Entries of the performance pass of 2026-12-23, to be numbered and moved into `docs\widgets.md`. The code cites them as
`§NEW-P1` to `§NEW-P5`.

**How it was measured.** `Karpo.exe --smoke --rounds 400 --every 100 --only rebuild` (Release, not AOT), on a PC that
was building other things at the time, so every figure is the cycles of the dock's own thread (`QueryThreadCycleTime`)
and the bytes that thread made (`GC.GetAllocatedBytesForCurrentThread`), a round, over the last 360 rounds, never the
clock. The scopes that counted them, around the phases of a round and of `Scene.Update`, and a listener for the
runtime's allocation samples (`GCAllocationTick`: the type of about every hundredth kilobyte made), were put in for the
measuring and are not in the tree. The smoke's bar has a widget of every kind: 34 widgets, 21 of them with cells of
their own, and a round opens and closes four windows and changes the tray's pictures, so a round is one rebuild of the
bar, then a tick and a minute of every widget.

**Before any of it**, a round: the rebuild 17.5 to 19.4 Mcyc and 295 to 311 KB (the layout 2.3 to 2.4 Mcyc and 47 to
53 KB, `Scene.Update` 14 to 16 Mcyc and 188 to 196 KB, the widgets' `Rebuilt` 0.5 Mcyc and 53 to 55 KB); a tick of the
34 widgets 5.0 to 5.9 Mcyc and 65 to 68 KB; their minute 0.4 to 0.5 Mcyc and 16.5 to 17.4 KB. 0.37 to 0.41 MB made a
round, and `Collector.WhenDue` (a collection every 4 MB made) collected 40 to 43 times in the 400 rounds. Level at 61
to 62 MB private.

**After the five**: the rebuild 15.7 Mcyc and 133 to 137 KB (`Scene.Update` 12.6 Mcyc and 80 KB, `Rebuilt` 0.3 Mcyc
and 1 to 2 KB); a tick of the 34 widgets 5.1 Mcyc and 41.7 KB; their minute 0.4 Mcyc and 13.5 KB. 0.23 MB a round, 26
collections in the 400 rounds. Memory at rest is as it was (62 to 64 MB private; nothing here holds more than a table
of 43 entries). What is saved is mostly bytes not made, and so collections not run; the cycles are the smaller
part, and one figure of them is within the noise of another run where this says so.

**The two builds side by side**, without the scopes and the listener (which make bytes of their own), the same soak
turn about, five times the old and three the new: 0.37 MB made a round → 0.18; 39 to 40 collections in the 400 rounds → 21; 61.8 to 65.8 MB
private at the end → 61.4 to 63.7; the processor time of the whole run, start and all, 8.3 to 10.5 s → 7.9 to 9.4 s,
which is no more than one run differs from the next.

## §NEW-P1 A rebuild's end makes nothing where every style was asked for (2026-12-23)

`CellIsland.Rebuilt` ends a rebuild for a widget: the styles it keeps surfaces for and no bar asked for this time are
set aside (§359). It found them with `kept.Keys.Where(style => !asked.Contains(style)).ToList()`: a list, a closure,
an iterator and a boxed enumerator of `IslandStyle`, which is 880 bytes, for every widget at every rebuild, to find
none, which is what nearly every rebuild finds (a style goes when the look, the height or a display does).

It is now a plain walk of the keys, and the list is made when the first style gone is found.

`Rebuilt`, for the smoke's 34 widgets: 53 to 55 KB a rebuild → 0.8 to 2.3 KB; 0.50 to 0.52 Mcyc → 0.29 to 0.36 Mcyc.
The iterator, the boxed enumerator and the delegate over `IslandStyle` were 182 of the 1 294 allocation samples of a
soak before, the largest group after strings; there are none after.

Tests: `HotPathTests.ARebuildThatAskedForEveryStyleMakesNothingAsItEnds` (the bytes `Rebuilt` makes over 50 rebuilds,
less what its one look by style makes, for which see "`IslandStyle` as a key" below; and a style not asked for is
still set aside and taken back, the same surface, when the next rebuild asks for it).

## §NEW-P2 A package family's version is worked out once for each reading of the packages (2026-12-23)

A bar with the Snipping Tool's button asks at every drawing whether the app is installed
(`Scene.ComposeButtons` → `WindowsButtons.Missing`), which `WindowsButtons.Version(family)` answers from the full
names of the packages in the per-user repository. The names were already read at most every five seconds; but the
answer was worked out from them at every asking, and working it out cuts every full name into its parts: on this PC,
with 243 packages, 107 KB and 0.4 Mcyc at every drawing of the bar, more than a third of everything a rebuild made.

What the names last read say of a family is now kept beside them, and cleared when they are read again. Nothing else
changes: the same five seconds until an app installed meanwhile shows, the same answer, the tests' seam
(`WindowsButtons.VersionOf`) where it was.

`ComposeButtons`: 107.3 KB and 0.55 Mcyc a rebuild → 2.8 KB and 0.12 Mcyc.

Tests: `HotPathTests.AFamilysVersionIsWorkedOutOnceForEachReadingOfThePackages` (five hundred askings work it out at
most twice, a reading or two crossed; reads this person's package names, as the bar does). What the names say is
`ShortcutWidgetTests`', unchanged.

## §NEW-P3 A face is found by its id in a table (2026-12-23)

`FolderFace.Info` is `FolderFaces.Of(Kind)`, and nearly everything that reads or draws a folder asks it, several times
a face. `FolderFaces.Find` answered with `All.FirstOrDefault(face => …)`: a walk of the 43 faces with a closure, a
delegate and an enumerator made for each asking.

It is now one look in a table of the faces by id, made once from `All`, the first of an id as `All` lists them (the
ids are distinct, and a test holds that). An id is still its own spelling, null and an unknown id still find nothing.

The closure, the delegate and the enumerator were 46 to 56 of a soak's allocation samples (of 1 132 to 1 294), which
is 11 to 14 KB a round; there are none after. Seen in the phases with §NEW-P4, which landed with it: the widgets' minute 16.3 KB → 13.5 KB.

Tests: `HotPathTests.AFaceIsFoundByItsIdAndNothingIsMadeForIt` (every face found as itself, null, an unknown id and
another case found nothing, `Of` falls back to the icon, the ids distinct, and a hundred looks for every face make
under a kilobyte).

## §NEW-P4 A cell is measured once for each asking, and once for a tick (2026-12-23)

What a cell is long comes from `CellIsland.Allot`: the widget's shape measured for the style (27 000 cycles and 450
bytes on average in the smoke, and a `GetSystemPowerStatus` in it). A rebuild measured each cell three times: for the
layout (`Measure`), for the layer's size (`Layers` → `CellSize`) and once more inside `Surface`, for the same style
and so the same answer. A tick measured once to see whether a cell wants another length (`Moved`), found that none
did, and then measured again for every cell it painted.

- `Layers` gives `Surface` the size it has just worked out (a private overload; `Surface(index, style)` is as it was
  for everyone else).
- `Redraw` paints a cell at the length the dock was told, which `Moved` has just found to be the length it has now:
  the same number, not worked out again. A style the dock was told nothing of, or a cell past what it was told, is
  measured as before.

By count: a cell in a rebuild 3 → 2, a tick of a widget with n cells n + 1 → 1. The smoke's round measures 114 times
now; it was that and, by the same count, one more for each of the 21 cells in the layers and one more for each in the
ticks. In the phases: the cells' layers 1.34 Mcyc and 15.9 KB a rebuild → 1.21 Mcyc and 10.4 to 12.3 KB; a tick of
the 34 widgets 64.4 KB → 61.0 KB, its cycles within the noise (5.25 → 5.16 Mcyc).

Tests: `HotPathTests.ACellIsMeasuredOnceForEachAskingAndOnceForATick` (two measurings for a rebuild, one for a tick,
the cell painted again at the size it was laid out at, into the surface it had; and a length that changed is still
noticed by the one measuring).

## §NEW-P5 A cell drawn as itself makes no closure (2026-12-23)

`CellIsland` paints through one delegate kept for the purpose, "so a redraw allocates nothing". But `PaintBar` and
`PaintOn` held, in their branch for a widget that is not on this PC (§247, §327), a lambda that takes hold of the
style; and C# makes what a lambda takes hold of where the method begins, not where the lambda is. So every cell
painted, greyed or not, made an object with its whole style in it, 900 bytes, and threw it away. It was the largest
single type in the allocation samples once §NEW-P1 was in (65 to 74 a soak, of 1 132 to 1 294).

The greyed drawings are now methods of their own (`PaintCellGreyed`, `PaintDrawnGreyed`), so only a widget that is
greyed makes one. The drawing is the same in both cases.

A tick of the 34 widgets: 61.0 KB → 41.7 KB (a switch's tick 1.2 KB → 0.3 KB, the volume's 1.2 → 0.3, the
brightness's 1.4 → 0.5); the type is gone from the samples. Cycles unchanged.

Tests: `HotPathTests.ACellDrawnAsItselfMakesNothing` (200 drawings of a cell make nothing).

## Measured and left as it is

- **Idle** (`--smoke --idle 30`): 328 ms of processor time in the 30 s, 1.1 % of one core. The sources' timer thread
  took 346 Mcyc of it, 310 in the 28 sources: the graphics sampler 240 (`D3DKMTQueryStatistics` for every engine of
  every adapter, the idle ones every fourth second), the disk 28, the network 24, the processor 14, the memory 3.
  So the graphics sampler alone is 8 Mcyc a second, more than a tick of all 34 widgets (5). That the performance
  sources run whether or not a widget shows them is decided (2026-09-27, 2026-10-09), the every-fourth sweep is a
  trade the sampler's own header records, and `SharedSamplerTests` holds its budget. Reading only the adapters a
  widget follows would cut it further, at the price of a newly followed adapter saying nothing for its first second:
  the owner's to decide.
- **`IslandStyle` as a key.** It is 880 bytes, a hash of it 5 600 cycles and an equality 8 200, and a widget's
  surfaces, lengths and askings are all kept by it: some 2.7 Mcyc of a round's 25, a tenth. And an equality makes
  bytes: `Windows.UI.Color` is not `IEquatable<Color>`, so the record's equality compares each of a look's ten
  colours through `ObjectEqualityComparer`, which boxes: 240 bytes an equality before the runtime has optimized it,
  48 after (the 0.8 KB left in `Rebuilt` is its one look per widget). What the AOT build makes of it was not
  measured. Making it cheaper means keying by something smaller than the style (a number a rebuild gives each style
  it lays out), or the look holding its colours as `Argb`, or an equality written by hand that a field added later
  would silently not be in: each reshapes `Look` or how the bar and the widgets speak to each other. Not done here.
- **The machine read at every measuring** (`WidgetMachine.Read` → `GetSystemPowerStatus`): 1 200 cycles a time, 113
  times a round, half a percent. Left.
- **The disk sampler's handles**, opened and closed at every sample: decided (§557).
- **A tick paints every kept cell again whether or not anything changed**: how widgets with an interval are made;
  the heaviest in the smoke is a folder's face at 2.5 Mcyc a second.
- **The tiles' part of a rebuild** (8.5 Mcyc of `Scene.Update`'s 12.6) is the smoke's four new windows and their
  icons at every round: what a new window costs, not something done twice.
- **The flyouts** (`--only flyouts`): 86 Mcyc and 369 KB a round for all of them opened and closed, mostly WinRT's own
  objects. Nothing stood out.
