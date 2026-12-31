// edit: the Karpo page's Uninstall Karpo (§809), the dock's part, once Windows' dialog asked: the goodbye page opened while there
// is still a dock to open it, then the one way out (Closing.cs). The guard does the rest (Uninstalling.cs), so there has to be
// one; without it Karpo's page in Windows Settings opens instead, and nothing quits.

using Karpo.Core;
using static TerraFX.Interop.Windows.Windows;
using WM = TerraFX.Interop.Windows.WM;

namespace Karpo.Dock;

public sealed unsafe partial class Dock
{
    /// <summary>§809: Karpo's own uninstall; none for a copy in no package (a build of one's own) and for one on a test config.</summary>
    private Action? MenuUninstall() => PackageIdentity.IsPackaged && !Config.IsIsolated ? () => Later(LeaveForGood) : null;

    private void LeaveForGood()
    {
        SpawnGuard();
        if (guardWait is null)
        {
            Troubles.Write("uninstall: no guard runs to remove Karpo, so its page in Windows Settings opens"); // not-ui: karpo.log
            _ = Launch.Open(UninstallPlan.AppPage);
            return;
        }
        _ = Launch.Open(UninstallPlan.Goodbye(Strings.Language, MenuAbout().Version));
        _ = PostMessageW(host, WM.WM_CLOSE, (uint)DockHost.QuitBy.Uninstall, 0);
    }
}
