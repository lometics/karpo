// §339: "About Karpo ›", a level: the settings app's About page's name card and its credits in the edit
// bar's ⚙ (the settings-in-the-dock plan's B1 to B3), in the page's order:
//
//  - **Karpo**, its logo (the dock's picture of assets\logo, LogoPicture), the version and the runtime
//    under it: a note.
//  - **Lometics GmbH**, its mark (PublisherPicture) and one line under it, where the company is; opens lometics.com.
//  - **Rate Karpo** (§802), a star; its button opens Karpo's rating in the Microsoft Store app.
//  - **Uninstall Karpo** (§809), in the Store's copy alone; its button asks in Windows' dialog, then takes Karpo off (UninstallPlan.cs).
//
// §630 (the person, 2026-11-09: "remove open meteo callout in the about section"): no data source here. Open-Meteo's
// CC BY 4.0 credit stands where its data is set, under a weather widget's Place (OptionFields.Place).
//
// §579 (the person, 2026-11-09: "about karpo should get logos and the layout should be fixed"): a section of the Karpo page
// under its own heading, About Karpo (KarpoMenu.Rows), its rows cards as every page's — no expander, whose rows wear no icon:
// Karpo's row its logo and its name over "Version 1.4.2 · .NET 10.0.1" (one line: a card's second line is one, the version
// and the runtime on two overran it); Lometics' its mark.
//
// §703 Quit Karpo is on no settings page (KarpoMenu.Quit.cs, the taskbar menu's); the settings file is Back up and reset's.

namespace Karpo.Core;

/// <summary>
/// §339: Karpo itself, as About Karpo says it: its <paramref name="Version"/> ("1.4.2") and the
/// <paramref name="Runtime"/> it runs on (".NET 10.0.0"). Its sites open by <see cref="KarpoServices.Open"/>.
/// </summary>
public sealed record KarpoAbout(string Version, string Runtime);

/// <summary>§339: Karpo's own part of what ⚙ is given.</summary>
public sealed partial record KarpoServices
{
    /// <summary>Karpo itself (<see cref="KarpoAbout"/>); null for none, and then no About Karpo row.</summary>
    public KarpoAbout? About { get; init; }

    /// <summary>§809: takes Karpo off this PC, asked already; null where it can't take itself off (no package), and then no row for it.</summary>
    public Action? Uninstall { get; init; }
}

public static partial class KarpoMenu
{
    /// <summary>Karpo's own row: its logo, its version.</summary>
    public const string AboutRow = "About";

    /// <summary>Lometics GmbH's row.</summary>
    public const string MakerRow = "AboutMaker";

    /// <summary>§638: Lometics' site's button, beside its row.</summary>
    public const string MakerSiteRow = "AboutMakerSite";

    /// <summary>§638: what Lometics' site's button says: where it leads, the same in every language.</summary>
    public const string MakerSiteName = "lometics.com"; // not-ui: an address

    /// <summary>§805: What's new's row.</summary>
    public const string NewRow = "AboutNew";

    /// <summary>§805: the website's button, beside its row.</summary>
    public const string NewSiteRow = "AboutNewSite";

    /// <summary>§805: what the website's button says: where it leads, the same in every language.</summary>
    public const string NewSiteName = "karpo.app"; // not-ui: an address

    /// <summary>§805: the notes of every version, on Karpo's website alone.</summary>
    public const string ChangelogSite = "https://karpo.app/changelog/";

    /// <summary>§802: Rate Karpo's row.</summary>
    public const string RateRow = "AboutRate";

    /// <summary>§802: the Store's button, beside its row.</summary>
    public const string RateStoreRow = "AboutRateStore";

    /// <summary>§802: what the Store's button says: its name, the same in every language.</summary>
    public const string RateStoreName = "Microsoft Store"; // not-ui: the name

    /// <summary>§802: Karpo's rating dialog in the Microsoft Store app.</summary>
    public const string RateAddress = "ms-windows-store://review/?ProductId=9MXKV2VWR2CP";

    /// <summary>§815: Support's row.</summary>
    public const string SupportRow = "AboutSupport";

    /// <summary>§815: the support mail's button, beside its row.</summary>
    public const string SupportMailRow = "AboutSupportMail";

    /// <summary>§815: the issues' button, beside its row.</summary>
    public const string SupportIssuesRow = "AboutSupportIssues";

    /// <summary>§815: what the issues' button says: the name, the same in every language.</summary>
    public const string SupportIssuesName = "GitHub"; // not-ui: the name

    /// <summary>§815: Karpo's issues, reported and asked for in the open.</summary>
    public const string IssuesSite = "https://github.com/lometics/karpo/issues"; // not-ui

    /// <summary>§809: Uninstall Karpo's row.</summary>
    public const string UninstallRow = "AboutUninstall";

    /// <summary>§809: its button, beside its row.</summary>
    public const string UninstallActRow = "AboutUninstallAct";

    /// <summary>§809: what it asks first: what goes, all of it.</summary>
    public static DeleteQuestion UninstallQuestion => new(
        S.SettingsAboutUninstallQuestion,
        S.SettingsAboutUninstallMessage,
        S.SettingsAboutUninstallButton,
        S.SettingsCommonCancel,
        0);

