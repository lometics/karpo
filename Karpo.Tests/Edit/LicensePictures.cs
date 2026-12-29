// The free version's limit as the dock shows it (Karpo.Dock\LicenseRows.cs), on a real flyout on a
// desktop of its own, to KARPO_PNG_DIR: the refusal of an add made anyway
// (license-refusal-<look>-<scale>.png). What the rows are is LicenseRowsTests'; §576 the add list at the
// limit is the add page's (SettingsPanelSheets). §723: and Pro just turned on: the thank-you at the bar
// (license-thanks-<look>-<scale>.png) and ⚙ › Karpo Pro under its confetti, held at a moment of the burst
// (panel-723-thanks-<look>-<scale>.png); that it is thrown once, goes by itself, and not with animations off.
//
// Needs Direct2D and a window station: KARPO_UI_TESTS=1.

using Karpo.Dock;
using Karpo.Tests.Islands;
using TerraFX.Interop.Windows;

namespace Karpo.Tests.Edit;

public sealed unsafe class LicensePictures
{
    [UiFact]
    public void LicenseSheets()
    {
        WindowShots.OnHiddenDesktop("license", (gfx, instance) =>
        {
            foreach (var dark in new[] { true, false })
            {
                foreach (var scale in new[] { 1f, 1.5f })
                {
                    var look = AddListPictures.LookFor(dark);
                    var work = new RECT { left = 0, top = 0, right = (int)(1920 * scale), bottom = (int)(1032 * scale) };
                    var anchor = new POINT { x = work.right / 2, y = work.bottom };
                    var name = $"{(dark ? "dark" : "light")}-{(int)(scale * 100)}";

                    using (var flyout = new Flyout(gfx, instance, 0))
                    {
                        flyout.Show(gfx, look, scale, LicenseRows.Refusal(20, Karpo.Dock.Dock.CMD_GET_PRO), FlyoutLayout.List, anchor, work, Edge.Bottom, S.DockLicenseTitle);
                        Assert.True(flyout.IsOpen);
                        WindowShots.Settle();
                        Assert.True(WindowShots.Save(flyout.Hwnd, $"license-refusal-{name}.png"), "the refusal came back blank");
                        flyout.Hide();
                        flyout.Show(gfx, look, scale, LicenseRows.Thanks(Karpo.Dock.Dock.CMD_GET_PRO), FlyoutLayout.List, anchor, work, Edge.Bottom, S.SettingsLicenseProTitle);
                        WindowShots.Settle();
                        Assert.True(WindowShots.Save(flyout.Hwnd, $"license-thanks-{name}.png"), "the thank-you came back blank");
                        flyout.Hide();
                    }
                }
            }
        });
    }

    [UiFact]
    public void ProTurnedOnIsCelebrated()
    {
        WindowShots.OnHiddenDesktop("license-thanks", (gfx, instance) =>
        {
            foreach (var dark in new[] { true, false })
            {
                foreach (var scale in new[] { 1f, 1.5f })
                {
                    var look = AddListPictures.LookFor(dark);
                    var display = new RectI(0, 0, (int)(1280 * scale), (int)(900 * scale));
                    var room = new EditDeckRoom(display, 0, (int)(48 * scale));
                    using var deck = new EditDeck(gfx, instance, 0);
                    var content = Bought();
                    var status = PanelRows.All(content.Of(PanelPage.Karpo)!.Rows).Single(row => row.Text == S.SettingsLicensePurchased).Key;

                    // Nothing open, or nothing that moves: no burst.
                    deck.Show(gfx, look with { Animations = false }, scale, room, EditDeckState.Plain, content, null);
                    Assert.False(deck.Celebrate());
                    deck.Show(gfx, look with { Animations = false }, scale, room, EditDeckState.Plain, content, PanelPage.Karpo);
                    Assert.False(deck.Celebrate());
                    Assert.Null(deck.Confetti);

                    deck.Show(gfx, look, scale, room, EditDeckState.Plain, content, PanelPage.Karpo);
                    deck.Land(PanelPage.Karpo, status);
                    Assert.True(deck.Celebrate());
                    Assert.Equal(Karpo.Core.Confetti.Count, deck.Confetti!.Count);
                    // Drawn again under the burst (the page's rows made again): it goes on.
                    deck.Show(gfx, look, scale, room, EditDeckState.Plain, Bought(), PanelPage.Karpo);
                    Assert.NotNull(deck.Confetti);
                    deck.Confetti!.Pose(650);
                    WindowShots.Settle();
                    Assert.True(WindowShots.Save(deck.FlyoutHwnd, $"panel-723-thanks-{(dark ? "dark" : "light")}-{(int)(scale * 100)}.png"), "the panel came back blank");
                    // Another page's flyout, or none: it goes.
                    deck.Show(gfx, look, scale, room, EditDeckState.Plain, content, null);
                    Assert.Null(deck.Confetti);
                }
            }
        });
    }

    /// <summary>§726: ⚙ › Karpo Pro's gauges: the free version's as far as is used, Pro's full in their rainbow, drawn whether it moves or not (panel-726-gauges-<tier>-<look>-<scale>.png).</summary>
    [UiFact]
    public void TheGaugesOfWhatIsUsed()
    {
        WindowShots.OnHiddenDesktop("license-gauges", (gfx, instance) =>
        {
            foreach (var dark in new[] { true, false })
            {
                foreach (var scale in new[] { 1f, 1.5f })
                {
                    foreach (var pro in new[] { false, true })
                    {
                        var look = AddListPictures.LookFor(dark) with { Animations = false };
                        var display = new RectI(0, 0, (int)(1280 * scale), (int)(900 * scale));
                        using var deck = new EditDeck(gfx, instance, 0);
                        var content = Page(new LicenseStatus(pro ? LicenseTier.Pro : LicenseTier.Free, pro ? LicenseBasis.StorePro : LicenseBasis.StoreFree), thanked: false);
                        var gauges = PanelRows.All(content.Of(PanelPage.Karpo)!.Rows).Single(row => row.Kind == PanelRowKind.Gauges);
                        deck.Show(gfx, look, scale, new EditDeckRoom(display, 0, (int)(48 * scale)), EditDeckState.Plain, content, PanelPage.Karpo);
                        deck.Land(PanelPage.Karpo, gauges.Key);
                        WindowShots.Settle();
                        Assert.Equal(pro ? 2 : 0, deck.Rainbows!.Count);
                        Assert.True(WindowShots.Save(deck.FlyoutHwnd, $"panel-726-gauges-{(pro ? "pro" : "free")}-{(dark ? "dark" : "light")}-{(int)(scale * 100)}.png"), "the panel came back blank");
                    }
                }
            }
        });
    }

    /// <summary>The Karpo page of a copy that just became Pro.</summary>
    private static SettingsContent Bought() => Page(new LicenseStatus(LicenseTier.Pro, LicenseBasis.StorePro), thanked: true);

    private static SettingsContent Page(LicenseStatus status, bool thanked)
    {
        var services = Menus.MenuCorpus.Services();
        services = services with { Licence = services.Licence! with { Status = status, Thanked = thanked } };
        return new SettingsContent([PanelRows.Page(PanelPage.Karpo, PanelRows.SideOf(PanelPage.Karpo), PanelRows.GlyphOf(PanelPage.Karpo),
            Karpo.Dock.Dock.SettingsItems(Menus.MenuCorpus.Fresh(), services, []))]);
    }
}
