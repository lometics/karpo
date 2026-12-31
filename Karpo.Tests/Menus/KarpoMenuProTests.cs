// edit: ⚙ Settings' Karpo Pro, Back up and reset and About Karpo (docs\widgets.md §339; Karpo.Core\
// KarpoMenu.Pro.cs, .Backup.cs, .About.cs). Held here, through the sections' services, never the Store or
// a dialog:
//
//  - **Karpo Pro** is the License page: what this copy is and why, each layout's widgets and the layouts
//    of the free version's where its limits apply, what counts, Get Karpo Pro (with the price, greyed with
//    why where it can't be bought, §806 which account can buy) and Restore a purchase, why either brought no Pro under it; a developer
//    build its state alone, Pro no Get Karpo Pro.
//  - **Back up and reset** is the About page's file and Reset: export, import, the file's place, the two
//    resets asked first with the page's words; how each ended under its row and at the level's end.
//  - **About Karpo** is the page's name card and credits: Karpo's logo, the version and the runtime, a
//    note; Lometics and the data's sources opening their sites.
//  - **In the dock**: notes are words, never greyed, nothing to pick; the logo a picture; an act that asks
//    closes the menu, the others leave it standing.

using Karpo.Dock;
using TheDock = Karpo.Dock.Dock;

namespace Karpo.Tests.Menus;

public sealed class KarpoMenuProTests
{
    private static readonly LicenseStatus Free = new(LicenseTier.Free, LicenseBasis.StoreFree);
    private static readonly LicenseStatus Pro = new(LicenseTier.Pro, LicenseBasis.StorePro);

    /// <summary>Two layouts, the first with two volume widgets (two that count) and a pin (one that doesn't).</summary>
    private static Config TwoLayouts() => new()
    {
        Layouts =
        [
            new TaskbarLayout { Id = "home", Name = "Home", Islands = [new BarItem { Id = "a", Kind = BarKind.Volume }, new BarItem { Id = "b", Kind = BarKind.Volume }, new BarItem { Id = "s", Kind = BarKind.Pin }] },
            new TaskbarLayout { Id = "work", Name = "Work", Islands = [] },
        ],
    };

    private static KarpoServices With(KarpoLicence? licence = null, KarpoBackup? backup = null, KarpoAbout? about = null, Action<string>? open = null) =>
        new(null, () => { }) { Licence = licence, Backup = backup, About = about, Open = open ?? (_ => { }) };

    private static bool Act(OptionRow row) => OptionMenu.ApplyRow(row, new OptionPick(OptionMenu.FirstId, OptionPickKind.Act, Key: row.Key));

    /// <summary>
    /// The free version: its state and why, each layout's widgets "n of 20" as the licence counts them, the
    /// layouts "2 of 2", what counts, Get Karpo Pro with the Store's price, Restore a purchase — one level
    /// under "Karpo Pro", which says "Free version" at its end. Get Karpo Pro buys and Restore asks the Store
    /// again through the licence given, and neither changes the config.
    /// </summary>
    [Fact]
    public void TheFreeVersionSaysWhatItIsWhatIsUsedAndSellsPro()
    {
        var (bought, asked) = (0, 0);
        var config = TwoLayouts();
        var licence = new KarpoLicence(Free, HasStore: true, CanPurchase: true, () => bought++, () => asked++) { Price = "CHF 9.00" };
        var rows = KarpoMenu.Pro(config, With(licence));

        Assert.Equal(
            [KarpoMenu.ProStatusRow, KarpoMenu.ProUsageRow, KarpoMenu.ProCountsRow, KarpoMenu.GetProRow, KarpoMenu.ProAccountRow, KarpoMenu.RestoreRow],
            rows.Select(row => row.Key));
        // §517 (R4): the licence at its row's end.
        Assert.All(rows, row => Assert.Equal((S.SettingsLicenseProTitle, (string?)S.SettingsLicenseFreeTitle), (row.Group, row.GroupSummary)));
        Assert.Equal((OptionRowKind.Note, S.SettingsLicenseFreeTitle), (rows[0].Kind, rows[0].Title));
        Assert.Equal(LicenseView.Detail(Free, _ => ""), rows[0].Why);
        // §804: the layouts, then each one's widgets; said in words too.
        Assert.Equal(LicenseView.Usage(config, Free), rows[1].Gauges);
        Assert.All(rows[1].Gauges, gauge => Assert.Contains(gauge.Text + " " + gauge.Value, rows[1].Title, StringComparison.Ordinal));
        Assert.Contains(S.SettingsLicenseCountsFree, rows[2].Why, StringComparison.Ordinal);
        Assert.All(rows.Take(3), row => Assert.Equal(OptionRowKind.Note, row.Kind));

        // §806: which account can buy stands at the purchase before anything went wrong.
        Assert.Equal((OptionRowKind.Note, S.SettingsLicenseAccountHeader, S.SettingsLicenseAccountDescription), (rows[4].Kind, rows[4].Title, rows[4].Why));

        var (getPro, restore) = (rows[3], rows[5]);
        Assert.Equal((S.SettingsLicenseBuyPrice("CHF 9.00"), true, S.SettingsLicensePitch), (getPro.Title, getPro.Enabled, getPro.Why));
        Assert.Equal((S.SettingsLicenseRestoreHeader, true, S.SettingsLicenseRestoreDescription), (restore.Title, restore.Enabled, restore.Why));
        Assert.Null(getPro.Ask);
        Assert.False(Act(getPro));
        Assert.False(Act(restore));
        Assert.Equal((1, 1), (bought, asked));
    }

