// §725: Karpo's updates from the Microsoft Store while it runs (docs\widgets.md §725; the rules Karpo.Core\StoreUpdateRules.cs).
// The Store puts none into a running app by itself, so the packaged dock asks for its own, silently, and lets it in while nobody
// is at the PC. Windows then closes the dock (LeaveForUpdate), replaces it and starts it again (RegisterApplicationRestart).

using System.Runtime.InteropServices;
using Karpo.Core;

using TerraFX.Interop.Windows;
using Windows.Services.Store;
using static TerraFX.Interop.Windows.Windows;

namespace Karpo.Dock;

public sealed partial class Dock
{
    /// <summary>WM_ENDSESSION's lParam: the app is closed so that its files can be replaced.</summary>
    private const nint EndSessionCloseApp = 0x1;

    // RegisterApplicationRestart: not after a crash or a hang (the guard's) nor a restart of the PC (Start with Windows').
    private const uint OnlyAfterAnUpdate = 1 | 2 | 8;

    private readonly long began = Environment.TickCount64;

    /// <summary>The update that is downloaded and waits for its moment; the dock's thread.</summary>
    private IReadOnlyList<StorePackageUpdate>? updateWaiting;

    internal static bool ForUpdate(LPARAM lParam) => ((nint)lParam & EndSessionCloseApp) != 0;

    private void StartUpdates()
    {
        if (!PackageIdentity.IsPackaged)
        {
            return;
        }
        var result = RegisterApplicationRestart(StoreUpdateRules.Switch, OnlyAfterAnUpdate);
        if (result != 0)
        {
            Troubles.Write($"update: Windows will not start Karpo again after one (0x{result:X8})"); // not-ui: karpo.log
        }
        NextUpdateLook(StoreUpdateRules.FirstLook);
    }

    private void NextUpdateLook(TimeSpan wait) => Arm(UPDATE, (uint)wait.TotalMilliseconds);

    /// <summary>The timer: a waiting update put in where its moment has come, or the Store asked for one.</summary>
    private void UpdateTick()
    {
        if (updateWaiting is null)
        {
            _ = Task.Run(() => LookForUpdate());
            return;
        }
        var now = DateTime.UtcNow;
        var moment = new UpdateMoment(
            TimeSpan.FromMilliseconds(Environment.TickCount64 - began),
            editor is not null,
            FullScreenInFront,
            ScreenTimeTracker.SessionLocked(),
            now - ScreenTimeTracker.LastInput(now));
        if (!StoreUpdateRules.MayInstall(moment))
        {
            NextUpdateLook(StoreUpdateRules.MomentAgain);
            return;
        }
        var updates = updateWaiting;
        updateWaiting = null;
        Troubles.Write("update: nobody is at the PC: it goes in, and Windows starts Karpo again"); // not-ui: karpo.log
        _ = Task.Run(() => PutIn(updates));
    }

    private async Task LookForUpdate()
    {
        IReadOnlyList<StorePackageUpdate>? found = null;
        try
        {
            var store = StoreContext.GetDefault();
            if (store.CanSilentlyDownloadStorePackageUpdates)
            {
                // §715: the list is Windows' own and goes back as it came.
                var updates = await store.GetAppAndOptionalStorePackageUpdatesAsync();
                if (updates.Count > 0)
                {
                    var result = await store.TrySilentDownloadStorePackageUpdatesAsync(updates);
                    Troubles.Write($"update: one is in the Store; its download ended {result.OverallState}"); // not-ui: karpo.log
                    found = result.OverallState == StorePackageUpdateState.Completed ? updates : null;
                }
            }
        }
        catch (Exception error)
        {
            Troubles.Report("update: the Store asked", error);
        }
        OnDock(() =>
        {
            updateWaiting = found;
            NextUpdateLook(found is null ? StoreUpdateRules.LookAgain : StoreUpdateRules.MomentAgain);
        });
    }

    private async Task PutIn(IReadOnlyList<StorePackageUpdate> updates)
    {
        try
        {
            var result = await StoreContext.GetDefault().TrySilentDownloadAndInstallStorePackageUpdatesAsync(updates);
            // Reached only where the dock was not closed for it.
            Troubles.Write($"update: it ended {result.OverallState} with the dock still running"); // not-ui: karpo.log
        }
        catch (Exception error)
        {
            Troubles.Report("update: put in", error);
        }
        OnDock(() => NextUpdateLook(StoreUpdateRules.LookAgain));
    }

    /// <summary>
    /// Windows closes Karpo for an update: out by the one way out (Closing.cs), posted, so a menu's modal loop is left first. The
    /// guard reads a quit and ends too: the update waits for every process of the package.
    /// </summary>
    private void LeaveForUpdate() => _ = PostMessageW(host, WM.WM_CLOSE, (uint)DockHost.QuitBy.Update, 0);

    [DllImport("kernel32.dll", ExactSpelling = true, CharSet = CharSet.Unicode)]
    private static extern int RegisterApplicationRestart(string commandLine, uint flags);
}
