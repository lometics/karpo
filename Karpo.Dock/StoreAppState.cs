// §806: whether the Microsoft Store app is here for this person, asked of Windows each time: it shows the purchase, and without
// it the Store's own interface only answers "not purchased". What follows is PurchaseRules' (Karpo.Core).

using System.Runtime.InteropServices;
using System.Security;
using Karpo.Core;
using Microsoft.Win32;

namespace Karpo.Dock;

internal static partial class StoreAppState
{
    private const string Family = "Microsoft.WindowsStore_8wekyb3d8bbwe"; // not-ui
    private const string Policy = @"SOFTWARE\Policies\Microsoft\WindowsStore"; // not-ui
    private const int ErrorInsufficientBuffer = 122;

    public static StoreApp Read()
    {
        if (TurnedOff(Registry.LocalMachine) || TurnedOff(Registry.CurrentUser))
        {
            return StoreApp.Blocked;
        }
        uint count = 0;
        uint length = 0;
        var error = GetPackagesByPackageFamily(Family, ref count, 0, ref length, 0);
        if (error is not (0 or ErrorInsufficientBuffer))
        {
            Troubles.Write($"license: Windows did not say whether the Microsoft Store is installed (error {error})");
            return StoreApp.Unknown;
        }
        return count > 0 ? StoreApp.Installed : StoreApp.Missing;
    }

    /// <summary>The policy "Turn off the Store application".</summary>
    private static bool TurnedOff(RegistryKey root)
    {
        try
        {
            using var key = root.OpenSubKey(Policy, writable: false);
            return key?.GetValue("RemoveWindowsStore") is 1; // not-ui
        }
        catch (Exception error) when (error is SecurityException or UnauthorizedAccessException or IOException)
        {
            Troubles.Note("license: the Microsoft Store's policy", error);
            return false;
        }
    }

    /// <summary>The person's packages of a family; asked with no room, it only counts them.</summary>
    [LibraryImport("kernel32.dll", StringMarshalling = StringMarshalling.Utf16)]
    private static partial int GetPackagesByPackageFamily(string family, ref uint count, nint fullNames, ref uint length, nint buffer);
}
