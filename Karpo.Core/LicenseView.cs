// What the licence says (docs\widgets.md §138, §339): the licence's name and why it is what it is, how
// much of the free version is in use, and how a purchase ended — the settings app's License page's
// words, and the edit bar's ⚙ › Karpo Pro's (KarpoMenu.Pro.cs). The rules are Licensing.cs'
// (LicenseRules, LicenseCount, LicenseGate); this is their words. §545: and the settings panel's side-list footer, how much
// is placed against the limits (Footer): the free version a meter for each, Pro (or a developer build) what there is.

namespace Karpo.Core;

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

    /// <summary>§726: whether the page has its gauges: where the free version's limits apply, and with Pro, which has none; a developer build has neither.</summary>
    public static bool ShowsUsage(LicenseStatus status) => status.IsLimited || (status.Tier == LicenseTier.Pro && status.Basis != LicenseBasis.DeveloperBuild);

    /// <summary>Whether the page has its Microsoft Store section: not for a developer build that acts as nothing but itself.</summary>
    public static bool ShowsStore(LicenseStatus status) => status.Basis != LicenseBasis.DeveloperBuild;

    /// <summary>Whether it offers Pro: everywhere but where Pro is had.</summary>
    public static bool OffersPro(LicenseStatus status) => status.Tier != LicenseTier.Pro;

    /// <summary>
    /// §726: what is in use, a gauge each: the layouts, then the widgets, which the limit counts on each layout by itself — of the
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

    /// <summary>How a purchase ended, in words.</summary>
    public static string Purchase(PurchaseOutcome outcome) => outcome switch
    {
        PurchaseOutcome.Purchased => S.SettingsLicensePurchased,
        PurchaseOutcome.AlreadyOwned => S.SettingsLicenseAlreadyOwned,
        PurchaseOutcome.Cancelled => S.SettingsLicenseCancelled,
        PurchaseOutcome.NetworkError => S.SettingsLicenseNetworkError,
        PurchaseOutcome.ServerError => S.SettingsLicenseServerError,
        PurchaseOutcome.NotConfigured => S.SettingsLicenseNotOnSale,
        _ => S.SettingsLicenseStoreMissing,
    };

    /// <summary>Whether a purchase's end is good news (or none at all) rather than a failure to say as one.</summary>
    public static bool WentWell(PurchaseOutcome outcome) =>
        outcome is PurchaseOutcome.Purchased or PurchaseOutcome.AlreadyOwned or PurchaseOutcome.Cancelled;
}
