## §NEW-H1 Housekeeping: what nothing reached is gone (2026-12-23)

Asked: do housekeeping on the code, and make it simpler where that changes nothing Karpo does,
shows, stores or says.

**Words.** Thirty keys no code reads are gone from `en.json` and the 39 other language files, a
line each (1,200 lines): the quick settings' sound, Bluetooth and VPN rows of an earlier panel
(`dock.quick.sound.volume`, `.outputDevice`, `.inputDevice`, `.mixer`, `.noApps`, `.noOutput`,
`.noOutputDetail`, `.moreVolume`, `.noMicrophone`, `dock.quick.bluetooth.addDevice`, `.settings`,
`dock.quick.vpn.settings`), and `dock.edit.moreIcons`, `dock.meeting.noCalendar`,
`dock.air.pollenNone`, `dock.tides.now`, `dock.sun.civil`, `dock.clock.focusing`,
`dock.clock.endSession`, `dock.drives.empty`, `.denied`, `.unreadable`, `widget.brightness.none`,
`widget.drive.freeOf`, `.free`, `.percentUsed`, `widget.performance.notAvailable`,
`widget.security.noAntivirus`, `.protections`, and `core.folder.notInView.list`, whose one reader
(`Folders.WhyNotAdded`) nothing called. A key counts as read when `S.<Member>` names it, a pair's
stem is called with a count, or a composed key (`Strings.Text`, `English`, `List`, `Lookup` with a
prefix) can reach it. `Strings.EnglishOf` finds a text's English through the first key with that
text, so each removal was checked in every language to change no answer it gives; four unread keys
that would have changed one stay (`dock.quick.on`, `dock.clipboard.picture`,
`dock.stopwatch.total`, `dock.stopwatch.lapTime`). Seven more stay on purpose:
`dock.edit.moreSettings` (the tests hold that no row says it), and six that read as names a screen
reader would say (`dock.edit.fieldClear`, `widget.screenTime.previousDay`, `.nextDay`,
`dock.quick.sound.mute`, `.muteMicrophone`, `.muteApp`).

**Code nothing calls.** Left from the settings app (§341), in `Karpo.Core`: `BarLooks.SizesWith`,
`FeedCheck.Unreachable`, `Folders.WhyNotAdded`, `Languages.ChosenAt`, `Languages.SetPreferred`
with its import of `SetProcessPreferredUILanguages`, `LicenseView.WentWell`, the drive's
`SpaceKnown`, and the converter `ColorTextConverter`. In `Karpo.Dock`: `Layout.WellDips` and
`Layout.Aspect`, `RssIsland.Unbroken`, the classes `CellRoom` and `ArtBox`, the constants
`Scene.CardInsetDip`, `Dock.CMD_MEMBER`, `Dock.GlyphUp` and `Dock.GlyphDown`, and the field
`Flyout.Element.Surface`, which was read nowhere and never set. In the tests, seven helpers no test
called. Each was unnamed anywhere in the solution, the tests and the scripts included, and the
whole solution builds without it.

**Warnings.** The Release build's warnings in the tests (a possible null, an assertion xUnit has a
better form of, a test that blocked on a task where it could await it) and the dock's two are
answered where they stand. What is left, and why, is in the build's own output: the tests of an
`unsafe` class cannot await (C# does not allow it there), so they still block on their task with a
time limit.

**Comments and pages.** Comments that still spoke of the settings app, "both apps", WinUI or XAML
as if they were there say what is there now; the build, store, accounts and resilience pages and
the project files' headers do too. `docs\backlog.md` gives each item its state.

Nothing here is seen, stored or said differently, so there is no test of its own: the suite passes
as before, and `Localization\SettingsWordsUsedTests` and `UntranslatedTests` hold the words.