    /// <summary>
    /// Where Pro can't be bought here Get Karpo Pro stands greyed with why (not on sale yet, no Store), and no
    /// account to buy with; Pro has no Get Karpo Pro, its gauges of no limit; a developer
    /// build its state alone; no licence given, no Karpo Pro at all.
    /// </summary>
    [Fact]
    public void ProTheStoreAndADeveloperBuildEachShowTheirOwn()
    {
        var config = TwoLayouts();
        KarpoLicence Licence(LicenseStatus status, bool store = true, bool sale = true) => new(status, store, sale, () => { }, () => { });

        var notOnSale = KarpoMenu.Pro(config, With(Licence(Free, sale: false))).Single(row => row.Key == KarpoMenu.GetProRow);
        Assert.Equal((S.CoreLicenseGetPro, false, S.SettingsLicenseNotOnSale), (notOnSale.Title, notOnSale.Enabled, notOnSale.Why));
        Assert.DoesNotContain(KarpoMenu.Pro(config, With(Licence(Free, sale: false))), row => row.Key == KarpoMenu.ProAccountRow);

        Assert.Equal([KarpoMenu.ProStatusRow, KarpoMenu.ProUsageRow, KarpoMenu.RestoreRow], KarpoMenu.Pro(config, With(Licence(Pro))).Select(row => row.Key));
        Assert.Equal(LicenseView.Title(Pro), KarpoMenu.Pro(config, With(Licence(Pro)))[0].GroupSummary);
        var developer = Assert.Single(KarpoMenu.Pro(config, With(Licence(LicenseStatus.Developer, store: false, sale: false))));
        Assert.Equal((S.SettingsLicenseDeveloperTitle, S.SettingsLicenseDeveloperDetail), (developer.Title, developer.Why));
        Assert.Empty(KarpoMenu.Pro(config, With()));
    }

