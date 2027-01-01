# Why Karpo asks for `unvirtualizedResources`, and for how little

Written for the Microsoft Store's certification team (policy 10.6.3), in answer to the review of 26 November 2026 of
Karpo 1.0.2 (Store ID 9MXKV2VWR2CP). It describes Karpo **1.0.3**, whose manifest asks for much less than 1.0.2's did.
The manifest is [`package/AppxManifest.xml`](../package/AppxManifest.xml); Karpo's source is this repository.

Karpo is a desktop taskbar: it stands where the Windows taskbar stands and shows the user's apps, notification-area
icons and quick settings. Two things it does cannot work from inside a package's private copies of the registry and of
`AppData`, and they are the whole of this request:

1. it switches a handful of **Windows settings**, which Windows reads from the user's real registry;
2. it keeps **its own settings** in two folders that other programs are handed paths into.

## 1. The exact registry keys and file system paths

Everything is under `HKEY_CURRENT_USER` or under the user's `AppData`. On Windows 11 the manifest lists exactly these
and nothing else.

| Key under `HKEY_CURRENT_USER` | Value(s) Karpo writes | What it is for | When it is written |
| --- | --- | --- | --- |
| `Control Panel\NotifyIconSettings\<icon>` | `IsPromoted` | Which notification-area icons are shown and which are in the overflow. The same value Settings › Personalization › Taskbar › "Other system tray icons" writes. | When the user drags an icon into or out of the overflow, or picks "Show" or "Hide" for it. |
| `Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced` | `TaskbarLocation` | The edge the Windows taskbar stands on (Windows 11 builds that offer "Taskbar position" in Settings). | When Karpo starts, only if the Windows taskbar is not at the bottom. See section 5. |
| `Software\Microsoft\Windows\CurrentVersion\Themes\Personalize` | `AppsUseLightTheme`, `SystemUsesLightTheme` | Dark mode, as Settings › Personalization › Colors writes it. | When the user clicks Karpo's "Dark mode" toggle. |
| `Software\Microsoft\Windows\CurrentVersion\CloudStore\Store\DefaultAccount\Current\default$windows.data.bluelightreduction.bluelightreductionstate\windows.data.bluelightreduction.bluelightreductionstate` | `Data` | Night light on or off. | When the user clicks Karpo's "Night light" toggle. |
| `Software\Microsoft\Windows\CurrentVersion\CDP` (and its `SettingsPage` subkey) | `NearShareChannelUserAuthzPolicy`, `NearShareFileSaveLocation` | Nearby sharing: off, my devices or everyone, and the folder received files go to. | When the user picks a mode or a folder in Karpo's "Nearby sharing" toggle. |
| `Software\Microsoft\ColorFiltering` | `Active`, `FilterType` | Colour filters (accessibility). | When the user clicks Karpo's "Color filters" toggle. |
| `Software\Microsoft\Multimedia\Audio` | `AccessibilityMonoMixState` | Mono audio (accessibility). | When the user clicks Karpo's "Mono audio" toggle. |
| `Software\Microsoft\GameBar` | `AutoGameModeEnabled` | Game mode. | When the user clicks Karpo's "Game mode" toggle. |

| Folder | What is in it |
| --- | --- |
| `%APPDATA%\Karpo` | The user's settings (`config.json`): their layouts, widgets and look. |
| `%LOCALAPPDATA%\Karpo` | Karpo's log, and its caches (what the widgets last showed, encrypted with the user's Windows account where it is mail, calendar or contact data). |

No other registry key and no other folder is excluded from virtualization.

## 2. What fails under standard MSIX virtualization

**The Windows settings.** Each key above is one that Windows itself reads: Explorer, the Settings app, the display and
audio services. With standard virtualization a packaged app's write to `HKEY_CURRENT_USER` goes to the package's
private hive, where none of them looks. The toggle in Karpo would flip and nothing would happen: the screen would not
go dark, night light would not come on, the icon would stay where it was, and Karpo would then disagree with Settings
about the state of the same switch. We measured this rather than assumed it: in a test package without the capability,
a value written by the packaged process was visible to the process itself and to nothing outside the package.

