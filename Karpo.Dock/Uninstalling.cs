// §809: Karpo taken off this PC, by the guard once the dock has gone and Windows' taskbar is back (DockGuard.cs). The guard and
// not the dock: removing a package ends every process of it, and a dock ended so reads as one to start again. The order and
// what each step opens or deletes is Karpo.Core\UninstallPlan.cs.

using Karpo.Core;
using Windows.Management.Deployment;

namespace Karpo.Dock;

internal static class Uninstalling
{
    /// <summary>
    /// Deletes Karpo's folders and has Windows remove the package, for this person as the Store installed it: no elevation and no
    /// capability, a full-trust app manages its own user's packages. Returns only where Windows would not remove it; its page
    /// in Windows Settings, with the same button, is open then.
    /// </summary>
    public static void Run()
    {
        if (PackageIdentity.FullName() is not { } package)
        {
            Troubles.Write("uninstall: this Karpo is in no package, so there is nothing to remove"); // not-ui: karpo.log
            return;
        }
        // The folders stand outside the package (AppxManifest.xml), so Windows leaves them. Last thing before the removal:
        // karpo.log is in one of them, and nothing is written after this but a failure.
        foreach (var folder in UninstallPlan.Folders(Config.Folder, Config.LocalFolder))
        {
            Delete(folder);
        }
        string? failed;
        try
        {
            var result = new PackageManager().RemovePackageAsync(package).AsTask().GetAwaiter().GetResult();
            failed = result.ExtendedErrorCode is { } error ? $"{error.Message} {result.ErrorText}" : null;
        }
        catch (Exception error) when (error is not OutOfMemoryException)
        {
            failed = error.Message;
        }
        if (failed is null)
        {
            return;
        }
        Troubles.Write($"uninstall: Windows did not remove the package, so its page in Settings opens: {failed}"); // not-ui: karpo.log
        _ = Launch.Open(UninstallPlan.AppPage);
    }

    /// <summary>Everything in <paramref name="folder"/> that can be deleted, and the folder where nothing is left: a file held open keeps none of the others.</summary>
    internal static void Delete(string folder)
    {
        if (!Directory.Exists(folder))
        {
            return;
        }
        foreach (var entry in new DirectoryInfo(folder).EnumerateFileSystemInfos().ToList())
        {
            // A link's target is not Karpo's: the link alone goes.
            if (entry is DirectoryInfo && (entry.Attributes & FileAttributes.ReparsePoint) == 0)
            {
                Delete(entry.FullName);
                continue;
            }
            Try(entry.Delete);
        }
        Try(() => Directory.Delete(folder));
    }

    private static void Try(Action delete)
    {
        try
        {
            delete();
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            // Held open by another program, or a folder that keeps such a file: it stays. Not written
            // down: karpo.log is what is being deleted.
        }
    }
}
