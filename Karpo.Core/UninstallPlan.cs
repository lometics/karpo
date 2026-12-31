// §809: what Karpo's own uninstall opens and deletes, worked out apart from doing it, so the tests can hold it.
//
// The order, from the click (Themia's, but for the taskbar, which has to be back before Karpo goes):
//   1. Windows' dialog asks (KarpoMenu.About.cs, UninstallQuestion);
//   2. the dock opens the goodbye page on karpo.app and quits by its one way out (Dock.Uninstall.cs, DockHost.QuitBy.Uninstall);
//   3. its guard gives Windows' taskbar back, deletes Karpo's two folders and has Windows remove the package, which ends the
//      guard too (Uninstalling.cs). Where Windows won't, Karpo's page in Windows Settings opens, with the same button.

namespace Karpo.Core;

/// <summary>§809: the addresses and the folders of Karpo's own uninstall. Pure.</summary>
public static class UninstallPlan
{
    /// <summary>The calling package's own page in Windows' Installed apps, with its Uninstall button.</summary>
    public const string AppPage = "ms-settings:appsfeatures-app";

    /// <summary>
    /// The goodbye page in <paramref name="language"/> (Karpo's code: "de", "pt-BR"), handed the <paramref name="version"/>
    /// that goes. The site has its languages in small letters, English without one.
    /// </summary>
    public static string Goodbye(string language, string version)
    {
        var place = language == "en" ? "" : language.ToLowerInvariant() + "/";
        var said = string.IsNullOrWhiteSpace(version) ? "unknown" : version.Trim();
        return $"https://karpo.app/{place}goodbye/?v={Uri.EscapeDataString(said)}";
    }

    /// <summary>
    /// Of <paramref name="candidates"/>, the folders an uninstall deletes whole: a full path to a folder called Karpo and
    /// nothing else, for a list that ends in a recursive delete.
    /// </summary>
    public static IReadOnlyList<string> Folders(params IEnumerable<string> candidates) =>
    [
        .. candidates
            .Where(path => Path.IsPathFullyQualified(path)
                && Path.GetFullPath(path) == path
                && Path.GetFileName(path) == "Karpo"
                && Path.GetDirectoryName(path) is { } parent
                && Path.GetDirectoryName(parent) is not null)
            .Distinct(StringComparer.OrdinalIgnoreCase),
    ];
}
