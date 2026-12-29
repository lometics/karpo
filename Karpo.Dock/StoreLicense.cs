// The licence as the Microsoft Store has it (docs\widgets.md §138): the dock asks the Store itself,
// refuses an add on the bar past the free version's limit (edit mode, the add list, Copy, Ctrl+V) and
// sells Pro from the edit bar's ⚙ › Karpo Pro (§339). Nothing is written for the dock to trust: a
// state in a file would be a file anybody could edit to unlock Pro. Windows keeps the Store's licences
// per user and package, and StoreContext.OfflineLicensesChanged says when a purchase (from ⚙, in the
// Store app) or a refund changes it. What is kept is the offline grace's record (LicenseCache),
// DPAPI-sealed for this Windows user: the Store's last "owned", which carries Pro for 7 days while
// the Store can't be reached.
//
// §801: the Store is asked two ways, since its app licence may lack an add-on it has just sold: the licences
// (GetAppLicenseAsync) and the person's collection (GetUserCollectionAsync). And a purchase dialog that ended "bought" is
// its word already. What follows from the answers is LicenseLedger's (Karpo.Core\Licensing.cs), which the tests hold.
//
// §806: what an end without Pro means is PurchaseRules' (Karpo.Core\PurchaseRules.cs), of the Store's word, the error it came
// with and whether the Store app is here at all (StoreAppState).
//
// A copy without package identity never touches the Store: it is a developer build, unrestricted
// (LicenseRules.Decide), or the free version with KARPO_LICENSE=free. Unless it was built for the Store
// (scripts\package.ps1 marks it, LicenseRules.ChannelMetadata): the Store's exe run outside its package
// is the free version too, so taking it out of the package unlocks nothing.

using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using Karpo.Core;
using Karpo.Dock.Native;
using Windows.Services.Store;

namespace Karpo.Dock;

/// <summary>
/// Karpo's licence, from the Microsoft Store and nowhere else. One per process. <see cref="Status"/>
/// may be read from any thread; <see cref="Changed"/> is raised on whichever thread the Store
/// answered on, and the settings app takes it to its UI thread.
/// </summary>
public sealed class StoreLicense : IDisposable
{
    private static readonly byte[] Entropy = "Karpo.License.v1"u8.ToArray();

    private readonly bool packaged;
    private readonly object gate = new();
    private StoreContext? store;
    private Task? refreshing;
    private readonly LicenseLedger ledger;
    private volatile LicenseStatus status;
    private bool disposed;

    /// <summary>§806: the Store's last answer, and the error where it gave none (an HRESULT, 0 for none).</summary>
    private (StoreAnswer Answer, int Code) last;

    /// <summary>§806: how long an unfinished purchase waits for the Store's answer to whether Pro is owned after all, before it is said.</summary>
    private static readonly TimeSpan AskedAfterWithin = TimeSpan.FromSeconds(20);

    /// <param name="packaged">Whether the process has package identity (<see cref="PackageIdentity.IsPackaged"/>).</param>
    /// <param name="actsFree">A developer build told to act as the free version (<see cref="LicenseRules.Variable"/>).</param>
    /// <param name="storeBuild">Whether this copy was built for the Store's package (<see cref="LicenseRules.IsStoreBuild"/>).</param>
    public StoreLicense(bool packaged, bool actsFree, bool storeBuild = false)
    {
        this.packaged = packaged;
        var (confirmed, recorded) = packaged ? ReadCache() : (null, false);
        ledger = new LicenseLedger(packaged, storeBuild, actsFree, confirmed, recorded, Clock.RealOffsetUtc());
        status = ledger.Status;
    }

    /// <summary>The licence of this process: packaged or not, built for the Store or not, and KARPO_LICENSE.</summary>
    public static StoreLicense ForThisProcess() =>
        new(PackageIdentity.IsPackaged, LicenseRules.ActsFree(Environment.GetEnvironmentVariable(LicenseRules.Variable)), LicenseRules.IsStoreBuild(Channel()));

    /// <summary>Whom this copy was built for: the assembly's <see cref="LicenseRules.ChannelMetadata"/>, or null for a build of the source.</summary>
    internal static string? Channel() =>
        typeof(StoreLicense).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>()
            .FirstOrDefault(mark => mark.Key == LicenseRules.ChannelMetadata)?.Value;

    /// <summary>The tier now, and why.</summary>
    public LicenseStatus Status => status;

