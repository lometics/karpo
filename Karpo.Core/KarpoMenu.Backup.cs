// §815 (the person, 2027-01-01: "also add the data import and export and reset", "design the general settings page very similar
// to how it is in themia"): the General tab's Data: the settings a row with its buttons at its end, as Themia's ([S-3575]
// there); until then an expander of five rows, "Back up and reset" (§339). The same acts, the same ways (ConfigTransfer,
// TransferSummary, ConfigReset):
//
//  - **Settings**, what the file holds under it, and beside it: its file's place (an icon: File Explorer at config.json,
//    selected beside the copies an import and a reset keep); **Import** — Windows' Open dialog, then Windows' task dialog
//    saying what changes, what this PC lacks and which displays aren't here (TransferSummary.Describe); it replaces
//    config.json (ConfigTransfer.Import), the file there was kept beside it —; **Export** — Windows' Save dialog, then every
//    setting in one file (ConfigTransfer.ExportTo) —; **Reset**, all of it.
//  - **Layouts**: Reset, the bars, folders and widgets alone. Each reset asked first in Windows' dialog with its words (what
//    goes, what stays, where the file is kept), then ConfigReset.ResetFile.
//
// The dialogs are the dock's (KarpoBackup); afterwards the page stands open on the row again, how the act ended under it
// ("Saved as …").

namespace Karpo.Core;

/// <summary>
/// §339: what Back up and reset does, the dock's: <paramref name="Export"/> and <paramref name="Import"/>
/// through Windows' dialogs, <paramref name="OpenFile"/> config.json opened, <paramref name="Reset"/> a
/// scope reset (asked already).
/// </summary>
public sealed record KarpoBackup(Action Export, Action Import, Action OpenFile, Action<ResetScope> Reset)
{
    /// <summary>How each row's last act ended, by the row's key ("Saved as …"); a row with none says what it does.</summary>
    public IReadOnlyDictionary<string, string> Said { get; init; } = new Dictionary<string, string>();
}

/// <summary>§339: the backup's part of what ⚙ is given.</summary>
public sealed partial record KarpoServices
{
    /// <summary>What Back up and reset does (<see cref="KarpoBackup"/>); null for none, and then no such row.</summary>
    public KarpoBackup? Backup { get; init; }
}

public static partial class KarpoMenu
{
    /// <summary>§815: the settings' own row: what the file holds, its buttons beside it.</summary>
    public const string SettingsFileRow = "SettingsFile";

    /// <summary>§815: the layouts' row, Reset beside it.</summary>
    public const string LayoutsFileRow = "LayoutsFile";

    /// <summary>Export settings' row.</summary>
    public const string ExportRow = "Export";

    /// <summary>Import settings' row.</summary>
    public const string ImportRow = "Import";

    /// <summary>Open file location's row.</summary>
    public const string ConfigFileRow = "ConfigFile";

    /// <summary>Reset layouts' row.</summary>
    public const string ResetLayoutsRow = "ResetLayouts";

    /// <summary>Reset all settings' row.</summary>
    public const string ResetAllRow = "ResetAll";

    // Segoe Fluent Icons: Upload.
    private const string GlyphUpload = "\uE898";

    /// <summary>What Reset layouts asks first: the About page's title, what goes and what stays, and its button.</summary>
    public static DeleteQuestion ResetLayoutsQuestion => new(
        S.SettingsAboutResetLayoutsTitle,
        string.Join("\n\n", S.SettingsAboutResetLayoutsMessage, S.SettingsAboutResetKept),
        S.SettingsAboutResetLayoutsConfirm,
        S.SettingsCommonCancel,
        0);

    /// <summary>What Reset all settings asks first: the About page's title, what goes, that startup stays, where the file is kept.</summary>
    public static DeleteQuestion ResetAllQuestion => new(
        S.SettingsAboutResetAllTitle,
        string.Join("\n\n", S.SettingsAboutResetAllMessage, S.SettingsAboutImportStartupStays(S.SettingsGeneralStartupHeader), S.SettingsAboutResetKept),
        S.SettingsAboutResetAllConfirm,
        S.SettingsCommonCancel,
        0);

    /// <summary>§815 Data's rows: what <paramref name="services"/>' backup does (see the top of the file); none where it isn't given.</summary>
    public static IReadOnlyList<OptionRow> Backup(Config config, KarpoServices services)
    {
        if (services.Backup is not { } backup)
        {
            return [];
        }
        // How the last act on a row's things ended stands under it ("Saved as …"), else what the row holds.
        string Said(string otherwise, params ReadOnlySpan<string> keys)
        {
            foreach (var key in keys)
            {
                if (backup.Said.TryGetValue(key, out var said))
                {
                    return said;
                }
            }
            return otherwise;
        }
        OptionRow Act(string key, string title, string glyph, string whole, Action act) => new(key, OptionRowKind.Action, title)
        {
            Glyph = glyph,
            Detail = whole,
            Beside = true,
            Set = _ =>
            {
                act();
                return false;
            },
        };
        return
        [
            new OptionRow(SettingsFileRow, OptionRowKind.Note, S.DockEditSettings)
            {
                Glyph = OptionGlyphs.Settings,
                Why = Said(S.SettingsAboutDataHolds, ImportRow, ExportRow, ResetAllRow),
            },
            Act(ConfigFileRow, S.DockWidgetMenuOpenFileLocation, OptionGlyphs.Open, S.DockWidgetMenuOpenFileLocation, backup.OpenFile) with { Subtle = true },
            Act(ImportRow, S.SettingsAboutImportConfirm, OptionGlyphs.Download, S.SettingsAboutImportHeader, backup.Import),
            Act(ExportRow, S.SettingsAboutExportButton, GlyphUpload, S.SettingsAboutExportHeader, backup.Export),
            Act(ResetAllRow, S.SettingsAboutResetButton, OptionGlyphs.Reset, S.SettingsAboutResetAllHeader, () => backup.Reset(ResetScope.All)) with { Ask = ResetAllQuestion },
            new OptionRow(LayoutsFileRow, OptionRowKind.Note, S.SettingsLayoutsHeader)
            {
                Glyph = TaskbarLayouts.LayoutGlyph,
                Why = Said(S.SettingsAboutResetLayoutsDescription, ResetLayoutsRow),
            },
            Act(ResetLayoutsRow, S.SettingsAboutResetButton, OptionGlyphs.Reset, S.SettingsAboutResetLayoutsHeader, () => backup.Reset(ResetScope.Layouts)) with { Ask = ResetLayoutsQuestion },
        ];
    }
}
