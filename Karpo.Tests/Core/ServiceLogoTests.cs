// §807 (the person, 2026-12-29: "add the account icons like the are in themia to karpo as well"): which logo an account's rows
// wear (Karpo.Core\ServiceLogo.cs). A Microsoft or Google account is at that service; a server's could be anybody's, so its
// rows keep a glyph and the ways to add one show the best-known services set up there. Every file is in
// assets\service-logos, named in its README, and in the exe.

using Karpo.Dock;

namespace Karpo.Tests.Core;

public sealed class ServiceLogoTests
{
    [Fact]
    public void AnAccountWearsTheServiceItIsAt()
    {
        Assert.Equal(("microsoft.png", "google.png"), (ServiceLogo.Of(OptionAccountKind.Microsoft), ServiceLogo.Of(OptionAccountKind.Google)));
        Assert.Null(ServiceLogo.Of(OptionAccountKind.Mail));
        Assert.Null(ServiceLogo.Of(OptionAccountKind.Dav));
        Assert.Equal(["Gmail", "iCloud", "Yahoo Mail", "GMX", "Fastmail"], ServiceLogo.Marks(OptionAccountKind.Mail).Select(mark => mark.Name));
        // Microsoft's and Google's calendars take no password: neither is a CalDAV server's.
        Assert.Equal(["iCloud", "Nextcloud", "Fastmail", "Synology"], ServiceLogo.Marks(OptionAccountKind.Dav).Select(mark => mark.Name));
        Assert.Empty(ServiceLogo.Marks(OptionAccountKind.Microsoft));
        Assert.Empty(ServiceLogo.Marks(OptionAccountKind.Google));
    }

    /// <summary>The files are the ones worn, no more and no fewer, each recorded, carried in the exe and decoded.</summary>
    [Fact]
    public void EveryLogoIsWornRecordedAndCarried()
    {
        var folder = Path.Combine(RepoSource.Root(), "assets", "service-logos");
        Assert.Equal(ServiceLogo.All.Order(StringComparer.Ordinal), Directory.GetFiles(folder, "*.png").Select(path => Path.GetFileName(path)).Order(StringComparer.Ordinal));
        var readme = RepoSource.Read("assets", "service-logos", "README.md");
        foreach (var file in ServiceLogo.All)
        {
            Assert.Contains($"`{file}`", readme, StringComparison.Ordinal);
            using var stream = typeof(MenuPictures).Assembly.GetManifestResourceStream(ServiceLogo.Folder + "." + file);
            Assert.True(stream is not null, $"{file} is not in the exe");
            Assert.IsType<FlyoutIcon.Picture>(MenuPictures.Of(file));
        }
    }
}