    /// <summary>Whether there is a Store to ask: the copy is packaged.</summary>
    public bool HasStore => packaged;

    /// <summary>Whether Pro can be bought here: packaged, and the add-on's Store id is a real one.</summary>
    public bool CanPurchase => packaged && LicenseRules.IsStoreId(StoreIds.ProAddOn);

    /// <summary>Raised whenever <see cref="Status"/> changed, on any thread.</summary>
    public event Action? Changed;

    /// <summary>
    /// §801: raised, on any thread and after <see cref="Changed"/>, as Pro is confirmed for the first time on this PC without a
    /// purchase made here: bought in the Store app, or an update that now recognises it.
    /// </summary>
    public event Action? FirstConfirmed;

    /// <summary>Asks the Store once, and listens for its licences changing. Nothing for a developer build.</summary>
    public void Start()
    {
        if (!packaged)
        {
            return;
        }
        _ = RefreshAsync();
    }

    /// <summary>§801: asks the Store again while the copy is the free version: a purchase made elsewhere is known without a restart.</summary>
    public void AskWhileFree()
    {
        if (packaged && status.IsLimited)
        {
            _ = RefreshAsync();
        }
    }

    /// <summary>Asks the Store again ("Check again"); joins a question already asked rather than asking twice.</summary>
    public Task RefreshAsync()
    {
        if (!packaged)
        {
            return Task.CompletedTask;
        }
        lock (gate)
        {
            if (refreshing is { IsCompleted: false } running)
            {
                return running;
            }
            // On the pool: the caller may be a window's thread, and the Store's answer may come at once.
            return refreshing = Task.Run(() => Troubles.Guard("license: refresh", async () =>
            {
                var (answer, code) = await AskAsync().ConfigureAwait(false);
                lock (gate)
                {
                    last = (answer, code);
                }
                Settle(book => book.Answered(answer, Clock.RealOffsetUtc()));
            }));
        }
    }

    /// <summary>§806: Restore a purchase: the Store asked again, and null where it has Pro for this person, else why not (<see cref="PurchaseRules.Restored"/>).</summary>
    public async Task<PurchaseResult?> RestoreAsync()
    {
        if (!packaged)
        {
            return new PurchaseResult(PurchaseOutcome.Unavailable);
        }
        await RefreshAsync().ConfigureAwait(false);
        (StoreAnswer Answer, int Code) said;
        lock (gate)
        {
            said = last;
        }
        var app = StoreAppState.Read();
        var found = PurchaseRules.Restored(status, said.Answer, app, said.Code);
        Troubles.Write($"license: restore: the Store {said.Answer}, its app {app}: {(found is { } why ? $"{why.Outcome} {why.CodeText}".TrimEnd() : "Pro owned")}");
        return found;
    }

    /// <summary>
    /// The Store's purchase dialog for Pro, owned by the window <paramref name="owner"/>: a desktop app
    /// hands the Store a window before it shows anything (IInitializeWithWindow). §801: bought, or owned
    /// already, is the Store's word: Pro is on before this returns. The Store is asked again
    /// afterwards, whatever came of it; §806: an end without Pro waits for that answer, which may be that Pro is owned.
    /// Without the Store app, or with it turned off, nothing is tried: the Store would only answer "not purchased".
    /// </summary>
    public async Task<PurchaseResult> PurchaseProAsync(nint owner)
    {
        if (!packaged)
        {
            return new PurchaseResult(PurchaseOutcome.Unavailable);
        }
        if (!LicenseRules.IsStoreId(StoreIds.ProAddOn))
        {
            Troubles.Write("license: the Pro add-on's Store id is still the placeholder; nothing offered");
            return new PurchaseResult(PurchaseOutcome.NotConfigured);
        }
        if (PurchaseRules.Refuses(StoreAppState.Read()) is { } refusal)
        {
            Troubles.Write($"license: no purchase tried: {refusal}");
            return new PurchaseResult(refusal);
        }
        var ended = await AskToBuyAsync(owner).ConfigureAwait(false);
        Settle(book => (book.Purchased(ended.Outcome, Clock.RealOffsetUtc()) ? LicenseRecord.Write : LicenseRecord.Keep, false));
        var asked = RefreshAsync();
        if (LicenseRules.IsOwned(ended.Outcome))
        {
            return ended;
        }
        try
        {
            await asked.WaitAsync(AskedAfterWithin).ConfigureAwait(false);
        }
        catch (TimeoutException)
        {
            Troubles.Write("license: the Store did not say in time whether Pro is owned");
        }
        return PurchaseRules.AskedAfter(ended, status);
    }