    /// <summary>What a menu draws Karpo's logo by (<see cref="OptionRow.Picture"/>): the dock's picture of assets\logo.</summary>
    public const string LogoPicture = "karpo:logo";

    /// <summary>What a menu draws Lometics' mark by: the dock's picture of assets\branding.</summary>
    public const string PublisherPicture = "karpo:publisher";

    /// <summary>Lometics' site, as the About page links it.</summary>
    public const string MakerSite = "https://lometics.com/en/";


    // Segoe Fluent Icons: InfoSolid (Info, E946, is drawn as Explorer's Properties in a menu, ExplorerIcons).
    private const string GlyphAbout = "\uF167";

    // ReadingList: a page of notes.
    private const string GlyphReading = "\uE7BC";

    // History: the versions.
    private const string GlyphHistory = "\uE81C";

    // FavoriteStar: a rating.
    private const string GlyphStar = "\uE734";

    // AppIconDefault: an app of Windows'.
    private const string GlyphApp = "\uECAA";
    private const string GlyphOpen = "\uE8A7";

    /// <summary>
    /// §800: the product's name as the Store, Windows' own lists and About say it: "Karpo" and the major version it is sold
    /// as. The package's DisplayName and the listings' titles are the same (ProductNameTests); a sentence says "Karpo".
    /// </summary>
    public const string ProductName = "Karpo 1"; // not-ui: the name

    /// <summary>§579: About Karpo's section: Karpo and its maker (see the top of the file); none where Karpo's own isn't given.</summary>
    public static IReadOnlyList<OptionRow> About(Config config, KarpoServices services)
    {
        if (services.About is not { } about)
        {
            return [];
        }
        return
        [
            new OptionRow(AboutRow, OptionRowKind.Note, ProductName) // not-ui: the name
            {
                Glyph = GlyphAbout,
                Picture = LogoPicture,
                Why = S.SettingsAboutVersion(about.Version) + " · " + about.Runtime, // not-ui: between the two
            },
            // §638 (the person, 2026-11-09: "the about should show the name Lometics GmbH as title over the description"): a note
            // as Karpo's is, its name over its line, its site a button beside it (Beside, in its line); §579 to §637 a row that
            // acted, its line before a button of its name.
            new OptionRow(MakerRow, OptionRowKind.Note, "Lometics GmbH") // not-ui: the name
            {
                Glyph = OptionGlyphs.Globe,
                Picture = PublisherPicture,
                Why = S.SettingsAboutMakerDescription,
            },
            new OptionRow(MakerSiteRow, OptionRowKind.Action, MakerSiteName)
            {
                Glyph = OptionGlyphs.Link,
                Beside = true,
                Set = _ =>
                {
                    services.Open(MakerSite);
                    return false;
                },
            },
            new OptionRow(NewRow, OptionRowKind.Note, S.SettingsAboutWhatsNew) { Glyph = GlyphHistory },
            new OptionRow(NewSiteRow, OptionRowKind.Action, NewSiteName)
            {
                Glyph = GlyphReading,
                Beside = true,
                Set = _ =>
                {
                    services.Open(ChangelogSite);
                    return false;
                },
            },
            new OptionRow(RateRow, OptionRowKind.Note, S.SettingsAboutRate) { Glyph = GlyphStar },
            new OptionRow(RateStoreRow, OptionRowKind.Action, RateStoreName)
            {
                Glyph = GlyphOpen,
                Beside = true,
                Set = _ =>
                {
                    services.Open(RateAddress);
                    return false;
                },
            },
            // §815 (the person, 2027-01-01: "karpo should also get the same github setup with the issues and also the support
            // email in the application itself"): where to ask and where to report, a button each.
            new OptionRow(SupportRow, OptionRowKind.Note, S.SettingsAboutSupport) { Glyph = OptionGlyphs.Mail },
            new OptionRow(SupportIssuesRow, OptionRowKind.Action, SupportIssuesName)
            {
                Glyph = OptionGlyphs.Link,
                Beside = true,
                Set = _ =>
                {
                    services.Open(IssuesSite);
                    return false;
                },
            },
            new OptionRow(SupportMailRow, OptionRowKind.Action, SupportMail)
            {
                Glyph = OptionGlyphs.Mail,
                Beside = true,
                Set = _ =>
                {
                    services.Open(SupportAddress);
                    return false;
                },
            },
        ];
    }

    /// <summary>§809: Uninstall Karpo, General's Data's last (§815), a note, and the button that asks and does it; nothing where Karpo can't take itself off.</summary>
    private static IReadOnlyList<OptionRow> Uninstall(KarpoServices services) => services.Uninstall is not { } uninstall
        ? []
        :
        [
            new OptionRow(UninstallRow, OptionRowKind.Note, S.SettingsAboutUninstallHeader) { Glyph = GlyphApp },
            new OptionRow(UninstallActRow, OptionRowKind.Action, S.SettingsAboutUninstallButton)
            {
                Glyph = OptionGlyphs.Delete,
                Beside = true,
                Ask = UninstallQuestion,
                Set = _ =>
                {
                    uninstall();
                    return false;
                },
            },
        ];
}
