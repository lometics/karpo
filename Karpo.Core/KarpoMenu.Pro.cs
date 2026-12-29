// §339: "Karpo Pro ›", a level: the settings app's License page in the edit bar's ⚙ (the settings-in-the-dock
// plan's K1 to K5). The licence is the one the dock asks the Store for (StoreLicense) and LicenseGate
// refuses adds by; its words are LicenseView's, the page's own:
//
//  - **What this copy is** — Free, Pro, Developer, checking, the offline grace — and why, a note.
//  - **What is in use**, as gauges (§804): the layouts ("1 of 2") and each layout's widgets ("12 of 20"), and what
//    counts as a widget, a note; with Pro two full ones of no limit ("12 · Unlimited").
//  - **Get Karpo Pro**, with the Store's price once it is known: the Store's own dialog over the bar; greyed
//    with why where Pro can't be bought here. §806: a purchase that did not end in Pro is a note under it, why in
//    whole and what helps as buttons (LicenseView.Purchase); then which account can buy, a note that always stands.
//  - **A thank-you** in the state's place once Pro turned on (§801), until the dock starts again.
//  - **Restore a purchase**: the Store asked again; §806: no Pro found, or the Store not asked, a note under it too.
//
// The Store's rows are where the page had its Microsoft Store section: not for a developer build, and
// Get Karpo Pro not where Pro is had. Its row on ⚙ says what this copy is at its end.

namespace Karpo.Core;

/// <summary>
/// §339: the licence as the dock has it now, and what asks the Store: <paramref name="Status"/> (StoreLicense.Status),
/// whether there is a Store to ask (<paramref name="HasStore"/>) and Pro to buy there (<paramref name="CanPurchase"/>);
/// <paramref name="Purchase"/> shows the Store's purchase dialog, <paramref name="Refresh"/> asks it again.
/// </summary>
public sealed record KarpoLicence(LicenseStatus Status, bool HasStore, bool CanPurchase, Action Purchase, Action Refresh)
{
    /// <summary>Pro's price as the Store shows it to this person ("CHF 10.00"), once known; null for none yet.</summary>
    public string? Price { get; init; }

    /// <summary>§806: the Store's purchase window stands, or the Store is asked what came of it: not bought twice.</summary>
    public bool Buying { get; init; }

    /// <summary>How the last purchase ended; null for none since the dock started, or a restore asked for after it.</summary>
    public PurchaseResult? Purchased { get; init; }

    /// <summary>§801: Pro turned on since the dock started: its state's row says thank you.</summary>
    public bool Thanked { get; init; }

    /// <summary>§806: the Store is being asked again.</summary>
    public bool Asking { get; init; }

    /// <summary>§806: why asking the Store again brought no Pro (LicenseView.Restored); null for not asked, or Pro.</summary>
    public ProTrouble? Asked { get; init; }
}

/// <summary>§339: the licence's part of what ⚙ is given.</summary>
public sealed partial record KarpoServices
{
    /// <summary>The licence and the Store (<see cref="KarpoLicence"/>); null where there is none to show, and then no Karpo Pro row.</summary>
    public KarpoLicence? Licence { get; init; }
}

public static partial class KarpoMenu
{
    /// <summary>The licence's state's row.</summary>
    public const string ProStatusRow = "ProStatus";

    /// <summary>§804: the gauges' row.</summary>
    public const string ProUsageRow = "ProUsage";

    /// <summary>What counts as a widget's row.</summary>
    public const string ProCountsRow = "ProCounts";

    /// <summary>Get Karpo Pro's row.</summary>
    public const string GetProRow = "GetPro";

    /// <summary>Restore a purchase's row.</summary>
    public const string RestoreRow = "ProRestore";

    /// <summary>§806: which account can buy: its row.</summary>
    public const string ProAccountRow = "ProAccount";

    /// <summary>§806: why a purchase or a restore did not end in Pro: its row, and what helps.</summary>
    public const string ProTroubleRow = "ProTrouble";

    /// <summary>§806: Open Microsoft Store's row, under <see cref="ProTroubleRow"/>.</summary>
    public const string ProStoreRow = "ProStore";

    /// <summary>§806: Contact support's row, under <see cref="ProTroubleRow"/>.</summary>
    public const string ProSupportRow = "ProSupport";

    /// <summary>§806: the Microsoft Store, opened.</summary>
    public const string StoreAddress = "ms-windows-store://home"; // not-ui

    /// <summary>§806: a mail to the support (CONTRIBUTING.md's address).</summary>
    public const string SupportAddress = "mailto:support@lometics.com"; // not-ui

    // Segoe Fluent Icons: the shop bag (the License page's and the add list's "Get Karpo Pro"), InfoSolid (Info, E946,
    // is drawn as Explorer's Properties in a menu, ExplorerIcons), Completed, Refresh.
    private const string GlyphShop = "\uE719";
    private const string GlyphInfo = "\uF167";
    private const string GlyphPro = "\uE930";
    private const string GlyphRefresh = "\uE72C";

