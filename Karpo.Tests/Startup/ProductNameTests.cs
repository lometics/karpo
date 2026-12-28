// The product's name (docs\widgets.md §722): Partner Center refuses a package whose DisplayName is not the
// listing's, and takes one of another identity for another app.

using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Xml.Linq;

namespace Karpo.Tests.Startup;

public sealed class ProductNameTests
{
    private static string Root([CallerFilePath] string here = "") => Path.GetFullPath(Path.Combine(Path.GetDirectoryName(here)!, "..", ".."));

    private static XDocument Manifest() => XDocument.Load(Path.Combine(Root(), "package", "AppxManifest.xml"));

    /// <summary>The package, its entry in Start and its startup task are named as About names Karpo.</summary>
    [Fact]
    public void ThePackageSaysTheProductsName()
    {
        var names = Manifest().Descendants().Where(e => e.Name.LocalName == "DisplayName").Select(e => e.Value)
            .Concat(Manifest().Descendants().Attributes("DisplayName").Select(a => a.Value)).ToList();

        Assert.Equal(3, names.Count);
        Assert.All(names, name => Assert.Equal(KarpoMenu.ProductName, name));
    }

    [Fact]
    public void EveryListingSaysTheProductsName()
    {
        var files = Directory.GetFiles(Path.Combine(Root(), "store", "listing"), "*.json");

        Assert.NotEmpty(files);
        foreach (var file in files)
        {
            using var listing = JsonDocument.Parse(File.ReadAllText(file));
            Assert.Equal(KarpoMenu.ProductName, listing.RootElement.GetProperty("title").GetString());
        }
    }

    /// <summary>What the Store and Windows know Karpo by never follows the name: an update must stay an update.</summary>
    [Fact]
    public void TheIdentityStays()
    {
        var elements = Manifest().Descendants().ToList();

        Assert.Equal("NathanWalser.Karpo", elements.Single(e => e.Name.LocalName == "Identity").Attribute("Name")!.Value);
        Assert.Equal("KarpoStartup", elements.Single(e => e.Name.LocalName == "StartupTask").Attribute("TaskId")!.Value);
    }
}