    /// <summary>
    /// §806: a purchase that did not end in Pro is a note under Get Karpo Pro that says why, with what helps under it — the Store
    /// and the support, the support alone where there is no Store to open —, never "cancelled"; a restore's under its own row.
    /// Neither while it is under way (its row greyed), nor once Pro is there.
    /// </summary>
    [Fact]
    public void ATroubleWithProIsSaidUnderWhatWasClickedWithWhatHelps()
    {
        List<string> opened = [];
        var config = TwoLayouts();
        var licence = new KarpoLicence(Free, true, true, () => { }, () => { });
        List<OptionRow> After(KarpoLicence with, string row) => [.. KarpoMenu.Pro(config, With(with, open: opened.Add)).SkipWhile(each => each.Key != row).Skip(1)];

        var unfinished = After(licence with { Purchased = new PurchaseResult(PurchaseOutcome.NotFinished) }, KarpoMenu.GetProRow);
        Assert.Equal([KarpoMenu.ProTroubleRow, KarpoMenu.ProStoreRow, KarpoMenu.ProSupportRow, KarpoMenu.ProAccountRow, KarpoMenu.RestoreRow], unfinished.Select(row => row.Key));
        Assert.Equal((OptionRowKind.Note, S.SettingsLicenseNotCompleted, S.SettingsLicenseNotFinished), (unfinished[0].Kind, unfinished[0].Title, unfinished[0].Why));
        // A picture of its own each: an act without one is drawn as a removal.
        Assert.All(unfinished.Skip(1).Take(2), row => Assert.False(string.IsNullOrEmpty(row.Glyph)));
        Assert.False(Act(unfinished[1]));
        Assert.False(Act(unfinished[2]));
        Assert.Equal(["ms-windows-store://home", "mailto:support@lometics.com"], opened);

        var missing = After(licence with { Purchased = new PurchaseResult(PurchaseOutcome.StoreNotInstalled) }, KarpoMenu.GetProRow);
        Assert.Equal([KarpoMenu.ProTroubleRow, KarpoMenu.ProSupportRow, KarpoMenu.ProAccountRow, KarpoMenu.RestoreRow], missing.Select(row => row.Key));

        var none = licence with { Asked = LicenseView.Restored(new PurchaseResult(PurchaseOutcome.NotFinished)) };
        Assert.Equal([KarpoMenu.ProTroubleRow, KarpoMenu.ProStoreRow, KarpoMenu.ProSupportRow], After(none, KarpoMenu.RestoreRow).Select(row => row.Key));
        Assert.Equal(S.SettingsLicenseRestoreNone, After(none, KarpoMenu.RestoreRow)[0].Title);
        Assert.Empty(After(none with { Status = Pro }, KarpoMenu.RestoreRow));

        var asking = KarpoMenu.Pro(config, With(none with { Asking = true }));
        Assert.Equal((KarpoMenu.RestoreRow, false, S.SettingsLicenseCheckingTitle), (asking[^1].Key, asking[^1].Enabled, asking[^1].Why));
        var buying = KarpoMenu.Pro(config, With(licence with { Buying = true, Purchased = new PurchaseResult(PurchaseOutcome.NetworkError) }));
        Assert.False(buying.Single(row => row.Key == KarpoMenu.GetProRow).Enabled);
        Assert.DoesNotContain(buying, row => row.Key == KarpoMenu.ProTroubleRow);
    }

    /// <summary>§801: once Pro turned on its state's row says thank you and what was got, its end still "Karpo Pro"; a copy that is not Pro never does.</summary>
    [Fact]
    public void ProJustTurnedOnSaysThankYou()
    {
        var config = TwoLayouts();
        KarpoLicence Licence(LicenseStatus status) => new(status, true, true, () => { }, () => { }) { Thanked = true };

        var rows = KarpoMenu.Pro(config, With(Licence(Pro)));
        Assert.Equal([KarpoMenu.ProStatusRow, KarpoMenu.ProUsageRow, KarpoMenu.RestoreRow], rows.Select(row => row.Key));
        Assert.Equal((S.SettingsLicensePurchased, S.SettingsLicensePitch, S.SettingsLicenseProTitle), (rows[0].Title, rows[0].Why, rows[0].GroupSummary));
        Assert.Equal(S.SettingsLicenseFreeTitle, KarpoMenu.Pro(config, With(Licence(Free)))[0].Title);
        // §806: owned before, on another PC say: said so.
        Assert.Equal(S.SettingsLicenseAlreadyOwned, KarpoMenu.Pro(config, With(Licence(Pro) with { Purchased = new PurchaseResult(PurchaseOutcome.AlreadyOwned) }))[0].Title);
    }

