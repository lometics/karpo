// What karpo.app's widget library is made of (its scripts/library.ts takes it over): every widget the add page offers, in
// every language Karpo speaks, and each folder widget pictured alone in a folder of its own, light and dark, showing the
// samples as the add page's ghost does (Samples.Ghost, Samples.Dress): nobody's own calendar, mail or place is in one.
//
//   $env:KARPO_UI_TESTS = '1'; $env:KARPO_NOW = '13:10'; $env:KARPO_LIBRARY_DIR = 'C:\somewhere'
//   dotnet test Karpo.Tests --filter SiteLibrary
//
// To KARPO_LIBRARY_DIR: library.json, dark\<id>.png and light\<id>.png. Without the variable nothing is made.

using System.Text.Json;
using Karpo.Dock;
using Karpo.Tests.Islands;
using Karpo.Tests.Localization;
using TerraFX.Interop.Windows;

namespace Karpo.Tests.Edit;

[Collection(InLanguage.Collection)]
public sealed unsafe class SiteLibrary
{
    private const string Owner = "layout:library";
    private const float Scale = 2f;

    private static string? Out => Environment.GetEnvironmentVariable("KARPO_LIBRARY_DIR") is { Length: > 0 } dir ? dir : null;

    /// <summary>A picture's name: a row's name across the pages, without its page, a file's name.</summary>
    private static string Name(CatalogueEntry row) => row.Key[(row.Key.IndexOf('/') + 1)..].Replace('/', '-');

    [Fact]
    public void TheLibraryInEveryLanguage()
    {
        if (Out is not { } dir)
        {
            return;
        }
        _ = Directory.CreateDirectory(dir);
        using var file = File.Create(Path.Combine(dir, "library.json"));
        using var json = new Utf8JsonWriter(file, new JsonWriterOptions { Indented = true });
        json.WriteStartObject();
        foreach (var language in Languages.Offered)
        {
            using var speaking = InLanguage.Use(language);
            json.WriteStartArray(language);
            foreach (var row in Catalogue.Everything())
            {
                json.WriteStartObject();
                json.WriteString("id", Name(row));
                json.WriteString("type", row.Type.ToString().ToLowerInvariant());
                json.WriteString("category", row.Category.ToString());
                json.WriteString("group", row.Category.Title());
                json.WriteString("title", row.Title);
                json.WriteString("blurb", row.Blurb);
                json.WriteEndObject();
            }
            json.WriteEndArray();
        }
        json.WriteEndObject();
    }

    [UiFact]
    public void EveryFolderWidgetPictured()
    {
        if (Out is not { } dir)
        {
            return;
        }
        var failed = new List<string>();
        WindowShots.OnHiddenDesktop("site-library", (gfx, instance) =>
        {
            var was = Samples.Ghost;
            var work = new RECT { right = 3840, bottom = 2100 };
            try
            {
                foreach (var row in Catalogue.On(WidgetType.List))
                {
                    foreach (var dark in new[] { true, false })
                    {
                        var holder = BarKind.FolderList.New();
                        Assert.NotNull(Karpo.Core.Folders.Add(BarKind.FolderList, holder.Folder!, row.List!.Value.New()));
                        Samples.Dress(holder);
                        var key = Config.IslandKey(Owner, holder.Id);
                        Samples.Ghost = key;
                        try
                        {
                            using var folder = Assert.IsType<FolderIsland>(Karpo.Dock.Islands.Create(key, holder, gfx, new Config()));
                            using var flyout = new FolderFlyout(gfx, instance, 0);
                            flyout.Show(gfx, AddListPictures.LookFor(dark) with { Animations = false }, Scale, new POINT { x = 1920, y = 2100 }, work, Edge.Bottom, folder);
                            WindowShots.Settle(200);
                            if (!WindowShots.Save(flyout.Hwnd, Path.Combine(dir, dark ? "dark" : "light", $"{Name(row)}.png"), alpha: true))
                            {
                                failed.Add($"{Name(row)}: blank");
                            }
                            flyout.Hide();
                        }
                        catch (Exception error)
                        {
                            failed.Add($"{Name(row)}: {error.Message}");
                        }
                    }
                }
            }
            finally
            {
                Samples.Ghost = was;
            }
        });
        Assert.True(failed.Count == 0, string.Join("\n", failed));
    }
}
