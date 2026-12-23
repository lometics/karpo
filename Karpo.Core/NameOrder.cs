// Names in the order a person expects them (§NEW-L6): the countries, the fonts, the apps, the teams.
//
// They were sorted with StringComparer.CurrentCultureIgnoreCase, which is the invariant culture's in the
// dock (InvariantGlobalization) and so plain code points: "Österreich" and "Ägypten" came after "Zypern",
// "Łódź" after "Zakopane", "Çin" after "Zambiya". Windows keeps each language's real order, and this asks
// it (CompareStringEx), as RegionFormats asks it for the dates.

using System.Runtime.InteropServices;

namespace Karpo.Core;

/// <summary>Compares two names as a language's own dictionaries order them, whatever their case.</summary>
public sealed unsafe class NameOrder : IComparer<string?>
{
    // winnls.h, which is not in TerraFX.Interop.Windows.
    private const uint NORM_IGNORECASE = 0x00000001;

    private readonly string? language;

    private NameOrder(string? language) => this.language = language;

    /// <summary>In the language Karpo speaks now, read at each comparison: it changes while Karpo runs.</summary>
    public static NameOrder Here { get; } = new(null);

    /// <summary>In <paramref name="language"/> (one of Karpo's codes, "de"); Karpo's own for null.</summary>
    public static NameOrder In(string? language) => language is null ? Here : new(language);

    public int Compare(string? x, string? y)
    {
        if (ReferenceEquals(x, y))
        {
            return 0;
        }
        if (x is null)
        {
            return -1;
        }
        if (y is null)
        {
            return 1;
        }
        int result;
        fixed (char* locale = Languages.Tag(language ?? Strings.Language))
        fixed (char* one = x)
        fixed (char* other = y)
        {
            result = CompareStringEx(locale, NORM_IGNORECASE, one, x.Length, other, y.Length, null, null, 0);
        }
        // 1, 2 and 3 for less, equal and greater; 0 where Windows will not compare them.
        return result == 0 ? string.Compare(x, y, StringComparison.OrdinalIgnoreCase) : result - 2;
    }

    [DllImport("kernel32", ExactSpelling = true)]
    private static extern int CompareStringEx(
        char* lpLocaleName, uint dwCmpFlags, char* lpString1, int cchCount1, char* lpString2, int cchCount2, void* lpVersionInformation, void* lpReserved, nint lParam);
}
