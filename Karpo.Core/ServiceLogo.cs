// §807: whose account a row is of, by the service's own logo, as Themia shows it (the person, 2026-12-29: "add the account
// icons like the are in themia to karpo as well"): Microsoft's and Google's on an account signed in to there, on the way to
// add one and on its line in a widget's "Show from"; and, at the end of the mail server's and the CalDAV server's way to add
// one, the marks of the best-known services set up there, so a person sees which of the two is theirs. A server's own account
// keeps its glyph: which service it is of isn't known for sure. The pictures are inside the dock (assets\service-logos,
// embedded in the exe), so no service is told that the page is looked at. They keep their colours, light, dark and in high
// contrast, as the sites' logos do (SiteLogo.cs). Plain code, for the tests; the dock decodes the files (MenuPictures).

namespace Karpo.Core;

/// <summary>A service's mark: its picture's <paramref name="File"/> and its <paramref name="Name"/>, which a screen reader says.</summary>
public sealed record ServiceMark(string File, string Name);

public static class ServiceLogo
{
    /// <summary>The name the dock carries the logos under, inside its exe ("ServiceLogos.&lt;file&gt;", Karpo.Dock.csproj).</summary>
    public const string Folder = "ServiceLogos";

    // Products' and companies' names, the same in every language (not-ui).
    private static readonly ServiceMark Gmail = new("gmail.png", "Gmail"); // not-ui
    private static readonly ServiceMark ICloud = new("icloud.png", "iCloud"); // not-ui
    private static readonly ServiceMark Yahoo = new("yahoo.png", "Yahoo Mail"); // not-ui
    private static readonly ServiceMark Gmx = new("gmx.png", "GMX"); // not-ui
    private static readonly ServiceMark Fastmail = new("fastmail.png", "Fastmail"); // not-ui
    private static readonly ServiceMark Nextcloud = new("nextcloud.png", "Nextcloud"); // not-ui
    private static readonly ServiceMark Synology = new("synology.png", "Synology"); // not-ui

    private static readonly IReadOnlyList<ServiceMark> Mail = [Gmail, ICloud, Yahoo, Gmx, Fastmail];

    /// <summary>CalDAV's and CardDAV's: the same services keep both.</summary>
    private static readonly IReadOnlyList<ServiceMark> Dav = [ICloud, Nextcloud, Fastmail, Synology];

    /// <summary>The logo of the service an account of <paramref name="kind"/> is at; null for a server's, which is anybody's.</summary>
    public static string? Of(OptionAccountKind kind) => kind switch
    {
        OptionAccountKind.Microsoft => "microsoft.png",
        OptionAccountKind.Google => "google.png",
        _ => null,
    };

    /// <summary>The best-known services whose accounts are added as <paramref name="kind"/>, with a password; none for one signed in to in the browser.</summary>
    public static IReadOnlyList<ServiceMark> Marks(OptionAccountKind kind) => kind switch
    {
        OptionAccountKind.Mail => Mail,
        OptionAccountKind.Dav => Dav,
        _ => [],
    };

    /// <summary>Every logo file there is.</summary>
    public static IReadOnlySet<string> All { get; } = Enum.GetValues<OptionAccountKind>()
        .SelectMany(kind => Marks(kind).Select(mark => mark.File).Append(Of(kind)))
        .OfType<string>().ToHashSet(StringComparer.Ordinal);
}
