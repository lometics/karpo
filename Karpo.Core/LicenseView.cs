// What the licence says (docs\widgets.md §138, §339): the licence's name and why it is what it is, how
// much of the free version is in use, and how a purchase ended — once the settings app's License page's
// words, now the edit bar's ⚙ › Karpo Pro's (KarpoMenu.Pro.cs). The rules are Licensing.cs'
// (LicenseRules, LicenseCount, LicenseGate); this is their words. §545: and the settings panel's side-list footer, how much
// is placed against the limits (Footer): the free version a meter for each, Pro (or a developer build) what there is.
// §806: why a purchase or a restore did not end in Pro, and what helps there (ProTrouble); the rules are PurchaseRules'.

namespace Karpo.Core;

/// <summary>§806: what helps after a purchase or a restore that did not end in Pro, a button each.</summary>
public enum ProHelp
{
    /// <summary>The Microsoft Store opened, where one signs in and updates it.</summary>
    OpenStore,

    /// <summary>A mail to the support.</summary>
    Support,
}

/// <summary>§806: a purchase or a restore that did not end in Pro, in words.</summary>
/// <param name="Title">What did not happen.</param>
/// <param name="Why">Why, what to do, and the error's code where there is one.</param>
/// <param name="Helps">What helps, a button each.</param>
public sealed record ProTrouble(string Title, string Why, IReadOnlyList<ProHelp> Helps);

public static class LicenseView
{
    /// <summary>The status card's header: what this copy is.</summary>
    public static string Title(LicenseStatus status) => status.Basis switch
    {
        LicenseBasis.DeveloperBuild => S.SettingsLicenseDeveloperTitle,
        LicenseBasis.DeveloperFree => S.SettingsLicenseDeveloperFreeTitle,
        LicenseBasis.StorePro or LicenseBasis.OfflineGrace => S.SettingsLicenseProTitle,
        LicenseBasis.Checking => S.SettingsLicenseCheckingTitle,
        _ => S.SettingsLicenseFreeTitle,
    };

    /// <summary>The status card's description: why, and what it means. <paramref name="date"/> writes the grace's end.</summary>
    public static string Detail(LicenseStatus status, Func<DateTimeOffset, string> date) => status.Basis switch
    {
        LicenseBasis.DeveloperBuild => S.SettingsLicenseDeveloperDetail,
        LicenseBasis.DeveloperFree => S.SettingsLicenseDeveloperFreeDetail,
        LicenseBasis.StorePro => S.SettingsLicenseProDetail,
        LicenseBasis.OfflineGrace when status.GraceUntil is { } until => S.SettingsLicenseGraceDetail(date(until)),
        LicenseBasis.OfflineGrace => S.SettingsLicenseProDetail,
        LicenseBasis.Checking => S.SettingsLicenseCheckingDetail,
        LicenseBasis.StoreUnavailable => S.SettingsLicenseUnavailableDetail,
        LicenseBasis.StoreMissing => S.SettingsLicenseStoreMissing,
        _ => S.SettingsLicenseFreeDetail(widgets: LicenseRules.FreeWidgets, layouts: LicenseRules.FreeLayouts),
    };

    /// <summary>§804: whether the page has its gauges: where the free version's limits apply, and with Pro, which has none; a developer build has neither.</summary>
    public static bool ShowsUsage(LicenseStatus status) => status.IsLimited || (status.Tier == LicenseTier.Pro && status.Basis != LicenseBasis.DeveloperBuild);

    /// <summary>Whether the page has its Microsoft Store section: not for a developer build that acts as nothing but itself.</summary>
    public static bool ShowsStore(LicenseStatus status) => status.Basis != LicenseBasis.DeveloperBuild;

    /// <summary>Whether it offers Pro: everywhere but where Pro is had.</summary>
    public static bool OffersPro(LicenseStatus status) => status.Tier != LicenseTier.Pro;