    /// <summary>§806: the Store's purchase window over <paramref name="owner"/>, and what its end means. Asked on the caller's thread, the window's.</summary>
    private async Task<PurchaseResult> AskToBuyAsync(nint owner)
    {
        try
        {
            var context = Context();
            WinRT.Interop.InitializeWithWindow.Initialize(context, owner);
            var result = await context.RequestPurchaseAsync(StoreIds.ProAddOn);
            var said = result.Status switch
            {
                StorePurchaseStatus.Succeeded => StoreSaid.Succeeded,
                StorePurchaseStatus.AlreadyPurchased => StoreSaid.AlreadyPurchased,
                StorePurchaseStatus.NotPurchased => StoreSaid.NotPurchased,
                StorePurchaseStatus.NetworkError => StoreSaid.NetworkError,
                _ => StoreSaid.ServerError,
            };
            var ended = PurchaseRules.Judge(said, result.ExtendedError?.HResult ?? 0);
            Troubles.Write(result.ExtendedError is { } error
                ? $"license: purchase ended {result.Status} ({ended.Outcome} {ended.CodeText}): {Troubles.Describe(error)}"
                : $"license: purchase ended {result.Status} ({ended.Outcome})");
            return ended;
        }
        catch (Exception error)
        {
            Troubles.Report("license: purchase", error);
            return PurchaseRules.Judge(StoreSaid.Nothing, error.HResult);
        }
    }

    /// <summary>Pro's price as the Store shows it to this person ("CHF 10.00"), or null where it can't say.</summary>
    public async Task<string?> ProPriceAsync()
    {
        if (!CanPurchase)
        {
            return null;
        }
        try
        {
            // docs\widgets.md section 10, §715: nothing managed crosses to Windows in the native build, not a
            // collection expression, an array or a List (each throws InvalidCastException, no CCW, and the price
            // never came). What is handed over are lists Windows made itself.
            var result = await Context().GetStoreProductsAsync(WindowsStrings.Of("Durable"), WindowsStrings.Of(StoreIds.ProAddOn));
            if (result.ExtendedError is { } error)
            {
                Troubles.Note("license: the Store listed no Pro add-on", error);
                return null;
            }
            return result.Products.TryGetValue(StoreIds.ProAddOn, out var product) ? product.Price?.FormattedPrice : null;
        }
        catch (Exception error)
        {
            Troubles.Note("license: Pro's price", error);
            return null;
        }
    }

    public void Dispose()
    {
        lock (gate)
        {
            if (disposed)
            {
                return;
            }
            disposed = true;
            if (store is { } context)
            {
                context.OfflineLicensesChanged -= OnLicencesChanged;
            }
        }
    }

    private StoreContext Context()
    {
        lock (gate)
        {
            if (store is null)
            {
                store = StoreContext.GetDefault();
                store.OfflineLicensesChanged += OnLicencesChanged;
            }
            return store;
        }
    }

    private void OnLicencesChanged(StoreContext sender, object args) =>
        // A WinRT event's callback: nothing may leave it.
        Troubles.Guard("license: change", () => _ = RefreshAsync());

    /// <summary>§801: the Store asked both ways (<see cref="LicenseRules.Answer"/>); the collection only where the licences don't have Pro.</summary>
    private async Task<(StoreAnswer Answer, int Code)> AskAsync()
    {
        var (licensed, code) = await LicensedAsync().ConfigureAwait(false);
        if (licensed == true)
        {
            return (StoreAnswer.Owned, 0);
        }
        var (collected, second) = await CollectedAsync().ConfigureAwait(false);
        var answer = LicenseRules.Answer(licensed, collected);
        return (answer, answer != StoreAnswer.Unavailable ? 0 : second != 0 ? second : code);
    }

    /// <summary>Whether the app's licence holds an active one of the add-on; null where the Store didn't say, with its error.</summary>
    private async Task<(bool? Owned, int Code)> LicensedAsync()
    {
        try
        {
            var licence = await Context().GetAppLicenseAsync();
            if (licence is null)
            {
                Troubles.Write("license: the Store gave no app licence");
                return (null, 0);
            }
            var addOns = licence.AddOnLicenses.Values.Select(each => (each.SkuStoreId, each.IsActive)).ToList();
            var owned = LicenseRules.OwnsAddOn(addOns, StoreIds.ProAddOn);
            Troubles.Write($"license: app active {licence.IsActive}, {addOns.Count} add-on licence(s), Pro {(owned ? "owned" : "not owned")}");
            return (owned, 0);
        }
        catch (Exception error)
        {
            Troubles.Note("license: asking the Store", error);
            return (null, error.HResult);
        }
    }

