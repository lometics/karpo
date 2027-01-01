// The settings panel's Karpo page at its end, Uninstall Karpo with its button beside it (docs\widgets.md §809), dark and light:
// uninstall-<dark|light>.png in KARPO_PNG_DIR. Needs Direct2D: KARPO_UI_TESTS=1.

using System.Numerics;
using Karpo.Dock;
using Karpo.Tests.Islands;
using Karpo.Tests.Menus;
using TerraFX.Interop.Windows;
using TheDock = Karpo.Dock.Dock;

namespace Karpo.Tests.Edit;

public sealed unsafe partial class SceneTreeTests
{
    [UiFact]
    public void UninstallSheets() => WindowShots.OnHiddenDesktop("uninstall", (gfx, instance) =>
    {
        const uint dpi = 144;
        foreach (var light in new[] { false, true })
        {
            var look = AddListPictures.LookFor(!light) with { Animations = false };
            EditedDisplay(gfx, instance, dpi, new Config(), look, PictureLayout(LayoutType.Taskbar, Edge.Bottom), $"uninstall-{(light ? "light" : "dark")}.png", dips: new Vector2(1920f, 1080f), panel: deck =>
            {
                var view = PanelRows.Page(PanelPage.Karpo, PanelRows.SideOf(PanelPage.Karpo), PanelRows.GlyphOf(PanelPage.Karpo), TheDock.SettingsItems(MenuCorpus.Fresh(), MenuCorpus.Services(), []));
                deck.Memory = new PanelMemory();
                deck.Memory.Show(PanelPage.Karpo);
                deck.Show(gfx, look, dpi / 96f, deck.Room!, deck.State ?? PictureState(), new SettingsContent([view]), PanelPage.Karpo);
                var row = "Karpo/@" + S.SettingsGeneralHeader + "/" + S.SettingsSectionsData + "/" + S.SettingsAboutUninstallHeader;
                deck.Land(PanelPage.Karpo, row, light: false);
                Assert.Equal(PanelHitKind.Act, Assert.Single(deck.Layout!.Controls(deck.Layout.LineOf(row)!)).Hit.Kind);
            });
        }
    });
}