    /// <summary>
    /// Back up and reset: export, import, the file's place in File Explorer (its path under it), the two resets — each asked
    /// first in Windows' dialog with the About page's title, what goes and what stays, and its button; the
    /// rest ask nothing. Each acts through the backup given, a reset with its scope, and changes no config;
    /// how each ended stands under it.
    /// </summary>
    [Fact]
    public void BackUpAndResetAreTheAboutPagesFileAndReset()
    {
        List<string> done = [];
        var backup = new KarpoBackup(() => done.Add("export"), () => done.Add("import"), () => done.Add("file"), scope => done.Add($"reset {scope}"))
        {
            FilePath = @"C:\Users\me\AppData\Roaming\Karpo\config.json",
            Said = new Dictionary<string, string> { [KarpoMenu.ExportRow] = S.SettingsAboutExportSavedAs(@"D:\karpo.json") },
        };
        var rows = KarpoMenu.Backup(new Config(), With(backup: backup));

        Assert.Equal([KarpoMenu.ExportRow, KarpoMenu.ImportRow, KarpoMenu.ConfigFileRow, KarpoMenu.ResetLayoutsRow, KarpoMenu.ResetAllRow], rows.Select(row => row.Key));
        Assert.All(rows, row => Assert.Equal((OptionRowKind.Action, S.DockSettingsBackup), (row.Kind, row.Group)));
        Assert.Equal(
            [S.SettingsAboutExportHeader, S.SettingsAboutImportHeader, S.DockWidgetMenuOpenFileLocation, S.SettingsAboutResetLayoutsHeader, S.SettingsAboutResetAllHeader],
            rows.Select(row => row.Title));
        Assert.Equal(
            [S.SettingsAboutExportSavedAs(@"D:\karpo.json"), S.SettingsAboutImportDescription, backup.FilePath, S.SettingsAboutResetLayoutsDescription, S.SettingsAboutResetAllDescription],
            rows.Select(row => row.Why));
        Assert.Equal([null, null, null], rows.Take(3).Select(row => row.Ask));
        Assert.Equal(
            new DeleteQuestion(S.SettingsAboutResetLayoutsTitle, S.SettingsAboutResetLayoutsMessage + "\n\n" + S.SettingsAboutResetKept, S.SettingsAboutResetLayoutsConfirm, S.SettingsCommonCancel, 0),
            rows[3].Ask);
        Assert.Equal((S.SettingsAboutResetAllTitle, S.SettingsAboutResetAllConfirm), (rows[4].Ask!.Title, rows[4].Ask!.Delete));
        Assert.Contains(S.SettingsAboutImportStartupStays(S.SettingsGeneralStartupHeader), rows[4].Ask!.Content, StringComparison.Ordinal);

        Assert.All(rows, row => Assert.False(Act(row)));
        Assert.Equal(["export", "import", "file", "reset Layouts", "reset All"], done);
        Assert.Empty(KarpoMenu.Backup(new Config(), With()));
    }