**Karpo's two folders.** Karpo hands paths into them to other programs: "Open file location" opens File Explorer at
the settings file, and the folder is what a user copies to back their taskbar up or to move it to another PC. With
standard virtualization those files exist only inside the package's private copy, and the path Karpo names leads
nowhere for any other program. They are also the user's work (a taskbar they arranged), which is meant to outlive a reinstall, as
any desktop app's settings do.

**App launching does not need this capability.** Our first justification said the apps Karpo starts would otherwise
see the package's private copies. That was wrong, and we withdraw it. We measured it on Windows 11 (build 26300) with
a packaged full-trust test process: the programs it started, with `ShellExecuteEx` and with `CreateProcess`, from
`System32` and from elsewhere, ran without the package's identity and wrote to the real registry and the real
`AppData`, with the capability and without it. Nothing in this request is there for the apps Karpo starts.

## 3. The manifest, Windows 11 Flexible Virtualization and Windows 10

Flexible Virtualization was evaluated and is what Karpo 1.0.3 uses. On Windows 11 the exclusions below take precedence,
and only the listed keys and folders are written outside the package; every other write to `HKEY_CURRENT_USER` and to
`AppData` stays virtualized.

```xml
<Properties>
  <!-- Windows 10 only (see below). -->
  <desktop6:FileSystemWriteVirtualization>disabled</desktop6:FileSystemWriteVirtualization>
  <desktop6:RegistryWriteVirtualization>disabled</desktop6:RegistryWriteVirtualization>

  <!-- Windows 11: these, and nothing else. -->
  <virtualization:FileSystemWriteVirtualization>
    <virtualization:ExcludedDirectories>
      <virtualization:ExcludedDirectory>$(KnownFolder:RoamingAppData)\Karpo</virtualization:ExcludedDirectory>
      <virtualization:ExcludedDirectory>$(KnownFolder:LocalAppData)\Karpo</virtualization:ExcludedDirectory>
    </virtualization:ExcludedDirectories>
  </virtualization:FileSystemWriteVirtualization>
  <virtualization:RegistryWriteVirtualization>
    <virtualization:ExcludedKeys>
      <virtualization:ExcludedKey>HKEY_CURRENT_USER\Control Panel\NotifyIconSettings</virtualization:ExcludedKey>
      <virtualization:ExcludedKey>HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced</virtualization:ExcludedKey>
      <virtualization:ExcludedKey>HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize</virtualization:ExcludedKey>
      <virtualization:ExcludedKey>HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\CloudStore\Store\DefaultAccount\Current\default$windows.data.bluelightreduction.bluelightreductionstate\windows.data.bluelightreduction.bluelightreductionstate</virtualization:ExcludedKey>
      <virtualization:ExcludedKey>HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\CDP</virtualization:ExcludedKey>
      <virtualization:ExcludedKey>HKEY_CURRENT_USER\Software\Microsoft\ColorFiltering</virtualization:ExcludedKey>
      <virtualization:ExcludedKey>HKEY_CURRENT_USER\Software\Microsoft\Multimedia\Audio</virtualization:ExcludedKey>
      <virtualization:ExcludedKey>HKEY_CURRENT_USER\Software\Microsoft\GameBar</virtualization:ExcludedKey>
    </virtualization:ExcludedKeys>
  </virtualization:RegistryWriteVirtualization>
</Properties>
<Capabilities>
  <rescap:Capability Name="runFullTrust" />
  <rescap:Capability Name="unvirtualizedResources" />
</Capabilities>
```

**Windows 10.** Karpo runs on Windows 10 from version 2004 (build 19041). Windows 10 has no per-location list, only
`desktop6:RegistryWriteVirtualization` and `desktop6:FileSystemWriteVirtualization` set to `disabled` for the whole of
`HKEY_CURRENT_USER` and `AppData`. They are in the manifest for Windows 10 alone, because without them none of the
settings above could be switched there. Karpo writes the same keys and folders on Windows 10 as on Windows 11; the
difference is only that Windows 10 cannot be told so. Microsoft's documentation says the Windows 11 declarations take
precedence where they are recognised, and we confirmed it on build 26300 with a test package holding both: a key that
was not in the list stayed in the package, a key in the list (and its subkeys) reached the real registry, and the same
for folders.

