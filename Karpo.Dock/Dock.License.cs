// licence: the free version's limit on the bar (docs\widgets.md §138). The dock asks the Microsoft
// Store itself (StoreLicense.cs), from its start, and every add on the bar asks LicenseGate: the add
// list greys what would count (LicenseRows.Limited), and an add made anyway — a pick, the edit bar's
// Folder, Copy, Ctrl+V — is held against the count before it is applied (LicenseAllows). A
// refusal adds nothing, removes nothing, and says why with a way to ⚙ › Karpo Pro (§340). §339: the edit bar's
// ⚙ › Karpo Pro shows the same licence (MenuLicence), sells Pro over the bar and asks the Store again.
//
// §801: Pro turning on is seen and thanked for at once (ProThanks says when and how): a purchase brings ⚙ › Karpo Pro back
// open over its bar, saying thank you under one burst of confetti; Pro first confirmed otherwise says so there in edit mode,
// else in a small flyout at the bar. While the copy is the free version the Store is asked again as edit mode begins, as a page
// the limit shows on opens (OpenPanel) and as an add is refused.
//
// §806: a purchase or a restore that did not end in Pro says why and what helps on ⚙ › Karpo Pro, the last of the two alone.

using Karpo.Core;

namespace Karpo.Dock;

public sealed unsafe partial class Dock
{
    /// <summary>licence: "Get Karpo Pro" in the add list and in a refusal: ⚙ › Karpo Pro (§340).</summary>
    internal const uint CMD_GET_PRO = 5010;

    /// <summary>This process's licence, asked of the Store from the start (<see cref="StartLicense"/>).</summary>
    private readonly StoreLicense license = StoreLicense.ForThisProcess();

    /// <summary>
    /// Asks the Store, at the dock's start: an add in the first seconds already knows. §545: and the settings panel's footer
    /// follows the licence as the Store answers (from its own thread), on the dock's.
    /// </summary>
    private void StartLicense()
    {
        licenseQueue = Windows.System.DispatcherQueue.GetForCurrentThread();
        license.Changed += () => OnDock(LicenseChanged);
        license.FirstConfirmed += () => OnDock(() => Thank(thanks.Confirmed(editor is not null, FullScreenInFront), null));
        license.Start();
    }

    /// <summary>§801: the dock's thread, for what the Store answers on another; null before <see cref="StartLicense"/>.</summary>
    private Windows.System.DispatcherQueue? licenseQueue;

    /// <summary>§801: <paramref name="work"/> on the dock's thread; nothing once the dock is gone.</summary>
    private void OnDock(Action work) => licenseQueue?.TryEnqueue(() => Troubles.Guard("license: the dock's part", () =>
    {
        if (!disposed)
        {
            work();
        }
    }));

    /// <summary>§801: when Pro turning on is celebrated, and how.</summary>
    private readonly ProThanks thanks = new();

    /// <summary>§801: Pro was thanked for since the dock started: ⚙ › Karpo Pro's words say so.</summary>
    private bool proThanked;

    /// <summary>§801: an app in full screen on a display of Karpo's (or no bar to say anything at): no flyout over it.</summary>
    private bool FullScreenInFront => windows.Count == 0 || windows.Exists(window => keeper.IsFullscreen(window.Id));

    /// <summary>§801: edit mode begins: the Store asked again while the copy is the free version, and a thank-you still owed said.</summary>
    private void LicenseOnEdit()
    {
        license.AskWhileFree();
        // Once edit mode stands: whatever began it may open a page of its own yet.
        OnDock(() =>
        {
            if (editor is not null)
            {
                Thank(thanks.Owed(editing: true, fullScreen: false), null);
            }
        });
    }