    /// <summary>
    /// "Karpo Pro ›": the licence of <paramref name="services"/> as the License page shows it (see the top of
    /// the file), <paramref name="config"/>'s layouts counted; none where the licence isn't given.
    /// </summary>
    public static IReadOnlyList<OptionRow> Pro(Config config, KarpoServices services)
    {
        if (services.Licence is not { } licence)
        {
            return [];
        }
        var status = licence.Status;
        var thanks = licence.Thanked && status.Tier == LicenseTier.Pro;
        // §517: the licence at its row's end ("Free version").
        OptionRow In(OptionRow row) => row with { Group = S.SettingsLicenseProTitle, GroupGlyph = GlyphShop, GroupSummary = LicenseView.Title(status) };
        List<OptionRow> rows =
        [
            // §801: as Pro turns on, the thank-you in its place, and what was got with it.
            new OptionRow(ProStatusRow, OptionRowKind.Note, thanks ? (licence.Purchased is { Outcome: PurchaseOutcome.AlreadyOwned } ? S.SettingsLicenseAlreadyOwned : S.SettingsLicensePurchased) : LicenseView.Title(status))
            {
                Glyph = status.IsLimited ? GlyphInfo : GlyphPro,
                Why = thanks ? S.SettingsLicensePitch : LicenseView.Detail(status, until => RegionFormats.FollowedDate(until.LocalDateTime, @long: false) ?? until.LocalDateTime.ToShortDateString()),
            },
        ];
        if (LicenseView.ShowsUsage(status))
        {
            // §804: gauges, their figures as words for a screen reader and a menu.
            var gauges = LicenseView.Usage(config, status);
            rows.Add(new OptionRow(ProUsageRow, OptionRowKind.Note, string.Join(", ", gauges.Select(gauge => gauge.Text + " " + gauge.Value)))
            {
                Glyph = OptionGlyphs.Tiles,
                Gauges = gauges,
            });
        }
        if (status.IsLimited)
        {
            rows.Add(new OptionRow(ProCountsRow, OptionRowKind.Note, S.SettingsLicenseCountsHeader)
            {
                // §411 (R13): a question's, apart from the state's.
                Glyph = OptionGlyphs.Help,
                Why = string.Join("\n", S.SettingsLicenseCountsDescription, S.SettingsLicenseCountsFolder, S.SettingsLicenseCountsFree, S.SettingsLicenseCountsHidden),
            });
        }
        if (LicenseView.ShowsStore(status))
        {
            if (LicenseView.OffersPro(status))
            {
                rows.Add(new OptionRow(GetProRow, OptionRowKind.Action, licence.Price is { Length: > 0 } price ? S.SettingsLicenseBuyPrice(price) : S.CoreLicenseGetPro)
                {
                    Glyph = GlyphShop,
                    Enabled = licence.CanPurchase && !licence.Buying,
                    Why = licence.Buying ? S.SettingsLicenseCheckingDetail : LicenseView.Pitch(licence.CanPurchase, licence.HasStore),
                    Set = _ =>
                    {
                        licence.Purchase();
                        return false;
                    },
                });
                if (!licence.Buying && licence.Purchased is { } ended && LicenseView.Purchase(ended) is { } failed)
                {
                    rows.AddRange(Trouble(failed, services));
                }
                if (licence.CanPurchase)
                {
                    rows.Add(new OptionRow(ProAccountRow, OptionRowKind.Note, S.SettingsLicenseAccountHeader)
                    {
                        Glyph = OptionGlyphs.Contact,
                        Why = S.SettingsLicenseAccountDescription,
                    });
                }
            }
            rows.Add(new OptionRow(RestoreRow, OptionRowKind.Action, S.SettingsLicenseRestoreHeader)
            {
                Glyph = GlyphRefresh,
                Enabled = licence.HasStore && !licence.Asking,
                Why = licence.Asking ? S.SettingsLicenseCheckingTitle : S.SettingsLicenseRestoreDescription,
                Set = _ =>
                {
                    licence.Refresh();
                    return false;
                },
            });
            // Pro confirmed since (bought in the Store app meanwhile): nothing is wrong any more.
            if (!licence.Asking && licence.Asked is { } none && status.Basis != LicenseBasis.StorePro)
            {
                rows.AddRange(Trouble(none, services));
            }
        }
        return [.. rows.Select(In)];
    }

    /// <summary>§806: <paramref name="trouble"/>, a note that says it whole, and what helps, a button each.</summary>
    private static IEnumerable<OptionRow> Trouble(ProTrouble trouble, KarpoServices services)
    {
        yield return new OptionRow(ProTroubleRow, OptionRowKind.Note, trouble.Title) { Glyph = OptionGlyphs.Warning, Why = trouble.Why };
        foreach (var help in trouble.Helps)
        {
            var (key, title, glyph, address) = help == ProHelp.OpenStore
                ? (ProStoreRow, S.SettingsLicenseOpenStore, GlyphShop, StoreAddress)
                : (ProSupportRow, S.SettingsLicenseContactSupport, OptionGlyphs.Mail, SupportAddress);
            yield return new OptionRow(key, OptionRowKind.Action, title)
            {
                Glyph = glyph,
                Set = _ =>
                {
                    services.Open(address);
                    return false;
                },
            };
        }
    }
}