Karpo 1.0.2, the version reviewed, had only the two `desktop6` elements. 1.0.3 is the narrower request.

Each setting was then switched and switched back by Karpo's own code inside a test package registered with these manifest settings
(Windows 11, build 26300), while a process outside the package watched the real registry: dark mode, night light,
nearby sharing, color filters, mono audio and game mode each changed the real value and changed it back, all eight
listed keys took a real write, and nothing was left in the package's private hive. The list is sufficient, and
nothing in it is unused.

## 4. What Karpo does not write

- **No `HKEY_LOCAL_MACHINE` writes.** Karpo reads a few values there (whether Windows offers a setting, policies) and
  writes none. Every registry write in its source is through `HKEY_CURRENT_USER`; a test in the repository fails if a
  new one is added outside the files the list above was made from
  (`PackagedStartupTests.NothingElseWritesThePersonsRegistry`).
- **No system-directory modifications.** Nothing under `Windows`, `System32`, `Program Files` or `ProgramData` is
  written. Karpo runs unelevated, installs no service, no driver and no scheduled task.
- **No other application's data.** Karpo changes no third-party app's files or registry keys. `NotifyIconSettings` is
  Windows' own record of which notification-area icons the user wants shown; Karpo writes the one value Windows'
  Settings page writes, when the user asks for it.
- Karpo keeps its files in the two folders above. In a run of the packaged 1.0.3 on Windows 11 nothing of Karpo's
  was written anywhere else in `AppData`: the package's private copies held no file, and its private registry hive
  held only what Windows' own libraries keep for any process (Internet Settings, the text input framework, the MUI
  cache).

## 5. Consent, restoring Windows settings, and what stays after an uninstall

**Consent.** Each registry write but one happens only as the direct result of the user clicking the control that names
it: a toggle called "Dark mode", "Night light", "Nearby sharing", "Color filters", "Mono audio" or "Game mode", or
"Show"/"Hide" on a notification-area icon. They are the switches Windows' own quick settings and Settings app offer,
under the same names, and they change nothing else.

**The one automatic write, and restoring.** Karpo stands in the Windows taskbar's place, so while it runs it hides the
Windows taskbar through the documented auto-hide (`SHAppBarMessage`), and shows it again when Karpo quits or is
uninstalled: Windows ends Karpo first, and Karpo puts the taskbar back as it ends. On the Windows 11 builds that let
the taskbar stand on another edge, Windows can auto-hide it only at the bottom, so if the user had moved it elsewhere
Karpo sets `TaskbarLocation` to the bottom, the Windows default, when it starts. It does not move it back when it
quits: Windows has one edge for all displays, and moving the taskbar on every display as a side effect of quitting
proved worse than leaving it at the default. The user moves it back in Settings › Personalization › Taskbar. A user
whose taskbar is at the bottom, which is every user on Windows 10 and on Windows 11 before that feature, has nothing
changed. The Store listing tells the user that Karpo stands in the Windows taskbar's place and that the Windows
taskbar comes back when they quit Karpo.

The other settings are the user's own choices and are left as the user set them, exactly as if they had used
Settings.

**After an uninstall.** The Windows settings stay as the user last set them; they are Windows' settings, not Karpo's.
Karpo's own "Uninstall Karpo" (its settings, About Karpo) deletes its two folders after asking. Uninstalled from Windows,
the folders stay, as Microsoft documents for unvirtualized locations: they hold the user's layouts,
and a reinstall picks them up. They contain no executable code. The user can delete them at any time (`%APPDATA%\Karpo`
and `%LOCALAPPDATA%\Karpo`); Karpo's General page has Export, Import and Reset for the same purpose while it is installed.
Everything else Karpo writes is inside the package and is removed with it.
