// §NEW-E3: the add page's Popular as Karpo draws it, its rows whole: a display 1920 × 1080 DIP in edit mode, the edit bar at
// its top, "+ Add"'s page hung from it (SettingsPanelPictures' "add" scene), at 100 and 150 %, dark and light. To
// KARPO_PNG_DIR as add-popular-<dark|light>-<100|150>.png. Nine tiles five to a row left a hole at the second row's end.
//
// Needs Direct2D and a window station: KARPO_UI_TESTS=1.

using System.Numerics;
using Karpo.Dock;
using Karpo.Tests.Islands;

namespace Karpo.Tests.Edit;

public sealed unsafe partial class SceneTreeTests
{
    /// <summary>
    /// §NEW-E3: Popular's tiles fill their rows on the page as it is drawn — every row as many as the first —, its fixed
    /// handful all there, Folder its last.
    /// </summary>
    [UiFact]
    public void TheAddPagesPopularFillsItsRows()
    {
        List<string> wrong = [];
        WindowShots.OnHiddenDesktop("add-popular", (gfx, instance) =>
        {
            foreach (var dpi in new uint[] { 96, 144 })
            {
                foreach (var dark in new[] { true, false })
                {
                    var look = AddListPictures.LookFor(dark) with { Animations = false };
                    var file = $"add-popular-{(dark ? "dark" : "light")}-{dpi * 100 / 96}.png";
                    EditedDisplay(gfx, instance, dpi, new Config(), look, PictureLayout(LayoutType.Taskbar, Edge.Bottom), file, dips: new Vector2(1920f, 1080f), panel: deck =>
                    {
                        var content = SettingsPanelTests.Content(dark: dark);
                        content = content with { Pages = [.. content.Pages, SettingsPanelTests.AddPage()] };
                        deck.Memory = new PanelMemory();
                        deck.Show(gfx, look, dpi / 96f, deck.Room!, deck.State ?? PictureState(), content, PanelPage.Add);
                        Assert.Equal(PanelPage.Add, deck.Page);
                        var popular = deck.Layout!.Blocks.Where(block => block.Lines is [{ Tile: true, Inner: false }]).Select(block => block.Lines[0]).ToList();
                        var rows = popular.GroupBy(tile => tile.Rect.Y).Select(row => row.Count()).ToList();
                        if (rows.Distinct().Count() != 1)
                        {
                            wrong.Add($"{file}: Popular's rows hold {string.Join(", ", rows)} tiles");
                        }
                        if (popular[^1].Row.Text != WidgetInfos.FolderList.Title)
                        {
                            wrong.Add($"{file}: Popular ends with {popular[^1].Row.Text}");
                        }
                    });
                }
            }
        });
        Assert.True(wrong.Count == 0, string.Join("\n", wrong));
    }
}