    /// <summary>
    /// §801: Pro turned on, thanked for as <paramref name="how"/> says: ⚙ › Karpo Pro open on display <paramref name="displayId"/>
    /// (null: where edit mode is, else the main one), at the licence's rows, and one burst of confetti over it; or a flyout at the
    /// main display's bar.
    /// </summary>
    private void Thank(Thanks how, string? displayId)
    {
        if (how == Thanks.None)
        {
            return;
        }
        proThanked = true;
        Troubles.Write($"license: Pro turned on, thanked for ({how})");
        CloseFlyout();
        if (how == Thanks.Flyout)
        {
            if (windows.Count > 0)
            {
                var bar = (arranged.Find(monitor => monitor.Primary) is { } main ? BarOf(main.Id) : null) ?? windows[0];
                ShowFlyout(new Pending(Topic.Missing, bar), LicenseRows.Thanks(CMD_GET_PRO), FlyoutLayout.List, bar.AnchorAt(bar.Layout.PanelRect), S.SettingsLicenseProTitle);
            }
            return;
        }
        var landing = EditEntries.Landing(EditEntry.GetPro);
        displayId ??= panelOn;
        if (editor is not null && displayId is not null && chromes.ContainsKey(displayId))
        {
            OpenPanel(displayId, landing.Page, landing.Level);
        }
        else
        {
            displayId = OpenEditLanding(displayId is not null ? BarOf(displayId) : null, landing);
        }
        if (displayId is not null && chromes.TryGetValue(displayId, out var chrome))
        {
            _ = chrome.Deck.Celebrate();
        }
    }

    /// <summary>§545: the licence changed: the open settings panel's footer (and its Karpo Pro rows) say it now.</summary>
    private void LicenseChanged()
    {
        if (!disposed && panelOn is not null)
        {
            StirChrome();
            PresentChrome();
        }
    }

    /// <summary>
    /// Whether the change from <see cref="config"/> to <paramref name="next"/> in the list of
    /// <paramref name="owner"/> (a display's) is within the licence: it may not take a layout the
    /// free version holds past its widgets. When it would, the refusal is shown at
    /// <paramref name="window"/> and false comes back; nothing is applied.
    /// </summary>
    private bool LicenseAllows(Config next, string owner, DockWindow? window)
    {
        var before = LicenseCount.Widgets(config.LayoutOf(owner));
        if (LicenseGate.Widgets(license.Status, before, LicenseCount.Widgets(next.LayoutOf(owner))) is null)
        {
            return true;
        }
        Troubles.Write($"license: an add refused: {before} widgets on the layout, free version");
        license.AskWhileFree();
        ShowLicenseRefusal(window, before);
        return false;
    }

    /// <summary>Why an add was refused, at the pointer, with the way to the License page.</summary>
    private void ShowLicenseRefusal(DockWindow? window, int count)
    {
        window ??= lastWindow ?? windows.FirstOrDefault();
        if (window is null)
        {
            return;
        }
        ShowFlyout(new Pending(Topic.Missing, window), LicenseRows.Refusal(count, CMD_GET_PRO), FlyoutLayout.List, window.PointerAnchor(), S.DockLicenseTitle);
    }

    /// <summary>
    /// The add list's rows for <paramref name="spot"/> as the licence has them: as they are, but for
    /// the bar of a layout the free version holds no more widgets on (<see cref="LicenseRows.Limited"/>).
    /// The Store was asked again as the page opened (<see cref="OpenPanel"/>); its rows follow the answer.
    /// </summary>
    private List<FlyoutItem> Licensed(List<FlyoutItem> rows, List<CatalogueEntry> entries, List<Preset> presets, AddSpot spot)
    {
        var status = license.Status;
        var layout = config.LayoutOf(spot.Owner);
        if (spot.FolderId is not null || LicenseGate.Add(status, layout, BarKind.FolderList) is null)
        {
            return rows;
        }
        return LicenseRows.Limited(rows, entries, presets, CMD_ADD_WIDGET, S.DockLicenseRowLimit, LicenseRows.Used(LicenseCount.Widgets(layout)), CMD_GET_PRO);
    }

    /// <summary>§339: Pro's price as the Store shows it, once asked (<see cref="MenuLicence"/>); null for not known.</summary>
    private string? proPrice;

    /// <summary>§339: Pro's price asked of the Store already.</summary>
    private bool proPriceAsked;

