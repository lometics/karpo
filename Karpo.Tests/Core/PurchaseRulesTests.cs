// §806: what the end of a Store purchase, and a restore, means (Karpo.Core\PurchaseRules.cs) and how it is said
// (LicenseView.Purchase, Restored). A person without the Microsoft Store app, and one whose work account cannot buy, were told
// that nothing was bought, as if they had cancelled: held here is that no such end reads as the person's own doing, that every
// end has words of its own, a code where Windows gave one, and a way to help.

using Karpo.Dock;

namespace Karpo.Tests.Core;

public sealed class PurchaseRulesTests
{
    private static readonly LicenseStatus Free = new(LicenseTier.Free, LicenseBasis.StoreFree);
    private static readonly LicenseStatus Pro = new(LicenseTier.Pro, LicenseBasis.StorePro);
    private static readonly LicenseStatus Grace = new(LicenseTier.Pro, LicenseBasis.OfflineGrace);

    private static PurchaseResult Judge(StoreSaid said, uint code = 0) => PurchaseRules.Judge(said, unchecked((int)code));

    [Theory]
    [InlineData(StoreApp.Missing, PurchaseOutcome.StoreNotInstalled)]
    [InlineData(StoreApp.Blocked, PurchaseOutcome.StoreBlocked)]
    [InlineData(StoreApp.Installed, null)]
    [InlineData(StoreApp.Unknown, null)]
    public void NothingIsTriedWithoutTheStoreApp(StoreApp app, PurchaseOutcome? refusal) => Assert.Equal(refusal, PurchaseRules.Refuses(app));

    /// <summary>Windows is asked in a way it answers, whatever this PC has: an unknown would let every purchase be tried again.</summary>
    [Fact]
    public void WindowsSaysWhetherTheStoreAppIsHere() => Assert.NotEqual(StoreApp.Unknown, StoreAppState.Read());

    [Theory]
    [InlineData(StoreSaid.Succeeded, PurchaseOutcome.Purchased)]
    [InlineData(StoreSaid.AlreadyPurchased, PurchaseOutcome.AlreadyOwned)]
    [InlineData(StoreSaid.NotPurchased, PurchaseOutcome.NotFinished)]
    [InlineData(StoreSaid.NetworkError, PurchaseOutcome.NetworkError)]
    [InlineData(StoreSaid.ServerError, PurchaseOutcome.ServerError)]
    [InlineData(StoreSaid.Nothing, PurchaseOutcome.NotOpened)]
    public void WithoutAnErrorTheStoresWordCounts(StoreSaid said, PurchaseOutcome outcome) => Assert.Equal(new PurchaseResult(outcome), Judge(said));

    /// <summary>The error says more than "not purchased" or a call that failed does, and stays with it.</summary>
    [Theory]
    [InlineData(StoreSaid.NotPurchased, 0x80070525, PurchaseOutcome.NotSignedIn)]
    [InlineData(StoreSaid.ServerError, 0x80190191, PurchaseOutcome.NotSignedIn)]
    [InlineData(StoreSaid.Nothing, 0x80070520, PurchaseOutcome.NotSignedIn)]
    [InlineData(StoreSaid.NotPurchased, 0x80072EE7, PurchaseOutcome.NetworkError)]
    [InlineData(StoreSaid.ServerError, 0x80072EFD, PurchaseOutcome.NetworkError)]
    [InlineData(StoreSaid.Nothing, 0x80072751, PurchaseOutcome.NetworkError)]
    [InlineData(StoreSaid.Nothing, 0x800704CF, PurchaseOutcome.NetworkError)]
    [InlineData(StoreSaid.NotPurchased, 0x803F8001, PurchaseOutcome.NotFinished)]
    [InlineData(StoreSaid.ServerError, 0x80004005, PurchaseOutcome.ServerError)]
    [InlineData(StoreSaid.Nothing, 0x80004005, PurchaseOutcome.NotOpened)]
    public void AnErrorIsJudgedAndKept(StoreSaid said, uint code, PurchaseOutcome outcome)
    {
        var ended = Judge(said, code);
        Assert.Equal(outcome, ended.Outcome);
        Assert.Equal($"0x{code:X8}", ended.CodeText);
        Assert.Contains($"(0x{code:X8})", LicenseView.Purchase(ended)!.Why, StringComparison.Ordinal);
    }

