# Building and running Karpo from source

For what Karpo is, see the [README](../README.md); for how a change gets in,
[CONTRIBUTING.md](../CONTRIBUTING.md); for releases, [releasing.md](releasing.md). This page is for building Karpo, running it from a checkout, and
finding your way around the repository.

Karpo is written in C# and costs next to nothing while you aren't looking at it.
The bar is plain Win32 on the system compositor (Windows.UI.Composition), so
animations run in DWM rather than in this process, and it draws with Direct2D
on the CPU. Its settings are the edit bar's menus, in the bar itself.

## Build and run

Requirements: Windows 10 2004 or later (Windows 11 recommended) and the
.NET 10 SDK; for a published build also Visual Studio's C++ build tools
("Desktop development with C++", or the Build Tools with the C++ tools),
which native AOT links with.

### Publish (to use it)

```powershell
./scripts/publish.ps1
```

This makes `artifacts\publish\Karpo`, a folder that runs on any x64 PC without
.NET installed:

- `Karpo.exe`, the bar, compiled ahead of time to one native executable
  (about 15 MB). It shows its bar about 0.2 s after starting, where a JIT
  build takes 0.4 s and over a second on its first start, and needs less
  memory (about 19 MB private and 53 MB working set at start, against 26 and
  95 MB).

Start `Karpo.exe`. Right-click the bar and choose **Taskbar settings**: the edit
bar, across from the bar, holds every setting — **General** (start with Windows,
language, formats, public holidays, online, its data, and the tabs Karpo Pro and About),
**Accounts**, **Display**, **Layouts**, **Taskbar** and **Appearance** — and **Add** for the
widgets. Starting `Karpo.exe` again while it runs opens the edit bar's General.

### Build (to work on it)

```powershell
dotnet build Karpo.slnx -c Release
dotnet test Karpo.Tests
```

- The bar: `Karpo.Dock\bin\Release\...\Karpo.exe`
- `KARPO_UI_TESTS=1` adds the tests that draw real windows (on hidden desktops).
  Your own `dwm.exe` serves them, the one that draws your screen, so they make it
  stutter. One such run goes at a time on the PC, whatever the checkout or
  worktree, on four threads (`Karpo.Tests\UiTurn.cs`, `ui.runsettings`). A run
  that waits for its turn says so only at `--logger "console;verbosity=detailed"`;
  `%TEMP%\karpo-tests-ui-run.lock` names the run that has it.

### A change's words

- Every text a person reads is a key in `Karpo.Core\Strings\en.json` **and in every other language file**: the build
  refuses a language that lacks one (`docs\widgets.md`, "Adding a string").
- A change in what Karpo does gets its entry at the end of `docs\widgets.md`: the next number, `## §NNN Title (date)`,
  saying what was asked, what changed and how it is tested. The commit's subject ends with that number.

### Checks

- `Karpo.exe --smoke` draws a bar with every kind of island and opens every
  flyout on a desktop of its own, where nobody sees it, then prints how long
  that took and the memory it holds. It doesn't touch a running Karpo, the
  taskbar or your settings (it works in a temporary folder). Add
  `--rounds 1000` to repeat what the bar does all day (rebuilding, flyouts,
  reading notifications) and watch the memory stay level.
- `./scripts/measure.ps1 -Name Karpo -Seconds 60` shows what a running Karpo
  costs: memory, CPU time and how often it wakes up. An idle bar should hardly
  wake at all.

## Where things live

| What | Where |
| --- | --- |
| Settings (readable JSON; edits apply as soon as the file is saved) | `%APPDATA%\Karpo\config.json` |
| Caches, the log, the accounts and their sign-ins, the licence | `%LOCALAPPDATA%\Karpo\` |

A `config.json` that doesn't read (a typo in a hand edit) is kept aside as
`config.json.broken-<time>` and the last good one, `config.json.bak`, takes its
place. One a newer Karpo wrote is read and never written.

To start over, the edit bar's General has **Data**: *Reset* beside
*Layouts* makes the bars, folders and widgets (and which layout each display
shows) what a new install has and keeps every other setting; *Reset* beside
*Settings* makes all of `config.json` a new install's, but for "Start with
Windows". Either keeps the file it replaces as
`config.json.before-reset-<date>` next to it, and leaves the accounts, their
sign-ins and the licence in `%LOCALAPPDATA%\Karpo` alone. From a script, the
bar's `Karpo.exe --reset-settings layouts` or `--reset-settings all` does the
same; a running bar takes the new file as it takes any saved edit.

## Layout of the repository

| Folder | Contents |
| --- | --- |
| `Karpo.Core` | The settings model, the menus' rows, the words, and display enumeration. |
| `Karpo.Dock` | The bar: windows, layout and scene, apps, tray, islands, flyouts, the edit bar and its menus. |
| `Karpo.Accounts` | The accounts: Microsoft, Google, IMAP and CalDAV/CardDAV sign-ins and sync. |
| `Karpo.Strings.Generator` | The source generator that turns `Karpo.Core\Strings\*.json` into the class `S`; nothing of it ships. |
| `Karpo.Tests` | Tests of the settings model, the accounts and the dock's logic, and the tests that draw real windows. |
| `Karpo.Resilience` | A harness that does to the real desktop what Windows and a person do to Karpo ([resilience.md](resilience.md)); never shipped. |
| `assets` | The logo in SVG, PNG and ICO (`logo`), Lometics' mark (`branding`), the sites' logos (`site-logos`). |
| `scripts` | `publish.ps1` for a build to use, `package.ps1` for the Store's package, `measure.ps1` for CPU and memory use, `stage` for the website's and the Store's pictures. |
| `package` | The Store package's manifest and logos. |
| `store` | The Microsoft Store listing: its words, its pictures and how they are made ([store/README.md](../store/README.md)). |
| `docs` | This page, and every decision, numbered ([widgets.md](widgets.md)). |

## Things worth knowing

Karpo leans on a few undocumented Windows interfaces, as other taskbar
replacements do (RetroBar's ManagedShell among them): it receives tray icons
through a hidden `Shell_TrayWnd`, resolves app identities with
`IApplicationResolver`, reads jump lists from their files, and reads the
virtual desktop list from the registry. A Windows update can change any of
these.

Notifications are read from Windows' own notification store, which Karpo never
writes. Dismissing one in Karpo clears it from Windows' list too, through the
documented listener, where Windows allows that; elsewhere it is hidden only in
Karpo.