    /// <summary>§806: a purchase, or a restore, under way.</summary>
    private bool proBuying, proAsking;

    /// <summary>§339: how ⚙'s Get Karpo Pro last ended; null for not since the dock started, or a restore asked since.</summary>
    private PurchaseResult? proPurchased;

    /// <summary>§806: why ⚙'s Restore a purchase last brought no Pro; null for not asked, or a purchase tried since.</summary>
    private ProTrouble? proAsked;

    /// <summary>
    /// §339: ⚙ › Karpo Pro's licence: the Store's as this process has it now (<see cref="license"/>, which
    /// LicenseGate refuses adds by), what buys Pro and asks again, and how each last went. Pro's price is
    /// asked of the Store the first time, and shown once it came.
    /// </summary>
    private KarpoLicence MenuLicence()
    {
        if (license.CanPurchase && !proPriceAsked)
        {
            proPriceAsked = true;
            _ = license.ProPriceAsync().ContinueWith(
                asked => OnDock(() =>
                {
                    proPrice = asked.Result;
                    LicenseChanged();
                }),
                TaskContinuationOptions.OnlyOnRanToCompletion);
        }
        return new KarpoLicence(license.Status, license.HasStore, license.CanPurchase, BuyPro, AskStoreAgain)
        {
            Price = proPrice,
            Buying = proBuying,
            Purchased = proPurchased,
            Thanked = proThanked,
            Asking = proAsking,
            Asked = proAsked,
        };
    }

    /// <summary>
    /// §339: Get Karpo Pro from ⚙: once the menu has gone, the Store's own purchase dialog over ⚙'s bar
    /// (StoreLicense.PurchaseProAsync hands it the window), how it ended said under its row. §801: bought, ⚙ › Karpo Pro
    /// comes back open on the display it was bought on, whatever the dialog closed, thanks and celebrates (<see cref="Thank"/>).
    /// </summary>
    private void BuyPro() => Later(() =>
    {
        // §806: one purchase at a time: a second click finds the first one's window.
        if (proBuying)
        {
            return;
        }
        CloseFlyout();
        var display = panelOn;
        (proBuying, proPurchased, proAsked) = (true, null, null);
        LicenseChanged();
        thanks.Buying();
        // Asked from this thread, the dock's (the Store's dialog wants the window's); it answers on another.
        _ = license.PurchaseProAsync((nint)SettingsOwner).ContinueWith(
            ended => OnDock(() =>
            {
                (proBuying, proPurchased) = (false, ended.IsCompletedSuccessfully ? ended.Result : new PurchaseResult(PurchaseOutcome.NotOpened));
                LicenseChanged();
                Thank(thanks.Bought(proPurchased.Value.Outcome, editor is not null, FullScreenInFront), display);
            }),
            TaskScheduler.Default);
    });

    /// <summary>§339: Restore a purchase from ⚙: the Store asked again; "Checking the license" until it answers, §806: then why no Pro came of it, if none did.</summary>
    private void AskStoreAgain()
    {
        if (proAsking)
        {
            return;
        }
        (proAsking, proPurchased, proAsked) = (true, null, null);
        LicenseChanged();
        _ = license.RestoreAsync().ContinueWith(
            found => OnDock(() =>
            {
                (proAsking, proAsked) = (false, LicenseView.Restored(found.IsCompletedSuccessfully ? found.Result : new PurchaseResult(PurchaseOutcome.NetworkError)));
                LicenseChanged();
            }),
            TaskScheduler.Default);
    }

    /// <summary>
    /// licence: "Get Karpo Pro" chosen in the add list or a refusal at <paramref name="from"/>: edit mode, or
    /// staying in it, with ⚙ › Karpo Pro open on that display (§340, Dock.EditEntries.cs). True when it was.
    /// </summary>
    private bool LicenseChosen(uint id, DockWindow? from)
    {
        if (id != CMD_GET_PRO)
        {
            return false;
        }
        OpenEditMenuLater(from, EditEntry.GetPro);
        return true;
    }
}