    /// <summary>
    /// §804: what is in use, a gauge each: the layouts, then the widgets, which the limit counts on each layout by itself — of the
    /// one layout "Widgets", of several "Home · Widgets" each. With Pro two, all the widgets in one, full and of no limit.
    /// </summary>
    public static IReadOnlyList<UsageGauge> Usage(Config config, LicenseStatus status)
    {
        var layouts = config.Layouts.Where(layout => layout is not null).ToList();
        if (!status.IsLimited)
        {
            UsageGauge Free(string of, int count) => new(of, S.SettingsLicenseUsageUnlimited(count: count), 1, Unlimited: true);
            return [Free(S.SettingsLicenseUsageLayouts, layouts.Count), Free(S.SettingsLicenseUsageWidgets, layouts.Sum(LicenseCount.Widgets))];
        }
        static UsageGauge Limited(string of, int count, int limit) => new(of, Of(count, limit), Math.Min(1, (double)count / limit));
        return
        [
            Limited(S.SettingsLicenseUsageLayouts, layouts.Count, LicenseRules.FreeLayouts),
            .. layouts.Select(layout => Limited(layouts.Count == 1 ? S.SettingsLicenseUsageWidgets : layout.Name + " · " + S.SettingsLicenseUsageWidgets, LicenseCount.Widgets(layout), LicenseRules.FreeWidgets) with { Short = layouts.Count == 1 ? null : layout.Name }),
        ];
    }

    /// <summary>"12 of 20".</summary>
    public static string Of(int count, int limit) => S.SettingsLicenseUsageOf(count: count, limit: limit);

    /// <summary>What the Pro card says under its name: the pitch where Pro can be bought, else why it can't.</summary>
    public static string Pitch(bool canPurchase, bool hasStore) =>
        canPurchase ? S.SettingsLicensePitch
        : hasStore ? S.SettingsLicenseNotOnSale
        : S.SettingsLicenseStoreMissing;

    /// <summary>§806: why a purchase did not end in Pro; null where it did.</summary>
    public static ProTrouble? Purchase(PurchaseResult ended) =>
        LicenseRules.IsOwned(ended.Outcome) ? null : new ProTrouble(S.SettingsLicenseNotCompleted, Reason(ended), Helps(ended.Outcome));

    /// <summary>§806: why Restore a purchase brought no Pro, of what <see cref="PurchaseRules.Restored"/> found; null where it did.</summary>
    public static ProTrouble? Restored(PurchaseResult? found) => found switch
    {
        null => null,
        { Outcome: PurchaseOutcome.NotFinished } none => new ProTrouble(S.SettingsLicenseRestoreNone, S.SettingsLicenseRestoreNoneDetail, Helps(none.Outcome)),
        { } failed => new ProTrouble(S.SettingsLicenseRestoreFailed, Reason(failed), Helps(failed.Outcome)),
    };

    private static string Reason(PurchaseResult ended)
    {
        var why = ended.Outcome switch
        {
            PurchaseOutcome.NotFinished => S.SettingsLicenseNotFinished,
            PurchaseOutcome.NotSignedIn => S.SettingsLicenseNotSignedIn,
            PurchaseOutcome.NetworkError => S.SettingsLicenseNetworkError,
            PurchaseOutcome.ServerError => S.SettingsLicenseServerError,
            PurchaseOutcome.StoreNotInstalled => S.SettingsLicenseStoreNotInstalled,
            PurchaseOutcome.StoreBlocked => S.SettingsLicenseStoreBlocked,
            PurchaseOutcome.NotOpened => S.SettingsLicenseNotOpened,
            PurchaseOutcome.NotConfigured => S.SettingsLicenseNotOnSale,
            _ => S.SettingsLicenseStoreMissing,
        };
        return ended.CodeText is { } code ? $"{why} ({code})" : why; // not-ui
    }

    /// <summary>The Store is no help where there is none to open.</summary>
    private static IReadOnlyList<ProHelp> Helps(PurchaseOutcome outcome) =>
        outcome is PurchaseOutcome.StoreNotInstalled or PurchaseOutcome.StoreBlocked or PurchaseOutcome.NotConfigured or PurchaseOutcome.Unavailable
            ? [ProHelp.Support]
            : [ProHelp.OpenStore, ProHelp.Support];
}
