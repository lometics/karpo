// §808: the add page's gallery as Karpo draws it: a display 1920 × 1080 DIP in edit mode, "+ Add"'s page hung from the edit
// bar, one of its tabs chosen, every widget of it pictured — a bar's page and a folder's, dark and light. To KARPO_PNG_DIR as
// add-gallery-<bar|folder>-<n>-<tab>-<dark|light>.png.
//
// Needs Direct2D and a window station: KARPO_UI_TESTS=1.

using System.Diagnostics;
using System.Numerics;
using Karpo.Core;
using Karpo.Dock;
using Karpo.Tests.Islands;

namespace Karpo.Tests.Edit;

public sealed unsafe partial class SceneTreeTests
{
    /// <summary>
    /// §808: every tile of every tab of the gallery is drawn, in its own room, over more than one frame where they are many;
    /// the page itself stands before they are.
    /// </summary>
    [UiTheory]
    [InlineData(WidgetType.Bar)]
    [InlineData(WidgetType.List)]
    public void TheAddPagesGalleryPicturesEveryWidget(WidgetType on)
    {
        var wallpaper = DuskWallpaper();
        var source = new WallpaperSource(wallpaper, File.GetLastWriteTimeUtc(wallpaper).Ticks, WallpaperFit.Fill, new Argb(255, 0, 0, 0));
        List<string> wrong = [];
        var place = on == WidgetType.Bar ? "bar" : "folder";
        WindowShots.OnHiddenDesktop("add-gallery-" + place, (gfx, instance) =>
        {
            const uint dpi = 144;
            var config = new Config();
            var page = SettingsPanelTests.AddPage(on: on, config: config);
            var tabs = page.Rows[0].Rows;
            for (var index = 0; index < tabs.Count; index++)
            {
                // Every tab dark, the first light too.
                foreach (var dark in index == 0 ? new[] { true, false } : [true])
                {
                    var look = AddListPictures.LookFor(dark) with { Animations = false };
                    var tab = tabs[index];
                    var file = $"add-gallery-{place}-{index:00}-{(dark ? "dark" : "light")}.png";
                    EditedDisplay(gfx, instance, dpi, config, look, PictureLayout(LayoutType.Taskbar, Edge.Bottom), file, dips: new Vector2(1920f, 1080f), panel: deck =>
                    {
                        var content = SettingsPanelTests.Content(dark: dark);
                        deck.Wallpaper = () => source;
                        deck.Memory = new PanelMemory();
                        deck.Memory.Open([tab.Key]);
                        var since = Stopwatch.GetTimestamp();
                        deck.Show(gfx, look, dpi / 96f, deck.Room!, deck.State ?? PictureState(), content with { Pages = [.. content.Pages, page] }, PanelPage.Add);
                        var stood = Stopwatch.GetElapsedTime(since).TotalMilliseconds;
                        var first = deck.Previews!.Drawn;
                        deck.DrawPictures();
                        Console.WriteLine($"{file} {tab.Text}: {tab.Rows.Count} widgets, the page after {stood:0} ms with {first}, all after {Stopwatch.GetElapsedTime(since).TotalMilliseconds:0} ms; {deck.Layout!.ContentHeight / deck.Layout.Scale:0} DIP tall, {deck.Layout.MostScroll / deck.Layout.Scale:0} to scroll");
                        var drawn = deck.Previews.Keys;
                        wrong.AddRange(tab.Rows.Where(row => row.Kind == PanelRowKind.Pick && !drawn.ContainsKey(row.Key)).Select(row => $"{tab.Text}: {row.Text} has no picture"));
                    });
                }
            }
        });
        Assert.True(wrong.Count == 0, string.Join("\n", wrong));
    }
}