    /// <summary>
    /// About Karpo: Karpo, its logo and the version and runtime under it, a note; Lometics GmbH with its mark
    /// and its one line, opening its site; §630 nothing else — no data source (Open-Meteo's credit is under a weather
    /// widget's Place). Under "About Karpo".
    /// </summary>
    [Fact]
    public void AboutKarpoShowsTheVersionAndOpensTheCredits()
    {
        List<string> opened = [];
        var rows = KarpoMenu.About(new Config(), With(about: new KarpoAbout("1.4.2", ".NET 10.0.1"), open: opened.Add));

        Assert.Equal([KarpoMenu.AboutRow, KarpoMenu.MakerRow, KarpoMenu.MakerSiteRow, KarpoMenu.NewRow, KarpoMenu.NewSiteRow, KarpoMenu.RateRow, KarpoMenu.RateStoreRow], rows.Select(row => row.Key));
        // §579: a section's rows, no level.
        Assert.All(rows, row => Assert.Null(row.Group));
        var karpo = rows[0];
        Assert.Equal((OptionRowKind.Note, "Karpo 1", KarpoMenu.LogoPicture), (karpo.Kind, karpo.Title, karpo.Picture));
        // §579: one line under its name, as a card's second line is.
        Assert.Equal(S.SettingsAboutVersion("1.4.2") + " · .NET 10.0.1", karpo.Why);
        // §638: Lometics a note as Karpo is, its name over its line — no town ("based in Switzerland") —, its site a button
        // beside it.
        Assert.Equal((OptionRowKind.Note, "Lometics GmbH", KarpoMenu.PublisherPicture, S.SettingsAboutMakerDescription), (rows[1].Kind, rows[1].Title, rows[1].Picture, rows[1].Why));
        Assert.Equal("The company behind Karpo, based in Switzerland", Strings.EnglishOf(S.SettingsAboutMakerDescription) ?? S.SettingsAboutMakerDescription);
        Assert.Equal((OptionRowKind.Action, KarpoMenu.MakerSiteName, true), (rows[2].Kind, rows[2].Title, rows[2].Beside));

        // §805: What's new a note, the website its button.
        Assert.Equal((OptionRowKind.Note, S.SettingsAboutWhatsNew), (rows[3].Kind, rows[3].Title));
        Assert.Equal((OptionRowKind.Action, KarpoMenu.NewSiteName, true), (rows[4].Kind, rows[4].Title, rows[4].Beside));

        // §802: Rate Karpo a note, the Store its button.
        Assert.Equal((OptionRowKind.Note, S.SettingsAboutRate), (rows[5].Kind, rows[5].Title));
        Assert.Equal((OptionRowKind.Action, KarpoMenu.RateStoreName, true), (rows[6].Kind, rows[6].Title, rows[6].Beside));

        Assert.All([rows[2], rows[4], rows[6]], row => Assert.False(Act(row)));
        Assert.Equal([KarpoMenu.MakerSite, "https://karpo.app/changelog/", "ms-windows-store://review/?ProductId=9MXKV2VWR2CP"], opened);
        Assert.Empty(KarpoMenu.About(new Config(), With()));
    }

    /// <summary>
    /// §809: Uninstall Karpo the last of About Karpo, only where Karpo can take itself off: a note, its button beside it
    /// asking in Windows' dialog first, saying that the widgets, settings and accounts go too.
    /// </summary>
    [Fact]
    public void AStoreCopyHasItsUninstallLastAndAsksFirst()
    {
        var gone = 0;
        var services = With(about: new KarpoAbout("1.4.2", ".NET 10.0.1")) with { Uninstall = () => gone++ };
        var rows = KarpoMenu.About(new Config(), services);

        Assert.Equal([KarpoMenu.UninstallRow, KarpoMenu.UninstallActRow], rows.TakeLast(2).Select(row => row.Key));
        Assert.Equal((OptionRowKind.Note, S.SettingsAboutUninstallHeader), (rows[^2].Kind, rows[^2].Title));
        Assert.Equal((OptionRowKind.Action, S.SettingsAboutUninstallButton, true), (rows[^1].Kind, rows[^1].Title, rows[^1].Beside));
        Assert.Equal((S.SettingsAboutUninstallQuestion, S.SettingsAboutUninstallMessage), (rows[^1].Ask!.Title, rows[^1].Ask!.Content));
        var pick = new OptionPick(OptionMenu.FirstId, OptionPickKind.Act, Key: KarpoMenu.UninstallActRow);
        Assert.False(TheDock.GoesAhead(rows[^1], pick, _ => false));
        Assert.True(TheDock.GoesAhead(rows[^1], pick, _ => true));
        Assert.Equal(0, gone);
        Assert.False(Act(rows[^1]));
        Assert.Equal(1, gone);
    }