    [Fact]
    public void AClosedWindowIsNoErrorAndABoughtOneHasNone()
    {
        Assert.Equal(new PurchaseResult(PurchaseOutcome.NotFinished), Judge(StoreSaid.Nothing, 0x800704C7));
        Assert.Equal(new PurchaseResult(PurchaseOutcome.Purchased), Judge(StoreSaid.Succeeded, 0x80004005));
        Assert.Null(new PurchaseResult(PurchaseOutcome.NotFinished).CodeText);
    }

    /// <summary>Not finished, and the Store then says Pro is owned: owned already. The offline grace is no such word, and a purchase stays one.</summary>
    [Fact]
    public void AnUnfinishedPurchaseOfWhatIsOwnedIsOwnedAlready()
    {
        var unfinished = new PurchaseResult(PurchaseOutcome.NotFinished);
        Assert.Equal(PurchaseOutcome.AlreadyOwned, PurchaseRules.AskedAfter(unfinished, Pro).Outcome);
        Assert.Equal(unfinished, PurchaseRules.AskedAfter(unfinished, Free));
        Assert.Equal(unfinished, PurchaseRules.AskedAfter(unfinished, Grace));
        Assert.Equal(PurchaseOutcome.Purchased, PurchaseRules.AskedAfter(new PurchaseResult(PurchaseOutcome.Purchased), Pro).Outcome);
    }

    /// <summary>Restore a purchase: Pro, none for this account, the Store not asked, or no Store app, which comes before what was answered without it.</summary>
    [Fact]
    public void ARestoreSaysWhyThereIsNoPro()
    {
        const int Offline = unchecked((int)0x80072EE7);
        const int SignedOut = unchecked((int)0x80070525);
        Assert.Null(PurchaseRules.Restored(Pro, StoreAnswer.Owned, StoreApp.Installed, 0));
        // A Store that lags behind a purchase made here takes nothing back.
        Assert.Null(PurchaseRules.Restored(Pro, StoreAnswer.Unavailable, StoreApp.Installed, Offline));

        var none = LicenseView.Restored(PurchaseRules.Restored(Free, StoreAnswer.NotOwned, StoreApp.Installed, 0))!;
        Assert.Equal((S.SettingsLicenseRestoreNone, S.SettingsLicenseRestoreNoneDetail), (none.Title, none.Why));

        foreach (var status in new[] { Free, Grace })
        {
            var offline = PurchaseRules.Restored(status, StoreAnswer.Unavailable, StoreApp.Installed, Offline);
            Assert.Equal(new PurchaseResult(PurchaseOutcome.NetworkError, Offline), offline);
            Assert.Equal((S.SettingsLicenseRestoreFailed, S.SettingsLicenseNetworkError + " (0x80072EE7)"), (LicenseView.Restored(offline)!.Title, LicenseView.Restored(offline)!.Why));
        }
        Assert.Equal(PurchaseOutcome.NotSignedIn, PurchaseRules.Restored(Free, StoreAnswer.Unavailable, StoreApp.Installed, SignedOut)!.Value.Outcome);
        foreach (var answer in new[] { StoreAnswer.NotOwned, StoreAnswer.Unavailable })
        {
            Assert.Equal(PurchaseOutcome.StoreNotInstalled, PurchaseRules.Restored(Free, answer, StoreApp.Missing, Offline)!.Value.Outcome);
            Assert.Equal(PurchaseOutcome.StoreBlocked, PurchaseRules.Restored(Free, answer, StoreApp.Blocked, 0)!.Value.Outcome);
        }
    }

    /// <summary>Every end without Pro has words of its own and a way to the support; the Store is offered where there is one to open.</summary>
    [Fact]
    public void EveryFailureIsSaidAsItselfWithWhatHelps()
    {
        var failures = Enum.GetValues<PurchaseOutcome>().Where(outcome => !LicenseRules.IsOwned(outcome)).ToList();
        var said = failures.Select(outcome => LicenseView.Purchase(new PurchaseResult(outcome))!).ToList();
        Assert.Equal(failures.Count, said.Select(each => each.Why).Distinct().Count());
        Assert.All(said, each => Assert.Contains(ProHelp.Support, each.Helps));
        Assert.All(failures.Zip(said), each => Assert.Equal(
            each.First is not (PurchaseOutcome.StoreNotInstalled or PurchaseOutcome.StoreBlocked or PurchaseOutcome.NotConfigured or PurchaseOutcome.Unavailable),
            each.Second.Helps.Contains(ProHelp.OpenStore)));
        Assert.Null(LicenseView.Purchase(new PurchaseResult(PurchaseOutcome.Purchased)));
        Assert.Null(LicenseView.Purchase(new PurchaseResult(PurchaseOutcome.AlreadyOwned)));
    }
}