    /// <summary>§801: whether the add-on is in the person's collection (what they own of this app's); null where the Store didn't say, with its error.</summary>
    private async Task<(bool? Owned, int Code)> CollectedAsync()
    {
        try
        {
            // §715: a list Windows made, nothing managed.
            var result = await Context().GetUserCollectionAsync(WindowsStrings.Of("Durable"));
            if (result.ExtendedError is { } error)
            {
                Troubles.Note("license: the Store gave no collection", error);
                return (null, error.HResult);
            }
            var owned = LicenseRules.IsStoreId(StoreIds.ProAddOn)
                && result.Products.TryGetValue(StoreIds.ProAddOn, out var product) && product.IsInUserCollection;
            Troubles.Write($"license: {result.Products.Count} add-on(s) in the collection, Pro {(owned ? "owned" : "not owned")}");
            return (owned, 0);
        }
        catch (Exception error)
        {
            Troubles.Note("license: asking the Store for the collection", error);
            return (null, error.HResult);
        }
    }

    /// <summary>
    /// What <paramref name="news"/> makes of the licence, taken over: the record written or removed, <see cref="Changed"/> raised
    /// where the status changed, and <see cref="FirstConfirmed"/> where it says so and the record could be kept: else every start
    /// would be the first.
    /// </summary>
    private void Settle(Func<LicenseLedger, (LicenseRecord Record, bool First)> news)
    {
        LicenseStatus before, next;
        bool first;
        lock (gate)
        {
            before = status;
            (var record, first) = news(ledger);
            next = ledger.Status;
            status = next;
            if (record == LicenseRecord.Write)
            {
                first &= WriteCache(Clock.RealOffsetUtc());
            }
            else if (record == LicenseRecord.Clear)
            {
                ClearCache();
            }
        }
        if (next != before)
        {
            Troubles.Write($"license: now {next.Tier} ({next.Basis})");
            Troubles.Guard("license: a listener", () => Changed?.Invoke());
        }
        if (first)
        {
            Troubles.Guard("license: a listener", () => FirstConfirmed?.Invoke());
        }
    }

    /// <summary>The kept confirmation, null where there is none to trust; and whether one was kept at all.</summary>
    private static (DateTimeOffset? Confirmed, bool Recorded) ReadCache()
    {
        try
        {
            var sealedBytes = File.ReadAllBytes(LicenseCache.Path);
            var payload = Encoding.UTF8.GetString(ProtectedData.Unprotect(sealedBytes, Entropy, DataProtectionScope.CurrentUser));
            var (state, confirmed) = LicenseCache.Parse(payload);
            if (state == LicenseCacheState.Corrupt)
            {
                Troubles.Write("license: the kept confirmation is damaged; no offline grace");
            }
            return (confirmed, state != LicenseCacheState.Absent);
        }
        catch (Exception error) when (error is FileNotFoundException or DirectoryNotFoundException)
        {
            return (null, false);
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or CryptographicException)
        {
            Troubles.Note("license: reading the kept confirmation; no offline grace", error);
            return (null, true);
        }
    }

    /// <summary>Keeps the confirmation; false where it could not be.</summary>
    private static bool WriteCache(DateTimeOffset confirmed)
    {
        var path = LicenseCache.Path;
        // Unique per process: both apps may write it at once, and each move is whole.
        var temporary = $"{path}.{Environment.ProcessId}.tmp";
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllBytes(temporary, ProtectedData.Protect(Encoding.UTF8.GetBytes(LicenseCache.Format(confirmed)), Entropy, DataProtectionScope.CurrentUser));
            File.Move(temporary, path, overwrite: true);
            return true;
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or CryptographicException)
        {
            // Only the offline grace is lost; the Store answers again at the next start.
            Troubles.Note("license: keeping the confirmation", error);
            return false;
        }
    }

    private static void ClearCache()
    {
        try
        {
            File.Delete(LicenseCache.Path);
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            // Harmless: a stale confirmation only matters while the Store can't be reached, and it expires.
            Troubles.Note("license: removing the kept confirmation", error);
        }
    }
}