    /// <summary>
    /// The three in ⚙'s third band, in their order, each a level; in the dock their notes are words (never
    /// greyed, no command of their own to pick), Karpo's logo the dock's picture of it, an act that asks (a
    /// reset) closes the menu and the others leave it standing (Stays).
    /// </summary>
    [Fact]
    public void InTheDockTheyAreLevelsOfNotesPicturesAndActs()
    {
        var services = With(
            new KarpoLicence(Free, true, true, () => { }, () => { }),
            new KarpoBackup(() => { }, () => { }, () => { }, _ => { }),
            new KarpoAbout("1.4.2", ".NET 10.0.1"));
        Assert.Equal(
            [S.SettingsLicenseProTitle, S.DockSettingsBackup],
            KarpoMenu.Rows(TwoLayouts(), services).SkipWhile(row => row.Key != KarpoMenu.KarpoHeading).Skip(1).TakeWhile(row => row.Kind != OptionRowKind.Heading).Select(row => row.Group).Distinct());
        // §579: About Karpo a section of its own after it, its rows cards.
        Assert.Equal(
            [KarpoMenu.AboutRow, KarpoMenu.MakerRow, KarpoMenu.MakerSiteRow, KarpoMenu.NewRow, KarpoMenu.NewSiteRow, KarpoMenu.RateRow, KarpoMenu.RateStoreRow],
            KarpoMenu.Rows(TwoLayouts(), services).SkipWhile(row => row.Key != KarpoMenu.AboutHeading).Skip(1).Select(row => row.Key));

        List<OptionPick> picks = [];
        var items = TheDock.SettingsItems(TwoLayouts(), services, picks);
        FlyoutItem Level(string name) => items.Single(item => item.Text == name);
        var pro = Level(S.SettingsLicenseProTitle);
        Assert.Equal(S.SettingsLicenseFreeTitle, pro.Value?.Text);
        var status = pro.Children![0];
        Assert.True(status is { Note: true, Enabled: true });
        Assert.Equal(LicenseView.Detail(Free, _ => ""), status.Detail);
        Assert.Equal(LicenseView.Usage(TwoLayouts(), Free), pro.Children[1].Gauges);
        Assert.Equal(OptionPickKind.None, OptionMenu.PickOf(picks, status.Id)?.Kind);
        Assert.True(pro.Children.Single(item => item.Text == S.CoreLicenseGetPro).Stays);

        var backup = Level(S.DockSettingsBackup).Children!;
        Assert.Equal([true, true, true, false, false], backup.Select(item => item.Stays));
        Assert.All(backup, item => Assert.Equal(OptionPickKind.Act, OptionMenu.PickOf(picks, item.Id)?.Kind));

        var about = items.SkipWhile(item => !(item.Header && item.Text == S.DockSettingsAbout)).Skip(1).ToList();
        Assert.Equal(["Karpo 1", "Lometics GmbH", KarpoMenu.MakerSiteName, S.SettingsAboutWhatsNew, KarpoMenu.NewSiteName, S.SettingsAboutRate, KarpoMenu.RateStoreName], about.Select(item => item.Text));
        Assert.True(about[1].Note);
        Assert.True(about[2].Beside);
        Assert.IsType<FlyoutIcon.Picture>(about[0].Icon);
        Assert.IsType<FlyoutIcon.Picture>(about[1].Icon);
        Assert.True(about[0].Note);
        Assert.Contains("1.4.2", about[0].Detail, StringComparison.Ordinal);
    }

    /// <summary>
    /// The import's task dialog: what changes as its content, a line each, "and N more" past twelve; what
    /// this PC lacks, the displays not here and what is good to know behind "See details", each under its
    /// heading; that nothing changes where nothing does.
    /// </summary>
    [Fact]
    public void TheImportDialogSaysWhatChangesAndTheRestInItsDetails()
    {
        var changes = Enumerable.Range(1, 14).Select(at => $"Setting {at}").ToList();
        var (content, details) = TransferSummary.Describe(new ImportPreview(changes, [new MissingTarget(@"Q:\game.exe", "Home", "drive")], ["Office monitor"], ["Exported from DESKTOP-A."]));

        Assert.Equal([.. changes.Take(12).Select(change => "• " + change), S.SettingsAboutImportMore(2)], content.Split('\n'));
        var sections = details.Split("\n\n");
        Assert.Equal([S.SettingsAboutImportMissing, S.SettingsAboutImportAbsent, S.SettingsAboutImportNotes], sections.Select(section => section.Split('\n')[0]));
        Assert.Contains(S.SettingsAboutImportMissingKept, sections[0], StringComparison.Ordinal);
        Assert.Contains("• Office monitor", sections[1], StringComparison.Ordinal);
        Assert.EndsWith("• " + S.SettingsAboutImportBackup, sections[2], StringComparison.Ordinal);

        var (none, _) = TransferSummary.Describe(new ImportPreview([], [], [], []));
        Assert.Equal("• " + S.SettingsAboutImportNoChange, none);
    }
}
